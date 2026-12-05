using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using DG.Tweening;
using UnityEngine;

public class TournamentController : MonoBehaviour
{
	public static TournamentDefinition initDefinition;

	public static bool isDebugTournament;

	private static Dictionary<TournamentTofuType, string> tofuSpriteNames = new Dictionary<TournamentTofuType, string>
	{
		{ TournamentTofuType.Revive, "menu_tournament_tofu_revive" },
		{ TournamentTofuType.SingleHeal, "menu_tournament_tofu_heal" },
		{ TournamentTofuType.TeamHeal, "menu_tournament_tofu_teamheal" },
		{ TournamentTofuType.Spicy, "menu_tournament_tofu_spicy" }
	};

	private static Dictionary<TournamentTofuType, string> tofuNames = new Dictionary<TournamentTofuType, string>
	{
		{ TournamentTofuType.Revive, "REVIVE_TOFU" },
		{ TournamentTofuType.SingleHeal, "HEAL_TOFU" },
		{ TournamentTofuType.TeamHeal, "TEAM_HEAL" },
		{ TournamentTofuType.Spicy, "SPICY_TOFU" }
	};

	private static Dictionary<TournamentTofuType, string> tofuDescriptions = new Dictionary<TournamentTofuType, string>
	{
		{ TournamentTofuType.Revive, "REVIVE_TOFU_DESC" },
		{ TournamentTofuType.SingleHeal, "HEAL_TOFU_DESC" },
		{ TournamentTofuType.TeamHeal, "TEAM_HEAL_DESC" },
		{ TournamentTofuType.Spicy, "SPICY_TOFU_DESC" }
	};

	public tk2dUIItem exitButton;

	public tk2dUIItem nextButton;

	public tk2dUIScrollableArea scrollableArea;

	public tk2dSprite backgroundSprite;

	public TournamentHeader header;

	public MySquad mySquad;

	public TournamentVictoryScreen victoryScreen;

	public ShopFigureReveal figureReveal;

	public Camera figureRevealCamera;

	public float contentStartYPos = -152f;

	public float contentSpacing = 100f;

	public float contentBottomPadding = 150f;

	public AudioSource backgroundMusic;

	public string testTournamentName = "PetShopTournament";

	public int startRound = 1;

	public tk2dSprite blackness;

	private float backgroundYLimit;

	private TournamentPlayerPortrait playerPortrait;

	private List<TournamentEnemyPortrait> enemyPortraits = new List<TournamentEnemyPortrait>();

	private BattleDefinition nextBattleDefinition;

	private Character tofuTarget;

	private bool clickedNext;

	private TournamentDefinition _definition;

	private void Awake()
	{
		nextButton.gameObject.SetActive(false);
		exitButton.gameObject.SetActive(false);
		figureReveal.gameObject.SetActive(false);
		figureRevealCamera.enabled = false;
		header.gameObject.SetActive(false);
		// Port-only: the GUI camera uses Fill, made for portrait phones; on a landscape screen it zooms ~5x and crops the
		// bracket, so show the whole 384x512 native view instead (same scale as the other cameras in this scene).
		if (Screen.width > Screen.height)
		{
			foreach (tk2dCamera cam in Object.FindObjectsOfType<tk2dCamera>())
			{
				foreach (tk2dCameraResolutionOverride o in cam.resolutionOverride)
				{
					if (o.autoScaleMode == tk2dCameraResolutionOverride.AutoScaleMode.Fill)
					{
						o.autoScaleMode = tk2dCameraResolutionOverride.AutoScaleMode.FitVisible;
					}
				}
				cam.UpdateCameraMatrix(); // the anchors read ScreenExtents once, in their Start
			}
			// The fade, the bottom gradient and the victory tint covered the phone width only; widen them to the visible width.
			float k = Mathf.Max(1f, VisibleNativeWidth() / 384f);
			Widen(blackness.transform, k);
			Widen(backgroundSprite.transform.parent.parent.Find("Anchor (LowerCenter)/BottomGradient"), k);
			Widen(victoryScreen.transform.Find("Tint"), k);
			Widen(scrollableArea.backgroundUIItem.transform, k); // drag-to-scroll area
		}
	}

	// Port-only: stretch a full-screen overlay horizontally by k around the screen centre.
	private static void Widen(Transform t, float k)
	{
		if (t == null)
		{
			UnityEngine.Debug.LogWarning("[Port] tournament overlay to widen not found");
			return;
		}
		t.localScale = new Vector3(t.localScale.x * k, t.localScale.y, t.localScale.z);
		t.localPosition = new Vector3(t.localPosition.x * k, t.localPosition.y, t.localPosition.z);
	}

	// Port-only: width of the GUI camera view in native units (384 on the phone, wider on 16:9).
	private float VisibleNativeWidth()
	{
		tk2dCamera cam = backgroundSprite.GetComponentInParent<tk2dCamera>();
		return (cam != null) ? cam.ScreenExtents.width : 384f;
	}

	[DebuggerHidden]
	private IEnumerator Start()
	{
		while (!LoadingScreenCover.allowInit)
		{
			yield return null;
		}
		mySquad.Init(Player.instance, false, true);
		mySquad.animator.Play("MySquad_outro_big", 0, 1f);
		if (initDefinition != null)
		{
			if (TournamentTracker.activeTournament == null)
			{
				TournamentTracker.TrackTournament(initDefinition);
			}
			Init(initDefinition);
		}
	}

