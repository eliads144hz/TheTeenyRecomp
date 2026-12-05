using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using DG.Tweening;
using UnityEngine;

public class PreBattleController : MonoBehaviour
{
	public static BattleDefinition battleDefinition;

	public tk2dCamera mainCamera;

	public tk2dCamera guiCamera2;

	public tk2dTintAdapter backgroundTintAdapter;

	public tk2dSprite whiteCover;

	public AudioSource preBattleMusic;

	public VersusScreen versusScreen;

	public TeamSelectScreen teamSelectScreen;

	public Animator handheld;

	public HandheldConsole handheldConsole;

	public PreBattleParty preBattleParty;

	public tk2dUIItem exitButton;

	public tk2dSprite exitButtonSprite;

	public CharacterInfoBox characterInfoBox;

	public ChallengeModePreBattle challengeModePreBattle;

	public AudioClip sfxHandheldOpen;

	public float fadeStartDelay;

	public float fadeDuration = 1.45f;

	public Ease fadeEase = Ease.InSine;

	private void Awake()
	{
		handheld.gameObject.SetActive(false);
		exitButton.gameObject.SetActive(false);
		if (!versusScreen.gameObject.activeSelf)
		{
			versusScreen.gameObject.SetActive(true);
		}
	}

	private void OnEnable()
	{
		exitButton.OnClick += HandleExitClick;
		Input.multiTouchEnabled = false;
	}

	private void OnDisable()
	{
		exitButton.OnClick -= HandleExitClick;
		Input.multiTouchEnabled = true;
	}

