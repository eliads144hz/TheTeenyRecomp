using System;
using System.Collections.Generic;

[Serializable]
public class TournamentRoundFigureData
{
	public int characterUID;

	public int level;

	public List<int> abilityUIDs = new List<int>();

	public List<int> selectedRewards = new List<int>();

	public int hitPoints;

	public int attack;

	public int speed;

	public int luck;

	public int dodge;

	public int shinyRank;

	public int modChipUID;
}
