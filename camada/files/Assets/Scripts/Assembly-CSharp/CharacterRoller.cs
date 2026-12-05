using System.Collections.Generic;
using UnityEngine;

public static class CharacterRoller
{
	private static int maxChallengeModeHealth = 80;

	public static CharacterData RollCharacterData(CharacterDefinition charDef, int uid, int characterUID, int level)
	{
		CharacterData characterData = new CharacterData();
		characterData.uid = uid;
		characterData.characterUID = characterUID;
		characterData.level = level;
		characterData.hitPoints = charDef.baseHitPoints;
		characterData.attack = charDef.baseAttack;
		characterData.speed = charDef.baseSpeed;
		characterData.luck = charDef.baseLuck;
		characterData.dodge = charDef.baseDodge;
		characterData.selectedRewards.Clear();
		characterData.abilityUIDs.Clear();
		for (int i = 0; i < 2; i++)
		{
			characterData.abilityUIDs.Add(charDef.abilitySlots[i].abilityId);
		}
		List<LevelUpReward> list = new List<LevelUpReward>();
		int hitPointsTier = 0;
		int attackTier = 0;
		int speedTier = 0;
		int luckTier = 0;
		int dodgeTier = 0;
		int num = 1;
		int lastStat = -1;
		while (num < characterData.level)
		{
			num++;
			LevelData dataForLevel = charDef.levelTable.GetDataForLevel(num);
			int count = dataForLevel.rewards.Count;
			for (int j = 0; j < count; j++)
			{
				if (dataForLevel.rewards[j].isForced)
				{
					list.Add(dataForLevel.rewards[j]);
				}
			}
			if (list.Count == 0 && dataForLevel.fillWithStats)
			{
				List<int> list2 = new List<int>();
				list2.Add(0);
				list2.Add(1);
				list2.Add(3);
				list2.Add(4);
				for (int k = characterData.selectedRewards.Count - 1; k >= 0; k--)
				{
					LevelUpReward rewardById = charDef.levelTable.GetRewardById(characterData.selectedRewards[k]);
					if (rewardById.type == LevelUpRewardType.StatUpgrade)
					{
						list2.Remove((int)rewardById.statType);
						break;
					}
				}
				while (list.Count < 3 && list2.Count > 0)
				{
					int index = Random.Range(0, list2.Count);
					int num2 = list2[index];
					list2.RemoveAt(index);
					if (num2 == lastStat)
					{
						continue;
					}
					LevelTable levelTable = charDef.levelTable;
					switch ((CharacterStatType)num2)
					{
					case CharacterStatType.HitPoints:
						if (levelTable.hitPointsUpgradeRewards.Count > hitPointsTier && characterData.hitPoints < charDef.maxHitPoints - charDef.baseHitPointsOffset)
						{
							list.Add(levelTable.hitPointsUpgradeRewards[hitPointsTier]);
						}
						break;
					case CharacterStatType.Attack:
						if (levelTable.attackUpgradeRewards.Count > attackTier && characterData.attack < charDef.maxAttack - charDef.baseAttackOffset)
						{
							list.Add(levelTable.attackUpgradeRewards[attackTier]);
						}
						break;
					case CharacterStatType.Speed:
						if (levelTable.speedUpgradeRewards.Count > speedTier && characterData.speed < charDef.maxSpeed - charDef.baseSpeedOffset)
						{
							list.Add(levelTable.speedUpgradeRewards[speedTier]);
						}
						break;
					case CharacterStatType.Luck:
						if (levelTable.luckUpgradeRewards.Count > luckTier && characterData.luck < charDef.maxLuck - charDef.baseLuckOffset)
						{
							list.Add(levelTable.luckUpgradeRewards[luckTier]);
						}
						break;
					case CharacterStatType.Dodge:
						if (levelTable.dodgeUpgradeRewards.Count > dodgeTier && characterData.dodge < charDef.maxDodge - charDef.baseDodgeOffset)
						{
							list.Add(levelTable.dodgeUpgradeRewards[dodgeTier]);
						}
						break;
					default:
						return characterData;
					}
				}
			}
			if (list.Count < 1)
			{
				Debug.Log("No rewards add for Level " + num);
			}
			else
			{
				LevelUpReward levelUpReward = list[Random.Range(0, list.Count)];
				characterData.selectedRewards.Add(levelUpReward.uid);
				if (levelUpReward.type == LevelUpRewardType.StatUpgrade)
				{
					switch (levelUpReward.statType)
					{
					case CharacterStatType.HitPoints:
						characterData.hitPoints += Mathf.Min(levelUpReward.statValueInt, charDef.maxHitPoints - charDef.baseHitPointsOffset - characterData.hitPoints);
						hitPointsTier++;
						break;
					case CharacterStatType.Attack:
						characterData.attack += Mathf.Min(levelUpReward.statValueInt, charDef.maxAttack - charDef.baseAttackOffset - characterData.attack);
						attackTier++;
						break;
					case CharacterStatType.Speed:
						characterData.speed += Mathf.Min(levelUpReward.statValueInt, charDef.maxSpeed - charDef.baseSpeedOffset - characterData.speed);
						speedTier++;
						break;
					case CharacterStatType.Luck:
						characterData.luck += Mathf.Min(levelUpReward.statValueInt, charDef.maxLuck - charDef.baseLuckOffset - characterData.luck);
						luckTier++;
						break;
					case CharacterStatType.Dodge:
						characterData.dodge += Mathf.Min(levelUpReward.statValueInt, charDef.maxDodge - charDef.baseDodgeOffset - characterData.dodge);
						dodgeTier++;
						break;
					}
					lastStat = (int)levelUpReward.statType;
				}
				else if (levelUpReward.type == LevelUpRewardType.AbilityUnlock)
				{
					characterData.abilityUIDs.Add(charDef.abilitySlots.GetLastItem().abilityId);
				}
			}
			list.Clear();
		}
		characterData.lastRewardLevel = characterData.level;
		characterData.hitPointsTier = hitPointsTier;
		characterData.attackTier = attackTier;
		characterData.speedTier = speedTier;
		characterData.luckTier = luckTier;
		characterData.dodgeTier = dodgeTier;
		return characterData;
	}

