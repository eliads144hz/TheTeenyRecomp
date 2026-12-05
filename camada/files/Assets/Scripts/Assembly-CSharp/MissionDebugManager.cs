using System.Collections.Generic;
using UnityEngine;

public class MissionDebugManager : MonoBehaviour
{
	public static MissionDebugManager instance;

	public int activeStoryMission;

	public List<int> activeSideMissions = new List<int>();

	public List<int> completedMissions = new List<int>();

	public List<TournamentDefinition> completedTournaments = new List<TournamentDefinition>();

	public bool debugOn;

	public static bool DebugOn
	{
		get
		{
			return false;
		}
	}

	private void Awake()
	{
	}

	public static bool HasMissionCompleted(int missionUID)
	{
		return false;
	}

	public static MissionCompletedData GetMissionCompletedData(int missionUID)
	{
		return null;
	}

	public static void AddMission(int missionUID)
	{
	}

	public static void CompleteMission(int missionUID)
	{
	}

	public static List<MissionData> ActiveMissions()
	{
		return null;
	}

	public static List<MissionCompletedData> CompletedMissions()
	{
		return null;
	}

	public static TournamentCompletedData GetTournamentCompletedData(TournamentDefinition tournamentDef)
	{
		return null;
	}
}
