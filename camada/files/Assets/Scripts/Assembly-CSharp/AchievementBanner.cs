using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using TMPro;
using DG.Tweening;
using UnityEngine;

public class AchievementBanner : MonoBehaviour
{
	private static List<string> AchievementQueue = new List<string>();

	public GameObject bannerGroup;

	public tk2dSprite iconSprite;

	public TextMeshPro titleText;

	public TextMeshPro descriptionText;

	private bool showingBanner;

	private bool queueStarted;

	private static AchievementBanner _instance;

	public static AchievementBanner instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = UnityEngine.Object.Instantiate(Resources.Load("Prefabs/GUI/AchievementsDisplayGroup") as GameObject).GetComponent<AchievementBanner>();
			}
			return _instance;
		}
	}

	private void Awake()
	{
		if (_instance != null)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	[DebuggerHidden]
	private IEnumerator StartAchievementQueue(float bannerDisplayDelay = 0f)
	{
		queueStarted = true;
		if (bannerDisplayDelay > 0f)
		{
			bannerGroup.transform.localPosition = new Vector3(0f, 200f, 0f);
			yield return new WaitForSeconds(bannerDisplayDelay);
		}
		while (AchievementQueue.Count >= 1)
		{
			if (!showingBanner)
			{
				AchievementData achievementData = GameManager.instance.achievementsDatabase.AchievementDataForId(AchievementQueue[0]);
				bannerGroup.transform.localPosition = new Vector3(0f, 200f, 0f);
				if (achievementData != null)
				{
					iconSprite.SetSprite(achievementData.icon);
					titleText.text = Language.Get(achievementData.id.ToUpper(), "ABILS,CHIPS,ACHVS,LDBS");
					descriptionText.text = Language.Get(achievementData.id.ToUpper() + "_DESC", "ABILS,CHIPS,ACHVS,LDBS");
				}
				GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_achievement", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
				showingBanner = true;
				bannerGroup.transform.DOLocalMove(Vector3.zero, 0.3f).SetDelay(0.02f).SetEase(Ease.OutSine).SetUpdate(UpdateType.Normal, true)
					.OnComplete(HideBanner);
			}
			yield return new WaitForEndOfFrame();
		}
		queueStarted = false;
		showingBanner = false;
		UnityEngine.Object.Destroy(base.gameObject);
		yield return new WaitForEndOfFrame();
	}

	// <CheckAfterTweensCleared>m__0 and <StartAchievementQueue>c__Iterator0.<>m__0 have the same body.
	private void HideBanner()
	{
		bannerGroup.transform.DOLocalMove(new Vector3(0f, 200f, 0f), 0.3f).SetDelay(3f).SetUpdate(UpdateType.Normal, true)
			.OnComplete(delegate
			{
				showingBanner = false;
				AchievementQueue.RemoveAt(0);
			});
	}

	public void CheckAfterTweensCleared()
	{
		if (showingBanner && AchievementQueue.Count > 0)
		{
			bannerGroup.transform.DOLocalMove(Vector3.zero, 0.3f).SetDelay(0.02f).SetEase(Ease.OutSine).SetUpdate(UpdateType.Normal, true)
				.OnComplete(HideBanner);
		}
	}

	public void DisplayAchievementID(string achievementID, float bannerDisplayDelay = 0f)
	{
		AchievementQueue.Add(achievementID);
		if (!queueStarted)
		{
			StartCoroutine("StartAchievementQueue", bannerDisplayDelay);
		}
	}

	public static bool InstanceAvailable()
	{
		return _instance != null;
	}
}