	public static CharacterData RollCharacterDataChallengeMode(CharacterDefinition charDef, int uid, int characterUID, int level, bool hardMode = false)
	{
		CharacterData characterData = new CharacterData();
		characterData.uid = uid;
		characterData.characterUID = characterUID;
		characterData.level = level;
		characterData.hitPoints = charDef.baseHitPoints;
		characterData.attack = charDef.baseAttack;
		characterData.speed = charDef.baseSpeed;
		characterData.luck = charDef.baseLuck;
		characterData.dodge = charDef.baseDodge;
		characterData.selectedRewards.Clear();
		characterData.abilityUIDs.Clear();
		for (int i = 0; i < 2; i++)
		{
			characterData.abilityUIDs.Add(charDef.abilitySlots[i].abilityId);
		}
		List<LevelUpReward> list = new List<LevelUpReward>();
		int hitPointsTier = 0;
		int attackTier = 0;
		int speedTier = 0;
		int luckTier = 0;
		int dodgeTier = 0;
		int lastStat = -1;
		int num = 1;
		while (num < characterData.level)
		{
			num++;
			LevelData dataForLevel = charDef.levelTable.GetDataForLevel(num);
			int count = dataForLevel.rewards.Count;
			for (int j = 0; j < count; j++)
			{
				if (dataForLevel.rewards[j].isForced)
				{
					list.Add(dataForLevel.rewards[j]);
				}
			}
			if (list.Count == 0 && dataForLevel.fillWithStats)
			{
				List<int> list2 = new List<int>();
				list2.Add(0);
				list2.Add(1);
				list2.Add(3);
				list2.Add(4);
				List<int> list3 = new List<int>();
				list3.Add(30);
				list3.Add(30);
				list3.Add(20);
				list3.Add(20);
				for (int k = characterData.selectedRewards.Count - 1; k >= 0; k--)
				{
					LevelUpReward rewardById = charDef.levelTable.GetRewardById(characterData.selectedRewards[k]);
					if (rewardById.type == LevelUpRewardType.StatUpgrade)
					{
						int index = list2.IndexOf((int)rewardById.statType);
						list2.RemoveAt(index);
						list3.RemoveAt(index);
						break;
					}
				}
				while (list.Count < 3 && list2.Count > 0)
				{
					int index2 = BiasedRandom(list3.ToArray());
					int num2 = list2[index2];
					list2.RemoveAt(index2);
					list3.RemoveAt(index2);
					if (num2 == lastStat)
					{
						continue;
					}
					LevelTable levelTable = charDef.levelTable;
					switch ((CharacterStatType)num2)
					{
					case CharacterStatType.HitPoints:
						if (levelTable.hitPointsUpgradeRewards.Count > hitPointsTier && characterData.hitPoints < (hardMode ? maxChallengeModeHealth : charDef.maxHitPoints) - charDef.baseHitPointsOffset)
						{
							list.Add(levelTable.hitPointsUpgradeRewards[hitPointsTier]);
						}
						break;
					case CharacterStatType.Attack:
						if (levelTable.attackUpgradeRewards.Count > attackTier && characterData.attack < charDef.maxAttack - charDef.baseAttackOffset)
						{
							list.Add(levelTable.attackUpgradeRewards[attackTier]);
						}
						break;
					case CharacterStatType.Speed:
						if (levelTable.speedUpgradeRewards.Count > speedTier && characterData.speed < charDef.maxSpeed - charDef.baseSpeedOffset)
						{
							list.Add(levelTable.speedUpgradeRewards[speedTier]);
						}
						break;
					case CharacterStatType.Luck:
						if (levelTable.luckUpgradeRewards.Count > luckTier && characterData.luck < charDef.maxLuck - charDef.baseLuckOffset)
						{
							list.Add(levelTable.luckUpgradeRewards[luckTier]);
						}
						break;
					case CharacterStatType.Dodge:
						if (levelTable.dodgeUpgradeRewards.Count > dodgeTier && characterData.dodge < charDef.maxDodge - charDef.baseDodgeOffset)
						{
							list.Add(levelTable.dodgeUpgradeRewards[dodgeTier]);
						}
						break;
					default:
						return characterData;
					}
				}
			}
			if (list.Count < 1)
			{
				Debug.Log("No rewards add for Level " + num);
			}
			else
			{
				LevelUpReward levelUpReward = list[Random.Range(0, list.Count)];
				characterData.selectedRewards.Add(levelUpReward.uid);
				if (levelUpReward.type == LevelUpRewardType.StatUpgrade)
				{
					switch (levelUpReward.statType)
					{
					case CharacterStatType.HitPoints:
						characterData.hitPoints += Mathf.Min(levelUpReward.statValueInt, charDef.maxHitPoints - charDef.baseHitPointsOffset - characterData.hitPoints);
						hitPointsTier++;
						break;
					case CharacterStatType.Attack:
						characterData.attack += Mathf.Min(levelUpReward.statValueInt, charDef.maxAttack - charDef.baseAttackOffset - characterData.attack);
						attackTier++;
						break;
					case CharacterStatType.Speed:
						characterData.speed += Mathf.Min(levelUpReward.statValueInt, charDef.maxSpeed - charDef.baseSpeedOffset - characterData.speed);
						speedTier++;
						break;
					case CharacterStatType.Luck:
						characterData.luck += Mathf.Min(levelUpReward.statValueInt, charDef.maxLuck - charDef.baseLuckOffset - characterData.luck);
						luckTier++;
						break;
					case CharacterStatType.Dodge:
						characterData.dodge += Mathf.Min(levelUpReward.statValueInt, charDef.maxDodge - charDef.baseDodgeOffset - characterData.dodge);
						dodgeTier++;
						break;
					}
					lastStat = (int)levelUpReward.statType;
				}
				else if (levelUpReward.type == LevelUpRewardType.AbilityUnlock)
				{
					characterData.abilityUIDs.Add(charDef.abilitySlots.GetLastItem().abilityId);
				}
			}
			list.Clear();
		}
		characterData.hitPointsTier = hitPointsTier;
		characterData.lastRewardLevel = characterData.level;
		characterData.attackTier = attackTier;
		characterData.speedTier = speedTier;
		characterData.luckTier = luckTier;
		characterData.dodgeTier = dodgeTier;
		return characterData;
	}

	public static int BiasedRandom(int[] chances)
	{
		int num = Sum(chances);
		int num2 = ((num != 0) ? Random.Range(0, num + 1) : 0);
		for (int i = 0; i < chances.Length; i++)
		{
			if (num2 < chances[i])
			{
				return i;
			}
			num2 -= chances[i];
		}
		return chances.Length - 1;
	}

	public static int Sum(params int[] values)
	{
		int num = 0;
		for (int i = 0; i < values.Length; i++)
		{
			num += values[i];
		}
		return num;
	}

	public static int RandomRange(int min, int max)
	{
		if (min == max)
		{
			return min;
		}
		return Random.Range(min, max + 1);
	}
}
