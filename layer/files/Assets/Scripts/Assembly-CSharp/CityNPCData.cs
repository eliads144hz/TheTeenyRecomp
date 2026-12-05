using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class CityNPCData
{
	public string guid;

	public int activeOnCompletedMissionUID;

	public int activeOnActiveMissionUID;

	public int hidesOnCompletedMissionUID;

	public int daysAfterMission;

	public int daysAfterTournament;

	public int daysAfterMissionPlayAlternateConvo;

	public bool triggersEnteringCityScene;

	public bool requiresPreviousConvoPlayed;

	public bool requiresMissionItem;

	public bool requiresBattleCondition;

	public bool battleConditionsExtendIntoBattle;

	public bool alternateConvoAfterDays;

	public string requiredMissionItemName;

	public bool forceDuringMission;

	public bool poofsIn;

	public bool poofsOut;

	public bool movesAfterConversation;

	public int coinReward;

	public int xpReward;

	public GameObject disablesGameObject;

	public GameObject moveToPosition;

	public List<TournamentRoundFigureData> figures;

	public int teamSizeWeight1;

	public int teamSizeWeight2;

	public int teamSizeWeight3;

	public Conversation requiredConversation;

	public Conversation alternateConversation;

	public Conversation initialConversation;

	public Conversation activeConversation;

	public Conversation missionCompleteConversation;

	public List<Conversation> firstMessage;

	public List<Conversation> battleComplete;

	public List<Conversation> preBattleConversations;

	public List<NPCBattleCondition> battleConditions = new List<NPCBattleCondition>();

	public TournamentDefinition tournamentDef;

	public TournamentDefinition hidesAfterTournamentDef;
}