	private void OnEnable()
	{
		scrollableArea.OnScroll += HandleOnScroll;
		nextButton.OnClick += HandleOnNextClick;
		exitButton.OnClick += HandleOnExitClick;
	}

	private void OnDisable()
	{
		scrollableArea.OnScroll -= HandleOnScroll;
		nextButton.OnClick -= HandleOnNextClick;
		exitButton.OnClick -= HandleOnExitClick;
	}

	public void Init(TournamentDefinition definition)
	{
		_definition = definition;
		backgroundSprite.SetSprite(definition.tournamentSpriteCollection, definition.backgroundSpriteId);
		backgroundSprite.scale = new Vector3(2.2f, 2.2f, 1f);
		Bounds untrimmedBounds = backgroundSprite.GetCurrentSpriteDef().GetUntrimmedBounds();
		// Port-only: on 16:9 the art (sized for the 384-wide phone view) would leave bars at the sides; scale it to cover.
		float coverScale = VisibleNativeWidth() * 1.02f / untrimmedBounds.size.x; // 2% margin: the art has a dark edge column
		if (coverScale > 2.2f)
		{
			backgroundSprite.scale = new Vector3(coverScale, coverScale, 1f);
		}
		backgroundYLimit = untrimmedBounds.size.y * backgroundSprite.scale.y + -512f;
		header.bannerSprite.SetSprite(definition.tournamentSpriteCollection, definition.bannerSpriteId);
		header.leftTrophySprite.SetSprite(definition.tournamentSpriteCollection, definition.trophySpriteId);
		header.rightTrophySprite.SetSprite(definition.tournamentSpriteCollection, definition.trophySpriteId);
		Material material = Resources.Load<Material>(definition.bannerTextMaterial);
		if (material != null)
		{
			header.titleText.fontSharedMaterial = material;
		}
		LocalizedText localizedText = header.titleText.gameObject.GetComponent<LocalizedText>();
		if (localizedText == null)
		{
			header.titleText.gameObject.AddComponent<LocalizedText>();
		}
		localizedText.ignoreKey = true;
		localizedText.ForceInitFontProperties();
		header.titleText.text = Language.Get(definition.tournamentNameKey, "MENUS,GUI");
		header.titleText.GetComponent<LocalizedText>().outlineColor = Color.black;
		playerPortrait = ObjectPool.GetObject<TournamentPlayerPortrait>("Tournament_Player_Portrait", Vector3.zero, true);
		playerPortrait.transform.parent = scrollableArea.contentContainer.transform;
		playerPortrait.transform.localPosition = new Vector3(0f, contentStartYPos - contentSpacing * (float)(definition.rounds.Count - 2 - TournamentTracker.lastRoundCompleted), 0f);
		enemyPortraits.Clear();
		Vector3 localPosition = new Vector3(0f, contentStartYPos, 0f);
		float num = 0f - contentStartYPos;
		for (int i = 0; i < definition.rounds.Count; i++)
		{
			TournamentRound tournamentRound = definition.rounds[i];
			TournamentEnemyPortrait tournamentEnemyPortrait = ObjectPool.GetObject<TournamentEnemyPortrait>("Tournament_Enemy_Portrait", Vector3.zero, true);
			tournamentEnemyPortrait.transform.parent = scrollableArea.contentContainer.transform;
			tournamentEnemyPortrait.transform.localPosition = localPosition;
			tournamentEnemyPortrait.Init(definition, tournamentRound, i == 0);
			if (tournamentRound.type == TournamentRoundType.Battle)
			{
				if (TournamentTracker.currentRoundIndex < i)
				{
					tournamentEnemyPortrait.portraitAnimator.Play("Lose_Idle");
				}
				else if (i < TournamentTracker.currentRoundIndex)
				{
					tournamentEnemyPortrait.portraitAnimator.Play((i != 0) ? "Idle_Pre" : "Idle_Pre_Champ");
				}
			}
			else if (TournamentTracker.currentRoundIndex < i)
			{
				tournamentEnemyPortrait.tofuAnimator.Play("Outro", 0, 1f);
				tournamentEnemyPortrait.tofuBackingAnimator.Play("Outro", 0, 1f);
			}
			enemyPortraits.Add(tournamentEnemyPortrait);
			localPosition.y -= contentSpacing;
			num += contentSpacing;
		}
		scrollableArea.ContentLength = num + contentBottomPadding;
		scrollableArea.backgroundUIItem.enabled = false;
		nextButton.enabled = false;
		exitButton.enabled = false;
		nextBattleDefinition = new BattleDefinition(BattleType.Tournament);
		if (TournamentTracker.isTournamentStarted && portReloadedByFlip)
		{
			StartCoroutine(PortResumeAfterFlip());
		}
		else if (TournamentTracker.isTournamentStarted)
		{
			StartCoroutine(PlayReturn());
		}
		else
		{
			StartCoroutine(PlayTournamentIntro());
		}
	}

	// Port-only: set by PortDisplaySettings when an orientation flip reloads this scene. Without it Init took the
	// PlayReturn path and replayed BattleController.battleResult (null before the first battle: NRE and a stuck bracket;
	// a stale result would complete or lose the current round again).
	public static bool portReloadedByFlip;

	// Port-only: what the victory already paid out, so a flip reload that replays PlayTournamentVictory pays nothing twice.
	// Reset when a tournament starts (PlayTournamentIntro).
	private static bool portMissionCounted;
	private static int portRewardsGiven;

