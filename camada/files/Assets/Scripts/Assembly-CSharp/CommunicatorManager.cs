using System;
using System.Collections;
using System.Diagnostics;
using UnityEngine;

public class CommunicatorManager : MonoBehaviour
{
	private Action<string> AnimationEvent__BackingField;

	public static CommunicatorManager _instance;

	public static CommunicatorManager instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new GameObject("CommunicatorManager").AddComponent<CommunicatorManager>();
				UnityEngine.Object.DontDestroyOnLoad(_instance);
				Player.instance.CharacterAdded += _instance.HandleCharacterAdded;
				Player.instance.CharacterRemoved += _instance.HandleCharacterRemoved;
				Player.instance.MissionCompleted += _instance.MissionCompleted;
				_instance.CheckAllCollectMissions();
			}
			return _instance;
		}
	}

	public event Action<string> AnimationEvent
	{
		add
		{
			AnimationEvent__BackingField = (Action<string>)Delegate.Combine(AnimationEvent__BackingField, value);
		}
		remove
		{
			AnimationEvent__BackingField = (Action<string>)Delegate.Remove(AnimationEvent__BackingField, value);
		}
	}

	public void FireAnimationEvent(string eventName)
	{
		if (AnimationEvent__BackingField != null)
		{
			AnimationEvent__BackingField(eventName);
		}
	}

	public void UpdateMissionWithTargetMessage(string message, int currentAmtIncrement = 1)
	{
		bool flag = false;
		for (int i = 0; i < Player.instance.activeMissions.Count; i++)
		{
			MissionData missionData = Player.instance.activeMissions[i];
			if (!missionData.active || missionData.completed)
			{
				continue;
			}
			Mission mission = GameManager.instance.communicatorDatabase.GetMission(missionData.uid);
			bool flag2 = ((mission.sideType != MissionSideType.Tournament || !(mission.tournamentDef != null)) ? mission.targetMsg.Equals(message) : mission.tournamentDef.tournamentName.Equals(message));
			if (flag2)
			{
				missionData.currentAmount += currentAmtIncrement;
				if (missionData.currentAmount >= mission.amountNeeded)
				{
					missionData.completed = true;
					if (mission.autoCollect)
					{
						AutoCollect(missionData.uid);
					}
				}
				Player.instance.UpdateMission(missionData.uid);
				flag = true;
			}
		}
		if (flag)
		{
			Player.instance.Save();
		}
	}

	private void AutoCollect(int missionUID)
	{
		if (Player.instance.GetMissionData(missionUID) != null)
		{
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_communicator_missions_collect", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
			StartCoroutine(CollectReward(missionUID));
		}
	}

	[DebuggerHidden]
	private IEnumerator CollectReward(int missionUID)
	{
		Mission mission = GameManager.instance.communicatorDatabase.GetMission(missionUID);
		if (mission.completionConvo != null && CityController.instance != null)
		{
			yield return CityController.instance.PlayConvo((Conversation)mission.completionConvo);
		}
		if (CityReward.instance != null)
		{
			CityReward.instance.ShowRewardForMission(missionUID);
		}
		Player.instance.CollectMission(missionUID, true);
		yield return new WaitForEndOfFrame();
	}

	public void CheckCollectMissionStatus(Mission mission, MissionData missionData)
	{
		missionData.completed = missionData.collectedUIDs.Count >= mission.collectUIDS.Count;
	}

	public void CheckBuyMissionStatus(Mission mission, MissionData missionData)
	{
		if (missionData.currentAmount >= mission.amountNeeded)
		{
			missionData.completed = true;
		}
	}

	public void HandleCharacterAdded(Character obj)
	{
		if (ShopController.instance != null)
		{
			CheckAllCollectMissions();
		}
	}

	public void HandleCharacterRemoved(Character obj)
	{
		CheckAllCollectMissions();
	}

	public void CheckAllCollectMissions()
	{
		for (int i = 0; i < Player.instance.activeMissions.Count; i++)
		{
			MissionData missionData = Player.instance.activeMissions[i];
			if (missionData != null)
			{
				Mission mission = GameManager.instance.communicatorDatabase.GetMission(missionData.uid);
				if (mission != null)
				{
					if (mission.sideType == MissionSideType.Collect)
					{
						CheckCollectMissionStatus(mission, missionData);
					}
					if (mission.sideType == MissionSideType.Buy)
					{
						CheckBuyMissionStatus(mission, missionData);
					}
				}
			}
		}
	}

	public void CheckAllMissions()
	{
		CheckAllCollectMissions();
	}

	public void MissionCompleted(int missionUID)
	{
		Mission mission = GameManager.instance.communicatorDatabase.GetMission(missionUID);
		if (mission != null && !string.IsNullOrEmpty(mission.completionAnimation))
		{
			StartCoroutine(StartAnimationEvent(mission.completionAnimation));
		}
	}

	[DebuggerHidden]
	private IEnumerator StartAnimationEvent(string eventName)
	{
		while (DialogueTree.instance != null && DialogueTree.instance.gameObject.activeInHierarchy)
		{
			yield return new WaitForEndOfFrame();
		}
		FireAnimationEvent(eventName);
		yield return new WaitForEndOfFrame();
	}
}
