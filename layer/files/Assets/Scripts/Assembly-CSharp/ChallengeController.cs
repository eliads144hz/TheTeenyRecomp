using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class ChallengeController : MonoBehaviour
{
	public bool useTestMode;

	public ChallengeModeType testMode;

	public Camera guiCamera;

	public Transform dialogueSystemParent;

	public DialogueTree dialogueSystem;

	public CityReward cityReward;

	public tk2dSlicedSpriteHelper rankFillSprite;

	public tk2dUIItem easyButton;

	public tk2dUIItem hardButton;

	public GameObject exitButton;

	public GameObject towerButton;

	public GameObject looseChangeGroup;

	public GameObject rankBar;

	public TextMeshPro playerCoins;

	public TextMeshPro rankNumber;

	public TextMeshPro rankName;

	public TextMeshPro coinReward;

	public TextMeshPro justicePointsReward;

	public TextMeshPro hardBonusText;

	public TextMeshPro consecutiveBonusReward;

	public TextMeshPro consecutiveBonusText;

	public GameObject rewardBox;

	public GameObject rewardBoxNextBtn;

	public GameObject rewardBoxHardNoBonus;

	public GameObject rewardBoxHardBonus;

	public GameObject rewardBoxConsecutiveNoBonus;

	public GameObject rewardBoxConsecutiveBonus;

	public tk2dSprite rankBadgeSprite;

	public tk2dSprite rankRewardSprite;

	public tk2dSprite blackFadeSprite;

	public tk2dSprite blackFadeRewardsSprite;

	public GameObject lockedGroup;

	public GameObject backgroundObjects;

	public Animator animatorEasyDoor;

	public Animator animatorHardDoor;

	public Animator animatorRankBar;

	public Animator animatorChallengeRewardBox;

	public ParticleSystem coinParticle;

	public ParticleSystem starParticle1;

	public ParticleSystem starParticle2;

	public ParticleSystem starParticle3;

	public ParticleSystem fillBarStarParticle;

	public ParticleAttractor particleAttractorCoins;

	public ParticleAttractor particleAttractorStars;

	private float fullBarWidth = 244f;

	private float lastJusticePointsAdded;

	private int currentMeter;

	private int currentCoins;

	private bool usedExitButton;

	private bool fillingBar;

	private ParticleSystem ps;

	private const string PLAYER_JUSTICE_POINTS = "PLAYER_JUSTICE_POINTS";

	private const string PLAYER_JUSTICE_LEVEL = "PLAYER_JUSTICE_LEVEL";

	public AudioClip fillLoop;

	private JusticePointsLevelData highestJusticeLevelData;

	private bool startedCoinUpdated;

	private Conversation queueConvo;

	private float _maxScaleFactor = 1f;

	public float maxScaleFactor
	{
		get
		{
			return _maxScaleFactor;
		}
		set
		{
			if (_maxScaleFactor != value)
			{
				_maxScaleFactor = value;
				if (rankFillSprite.width > fullBarWidth * _maxScaleFactor)
				{
					rankFillSprite.width = fullBarWidth * _maxScaleFactor;
				}
			}
		}
	}

	private int PlayerRankLevel()
	{
		return SaveUtility.GetInt("PLAYER_JUSTICE_LEVEL", 1);
	}

	[DebuggerHidden]
	private IEnumerator Start()
	{
		PortDisplaySettings.ApplyFps(); // port: the player's FPS choice (Display screen) instead of a fixed 60
		ChallengeModeManager.isChallengeModeActive = false;
		SaveUtility.SetInt("GAME_CHALLENGE_IN_PROGRESS", 0, true);
		if (SaveUtility.GetInt("PLAYER_JUSTICE_LEVEL") < 1)
		{
			SaveUtility.SetInt("PLAYER_JUSTICE_LEVEL", 1, true);
		}
		CheckHighestJusticeLevel();
		IsHardModeUnlock();
		currentMeter = SaveUtility.GetInt("PLAYER_JUSTICE_POINTS");
		float targetWidth = Mathf.Min(1f, (float)currentMeter / (float)GetRankFullMeter()) * fullBarWidth;
		rankFillSprite.width = targetWidth;
		rankNumber.text = PlayerRankLevel().ToString();
		rankName.text = PlayerRankName();
		rankBadgeSprite.SetSprite(PlayerRankBadge());
		rankRewardSprite.SetSprite(NextRewardSprite());
		currentCoins = Player.instance.currency;
		playerCoins.text = currentCoins.ToString();
		RefreshRankBar();
		rankBar.transform.localPosition = new Vector3(0f, -300f, -85f);
		rankBar.transform.DOLocalMove(new Vector3(0f, 0f, -85f), 0.3f).SetEase(Ease.OutSine);
		animatorRankBar.Play("JLA_rankUp_idle", 0, 1f);
		yield return new WaitForEndOfFrame();
		looseChangeGroup.SetActive(false);
		Player.instance.HealActiveParty();
		if (SaveUtility.GetInt("GAME_PLAYED_CHALLENGE_INTRO") == 0)
		{
			while (!LoadingScreenCover.allowInit)
			{
				yield return null;
			}
			SaveUtility.SetInt("GAME_PLAYED_CHALLENGE_INTRO", 1, true);
			yield return StartCoroutine(PlayDialogue("CONVO_JLA_INTRO"));
		}
		if (ChallengeModeManager.challengeWon && ChallengeModeManager.modeDefinition != null)
		{
			ChallengeModeManager.challengeWon = false;
			StartCoroutine(BringInCharacters());
			yield return new WaitForSeconds(0.5f);
			yield return StartCoroutine("RewardChallengeWon");
		}
	}

	private void CheckHighestJusticeLevel()
	{
		JusticePointsLevel justiceLevels = GameManager.instance.justiceLevels;
		int highest = -1;
		for (int i = 0; i < justiceLevels.levels.Count; i++)
		{
			JusticePointsLevelData level = justiceLevels.levels[i];
			if (highest <= level.high)
			{
				highestJusticeLevelData = level;
				highest = level.high;
			}
		}
	}

	private bool IsHardModeUnlock()
	{
		if (SaveUtility.GetInt("PLAYER_JUSTICE_LEVEL") < 5)
		{
			lockedGroup.SetActive(true);
			hardButton.enabled = false;
			return false;
		}
		AchievementsDatabase.UnlockAchievementId("TTG_THESCARYDOOR");
		lockedGroup.SetActive(false);
		return true;
	}

	private void Update()
	{
		float width = rankFillSprite.slicedSprite.dimensions.x;
		tk2dSlicedSprite slicedSprite = rankFillSprite.slicedSprite;
		if (width >= 70f)
		{
			slicedSprite.borderLeft = 0.3529412f;
			rankFillSprite.slicedSprite.borderRight = 0.5294118f;
		}
		else
		{
			slicedSprite.borderLeft = 0.13970588f;
			rankFillSprite.slicedSprite.borderRight = 0.25735295f;
		}
		if (rewardBox != null)
		{
			rewardBox.transform.position = new Vector3(rewardBox.transform.position.x, -30f, rewardBox.transform.position.z);
		}
	}

	[DebuggerHidden]
	private IEnumerator RewardChallengeWon()
	{
		int currentWins = SaveUtility.GetInt("GAME_CHALLENGE_CONSECUTIVE_WINS") + 1;
		SaveUtility.SetInt("GAME_CHALLENGE_CONSECUTIVE_WINS", currentWins, true);
		ChallengeModeValues modeValues = ChallengeModeManager.currentModeValues;
		exitButton.SetActive(false);
		towerButton.SetActive(false);
		looseChangeGroup.SetActive(true);
		rewardBoxNextBtn.SetActive(false);
		easyButton.enabled = false;
		hardButton.enabled = false;
		coinReward.gameObject.SetActive(false);
		justicePointsReward.gameObject.SetActive(false);
		while (!LoadingScreenCover.allowInit)
		{
			yield return null;
		}
		yield return new WaitForSeconds(1f);
		int currentJusticePoints = SaveUtility.GetInt("PLAYER_JUSTICE_POINTS");
		currentJusticePoints += modeValues.justicePoints;
		SaveUtility.SetInt("PLAYER_JUSTICE_POINTS", currentJusticePoints, true);
		Player.instance.AddCurrency(modeValues.coinReward);
		coinReward.text = modeValues.coinReward.ToString();
		justicePointsReward.text = modeValues.justicePoints.ToString();
		rewardBox.SetActive(true);
		yield return new WaitForSeconds(0.7f);
		coinParticle.transform.parent.DOPunchScale(Vector3.one, 0.2f, 10, 1f);
		coinReward.gameObject.SetActive(true);
		coinReward.transform.DOPunchScale(Vector3.one, 0.2f, 10, 1f);
		startedCoinUpdated = false;
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_challengemode_resultsscreen_coinreward", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		ps = coinParticle.GetComponent<ParticleSystem>();
		ps.maxParticles = 30;
		coinParticle.gameObject.SetActive(true);
		particleAttractorCoins.AttractParticleSystem(ps);
		particleAttractorCoins.ParticleDestroyedParticleSystem += HandleParticleDestroyed;
		yield return new WaitForSeconds(1f);
		starParticle1.maxParticles = 30;
		starParticle1.transform.parent.gameObject.SetActive(true);
		particleAttractorStars.AttractParticleSystem(starParticle1);
		starParticle1.transform.parent.DOPunchScale(Vector3.one, 0.2f, 10, 1f);
		justicePointsReward.gameObject.SetActive(true);
		justicePointsReward.transform.DOPunchScale(Vector3.one, 0.2f, 10, 1f);
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_challengemode_resultsscreen_bluestarreward", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		yield return new WaitForSeconds(0.85f);
		while (fillingBar)
		{
			yield return null;
		}
		RefreshRankBar();
		yield return null;
		yield return new WaitForSeconds(0.3f);
		if (!ChallengeModeManager.challengeModeHard)
		{
			rewardBoxHardNoBonus.SetActive(true);
			rewardBoxHardNoBonus.transform.DOPunchScale(Vector3.one, 0.2f, 10, 1f);
			rewardBoxHardBonus.SetActive(false);
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_challengemode_resultsscreen_bonusmissed", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
		else
		{
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_challengemode_resultsscreen_bluestarreward", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
			rewardBoxHardBonus.SetActive(true);
			rewardBoxHardBonus.transform.DOPunchScale(Vector3.one, 0.2f, 10, 1f);
			rewardBoxHardNoBonus.SetActive(false);
			hardBonusText.text = GameManager.instance.challengeModeDatabase.HardModeBonus.ToString();
			currentJusticePoints += GameManager.instance.challengeModeDatabase.HardModeBonus;
			SaveUtility.SetInt("PLAYER_JUSTICE_POINTS", currentJusticePoints, true);
			yield return new WaitForSeconds(0.1f);
			starParticle2.maxParticles = 30;
			starParticle2.transform.parent.gameObject.SetActive(true);
			particleAttractorStars.AttractParticleSystem(starParticle2);
			starParticle2.transform.parent.DOPunchScale(Vector3.one, 0.2f, 10, 1f);
			yield return new WaitForSeconds(0.85f);
			while (fillingBar)
			{
				yield return null;
			}
			RefreshRankBar();
			AchievementsDatabase.UnlockAchievementId("TTG_CHALLENGECRUSHER", 1);
		}
		yield return new WaitForSeconds(0.3f);
		if (currentWins < 2)
		{
			rewardBoxConsecutiveNoBonus.SetActive(true);
			rewardBoxConsecutiveNoBonus.transform.DOPunchScale(Vector3.one, 0.2f, 10, 1f);
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_challengemode_resultsscreen_bonusmissed", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
		else
		{
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_challengemode_resultsscreen_bluestarreward", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
			rewardBoxConsecutiveBonus.SetActive(true);
			rewardBoxConsecutiveBonus.transform.DOPunchScale(Vector3.one, 0.2f, 10, 1f);
			int adjustedConsecutiveWins = Mathf.Min(GameManager.instance.challengeModeDatabase.MaxConsecutiveWins, currentWins);
			currentJusticePoints += adjustedConsecutiveWins * GameManager.instance.challengeModeDatabase.ConsecutiveBonusMultiplier;
			SaveUtility.SetInt("PLAYER_JUSTICE_POINTS", currentJusticePoints, true);
			string adjustedWinsString = adjustedConsecutiveWins.ToString();
			if (GameManager.instance.challengeModeDatabase.MaxConsecutiveWins < currentWins)
			{
				adjustedWinsString = adjustedConsecutiveWins + "+";
			}
			consecutiveBonusText.text = "<size=6>x</size><size=10>" + adjustedWinsString + "</size>\nwins";
			consecutiveBonusReward.text = string.Empty + adjustedConsecutiveWins * GameManager.instance.challengeModeDatabase.ConsecutiveBonusMultiplier;
			starParticle3.maxParticles = 30;
			starParticle3.transform.parent.gameObject.SetActive(true);
			particleAttractorStars.AttractParticleSystem(starParticle3);
			starParticle3.transform.parent.DOPunchScale(Vector3.one, 0.2f, 10, 1f);
			yield return new WaitForSeconds(0.85f);
			while (fillingBar)
			{
				yield return null;
			}
			RefreshRankBar();
		}
		yield return new WaitForSeconds(1f);
		while (fillingBar || cityReward.showingRewards)
		{
			yield return null;
		}
		RefreshRankBar();
		rewardBoxNextBtn.SetActive(true);
	}

	private void HandleParticleDestroyed(ParticleSystem psParticleDestroyed)
	{
		if (psParticleDestroyed != null && ps != null && psParticleDestroyed == ps && !startedCoinUpdated)
		{
			startedCoinUpdated = true;
			StartCoroutine("UpdatePlayerCoins");
		}
	}

	private bool isNewRankForLevel(int level)
	{
		JusticePointsLevel justiceLevels = GameManager.instance.justiceLevels;
		for (int i = 0; i < justiceLevels.levels.Count; i++)
		{
			if (justiceLevels.levels[i].low == level && justiceLevels.levels[i].newRank)
			{
				return true;
			}
		}
		return false;
	}

	private string PlayerRankName()
	{
		JusticePointsLevel justiceLevels = GameManager.instance.justiceLevels;
		int rank = PlayerRankLevel();
		string name = "RANK1";
		for (int i = 0; i < justiceLevels.levels.Count; i++)
		{
			JusticePointsLevelData level = justiceLevels.levels[i];
			if (level.low <= rank && level.newRank)
			{
				name = Language.Get(level.rankNameKey, "MENUS,GUI");
			}
		}
		return name;
	}

	private string PlayerRankBadge()
	{
		JusticePointsLevel justiceLevels = GameManager.instance.justiceLevels;
		int rank = PlayerRankLevel();
		string badge = "jla_menu_rank-lilleaguer";
		for (int i = 0; i < justiceLevels.levels.Count; i++)
		{
			JusticePointsLevelData level = justiceLevels.levels[i];
			if (level.low <= rank && level.newRank)
			{
				badge = level.rankBadgeSprite;
			}
		}
		return badge;
	}

	private string NextRewardSprite()
	{
		JusticePointsLevel justiceLevels = GameManager.instance.justiceLevels;
		int rank = PlayerRankLevel();
		string sprite = "jla_menu_bar_goldriddlerbox";
		for (int i = 0; i < justiceLevels.levels.Count; i++)
		{
			JusticePointsLevelData level = justiceLevels.levels[i];
			if ((rank < level.low || level.high < rank) && !(highestJusticeLevelData.high <= rank && level == highestJusticeLevelData))
			{
				continue;
			}
			for (int j = 0; j < level.rewards.Count; j++)
			{
				JusticePointsLevelReward reward = level.rewards[j];
				if (reward.rewardType == JusticePointsLevelUpRewardType.Figure)
				{
					string boxSprite = reward.characterReward.blindBox ? "jla_menu_bar_riddlerbox" : sprite;
					sprite = reward.characterReward.goldBox ? "jla_menu_bar_goldriddlerbox" : boxSprite;
				}
			}
		}
		return sprite;
	}

	private void HandleOnRewardBoxButtonClick()
	{
		StartCoroutine("RewardBoxNextPressed");
	}

	private void HandleOnTowerButtonClick()
	{
		if (!usedExitButton)
		{
			usedExitButton = true;
			ChallengeModeManager.modeDefinition = null;
			ChallengeModeManager.currentModeValues = null;
			ChallengeModeManager.isChallengeModeActive = false;
			TitanTowerController.fromChallengeScene = true;
			LoadingScreenCover.LoadScene("TitanTower", true, null);
		}
	}

	private void HandleOnExitButtonClick()
	{
		if (!usedExitButton)
		{
			usedExitButton = true;
			ChallengeModeManager.modeDefinition = null;
			ChallengeModeManager.currentModeValues = null;
			ChallengeModeManager.isChallengeModeActive = false;
			CityController.fromChallengeScene = true;
			LoadingScreenCover.LoadScene(GameManager.instance.gameSettings.citySceneName, true, null);
		}
	}

	private void HandleOnEasyModeButtonClick()
	{
		if (!usedExitButton)
		{
			usedExitButton = true;
			StartCoroutine("StartEasyMode");
		}
	}

	private void AnimateOutRankBar()
	{
		Vector3 position = rankBar.gameObject.transform.position;
		rankBar.gameObject.transform.DOMove(new Vector3(position.x, position.y + -500f, position.z), 1f);
	}

	private void AnimateOutTopButtons()
	{
		Vector3 position = exitButton.transform.position;
		exitButton.transform.DOMove(new Vector3(position.x, position.y + 500f, position.z), 1f);
		position = exitButton.transform.position;
		towerButton.transform.DOMove(new Vector3(position.x, position.y + 500f, position.z), 1f);
	}

	[DebuggerHidden]
	private IEnumerator StartEasyMode()
	{
		animatorEasyDoor.Play("JLA_normal_door_open");
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_challengemode_DoorOpenNormal", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		yield return new WaitForSeconds(0.3f);
		AnimateOutRankBar();
		AnimateOutTopButtons();
		yield return new WaitForSeconds(0.3f);
		float scale = 6f;
		blackFadeSprite.gameObject.SetActive(true);
		DOTween.ToAlpha(() => blackFadeSprite.color, delegate(Color x)
		{
			blackFadeSprite.color = x;
		}, 1f, 0.4f).SetDelay(0.5f);
		Vector3 doorPosition = animatorEasyDoor.transform.position;
		Vector3 cameraPosition = guiCamera.transform.position;
		guiCamera.transform.DOMove(new Vector3(doorPosition.x * scale + 50f, cameraPosition.y, cameraPosition.z), 1f);
		backgroundObjects.transform.DOScale(new Vector3(scale, scale, scale), 0.8f).SetEase(Ease.Linear);
		yield return new WaitForEndOfFrame();
		while (animatorEasyDoor.NormalizedTime() < 0.9f)
		{
			yield return new WaitForEndOfFrame();
		}
		SaveUtility.SetInt("GAME_CHALLENGE_IN_PROGRESS", 1, true);
		BattleDefinition battleDefinition = ChallengeModeBattleRandomizor.GetBattleDefinitionForEasyMode();
		PreBattleController.battleDefinition = battleDefinition;
		ChallengeModeManager.challengeModeDirty = true;
		ChallengeModeManager.challengeModeHard = false;
		ChallengeModeManager.isChallengeModeActive = true;
		ChallengeModeManager.useTestMode = useTestMode;
		ChallengeModeManager.testMode = testMode;
		LoadingScreenCover.LoadScene("PreBattle", false, null);
	}

	private void HandleOnHardModeButtonClick()
	{
		if (!usedExitButton)
		{
			usedExitButton = true;
			StartCoroutine("StartHardMode");
		}
	}

	[DebuggerHidden]
	private IEnumerator StartHardMode()
	{
		animatorHardDoor.Play("JLA_hard_door_open");
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_challengemode_DoorOpenIntense", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		yield return new WaitForSeconds(0.3f);
		AnimateOutRankBar();
		AnimateOutTopButtons();
		yield return new WaitForSeconds(0.3f);
		float scale = 6f;
		blackFadeSprite.gameObject.SetActive(true);
		DOTween.ToAlpha(() => blackFadeSprite.color, delegate(Color x)
		{
			blackFadeSprite.color = x;
		}, 1f, 0.4f).SetDelay(0.5f);
		Vector3 doorPosition = animatorHardDoor.transform.position;
		Vector3 cameraPosition = guiCamera.transform.position;
		guiCamera.transform.DOMove(new Vector3(doorPosition.x * scale + -50f, cameraPosition.y, cameraPosition.z), 1f);
		backgroundObjects.transform.DOScale(new Vector3(scale, scale, scale), 0.8f).SetEase(Ease.Linear);
		yield return new WaitForEndOfFrame();
		while (animatorHardDoor.NormalizedTime() < 0.9f)
		{
			yield return new WaitForEndOfFrame();
		}
		yield return new WaitForSeconds(0.3f);
		SaveUtility.SetInt("GAME_CHALLENGE_IN_PROGRESS", 1, true);
		BattleDefinition battleDefinition = ChallengeModeBattleRandomizor.GetBattleDefinitionForHardMode();
		PreBattleController.battleDefinition = battleDefinition;
		ChallengeModeManager.challengeModeDirty = true;
		ChallengeModeManager.challengeModeHard = true;
		ChallengeModeManager.isChallengeModeActive = true;
		LoadingScreenCover.LoadScene("PreBattle", false, null);
	}

	private int GetRankFullMeter()
	{
		JusticePointsLevel justiceLevels = GameManager.instance.justiceLevels;
		int rank = PlayerRankLevel();
		for (int i = 0; i < justiceLevels.levels.Count; i++)
		{
			JusticePointsLevelData level = justiceLevels.levels[i];
			if (level.low <= rank && rank <= level.high)
			{
				return level.amount;
			}
			if (highestJusticeLevelData.high <= rank && level == highestJusticeLevelData)
			{
				return level.amount;
			}
		}
		return 500;
	}

	private void RefreshRankBar()
	{
		if (!fillingBar)
		{
			StartCoroutine("FillBar");
		}
	}

	[DebuggerHidden]
	private IEnumerator FillBar()
	{
		while (cityReward.showingRewards)
		{
			yield return null;
		}
		fillingBar = true;
		string initialBadge = PlayerRankBadge();
		currentMeter = SaveUtility.GetInt("PLAYER_JUSTICE_POINTS");
		int fullMeter = GetRankFullMeter();
		float targetWidth = Mathf.Min(1f, (float)currentMeter / (float)fullMeter) * fullBarWidth;
		GFAudioManager.instance.StopById("fillLoop");
		GFAudioManager.instance.PlayClip(fillLoop, "fillLoop", 1f, true, 0f, 128, GFAudioManager.SFX_GROUP, false);
		if (rankFillSprite.width <= targetWidth)
		{
			DOTween.To(() => rankFillSprite.width, delegate(float x)
			{
				rankFillSprite.width = x;
			}, targetWidth, 0.6f);
		}
		else
		{
			DOTween.To(() => rankFillSprite.width, delegate(float x)
			{
				rankFillSprite.width = x;
			}, 0f, 0.4f).OnComplete(delegate
			{
				DOTween.To(() => rankFillSprite.width, delegate(float x)
				{
					rankFillSprite.width = x;
				}, targetWidth, 0.6f).SetDelay(1.4f);
			});
		}
		if (rankFillSprite.width < targetWidth)
		{
			float startTime = Time.time;
			while (rankFillSprite.width < targetWidth)
			{
				if (Time.time - startTime > 2.5f)
				{
					rankFillSprite.width = targetWidth;
				}
				yield return null;
			}
		}
		AudioSource printAudioSourceStop = GFAudioManager.instance.GetAudioSourceById("fillLoop");
		if (printAudioSourceStop != null)
		{
			printAudioSourceStop.volume = 0f;
		}
		if (currentMeter >= fullMeter)
		{
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_questitem_appear", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
			rankRewardSprite.transform.DOPunchScale(new Vector3(0.3f, 0.3f, 0.3f), 3f, 3, 0.3f);
			fillBarStarParticle.gameObject.SetActive(true);
			yield return new WaitForSeconds(1.8f);
			currentMeter = Mathf.Max(0, currentMeter - fullMeter);
			SaveUtility.SetInt("PLAYER_JUSTICE_POINTS", currentMeter, false);
			int currentJusticeLevel = PlayerRankLevel();
			SaveUtility.SetInt("PLAYER_JUSTICE_LEVEL", currentJusticeLevel + 1, false);
			StopCoroutine("RevealChallengeRewards");
			yield return StartCoroutine("RevealChallengeRewards");
			StartCoroutine("FillBar");
			StartCoroutine("UpdateRank");
		}
		fillingBar = false;
		yield return null;
	}

	[DebuggerHidden]
	private IEnumerator UpdatePlayerCoins()
	{
		int targetCoins = Player.instance.currency;
		playerCoins.transform.DOPunchScale(Vector3.one, 0.2f, 10, 1f);
		while (currentCoins < targetCoins)
		{
			currentCoins += 3;
			if (targetCoins < currentCoins)
			{
				currentCoins = targetCoins;
			}
			playerCoins.text = currentCoins.ToString();
			yield return new WaitForEndOfFrame();
		}
		yield return new WaitForSeconds(1f);
	}

	[DebuggerHidden]
	private IEnumerator UpdateRank()
	{
		rankNumber.text = PlayerRankLevel().ToString();
		rankName.text = PlayerRankName();
		rankRewardSprite.SetSprite(NextRewardSprite());
		yield return new WaitForSeconds(0.25f);
		rankBadgeSprite.SetSprite(PlayerRankBadge());
		if (IsHardModeUnlock())
		{
			hardButton.enabled = true;
		}
	}

	[DebuggerHidden]
	private IEnumerator RewardBoxNextPressed()
	{
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_dialogue_nextbubble1", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		animatorChallengeRewardBox.Play("ChallengeRewardBox_Outro");
		yield return new WaitForEndOfFrame();
		while (animatorChallengeRewardBox.NormalizedTime() < 0.9f)
		{
			yield return null;
		}
		if (queueConvo != null)
		{
			yield return StartCoroutine(ShowDialogue(queueConvo, false, null));
		}
		else
		{
			StartCoroutine(ExitCharacters());
		}
		rewardBox.SetActive(false);
		exitButton.SetActive(true);
		towerButton.SetActive(true);
		looseChangeGroup.SetActive(false);
		easyButton.enabled = true;
		hardButton.enabled = IsHardModeUnlock();
	}

	[DebuggerHidden]
	private IEnumerator RevealChallengeRewards()
	{
		List<CityRewardData> rewardsQueue = new List<CityRewardData>();
		JusticePointsLevel justiceLevels = GameManager.instance.justiceLevels;
		int justiceLevel = PlayerRankLevel() - 1;
		Conversation convo = null;
		bool found = false;
		bool containedCoinReward = false;
		for (int i = 0; i < justiceLevels.levels.Count; i++)
		{
			JusticePointsLevelData level = justiceLevels.levels[i];
			if ((justiceLevel < level.low || level.high < justiceLevel) && !(highestJusticeLevelData.high <= justiceLevel && level == highestJusticeLevelData))
			{
				continue;
			}
			if (found)
			{
				continue;
			}
			found = true;
			if (level.conversation != null)
			{
				convo = level.conversation;
			}
			for (int j = 0; j < level.rewards.Count; j++)
			{
				JusticePointsLevelReward reward = level.rewards[j];
				if (reward.rewardType == JusticePointsLevelUpRewardType.Coins && reward.coins > 0)
				{
					rewardsQueue.Add(new CityRewardData(reward.coins, -1, -1, -1, false, false));
					containedCoinReward = true;
				}
				if (reward.rewardType == JusticePointsLevelUpRewardType.Figure && reward.characterReward.characterUID > -1)
				{
					int characterUID = reward.characterReward.characterUID;
					int characterLvl = reward.characterReward.characterLvl;
					bool blindBox = reward.characterReward.blindBox;
					if (blindBox && reward.characterReward.blindBoxShopFigures.Count > 0)
					{
						int index = Random.Range(0, reward.characterReward.blindBoxShopFigures.Count);
						characterUID = reward.characterReward.blindBoxShopFigures[index].characterUID;
						characterLvl = reward.characterReward.blindBoxShopFigures[index].level;
					}
					rewardsQueue.Add(new CityRewardData(0, characterUID, Mathf.Max(1, characterLvl), -1, blindBox, reward.characterReward.goldBox));
				}
				if (reward.rewardType == JusticePointsLevelUpRewardType.Modchip && reward.modchipUID > -1)
				{
					rewardsQueue.Add(new CityRewardData(0, -1, 0, reward.modchipUID, false, false));
				}
			}
		}
		easyButton.enabled = false;
		hardButton.enabled = false;
		if (rewardsQueue.Count > 0)
		{
			blackFadeRewardsSprite.gameObject.SetActive(true);
			DOTween.ToAlpha(() => blackFadeRewardsSprite.color, delegate(Color x)
			{
				blackFadeRewardsSprite.color = x;
			}, 0.5f, 0.4f).SetDelay(0.01f);
		}
		yield return new WaitForSeconds(0.18f);
		if (rewardsQueue.Count > 0)
		{
			cityReward.ShowRewardWithRewards(rewardsQueue);
		}
		yield return new WaitForEndOfFrame();
		while (cityReward.showingRewards)
		{
			yield return null;
		}
		if (containedCoinReward)
		{
			StartCoroutine("UpdatePlayerCoins");
		}
		DOTween.ToAlpha(() => blackFadeRewardsSprite.color, delegate(Color x)
		{
			blackFadeRewardsSprite.color = x;
		}, 0f, 0.2f).OnComplete(delegate
		{
			blackFadeRewardsSprite.gameObject.SetActive(false);
		});
		queueConvo = convo;
		yield return null;
		if (isNewRankForLevel(justiceLevel + 1))
		{
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_challengemode_newtitle", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
			animatorRankBar.Play("JLA_rankUp_titleChange", 0, 0f);
			AchievementsDatabase.UnlockAchievementId("TTG_JUNIORCADET");
			if (justiceLevel == 24)
			{
				AchievementsDatabase.UnlockAchievementId("TTG_YOUNGISHJUSTICE");
			}
			if (justiceLevel == 49)
			{
				AchievementsDatabase.UnlockAchievementId("TTG_SUPERFRIEND");
			}
		}
		else
		{
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_challengemode_newrank", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
			animatorRankBar.Play("JLA_rankUp", 0, 0f);
			AchievementsDatabase.UnlockAchievementId("TTG_JOINTODAY");
		}
		easyButton.enabled = true;
		hardButton.enabled = IsHardModeUnlock();
		yield return null;
	}

	[DebuggerHidden]
	private IEnumerator ExitCharacters()
	{
		while (rewardBox.activeSelf)
		{
			yield return null;
		}
		yield return StartCoroutine(dialogueSystem.ExitSequenceDoNotDestroy());
		while (dialogueSystem != null && dialogueSystem.gameObject.activeSelf)
		{
			yield return null;
		}
		exitButton.SetActive(true);
		towerButton.SetActive(true);
		easyButton.enabled = true;
		hardButton.enabled = IsHardModeUnlock();
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_dialogue_charcloseupsoutro", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
	}

	[DebuggerHidden]
	private IEnumerator BringInCharacters()
	{
		exitButton.SetActive(false);
		towerButton.SetActive(false);
		looseChangeGroup.SetActive(false);
		easyButton.enabled = false;
		hardButton.enabled = false;
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_dialogue_charcloseupsintro", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		if (dialogueSystem == null)
		{
			dialogueSystem = ObjectPool.GetObjectFromResource<DialogueTree>("Prefabs/GUI/DialogueSystem", Vector3.zero, false);
		}
		dialogueSystem.transform.parent = dialogueSystemParent;
		dialogueSystem.transform.localPosition = new Vector3(0f, 328f, 33f);
		dialogueSystem.gameObject.SetActive(true);
		StartCoroutine(dialogueSystem.BringInCharacters(Resources.Load("Data/Conversations/CONVO_JLA_EMPTY") as Conversation));
		yield return null;
	}

	[DebuggerHidden]
	public IEnumerator PlayDialogue(string convoName)
	{
		yield return StartCoroutine(ShowDialogue(Resources.Load("Data/Conversations/" + convoName) as Conversation, false, null));
	}

	[DebuggerHidden]
	private IEnumerator ShowDialogue(Conversation conversation, bool showExitButton = false, CityNPC cityNPC = null)
	{
		exitButton.SetActive(false);
		towerButton.SetActive(false);
		looseChangeGroup.SetActive(false);
		easyButton.enabled = false;
		hardButton.enabled = false;
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_dialogue_charcloseupsintro", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		if (dialogueSystem == null)
		{
			dialogueSystem = ObjectPool.GetObjectFromResource<DialogueTree>("Prefabs/GUI/DialogueSystem", Vector3.zero, false);
		}
		dialogueSystem.transform.parent = dialogueSystemParent;
		dialogueSystem.transform.localPosition = new Vector3(0f, 328f, 33f);
		dialogueSystem.gameObject.SetActive(true);
		dialogueSystem.Init(GUICamera.instance.camera, conversation, showExitButton, cityNPC, true);
		while (dialogueSystem != null && dialogueSystem.gameObject.activeSelf)
		{
			yield return null;
		}
		exitButton.SetActive(true);
		towerButton.SetActive(true);
		easyButton.enabled = true;
		hardButton.enabled = IsHardModeUnlock();
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_dialogue_charcloseupsoutro", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
	}

	// Port-only: Awake runs before the scene anchors read ScreenExtents in their Start.
	private void Awake()
	{
		PortFitLandscape();
	}

	// Port-only: the GUI camera uses FitWidth, made for the 384x512 portrait phone; on a landscape screen they zoom ~5x and crop the
	// menu. Show the whole native view (FitVisible, like TournamentController); the background is widened to cover the sides.
	private void PortFitLandscape()
	{
		if (Screen.width <= Screen.height)
		{
			return;
		}
		foreach (tk2dCamera cam in Object.FindObjectsOfType<tk2dCamera>())
		{
			foreach (tk2dCameraResolutionOverride o in cam.resolutionOverride)
			{
				if (o.autoScaleMode == tk2dCameraResolutionOverride.AutoScaleMode.Fill || o.autoScaleMode == tk2dCameraResolutionOverride.AutoScaleMode.FitWidth)
				{
					o.autoScaleMode = tk2dCameraResolutionOverride.AutoScaleMode.FitVisible;
				}
			}
			cam.UpdateCameraMatrix();
		}
		// The wall art covers the phone width only: add a uniformly scaled copy (never stretched) that covers the visible width.
		Transform wall = backgroundObjects.transform.Find("JLA_wall");
		Renderer wallRenderer = (wall != null) ? wall.GetComponent<Renderer>() : null;
		if (wallRenderer == null)
		{
			UnityEngine.Debug.LogWarning("[Port] JLA_wall not found");
			return;
		}
		foreach (tk2dCamera c in Object.FindObjectsOfType<tk2dCamera>())
		{
			if ((c.GetComponent<Camera>().cullingMask & (1 << wall.gameObject.layer)) != 0)
			{
				float cover = c.ScreenExtents.width * 1.02f / wallRenderer.bounds.size.x;
				UnityEngine.Debug.Log("[Port] JLA wall cover " + cover + " cam " + c.name); // PORTDEBUG-TEMP
				if (cover > 1f)
				{
					// A scaled copy behind the doors covers the sides; the original stays put so its door holes keep lining up.
					Transform wide = Object.Instantiate(wall.gameObject, wall.parent).transform;
					wide.name = "JLA_wall_port";
					wide.localPosition = wall.localPosition + new Vector3(0f, 0f, -100f); // this camera draws lower z behind
					wide.localRotation = wall.localRotation;
					wide.localScale = new Vector3(wall.localScale.x * cover, wall.localScale.y * cover, wall.localScale.z);
					// shortcut: baseboard line measured on a 16:9 screenshot (~100 units below the wall pivot); shift the copy so
					// its baseboard lines up with the original's. Re-measure if the wall art changes.
					wide.position += new Vector3(0f, -100f * (1f - cover), 0f);
				}
				break;
			}
		}
	}
}
