using TMPro;
using UnityEngine;

public class Portrait : MonoBehaviour
{
	public static Vector3 bottomLeft = new Vector3(-28f, -31f, 0f);

	public static Vector3 topRight = new Vector3(31f, 29f, 0f);

	private static string thumbsUpSpriteName = "menu_characterview_classdescription_thumbsup";

	private static string thumbsDownSpriteName = "menu_characterview_classdescription_thumbsdown";

	public Transform contentHolder;

	public tk2dSprite portraitSprite;

	public TextMeshPro healthText;

	public tk2dSprite classBonusSprite;

	public tk2dSprite lockSprite;

	public tk2dUIItem uiItem;

	public Collider2D uiItemCollider;

	public Animation shakeAnimation;

	private PortraitSwitcher portraitSwitcher;

	private float _alpha = 1f;

	private Character _character;

	private Color _portraitColor = Color.white;

	public float alpha
	{
		get
		{
			return _alpha;
		}
		set
		{
			if (_alpha == value)
			{
				return;
			}
			_alpha = Mathf.Clamp01(value);
			Color color = portraitSprite.color;
			portraitSprite.color = new Color(color.r, color.g, color.b, _alpha);
			color = healthText.color;
			healthText.color = new Color(color.r, color.g, color.b, _alpha);
			color = lockSprite.color;
			lockSprite.color = new Color(color.r, color.g, color.b, _alpha);
			color = classBonusSprite.color;
			classBonusSprite.color = new Color(color.r, color.g, color.b, _alpha);
			if (_alpha == 0f)
			{
				if (base.gameObject.activeSelf)
				{
					base.gameObject.SetActive(false);
					contentHolder.localScale = Vector3.one;
				}
			}
			else if (0f < _alpha && !base.gameObject.activeSelf)
			{
				base.gameObject.SetActive(true);
			}
		}
	}

	public Vector3 unboundedPosition { get; set; }

	public Vector3 BottomLeft
	{
		get
		{
			return base.transform.parent.InverseTransformPoint(base.transform.TransformPoint(bottomLeft));
		}
	}

	public Vector3 TopRight
	{
		get
		{
			return base.transform.parent.InverseTransformPoint(base.transform.TransformPoint(topRight));
		}
	}

	public Character character
	{
		get
		{
			return _character;
		}
	}

	public Color portraitColor
	{
		get
		{
			return _portraitColor;
		}
		set
		{
			_portraitColor = value;
			HandleUpdated();
		}
	}

	private void Awake()
	{
		if (shakeAnimation == null)
		{
			shakeAnimation = GetComponent<Animation>();
		}
		if (uiItem == null)
		{
			uiItem = GetComponent<tk2dUIItem>();
		}
		if (uiItemCollider == null)
		{
			uiItemCollider = GetComponent<Collider2D>();
		}
		portraitSwitcher = GetComponentInParent<PortraitSwitcher>();
		// Port-only: the exported Lock badge points at MenuGUI sprite 70 (menu_button_library, a 166x81 purple
		// button) that covers the portrait's corner; use the lock icon from the portrait's own GUI collection.
		if (lockSprite != null && portraitSprite != null && portraitSprite.Collection != null && portraitSprite.Collection.GetSpriteIdByName("TTG_battlebar_abilityicon_lock", -1) != -1)
		{
			lockSprite.SetSprite(portraitSprite.Collection, "TTG_battlebar_abilityicon_lock");
		}
	}

	private void OnEnable()
	{
		portraitSwitcher.CharacterChanged += HandleCharacterChanged;
		Character selectedCharacter = portraitSwitcher.selectedCharacter;
		if (_character != null && _character.characterDefinition.characterName == "Shadow Fig")
		{
			healthText.gameObject.SetActive(_character == selectedCharacter);
		}
	}

	private void OnDisable()
	{
		portraitSwitcher.CharacterChanged -= HandleCharacterChanged;
	}

	private void OnDestroy()
	{
		if (_character != null)
		{
			_character.Updated -= HandleUpdated;
			_character.Hurt -= HandleHurt;
			_character.Transformed -= HandleTransformed;
		}
		if (portraitSwitcher != null)
		{
			portraitSwitcher.CharacterChanged -= HandleCharacterChanged;
		}
	}

	public void Init(Character character)
	{
		if (_character != null && _character != character)
		{
			_character.Updated -= HandleUpdated;
			_character.Hurt -= HandleHurt;
			_character.Transformed -= HandleTransformed;
		}
		_character = character;
		if (character == null)
		{
			return;
		}
		portraitSprite.SetSprite(character.portraitSprite);
		character.Updated += HandleUpdated;
		character.Hurt += HandleHurt;
		character.Transformed += HandleTransformed;
		HandleUpdated();
	}

	public void RefreshClassBonusIcon(CharacterClass opposingClass)
	{
		CharacterClass characterClass = _character.characterClass;
		if (AbilityScript.classStrengths.ContainsKey(characterClass) && AbilityScript.classStrengths[characterClass] == opposingClass)
		{
			classBonusSprite.SetSprite(thumbsUpSpriteName);
			classBonusSprite.gameObject.SetActive(true);
		}
		else if (AbilityScript.classWeaknesses.ContainsKey(characterClass) && AbilityScript.classWeaknesses[characterClass] == opposingClass)
		{
			classBonusSprite.SetSprite(thumbsDownSpriteName);
			classBonusSprite.gameObject.SetActive(true);
		}
		else
		{
			classBonusSprite.gameObject.SetActive(false);
		}
	}

	private void HandleHurt()
	{
		shakeAnimation.Stop();
		shakeAnimation.Play(PlayMode.StopSameLayer);
	}

	// The binary inlines this body into Init and set_portraitColor as well.
	private void HandleUpdated()
	{
		healthText.text = _character.hitPoints.ToString();
		healthText.color = (1f <= _character.hitPointsRatio) ? Color.green : Color.Lerp(Color.red, Color.yellow, _character.hitPointsRatio);
		Color color = portraitSprite.color;
		float num = _character.isDead ? (_portraitColor.r * 0.65f) : _portraitColor.r;
		color.r = num;
		color.g = num;
		color.b = num;
		portraitSprite.color = color;
		lockSprite.gameObject.SetActive(_character.isKnockedOut);
		if (!ChallengeModeManager.isChallengeModeActive || ChallengeModeManager.modeDefinition == null || ChallengeModeManager.modeDefinition.challengeModeType != ChallengeModeType.FigFlipper || BattleController.instance == null)
		{
			return;
		}
		if (BattleController.instance.playerCharacter.character != _character && BattleController.instance.enemyCharacter.character != _character)
		{
			lockSprite.gameObject.SetActive(true);
		}
		else
		{
			lockSprite.gameObject.SetActive(_character.isKnockedOut);
		}
	}

	private void HandleCharacterChanged(Character character)
	{
		if (_character != null && _character.characterDefinition.characterName == "Shadow Fig")
		{
			healthText.gameObject.SetActive(_character == character);
		}
	}

	private void HandleTransformed()
	{
		portraitSprite.SetSprite(_character.portraitSprite);
	}
}
