using TMPro;
using UnityEngine;

public class CharacterSelectPortrait : MonoBehaviour
{
	public Animator animator;

	public tk2dUIItem uiItem;

	public tk2dSprite portraitSprite;

	public tk2dSprite equippedSprite;

	public tk2dSprite xpBackSprite;

	public tk2dSlicedSpriteHelper xpFillSprite;

	public TextMeshPro levelText;

	public TextMeshPro questionMarkText;

	public tk2dSprite favoriteIcon;

	public Transform newTag;

	public float xpFillMaxWidth;

	private bool isPlayerCharacter = true;

	private CharacterSelectPortraitMode _mode;

	private Character _character;

	private CharacterDefinition _characterDefinition;

	public CharacterSelectPortraitMode mode
	{
		get
		{
			return _mode;
		}
		set
		{
			_mode = value;
			UpdateMode();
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
			Init(value);
		}
	}

	public CharacterDefinition characterDefinition
	{
		get
		{
			return _characterDefinition;
		}
		set
		{
			Init(value);
		}
	}

	private void Awake()
	{
		questionMarkText.gameObject.SetActive(false);
		newTag.gameObject.SetActive(false);
	}

	private void OnDestroy()
	{
		if (_character != null)
		{
			_character.Updated -= HandleUpdated;
		}
	}

	public void Init(Character character)
	{
		if (isPlayerCharacter && _character == character)
		{
			return;
		}
		if (_character != null)
		{
			_character.Updated -= HandleUpdated;
		}
		_character = character;
		_characterDefinition = null;
		isPlayerCharacter = true;
		if (character != null)
		{
			character.Updated += HandleUpdated;
			HandleUpdated();
		}
	}

	public void Init(CharacterDefinition characterDefinition)
	{
		if (!isPlayerCharacter && characterDefinition == _characterDefinition)
		{
			return;
		}
		isPlayerCharacter = false;
		_characterDefinition = characterDefinition;
		if (_character != null)
		{
			_character.Updated -= HandleUpdated;
		}
		_character = null;
		if (_characterDefinition != null)
		{
			portraitSprite.SetSprite(_characterDefinition.portraitSpriedId);
			levelText.gameObject.SetActive(false);
			xpBackSprite.gameObject.SetActive(false);
			xpFillSprite.gameObject.SetActive(false);
			favoriteIcon.gameObject.SetActive(false);
			newTag.gameObject.SetActive(false);
		}
	}

	private void HandleUpdated()
	{
		portraitSprite.SetSprite(_character.characterDefinition.portraitSpriedId);
		levelText.gameObject.SetActive(true);
		levelText.text = Language.Get("LVL", "MENUS,GUI") + " " + _character.level;
		levelText.color = ((_character.level < _character.levelTable.maxLevel) ? Color.white : TTGColors.MAX_LEVEL_TEXT_COLOR);
		xpBackSprite.gameObject.SetActive(true);
		xpFillSprite.gameObject.SetActive(true);
		xpFillSprite.width = (_character.isMaxLevel ? xpFillMaxWidth : (xpFillMaxWidth * _character.currentLevelProgress));
		favoriteIcon.gameObject.SetActive(_character.isFavorite);
		newTag.gameObject.SetActive(!_character.isViewed);
	}

	private void UpdateMode()
	{
		questionMarkText.gameObject.SetActive(false);
		equippedSprite.gameObject.SetActive(false);
		portraitSprite.color = Color.white;
		if (_mode == CharacterSelectPortraitMode.Unknown)
		{
			portraitSprite.color = Color.black;
			questionMarkText.gameObject.SetActive(true);
		}
		else if (_mode == CharacterSelectPortraitMode.Equipped)
		{
			equippedSprite.gameObject.SetActive(true);
		}
	}
}
