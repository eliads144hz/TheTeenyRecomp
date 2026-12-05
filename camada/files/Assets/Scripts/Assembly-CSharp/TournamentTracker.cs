using UnityEngine;

public static class TournamentTracker
{
	private static int _lastRoundCompleted = -1;

	private static bool _isTournamentStarted;

	private static TournamentDefinition _activeTournament;

	public static int lastRoundCompleted
	{
		get
		{
			return _lastRoundCompleted;
		}
	}

	public static int currentRoundIndex
	{
		get
		{
			// Rounds are stored final-first: the first round played is the last entry.
			return _activeTournament.rounds.Count - 2 - _lastRoundCompleted;
		}
	}

	public static TournamentRound currentRound
	{
		get
		{
			return _activeTournament.rounds[currentRoundIndex];
		}
	}

	public static bool isTournamentActive
	{
		get
		{
			if (_activeTournament != null)
			{
				return _isTournamentStarted;
			}
			return false;
		}
	}

	public static bool isTournamentComplete
	{
		get
		{
			return _activeTournament.numRounds - 1 <= _lastRoundCompleted;
		}
	}

	public static bool isTournamentStarted
	{
		get
		{
			return _isTournamentStarted;
		}
	}

	public static TournamentDefinition activeTournament
	{
		get
		{
			return _activeTournament;
		}
	}

	public static void TrackTournament(TournamentDefinition definition)
	{
		if (definition == _activeTournament)
		{
			Debug.unityLogger.Log(LogType.Error, "This tournament is already being tracked");
			return;
		}
		_activeTournament = definition;
		_isTournamentStarted = false;
	}

	public static void StartTournament()
	{
		if (_activeTournament == null)
		{
			Debug.unityLogger.Log(LogType.Error, "There is no active tournament being tracked. Start tracking a tournament before starting it.");
			return;
		}
		if (_isTournamentStarted)
		{
			Debug.unityLogger.Log(LogType.Error, "Tournament is already started");
			return;
		}
		_isTournamentStarted = true;
	}

	public static void CompleteCurrentRound()
	{
		_lastRoundCompleted++;
	}

	public static void FinishTournament()
	{
		_activeTournament = null;
		_isTournamentStarted = false;
		_lastRoundCompleted = -1;
		Player.instance.HealActiveParty();
		Debug.unityLogger.Log(LogType.Log, "Active Tournament Ended");
	}
}
