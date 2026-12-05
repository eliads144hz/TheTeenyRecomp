using System;
using System.Collections.Generic;

[Serializable]
public class TournamentRound
{
	public TournamentRoundType type;

	public int opponentDifficulty;

	public int opponentNPCIndex;

	public List<TournamentRoundFigureData> figures = new List<TournamentRoundFigureData>();

	public int xpReward;

	public int coinReward;

	public Conversation preBattleConversation;

	public string battleThemePath;

	public PlayerAIType playerAIType;

	public List<TournamentTofuData> tofuData = new List<TournamentTofuData>();
}
