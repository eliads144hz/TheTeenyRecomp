using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class LevelTable : ScriptableObject
{
	private static Dictionary<CharacterStatGrowth, Roll> statGrowths = new Dictionary<CharacterStatGrowth, Roll>
	{
		{
			CharacterStatGrowth.None,
			new Roll(0, 6, 0)
		},
		{
			CharacterStatGrowth.Slow,
			new Roll(1, 2, -1)
		},
		{
			CharacterStatGrowth.Medium,
			new Roll(1, 2, 0)
		},
		{
			CharacterStatGrowth.Fast,
			new Roll(2, 2, 0)
		}
	};

	[HideInInspector]
	public int nextRewardId;

	public List<LevelData> levelData = new List<LevelData>
	{
		new LevelData()
	};

	public int levelOffset;

	public bool isManual;

	public int baseXP = 10;

	public float exponent = 1.5f;

	public float divider = 1f;

	public CharacterStatGrowth hitPointsGrowth;

	public CharacterStatGrowth attackGrowth;

	public CharacterStatGrowth speedGrowth;

	public CharacterStatGrowth luckGrowth;

	public CharacterStatGrowth dodgeGrowth;

	public List<LevelUpReward> hitPointsUpgradeRewards = new List<LevelUpReward>();

	public List<LevelUpReward> attackUpgradeRewards = new List<LevelUpReward>();

	public List<LevelUpReward> speedUpgradeRewards = new List<LevelUpReward>();

	public List<LevelUpReward> luckUpgradeRewards = new List<LevelUpReward>();

	public List<LevelUpReward> dodgeUpgradeRewards = new List<LevelUpReward>();

	public List<LevelUpReward> miscRewards = new List<LevelUpReward>();

	public List<string> miscRewardsKeys = new List<string>();

	public int maxLevel
	{
		get
		{
			return levelData.Count;
		}
	}

	public LevelData GetDataForLevel(int level)
	{
		int index = level - 1;
		if (index >= 0 && index < levelData.Count)
		{
			return levelData[index];
		}
		return null;
	}

	public int GetLevelByXP(int xp)
	{
		if (xp < baseXP)
		{
			xp = baseXP;
		}
		if (levelData[levelData.Count - 1].xpStart <= xp)
		{
			return levelData.Count;
		}
		if (isManual)
		{
			return levelData.Find((LevelData obj) => xp >= obj.xpStart && xp < obj.xpToNextLevel).level;
		}
		return (int)Mathf.Pow((float)xp * divider / (float)baseXP, 1f / exponent);
	}

	public int GetXPByLevel(int level)
	{
		if (level < 1 || level > maxLevel)
		{
			return 0;
		}
		if (isManual)
		{
			return levelData[level - 1].xpStart;
		}
		return (int)((float)baseXP * Mathf.Pow(level, exponent) / divider);
	}

	public int GetGrowthRoll(CharacterStatGrowth growth)
	{
		return statGrowths[growth].RollDie();
	}

	public LevelUpReward GetRewardById(int rewardId)
	{
		for (int i = 0; i < levelData.Count; i++)
		{
			List<LevelUpReward> rewards = levelData[i].rewards;
			for (int j = 0; j < rewards.Count; j++)
			{
				if (rewards[j].uid.Equals(rewardId))
				{
					return rewards[j];
				}
			}
		}
		LevelUpReward reward = hitPointsUpgradeRewards.Find((LevelUpReward x) => x.uid == rewardId);
		if (reward == null)
		{
			reward = attackUpgradeRewards.Find((LevelUpReward x) => x.uid == rewardId);
			if (reward == null)
			{
				reward = speedUpgradeRewards.Find((LevelUpReward x) => x.uid == rewardId);
				if (reward == null)
				{
					reward = luckUpgradeRewards.Find((LevelUpReward x) => x.uid == rewardId);
					if (reward == null)
					{
						reward = dodgeUpgradeRewards.Find((LevelUpReward x) => x.uid == rewardId);
						if (reward == null)
						{
							for (int k = 0; k < miscRewards.Count; k++)
							{
								if (miscRewards[k].uid.Equals(rewardId))
								{
									return miscRewards[k];
								}
							}
							return null;
						}
					}
				}
			}
		}
		return reward;
	}

	public LevelUpReward GetMiscReward(string key)
	{
		if (miscRewardsKeys.Contains(key))
		{
			return miscRewards[miscRewardsKeys.IndexOf(key)];
		}
		return null;
	}

	public List<LevelUpReward> GetAllRewardsByType(LevelUpRewardType type, bool includeMisc = true)
	{
		List<LevelUpReward> list = new List<LevelUpReward>();
		for (int i = 0; i < levelData.Count; i++)
		{
			list.AddRange(levelData[i].rewards.FindAll((LevelUpReward obj) => obj.type == LevelUpRewardType.AbilityUnlock));
		}
		if (type == LevelUpRewardType.StatUpgrade)
		{
			list.AddRange(hitPointsUpgradeRewards);
			list.AddRange(attackUpgradeRewards);
			list.AddRange(speedUpgradeRewards);
			list.AddRange(luckUpgradeRewards);
			list.AddRange(dodgeUpgradeRewards);
		}
		if (includeMisc)
		{
			for (int j = 0; j < miscRewards.Count; j++)
			{
				if (miscRewards[j].type.Equals(type))
				{
					list.Add(miscRewards[j]);
				}
			}
		}
		return list;
	}
}