	[DebuggerHidden]
	private IEnumerator Start()
	{
		while (!LoadingScreenCover.allowInit)
		{
			yield return null;
		}
		Player.instance.activeTeam.Clear();
		teamSelectScreen.Init(Player.instance, battleDefinition);
		teamSelectScreen.preBattleParty.EnableButtons(false);
		NPCDefinition robinDef = GameManager.instance.npcDatabase.GetNPCDefByType(CityCharacter.RobinType);
		versusScreen.playerPortraitSprite.SetSprite(robinDef.battleIconSpriteCollection, robinDef.preBattleSprite);
		versusScreen.playerNameText.text = Language.Get(robinDef.nameKey, "NPCS,FIGS");
		NPCDefinition npcDef = GameManager.instance.npcDatabase.GetNPCDefByType(battleDefinition.enemyCharacterName);
		if (npcDef != null)
		{
			if (!string.IsNullOrEmpty(npcDef.preBattleSprite))
			{
				versusScreen.enemyPortraitSprite.SetSprite(npcDef.battleIconSpriteCollection, npcDef.preBattleSprite);
			}
			battleDefinition.useDefaultPreBattleSound = npcDef.useDefaultPreBattleSounds;
			battleDefinition.soundData = npcDef.preBattleSoundData;
			battleDefinition.countdownCharacterUID = npcDef.countdownCharacterUID;
		}
		versusScreen.enemyNameText.text = battleDefinition.enemyName;
		int len = teamSelectScreen.enemyPortraits.Count;
		for (int i = 0; i < len; i++)
		{
			EnemyPortrait portrait = teamSelectScreen.enemyPortraits[i];
			if (i < battleDefinition.enemyTeam.Count)
			{
				portrait.Init(battleDefinition.enemyTeam[i]);
			}
			else
			{
				portrait.gameObject.SetActive(false);
			}
		}
		List<string> checkList = new List<string>();
		len = Player.instance.activeParty.Count;
		for (int j = 0; j < len; j++)
		{
			if (!checkList.Contains(Player.instance.activeParty[j].characterDefinition.shopFigurePath))
			{
				StartCoroutine(WaitForRequest(Resources.LoadAsync(Player.instance.activeParty[j].characterDefinition.shopFigurePath)));
				checkList.Add(Player.instance.activeParty[j].characterDefinition.shopFigurePath);
			}
		}
		yield return new WaitForSeconds(3f);
		versusScreen.animator.enabled = false;
		DOTween.ToAlpha(() => versusScreen.backingSprite.color, delegate(Color x)
		{
			versusScreen.backingSprite.color = x;
		}, 0f, 0.35f);
		DOTween.ToAlpha(() => versusScreen.backingTopSprite.color, delegate(Color x)
		{
			versusScreen.backingTopSprite.color = x;
		}, 0f, 0.35f);
		DOTween.ToAlpha(() => versusScreen.backingBottomSprite.color, delegate(Color x)
		{
			versusScreen.backingBottomSprite.color = x;
		}, 0f, 0.35f);
		DOTween.ToAlpha(() => versusScreen.stripSprite.color, delegate(Color x)
		{
			versusScreen.stripSprite.color = x;
		}, 0f, 0.35f);
		DOTween.ToAlpha(() => versusScreen.stripSprite2.color, delegate(Color x)
		{
			versusScreen.stripSprite2.color = x;
		}, 0f, 0.35f);
		DOTween.To(() => versusScreen.vsSprite.scale, delegate(Vector3 x)
		{
			versusScreen.vsSprite.scale = x;
		}, new Vector3(0f, 0f, 1f), 0.35f).SetEase(Ease.InBack);
		versusScreen.playerNameText.transform.parent = versusScreen.animator.transform;
		versusScreen.enemyNameText.transform.parent = versusScreen.animator.transform;
		// Port-only: 400 clears a 384-wide phone; on a wider screen slide the names out by the extra half-width too.
		tk2dCamera portCam = versusScreen.GetComponentInParent<tk2dCamera>();
		float portSlide = 400f + ((portCam != null) ? Mathf.Max(0f, portCam.ScreenExtents.width * 0.5f - 192f) : 0f);
		versusScreen.playerNameText.transform.DOLocalMoveX(0f - portSlide, 0.25f).SetRelative().SetEase(Ease.InBack);
		versusScreen.enemyNameText.transform.DOLocalMoveX(portSlide, 0.25f).SetRelative().SetEase(Ease.InBack);
		versusScreen.playerPortraitSprite.transform.parent = teamSelectScreen.playerBar;
		versusScreen.enemyPortraitSprite.transform.parent = teamSelectScreen.enemyBar;
		versusScreen.playerPortraitSprite.transform.DOLocalMove(new Vector3(-135f, 0f, versusScreen.playerPortraitSprite.transform.localPosition.z), 0.35f).SetEase(Ease.OutSine);
		versusScreen.enemyPortraitSprite.transform.DOLocalMove(new Vector3(135f, 0f, versusScreen.enemyPortraitSprite.transform.localPosition.z), 0.35f).SetEase(Ease.OutSine);
		BattleCharacterSounds.BattleCharacterSoundData soundData = null;
		if (!battleDefinition.useDefaultPreBattleSound)
		{
			if (battleDefinition.soundData != null && battleDefinition.soundData.soundPaths.Count > 0 && UnityEngine.Random.value < battleDefinition.soundData.probability)
			{
				soundData = battleDefinition.soundData;
			}
		}
		else if (GameManager.instance.gameSettings.defaultPreBattleSoundData.soundPaths.Count > 0 && UnityEngine.Random.value < GameManager.instance.gameSettings.defaultPreBattleSoundData.probability)
		{
			soundData = GameManager.instance.gameSettings.defaultPreBattleSoundData;
		}
		if (soundData != null)
		{
			GFAudioManager.instance.PlayClipFromResources(soundData.GetRandomSound(), GFAudioManager.VOICEOVER_GROUP, string.Empty, 1f, 0f, false, false);
		}
		yield return new WaitForSeconds(0.35f);
		versusScreen.playerPortraitSprite.transform.DOLocalMoveX(-400f, 0.25f).SetEase(Ease.OutSine);
		versusScreen.GetComponent<BoxCollider2D>().enabled = false;
		yield return new WaitForSeconds(0.25f);
		handheld.gameObject.SetActive(true);
		GFAudioManager.instance.PlayClip(sfxHandheldOpen, 1f, false, 0.25f, 128, GFAudioManager.SFX_GROUP, false);
		preBattleMusic.Play();
		exitButton.gameObject.SetActive(true);
		teamSelectScreen.goButton.OnClick += HandleOnGoClick;
		yield return Resources.UnloadUnusedAssets();
		yield return new WaitForSeconds(1.5f);
		teamSelectScreen.preBattleParty.EnableButtons(true);
		if (System.Environment.GetEnvironmentVariable("PORT_FLIP_INTRO") == "prebattle" && !portFlipped) { portFlipped = true; Screen.SetResolution(540, 960, false); yield break; } // PORTDEBUG-TEMP (10.0h): flip during pre-battle, once
		if (System.Environment.GetEnvironmentVariable("PORT_FLIP_INTRO") == "prebattle-mode" && !portFlipped) { portFlipped = true; while (ChallengeModeManager.modeDefinition == null) yield return null; yield return new WaitForSeconds(3f); UnityEngine.Debug.Log("[PortFlip] mode=" + ChallengeModeManager.modeDefinition.challengeModeType); Screen.SetResolution(540, 960, false); yield break; } // PORTDEBUG-TEMP (10.0h): flip after the JLA roulette picked its mode, once
		if (teamSelectScreen.preBattleParty.PortPlaceTeam()) { yield return new WaitForSeconds(3f); while (battleDefinition.type == BattleType.Challenge && ChallengeModeManager.modeDefinition == null) yield return null; HandleOnGoClick(); } // PORTDEBUG-TEMP (10.0d)
	}

