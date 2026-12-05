using System;
using UnityEngine;

public class SocialSystem : MonoBehaviour
{
	private static Action<bool> OnDisplayAchievementsUnavailable__BackingField;

	private static Action<bool> OnDisplayLeaderboardsUnavailable__BackingField;

	private static Action<bool> OnDisplayCNMoreGamesUnavailable__BackingField;

	private static Action<bool> UserAuthenticated__BackingField;

	public static event Action<bool> OnDisplayAchievementsUnavailable
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event Action<bool> OnDisplayLeaderboardsUnavailable
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event Action<bool> OnDisplayCNMoreGamesUnavailable
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event Action<bool> UserAuthenticated
	{
		add
		{
		}
		remove
		{
		}
	}

	public static void OpenIAPWarning()
	{
	}

	public static void DisplayItunesProduct(string productID)
	{
	}

	public static void DisplayTOUPP(string header, string msg, string button1, string button2, string accept)
	{
	}

	public static void GetLocale()
	{
	}

	public static void DisplayTOUPP()
	{
	}

	public static void OpenPrivacyPolicy()
	{
	}

	public static void OpenTermsOfUse()
	{
	}

	public static void DisplayRateThisGame()
	{
	}

	public static bool DisplayMoreCNGames()
	{
		return false;
	}

	public bool isGameCenterAvailable()
	{
		return false;
	}

	public static bool IsUserAuthenticated()
	{
		return false;
	}

	public static void AuthenticateUser(bool isAtBootUp)
	{
	}

	private static void ProcessAuthentication(bool success)
	{
	}

	public static void ShowAchievementsUI()
	{
	}

	public static void ReportScore(string id, int score)
	{
	}
}
