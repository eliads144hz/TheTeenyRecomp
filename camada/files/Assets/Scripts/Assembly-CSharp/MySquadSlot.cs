using TMPro;
using UnityEngine;

public class MySquadSlot : MonoBehaviour
{
	public tk2dSprite backingSprite;

	public tk2dSprite portraitSprite;

	public tk2dTintAdapter portraitSpriteTint;

	public TextMeshPro levelText;

	public tk2dSprite xpBackingSprite;

	public tk2dSlicedSpriteHelper xpFillSprite;

	public TextMeshPro healthText;

	public tk2dSprite deathXSprite;

	public tk2dUIItem uiItem;

	public tk2dUIDragItem dragItem;

	public BoxCollider2D boxCollider2D;

	public GameObject arrowGrp;

	public Animator arrowAnimator;

	public float xpFillMaxWidth;

	private bool _showHealth;

	private Character _character;

	private Renderer _portraitRenderer;

	public bool showHealth
	{
		get
		{
			return _showHealth;
		}
		set
		{
			if (_showHealth != value)
			{
				_showHealth = value;
				HandleUpdated();
			}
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

	public Renderer portraitRenderer
	{
		get
		{
			if (_portraitRenderer == null)
			{
				_portraitRenderer = portraitSprite.GetComponent<Renderer>();
			}
			return _portraitRenderer;
		}
	}

	private void Awake()
	{
		if (boxCollider2D == null)
		{
			boxCollider2D = GetComponent<BoxCollider2D>();
		}
		if (TitleScreenController.instance != null)
		{
			TitleScreenController.instance.LanguageChanged += HandleUpdated;
		}
	}

	private void OnDestroy()
	{
		if (_character != null)
		{
			_character.Updated -= HandleUpdated;
		}
		if (TitleScreenController.instance != null)
		{
			TitleScreenController.instance.LanguageChanged -= HandleUpdated;
		}
		_character = null;
	}

	public void Init(Character character)
	{
		if (_character == character)
		{
			return;
		}
		if (_character != null)
		{
			_character.Updated -= HandleUpdated;
		}
		_character = character;
		if (character == null)
		{
			if (boxCollider2D != null)
			{
				boxCollider2D.enabled = false;
			}
			portraitSprite.gameObject.SetActive(false);
			levelText.gameObject.SetActive(false);
			xpBackingSprite.gameObject.SetActive(false);
			xpFillSprite.gameObject.SetActive(false);
			return;
		}
		if (boxCollider2D != null)
		{
			boxCollider2D.enabled = true;
		}
		portraitSprite.gameObject.SetActive(true);
		levelText.gameObject.SetActive(true);
		xpBackingSprite.gameObject.SetActive(true);
		xpFillSprite.gameObject.SetActive(true);
		_character.Updated += HandleUpdated;
		HandleUpdated();
	}

	private void HandleUpdated()
	{
		if (_character == null)
		{
			return;
		}
		portraitSprite.SetSprite(_character.characterDefinition.portraitSpriedId);
		levelText.text = Language.Get("LVL", "MENUS,GUI") + " " + _character.level;
		levelText.color = ((_character.level < _character.levelTable.maxLevel) ? Color.white : TTGColors.MAX_LEVEL_TEXT_COLOR);
		xpFillSprite.width = (_character.isMaxLevel ? xpFillMaxWidth : (xpFillMaxWidth * _character.currentLevelProgress));
		if (!_showHealth)
		{
			healthText.gameObject.SetActive(false);
			if (deathXSprite != null)
			{
				deathXSprite.gameObject.SetActive(false);
			}
		}
		else if (!_character.isDead)
		{
			healthText.gameObject.SetActive(true);
			if (deathXSprite != null)
			{
				deathXSprite.gameObject.SetActive(false);
			}
			healthText.text = _character.hitPoints.ToString();
			Color color = healthText.color;
			color = ((!(_character.hitPointsRatio >= 1f)) ? Color.Lerp(Color.red, Color.yellow, _character.hitPointsRatio) : Color.green);
			healthText.color = color;
		}
		else
		{
			if (deathXSprite != null)
			{
				deathXSprite.gameObject.SetActive(true);
			}
			healthText.gameObject.SetActive(false);
		}
	}
}