	private static bool portFlipped; // PORTDEBUG-TEMP (10.0h)

	private void HandleExitClick()
	{
		string sceneName;
		if (battleDefinition.type == BattleType.Tournament)
		{
			StartCoroutine(ShowWarningDialog());
			return;
		}
		if (battleDefinition.type == BattleType.Challenge)
		{
			battleDefinition = null;
			sceneName = "Challenge";
		}
		else
		{
			battleDefinition = null;
			SaveUtility.SetString("AFTER_BATTLE_CONVO", string.Empty, false);
			sceneName = GameManager.instance.gameSettings.citySceneName;
		}
		LoadingScreenCover.LoadScene(sceneName, true, null);
	}

	[DebuggerHidden]
	private IEnumerator ShowWarningDialog()
	{
		PopupDialog dialog = ObjectPool.GetObjectFromResource<PopupDialog>("Prefabs/GUI/PopUP_Window", Vector3.zero, false);
		dialog.gameObject.SetLayerRecursively(LayerMask.NameToLayer("UI2"));
		dialog.transform.parent = guiCamera2.transform;
		dialog.transform.localPosition = new Vector3(0f, 0f, 200f);
		dialog.descriptionText.text = Language.Get("TOURNYEXITWARNING", "MENUS,GUI");
		dialog.gameObject.SetActive(true);
		while (dialog.gameObject.activeSelf)
		{
			yield return null;
		}
		if (dialog.isConfirmed)
		{
			TournamentTracker.FinishTournament();
			LoadingScreenCover.LoadScene(GameManager.instance.gameSettings.citySceneName, true, null);
		}
		else
		{
			ObjectPool.PoolObject(dialog.gameObject, false);
		}
	}

	private void HandleOnGoClick()
	{
		Player player = Player.instance;
		if (battleDefinition.type == BattleType.Normal)
		{
			player.IncreaseCurrentTime(20);
		}
		player.activeTeam.Clear();
		player.AddToTeam(handheldConsole.centerArrow.character);
		player.AddToTeam(handheldConsole.leftArrow.character);
		player.AddToTeam(handheldConsole.rightArrow.character);
		if (battleDefinition.type == BattleType.Challenge && ChallengeModeManager.modeDefinition.challengeModeType == ChallengeModeType.SurpriseSquad)
		{
			for (int i = 0; i < preBattleParty.slots.Count; i++)
			{
				if (preBattleParty.slots[i].portraitSprite != null)
				{
					preBattleParty.slots[i].portraitSprite.color = new Color(0.5f, 0.5f, 0.5f);
				}
			}
		}
		StartCoroutine(TransitionToBattle());
	}

