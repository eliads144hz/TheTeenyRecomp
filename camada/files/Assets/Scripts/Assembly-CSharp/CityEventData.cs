using System;
using UnityEngine;

[Serializable]
public class CityEventData
{
	public string guid;

	public int activeOnCompletedMissionUID;

	public int hidesOnCompletedMissionUID;

	public int completesMissionUID;

	public Conversation initialConversation;

	public Conversation activeConversation;

	public Conversation missionCompleteConversation;

	public TournamentDefinition activatesTournament;

	public bool hidesChildrenWhenInvalid;

	public bool disablesGameObject;

	public GameObject disabledGameObject;

	public string activatesScene;
}
