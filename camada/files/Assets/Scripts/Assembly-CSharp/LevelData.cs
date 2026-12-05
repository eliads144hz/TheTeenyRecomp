using System;
using System.Collections.Generic;

[Serializable]
public class LevelData
{
	public int level;

	public int xpStart;

	public int xpToNextLevel;

	public List<LevelUpReward> rewards = new List<LevelUpReward>();

	public bool fillWithStats;
}
