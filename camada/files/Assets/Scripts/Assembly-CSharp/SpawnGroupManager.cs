using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class SpawnGroupManager : MonoBehaviour
{
	private List<GameObject> spawnGroups = new List<GameObject>();

	private List<SpawnPoint> spawnPointsToConsider = new List<SpawnPoint>();

	private bool isDayTime;

	public CityDistrictType district;

	public Transform npcHolder;

	private bool isNightGroup;

	public bool debugOn;

	public GameObject debugGroup;

	private SpawnGroupMaster spawnGroupMaster;

	[DebuggerHidden]
	private IEnumerator Start()
	{
		yield return new WaitForEndOfFrame();
		spawnGroupMaster = CityController.instance.spawnGroupMaster;
		CityController.instance.communicator.StartDayTime += ChangeTimeOfDay;
		CityController.instance.communicator.StartNightTime += ChangeTimeOfDay;
		Player.instance.MissionAdded += HandleMissionAdded;
		Player.instance.MissionCompleted += HandleMissionCompleted;
		Player.instance.MissionCollected += HandleMissionCollected;
		if (base.gameObject.name.Contains("NIGHT"))
		{
			isNightGroup = true;
		}
		isDayTime = CityController.instance.communicator.isDayTime;
		ChooseSpawnGroup();
	}

	private void OnDestroy()
	{
		if (Player.instance != null)
		{
			Player.instance.MissionAdded -= HandleMissionAdded;
			Player.instance.MissionCompleted -= HandleMissionCompleted;
			Player.instance.MissionCollected -= HandleMissionCollected;
		}
		if (CityController.instance != null)
		{
			CityController.instance.communicator.StartDayTime -= ChangeTimeOfDay;
			CityController.instance.communicator.StartNightTime -= ChangeTimeOfDay;
		}
	}

	private void HandleMissionAdded(int missionUID, bool dialogueMission)
	{
		ChooseSpawnGroup();
	}

	private void HandleMissionCompleted(int missionUID)
	{
		ChooseSpawnGroup();
	}

	private void HandleMissionCollected(int missionUID)
	{
		ChooseSpawnGroup();
	}

	private void ChangeTimeOfDay()
	{
		isDayTime = CityController.instance.communicator.isDayTime;
		if (isDayTime)
		{
			SaveUtility.SetString(base.gameObject.name + "_previous", SaveUtility.GetString(base.gameObject.name), false);
			SaveUtility.SetString(base.gameObject.name, string.Empty, false);
		}
		ChooseSpawnGroup();
	}

	private void ChooseSpawnGroup()
	{
		string savedGroup = SaveUtility.GetString(base.gameObject.name);
		bool noSavedGroup = string.IsNullOrEmpty(savedGroup);
		spawnGroups.Clear();
		GameObject missionGroup = null;
		foreach (Transform child in base.transform)
		{
			if (child.gameObject.name.Contains("Mission"))
			{
				child.gameObject.SetActive(true);
				missionGroup = child.gameObject;
			}
			else
			{
				spawnGroups.Add(child.gameObject);
				child.gameObject.SetActive(false);
			}
		}
		if (isNightGroup ? isDayTime : !isDayTime)
		{
			ClearPreviouslyCreatedSpawns(true);
			foreach (Transform child2 in base.transform)
			{
				child2.gameObject.SetActive(false);
			}
			return;
		}
		int unlockMissionUID = -1;
		if (district == CityDistrictType.Shady)
		{
			unlockMissionUID = 8;
		}
		if (district == CityDistrictType.Beach)
		{
			unlockMissionUID = 13;
		}
		if (district == CityDistrictType.Uptown)
		{
			unlockMissionUID = 18;
		}
		if (district == CityDistrictType.Prison)
		{
			unlockMissionUID = 20;
		}
		if (unlockMissionUID < 0)
		{
			if (district != CityDistrictType.Downtown)
			{
				ClearPreviouslyCreatedSpawns(true);
				return;
			}
		}
		else if (Player.instance.GetMissionCompletedData(unlockMissionUID) == null && district != CityDistrictType.Downtown)
		{
			ClearPreviouslyCreatedSpawns(true);
			return;
		}
		spawnPointsToConsider.Clear();
		if (spawnGroups.Count >= 1)
		{
			if (noSavedGroup)
			{
				GameObject group = spawnGroups[Random.Range(0, spawnGroups.Count)];
				string previousGroup = SaveUtility.GetString(base.gameObject.name + "_previous");
				while (previousGroup == group.name && spawnGroups.Count >= 2 && !string.IsNullOrEmpty(previousGroup))
				{
					group = spawnGroups[Random.Range(0, spawnGroups.Count)];
				}
				if (debugOn && debugGroup != null)
				{
					group = debugGroup;
				}
				foreach (Transform child3 in group.transform)
				{
					SpawnPoint spawnPoint = child3.gameObject.GetComponent<SpawnPoint>();
					if (spawnPoint != null)
					{
						spawnPointsToConsider.Add(spawnPoint);
					}
				}
				SaveUtility.SetString(base.gameObject.name + "_previous", group.name, false);
				SaveUtility.SetString(base.gameObject.name, group.name, false);
				group.SetActive(true);
			}
			else
			{
				bool found = false;
				for (int i = 0; i < spawnGroups.Count; i++)
				{
					GameObject group2 = spawnGroups[i];
					if (!found && group2.name.Equals(savedGroup))
					{
						foreach (Transform child4 in group2.transform)
						{
							SpawnPoint spawnPoint2 = child4.gameObject.GetComponent<SpawnPoint>();
							if (spawnPoint2 != null)
							{
								spawnPointsToConsider.Add(spawnPoint2);
							}
						}
						found = true;
						group2.SetActive(true);
					}
				}
				if (!found)
				{
					GameObject group3 = spawnGroups[Random.Range(0, spawnGroups.Count)];
					foreach (Transform child5 in group3.transform)
					{
						SpawnPoint spawnPoint3 = child5.gameObject.GetComponent<SpawnPoint>();
						if (spawnPoint3 != null)
						{
							spawnPointsToConsider.Add(spawnPoint3);
						}
					}
					SaveUtility.SetString(base.gameObject.name, group3.name, false);
					group3.SetActive(true);
				}
			}
		}
		if (missionGroup != null)
		{
			foreach (Transform child6 in missionGroup.transform)
			{
				SpawnPoint spawnPoint4 = child6.gameObject.GetComponent<SpawnPoint>();
				if (spawnPoint4 != null)
				{
					spawnPointsToConsider.Add(spawnPoint4);
				}
			}
		}
		CheckSpawnPointToConsider();
	}

	private void ClearPreviouslyCreatedSpawns(bool forceDestroy = true)
	{
		List<CreatedNPC> destroyed = new List<CreatedNPC>();
		for (int i = 0; i < spawnGroupMaster.npcsCreated.Count; i++)
		{
			CreatedNPC createdNPC = spawnGroupMaster.npcsCreated[i];
			if ((!createdNPC.willRespawn || forceDestroy) && createdNPC.spawnGroup == this)
			{
				createdNPC.destroyDirty = true;
				destroyed.Add(createdNPC);
				if (createdNPC.nearestNode != null)
				{
					createdNPC.nearestNode.SetForceStop(false);
				}
				Object.Destroy(createdNPC.npcObj);
			}
			createdNPC.willRespawn = false;
		}
		for (int j = spawnGroupMaster.npcsCreated.Count - 1; j >= 0; j--)
		{
			if (spawnGroupMaster.npcsCreated[j].npcObj == null || spawnGroupMaster.npcsCreated[j].destroyDirty)
			{
				spawnGroupMaster.npcsCreated.RemoveAt(j);
			}
		}
		spawnGroupMaster.npcsCreated.TrimExcess();
	}

	private CreatedNPC GetPreviouslyCreatedNPC(NPCDefinition npcDef)
	{
		if (npcDef.characterType != CharacterName.Dog)
		{
			for (int i = 0; i < spawnGroupMaster.npcsCreated.Count; i++)
			{
				CreatedNPC createdNPC = spawnGroupMaster.npcsCreated[i];
				if (createdNPC != null && createdNPC.npcObj != null && createdNPC.npcDef == npcDef)
				{
					return createdNPC;
				}
			}
		}
		return null;
	}

	private void CheckSpawnPointToConsider()
	{
		List<NPCDefinition> npcsAdded = new List<NPCDefinition>();
		List<SpawnPointNPCSetup> spawnPointNPCSetups = new List<SpawnPointNPCSetup>();
		int currentDay = CityController.instance.communicator.GetCurrentDay();
		NPCDatabase npcDatabase = GameManager.instance.npcDatabase;
		for (int i = 0; i < spawnPointsToConsider.Count; i++)
		{
			SpawnPoint spawnPoint = spawnPointsToConsider[i];
			for (int j = 0; j < spawnPoint.npcs.Count; j++)
			{
				SpawnPointNPC spawnPointNPC = spawnPoint.npcs[j];
				NPCDefinition npcDef = npcDatabase.GetNPCDef(spawnPointNPC.id);
				NPCSpawnPointSetup chosenSetup = null;
				for (int k = 0; k < npcDef.spawnSetups.Count; k++)
				{
					if (npcDef.spawnSetups[k].id != spawnPointNPC.spawnSetupId)
					{
						continue;
					}
					NPCSpawnPointSetup setup = npcDef.spawnSetups[k];
					bool timeMatches = (setup.timeOfDay == TimeOfDay.Night) ? !isDayTime : (setup.timeOfDay != TimeOfDay.Day || isDayTime);
					if (!timeMatches || setup.activatesManually)
					{
						continue;
					}
					CityNPCData data = setup.npcData;
					bool tryAdd = false;
					bool activeMissionMatch = false;
					if (data.activeOnActiveMissionUID >= 0 && data.forceDuringMission)
					{
						MissionData missionData = Player.instance.GetMissionData(data.activeOnActiveMissionUID);
						MissionCompletedData hiddenData = Player.instance.GetMissionCompletedData(data.hidesOnCompletedMissionUID);
						activeMissionMatch = missionData != null && (hiddenData == null || data.hidesOnCompletedMissionUID == -1);
					}
					if (activeMissionMatch)
					{
						tryAdd = true;
					}
					else
					{
						if (data.activeOnCompletedMissionUID >= 0 && data.forceDuringMission)
						{
							MissionCompletedData completedData = Player.instance.GetMissionCompletedData(data.activeOnCompletedMissionUID);
							MissionCompletedData hiddenData2 = Player.instance.GetMissionCompletedData(data.hidesOnCompletedMissionUID);
							if (completedData != null && (hiddenData2 == null || data.hidesOnCompletedMissionUID == -1) && data.daysAfterMission + completedData.dayCompleted <= currentDay)
							{
								if (!AllowNPCAdd(npcDef, setup, npcsAdded, spawnPointNPCSetups))
								{
									continue;
								}
								chosenSetup = setup;
								if (!npcsAdded.Contains(npcDef))
								{
									npcsAdded.Add(npcDef);
								}
							}
						}
						if (data.activeOnActiveMissionUID == -1 && data.activeOnCompletedMissionUID == -1 && data.hidesOnCompletedMissionUID >= 0 && data.forceDuringMission && Player.instance.GetMissionCompletedData(data.hidesOnCompletedMissionUID) == null)
						{
							tryAdd = true;
						}
					}
					if (tryAdd && AllowNPCAdd(npcDef, setup, npcsAdded, spawnPointNPCSetups))
					{
						chosenSetup = setup;
						if (!npcsAdded.Contains(npcDef))
						{
							npcsAdded.Add(npcDef);
						}
					}
				}
				for (int l = 0; l < npcDef.spawnSetups.Count; l++)
				{
					NPCSpawnPointSetup temp = npcDef.spawnSetups[l];
					int swapIndex = Random.Range(l, npcDef.spawnSetups.Count);
					npcDef.spawnSetups[l] = npcDef.spawnSetups[swapIndex];
					npcDef.spawnSetups[swapIndex] = temp;
				}
				for (int m = 0; m < npcDef.spawnSetups.Count; m++)
				{
					if (npcDef.spawnSetups[m].id != spawnPointNPC.spawnSetupId)
					{
						continue;
					}
					NPCSpawnPointSetup setup2 = npcDef.spawnSetups[m];
					bool timeMatches2 = (setup2.timeOfDay == TimeOfDay.Night) ? !isDayTime : (setup2.timeOfDay != TimeOfDay.Day || isDayTime);
					if (!timeMatches2 || setup2.npcData.forceDuringMission || setup2.activatesManually)
					{
						continue;
					}
					CityNPCData data2 = setup2.npcData;
					if (data2.hidesOnCompletedMissionUID >= 0 && Player.instance.GetMissionCompletedData(data2.hidesOnCompletedMissionUID) != null)
					{
						continue;
					}
					if (data2.hidesAfterTournamentDef != null && Player.instance.GetTournamentCompletedData(data2.tournamentDef) != null)
					{
						continue;
					}
					if (data2.activeOnActiveMissionUID == -1 && data2.activeOnCompletedMissionUID == -1)
					{
						if (!AllowNPCAdd(npcDef, setup2, npcsAdded, spawnPointNPCSetups))
						{
							continue;
						}
						chosenSetup = setup2;
						if (!npcsAdded.Contains(npcDef))
						{
							npcsAdded.Add(npcDef);
						}
					}
					MissionData missionData2 = Player.instance.GetMissionData(data2.activeOnActiveMissionUID);
					if (missionData2 != null && data2.activeOnActiveMissionUID >= 0)
					{
						if (!AllowNPCAdd(npcDef, setup2, npcsAdded, spawnPointNPCSetups))
						{
							continue;
						}
						chosenSetup = setup2;
						if (!npcsAdded.Contains(npcDef))
						{
							npcsAdded.Add(npcDef);
						}
					}
					MissionCompletedData completedData2 = Player.instance.GetMissionCompletedData(data2.activeOnCompletedMissionUID);
					if (completedData2 != null && data2.activeOnCompletedMissionUID >= 0 && data2.daysAfterMission + completedData2.dayCompleted <= currentDay)
					{
						if (!AllowNPCAdd(npcDef, setup2, npcsAdded, spawnPointNPCSetups))
						{
							continue;
						}
						chosenSetup = setup2;
						if (!npcsAdded.Contains(npcDef))
						{
							npcsAdded.Add(npcDef);
						}
					}
					if (data2.tournamentDef != null)
					{
						TournamentCompletedData tournamentData = Player.instance.GetTournamentCompletedData(data2.tournamentDef);
						if (tournamentData != null && data2.daysAfterTournament + tournamentData.dayCompleted <= currentDay && AllowNPCAdd(npcDef, setup2, npcsAdded, spawnPointNPCSetups))
						{
							chosenSetup = setup2;
							if (!npcsAdded.Contains(npcDef))
							{
								npcsAdded.Add(npcDef);
							}
						}
					}
				}
				if (chosenSetup != null)
				{
					SpawnPointNPCSetup spawnPointNPCSetup = new SpawnPointNPCSetup();
					spawnPointNPCSetup.npc = npcDef;
					spawnPointNPCSetup.position = spawnPoint.transform.position;
					spawnPointNPCSetup.spawnPointNPC = spawnPointNPC;
					spawnPointNPCSetup.npcSpawnPointSetup = chosenSetup;
					spawnPointNPCSetup.nearestPathNode = spawnPoint.nearestPathNode;
					spawnPointNPCSetups.Add(spawnPointNPCSetup);
				}
			}
		}
		for (int n = 0; n < spawnPointNPCSetups.Count; n++)
		{
			SpawnPointNPCSetup npcSetup = spawnPointNPCSetups[n];
			CreatedNPC createdNPC = GetPreviouslyCreatedNPC(npcSetup.npc);
			GameObject npcObj;
			CityNPC cityNPC;
			bool reused = false;
			if (createdNPC != null && createdNPC.npcObj != null)
			{
				npcObj = createdNPC.npcObj;
				cityNPC = npcObj.GetComponent<CityNPC>();
				if (cityNPC.spawnSetupName.Equals(npcSetup.npcSpawnPointSetup.invalidAfterSpawnSetup))
				{
					continue;
				}
				createdNPC.willRespawn = true;
				createdNPC.UpdateNearestNode(npcSetup.nearestPathNode);
				reused = true;
				createdNPC.spawnGroup = this;
			}
			else
			{
				npcObj = new GameObject(npcSetup.npc.name);
				cityNPC = npcObj.AddComponent<CityNPC>();
				cityNPC.flipCharacter = npcSetup.spawnPointNPC.flipCharacter;
			}
			npcObj.transform.position = npcSetup.position;
			npcObj.transform.parent = npcHolder;
			cityNPC.character = npcSetup.npc.characterType;
			cityNPC.npcData.Clear();
			cityNPC.npcData.Add(npcSetup.npcSpawnPointSetup.npcData);
			cityNPC.spawnSetupName = npcSetup.npcSpawnPointSetup.name;
			if (npcSetup.npcSpawnPointSetup.disablesGameObject)
			{
				cityNPC.npcData[0].disablesGameObject = npcSetup.spawnPointNPC.disablesGameObject;
			}
			else
			{
				cityNPC.npcData[0].disablesGameObject = null;
			}
			cityNPC.npcData[0].movesAfterConversation = npcSetup.npcSpawnPointSetup.movesAfterConversation;
			if (npcSetup.npcSpawnPointSetup.movesAfterConversation)
			{
				cityNPC.npcData[0].moveToPosition = npcSetup.spawnPointNPC.moveToPosition;
			}
			else
			{
				cityNPC.npcData[0].moveToPosition = null;
			}
			if (npcSetup.nearestPathNode != null)
			{
				npcSetup.nearestPathNode.SetForceStop(true);
			}
			if (!reused)
			{
				spawnGroupMaster.npcsCreated.Add(new CreatedNPC(npcObj, cityNPC.npcDef, npcSetup.nearestPathNode, this));
			}
		}
		ClearPreviouslyCreatedSpawns(false);
	}

	private bool AllowNPCAdd(NPCDefinition npcDef, NPCSpawnPointSetup npcSpawnPointSetup, List<NPCDefinition> npcsAdded, List<SpawnPointNPCSetup> spawnPointNPCSetups)
	{
		if (!npcsAdded.Contains(npcDef))
		{
			return true;
		}
		if (npcDef.characterType == CharacterName.Dog)
		{
			return true;
		}
		bool result = false;
		int index = -1;
		for (int i = 0; i < spawnPointNPCSetups.Count; i++)
		{
			if (spawnPointNPCSetups[i].npcSpawnPointSetup.invalidAfterSpawnSetup.Equals(npcSpawnPointSetup.name))
			{
				index = i;
				result = true;
			}
		}
		if (index >= 0)
		{
			spawnPointNPCSetups.RemoveAt(index);
		}
		return result;
	}
}
