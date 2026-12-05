using System.Collections;
using System.Diagnostics;
using UnityEngine;

public class HoodedHoodEncounters : MonoBehaviour
{
	public EncounterGroup petshopTournament;

	public EncounterGroup shadyTournament;

	public EncounterGroup beachTournament;

	public EncounterGroup uptownTournament;

	public EncounterGroup jailTournament;

	public EncounterGroup finalTournament;

	private void Awake()
	{
		StartCoroutine("CheckForUnplayedHoodedHoodConvo");
	}

	public Vector3 GetHoodPositionForName(string convoName)
	{
		EncounterGroup group;
		if (convoName.Equals("CONVO_HoodedHood_afterpetstore"))
		{
			group = petshopTournament;
		}
		else if (convoName.Equals("CONVO_HOOD_AFTER2NDTOURNY1"))
		{
			group = shadyTournament;
		}
		else if (convoName.Equals("CONVO_HOOD_AFTER3RDTOURNY"))
		{
			group = beachTournament;
		}
		else if (convoName.Equals("CONVO_HOOD_AFTERJAIL"))
		{
			group = jailTournament;
		}
		else
		{
			if (!convoName.Equals("CONVO_GAMEEND"))
			{
				return CityController.instance.cityCharacter.transform.position + new Vector3(-0.2f, 0.088f, -0.3f);
			}
			group = finalTournament;
		}
		return group.Hoodedhood.transform.position;
	}

	private void PositionRobinForEncounter(EncounterGroup encounterGroup)
	{
		CityCharacter character = CityController.instance.cityCharacter;
		character.transform.position = encounterGroup.Robin.transform.position;
		CityController.instance.cameraHolder.position = CityController.instance.cityCharacter.transform.position;
		if (encounterGroup.Robin.transform.localScale.x == -1f)
		{
			CityController.instance.cityCharacter.animator.isFlipped = true;
		}
		else
		{
			CityController.instance.cityCharacter.animator.isFlipped = false;
		}
		CityController.instance.cityCharacter.UpdateStartNode();
	}

	[DebuggerHidden]
	private IEnumerator CheckForUnplayedHoodedHoodConvo()
	{
		yield return new WaitForEndOfFrame();
		for (int i = 0; i < Player.instance.completedMissions.Count; i++)
		{
			int uid = Player.instance.completedMissions[i].uid;
			Mission mission = GameManager.instance.communicatorDatabase.GetMission(uid);
			if (!(mission != null) || mission.type != MissionType.Story || !(mission.completionConvo != null) || SaveUtility.GetInt("GAME_PLAYED_" + mission.completionConvo.name) != 0)
			{
				continue;
			}
			switch (uid)
			{
			case 8:
				PositionRobinForEncounter(petshopTournament);
				break;
			case 13:
				PositionRobinForEncounter(shadyTournament);
				break;
			case 18:
				PositionRobinForEncounter(beachTournament);
				break;
			case 20:
				PositionRobinForEncounter(uptownTournament);
				break;
			case 36:
				PositionRobinForEncounter(jailTournament);
				break;
			case 37:
				PositionRobinForEncounter(finalTournament);
				break;
			}
		}
		yield return new WaitForEndOfFrame();
	}
}
