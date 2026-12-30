using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using TMPro;
using UnityEngine;

public class VictoryScreen : MonoBehaviour
{
	public Transform coin;

	public Transform coinShineOverlays;

	public TextMeshPro currencyText;

	public ParticleSystem coinParticleSystem;

	public Animator animator;

	public AnimatorEventListener animatorEventListener;

	public Transform anchorUpperCenter;

	public Transform anchorLowerCenter;

	public float portraitSpacingActive = 100f;

	public float portraitSpacingInactive = 100f;

	public float portraitRevealStagger = 0.15f;

	public float portraitRemoveStagger = 0.05f;

	private List<Character> inactiveTeam;

	private List<ResultsScreenPortrait> activePortraits = new List<ResultsScreenPortrait>();

	private List<ResultsScreenPortrait> inactivePortraits = new List<ResultsScreenPortrait>();

	private bool waitForTap;

	private int currencyIncrement;

	private int leftover;

	private Player _player;

	private BattleDefinition _battleDefinition;

	private void OnEnable()
	{
		animatorEventListener.EventTriggered += HandleEventTriggered;
	}

	private void OnDisable()
	{
		animatorEventListener.EventTriggered -= HandleEventTriggered;
	}

	private void OnDestroy()
	{
		_player = null;
	}

	private void Update()
	{
		if (waitForTap && (PortPointer.MouseDown() || PortKeys.ConfirmDown())) // Port-only: Enter/Space/pad A too (PortKeys.Confirm)
		{
			waitForTap = false;
			StartCoroutine(CollectCoins());
		}
	}

	private void HandleEventTriggered(AnimationEvent obj)
	{
		if (obj.stringParameter == "addCurrency")
		{
			waitForTap = true;
		}
		else if (obj.stringParameter == "introComplete")
		{
			StartCoroutine(ShowPortraits());
		}
	}

	public void Init(Player player, BattleDefinition battleDefinition)
	{
		_player = player;
		_battleDefinition = battleDefinition;
		activePortraits.Clear();
		inactivePortraits.Clear();
		inactiveTeam = _player.activeParty.FindAll((Character obj) => !_player.activeTeam.Contains(obj));
		currencyText.text = ((battleDefinition != null) ? _battleDefinition.coinReward : GameManager.instance.gameSettings.currencyPerBattle).ToString();
		PortWidenBlackFade(); // Port-only
		PortWiden.CoverAll(transform, false, "Backing1", "Backing2"); // Port-only: the VICTORY band was phone-width
		if (_battleDefinition == null)
		{
			return;
		}
		if (!string.IsNullOrEmpty(_battleDefinition.enemyGUID))
		{
			Player.instance.AddToDefeatedNPCs(_battleDefinition.enemyGUID);
		}
		if (!string.IsNullOrEmpty(_battleDefinition.enemyDefeatedMsg))
		{
			CommunicatorManager.instance.UpdateMissionWithTargetMessage(_battleDefinition.enemyDefeatedMsg, 1);
		}
		switch (_battleDefinition.enemyCharacterName)
		{
		case CharacterName.Speedy:
			AchievementsDatabase.UnlockAchievementId("TTG_SPEEDYSMACKDOWN", 0, 0f);
			break;
		case CharacterName.SantaClaus:
			AchievementsDatabase.UnlockAchievementId("TTG_CHRISTMASCLASH", 0, 0f);
			break;
		case CharacterName.BwanaBeast:
			AchievementsDatabase.UnlockAchievementId("TTG_DONTCHABWANA", 0, 0f);
			break;
		case CharacterName.Trigon:
			AchievementsDatabase.UnlockAchievementId("TTG_TRIGONBEGONE", 0, 0f);
			break;
		}
	}

	// Port-only: the dim "BlackFade" (a flat black sprite, 694 wide, left edge at -347) only covered the phone width;
	// on a landscape screen widen it to the visible width (its animation adapter drives the scale, so set both).
	private bool portBlackFadeWidened;

	private void PortWidenBlackFade()
	{
		Transform fade = anchorUpperCenter.Find("BlackFade");
		tk2dCameraAnchor anchor = anchorUpperCenter.GetComponent<tk2dCameraAnchor>();
		tk2dCamera cam = (anchor != null && anchor.AnchorCamera != null) ? anchor.AnchorCamera.GetComponent<tk2dCamera>() : null;
		if (portBlackFadeWidened || Screen.width <= Screen.height || fade == null || cam == null)
		{
			return;
		}
		float k = Mathf.Max(1f, cam.ScreenExtents.width * 1.02f / (-2f * fade.localPosition.x));
		tk2dAnimationAdapter adapter = fade.GetComponent<tk2dAnimationAdapter>();
		tk2dSprite sprite = fade.GetComponent<tk2dSprite>();
		Vector3 scale = new Vector3(sprite.scale.x * k, sprite.scale.y, sprite.scale.z);
		sprite.scale = scale;
		if (adapter != null)
		{
			adapter.scale = scale;
		}
		fade.localPosition = new Vector3(fade.localPosition.x * k, fade.localPosition.y, fade.localPosition.z);
		portBlackFadeWidened = true;
	}

