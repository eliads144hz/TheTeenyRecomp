using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class BattleController : MonoBehaviour
{
	public static BattleDefinition battleDefinition;

	public static BattleResult battleResult;

	private Action BattleIntroStarted__BackingField;

	private Action BattleStarted__BackingField;

	private Action BattleEnded__BackingField;

	private Action<Character> CharacterSwapInStart__BackingField;

	private Action<Character> CharacterSwappedIn__BackingField;

	private Action<Character> CharacterSwapOutStart__BackingField;

	private Action<Character> CharacterSwappedOut__BackingField;

	private Action WaitingStarted__BackingField;

	private Action WaitingEnded__BackingField;

	public Camera guiCamera;

	public SplitCameras splitCameras;

	public BattleCamera playerBattleCamera;

	public BattleCamera enemyBattleCamera;

	public ActionMeter playerActionMeter;

	public ActionMeter enemyActionMeter;

	public PortraitSwitcher playerPortraits;

	public PortraitSwitcher enemyPortraits;

	public TextMeshPro playerPortraitSwitcherTimer;

	public TextMeshPro enemyPortraitSwitcherTimer;

	public SimpleFaderTk2d blackFade;

	public PauseButton pauseButton;

	public DefeatScreen defeatScreen;

	public VictoryScreen victoryScreen;

	public PauseScreen pauseScreen;

	public LevelUpScreen levelUpScreen;

	public WalletGUI walletGUI;

	public BattleCountdown battleCountdown;

	[HideInInspector]
	public float goTapBonusMultiplier = 1f;

	public RuntimeAnimatorController battleSpawnAnimController;

	public Avatar battleSpawnAvatar;

	public RuntimeAnimatorController battleVictoryAnimController;

	public Vector3 secondCharacterOffset = new Vector3(1.5f, 0f, 0f);

	public Vector3 thirdCharacterOffset = new Vector3(-1.5f, 0f, 0f);

	public float explosionDelay = 3.5f;

	public float spawnStaggerDelay = 0.5f;

	public float fadeStartDelay;

	public float fadeDuration = 1f;

	public Ease fadeEaseFunction = Ease.InSine;

	[HideInInspector]
	public List<CharacterData> playerCharacters;

	[HideInInspector]
	public List<bool> playerCharactersEnabled;

	[HideInInspector]
	public List<CharacterData> enemyCharacters;

	[HideInInspector]
	public List<bool> enemyCharactersEnabled;

	[HideInInspector]
	public int testBattleArena = -1;

	[HideInInspector]
	public PlayerAIType playerAIType;

	private BattleCharacter _playerCharacter;

	private BattleCharacter _enemyCharacter;

	private List<Character> _playerParty;

	private List<Character> _enemyParty;

	private Dictionary<Character, int> swapInCounts;

	private Dictionary<Character, Dictionary<AbilityData, int>> abilityUseCounts;

	private bool _battleStarted;

	private bool _battleEnded;

	private float timeScaleWhenPaused = 1f;

	private float timeScaleWhenAbilityPaused = 1f;

	private bool _isViewingAbilityDescriptions;

	private bool _tofuUsed;

	private AbilityInfoBox infoBox;

	private AbilityButton selectedButton;

	private bool introCameraComplete;

	private List<BattleCharacter> benchedPlayerCharacters;

	private List<BattleCharacter> benchedEnemyCharacters;

	private bool _waiting;

	private AudioSource _battleTheme;

	public bool isViewingAbilityDescriptions
	{
		get
		{
			return _isViewingAbilityDescriptions;
		}
	}

	public bool waiting
	{
		get
		{
			return _waiting;
		}
	}

	public bool ignoreLongPress { get; set; }

	public bool tofuUsed
	{
		get
		{
			return _tofuUsed;
		}
		set
		{
			_tofuUsed = value;
		}
	}

	public bool battleStarted
	{
		get
		{
			return _battleStarted;
		}
	}

	public bool battleEnded
	{
		get
		{
			return _battleEnded;
		}
	}

	public bool isBattleRunning
	{
		get
		{
			return _battleStarted && !_battleEnded;
		}
	}

	public BattleCharacter playerCharacter
	{
		get
		{
			return _playerCharacter;
		}
	}

	public BattleCharacter enemyCharacter
	{
		get
		{
			return _enemyCharacter;
		}
	}

	public List<Character> playerParty
	{
		get
		{
			return _playerParty;
		}
	}

	public List<Character> enemyParty
	{
		get
		{
			return _enemyParty;
		}
	}

	public int numAliveInPlayerParty
	{
		get
		{
			int num = 0;
			for (int i = 0; i < _playerParty.Count; i++)
			{
				if (!_playerParty[i].isDead)
				{
					num++;
				}
			}
			return num;
		}
	}

	public bool isPlayerPartyDead
	{
		get
		{
			for (int i = 0; i < _playerParty.Count; i++)
			{
				if (!_playerParty[i].isDead)
				{
					return false;
				}
			}
			return true;
		}
	}

	public bool isEnemyPartyDead
	{
		get
		{
			for (int i = 0; i < _enemyParty.Count; i++)
			{
				if (!_enemyParty[i].isDead)
				{
					return false;
				}
			}
			return true;
		}
	}

	public int averageCharacterLevelInBattle
	{
		get
		{
			int num = 0;
			for (int i = 0; i < _playerParty.Count; i++)
			{
				num += _playerParty[i].level;
			}
			for (int j = 0; j < _enemyParty.Count; j++)
			{
				num += _enemyParty[j].level;
			}
			return (int)((float)num / (float)(_playerParty.Count + _enemyParty.Count));
		}
	}

	public AudioSource battleTheme
	{
		get
		{
			return _battleTheme;
		}
	}

	public static BattleController instance { get; private set; }

	public event Action BattleIntroStarted
	{
		add
		{
			BattleIntroStarted__BackingField = (Action)Delegate.Combine(BattleIntroStarted__BackingField, value);
		}
		remove
		{
			BattleIntroStarted__BackingField = (Action)Delegate.Remove(BattleIntroStarted__BackingField, value);
		}
	}

	public event Action BattleStarted
	{
		add
		{
			BattleStarted__BackingField = (Action)Delegate.Combine(BattleStarted__BackingField, value);
		}
		remove
		{
			BattleStarted__BackingField = (Action)Delegate.Remove(BattleStarted__BackingField, value);
		}
	}

	public event Action BattleEnded
	{
		add
		{
			BattleEnded__BackingField = (Action)Delegate.Combine(BattleEnded__BackingField, value);
		}
		remove
		{
			BattleEnded__BackingField = (Action)Delegate.Remove(BattleEnded__BackingField, value);
		}
	}

	public event Action<Character> CharacterSwapInStart
	{
		add
		{
			CharacterSwapInStart__BackingField = (Action<Character>)Delegate.Combine(CharacterSwapInStart__BackingField, value);
		}
		remove
		{
			CharacterSwapInStart__BackingField = (Action<Character>)Delegate.Remove(CharacterSwapInStart__BackingField, value);
		}
	}

	public event Action<Character> CharacterSwappedIn
	{
		add
		{
			CharacterSwappedIn__BackingField = (Action<Character>)Delegate.Combine(CharacterSwappedIn__BackingField, value);
		}
		remove
		{
			CharacterSwappedIn__BackingField = (Action<Character>)Delegate.Remove(CharacterSwappedIn__BackingField, value);
		}
	}

	public event Action<Character> CharacterSwapOutStart
	{
		add
		{
			CharacterSwapOutStart__BackingField = (Action<Character>)Delegate.Combine(CharacterSwapOutStart__BackingField, value);
		}
		remove
		{
			CharacterSwapOutStart__BackingField = (Action<Character>)Delegate.Remove(CharacterSwapOutStart__BackingField, value);
		}
	}

	public event Action<Character> CharacterSwappedOut
	{
		add
		{
			CharacterSwappedOut__BackingField = (Action<Character>)Delegate.Combine(CharacterSwappedOut__BackingField, value);
		}
		remove
		{
			CharacterSwappedOut__BackingField = (Action<Character>)Delegate.Remove(CharacterSwappedOut__BackingField, value);
		}
	}

	public event Action WaitingStarted
	{
		add
		{
			WaitingStarted__BackingField = (Action)Delegate.Combine(WaitingStarted__BackingField, value);
		}
		remove
		{
			WaitingStarted__BackingField = (Action)Delegate.Remove(WaitingStarted__BackingField, value);
		}
	}

	public event Action WaitingEnded
	{
		add
		{
			WaitingEnded__BackingField = (Action)Delegate.Combine(WaitingEnded__BackingField, value);
		}
		remove
		{
			WaitingEnded__BackingField = (Action)Delegate.Remove(WaitingEnded__BackingField, value);
		}
	}

	private void Awake()
	{
		if (System.Environment.GetEnvironmentVariable("PORT_BATTLE_NOTUT") != null) { Player.instance.SetTrigger("tutorialFirstBattle"); Player.instance.SetTrigger("tutorialSecondBattle"); } // PORTDEBUG-TEMP
		instance = this;
		if (pauseButton == null)
		{
			pauseButton = UnityEngine.Object.FindObjectOfType<PauseButton>();
		}
		if (defeatScreen.gameObject.activeSelf)
		{
			defeatScreen.gameObject.SetActive(false);
		}
		if (victoryScreen.gameObject.activeSelf)
		{
			victoryScreen.gameObject.SetActive(false);
		}
		if (pauseScreen.gameObject.activeSelf)
		{
			pauseScreen.gameObject.SetActive(false);
		}
		if (playerPortraitSwitcherTimer.gameObject.activeSelf)
		{
			playerPortraitSwitcherTimer.gameObject.SetActive(false);
		}
		if (enemyPortraitSwitcherTimer.gameObject.activeSelf)
		{
			enemyPortraitSwitcherTimer.gameObject.SetActive(false);
		}
		PauseManager.instance.isEnabled = true;
		PauseManager.instance.Resume();
	}

	private void Update()
	{
	}

	[DebuggerHidden]
	private IEnumerator Start()
	{
		if (Time.frameCount == 1)
		{
			battleDefinition = new BattleDefinition(BattleType.Normal);
			battleDefinition.playerAIType = playerAIType;
		}
		tofuUsed = false;
		while (!LoadingScreenCover.allowInit)
		{
			yield return null;
		}
		_playerParty = new List<Character>();
		_enemyParty = new List<Character>();
		swapInCounts = new Dictionary<Character, int>();
		abilityUseCounts = new Dictionary<Character, Dictionary<AbilityData, int>>();
		if (GameManager.instance.battleArenaDatabase.arenas.Count > 0)
		{
			BattleArenaData arena = null;
			if (System.Environment.GetEnvironmentVariable("PORT_BATTLE_ARENA") != null) testBattleArena = int.Parse(System.Environment.GetEnvironmentVariable("PORT_BATTLE_ARENA")); // PORTDEBUG-TEMP
			if (testBattleArena >= 0)
			{
				arena = GameManager.instance.battleArenaDatabase.GetArenaByUID(testBattleArena);
			}
			if (arena == null)
			{
				arena = GameManager.instance.battleArenaDatabase.GetRandomArena();
			}
			UnityEngine.Object.Instantiate(Resources.Load<GameObject>(arena.prefabPath), Vector3.zero, Quaternion.identity);
		}
		if (battleDefinition != null && (battleDefinition.type == BattleType.Challenge || battleDefinition.type == BattleType.Tournament || battleDefinition.type == BattleType.Normal))
		{
			pauseScreen.HomeClicked += HandleOnHomeClicked;
		}
		Dictionary<string, int> characterCounts = new Dictionary<string, int>();
		string bcPath = string.Empty;
		List<Character> playerTeam = null;
		List<Character> enemyTeam = null;
		if (Player.instance.activeTeam.Count < 1)
		{
			playerTeam = playerCharacters.ConvertAll<Character>((CharacterData input) => new Character(input));
		}
		else
		{
			playerTeam = Player.instance.activeTeam;
		}
		if (battleDefinition == null || battleDefinition.enemyTeam == null)
		{
			enemyTeam = enemyCharacters.ConvertAll<Character>((CharacterData input) => new Character(input));
		}
		else
		{
			enemyTeam = battleDefinition.enemyTeam;
		}
		PortTestTeam("PORT_BATTLE_PLAYER", ref playerTeam); // PORTDEBUG-TEMP
		PortTestTeam("PORT_BATTLE_ENEMY", ref enemyTeam); // PORTDEBUG-TEMP
		int len = Mathf.Max(playerTeam.Count, enemyTeam.Count);
		for (int i = 0; i < len; i++)
		{
			if (i < playerTeam.Count)
			{
				_playerParty.Add(playerTeam[i]);
				Character pc = _playerParty[i];
				if (battleDefinition == null || battleDefinition.type == BattleType.Normal || battleDefinition.type == BattleType.Challenge)
				{
					pc.hitPoints = pc.maxHitPoints;
				}
				if (battleDefinition != null && battleDefinition.type == BattleType.Tournament)
				{
					pc.hitPoints = pc.hitPoints + pc.hitPointsTeamBoost;
				}
				pc.tempAttackBonus = 0;
				pc.attackModifier = 1f;
				UnityEngine.Debug.Log("[PortTeamBoost] " + pc.characterDefinition.uid + " hp=" + pc.hitPoints + "/" + pc.maxHitPoints + " hpBoost=" + pc.hitPointsTeamBoost + " stat=" + (battleDefinition != null ? battleDefinition.playerStatTeamBoosted + "+" + battleDefinition.playerStatTeamBoostAmount + " n=" + battleDefinition.playerCharactersTeamBoosted.Count : "none")); // PORTDEBUG-TEMP (10.0d)
				if (System.Environment.GetEnvironmentVariable("PORT_SHINY_RANK") != null) { pc.shinyRank = int.Parse(System.Environment.GetEnvironmentVariable("PORT_SHINY_RANK")); } // PORTDEBUG-TEMP (10.0k): force the gold rank of the player figures
				if (System.Environment.GetEnvironmentVariable("PORT_BATTLE_PLAYER_HP") != null) { pc.hitPoints = int.Parse(System.Environment.GetEnvironmentVariable("PORT_BATTLE_PLAYER_HP")); } // PORTDEBUG-TEMP (10.2d): lose fast
				if (System.Environment.GetEnvironmentVariable("PORT_BATTLE_ENEMY_HP") != null) { pc.hitPointsTempIncrease = 5000; pc.attackTempIncrease = 500; pc.hitPoints = pc.maxHitPoints; } // PORTDEBUG-TEMP
				if (pc.modChip != null)
				{
					pc.modChipSlot.PrepareChipForBattle(this, playerActionMeter);
				}
				string path = pc.characterDefinition.battleCharacterPath;
				if (characterCounts.ContainsKey(path))
				{
					characterCounts[path] = characterCounts[path] + 1;
				}
				else
				{
					characterCounts.Add(path, 1);
				}
				pc.Updated += HandlePlayerCharacterUpdated;
				for (int j = 0; j < pc.characterDefinition.transformations.Count; j++)
				{
					if (!characterCounts.ContainsKey(pc.characterDefinition.transformations[j].battleCharacterPath))
					{
						characterCounts.Add(pc.characterDefinition.transformations[j].battleCharacterPath, 1);
					}
				}
			}
			if (i < enemyTeam.Count)
			{
				_enemyParty.Add(enemyTeam[i]);
				Character ec = _enemyParty[i];
				ec.hitPoints = GameManager.instance.gameSettings.easyBattles ? 1 : ec.maxHitPoints;
				if (System.Environment.GetEnvironmentVariable("PORT_BATTLE_ENEMY_HP") != null) { ec.hitPoints = int.Parse(System.Environment.GetEnvironmentVariable("PORT_BATTLE_ENEMY_HP")); ec.attackModifier = 0f; } // PORTDEBUG-TEMP
				if (ec.modChip != null)
				{
					ec.modChipSlot.PrepareChipForBattle(this, enemyActionMeter);
				}
				bcPath = string.IsNullOrEmpty(ec.characterDefinition.battleCharacterPathP2) ? ec.characterDefinition.battleCharacterPath : ec.characterDefinition.battleCharacterPathP2;
				if (characterCounts.ContainsKey(bcPath))
				{
					characterCounts[bcPath] = characterCounts[bcPath] + 1;
				}
				else
				{
					characterCounts.Add(bcPath, 1);
				}
				for (int k = 0; k < ec.characterDefinition.transformations.Count; k++)
				{
					CharacterTransformation t = ec.characterDefinition.transformations[k];
					bcPath = string.IsNullOrEmpty(t.battleCharacterPathP2) ? t.battleCharacterPath : t.battleCharacterPathP2;
					if (!characterCounts.ContainsKey(bcPath))
					{
						characterCounts.Add(bcPath, 1);
					}
				}
			}
		}
		if (battleDefinition != null && battleDefinition.startingAttackBonus > 0)
		{
			StatusEffectManager.instance.AddActionMeterStatusEffect(playerActionMeter, new TeamStatBuff(playerActionMeter, CharacterStatType.Attack, battleDefinition.startingAttackBonus, 0f));
		}
		foreach (string key in characterCounts.Keys)
		{
			ObjectPool.instance.AddType(key, characterCounts[key]);
		}
		UnityEngine.Debug.Log("[PortBattle] start hasDef=" + (battleDefinition != null) + " player=[" + string.Join(", ", _playerParty.ConvertAll((Character c) => c.characterDefinition.characterName + "#" + c.characterDefinition.uid + " " + c.hitPoints + "/" + c.maxHitPoints + " " + c.characterDefinition.battleCharacterPath).ToArray()) + "] enemy=[" + string.Join(", ", _enemyParty.ConvertAll((Character c) => c.characterDefinition.characterName + "#" + c.characterDefinition.uid + " " + c.hitPoints + "/" + c.maxHitPoints + " " + c.characterDefinition.battleCharacterPath).ToArray()) + "]"); // PORTDEBUG-TEMP
		_playerCharacter = ObjectPool.GetObject<BattleCharacter>(Path.GetFileNameWithoutExtension(_playerParty[0].characterDefinition.battleCharacterPath), Vector3.zero, true);
		_playerCharacter.character = _playerParty[0];
		_playerCharacter.character.DeathCharacter += HandleOnDeathCharacter;
		_playerCharacter.transform.localScale = new Vector3(1f, 1f, 1f);
		playerBattleCamera.offset.localPosition = _playerCharacter.characterDefinition.playerCameraOffsetPosition;
		playerBattleCamera.offset.localRotation = Quaternion.Euler(_playerCharacter.characterDefinition.playerCameraOffsetRotation);
		playerBattleCamera.character = _playerCharacter.character;
		bcPath = string.IsNullOrEmpty(_enemyParty[0].characterDefinition.battleCharacterPathP2) ? _enemyParty[0].characterDefinition.battleCharacterPath : _enemyParty[0].characterDefinition.battleCharacterPathP2;
		_enemyCharacter = ObjectPool.GetObject<BattleCharacter>(Path.GetFileNameWithoutExtension(bcPath), Vector3.zero, true);
		_enemyCharacter.character = _enemyParty[0];
		_enemyCharacter.character.DeathCharacter += HandleOnDeathCharacter;
		_enemyCharacter.transform.localScale = new Vector3(1f, 1f, -1f);
		enemyBattleCamera.animator.runtimeAnimatorController = _enemyCharacter.cameraController;
		enemyBattleCamera.animator.avatar = _enemyCharacter.cameraAvatar;
		enemyBattleCamera.offset.localPosition = _enemyCharacter.characterDefinition.enemyCameraOffsetPosition;
		enemyBattleCamera.offset.localRotation = Quaternion.Euler(_enemyCharacter.characterDefinition.enemyCameraOffsetRotation);
		enemyBattleCamera.character = _enemyCharacter.character;
		len = playerActionMeter.abilityButtons.Count;
		for (int l = 0; l < len; l++)
		{
			playerActionMeter.abilityButtons[l].LongPressed += HandleLongPressed;
		}
		if (battleDefinition.playerAIType == PlayerAIType.Default)
		{
			enemyActionMeter.gameObject.AddComponent<PlayerAI>();
		}
		else
		{
			enemyActionMeter.gameObject.AddComponent<PlayerAI_HoodedHood>();
		}
		if (System.Environment.GetEnvironmentVariable("PORT_PLAYER_AI") != null) playerActionMeter.gameObject.AddComponent<PlayerAI>(); // PORTDEBUG-TEMP (10.2d): the player's side fights by itself
		playerActionMeter.gameObject.SetActive(false);
		enemyActionMeter.gameObject.SetActive(false);
		playerPortraits.gameObject.SetActive(false);
		enemyPortraits.gameObject.SetActive(false);
		StartCoroutine(BattleIntro());
	}

	// PORTDEBUG-TEMP (10.0h): env PORT_FLIP_INTRO=1 pauses during the intro countdown and flips the window to portrait,
	// as the user did from the pause's Display screen (once per run).
	private static bool portFlipped; // PORTDEBUG-TEMP
	private IEnumerator PortFlipDuringIntro() // PORTDEBUG-TEMP
	{
		yield return new WaitForSecondsRealtime(0.8f);
		PauseManager.instance.Pause();
		UnityEngine.Debug.Log("[PortFlip] paused=" + PauseManager.instance.isPaused + " enabled=" + PauseManager.instance.isEnabled + " timeScale=" + Time.timeScale);
		yield return new WaitForSecondsRealtime(1f);
		Screen.SetResolution(540, 960, false);
	}

	// PORTDEBUG-TEMP: env PORT_BATTLE_PLAYER / PORT_BATTLE_ENEMY = comma list of character names or uids, replaces that team.
	private static void PortTestTeam(string env, ref List<Character> team)
	{
		string v = System.Environment.GetEnvironmentVariable(env);
		if (string.IsNullOrEmpty(v)) return;
		List<Character> t = new List<Character>();
		foreach (string n in v.Split(','))
		{
			CharacterDefinition d = GameManager.instance.characterDatabase.characters.Find((CharacterDefinition x) => x.characterName == n || x.uid.ToString() == n);
			if (d != null) t.Add(new Character(1000 + t.Count, d));
			else UnityEngine.Debug.Log("[PortBattle] unknown character " + n);
		}
		team = t;
	}

	private void OnDestroy()
	{
		if (pauseScreen != null)
		{
			pauseScreen.HomeClicked -= HandleOnHomeClicked;
		}
		// Port-only: the Display screen's orientation flip reloads the Battle scene mid-battle (the phone never did);
		// the party Characters outlive the scene, so drop this controller's handlers from them as the battle end does.
		for (int i = 0; _playerParty != null && i < _playerParty.Count; i++)
		{
			_playerParty[i].Updated -= HandlePlayerCharacterUpdated;
			_playerParty[i].DeathCharacter -= HandleOnDeathCharacter;
		}
		for (int i = 0; _enemyParty != null && i < _enemyParty.Count; i++)
		{
			_enemyParty[i].DeathCharacter -= HandleOnDeathCharacter;
		}
		CharacterSwappedIn__BackingField = null;
		BattleStarted__BackingField = null;
		BattleEnded__BackingField = null;
		BattleIntroStarted__BackingField = null;
		WaitingStarted__BackingField = null;
		WaitingEnded__BackingField = null;
		CharacterSwappedOut__BackingField = null;
		instance = null;
	}

	private void HandleLongPressed(AbilityButton button)
	{
		if (_isViewingAbilityDescriptions || ignoreLongPress)
		{
			return;
		}
		_isViewingAbilityDescriptions = true;
		timeScaleWhenAbilityPaused = Time.timeScale;
		Time.timeScale = 0f;
		DOTween.Pause("deathTime");
		GFAudioManager.instance.PauseGroup(GFAudioManager.SFX_GROUP);
		HandleCharacterSelectModeEntered();
		blackFade.FadeTo(0.6f, 0.2f, null);
		Vector3 position = playerActionMeter.buttonContainer.position;
		Vector3 position2 = blackFade.transform.position;
		playerActionMeter.buttonContainer.position = new Vector3(position.x, position.y, position2.z + -5f);
		playerActionMeter.isEnabled = false;
		int count = playerActionMeter.abilityButtons.Count;
		for (int i = 0; i < count; i++)
		{
			AbilityButton tempButton = playerActionMeter.abilityButtons[i];
			tempButton.Pressed += HandlePressed;
			tempButton.buttonContainer.DOScale(tempButton.activatedScale, 0.25f).SetEase(Ease.OutBack).SetUpdate(true);
			DOTween.To(() => tempButton.backingSprite.color, delegate(Color x)
			{
				tempButton.backingSprite.color = x;
			}, tempButton.activatedColor, 0.25f).SetEase(Ease.OutBack).SetId("activateBack" + i).SetUpdate(true);
			DOTween.To(() => tempButton.iconSprite.color, delegate(Color x)
			{
				tempButton.iconSprite.color = x;
			}, tempButton.activatedColor, 0.25f).SetEase(Ease.OutBack).SetId("activateIcon" + i).SetUpdate(true);
		}
		infoBox = ObjectPool.GetObjectFromResource<AbilityInfoBox>("Prefabs/GUI/Battle/AbilityInfoBoxBattle", Vector3.zero, true);
		blackFade.uiItem.OnDown += HandleOnBlackFadeDown;
		HandlePressed(button);
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_tooltips", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
	}

	private void HandlePressed(AbilityButton button)
	{
		if (selectedButton != null)
		{
			selectedButton.boxCollider2D.enabled = true;
		}
		selectedButton = button;
		button.boxCollider2D.enabled = false;
		infoBox.Init(button.abilityData, _playerCharacter.character);
		infoBox.transform.parent = button.buttonContainer;
		infoBox.transform.localPosition = new Vector3(0f, 0f, 2f);
		infoBox.transform.localScale = Vector3.one;
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_tooltips", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
	}

	private void HandleOnBlackFadeDown()
	{
		blackFade.uiItem.OnDown -= HandleOnBlackFadeDown;
		blackFade.FadeTo(0f, 0.2f, null);
		Time.timeScale = ((DOTween.Play("deathTime") >= 1) ? timeScaleWhenAbilityPaused : 1f);
		GFAudioManager.instance.UnPauseGroup(GFAudioManager.SFX_GROUP);
		Vector3 position = playerActionMeter.buttonContainer.position;
		playerActionMeter.buttonContainer.position = new Vector3(position.x, position.y, -100f);
		playerActionMeter.isEnabled = true;
		int count = playerActionMeter.abilityButtons.Count;
		for (int i = 0; i < count; i++)
		{
			AbilityButton tempButton = playerActionMeter.abilityButtons[i];
			tempButton.Pressed -= HandlePressed;
			if (!tempButton.isActivated)
			{
				tempButton.buttonContainer.DOScale(tempButton.deactivatedScale, 0.25f).SetEase(Ease.OutBack);
			}
			if (playerActionMeter.isPaused)
			{
				DOTween.To(() => tempButton.backingSprite.color, delegate(Color x)
				{
					tempButton.backingSprite.color = x;
				}, playerActionMeter.disabledColor, 0.25f).SetId("deactivateBack" + i);
				DOTween.To(() => tempButton.iconSprite.color, delegate(Color x)
				{
					tempButton.iconSprite.color = x;
				}, playerActionMeter.disabledColor, 0.25f).SetId("deactivateIcon" + i);
			}
			else if (!tempButton.isActivated)
			{
				DOTween.To(() => tempButton.backingSprite.color, delegate(Color x)
				{
					tempButton.backingSprite.color = x;
				}, tempButton.deactivatedColor, 0.25f).SetId("deactivateBack" + i);
				DOTween.To(() => tempButton.iconSprite.color, delegate(Color x)
				{
					tempButton.iconSprite.color = x;
				}, tempButton.deactivatedColor, 0.25f).SetId("deactivateIcon" + i);
			}
		}
		selectedButton.boxCollider2D.enabled = true;
		selectedButton = null;
		ObjectPool.PoolObject(infoBox.gameObject, false);
		HandleCharacterSelectModeExited();
		_isViewingAbilityDescriptions = false;
	}

	private void OnEnable()
	{
		playerActionMeter.CastStarted += HandleCastStarted;
		playerActionMeter.AbilityUsed += HandleAbilityUsed;
		playerActionMeter.AbilityFinished += HandleAbilityFinished;
		enemyActionMeter.CastStarted += HandleCastStarted;
		enemyActionMeter.AbilityUsed += HandleAbilityUsed;
		enemyActionMeter.AbilityFinished += HandleAbilityFinished;
		playerPortraits.CharacterChanged += HandlePlayerCharacterChanged;
		playerPortraits.SelectModeEntered += HandleCharacterSelectModeEntered;
		playerPortraits.SelectModeExited += HandleCharacterSelectModeExited;
		playerPortraits.DragModeEntered += HandleCharacterSelectModeEntered;
		playerPortraits.DragModeExited += HandleCharacterSelectModeExited;
		enemyPortraits.CharacterChanged += HandleEnemyCharacterChanged;
		PauseManager.instance.Paused += HandlePaused;
	}

	private void OnDisable()
	{
		playerActionMeter.CastStarted -= HandleCastStarted;
		playerActionMeter.AbilityUsed -= HandleAbilityUsed;
		playerActionMeter.AbilityFinished -= HandleAbilityFinished;
		enemyActionMeter.CastStarted -= HandleCastStarted;
		enemyActionMeter.AbilityUsed -= HandleAbilityUsed;
		enemyActionMeter.AbilityFinished -= HandleAbilityFinished;
		playerPortraits.CharacterChanged -= HandlePlayerCharacterChanged;
		playerPortraits.SelectModeEntered -= HandleCharacterSelectModeEntered;
		playerPortraits.SelectModeExited -= HandleCharacterSelectModeExited;
		playerPortraits.DragModeEntered -= HandleCharacterSelectModeEntered;
		playerPortraits.DragModeExited -= HandleCharacterSelectModeExited;
		enemyPortraits.CharacterChanged -= HandleEnemyCharacterChanged;
		PauseManager.instance.Paused -= HandlePaused;
		pauseScreen.HomeClicked -= HandleOnHomeClicked;
	}

	[DebuggerHidden]
	private IEnumerator BattleIntro()
	{
		OnBattleIntroStarted();
		_battleTheme = GFAudioManager.instance.PlayClipFromResources(battleDefinition.battleThemePath, GFAudioManager.MUSIC_GROUP, "battleTheme", 1f, 0f, true, false);
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_battle_intro", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0.25f, false, false);
		if (battleDefinition.countdownCharacterUID < 0)
		{
			battleCountdown.Init(GameManager.instance.gameSettings.GetRandomCountdownSoundSet());
		}
		else
		{
			battleCountdown.Init(GameManager.instance.gameSettings.GetSoundSetForCharacter(battleDefinition.countdownCharacterUID));
		}
		if (System.Environment.GetEnvironmentVariable("PORT_FLIP_INTRO") == "1" && !portFlipped) { portFlipped = true; StartCoroutine(PortFlipDuringIntro()); } // PORTDEBUG-TEMP (10.0h)
		playerBattleCamera.animator.runtimeAnimatorController = battleSpawnAnimController;
		AnimationEvent evt = new AnimationEvent();
		evt.stringParameter = "fullscreen";
		evt.intParameter = 0;
		playerBattleCamera.OffsetIn(evt);
		playerBattleCamera.animatorEventListener.EventTriggered += HandleIntroCameraEventTriggered;
		benchedPlayerCharacters = new List<BattleCharacter>();
		BattleCharacter tempCharacter = null;
		for (int i = 1; i < _playerParty.Count; i++)
		{
			tempCharacter = ObjectPool.GetObject<BattleCharacter>(Path.GetFileNameWithoutExtension(_playerParty[i].characterDefinition.battleCharacterPath), Vector3.zero, true);
			tempCharacter.transform.localScale = _playerCharacter.transform.localScale;
			tempCharacter.transform.localPosition = _playerCharacter.transform.localPosition + ((i == 1) ? secondCharacterOffset : thirdCharacterOffset);
			tempCharacter.sharedMat.SetColor("_TintColor", Color.white);
			if (tempCharacter.sharedFaceMat != null)
			{
				tempCharacter.sharedFaceMat.SetColor("_TintColor", Color.white);
			}
			tempCharacter.gameObject.SetActive(false);
			benchedPlayerCharacters.Add(tempCharacter);
		}
		benchedEnemyCharacters = new List<BattleCharacter>();
		for (int j = 1; j < _enemyParty.Count; j++)
		{
			if (_enemyParty[j].characterDefinition.characterName == "Shadow Fig")
			{
				continue;
			}
			CharacterDefinition def = _enemyParty[j].characterDefinition;
			string path = string.IsNullOrEmpty(def.battleCharacterPathP2) ? def.battleCharacterPath : def.battleCharacterPathP2;
			tempCharacter = ObjectPool.GetObject<BattleCharacter>(Path.GetFileNameWithoutExtension(path), Vector3.zero, true);
			tempCharacter.transform.localScale = _enemyCharacter.transform.localScale;
			tempCharacter.transform.localPosition = _playerCharacter.transform.localPosition + ((j == 1) ? secondCharacterOffset : thirdCharacterOffset) * -1f;
			tempCharacter.Play("idle", UnityEngine.Random.value);
			tempCharacter.straightLookWeight = 1f;
			benchedEnemyCharacters.Add(tempCharacter);
		}
		_enemyCharacter.straightLookWeight = 1f;
		_playerCharacter.sharedMat.SetColor("_TintColor", Color.white);
		if (_playerCharacter.sharedFaceMat != null)
		{
			_playerCharacter.sharedFaceMat.SetColor("_TintColor", Color.white);
		}
		_playerCharacter.gameObject.SetActive(false);
		StartCoroutine(CharacterSpawnSequence(_playerCharacter));
		yield return new WaitForSeconds(spawnStaggerDelay);
		for (int k = 0; k < benchedPlayerCharacters.Count; k++)
		{
			StartCoroutine(CharacterSpawnSequence(benchedPlayerCharacters[k]));
			yield return new WaitForSeconds(spawnStaggerDelay);
		}
		while (!introCameraComplete)
		{
			yield return null;
		}
		playerBattleCamera.animatorEventListener.EventTriggered -= HandleIntroCameraEventTriggered;
		if (battleCountdown.isBonusTap)
		{
			float endValue = Mathf.Clamp01(GameManager.instance.gameSettings.goTapBonus * goTapBonusMultiplier);
			DOTween.To(() => playerActionMeter.progress, delegate(float x)
			{
				playerActionMeter.progress = x;
			}, endValue, 0.25f).SetEase(Ease.Linear);
		}
		yield return new WaitForSeconds(0.25f);
		playerActionMeter.Resume();
		enemyActionMeter.Resume();
		_battleStarted = true;
		OnBattleStarted();
		TrackSwapIn(_playerCharacter.character);
		OnCharacterSwappedIn(_playerCharacter.character);
		TrackSwapIn(_enemyCharacter.character);
		OnCharacterSwappedIn(_enemyCharacter.character);
	}

	[DebuggerHidden]
	private IEnumerator CharacterSpawnSequence(BattleCharacter character)
	{
		Transform particles = ObjectPool.GetObject("Spawn_ParticleSystem", Vector3.zero, true).transform;
		Vector3 position = character.top.position;
		Vector3 newPosition = new Vector3(position.x, 0f, position.z);
		particles.position = newPosition;
		yield return new WaitForSeconds(explosionDelay);
		character.gameObject.SetActive(true);
		character.straightLookWeight = 1f;
		playerBattleCamera.camera.transform.DOShakePosition(0.35f, new Vector3(0.25f, 0.25f, 0.25f), 35, 70f, false);
		Sequence seq = DOTween.Sequence();
		seq.Insert(0f, character.sharedMat.DOFade(0f, "_TintColor", fadeDuration).SetDelay(fadeStartDelay).SetEase(fadeEaseFunction));
		if (character.sharedFaceMat != null)
		{
			seq.Insert(0f, character.sharedFaceMat.DOFade(0f, "_TintColor", fadeDuration).SetDelay(fadeStartDelay).SetEase(fadeEaseFunction));
		}
		seq.Play();
		yield return seq.WaitForCompletion();
	}

	[DebuggerHidden]
	private IEnumerator CharacterSpawnExitSequence(BattleCharacter character)
	{
		character.Play("swap out", 0f);
		yield return null;
		yield return null;
		while (character.animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
		{
			yield return null;
		}
		ObjectPool.PoolObject(character.gameObject, false);
	}

	private void HandleIntroCameraEventTriggered(AnimationEvent evt)
	{
		string stringParameter = evt.stringParameter;
		if (stringParameter == null)
		{
			return;
		}
		if (stringParameter == "split")
		{
			AnimationEvent animationEvent = new AnimationEvent();
			animationEvent.intParameter = evt.intParameter;
			playerBattleCamera.OffsetOut(animationEvent);
			for (int i = 0; i < 2; i++)
			{
				if (i < benchedPlayerCharacters.Count)
				{
					StartCoroutine(CharacterSpawnExitSequence(benchedPlayerCharacters[i]));
				}
				if (i < benchedEnemyCharacters.Count)
				{
					StartCoroutine(CharacterSpawnExitSequence(benchedEnemyCharacters[i]));
				}
			}
			float num = (float)evt.intParameter / 60f;
			DOTween.To(() => _playerCharacter.straightLookWeight, delegate(float x)
			{
				_playerCharacter.straightLookWeight = x;
			}, 0f, num);
			DOTween.To(() => _enemyCharacter.straightLookWeight, delegate(float x)
			{
				_enemyCharacter.straightLookWeight = x;
			}, 0f, num);
			playerPortraits.gameObject.SetActive(true);
			playerPortraits.Init(_playerParty);
			playerPortraits.RefreshClassBonusIcons(_enemyCharacter.characterDefinition.characterClass);
			enemyPortraits.gameObject.SetActive(true);
			enemyPortraits.Init(_enemyParty);
			enemyPortraits.RefreshClassBonusIcons(_playerCharacter.characterDefinition.characterClass);
			playerActionMeter.gameObject.SetActive(true);
			playerActionMeter.character = _playerCharacter;
			playerActionMeter.Pause();
			enemyActionMeter.gameObject.SetActive(true);
			enemyActionMeter.character = _enemyCharacter;
			enemyActionMeter.Pause();
			num *= 1.25f;
			playerActionMeter.transform.DOLocalMoveX(-300f, num, false).From().SetRelative().SetEase(Ease.OutBack);
			playerPortraits.transform.DOLocalMoveX(-300f, num, false).From().SetRelative().SetEase(Ease.OutBack);
			enemyActionMeter.transform.DOLocalMoveX(300f, num, false).From().SetRelative().SetEase(Ease.OutBack);
			enemyPortraits.transform.DOLocalMoveX(300f, num, false).From().SetRelative().SetEase(Ease.OutBack);
		}
		else if (stringParameter == "countdown")
		{
			battleCountdown.ShowNumber(evt.intParameter);
		}
		else if (stringParameter == "go")
		{
			battleCountdown.ShowGo();
			if (battleDefinition != null && battleDefinition.type == BattleType.Challenge)
			{
				ChallengeModeManager.instance.Init();
			}
		}
		else if (stringParameter == "complete")
		{
			playerBattleCamera.animator.runtimeAnimatorController = _playerCharacter.cameraController;
			playerBattleCamera.animator.avatar = _playerCharacter.cameraAvatar;
			introCameraComplete = true;
		}
	}

	private void HandlePaused(bool pauseStatus)
	{
		if (pauseStatus)
		{
			timeScaleWhenPaused = Time.timeScale;
			Time.timeScale = 0f;
			pauseScreen.gameObject.SetActive(true);
			PortWiden.CoverAll(pauseScreen.transform, false, "BlackFade", "Backing", "Tiled Sprite", "Tiled Sprite (1)", "Tiled Sprite (2)", "Tiled Sprite (3)", "Tiled Sprite (4)"); // Port-only: pause dim and band were phone-width
			if (_battleTheme != null)
			{
				_battleTheme.volume = 0.25f;
			}
			GFAudioManager.instance.SetGroupVolume(GFAudioManager.MUSIC_GROUP, 0.25f);
			GFAudioManager.instance.PauseGroup(GFAudioManager.SFX_GROUP);
			GFAudioManager.instance.PauseGroup(GFAudioManager.VOICEOVER_GROUP);
			DOTween.Pause("deathTime");
			return;
		}
		if (_battleEnded || (!playerPortraits.IsSelectMode && !enemyPortraits.IsSelectMode))
		{
			if (_battleTheme != null)
			{
				_battleTheme.volume = 1f;
			}
			GFAudioManager.instance.SetGroupVolume(GFAudioManager.MUSIC_GROUP, 1f);
		}
		if (_battleEnded || (!_isViewingAbilityDescriptions && !playerPortraits.IsSelectMode && !enemyPortraits.IsSelectMode))
		{
			GFAudioManager.instance.UnPauseGroup(GFAudioManager.SFX_GROUP);
			GFAudioManager.instance.UnPauseGroup(GFAudioManager.VOICEOVER_GROUP);
			Time.timeScale = ((DOTween.Play("deathTime") >= 1) ? timeScaleWhenPaused : 1f);
		}
	}

	private void HandleOnHomeClicked()
	{
		pauseScreen.HomeClicked -= HandleOnHomeClicked;
		_battleEnded = true;
		OnBattleEnded();
		ResetBattleStuff();
		battleDefinition = null;
	}

	private void HandlePlayerCharacterUpdated()
	{
		ActionMeter actionMeter = playerActionMeter;
		for (int i = 0; i < actionMeter.abilityButtons.Count; i++)
		{
			// AbilityButton.HandleCharacterUpdated is private in the binary; IL2CPP called it directly.
			abilityButtonHandleCharacterUpdated.Invoke(actionMeter.abilityButtons[i], null);
		}
	}

	private static readonly MethodInfo abilityButtonHandleCharacterUpdated = typeof(AbilityButton).GetMethod("HandleCharacterUpdated", BindingFlags.Instance | BindingFlags.NonPublic);

	private void HandlePlayerCharacterChanged(Character character)
	{
		StartCoroutine(PlayCharacterSwap(character, true));
	}

	private void HandleCharacterSelectModeEntered()
	{
		if (_battleTheme != null)
		{
			_battleTheme.volume = 0.25f;
		}
		GFAudioManager.instance.SetGroupVolume(GFAudioManager.MUSIC_GROUP, 0.25f);
		GFAudioManager.instance.PauseGroup(GFAudioManager.SFX_GROUP);
		GFAudioManager.instance.PauseGroup(GFAudioManager.VOICEOVER_GROUP);
	}

	private void HandleCharacterSelectModeExited()
	{
		if (PauseManager.instance.isPaused)
		{
			return;
		}
		if (_battleTheme != null)
		{
			_battleTheme.volume = 1f;
		}
		GFAudioManager.instance.SetGroupVolume(GFAudioManager.MUSIC_GROUP, 1f);
		GFAudioManager.instance.UnPauseGroup(GFAudioManager.SFX_GROUP);
		GFAudioManager.instance.UnPauseGroup(GFAudioManager.VOICEOVER_GROUP);
	}

	private void HandleEnemyCharacterChanged(Character character)
	{
		StartCoroutine(PlayCharacterSwap(character, false));
	}

	[DebuggerHidden]
	private IEnumerator PlayCharacterSwap(Character character, bool isPlayer)
	{
		UnityEngine.Debug.Log("[PortBattle] swap " + (isPlayer ? "player" : "enemy") + " -> " + character.characterDefinition.characterName + " hp=" + character.hitPoints); // PORTDEBUG-TEMP
		StartWaiting();
		if (isPlayer)
		{
			if (_playerCharacter.character.isDead)
			{
				yield return null;
				if (_playerCharacter.animator.GetCurrentAnimatorStateInfo(0).IsName("death"))
				{
					bool deathComplete = false;
					Action<AnimationEvent> deathCompleteDelegate = null;
					deathCompleteDelegate = delegate(AnimationEvent obj)
					{
						if (obj.stringParameter == "deathComplete")
						{
							deathComplete = true;
							_playerCharacter.animatorEventListener.EventTriggered -= deathCompleteDelegate;
						}
					};
					_playerCharacter.animatorEventListener.EventTriggered += deathCompleteDelegate;
					yield return new WaitWhile(() => !deathComplete);
				}
			}
			else if (!_playerCharacter.character.isKnockedOut && _playerCharacter.Play("swap out", 0f))
			{
				OnCharacterSwapOutStart(_playerCharacter.character);
				bool swapOutComplete = false;
				Action<AnimationEvent> swapOutCompleteDelegate = null;
				swapOutCompleteDelegate = delegate(AnimationEvent obj)
				{
					if (obj.stringParameter == "complete")
					{
						swapOutComplete = true;
						_playerCharacter.animatorEventListener.EventTriggered -= swapOutCompleteDelegate;
					}
				};
				_playerCharacter.animatorEventListener.EventTriggered += swapOutCompleteDelegate;
				yield return new WaitWhile(() => !swapOutComplete);
			}
			OnCharacterSwappedOut(_playerCharacter.character);
			bool prevCharacterWasKilled = _playerCharacter.character.isDead;
			ReturnBattleCharacterToPool(_playerCharacter);
			_playerCharacter = ObjectPool.GetObject<BattleCharacter>(Path.GetFileNameWithoutExtension(character.battleCharacterPath), Vector3.zero, true);
			_playerCharacter.character = character;
			_playerCharacter.character.DeathCharacter += HandleOnDeathCharacter;
			_playerCharacter.transform.localScale = new Vector3(1f, 1f, 1f);
			_playerCharacter.gameObject.SetActive(true);
			playerBattleCamera.animator.runtimeAnimatorController = _playerCharacter.cameraController;
			playerBattleCamera.animator.avatar = _playerCharacter.cameraAvatar;
			playerBattleCamera.character = _playerCharacter.character;
			Vector3 endValue;
			if (character.playerCameraOffsetPositionZoomedOut != Vector3.zero && (character.HasZoomedOutStatusEffect() || playerActionMeter.HasZoomedOutStatusEffect()))
			{
				playerBattleCamera.offset.DOLocalMove(character.playerCameraOffsetPositionZoomedOut, 0.5f, false).SetEase(Ease.InOutSine);
				endValue = character.playerCameraOffsetRotationZoomedOut;
			}
			else
			{
				playerBattleCamera.offset.DOLocalMove(character.playerCameraOffsetPosition, 0.5f, false).SetEase(Ease.InOutSine);
				endValue = character.playerCameraOffsetRotation;
			}
			playerBattleCamera.offset.DOLocalRotate(endValue, 0.5f, RotateMode.Fast).SetEase(Ease.InOutSine);
			playerActionMeter.character = _playerCharacter;
			if (prevCharacterWasKilled || GameManager.instance.gameSettings.resetActionMeterOnSwitch)
			{
				playerActionMeter.progress = 0f;
			}
			enemyPortraits.RefreshClassBonusIcons(character.characterClass);
			BattleCharacterSounds.BattleCharacterSoundData swapInSounds = character.characterDefinition.sounds.swapInSounds;
			if (swapInSounds.soundPaths.Count > 0 && UnityEngine.Random.value < swapInSounds.probability)
			{
				GFAudioManager.instance.PlayClipFromResources(swapInSounds.GetRandomSound(), GFAudioManager.VOICEOVER_GROUP, string.Empty, 1f, 0.5f, false, false);
			}
			if (_playerCharacter.Play("swap in", 0f))
			{
				OnCharacterSwapInStart(character);
				bool swapInComplete = false;
				_playerCharacter.animatorEventListener.EventTriggered += delegate(AnimationEvent obj)
				{
					if (obj.stringParameter == "complete")
					{
						swapInComplete = true;
					}
				};
				yield return new WaitWhile(() => !swapInComplete);
			}
			else
			{
				yield return new WaitForSeconds(0.5f);
			}
		}
		else
		{
			if (_enemyCharacter.character.isDead)
			{
				yield return null;
				if (_enemyCharacter.animator.GetCurrentAnimatorStateInfo(0).IsName("death"))
				{
					bool deathComplete2 = false;
					Action<AnimationEvent> deathCompleteDelegate2 = null;
					deathCompleteDelegate2 = delegate(AnimationEvent obj)
					{
						if (obj.stringParameter == "deathComplete")
						{
							deathComplete2 = true;
							_enemyCharacter.animatorEventListener.EventTriggered -= deathCompleteDelegate2;
						}
					};
					_enemyCharacter.animatorEventListener.EventTriggered += deathCompleteDelegate2;
					yield return new WaitWhile(() => !deathComplete2);
				}
			}
			else if (!_enemyCharacter.character.isKnockedOut && _enemyCharacter.Play("swap out", 0f))
			{
				OnCharacterSwapOutStart(_enemyCharacter.character);
				bool swapOutComplete2 = false;
				Action<AnimationEvent> swapOutCompleteDelegate2 = null;
				swapOutCompleteDelegate2 = delegate(AnimationEvent obj)
				{
					if (obj.stringParameter == "complete")
					{
						swapOutComplete2 = true;
						_enemyCharacter.animatorEventListener.EventTriggered -= swapOutCompleteDelegate2;
					}
				};
				_enemyCharacter.animatorEventListener.EventTriggered += swapOutCompleteDelegate2;
				yield return new WaitWhile(() => !swapOutComplete2);
			}
			OnCharacterSwappedOut(_enemyCharacter.character);
			bool prevCharacterWasKilled2 = _enemyCharacter.character.isDead;
			Character prevCharacter = _enemyCharacter.character;
			ReturnBattleCharacterToPool(_enemyCharacter);
			string[] forms = new string[4] { "default", "starfire", "cyborg", "raven" };
			if (character.characterDefinition.characterName == "Shadow Fig")
			{
				character.Transform(forms[UnityEngine.Random.Range(0, forms.Length)]);
			}
			string bcPath = string.Empty;
			if (character.activeTransformation == null)
			{
				bcPath = string.IsNullOrEmpty(character.characterDefinition.battleCharacterPathP2) ? character.characterDefinition.battleCharacterPath : character.characterDefinition.battleCharacterPathP2;
			}
			else
			{
				bcPath = string.IsNullOrEmpty(character.activeTransformation.battleCharacterPathP2) ? character.activeTransformation.battleCharacterPath : character.activeTransformation.battleCharacterPathP2;
			}
			_enemyCharacter = ObjectPool.GetObject<BattleCharacter>(Path.GetFileNameWithoutExtension(bcPath), Vector3.zero, true);
			_enemyCharacter.character = character;
			_enemyCharacter.character.DeathCharacter += HandleOnDeathCharacter;
			_enemyCharacter.transform.localScale = new Vector3(1f, 1f, -1f);
			_enemyCharacter.gameObject.SetActive(true);
			enemyBattleCamera.animator.runtimeAnimatorController = _enemyCharacter.cameraController;
			enemyBattleCamera.animator.avatar = _enemyCharacter.cameraAvatar;
			enemyBattleCamera.character = _enemyCharacter.character;
			Vector3 endValue2;
			if (character.enemyCameraOffsetPositionZoomedOut != Vector3.zero && (character.HasZoomedOutStatusEffect() || enemyActionMeter.HasZoomedOutStatusEffect()))
			{
				enemyBattleCamera.offset.DOLocalMove(character.enemyCameraOffsetPositionZoomedOut, 0.5f, false).SetEase(Ease.InOutSine);
				endValue2 = character.enemyCameraOffsetRotationZoomedOut;
			}
			else
			{
				enemyBattleCamera.offset.DOLocalMove(character.enemyCameraOffsetPosition, 0.5f, false).SetEase(Ease.InOutSine);
				endValue2 = character.enemyCameraOffsetRotation;
			}
			enemyBattleCamera.offset.DOLocalRotate(endValue2, 0.5f, RotateMode.Fast).SetEase(Ease.InOutSine);
			enemyActionMeter.character = _enemyCharacter;
			if (prevCharacterWasKilled2 || GameManager.instance.gameSettings.resetActionMeterOnSwitch)
			{
				enemyActionMeter.progress = 0f;
			}
			playerPortraits.RefreshClassBonusIcons(character.characterClass);
			playerActionMeter.ForceUpdateButtons();
			BattleCharacterSounds.BattleCharacterSoundData swapInSounds2 = character.characterDefinition.sounds.swapInSounds;
			if (swapInSounds2.soundPaths.Count > 0 && UnityEngine.Random.value < swapInSounds2.probability)
			{
				GFAudioManager.instance.PlayClipFromResources(swapInSounds2.GetRandomSound(), GFAudioManager.VOICEOVER_GROUP, string.Empty, 1f, 0.5f, false, false);
			}
			if (_enemyCharacter.Play("swap in", 0f))
			{
				OnCharacterSwapInStart(character);
				bool swapInComplete2 = false;
				_enemyCharacter.animatorEventListener.EventTriggered += delegate(AnimationEvent obj)
				{
					if (obj.stringParameter == "complete")
					{
						swapInComplete2 = true;
					}
				};
				yield return new WaitWhile(() => !swapInComplete2);
			}
			else
			{
				yield return new WaitForSeconds(0.5f);
			}
			if (prevCharacter != null && prevCharacter.characterDefinition.characterName == "Shadow Fig")
			{
				prevCharacter.hitPoints = prevCharacter.maxHitPoints;
				prevCharacter.RemoveAllStatusEffects();
			}
		}
		EndWaiting();
		TrackSwapIn(character);
		OnCharacterSwappedIn(character);
	}

	public void ForceStartWaiting()
	{
		StartWaiting();
	}

	public void ForceEndWaiting()
	{
		EndWaiting();
	}

	private void StartWaiting()
	{
		if (!_waiting)
		{
			playerActionMeter.Pause();
			enemyActionMeter.Pause();
			playerPortraits.isEnabled = false;
			enemyPortraits.isEnabled = false;
			_waiting = true;
			if (WaitingStarted__BackingField != null)
			{
				WaitingStarted__BackingField();
			}
		}
	}

	private void EndWaiting()
	{
		if (_waiting)
		{
			playerActionMeter.Resume();
			enemyActionMeter.Resume();
			playerPortraits.isEnabled = true;
			enemyPortraits.isEnabled = true;
			_waiting = false;
			if (WaitingEnded__BackingField != null)
			{
				WaitingEnded__BackingField();
			}
		}
	}

	private void ReturnBattleCharacterToPool(BattleCharacter battleCharacter)
	{
		battleCharacter.character.DeathCharacter -= HandleOnDeathCharacter;
		battleCharacter.character = null;
		ObjectPool.PoolObject(battleCharacter.gameObject, false);
	}

	private void HandleOnDeathCharacter(Character character)
	{
		HandleDeathCharacter(character, true);
	}

	private void HandleDeathCharacter(Character character, bool fromEvent)
	{
		UnityEngine.Debug.Log("[PortBattle] death " + character.characterDefinition.characterName + " fromEvent=" + fromEvent); // PORTDEBUG-TEMP
		UnityEngine.Debug.Log(string.Format("{0} has died.   From Event?: {1}   Player Action Meter paused?: {2}   Enemy Action Meter paused?: {3}", character.characterDefinition.characterName, fromEvent, playerActionMeter.isPaused, enemyActionMeter.isPaused));
		if (fromEvent && (playerActionMeter.isPaused || enemyActionMeter.isPaused) && _waiting)
		{
			return;
		}
		if (_playerCharacter.character == character)
		{
			Character next = FindNextAlive(_playerParty, _playerCharacter.character);
			if (next == null)
			{
				StartCoroutine(WaitForFinalDeath(_playerCharacter));
				return;
			}
			playerPortraits.SelectCharacter(next, false);
		}
		else if (_enemyCharacter.character == character)
		{
			Character next2 = FindNextAlive(_enemyParty, _enemyCharacter.character);
			if (next2 == null)
			{
				StartCoroutine(WaitForFinalDeath(_enemyCharacter));
				return;
			}
			enemyPortraits.SelectCharacter(next2, false);
		}
	}

	// The binary inlines this scan (next non-dead member after the current one, wrapping) at every call site.
	private static Character FindNextAlive(List<Character> party, Character current)
	{
		int num = party.IndexOf(current) + 1;
		if (num >= party.Count)
		{
			num = 0;
		}
		for (int i = 0; i < party.Count; i++)
		{
			if (!party[num].isDead)
			{
				return party[num];
			}
			num++;
			if (num >= party.Count)
			{
				num = 0;
			}
		}
		return null;
	}

	[DebuggerHidden]
	private IEnumerator WaitForFinalDeath(BattleCharacter battleCharacter)
	{
		StartWaiting();
		while (battleCharacter.animator.gameObject.activeSelf || Time.timeScale < 1f)
		{
			yield return null;
		}
		bool flag = battleCharacter == _enemyCharacter;
		ReturnBattleCharacterToPool(battleCharacter);
		battleResult = new BattleResult(flag);
		UnityEngine.Debug.Log("[PortBattle] end victory=" + flag); // PORTDEBUG-TEMP
		if (flag)
		{
			victoryScreen.Init(Player.instance, battleDefinition);
			victoryScreen.gameObject.SetActive(true);
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_results_victory", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0.15f, false, false);
			GFAudioManager.instance.PlayClipFromResources("Audio/Music/music_resultsupgrades", GFAudioManager.MUSIC_GROUP, "music_results", 1f, 3f, true, false);
			playerBattleCamera.animator.runtimeAnimatorController = battleVictoryAnimController;
			AnimationEvent animationEvent = new AnimationEvent();
			animationEvent.stringParameter = "fullscreen";
			animationEvent.intParameter = 60;
			playerBattleCamera.OffsetIn(animationEvent);
		}
		else
		{
			if (TournamentTracker.isTournamentActive)
			{
				StartCoroutine(PlayTournamentLoss());
			}
			else if (ChallengeModeManager.isChallengeModeActive)
			{
				StartCoroutine(PlayChallengeLoss());
			}
			else
			{
				defeatScreen.gameObject.SetActive(true);
			}
			enemyBattleCamera.animator.runtimeAnimatorController = battleVictoryAnimController;
			AnimationEvent animationEvent2 = new AnimationEvent();
			animationEvent2.stringParameter = "fullscreen";
			animationEvent2.intParameter = 60;
			enemyBattleCamera.OffsetIn(animationEvent2);
			enemyBattleCamera.transform.DOLocalMoveY(0.48f, 0.5f, false).SetEase(Ease.InOutSine);
		}
		StartCoroutine(EndGame());
	}

	private void HandleCastStarted(ActionMeter meter)
	{
		if (meter == playerActionMeter)
		{
			playerPortraits.isEnabled = false;
		}
		else
		{
			enemyPortraits.isEnabled = false;
		}
	}

	private void HandleAbilityUsed(ActionMeter meter, Character character, AbilityData abilityData)
	{
		StartWaiting();
	}

	public void CheckCharacterDeath()
	{
		if (_playerCharacter.character != null && _playerCharacter.character.isDead)
		{
			HandleDeathCharacter(_playerCharacter.character, false);
		}
		else if (_enemyCharacter.character != null && _enemyCharacter.character.isDead)
		{
			HandleDeathCharacter(_enemyCharacter.character, false);
		}
	}

	private void HandleAbilityFinished(ActionMeter meter, Character character, AbilityData abilityData)
	{
		TrackAbilityUse(character, abilityData);
		if (_playerCharacter.character.isDead)
		{
			HandleDeathCharacter(_playerCharacter.character, false);
		}
		else if (_enemyCharacter.character.isDead)
		{
			HandleDeathCharacter(_enemyCharacter.character, false);
		}
		else if (_playerCharacter.character.isKnockedOut)
		{
			playerPortraits.SelectCharacter(FindSwapTarget(_playerParty, _playerCharacter.character, (Character obj) => _playerCharacter.character != obj && obj.isKnockedOut), true);
		}
		else if (_enemyCharacter.character.isKnockedOut)
		{
			enemyPortraits.SelectCharacter(FindSwapTarget(_enemyParty, _enemyCharacter.character, (Character obj) => _enemyCharacter.character != obj && obj.isKnockedOut), true);
		}
		else
		{
			EndWaiting();
		}
	}

	// Inlined twice in the binary: next member neither dead nor knocked out, else wake the knocked-out one closest to recovering.
	private static Character FindSwapTarget(List<Character> party, Character current, Predicate<Character> knockedOutMatch)
	{
		int num = party.IndexOf(current) + 1;
		if (num >= party.Count)
		{
			num = 0;
		}
		for (int i = 0; i < party.Count; i++)
		{
			if (party[num] != current && !party[num].isDead && !party[num].isKnockedOut)
			{
				return party[num];
			}
			num++;
			if (num >= party.Count)
			{
				num = 0;
			}
		}
		List<Character> list = party.FindAll(knockedOutMatch);
		Character character;
		if (list.Count < 1)
		{
			character = current;
		}
		else
		{
			character = list[0];
			for (int j = 1; j < list.Count; j++)
			{
				if (list[j].GetStatusEffect<KnockedOut>().Duration < character.GetStatusEffect<KnockedOut>().Duration)
				{
					character = list[j];
				}
			}
		}
		character.RemoveStatusEffect<KnockedOut>();
		return character;
	}

	public void SwapBattleCharacter(BattleCharacter battleCharacter, bool isPlayer)
	{
		if (isPlayer)
		{
			ReturnBattleCharacterToPool(_playerCharacter);
			_playerCharacter = battleCharacter;
			battleCharacter.character.DeathCharacter += HandleOnDeathCharacter;
			playerBattleCamera.animator.runtimeAnimatorController = _playerCharacter.cameraController;
			playerBattleCamera.animator.avatar = _playerCharacter.cameraAvatar;
			playerActionMeter.character = _playerCharacter;
		}
		else
		{
			ReturnBattleCharacterToPool(_enemyCharacter);
			_enemyCharacter = battleCharacter;
			battleCharacter.character.DeathCharacter += HandleOnDeathCharacter;
			enemyBattleCamera.animator.runtimeAnimatorController = _enemyCharacter.cameraController;
			enemyBattleCamera.animator.avatar = _enemyCharacter.cameraAvatar;
			enemyActionMeter.character = _enemyCharacter;
		}
	}

	[DebuggerHidden]
	private IEnumerator EndGame()
	{
		PauseManager.instance.Resume();
		PauseManager.instance.isEnabled = false;
		_battleEnded = true;
		OnBattleEnded();
		ResetBattleStuff();
		pauseButton.gameObject.SetActive(false);
		Sequence sequence = DOTween.Sequence().OnComplete(delegate
		{
			playerActionMeter.gameObject.SetActive(false);
			playerPortraits.gameObject.SetActive(false);
			enemyActionMeter.gameObject.SetActive(false);
			enemyPortraits.gameObject.SetActive(false);
		});
		sequence.Insert(0f, playerActionMeter.transform.DOLocalMoveX(-350f, 0.33f, false).SetRelative().SetEase(Ease.InBack));
		sequence.Insert(0f, playerPortraits.transform.DOLocalMoveX(-350f, 0.33f, false).SetRelative().SetEase(Ease.InBack));
		sequence.Insert(0f, enemyActionMeter.transform.DOLocalMoveX(350f, 0.33f, false).SetRelative().SetEase(Ease.InBack));
		sequence.Insert(0f, enemyPortraits.transform.DOLocalMoveX(350f, 0.33f, false).SetRelative().SetEase(Ease.InBack));
		sequence.Play();
		if (!battleResult.isVictory)
		{
			GFAudioManager.instance.FadeOut("battleTheme", 2f);
			_battleTheme = null;
			_enemyCharacter.Play("idle", 0f);
		}
		else
		{
			GFAudioManager.instance.StopByAudioSource(_battleTheme);
			_battleTheme = null;
			_playerCharacter.dancingWeight = 1f;
			_playerCharacter.Play("idle", 0f);
			BattleCharacterSounds.BattleCharacterSoundData victorySounds = _playerCharacter.characterDefinition.sounds.victorySounds;
			if (victorySounds.soundPaths.Count > 0 && UnityEngine.Random.value < victorySounds.probability)
			{
				GFAudioManager.instance.PlayClipFromResources(victorySounds.GetRandomSound(), GFAudioManager.VOICEOVER_GROUP, string.Empty, 1f, 0f, false, false);
			}
			if (!_tofuUsed && battleDefinition.districtLocation == CityDistrictType.Prison)
			{
				AchievementsDatabase.UnlockAchievementId("TTG_NOFU", 0, 0f);
			}
		}
		if (battleResult.isVictory)
		{
			battleDefinition = null;
		}
		yield break;
	}

	private void ResetBattleStuff()
	{
		playerActionMeter.RemoveAllStatusEffects();
		enemyActionMeter.RemoveAllStatusEffects();
		battleDefinition.playerCharactersTeamBoosted.Clear();
		battleDefinition.playerStatTeamBoostAmount = 0;
		for (int i = 0; i < _playerParty.Count; i++)
		{
			Character character = _playerParty[i];
			character.modChipSlot.UnprepareChipForBattle();
			character.RemoveAllStatusEffects();
			character.ResetTransformation();
			character.Updated -= HandlePlayerCharacterUpdated;
			character.DeathCharacter -= HandleOnDeathCharacter;
			if (battleDefinition.type == BattleType.Normal || (battleDefinition.type == BattleType.Tournament && character.hitPoints > character.maxHitPoints))
			{
				character.hitPoints = character.maxHitPoints;
			}
		}
		for (int j = 0; j < _enemyParty.Count; j++)
		{
			Character character2 = _enemyParty[j];
			character2.modChipSlot.UnprepareChipForBattle();
			character2.RemoveAllStatusEffects();
			character2.ResetTransformation();
			character2.DeathCharacter -= HandleOnDeathCharacter;
		}
	}

	[DebuggerHidden]
	private IEnumerator PlayTournamentLoss()
	{
		yield return new WaitForSeconds(2f);
		LoadingScreenCover.LoadScene("Tournament", true, null);
	}

	[DebuggerHidden]
	private IEnumerator PlayChallengeLoss()
	{
		yield return new WaitForSeconds(2f);
		SaveUtility.SetInt("GAME_CHALLENGE_CONSECUTIVE_WINS", 0, true);
		LoadingScreenCover.LoadScene("Challenge", true, null);
	}

	protected void OnBattleIntroStarted()
	{
		if (BattleIntroStarted__BackingField != null)
		{
			BattleIntroStarted__BackingField();
		}
	}

	protected void OnBattleStarted()
	{
		if (BattleStarted__BackingField != null)
		{
			BattleStarted__BackingField();
		}
	}

	protected void OnBattleEnded()
	{
		if (BattleEnded__BackingField != null)
		{
			BattleEnded__BackingField();
		}
	}

	protected void OnCharacterSwapInStart(Character character)
	{
		if (CharacterSwapInStart__BackingField != null)
		{
			CharacterSwapInStart__BackingField(character);
		}
	}

	protected void OnCharacterSwappedIn(Character character)
	{
		if (CharacterSwappedIn__BackingField != null)
		{
			CharacterSwappedIn__BackingField(character);
		}
	}

	protected void OnCharacterSwapOutStart(Character character)
	{
		if (CharacterSwapOutStart__BackingField != null)
		{
			CharacterSwapOutStart__BackingField(character);
		}
	}

	protected void OnCharacterSwappedOut(Character character)
	{
		if (CharacterSwappedOut__BackingField != null)
		{
			CharacterSwappedOut__BackingField(character);
		}
	}

	private void TrackSwapIn(Character character)
	{
		if (!swapInCounts.ContainsKey(character))
		{
			swapInCounts.Add(character, 1);
		}
		else
		{
			swapInCounts[character] = swapInCounts[character] + 1;
		}
	}

	public int GetSwapInCount(Character character)
	{
		if (!swapInCounts.ContainsKey(character))
		{
			return 0;
		}
		return swapInCounts[character];
	}

	private void TrackAbilityUse(Character character, AbilityData abilityData)
	{
		if (!abilityUseCounts.ContainsKey(character))
		{
			abilityUseCounts.Add(character, new Dictionary<AbilityData, int>());
		}
		Dictionary<AbilityData, int> dictionary = abilityUseCounts[character];
		if (!dictionary.ContainsKey(abilityData))
		{
			dictionary.Add(abilityData, 1);
		}
		else
		{
			dictionary[abilityData] = dictionary[abilityData] + 1;
		}
	}

	public int GetAbilityUseCount(Character character, AbilityData abilityData)
	{
		if (abilityUseCounts.ContainsKey(character) && abilityUseCounts[character].ContainsKey(abilityData))
		{
			return abilityUseCounts[character][abilityData];
		}
		return 0;
	}

	public bool HasCharacterParticipated(Character character)
	{
		return swapInCounts.ContainsKey(character);
	}
}