	// Port-only: after a flip reload, put the bracket back on the current round and offer it again.
	private IEnumerator PortResumeAfterFlip()
	{
		portReloadedByFlip = false;
		header.gameObject.SetActive(true);
		header.animator.Play("Intro", 0, 1f);
		backgroundMusic.Play();
		if (TournamentTracker.isTournamentComplete)
		{
			// replays the victory screen; portMissionCounted/portRewardsGiven keep the mission count and figures from being given twice
			StartCoroutine(PlayTournamentVictory());
			yield break;
		}
		int roundIndex = TournamentTracker.currentRoundIndex;
		playerPortrait.transform.localPosition = new Vector3(playerPortrait.transform.localPosition.x, enemyPortraits[roundIndex].transform.localPosition.y, playerPortrait.transform.localPosition.z);
		scrollableArea.Value = (float)roundIndex / (float)_definition.rounds.Count;
		yield return new WaitForSeconds(0.5f);
		ActivateNextRound();
	}

	[DebuggerHidden]
	private IEnumerator PlayTournamentIntro()
	{
		portMissionCounted = false; // Port-only
		portRewardsGiven = 0; // Port-only
		for (int i = 0; i < Player.instance.activeParty.Count; i++)
		{
			Player.instance.activeParty[i].hitPoints = Player.instance.activeParty[i].maxHitPoints;
		}
		TournamentTracker.StartTournament();
		playerPortrait.gameObject.SetActive(false);
		for (int j = 0; j < enemyPortraits.Count; j++)
		{
			enemyPortraits[j].gameObject.SetActive(false);
		}
		yield return new WaitForSeconds(0.5f);
		AudioSource source = GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_tournament_intro", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		StartCoroutine(WaitForVictorySound(source));
		header.gameObject.SetActive(true);
		while (header.animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
		{
			yield return null;
		}
		if (!Player.instance.HasTriggered("mr_wata_tournament_intro"))
		{
			DialogueTree dialogueSystem = ObjectPool.GetObjectFromResource<DialogueTree>("Prefabs/GUI/DialogueSystem", Vector3.zero, false);
			dialogueSystem.transform.parent = GUICamera.instance.anchorMiddleCenter;
			dialogueSystem.transform.localPosition = new Vector3(0f, 0f, -400f);
			dialogueSystem.gameObject.SetActive(true);
			dialogueSystem.Init(GUICamera.instance.camera, Resources.Load<Conversation>("Data/Conversations/MrWataConvo_Tournaments_1"), false, null, false);
			dialogueSystem.backing.gameObject.SetActive(false);
			while (dialogueSystem != null && dialogueSystem.gameObject.activeSelf)
			{
				yield return null;
			}
			Player.instance.SetTrigger("mr_wata_tournament_intro");
			yield return new WaitForSeconds(0.5f);
		}
		if (_definition.preConversation != null)
		{
			DialogueTree dialogueSystem2 = ObjectPool.GetObjectFromResource<DialogueTree>("Prefabs/GUI/DialogueSystem", Vector3.zero, false);
			dialogueSystem2.transform.parent = GUICamera.instance.anchorMiddleCenter;
			dialogueSystem2.transform.localPosition = new Vector3(0f, 0f, -400f);
			dialogueSystem2.gameObject.SetActive(true);
			dialogueSystem2.Init(GUICamera.instance.camera, _definition.preConversation, false, null, false);
			while (dialogueSystem2 != null && dialogueSystem2.gameObject.activeSelf)
			{
				yield return null;
			}
		}
		for (int i2 = 0; i2 < enemyPortraits.Count; i2++)
		{
			enemyPortraits[i2].gameObject.SetActive(true);
			if (enemyPortraits[i2].round.type == TournamentRoundType.Battle)
			{
				enemyPortraits[i2].portraitAnimator.Play((i2 != 0) ? "Idle_Pre" : "Idle_Pre_Champ");
			}
			enemyPortraits[i2].transform.DOScale(new Vector3(0.2f, 0.2f, 1f), 0.35f).From().SetEase(Ease.OutBack);
			yield return new WaitForSeconds(0.1f);
		}
		yield return new WaitForSeconds(0.25f);
		Tweener tween = DOTween.To(() => scrollableArea.Value, delegate(float x)
		{
			scrollableArea.Value = x;
		}, 1f, 0.6f).SetEase(Ease.InOutSine).SetSpeedBased();
		bool canceledByTap = false;
		while (tween.IsPlaying())
		{
			if (PortPointer.MouseDown()) // Port-only: PortPointer replaces Input.GetMouseButtonDown(0) throughout this class (mouse + -portdebug test taps)
			{
				tween.Complete();
				canceledByTap = true;
				break;
			}
			yield return null;
		}
		playerPortrait.gameObject.SetActive(true);
		tween = playerPortrait.transform.DOScale(new Vector3(0.2f, 0.2f, 1f), 0.35f).From().SetEase(Ease.OutBack);
		if (canceledByTap)
		{
			tween.Complete();
		}
		else
		{
			yield return tween.WaitForCompletion();
		}
		ActivateNextRound();
	}

	[DebuggerHidden]
	private IEnumerator PlayReturn()
	{
		header.gameObject.SetActive(true);
		header.animator.Play("Intro", 0, 1f);
		backgroundMusic.Play();
		int roundIndex = _definition.rounds.Count - 2 - TournamentTracker.lastRoundCompleted;
		scrollableArea.Value = (float)roundIndex / (float)_definition.rounds.Count;
		yield return new WaitForSeconds(1f);
		if (BattleController.battleResult.isVictory)
		{
			enemyPortraits[roundIndex].portraitAnimator.Play("Lose");
			yield return null;
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_tournament_opponentportraitdefeated", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
			while (enemyPortraits[roundIndex].portraitAnimator.GetCurrentAnimatorStateInfo(0).IsName("Lose"))
			{
				yield return null;
			}
			TournamentTracker.CompleteCurrentRound();
			if (TournamentTracker.isTournamentComplete)
			{
				StartCoroutine(PlayTournamentVictory());
			}
			else
			{
				StartCoroutine(MoveToNextRound());
			}
			yield break;
		}
		playerPortrait.animator.Play("Lose");
		yield return null;
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_tournament_opponentportraitdefeated", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		while (playerPortrait.animator.GetCurrentAnimatorStateInfo(0).IsName("Lose"))
		{
			yield return null;
		}
		yield return new WaitForSeconds(1f);
		TournamentTracker.FinishTournament();
		isDebugTournament = false;
		LoadingScreenCover.LoadScene(GameManager.instance.gameSettings.citySceneName, true, null);
	}

	public void ForceWinTournament()
	{
		StartCoroutine(PlayTournamentVictory());
	}

	[DebuggerHidden]
	private IEnumerator PlayTournamentVictory()
	{
		Transform trophy = Object.Instantiate(Resources.Load<GameObject>(_definition.trophyModel)).transform;
		trophy.parent = victoryScreen.trophyContainer;
		trophy.gameObject.SetLayerRecursively(LayerMask.NameToLayer("UI"));
		trophy.localPosition = new Vector3(0f, -93f, 0f);
		trophy.localScale = new Vector3(10f, 10f, 10f);
		victoryScreen.gameObject.SetActive(true);
		backgroundMusic.Stop();
		AudioSource source = GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_tournament_overallvictory", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		StartCoroutine(WaitForVictorySound(source));
		while (victoryScreen.animator.GetCurrentAnimatorStateInfo(0).IsName("Intro"))
		{
			yield return null;
		}
		if (_definition.tournamentNameKey.Equals("FINAL"))
		{
			AchievementsDatabase.UnlockAchievementId("TTG_BELIEVEINYOURDREAMS", 0, 0f);
		}
		yield return new WaitForSeconds(0.5f);
		if (!isDebugTournament && !portMissionCounted) // Port-only: !portMissionCounted
		{
			portMissionCounted = true;
			CommunicatorManager.instance.UpdateMissionWithTargetMessage(_definition.tournamentName, 1);
		}
		yield return new WaitForSeconds(1f);
		if (_definition.postConversation != null)
		{
			DialogueTree dialogueSystem = ObjectPool.GetObjectFromResource<DialogueTree>("Prefabs/GUI/DialogueSystem", Vector3.zero, false);
			dialogueSystem.transform.parent = GUICamera.instance.anchorMiddleCenter;
			dialogueSystem.transform.localPosition = new Vector3(0f, 0f, -550f);
			dialogueSystem.gameObject.SetActive(true);
			dialogueSystem.Init(GUICamera.instance.camera, _definition.postConversation, false, null, false);
			while (dialogueSystem != null && dialogueSystem.gameObject.activeSelf)
			{
				yield return null;
			}
		}
		yield return StartCoroutine(ProcessRewards());
		if (!isDebugTournament)
		{
			Player.instance.AddCompletedTournament(_definition);
		}
		yield return new WaitForSeconds(1f);
		victoryScreen.animator.Play("Outro");
		yield return null;
		while (victoryScreen.animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
		{
			yield return null;
		}
		TournamentTracker.FinishTournament();
		isDebugTournament = false;
		LoadingScreenCover.LoadScene(GameManager.instance.gameSettings.citySceneName, true, null);
	}

	[DebuggerHidden]
	private IEnumerator WaitForVictorySound(AudioSource source)
	{
		while (source.isPlaying)
		{
			yield return null;
		}
		backgroundMusic.Play();
	}

	[DebuggerHidden]
	private IEnumerator MoveToNextRound()
	{
		int roundIndex = TournamentTracker.currentRoundIndex;
		TournamentEnemyPortrait enemyPortrait = enemyPortraits[roundIndex];
		Sequence seq = DOTween.Sequence();
		seq.Append(playerPortrait.transform.DOLocalMoveY(enemyPortrait.transform.localPosition.y, 0.85f, false).SetEase(Ease.InOutSine));
		seq.Insert(0f, DOTween.To(() => scrollableArea.Value, delegate(float x)
		{
			scrollableArea.Value = x;
		}, (float)roundIndex / (float)_definition.rounds.Count, 1.15f).SetEase(Ease.InOutSine));
		seq.Play();
		yield return seq.WaitForCompletion();
		ActivateNextRound();
	}

	private void ActivateNextRound()
	{
		if (TournamentTracker.currentRound.type == TournamentRoundType.Tofu)
		{
			StartCoroutine(ActivateTofu());
		}
		else
		{
			StartCoroutine(ActivateBattle());
		}
	}

	[DebuggerHidden]
	private IEnumerator ActivateBattle()
	{
		TournamentEnemyPortrait enemyPortrait = enemyPortraits[TournamentTracker.currentRoundIndex];
		string revealState = (TournamentTracker.currentRoundIndex != 0) ? "Reveal" : "Reveal_Champ";
		enemyPortrait.portraitAnimator.Play(revealState);
		yield return null;
		while (enemyPortrait.portraitAnimator.GetCurrentAnimatorStateInfo(0).IsName(revealState))
		{
			yield return null;
		}
		if (enemyPortrait.round.preBattleConversation != null)
		{
			yield return new WaitForSeconds(0.5f);
			DialogueTree dialogueSystem = ObjectPool.GetObjectFromResource<DialogueTree>("Prefabs/GUI/DialogueSystem", Vector3.zero, false);
			dialogueSystem.transform.parent = GUICamera.instance.anchorMiddleCenter;
			dialogueSystem.transform.localPosition = new Vector3(0f, 0f, -400f);
			dialogueSystem.gameObject.SetActive(true);
			dialogueSystem.Init(GUICamera.instance.camera, enemyPortrait.round.preBattleConversation, false, null, false);
			while (dialogueSystem != null && dialogueSystem.gameObject.activeSelf)
			{
				yield return null;
			}
		}
		playerPortrait.animator.Play("Next_VS");
		yield return null;
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_tournament_versuslabel", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		while (playerPortrait.animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
		{
			yield return null;
		}
		nextButton.gameObject.SetActive(true);
		exitButton.gameObject.SetActive(true);
		Tweener tween = nextButton.transform.DOScale(new Vector3(0.2f, 0.2f, 1f), 0.35f).From().SetEase(Ease.OutBack);
		exitButton.transform.DOScale(new Vector3(0.2f, 0.2f, 1f), 0.35f).From().SetEase(Ease.OutBack);
		yield return tween.WaitForCompletion();
		scrollableArea.backgroundUIItem.enabled = true;
		nextButton.enabled = true;
		exitButton.enabled = true;
		if (System.Environment.GetEnvironmentVariable("PORT_TOURNY_SCREEN") != null && !portScreenChanged) { portScreenChanged = true; bool portrait = System.Environment.GetEnvironmentVariable("PORT_TOURNY_SCREEN") == "portrait"; UnityEngine.Debug.Log("[PortTournyScreen] " + (portrait ? "portrait" : "resize")); Screen.SetResolution(portrait ? 540 : 1280, portrait ? 960 : 720, false); if (portrait) yield break; yield return new WaitForSeconds(2f); } // PORTDEBUG-TEMP (10.2d): flip or resize the window inside the tournament, once
		if (System.Environment.GetEnvironmentVariable("PORT_TOURNAMENT_WIN") != null) { yield return new WaitForSeconds(1f); StartCoroutine(PlayTournamentVictory()); yield break; } // PORTDEBUG-TEMP (10.2d): the real victory path without the battles
		if (System.Environment.GetEnvironmentVariable("PORT_TOURNAMENT_AUTO") != null) { yield return new WaitForSeconds(1f); HandleOnNextClick(); } // PORTDEBUG-TEMP (10.2d): plays the next round by itself
	}

	private static bool portScreenChanged; // PORTDEBUG-TEMP (10.2d)

	[DebuggerHidden]
	private IEnumerator ActivateTofu()
	{
		TournamentEnemyPortrait enemyPortrait = enemyPortraits[TournamentTracker.currentRoundIndex];
		enemyPortrait.transform.localPosition += new Vector3(0f, 0f, -100f);
		enemyPortrait.tofuBackingAnimator.transform.parent = GUICamera.instance.anchorMiddleCenter;
		Vector3 newPosition = enemyPortrait.tofuBackingAnimator.transform.localPosition;
		newPosition.y = 0f;
		enemyPortrait.tofuBackingAnimator.transform.localPosition = newPosition;
		// Port-only: the tofu backing tint covered the phone width only (widened once per pooled portrait).
		Transform tofuTint = enemyPortrait.tofuBackingAnimator.transform.Find("Tint");
		if (tofuTint != null && tofuTint.localScale.x == 1f)
		{
			Widen(tofuTint, Mathf.Max(1f, VisibleNativeWidth() / 384f));
		}
		enemyPortrait.tofuAnimator.Play("Activate");
		enemyPortrait.tofuBackingAnimator.gameObject.SetActive(true);
		yield return null;
		yield return new WaitForSeconds(1f / 3f);
		enemyPortrait.tofuAnimator.transform.parent = GUICamera.instance.anchorMiddleCenter;
		enemyPortrait.tofuAnimator.transform.DOLocalMoveY(-17f, 1f / 3f, false).SetEase(Ease.InOutSine);
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_tournament_tofuintro", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		while (enemyPortrait.tofuAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
		{
			yield return null;
		}
		enemyPortrait.tofuSpriteRoulette.StartRoulette();
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_battle_tofu_rouletteloop", GFAudioManager.SFX_GROUP, "roulette", 1f, 0f, true, false);
		while (!PortPointer.MouseDown())
		{
			yield return null;
		}
		enemyPortrait.tofuSpriteRoulette.StopRoulette();
		GFAudioManager.instance.StopById("roulette");
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_battle_tofu_roulettestop", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		List<TournamentTofuType> exclusions = new List<TournamentTofuType>();
		if (Player.instance.allPartyAlive)
		{
			exclusions.Add(TournamentTofuType.Revive);
		}
		int totalWeight = 0;
		int len = enemyPortrait.round.tofuData.Count;
		for (int i = 0; i < len; i++)
		{
			if (!exclusions.Contains((TournamentTofuType)i))
			{
				totalWeight += enemyPortrait.round.tofuData[i].weight;
			}
		}
		TournamentTofuType tofuType = TournamentTofuType.Revive;
		TournamentTofuData tofuData = null;
		int randomValue = Random.Range(0, totalWeight);
		int checkValue = 0;
		for (int j = 0; j < len; j++)
		{
			if (!exclusions.Contains((TournamentTofuType)j))
			{
				checkValue += enemyPortrait.round.tofuData[j].weight;
				if (randomValue < checkValue)
				{
					tofuType = (TournamentTofuType)j;
					tofuData = enemyPortrait.round.tofuData[j];
					break;
				}
			}
		}
		enemyPortrait.tofuSprite.SetSprite(tofuSpriteNames[tofuType]);
		enemyPortrait.tofuHeaderText.text = Language.Get(tofuNames[tofuType], "MENUS,GUI");
		enemyPortrait.tofuDescriptionText.text = Language.Get(tofuDescriptions[tofuType], "MENUS,GUI");
		int tofuNumber = Random.Range(tofuData.minValue, tofuData.maxValue + 1);
		enemyPortrait.tofuNumberText.text = tofuNumber.ToString();
		enemyPortrait.tofuNumberText.gameObject.SetActive(tofuType != TournamentTofuType.Revive);
		if (tofuType == TournamentTofuType.TeamHeal || tofuType == TournamentTofuType.Spicy)
		{
			enemyPortrait.chooseGrp.SetActive(false);
		}
		enemyPortrait.tofuAnimator.Play("Selected");
		yield return null;
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_tournament_tofutextappear", GFAudioManager.SFX_GROUP, string.Empty, 1f, 1f, false, false);
		while (enemyPortrait.tofuAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
		{
			yield return null;
		}
		tofuTarget = null;
		switch (tofuType)
		{
		case TournamentTofuType.SingleHeal:
			yield return StartCoroutine(ApplySingleHealTofu(tofuNumber));
			break;
		case TournamentTofuType.TeamHeal:
			yield return StartCoroutine(ApplyTeamHealTofu(tofuNumber));
			break;
		case TournamentTofuType.Revive:
			yield return StartCoroutine(ApplyReviveTofu(tofuNumber));
			break;
		case TournamentTofuType.Spicy:
			yield return StartCoroutine(ApplySpicyTofu(tofuNumber));
			break;
		}
		enemyPortrait.tofuAnimator.Play("Outro");
		enemyPortrait.tofuBackingAnimator.Play("Outro");
		yield return null;
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_tournament_tofupartend", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		while (enemyPortrait.tofuAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
		{
			yield return null;
		}
		enemyPortrait.tofuBackingAnimator.gameObject.SetActive(false);
		enemyPortrait.transform.localPosition += new Vector3(0f, 0f, 100f);
		enemyPortrait.tofuAnimator.transform.parent = enemyPortrait.transform;
		enemyPortrait.tofuBackingAnimator.transform.parent = enemyPortrait.transform;
		TournamentTracker.CompleteCurrentRound();
		StartCoroutine(MoveToNextRound());
	}

	[DebuggerHidden]
	private IEnumerator ApplyReviveTofu(int value)
	{
		mySquad.ShowNow();
		mySquad.CharacterSelected += HandleCharacterSelectedForReviveTofu;
		float startTime = 0f;
		for (int i = 0; i < mySquad.slots.Count; i++)
		{
			if (mySquad.slots[i].character != null && mySquad.slots[i].character.isDead)
			{
				mySquad.slots[i].arrowGrp.SetActive(true);
				mySquad.slots[i].arrowAnimator.Play("Idle", 0, startTime);
				startTime += 0.075f;
			}
		}
		while (tofuTarget == null)
		{
			yield return null;
		}
		for (int j = 0; j < mySquad.slots.Count; j++)
		{
			mySquad.slots[j].arrowGrp.SetActive(false);
		}
		tofuTarget.hitPoints = tofuTarget.maxHitPoints;
		yield return new WaitForSeconds(0.5f);
		mySquad.HideNow();
	}

	[DebuggerHidden]
	private IEnumerator ApplySingleHealTofu(int value)
	{
		mySquad.ShowNow();
		mySquad.CharacterSelected += HandleCharacterSelectedForHealTofu;
		float startTime = 0f;
		for (int i = 0; i < mySquad.slots.Count; i++)
		{
			if (mySquad.slots[i].character != null)
			{
				mySquad.slots[i].arrowGrp.SetActive(true);
				mySquad.slots[i].arrowAnimator.Play("Idle", 0, startTime);
				startTime += 0.075f;
			}
		}
		while (tofuTarget == null)
		{
			yield return null;
		}
		for (int j = 0; j < mySquad.slots.Count; j++)
		{
			mySquad.slots[j].arrowGrp.SetActive(false);
		}
		int hitPointsToApply = value;
		while (hitPointsToApply >= 1)
		{
			tofuTarget.hitPoints = tofuTarget.hitPoints + 1;
			hitPointsToApply--;
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_tournament_healthcountup_loop", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
			yield return new WaitForSeconds(0.1f);
		}
		yield return new WaitForSeconds(0.5f);
		mySquad.HideNow();
	}

	[DebuggerHidden]
	private IEnumerator ApplyTeamHealTofu(int value)
	{
		mySquad.ShowNow();
		yield return new WaitForSeconds(1f);
		int len = mySquad.slots.Count;
		int hitPointsToApply = value;
		while (hitPointsToApply >= 1)
		{
			for (int i = 0; i < len; i++)
			{
				if (mySquad.slots[i].character != null && !mySquad.slots[i].character.isDead)
				{
					mySquad.slots[i].character.hitPoints = mySquad.slots[i].character.hitPoints + 1;
				}
			}
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_tournament_healthcountup_loop", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
			hitPointsToApply--;
			yield return new WaitForSeconds(0.1f);
		}
		yield return new WaitForSeconds(0.5f);
		mySquad.HideNow();
	}

	[DebuggerHidden]
	private IEnumerator ApplySpicyTofu(int value)
	{
		nextBattleDefinition.startingAttackBonus = value;
		while (!PortPointer.MouseDown())
		{
			yield return null;
		}
	}

	[DebuggerHidden]
	private IEnumerator ProcessRewards()
	{
		if (_definition.figureRewards.Count <= portRewardsGiven) // Port-only: was Count < 1; skips figures already given before a flip reload
		{
			yield break;
		}
		figureRevealCamera.enabled = true;
		int len = _definition.figureRewards.Count;
		for (int i = portRewardsGiven; i < len; i++) // Port-only: starts at portRewardsGiven (was 0)
		{
			CharacterRewardData rewardData = _definition.figureRewards[i];
			CharacterDefinition character = GameManager.instance.characterDatabase.GetCharacter(rewardData.characterUID);
			Player.instance.AddCharacter(CharacterRoller.RollCharacterData(character, -1, character.uid, rewardData.characterLvl));
			Player.instance.AddToParty(Player.instance.characters.GetLastItem());
			portRewardsGiven = i + 1; // Port-only
			ShopFigure figureData = new ShopFigure();
			figureData.level = rewardData.characterLvl;
			figureData.characterUID = rewardData.characterUID;
			yield return StartCoroutine(RevealFigure(figureData));
		}
		figureReveal.figureRevealAnimator.Play("NewFigureReveal_Fig_outro");
		figureReveal.figureRevealScreenAnimator.Play("NewFigureReveal_Outro");
		yield return null;
		while (figureReveal.figureRevealAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f || figureReveal.figureRevealScreenAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
		{
			yield return null;
		}
		figureRevealCamera.enabled = false;
	}

	[DebuggerHidden]
	private IEnumerator RevealFigure(ShopFigure figureData)
	{
		bool firstReveal = !figureReveal.gameObject.activeSelf;
		if (!firstReveal)
		{
			figureReveal.figureRevealAnimator.Play("NewFigureReveal_Fig_outro");
			yield return new WaitForEndOfFrame();
			while (figureReveal.figureRevealAnimator.IsName("NewFigureReveal_Fig_outro") && figureReveal.figureRevealAnimator.NormalizedTime() < 0.9f)
			{
				yield return new WaitForEndOfFrame();
			}
		}
		figureReveal.figureRevealBoxGroupAnimator.Play("empty");
		figureReveal.newFigureBacking.SetActive(true);
		figureReveal.RemoveBlindBox();
		if (figureData == null)
		{
			yield break;
		}
		CharacterDefinition currentRevealCharacterDef = GameManager.instance.characterDatabase.GetCharacter(figureData.characterUID);
		bool isNewFigure = !Player.instance.HasAcquiredCharacter(currentRevealCharacterDef);
		figureReveal.figureRevealToyBox.figureData = figureData;
		figureReveal.figureRevealToyBox.UpdateBoxForCharacter(currentRevealCharacterDef, true);
		figureReveal.newFigureBacking.SetActive(isNewFigure);
		Player.instance.AcquireCharacter(figureData.characterUID);
		if (figureReveal.figureRevealToyBox.figure != null)
		{
			figureReveal.figureRevealToyBox.figure.SetActive(false);
		}
		yield return new WaitForSeconds(0.2f);
		GFAudioManager.instance.PlayClipFromResources((!firstReveal) ? "Audio/SFX/sfx_menus_newfigreveal_subsequentfigappear" : "Audio/SFX/sfx_menus_newfigreveal_firstfigappear", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		figureReveal.gameObject.SetActive(true);
		figureReveal.figuresDiscoveredAmt.gameObject.transform.parent.gameObject.SetActive(isNewFigure);
		figureReveal.figuresDiscoveredAmt.text = Mathf.Max(0, Player.instance.charactersAcquired.Count - 1).ToString() + " /" + (GameManager.instance.characterDatabase.totalCharacters - 1).ToString();
		figureReveal.figuredRevealName.text = Language.Get(currentRevealCharacterDef.characterNameKey, "NPCS,FIGS");
		if (figureReveal.figureRevealToyBox.figure != null)
		{
			figureReveal.figureRevealToyBox.figure.transform.DOKill(false);
			figureReveal.figureRevealToyBox.figure.transform.localEulerAngles = new Vector3(currentRevealCharacterDef.shopFigureRotationOffset.x, currentRevealCharacterDef.shopFigureRotationOffset.y + 180f, currentRevealCharacterDef.shopFigureRotationOffset.z);
		}
		if (firstReveal)
		{
			figureReveal.figureRevealAnimator.Play("NewFigureReveal_Fig_Intro");
			figureReveal.figureRevealScreenAnimator.Play("NewFigureReveal_Intro");
		}
		else
		{
			while (figureReveal.figureRevealAnimator.IsName("NewFigureReveal_Fig_Outro") && figureReveal.figureRevealAnimator.NormalizedTime() < 0.9f)
			{
				yield return new WaitForEndOfFrame();
			}
			figureReveal.figureRevealAnimator.Play("NewFigureReveal_Fig_Intro");
		}
		yield return new WaitForSeconds(0.1f);
		if (figureReveal.figureRevealToyBox.figure != null)
		{
			figureReveal.figureRevealToyBox.figure.SetActive(true);
		}
		figureReveal.waitToOpenBox = true;
		while (figureReveal.waitToOpenBox)
		{
			yield return new WaitForEndOfFrame();
		}
		figureReveal.figureRevealAnimator.Play("NewFigureReveal_Fig_Tap");
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_newfigreveal_open", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		yield return new WaitForSeconds(1.6f);
		if (!string.IsNullOrEmpty(currentRevealCharacterDef.shopRevealNameSoundPath))
		{
			GFAudioManager.instance.PlayClipFromResources(currentRevealCharacterDef.shopRevealNameSoundPath, GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
		yield return new WaitForSeconds(0.6f);
		figureReveal.figuresDiscoveredAmt.gameObject.transform.parent.gameObject.SetActive(isNewFigure);
		figureReveal.figuresDiscoveredAmt.text = Player.instance.charactersAcquired.Count.ToString() + "/" + (GameManager.instance.characterDatabase.totalCharacters - 1).ToString();
		figureReveal.figureRevealToyBox.figure.transform.DOLocalRotate(new Vector3(0f, 900f, 0f), 25f, RotateMode.FastBeyond360);
		while (!PortPointer.MouseDown())
		{
			yield return null;
		}
	}

	private void HandleCharacterSelectedForReviveTofu(Character character)
	{
		if (character.isDead)
		{
			mySquad.CharacterSelected -= HandleCharacterSelectedForReviveTofu;
			tofuTarget = character;
		}
	}

	private void HandleCharacterSelectedForHealTofu(Character character)
	{
		if (!character.isDead)
		{
			mySquad.CharacterSelected -= HandleCharacterSelectedForHealTofu;
			tofuTarget = character;
		}
	}

	private void HandleOnScroll(tk2dUIScrollableArea obj)
	{
		Vector3 localPosition = backgroundSprite.transform.localPosition;
		backgroundSprite.transform.localPosition = new Vector3(localPosition.x, backgroundYLimit * obj.Value, localPosition.z);
	}

	private void HandleOnNextClick()
	{
		if (clickedNext)
		{
			return;
		}
		clickedNext = true;
		TournamentRound currentRound = TournamentTracker.currentRound;
		NPCDefinition nPCDef = GameManager.instance.npcDatabase.GetNPCDef(currentRound.opponentNPCIndex);
		nextBattleDefinition.enemyName = Language.Get(nPCDef.nameKey, "NPCS,FIGS");
		nextBattleDefinition.enemyDefeatedMsg = nPCDef.name;
		nextBattleDefinition.enemyPortraitSprite = nPCDef.preBattleSprite;
		nextBattleDefinition.enemyCharacterName = nPCDef.characterType;
		nextBattleDefinition.coinReward = currentRound.coinReward;
		nextBattleDefinition.xpReward = currentRound.xpReward;
		if (string.IsNullOrEmpty(currentRound.battleThemePath))
		{
			nextBattleDefinition.battleThemePath = "Audio/Music/music_battle-tournament";
		}
		else
		{
			nextBattleDefinition.battleThemePath = currentRound.battleThemePath;
		}
		nextBattleDefinition.playerAIType = currentRound.playerAIType;
		if (initDefinition != null)
		{
			nextBattleDefinition.districtLocation = initDefinition.district;
		}
		for (int i = 0; i < currentRound.figures.Count; i++)
		{
			nextBattleDefinition.enemyTeam.Add(new Character(i, currentRound.figures[i]));
		}
		PreBattleController.battleDefinition = nextBattleDefinition;
		blackness.gameObject.GetComponent<MeshRenderer>().enabled = true;
		DOTween.ToAlpha(() => blackness.color, delegate(Color x)
		{
			blackness.color = x;
		}, 1f, 0.3f).SetEase(Ease.InCubic).OnComplete(delegate
		{
			LoadingScreenCover.LoadScene("PreBattle", false, null);
		});
	}

	private void HandleOnExitClick()
	{
		StartCoroutine(ShowWarningDialog());
	}

	[DebuggerHidden]
	private IEnumerator ShowWarningDialog()
	{
		PopupDialog dialog = ObjectPool.GetObjectFromResource<PopupDialog>("Prefabs/GUI/PopUP_Window", Vector3.zero, false);
		dialog.transform.parent = GUICamera.instance.anchorMiddleCenter;
		dialog.transform.localPosition = new Vector3(0f, 0f, -500f);
		dialog.descriptionText.text = Language.Get("TOURNYEXITWARNING", "MENUS,GUI");
		dialog.gameObject.SetActive(true);
		while (dialog.gameObject.activeSelf)
		{
			yield return null;
		}
		if (dialog.isConfirmed)
		{
			TournamentTracker.FinishTournament();
			isDebugTournament = false;
			LoadingScreenCover.LoadScene(GameManager.instance.gameSettings.citySceneName, true, null);
		}
		else
		{
			ObjectPool.PoolObject(dialog.gameObject, false);
		}
	}
}