	[DebuggerHidden]
	private IEnumerator TransitionToBattle()
	{
		exitButton.gameObject.SetActive(false);
		if (characterInfoBox != null)
		{
			characterInfoBox.gameObject.SetActive(false);
		}
		if (battleDefinition.type == BattleType.Challenge)
		{
			if (ChallengeModeManager.modeDefinition.challengeModeType == ChallengeModeType.KeepItClassy)
			{
				battleDefinition.enemyTeam.Clear();
				battleDefinition.enemyTeam.AddRange(ChallengeModeBattleRandomizor.GetClassyEnemyCharacters(Player.instance.activeTeam, false));
			}
			if (challengeModePreBattle != null)
			{
				challengeModePreBattle.AnimateOutChallengeModeButton();
			}
		}
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_prebattle_gobutton", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		backgroundTintAdapter.tintColor = new Color(1f, 1f, 1f, 0f);
		whiteCover.color = new Color(1f, 1f, 1f, 0f);
		whiteCover.gameObject.SetActive(true);
		DOTween.Kill(teamSelectScreen.goButtonScaleGroup);
		teamSelectScreen.goButtonScaleGroup.localScale = Vector3.one;
		Sequence seq = DOTween.Sequence();
		seq.Append(DOTween.ToAlpha(() => backgroundTintAdapter.tintColor, delegate(Color x)
		{
			backgroundTintAdapter.tintColor = x;
		}, 1f, 1f));
		seq.Insert(0f, teamSelectScreen.playerBar.DOLocalMoveY(-200f, 0.45f).SetEase(Ease.InBack));
		seq.Insert(0f, teamSelectScreen.enemyBar.DOLocalMoveY(200f, 0.45f).SetEase(Ease.InBack));
		seq.Insert(0f, teamSelectScreen.goButtonScaleGroup.DOScale(0f, 0.45f).SetEase(Ease.InBack));
		seq.Insert(0f, teamSelectScreen.choosePartyText.transform.DOLocalMoveY(-200f, 0.45f).SetEase(Ease.InBack));
		float startTime = fadeStartDelay;
		int len = handheldConsole.arrows.Length;
		for (int i = 0; i < len; i++)
		{
			ShopFigureModel figureModel = handheldConsole.arrows[i].figureModel;
			if (figureModel != null)
			{
				if (figureModel.renderer != null)
				{
					seq.Insert(startTime, figureModel.renderer.material.DOFade(1f, "_TintColor", fadeDuration).SetEase(fadeEase));
				}
				if (figureModel.faceRenderer != null)
				{
					seq.Insert(startTime, figureModel.faceRenderer.material.DOFade(1f, "_TintColor", fadeDuration).SetEase(fadeEase));
				}
				if (figureModel.baseRenderer != null)
				{
					seq.Insert(startTime, figureModel.baseRenderer.material.DOFade(1f, "_TintColor", fadeDuration).SetEase(fadeEase));
				}
				ObjectPool.GetObjectFromResource("Prefabs/FX/SpawnHandHeld_ParticleSystem", handheldConsole.arrows[i].figurePosition.position, true);
			}
		}
		seq.Insert(1.45f, mainCamera.transform.DOLocalRotate(new Vector3(14f, 0f, 0f), 1f, RotateMode.Fast).SetEase(Ease.OutSine));
		seq.Insert(1.45f, DOTween.To(() => mainCamera.ZoomFactor, delegate(float x)
		{
			mainCamera.ZoomFactor = x;
		}, 10f, 1f).SetEase(Ease.InSine));
		seq.Insert(1.45f, DOTween.ToAlpha(() => whiteCover.color, delegate(Color x)
		{
			whiteCover.color = x;
		}, 1f, 1f).SetEase(Ease.OutSine));
		seq.Play();
		yield return new WaitForSeconds(1.45f);
		preBattleMusic.DOFade(0f, 0.9f);
		yield return seq.WaitForCompletion();
		preBattleMusic.DOKill();
		BattleController.battleDefinition = battleDefinition;
		battleDefinition = null;
		LoadingScreenCover.LoadScene("Battle", true, null);
	}

	private void RemoveFigureCallback(PreBattleArrow arrow)
	{
		ObjectPool.PoolObject(arrow.figureModel.gameObject, false);
		arrow.figureModel.transform.localRotation = Quaternion.identity;
		arrow.figureModel.transform.localScale = Vector3.one;
		arrow.character = null;
		arrow.figureModel = null;
	}

	[DebuggerHidden]
	private IEnumerator WaitForRequest(ResourceRequest request)
	{
		while (!request.isDone)
		{
			yield return null;
		}
		ObjectPool.instance.AddType(request.asset as GameObject, 1);
	}
}
