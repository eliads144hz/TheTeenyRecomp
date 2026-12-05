using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class CombineScreen : MonoBehaviour
{
	public Animator animator;

	public PageController pageController;

	public tk2dUIToggleButtonGroup sortButtons;

	public Transform modelTargetPosition;

	public tk2dUIItem feedButton;

	public GameObject rankUpScreen;

	public Animator slotAnimator;

	public tk2dUIItem slotCharButton;

	public TextMeshPro slotCharLevelText;

	public tk2dSprite slotCharPortrait;

	public tk2dSprite slotChip;

	public tk2dSprite abilityBackingSprite;

	public tk2dSprite abilityIconSprite;

	public tk2dSlicedSprite currentShininess;

	public tk2dSlicedSprite previewShininess;

	public tk2dUIItem silkieButton;

	public AEControllerTk2d silkieAnimator;

	public AEControllerTk2d silkieBurpAnimator;

	public ParticleSystem silkieSleepParticle;

	public Transform silkieHelpBubble;

	public tk2dUIItem backButton;

	public Material rankNormalFontMaterial;

	public Material rankUpFontMaterial;

	public List<RankUpAbilityButton> rankUpAbilityButtons;

	public TextMeshPro rankUpAbilityName;

	public TextMeshPro rankUpAbilityDescription;

	public TextMeshPro rankUpAbilityEffectDescription;

	public TextMeshPro rankUpAbilityShinyDescription;

	public GameObject shinyBar;

	public Transform shinyBarTopExtent;

	public Transform shinyBarBottomExtent;

	[HideInInspector]
	public float timeEnabled;

	public SimpleTextButton fillBarButton;

	private float fullShininess;

	private float targetFullness;

	private float targetPreviewFullness;

	private float lastRankUpTime;

	private int shinyPointsRank1;

	private int shinyPointsRank2;

	private int shinyPointsRank3;

	private int okShinyPoints;

	private int goodShinyPoints;

	private int greatShinyPoints;

	private int previewPoints;

	private int currentPoints;

	private int startingRank;

	private const int OK = 0;

	private const int GOOD = 1;

	private const int GREAT = 2;

	private Vector3 modelPreviousPosition;

	private Vector3 modelPreviousRotation;

	private Camera silkieButtonCamera;

	private string[] robinFeedSFXNames;

	private string[] shinyLevelSFXNames;

	private bool _showWarning;

	private Character _character;

	private Player _player;

	public Character childCombineCharacter { get; private set; }

	public SilkieCheatSheet silkieCheatSheet { get; private set; }

	public bool showWarning
	{
		get
		{
			return _showWarning;
		}
		set
		{
			_showWarning = value;
		}
	}

	public Character character
	{
		get
		{
			return _character;
		}
		set
		{
			_character = value;
			UpdateCharacter();
		}
	}

	public Player player
	{
		get
		{
			return _player;
		}
		set
		{
			Init(value);
		}
	}

	public CombineScreen()
	{
		shinyPointsRank1 = 100;
		shinyPointsRank2 = 150;
		shinyPointsRank3 = 200;
		okShinyPoints = 15;
		goodShinyPoints = 25;
		greatShinyPoints = 50;
		fullShininess = 212f;
		robinFeedSFXNames = new string[4] { "sfx_vo_robin_enhance_button1_kpr", "sfx_vo_robin_enhance_feed1_kpr", "sfx_vo_robin_enhance_feed2_kpr", "sfx_vo_robin_enhance_feed3_kpr" };
		shinyLevelSFXNames = new string[2] { "sfx_vo_robin_enhance_shiny1_kpr2", "sfx_vo_robin_enhance_shiny2_kpr" };
		_showWarning = true;
	}

	private void Awake()
	{
		if (animator == null)
		{
			animator = GetComponent<Animator>();
		}
		pageController.Init(InitPortrait);
		silkieButtonCamera = CameraUtility.GetCameraForLayer(1 << silkieButton.gameObject.layer);
	}

	private void OnEnable()
	{
		pageController.DragFinished += HandleDragFinished;
		pageController.CharacterSelected += HandleCharacterSelected;
		pageController.CharacterPortraitCreated += HandleCharacterPortraitCreated;
		if (_player != null)
		{
			HandleCharacterCollectionChanged();
		}
		sortButtons.OnChange += HandleOnSortChange;
		silkieButton.OnClick += HandleSilkieClick;
		feedButton.gameObject.SetActive(false);
		feedButton.OnClick += HandleCombineClicked;
		slotCharPortrait.gameObject.SetActive(false);
		slotChip.transform.parent.gameObject.SetActive(false);
		slotAnimator.Play("empty");
		slotCharPortrait.GetComponent<MeshRenderer>().enabled = true;
		previewShininess.dimensions = new Vector2(0f, previewShininess.dimensions.y);
		currentShininess.dimensions = new Vector2(0f, currentShininess.dimensions.y);
		silkieAnimator.PlayFromFrame("sleep", 0, false);
		silkieSleepParticle.emissionRate = 1f;
		previewPoints = 0;
		childCombineCharacter = null;
		Vector3 worldPositionInCamera = CameraUtility.GetWorldPositionInCamera(silkieButton.transform.position + new Vector3(24f, 10f, 0f), silkieButtonCamera, CameraUtility.GetCameraForLayer(1 << silkieHelpBubble.gameObject.layer));
		silkieHelpBubble.position = new Vector3(worldPositionInCamera.x, worldPositionInCamera.y, -100f);
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_silkiescreen_enterscreensnore", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
	}

	private void Start()
	{
		shinyBar.transform.localPosition = GetShinyBarStartPosition();
	}

	public Vector3 GetShinyBarStartPosition()
	{
		float num = Vector3.Distance(shinyBarTopExtent.position, shinyBarBottomExtent.position);
		Vector3 localPosition = shinyBar.transform.localPosition;
		return new Vector3(localPosition.x, num * 0.5f + shinyBarBottomExtent.position.y, shinyBar.transform.localPosition.z);
	}

	public void MoveShinyBarToUpgradePosition()
	{
		shinyBar.transform.DOLocalMove(new Vector3(shinyBar.transform.localPosition.x, -12.5f, shinyBar.transform.localPosition.z), 0.6f).SetEase(Ease.OutSine).SetDelay(0.5f);
	}

	public void MoveShinyBarToStartPosition()
	{
		shinyBar.transform.DOLocalMove(GetShinyBarStartPosition(), 0.6f).SetEase(Ease.OutSine).SetDelay(0.2f);
	}

	private void OnDestroy()
	{
		if (_player != null)
		{
			_player.CharacterCollectionChanged -= HandleCharacterCollectionChanged;
		}
		_player = null;
	}

	private void OnDisable()
	{
		pageController.DragFinished -= HandleDragFinished;
		pageController.CharacterSelected -= HandleCharacterSelected;
		pageController.CharacterPortraitCreated -= HandleCharacterPortraitCreated;
		sortButtons.OnChange -= HandleOnSortChange;
		silkieButton.OnClick -= HandleSilkieClick;
		feedButton.OnClick -= HandleCombineClicked;
	}

	private void Update()
	{
		if (silkieCheatSheet != null && PortPointer.MouseUp()) // Port-only: PortPointer (mouse + -portdebug test input)
		{
			Collider2D collider2D = Physics2D.OverlapPoint(silkieButtonCamera.ScreenToWorldPoint(PortPointer.MousePos())); // Port-only: PortPointer (mouse + -portdebug test input)
			if (collider2D == null || collider2D.GetComponent<tk2dUIItem>() == null || collider2D.GetComponent<tk2dUIItem>() != silkieButton)
			{
				HideCheatSheet();
			}
		}
		PortShinyStep(); // PORTDEBUG-TEMP (Silkie)
		if (_character == null || rankUpScreen.activeSelf)
		{
			return;
		}
		targetFullness = fullShininess * ((float)currentPoints / (float)CurrentRankShinyPointsNeeded());
		if (currentShininess.dimensions.x < targetFullness)
		{
			float x = Mathf.Clamp(EaseOut(currentShininess.dimensions.x, targetFullness, -6f), 0f, targetFullness);
			currentShininess.dimensions = new Vector2(x, currentShininess.dimensions.y);
		}
		else if (targetFullness < currentShininess.dimensions.x)
		{
			float x2 = Mathf.Max(0f, EaseOut(currentShininess.dimensions.x, targetFullness - 1f, -6f));
			currentShininess.dimensions = new Vector2(x2, currentShininess.dimensions.y);
		}
		targetPreviewFullness = fullShininess * ((float)Mathf.Min(CurrentRankShinyPointsNeeded(), previewPoints) / (float)CurrentRankShinyPointsNeeded());
		if (previewShininess.dimensions.x < targetPreviewFullness)
		{
			float x3 = Mathf.Clamp(EaseOut(previewShininess.dimensions.x, targetPreviewFullness, -6f), 0f, targetPreviewFullness);
			previewShininess.dimensions = new Vector2(x3, previewShininess.dimensions.y);
		}
		else if (targetPreviewFullness < previewShininess.dimensions.x)
		{
			float x4 = Mathf.Max(0f, EaseOut(previewShininess.dimensions.x, targetPreviewFullness - 1f, -6f));
			previewShininess.dimensions = new Vector2(x4, previewShininess.dimensions.y);
		}
		if (currentShininess.dimensions.x >= 26f)
		{
			currentShininess.SetBorder(0.46153846f, 0f, 0.5769231f, 0f);
		}
		else
		{
			currentShininess.SetBorder(0f, 0f, 0f, 0f);
		}
		if (previewShininess.dimensions.x >= 26f)
		{
			previewShininess.SetBorder(0.46153846f, 0f, 0.61538464f, 0f);
		}
		else
		{
			previewShininess.SetBorder(0f, 0f, 0f, 0f);
		}
		if (startingRank != _character.shinyRank && startingRank < _character.shinyRank && targetFullness <= currentShininess.dimensions.x)
		{
			Camera.main.depth = 5f;
			previewPoints = 0;
			lastRankUpTime = Time.time;
			startingRank = _character.shinyRank;
			AbilityData ability = GameManager.instance.abilityDatabase.GetAbility(_character.characterDefinition.orderedSlots[_character.shinyRank - 1].abilityId);
			rankUpAbilityName.text = Language.Get(ability.abilityNameKey, "ABILS,CHIPS,ACHVS,LDBS");
			rankUpAbilityDescription.text = Language.Get(ability.abilityDescriptionKey, "ABILS,CHIPS,ACHVS,LDBS");
			rankUpAbilityEffectDescription.text = TTGParseHelper.GetAbilityEffectText(ability, _character);
			rankUpAbilityShinyDescription.text = TTGParseHelper.GetShinyEffectDescription(ability);
			rankUpScreen.SetActive(true);
			animator.Play((_character.shinyRank == 1) ? "CombineScreen_RankUp_Intro" : ((_character.shinyRank == 2) ? "CombineScreen_RankUp2_Intro" : "CombineScreen_RankUp3_Intro"));
			MoveShinyBarToUpgradePosition();
			modelPreviousPosition = TitanTowerController.instance.modelViewer.transform.position;
			modelPreviousRotation = TitanTowerController.instance.modelViewer.transform.localRotation.eulerAngles;
			Sequence sequence = DOTween.Sequence();
			sequence.Insert(0f, TitanTowerController.instance.modelViewer.transform.DOMove(new Vector3(0f, 1.32f, 1.83f), 0.75f).SetEase(Ease.InOutSine));
			sequence.Insert(0f, TitanTowerController.instance.modelViewer.transform.DOLocalRotate(new Vector3(347f, 0f, 0f), 0.75f).SetEase(Ease.InOutSine));
			sequence.Play();
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_silkiescreen_rankupsequence", GFAudioManager.SFX_GROUP, string.Empty, 0.85f, 0f, false, false);
		}
	}

	// PORTDEBUG-TEMP (Silkie): with env PORT_SHINY, every 8 s give the shown figure one rank the way StartCombineRoutine's
	// rank-up branch does (full bar, shinyRank+1), and press Next on the rank-up screen 6 s after it opens.
	private float portShinyTime; // PORTDEBUG-TEMP
	private void PortShinyStep() // PORTDEBUG-TEMP
	{
		if (System.Environment.GetEnvironmentVariable("PORT_SHINY") == null || _character == null) return;
		if (portShinyTime == 0f) portShinyTime = Time.time;
		if (Time.time - portShinyTime < (rankUpScreen.activeSelf ? 6f : 8f)) return;
		portShinyTime = Time.time;
		if (rankUpScreen.activeSelf) { UnityEngine.Debug.Log("[PortShiny] next rank=" + _character.shinyRank); RankUpScreenNextClicked(); return; }
		if (_character.shinyRank >= 3) return;
		currentPoints = CurrentRankShinyPointsNeeded();
		_character.shinyRank = Mathf.Min(3, _character.shinyRank + 1);
		_character.shinyPoints = 0;
		UnityEngine.Debug.Log("[PortShiny] " + _character.characterDefinition.characterName + " rank=" + _character.shinyRank);
	}

	private int ShinyPointsForTier(int tier, int level)
	{
		return level + ((tier == 2) ? greatShinyPoints : ((tier == 1) ? goodShinyPoints : okShinyPoints)) - 1;
	}

	private int CurrentRankShinyPointsNeeded()
	{
		return (startingRank < 1) ? shinyPointsRank1 : ((startingRank == 1) ? shinyPointsRank2 : shinyPointsRank3);
	}

	public void Init(Player player)
	{
		if (_player != player)
		{
			if (_player != null)
			{
				_player.CharacterCollectionChanged -= HandleCharacterCollectionChanged;
			}
			_player = player;
			if (player != null)
			{
				player.CharacterCollectionChanged += HandleCharacterCollectionChanged;
				HandleCharacterCollectionChanged();
			}
		}
	}

	public void EnableSortButtons(bool enable = true)
	{
		tk2dUIToggleButton[] toggleBtns = sortButtons.ToggleBtns;
		for (int i = 0; i < toggleBtns.Length; i++)
		{
			toggleBtns[i].uiItem.enabled = enable;
		}
	}

	private void HandleCharacterCollectionChanged()
	{
		List<Character> list = new List<Character>(_player.characters);
		list.Remove(_character);
		pageController.SetList(list);
		HandleOnSortChange(sortButtons);
	}

	private void HandleSilkieClick()
	{
		ShowCheatSheet();
	}

	// The binary's HandleSilkieClick is a branch into this body, which toggles the sheet.
	private void ShowCheatSheet()
	{
		if (silkieCheatSheet == null)
		{
			silkieCheatSheet = ObjectPool.GetObjectFromResource<SilkieCheatSheet>("Prefabs/GUI/SilkieCheatSheet", Vector3.zero, false);
			silkieCheatSheet.Init(_character);
			Vector3 worldPositionInCamera = CameraUtility.GetWorldPositionInCamera(silkieButton.transform.position + new Vector3(24f, 10f, 0f), silkieButtonCamera, CameraUtility.GetCameraForLayer(1 << silkieCheatSheet.gameObject.layer));
			silkieCheatSheet.transform.position = new Vector3(worldPositionInCamera.x, worldPositionInCamera.y, -100f);
			silkieCheatSheet.gameObject.SetActive(true);
			silkieCheatSheet.transform.DOScale(new Vector3(0.9f, 0.9f, 1f), 0.15f).From().SetEase(Ease.OutBack);
			silkieHelpBubble.gameObject.SetActive(false);
		}
		else
		{
			HideCheatSheet();
		}
	}

	private void HideCheatSheet()
	{
		if (silkieCheatSheet != null)
		{
			DOTween.Kill(silkieCheatSheet.transform);
			ObjectPool.PoolObject(silkieCheatSheet.gameObject, false);
			silkieCheatSheet = null;
			silkieHelpBubble.gameObject.SetActive(true);
		}
	}

	private void UpdateCharacter()
	{
		if (_character == null)
		{
			return;
		}
		List<AbilitySlot> orderedSlots = _character.characterDefinition.orderedSlots;
		if (orderedSlots.Count > 0)
		{
			for (int i = 0; i < rankUpAbilityButtons.Count; i++)
			{
				AbilityData ability = ((i < orderedSlots.Count) ? GameManager.instance.abilityDatabase.GetAbility(orderedSlots[i].abilityId) : null);
				rankUpAbilityButtons[i].Init(ability);
			}
		}
		startingRank = _character.shinyRank;
		currentPoints = ((_character.shinyRank < 3) ? _character.shinyPoints : CurrentRankShinyPointsNeeded());
		previewPoints = 0;
		AbilitySlot abilitySlot;
		if (_character.shinyRank < 3)
		{
			if (_character.characterDefinition.orderedSlots.Count <= _character.shinyRank)
			{
				return;
			}
			abilitySlot = _character.characterDefinition.orderedSlots[_character.shinyRank];
		}
		else
		{
			abilitySlot = _character.characterDefinition.orderedSlots.GetLastItem();
		}
		AbilityData ability2 = GameManager.instance.abilityDatabase.GetAbility(abilitySlot.abilityId);
		abilityIconSprite.SetSprite(ability2.iconSprite);
		string text = ((ability2.castTime > 0f) ? "TTG_battlebar_abilityicon_backing_goldcast" : ((ability2.numChargesRequired < 1) ? "TTG_battlebar_abilityicon_backing_gold" : "TTG_battlebar_abilityicon_backing_tripple_gold"));
		int spriteIdByName = abilityBackingSprite.Collection.GetSpriteIdByName(text, -1);
		if (spriteIdByName == -1)
		{
			UnityEngine.Debug.LogError("SetSprite - Sprite not found in collection: " + text);
		}
		else
		{
			abilityBackingSprite.spriteId = spriteIdByName;
		}
	}

	private void UpdateCombineSlotWithCharacter(Character character)
	{
		if (_character == character)
		{
			return;
		}
		if (_character.shinyRank < 3)
		{
			if (childCombineCharacter != character)
			{
				slotAnimator.Play("combinescreen_fig_intro", 0, 0f);
				slotCharPortrait.gameObject.SetActive(true);
				slotCharPortrait.GetComponent<MeshRenderer>().enabled = true;
				slotCharLevelText.text = Language.Get("LVL", "MENUS,GUI") + " " + character.level;
				slotCharLevelText.color = ((character.level < character.levelTable.maxLevel) ? Color.white : TTGColors.MAX_LEVEL_TEXT_COLOR);
				slotCharPortrait.SetSprite(character.characterDefinition.portraitSprite);
				slotChip.transform.parent.gameObject.SetActive(true);
				feedButton.gameObject.SetActive(true);
				silkieSleepParticle.emissionRate = 0f;
				UpdatePreviewBarWithCombineCharacter(character);
			}
		}
		else
		{
			currentPoints = CurrentRankShinyPointsNeeded();
		}
	}

	private void PlaySilkieIdle(string idleName)
	{
		if (!silkieAnimator.currentClip.name.Contains("idle"))
		{
			silkieAnimator.Play(idleName + "_intro", true);
			silkieAnimator.AddToQueue(idleName);
		}
		else
		{
			silkieAnimator.Play(idleName);
		}
	}

	private void UpdatePreviewBarWithCombineCharacter(Character character)
	{
		childCombineCharacter = character;
		string path;
		if (!_character.characterDefinition.characterClass.Equals(character.characterDefinition.characterClass))
		{
			previewPoints = _character.shinyPoints + childCombineCharacter.level + okShinyPoints - 1;
			PlaySilkieIdle("idle1");
			path = "Audio/SFX/sfx_menus_silkiescreen_figureplacelevel1";
		}
		else if (!_character.characterDefinition.Equals(character.characterDefinition))
		{
			previewPoints = _character.shinyPoints + childCombineCharacter.level + goodShinyPoints - 1;
			PlaySilkieIdle("idle2");
			path = "Audio/SFX/sfx_menus_silkiescreen_figureplacelevel2";
		}
		else
		{
			previewPoints = _character.shinyPoints + childCombineCharacter.level + greatShinyPoints - 1;
			PlaySilkieIdle("idle3");
			path = "Audio/SFX/sfx_menus_silkiescreen_figureplacelevel3";
		}
		GFAudioManager.instance.PlayClipFromResources(path, GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
	}

	[DebuggerHidden]
	private IEnumerator StartCombineRoutine()
	{
		backButton.enabled = false;
		pageController.dragEnabled = false;
		pageController.portraitSelectionEnabled = false;
		pageController.dragNavigationEnabled = false;
		pageController.dotNavigationEnabled = false;
		GFAudioManager.instance.PlayClipFromResources("Audio/VO/" + robinFeedSFXNames[Random.Range(0, robinFeedSFXNames.Length)], GFAudioManager.VOICEOVER_GROUP, string.Empty, 1f, 0f, false, false);
		if (silkieAnimator.currentClip.name.Contains("idle1"))
		{
			silkieBurpAnimator.PlayFromFrame("burp1", 0, true);
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_silkiescreen_burplevel1", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
		if (silkieAnimator.currentClip.name.Contains("idle2"))
		{
			silkieBurpAnimator.PlayFromFrame("burp2", 0, true);
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_silkiescreen_burplevel2", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
		if (silkieAnimator.currentClip.name.Contains("idle3"))
		{
			silkieBurpAnimator.PlayFromFrame("burp3", 0, true);
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_silkiescreen_burplevel3", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
		yield return new WaitForSeconds(1f);
		slotCharPortrait.gameObject.SetActive(false);
		_player.RemoveCharacterFromAll(childCombineCharacter);
		TitanTowerController.instance.characterSelect.pageController.SetList(_player.characters);
		yield return new WaitForSeconds(1f);
		int currentRankShinyPointsNeeded = CurrentRankShinyPointsNeeded();
		currentPoints = Mathf.Min(currentRankShinyPointsNeeded, previewPoints);
		_character.shinyPoints = previewPoints;
		if (_character.shinyPoints < currentRankShinyPointsNeeded)
		{
			backButton.enabled = true;
			pageController.dragEnabled = true;
			pageController.portraitSelectionEnabled = true;
			pageController.dragNavigationEnabled = true;
			pageController.dotNavigationEnabled = true;
		}
		else
		{
			_character.shinyPoints = Mathf.Max(0, _character.shinyPoints - currentRankShinyPointsNeeded);
			_character.shinyRank = Mathf.Min(3, _character.shinyRank + 1);
			if (_character.shinyRank > 2)
			{
				AchievementsDatabase.UnlockAchievementId("TTG_SILKIESNACK", 0, 0f);
			}
			GFAudioManager.instance.PlayClipFromResources("Audio/VO/" + shinyLevelSFXNames[Random.Range(0, shinyLevelSFXNames.Length)], GFAudioManager.VOICEOVER_GROUP, string.Empty, 1f, 0f, false, false);
		}
		_player.Save();
		silkieSleepParticle.emissionRate = 1f;
	}

	[DebuggerHidden]
	private IEnumerator ShowWarningDialog()
	{
		if (!_showWarning)
		{
			feedButton.gameObject.SetActive(false);
			StartCoroutine("StartCombineRoutine");
			silkieAnimator.Play("combine");
			silkieAnimator.AddToQueue("sleep");
			slotAnimator.Play("combinescreen_fig_suckup");
			yield break;
		}
		PopupDialog dialog = ObjectPool.GetObjectFromResource<PopupDialog>("Prefabs/GUI/PopUP_Window", Vector3.zero, false);
		dialog.gameObject.SetLayerRecursively(LayerMask.NameToLayer("UI3"));
		dialog.transform.parent = GUICamera.instance.anchorMiddleCenter;
		dialog.transform.localPosition = new Vector3(0f, 0f, -200f);
		dialog.descriptionText.text = string.Format(Language.Get("FEEDTOSILKIE", "MENUS,GUI"), childCombineCharacter.characterDefinition.characterName, childCombineCharacter.level);
		dialog.gameObject.SetActive(true);
		while (dialog.gameObject.activeSelf)
		{
			yield return null;
		}
		if (dialog.isConfirmed)
		{
			feedButton.gameObject.SetActive(false);
			StartCoroutine("StartCombineRoutine");
			silkieAnimator.Play("combine");
			silkieAnimator.AddToQueue("sleep");
			slotAnimator.Play("combinescreen_fig_suckup");
			if (Application.isPlaying)
			{
				CommunicatorManager.instance.UpdateMissionWithTargetMessage("FeedSilkie", 1);
			}
		}
		else
		{
			ObjectPool.PoolObject(dialog.gameObject, false);
		}
	}

	private void HandleCombineClicked()
	{
		StartCoroutine(ShowWarningDialog());
	}

	private void ClearCharacterToCombine()
	{
		childCombineCharacter = null;
		slotCharPortrait.gameObject.SetActive(false);
		slotChip.transform.parent.gameObject.SetActive(false);
		feedButton.gameObject.SetActive(false);
		silkieSleepParticle.emissionRate = 1f;
		silkieAnimator.Play("sleep", true);
		previewPoints = 0;
	}

	private void HandleDragFinished(CharacterSelectPortrait portrait)
	{
		Collider2D[] array = Physics2D.OverlapPointAll(pageController.upperCamera.ScreenToWorldPoint(pageController.lowerCamera.WorldToScreenPoint(portrait.transform.position)), 1 << LayerMask.NameToLayer("UI"));
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].gameObject.name.Equals("main_slot") && _character != portrait.character)
			{
				UpdateCombineSlotWithCharacter(portrait.character);
			}
		}
	}

	private void HandleCharacterPortraitCreated(CharacterSelectPortrait portait)
	{
		portait.transform.position = portait.transform.position + new Vector3(0f, 0f, -100f);
	}

	private void HandleCharacterSelected(Character character)
	{
		UpdateCombineSlotWithCharacter(character);
	}

	private void HandleOnSortChange(tk2dUIToggleButtonGroup group)
	{
		switch (group.SelectedIndex)
		{
		case 0:
			pageController.filteredCharacters.Sort((Character x, Character y) => y.uid.CompareTo(x.uid));
			break;
		case 1:
			pageController.filteredCharacters.Sort((Character x, Character y) => y.level.CompareTo(x.level));
			break;
		}
		pageController.UpdatePages();
	}

	private void HandleSlotClicked()
	{
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_silkiescreen_figureplaceundo", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		ClearCharacterToCombine();
	}

	private void RankUpScreenNextClicked()
	{
		currentPoints = ((_character.shinyRank < 3) ? _character.shinyPoints : CurrentRankShinyPointsNeeded());
		previewPoints = 0;
		animator.Play((_character.shinyRank == 1) ? "CombineScreen_RankUp_Outro" : ((_character.shinyRank == 2) ? "CombineScreen_RankUp2_Outro" : "CombineScreen_RankUp3_Outro"));
		StartCoroutine("RankUpOutroCheck");
		Sequence sequence = DOTween.Sequence();
		sequence.Insert(0f, TitanTowerController.instance.modelViewer.transform.DOMove(modelPreviousPosition, 0.75f).SetEase(Ease.InOutSine));
		sequence.Insert(0f, TitanTowerController.instance.modelViewer.transform.DOLocalRotate(modelPreviousRotation, 0.75f).SetEase(Ease.InOutSine));
		sequence.Play();
	}

	[DebuggerHidden]
	private IEnumerator RankUpOutroCheck()
	{
		yield return new WaitForEndOfFrame();
		string stateName = (_character.shinyRank == 1) ? "CombineScreen_RankUp_Outro" : ((_character.shinyRank == 2) ? "CombineScreen_RankUp2_Outro" : "CombineScreen_RankUp3_Outro");
		MoveShinyBarToStartPosition();
		while (animator.IsName(stateName) && animator.IsPlaying())
		{
			yield return new WaitForEndOfFrame();
		}
		UpdateCharacter();
		rankUpScreen.SetActive(false);
		Camera.main.depth = 3f;
		backButton.enabled = true;
		pageController.dragEnabled = true;
		pageController.portraitSelectionEnabled = true;
		pageController.dragNavigationEnabled = true;
		pageController.dotNavigationEnabled = true;
	}

	private void InitPortrait(CharacterSelectPortrait portrait, Character character)
	{
		portrait.Init(character);
		portrait.mode = (_player.IsCharacterInParty(character) ? CharacterSelectPortraitMode.Equipped : CharacterSelectPortraitMode.Normal);
		if (Time.unscaledTime - timeEnabled > 0.25f)
		{
			portrait.animator.Play(Animator.StringToHash("Intro"), 0, 1f);
		}
	}

	private float EaseOut(float current, float target, float coeff)
	{
		return target - (target - current) * Mathf.Exp(Time.deltaTime * coeff) + 0.01f;
	}
}
