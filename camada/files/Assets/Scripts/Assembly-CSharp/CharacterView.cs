using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class CharacterView : MonoBehaviour
{
	private static Dictionary<CharacterClass, string> classIconSpriteNames;

	private Action<Character> CharacterChanged__BackingField;

	public tk2dUIItem viewInLibraryButton;

	public SimpleTextButton combineButton;

	public SimpleTextButton scrapButton;

	public SimpleTextButton modChipButton;

	public SimpleTextButton levelUpButton;

	public TextMeshPro nameText;

	public tk2dSprite classIconSprite;

	public tk2dUIItem classIconButton;

	public ClassBonusBox classBonusBox;

	public TextMeshPro levelText;

	public tk2dSprite xpBackingSprite;

	public tk2dSlicedSpriteHelper xpFillSprite;

	public CharacterViewShinyRank shinyRank;

	public CharacterViewAbilities abilities;

	public CharacterViewStat healthStat;

	public CharacterViewStat attackStat;

	public CharacterViewStat speedStat;

	public CharacterViewStat luckStat;

	public CharacterViewStat dodgeStat;

	public CharacterViewModChipSlot modChipSlot;

	public FavoriteButton favoriteButton;

	public tk2dUIItem leftNavButton;

	public tk2dUIItem rightNavButton;

	public tk2dUIItem equipButton;

	public tk2dSprite equipArrowSprite;

	public TextMeshPro equipText;

	public ModelViewer modelViewer;

	public ModelViewerCamera modelViewerCamera;

	public float xpFillMaxWidth;

	private ShopFigureModel shopFigure;

	private CharacterStatInfoBox characterStatInfoBox;

	private Camera classButtonCamera;

	private string[] showFigureSFX;

	private string rareFigureSFX;

	private AudioSource showFigSource;

	private bool playedshowFigSFX;

	private Character _character;

	private Player _player;

	private List<Character> _characterList;

	public Character character
	{
		get
		{
			return _character;
		}
		set
		{
			Init(value, _characterList, _player);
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
			Init(_character, _characterList, value);
		}
	}

	public event Action<Character> CharacterChanged
	{
		add
		{
			CharacterChanged__BackingField = (Action<Character>)Delegate.Combine(CharacterChanged__BackingField, value);
		}
		remove
		{
			CharacterChanged__BackingField = (Action<Character>)Delegate.Remove(CharacterChanged__BackingField, value);
		}
	}

	static CharacterView()
	{
		classIconSpriteNames = new Dictionary<CharacterClass, string>();
		classIconSpriteNames.Add(CharacterClass.Beast, "menu_characterview_classicon_beast");
		classIconSpriteNames.Add(CharacterClass.Cute, "menu_characterview_classicon_cute");
		classIconSpriteNames.Add(CharacterClass.DarkArts, "menu_characterview_classicon_darkarts");
		classIconSpriteNames.Add(CharacterClass.MartialArts, "menu_characterview_classicon_martialarts");
		classIconSpriteNames.Add(CharacterClass.Super, "menu_characterview_classicon_super");
		classIconSpriteNames.Add(CharacterClass.Tech, "menu_characterview_classicon_tech");
		classIconSpriteNames.Add(CharacterClass.None, "menu_characterview_classicon_none");
	}

	public CharacterView()
	{
		xpFillMaxWidth = 65f;
		showFigureSFX = new string[3] { "sfx_vo_robin_towerfigs1_kpr", "sfx_vo_robin_towerfigs1_kpr1", "sfx_vo_robin_towerfigs3_kpr" };
		rareFigureSFX = "sfx_vo_robin_towerfigs4_kpr";
	}

	private void Awake()
	{
		if (classBonusBox.gameObject.activeSelf)
		{
			classBonusBox.gameObject.SetActive(false);
		}
	}

	private void Start()
	{
		classButtonCamera = tk2dCamera.CameraForLayer(classIconButton.gameObject.layer).ScreenCamera;
	}

	private void OnEnable()
	{
		viewInLibraryButton.OnClick += HandleViewInLibraryClick;
		scrapButton.uiItem.OnClick += HandleScrapClick;
		classIconButton.OnClick += HandleClassIconClick;
		healthStat.uiItem.OnClickUIItem += HandleStatClick;
		attackStat.uiItem.OnClickUIItem += HandleStatClick;
		dodgeStat.uiItem.OnClickUIItem += HandleStatClick;
		luckStat.uiItem.OnClickUIItem += HandleStatClick;
		leftNavButton.OnClickUIItem += HandleOnNavClick;
		rightNavButton.OnClickUIItem += HandleOnNavClick;
		equipButton.OnClick += HandleOnEquipClick;
		modelViewer.xSpeed = 150f;
		modelViewer.ySpeed = 0f;
		modelViewer.useHitArea = true;
		modelViewerCamera.enabled = false;
		if (_character != null)
		{
			ShowFigure();
			HandleUpdated();
		}
	}

	private void OnDisable()
	{
		viewInLibraryButton.OnClick -= HandleViewInLibraryClick;
		scrapButton.uiItem.OnClick -= HandleScrapClick;
		leftNavButton.OnClickUIItem -= HandleOnNavClick;
		rightNavButton.OnClickUIItem -= HandleOnNavClick;
		equipButton.OnClick -= HandleOnEquipClick;
		classIconButton.OnClick -= HandleClassIconClick;
		healthStat.uiItem.OnClickUIItem -= HandleStatClick;
		attackStat.uiItem.OnClickUIItem -= HandleStatClick;
		dodgeStat.uiItem.OnClickUIItem -= HandleStatClick;
		luckStat.uiItem.OnClickUIItem -= HandleStatClick;
	}

	private void OnDestroy()
	{
		if (_character != null)
		{
			_character.Updated -= HandleUpdated;
		}
	}

	private void Update()
	{
		if (!classBonusBox.gameObject.activeSelf && characterStatInfoBox == null)
		{
			return;
		}
		if (!PortPointer.MouseUp()) // Port-only: PortPointer (mouse + -portdebug test input)
		{
			return;
		}
		Collider2D collider2D = Physics2D.OverlapPoint(classButtonCamera.ScreenToWorldPoint(PortPointer.MousePos())); // Port-only: PortPointer (mouse + -portdebug test input)
		if (collider2D != null)
		{
			tk2dUIItem component = collider2D.GetComponent<tk2dUIItem>();
			if (component != null)
			{
				if (component != classIconButton)
				{
					classBonusBox.gameObject.SetActive(false);
				}
				if (component == healthStat.uiItem || component == attackStat.uiItem || component == dodgeStat.uiItem || component == luckStat.uiItem)
				{
					return;
				}
				HideCharacterStatInfoBox();
				return;
			}
		}
		classBonusBox.gameObject.SetActive(false);
		HideCharacterStatInfoBox();
	}

	private void HandleViewInLibraryClick()
	{
		UnityEngine.Debug.Log("Open this character in library");
	}

	private void HandleCombineClick()
	{
		UnityEngine.Debug.Log("Open the Combine GUI for this character");
	}

	private void HandleScrapClick()
	{
		StartCoroutine(ShowPawnWindow());
	}

	public void Init(Character character, List<Character> characterList, Player player)
	{
		if (_character == character)
		{
			if (_characterList == characterList && _player == player)
			{
				return;
			}
		}
		else
		{
			if (_character != null)
			{
				_character.Updated -= HandleUpdated;
				RemoveFigure();
			}
			_character = character;
			favoriteButton.Init(character);
			if (_character != null)
			{
				_character.Updated += HandleUpdated;
				HandleUpdated();
				ShowFigure();
				GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_tower_opencharinfopage", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
			}
			OnCharacterChanged(character);
		}
		if (_characterList != characterList)
		{
			_characterList = characterList;
		}
		if (_player != player)
		{
			if (_player != null)
			{
				_player.PartyChanged -= HandlePartyChanged;
			}
			_player = player;
			if (player != null)
			{
				player.PartyChanged += HandlePartyChanged;
				HandlePartyChanged();
			}
		}
	}

	public void EnableButtons(bool enable = true)
	{
		leftNavButton.enabled = enable;
		rightNavButton.enabled = enable;
		equipButton.enabled = enable;
		favoriteButton.toggleButton.uiItem.enabled = enable;
		scrapButton.uiItem.enabled = enable;
		combineButton.uiItem.enabled = enable;
		modChipButton.uiItem.enabled = enable;
		modChipSlot.uiItem.enabled = enable;
		viewInLibraryButton.enabled = enable;
		abilities.EnableButtons(enable);
		healthStat.uiItem.enabled = enable;
		attackStat.uiItem.enabled = enable;
		dodgeStat.uiItem.enabled = enable;
		luckStat.uiItem.enabled = enable;
		classIconButton.enabled = enable;
	}

	public void MoveFigureToLibraryPos()
	{
		if (shopFigure != null)
		{
			shopFigure.transform.DOLocalMove(new Vector3(0f, -1.075f, 0f), 0.25f).SetEase(Ease.OutSine);
		}
	}

	public void MoveFigureToCharViewPos()
	{
		if (shopFigure != null)
		{
			shopFigure.transform.DOLocalMove(new Vector3(0f, -0.86f, 0f), 0.25f).SetEase(Ease.OutSine);
		}
	}

	private void ShowFigure()
	{
		if (shopFigure == null)
		{
			shopFigure = ObjectPool.GetObjectFromResource<ShopFigureModel>(_character.characterDefinition.shopFigurePath, Vector3.zero, true);
			if (shopFigure != null)
			{
				modelViewer.transform.localRotation = Quaternion.identity;
				shopFigure.Init(_character);
				shopFigure.transform.parent = modelViewer.transform;
				shopFigure.transform.localPosition = new Vector3(0f, -0.86f, 0f);
				shopFigure.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
			}
		}
		if (!playedshowFigSFX && (showFigSource == null || !showFigSource.isPlaying))
		{
			playedshowFigSFX = true;
			string text = ((_character.characterDefinition.characterRarity != CharacterRarity.Rare05) ? showFigureSFX[UnityEngine.Random.Range(0, showFigureSFX.Length)] : rareFigureSFX);
			showFigSource = GFAudioManager.instance.PlayClipFromResources("Audio/VO/" + text, GFAudioManager.VOICEOVER_GROUP, string.Empty, 1f, 0f, false, false);
		}
	}

	private void RemoveFigure()
	{
		if (shopFigure != null)
		{
			shopFigure.Init(null);
			ObjectPool.PoolObject(shopFigure.gameObject, false);
			shopFigure = null;
		}
	}

	[DebuggerHidden]
	private IEnumerator ShowPawnWindow()
	{
		PopupDialogPawn dialog = ObjectPool.GetObjectFromResource<PopupDialogPawn>("Prefabs/GUI/PopUP_WindowPawn", Vector3.zero, false);
		dialog.transform.parent = GUICamera.instance.anchorMiddleCenter;
		dialog.transform.localPosition = new Vector3(0f, 0f, -200f);
		dialog.descriptionText.text = Language.Get("PAWNFIGDESC", "MENUS,GUI");
		dialog.InitForCharacter(_character);
		dialog.gameObject.SetActive(true);
		dialog.gameObject.SetLayerRecursively(LayerMask.NameToLayer("UI3"));
		while (dialog.gameObject.activeSelf)
		{
			yield return null;
		}
		if (dialog.isConfirmed)
		{
			if (_characterList.Count == 1)
			{
				_characterList = _player.characters;
				TitanTowerController.instance.characterSelect.filterButtons.SelectedIndex = 0;
			}
			int num = _characterList.IndexOf(_character);
			if (_character.characterDefinition.characterName.Contains("Beast Boy"))
			{
				CommunicatorManager.instance.UpdateMissionWithTargetMessage("PawnBeastBoy", 1);
			}
			int num2 = num + 1;
			if (_characterList.Count <= num2)
			{
				num2 = 0;
			}
			Character character = _characterList[num2];
			_characterList.Remove(_character);
			_player.AddCurrency(dialog.currencyReceived);
			_player.RemoveCharacterFromAll(_character);
			_player.Save();
			Init(character, _characterList, _player);
			TitanTowerController.instance.characterSelect.ForceUpdatePageControllerList();
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_battle_tofu_coincollect", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
		ObjectPool.PoolObject(dialog.gameObject, false);
	}

	private void HandleUpdated()
	{
		CharacterDefinition characterDefinition = _character.characterDefinition;
		nameText.text = Language.Get(characterDefinition.characterNameKey, "NPCS,FIGS");
		classIconSprite.SetSprite(classIconSpriteNames[characterDefinition.characterClass]);
		levelText.text = Language.Get("LVL", "MENUS,GUI") + " " + _character.level;
		levelText.color = ((_character.level < _character.levelTable.maxLevel) ? Color.white : TTGColors.MAX_LEVEL_TEXT_COLOR);
		DOTween.To(() => xpFillSprite.width, delegate(float x)
		{
			xpFillSprite.width = x;
		}, _character.isMaxLevel ? xpFillMaxWidth : (xpFillMaxWidth * _character.currentLevelProgress), 0.25f).SetEase(Ease.OutSine);
		if (shinyRank != null)
		{
			shinyRank.UpdateWithCharacter(_character);
		}
		abilities.Init(_character);
		healthStat.Init(_character);
		attackStat.Init(_character);
		luckStat.Init(_character);
		dodgeStat.Init(_character);
		modChipSlot.Init(_character.modChip);
		HandlePartyChanged();
		combineButton.isEnabled = _character.level > 4;
		combineButton.textMesh.text = (combineButton.isEnabled ? Language.Get("ENHANCE", "MENUS,GUI") : string.Format(Language.Get("UNLOCKSFIVE", "MENUS,GUI"), 5));
		modChipButton.isEnabled = _character.modChipUnlocked;
		modChipButton.textMesh.text = (modChipButton.isEnabled ? Language.Get("MODCHIP", "MENUS,GUI") : string.Format(Language.Get("UNLOCKSFIVE", "MENUS,GUI"), 5));
	}

	private void HandlePartyChanged()
	{
		if (_player != null)
		{
			if (!_player.activeParty.Contains(_character))
			{
				equipArrowSprite.scale = new Vector3(0.9f, 0.9f, 1f);
				equipText.text = Language.Get("EQUIP", "MENUS,GUI");
			}
			else
			{
				equipArrowSprite.scale = new Vector3(0.9f, -0.9f, 1f);
				equipText.text = Language.Get("UNEQUIP", "MENUS,GUI");
			}
		}
	}

	private void HandleClassIconClick()
	{
		if (_character != null)
		{
			classBonusBox.Init(_character);
			classBonusBox.gameObject.SetActive(!classBonusBox.gameObject.activeSelf);
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_tooltips", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
	}

	private void HandleStatClick(tk2dUIItem uiItem)
	{
		CharacterViewStat component = uiItem.GetComponent<CharacterViewStat>();
		if (component != null)
		{
			ShowCharacterStatInfoBox(component);
		}
	}

	private void ShowCharacterStatInfoBox(CharacterViewStat stat)
	{
		if (characterStatInfoBox == null)
		{
			characterStatInfoBox = ObjectPool.GetObjectFromResource<CharacterStatInfoBox>("Prefabs/GUI/CharacterStatInfoBox_CharacterView", Vector3.zero, true);
		}
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_tooltips", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		if (characterStatInfoBox.characterViewStat == stat)
		{
			HideCharacterStatInfoBox();
			return;
		}
		characterStatInfoBox.Init(stat);
		characterStatInfoBox.transform.parent = stat.transform;
		characterStatInfoBox.transform.localPosition = Vector3.zero;
		characterStatInfoBox.transform.localRotation = Quaternion.identity;
		characterStatInfoBox.transform.localScale = Vector3.one;
	}

	public void HideCharacterStatInfoBox()
	{
		if (characterStatInfoBox != null)
		{
			characterStatInfoBox.Init(null);
			ObjectPool.PoolObject(characterStatInfoBox.gameObject, false);
			characterStatInfoBox = null;
		}
	}

	private void HandleOnEquipClick()
	{
		StartCoroutine(DoEquip());
	}

	[DebuggerHidden]
	private IEnumerator DoEquip()
	{
		if (!_character.characterDefinition.canUseInBattle || (!_player.IsCharacterInParty(_character) && _player.isActivePartyFull))
		{
			PopupDialog dialog = ObjectPool.GetObjectFromResource<PopupDialog>("Prefabs/GUI/PopUP_Window", Vector3.zero, false);
			dialog.gameObject.SetLayerRecursively(LayerMask.NameToLayer("UI3"));
			dialog.transform.parent = GUICamera.instance.anchorMiddleCenter;
			dialog.transform.localPosition = new Vector3(0f, 0f, -200f);
			dialog.descriptionText.text = ((!_character.characterDefinition.canUseInBattle) ? "This character is not yet set up for battle, and therefore cannot be added to your party." : Language.Get("SQUADFULL", "MENUS,GUI"));
			dialog.gameObject.SetActive(true);
			yield return new WaitForInactive(dialog.gameObject);
			ObjectPool.PoolObject(dialog.gameObject, false);
			yield break;
		}
		if (_player.IsCharacterInParty(_character))
		{
			if (_player.activeParty.Count == 1)
			{
				PopupDialog dialog2 = ObjectPool.GetObjectFromResource<PopupDialog>("Prefabs/GUI/PopUP_Window", Vector3.zero, false);
				dialog2.gameObject.SetLayerRecursively(LayerMask.NameToLayer("UI3"));
				dialog2.transform.parent = GUICamera.instance.anchorMiddleCenter;
				dialog2.transform.localPosition = new Vector3(0f, 0f, -200f);
				dialog2.headerText.text = Language.Get("WARNING", "MENUS,GUI");
				dialog2.descriptionText.text = Language.Get("ATLEASTONE", "MENUS,GUI");
				dialog2.gameObject.SetActive(true);
				yield return new WaitForInactive(dialog2.gameObject);
				ObjectPool.PoolObject(dialog2.gameObject, false);
				yield break;
			}
			_player.RemoveFromParty(_character);
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_tower_unequipchar", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
		else
		{
			_player.AddToParty(_character);
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_tower_equipcharacter", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
	}

	private void HandleOnNavClick(tk2dUIItem button)
	{
		int num = _characterList.IndexOf(_character);
		int index;
		if (button == leftNavButton)
		{
			index = num - 1;
			if (index < 0)
			{
				index = _characterList.Count - 1;
			}
		}
		else
		{
			index = num + 1;
			if (_characterList.Count <= index)
			{
				index = 0;
			}
		}
		Init(_characterList[index], _characterList, _player);
	}

	protected void OnCharacterChanged(Character character)
	{
		if (CharacterChanged__BackingField != null)
		{
			CharacterChanged__BackingField(character);
		}
	}
}
