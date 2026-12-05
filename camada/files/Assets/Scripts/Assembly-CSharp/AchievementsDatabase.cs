using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class AchievementsDatabase : ScriptableObject
{
	[SerializeField]
	public List<AchievementData> achievements = new List<AchievementData>();

	private static List<string> reportedAchievements = new List<string>();

	public void ResetAchievements()
	{
		foreach (AchievementData achievement in achievements)
		{
			SaveUtility.SetInt(achievement.id.ToString(), 0, false);
			SaveUtility.SetInt(achievement.id.ToString() + "_PROGRESS", 0, false);
		}
	}

	public AchievementData AchievementDataForId(string achievementId)
	{
		foreach (AchievementData achievement in achievements)
		{
			if (achievement.id.ToLower() == achievementId.ToLower())
			{
				return achievement;
			}
		}
		return null;
	}

	public string AchievementNameForId(string achievementId)
	{
		return AchievementDataForId(achievementId).id;
	}

	public string AchievementTitleForId(string achievementId)
	{
		return AchievementDataForId(achievementId).title;
	}

	public string AchievementTextForId(string achievementId)
	{
		return AchievementDataForId(achievementId).description;
	}

	public string AchievementIconForId(string achievementId)
	{
		return AchievementDataForId(achievementId).icon;
	}

	public string GetPlayGameServicesID(string achievementId)
	{
		return AchievementDataForId(achievementId).playID;
	}

	public bool IsAchievementUnlocked(string achievemntId)
	{
		return SaveUtility.GetInt(achievemntId, 0) == 1;
	}

	public static void UnlockAchievementId(string achievementId, int amount = 0, float bannerDelay = 0f)
	{
		if (reportedAchievements.Contains(achievementId) && !GameManager.instance.achievementsDatabase.AchievementDataForId(achievementId).reportProgress)
		{
			return;
		}
		AchievementData achievementData = GameManager.instance.achievementsDatabase.AchievementDataForId(achievementId);
		if (achievementData == null)
		{
			return;
		}
		if (achievementData.reportProgress)
		{
			int num = SaveUtility.GetInt(achievementId.ToString() + "_PROGRESS");
			SaveUtility.SetInt(achievementId.ToString() + "_PROGRESS", num + amount, false);
			float num2 = Mathf.Min(100f, (float)(num + amount) / (float)achievementData.amountNeeded * 100f);
			if (!(num2 >= 100f) || reportedAchievements.Contains(achievementId))
			{
				return;
			}
		}
		if (SaveUtility.GetInt(achievementId) != 1)
		{
			SaveUtility.SetInt(achievementId, 1, false);
			AchievementBanner.instance.DisplayAchievementID(achievementId, bannerDelay);
		}
		reportedAchievements.Add(achievementId);
	}

	public static void ReportAchievementId(string achievementId, double progress)
	{
	}

	public void ReportAllUnlockedAchievements()
	{
	}

	public void UnlockAllAchievements()
	{
		foreach (AchievementData achievement in achievements)
		{
			UnlockAchievementId(achievement.id, 0, 0f);
		}
	}
}