	[DebuggerHidden]
	private IEnumerator ShowPortraits()
	{
		ResultsScreenPortrait portrait = null;
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_results_xprise", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0.5f, false, false);
		int len = _player.activeTeam.Count;
		Character character = null;
		Vector3 newPosition = new Vector2(portraitSpacingActive * (float)(len - 1) * -0.5f, 140f);
		for (int i = 0; i < len; i++)
		{
			character = _player.activeTeam[i];
			int xpAmount = 0;
			if (_battleDefinition != null)
			{
				if (character.isDead)
				{
					xpAmount = Mathf.CeilToInt((float)_battleDefinition.xpReward * 0.5f);
				}
				else if (BattleController.instance.HasCharacterParticipated(character))
				{
					xpAmount = _battleDefinition.xpReward;
				}
				else
				{
					xpAmount = Mathf.CeilToInt((float)_battleDefinition.xpReward * 0.75f);
				}
			}
			portrait = ObjectPool.GetObjectFromResource<ResultsScreenPortrait>("Prefabs/GUI/Battle/ResultsScreenPortrait", Vector3.zero, false);
			portrait.Init(character, xpAmount);
			portrait.transform.parent = anchorLowerCenter;
			portrait.transform.localPosition = newPosition;
			portrait.gameObject.SetActive(true);
			activePortraits.Add(portrait);
			newPosition.x += portraitSpacingActive;
			yield return new WaitForSeconds(portraitRevealStagger);
		}
		len = inactiveTeam.Count;
		newPosition = new Vector3(portraitSpacingInactive * (float)(len - 1) * -0.5f, 60f, -30f);
		for (int j = 0; j < len; j++)
		{
			character = inactiveTeam[j];
			int xpAmount2 = 0;
			if (_battleDefinition != null)
			{
				xpAmount2 = ((!character.isDead) ? Mathf.CeilToInt((float)_battleDefinition.xpReward * 0.15f) : 0);
			}
			portrait = ObjectPool.GetObjectFromResource<ResultsScreenPortrait>("Prefabs/GUI/Battle/ResultsScreenPortraitInactive", Vector3.zero, false);
			portrait.Init(character, xpAmount2);
			portrait.transform.parent = anchorLowerCenter;
			portrait.transform.localPosition = newPosition;
			portrait.gameObject.SetActive(true);
			inactivePortraits.Add(portrait);
			newPosition.x += portraitSpacingInactive;
			yield return new WaitForSeconds(portraitRevealStagger);
		}
	}

	[DebuggerHidden]
	private IEnumerator CollectCoins()
	{
		WalletGUI walletGUI = BattleController.instance.walletGUI;
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_results_coinsadd", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0.1f, false, false);
		coin.gameObject.SetActive(false);
		coinShineOverlays.gameObject.SetActive(false);
		walletGUI.transform.localPosition += (Vector3)new Vector2(0f, 100f);
		walletGUI.Show();
		int count = (_battleDefinition != null) ? _battleDefinition.coinReward : GameManager.instance.gameSettings.currencyPerBattle;
		currencyIncrement = Mathf.Max(1, Mathf.FloorToInt(count / coinParticleSystem.maxParticles));
		leftover = (coinParticleSystem.maxParticles < count) ? (count % coinParticleSystem.maxParticles) : 0;
		ParticleSystem.EmissionModule emission = coinParticleSystem.emission;
		emission.SetBursts(new ParticleSystem.Burst[1]
		{
			new ParticleSystem.Burst(0f, (short)count)
		});
		coinParticleSystem.gameObject.SetActive(true);
		walletGUI.particleAttractor.ParticleDestroyed += HandleOnParticleDestroyed;
		walletGUI.particleAttractor.AttractParticleSystem(coinParticleSystem);
		while (walletGUI.particleAttractor.numParticleSystems >= 1)
		{
			yield return null;
		}
		walletGUI.particleAttractor.ParticleDestroyed -= HandleOnParticleDestroyed;
		coinParticleSystem.gameObject.SetActive(false);
		yield return new WaitForSeconds(1.75f);
		BattleController.instance.levelUpScreen.CheckQueue();
		while (BattleController.instance.levelUpScreen.gameObject.activeSelf)
		{
			yield return null;
		}
		yield return new WaitForSeconds(0.5f);
		StartCoroutine(PlayExit());
	}

	private void HandleOnParticleDestroyed()
	{
		int amount = currencyIncrement;
		if (leftover > 0)
		{
			amount++;
			leftover--;
		}
		BattleController.instance.walletGUI.AddToWallet(amount);
	}

	[DebuggerHidden]
	private IEnumerator PlayExit()
	{
		animator.Play("Outro");
		int len = activePortraits.Count;
		for (int i = 0; i < len; i++)
		{
			activePortraits[i].animator.Play("Outro");
			yield return new WaitForSeconds(portraitRemoveStagger);
		}
		len = inactivePortraits.Count;
		for (int j = 0; j < len; j++)
		{
			inactivePortraits[j].animator.Play("Outro");
			yield return new WaitForSeconds(portraitRemoveStagger);
		}
		GFAudioManager.instance.FadeOut("music_results", 1f);
		yield return new WaitForSeconds(1f);
		Player.instance.Save();
		string sceneName;
		if (TournamentTracker.isTournamentActive)
		{
			sceneName = "Tournament";
		}
		else if (ChallengeModeManager.isChallengeModeActive)
		{
			ChallengeModeManager.challengeWon = true;
			sceneName = "Challenge";
		}
		else
		{
			sceneName = GameManager.instance.gameSettings.citySceneName;
		}
		LoadingScreenCover.LoadScene(sceneName, true, null);
	}
}
