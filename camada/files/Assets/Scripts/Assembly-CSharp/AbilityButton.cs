using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using DG.Tweening;
using UnityEngine;

[SelectionBase]
public class AbilityButton : MonoBehaviour, IPoolable
{
	[StructLayout((LayoutKind)0, Size = 64)]
	public struct ColorSet
	{
		public Color activated;

		public Color deactivated;

		public Color disabled;

		public Color buffFire;

		public ColorSet(Color activated, Color deactivated, Color disabled)
		{
			this.activated = activated;
			this.deactivated = deactivated;
			this.disabled = disabled;
			buffFire = Color.white;
		}

		public ColorSet(Color color)
		{
			activated = color;
			deactivated = color;
			disabled = color;
			buffFire = Color.white;
		}
	}

	private static Color normalDamage = Color.white;

	private static Color bonusDamage = new Color(0.2f, 0.9372549f, 0.88235295f, 1f);

	private static Color reducedDamage = new Color(1f, 0.2509804f, 0.2509804f, 1f);

	private Action<AbilityButton> Pressed__BackingField;

	private Action<AbilityButton> LongPressed__BackingField;

	private Action<AbilityData> AbilityChanged__BackingField;

	public ActionMeter actionMeter;

	public tk2dSprite tickSprite;

	public tk2dSprite tickLightSprite;

	public tk2dSprite backingSprite;

	public tk2dSprite iconSprite;

	public tk2dUIItem uiItem;

	public Transform buttonContainer;

	public Transform chargesContainer;

	public Transform buffFire;

	public tk2dSprite buffFireSprite;

	public Animator buffFireAnimator;

	public Transform debuffArrows;

	public AbilityButtonNumber abilityButtonNumber;

	public BoxCollider2D boxCollider2D;

	public Color activatedColor = Color.white;

	public Color deactivatedColor = new Color(0.5137255f, 0.5137255f, 0.5137255f, 1f);

	public Vector3 deactivatedScale = new Vector3(0.75f, 0.75f, 1f);

	public Vector3 activatedScale = new Vector3(1f, 1f, 1f);

	public bool playActivateSound = true;

	public tk2dUITweenItem tweenItem;

	private bool isDown;

	private bool isLongPress;

	private float downTimer;

	private Sequence activationSequence;

	private Sequence redFlashSequence;

	private List<tk2dSprite> chargeSprites = new List<tk2dSprite>();

	private Character _character;

	private AbilityData _abilityData;

	private bool _canActivate = true;

	[SerializeField]
	[HideInInspector]
	private bool _showDamageNumber = true;

	[SerializeField]
	[HideInInspector]
	private bool _isFlipped;

	public Character character
	{
		get
		{
			return _character;
		}
	}

	public AbilityData abilityData
	{
		get
		{
			return _abilityData;
		}
		set
		{
			Init(_character, value);
		}
	}

	public bool isActivated { get; set; }

	public int position { get; set; }

	public ColorSet colorSet { get; set; }

	public bool isShinyAbility
	{
		get
		{
			return _character != null && _abilityData != null && _character.IsAbilityShiny(_abilityData);
		}
	}

	public bool canActivate
	{
		get
		{
			return _canActivate;
		}
		set
		{
			if (_canActivate != value)
			{
				_canActivate = value;
				HandleActionMeterUpdated(actionMeter.progress);
			}
		}
	}

	public bool showDamageNumber
	{
		get
		{
			return _showDamageNumber;
		}
		set
		{
			if (_showDamageNumber != value)
			{
				_showDamageNumber = value;
			}
		}
	}

	public bool isFlipped
	{
		get
		{
			return _isFlipped;
		}
		set
		{
			if (_isFlipped != value)
			{
				_isFlipped = value;
				UpdateFlipped();
			}
		}
	}

	public event Action<AbilityButton> Pressed
	{
		add
		{
			Pressed__BackingField = (Action<AbilityButton>)Delegate.Combine(Pressed__BackingField, value);
		}
		remove
		{
			Pressed__BackingField = (Action<AbilityButton>)Delegate.Remove(Pressed__BackingField, value);
		}
	}

	public event Action<AbilityButton> LongPressed
	{
		add
		{
			LongPressed__BackingField = (Action<AbilityButton>)Delegate.Combine(LongPressed__BackingField, value);
		}
		remove
		{
			LongPressed__BackingField = (Action<AbilityButton>)Delegate.Remove(LongPressed__BackingField, value);
		}
	}

	public event Action<AbilityData> AbilityChanged
	{
		add
		{
			AbilityChanged__BackingField = (Action<AbilityData>)Delegate.Combine(AbilityChanged__BackingField, value);
		}
		remove
		{
			AbilityChanged__BackingField = (Action<AbilityData>)Delegate.Remove(AbilityChanged__BackingField, value);
		}
	}

	private void Awake()
	{
		if (actionMeter == null)
		{
			actionMeter = GetComponentInParent<ActionMeter>();
		}
		if (buffFireSprite == null)
		{
			buffFireSprite = buffFireAnimator.GetComponent<tk2dSprite>();
		}
		ResetColorSet();
		activatedScale.z = 1f;
		deactivatedScale.z = 1f;
		buttonContainer.localScale = deactivatedScale;
		backingSprite.color = colorSet.deactivated;
		iconSprite.color = colorSet.deactivated;
		tickLightSprite.gameObject.SetActive(false);
	}

	private void OnEnable()
	{
		uiItem.OnDown += HandleOnDown;
		uiItem.OnRelease += HandleOnRelease;
		actionMeter.Updated += HandleActionMeterUpdated;
		actionMeter.Paused += HandleActionMeterPaused;
		actionMeter.Resumed += HandleActionMeterResumed;
		actionMeter.AbilityChargeUpdated += HandleAbilityChargeUpdated;
		if (!actionMeter.isPaused)
		{
			HandleActionMeterResumed();
		}
		else
		{
			HandleActionMeterPaused();
		}
	}

	private void OnDisable()
	{
		uiItem.OnDown -= HandleOnDown;
		uiItem.OnRelease -= HandleOnRelease;
		actionMeter.Updated -= HandleActionMeterUpdated;
		actionMeter.Paused -= HandleActionMeterPaused;
		actionMeter.Resumed -= HandleActionMeterResumed;
		actionMeter.AbilityChargeUpdated -= HandleAbilityChargeUpdated;
	}

	private void Update()
	{
		if (!isLongPress && isDown)
		{
			downTimer += Time.unscaledDeltaTime;
			if (downTimer >= 0.5f)
			{
				isLongPress = true;
				OnLongPressed();
			}
		}
	}

	private void OnDestroy()
	{
		if (_character != null)
		{
			_character.Updated -= HandleCharacterUpdated;
		}
		if (actionMeter != null)
		{
			actionMeter.Updated -= HandleActionMeterUpdated;
			actionMeter.Paused -= HandleActionMeterPaused;
			actionMeter.Resumed -= HandleActionMeterResumed;
			actionMeter.AbilityChargeUpdated -= HandleAbilityChargeUpdated;
		}
	}

	public void SetStandardSprites()
	{
		if (!(_abilityData == null))
		{
			int numChargesRequired = _abilityData.numChargesRequired;
			tickSprite.SetSprite("TTG_battlebar_bar_tic");
			backingSprite.SetSprite((numChargesRequired < 1) ? "TTG_battlebar_abilityicon_backing" : "TTG_battlebar_abilityicon_backing_tripple");
		}
	}

	public void ResetSprites()
	{
		if (_abilityData == null)
		{
			return;
		}
		bool shiny = isShinyAbility;
		if (_abilityData.castTime <= 0f)
		{
			if (_abilityData.numChargesRequired < 1)
			{
				tickSprite.SetSprite("TTG_battlebar_bar_tic" + (shiny ? "_gold" : string.Empty));
				backingSprite.SetSprite("TTG_battlebar_abilityicon_backing" + (shiny ? "_gold" : string.Empty));
			}
			else
			{
				tickSprite.SetSprite("TTG_battlebar_bar_tic" + (shiny ? "_gold" : string.Empty));
				backingSprite.SetSprite("TTG_battlebar_abilityicon_backing_tripple" + (shiny ? "_gold" : string.Empty));
			}
		}
		else
		{
			tickSprite.SetSprite("TTG_battlebar_bar_tic_" + (shiny ? "purplegold" : "cast"));
			backingSprite.SetSprite("TTG_battlebar_abilityicon_backing_" + (shiny ? "goldcast" : "cast"));
		}
	}

	public void Init(Character character, AbilityData abilityData)
	{
		if (_character == character && abilityData == _abilityData)
		{
			return;
		}
		for (int i = 0; i < chargeSprites.Count; i++)
		{
			chargeSprites[i].gameObject.SetLayerRecursively(LayerMask.NameToLayer("Default"));
			ObjectPool.PoolObject(chargeSprites[i].gameObject, false);
		}
		chargeSprites.Clear();
		if (_character != null)
		{
			_character.Updated -= HandleCharacterUpdated;
		}
		_character = character;
		_abilityData = abilityData;
		if (character != null)
		{
			if (abilityData != null)
			{
				iconSprite.SetSprite(_abilityData.iconSprite);
				ResetSprites();
				if (abilityData.numChargesRequired > 0)
				{
					Vector3 localPosition = Vector3.zero;
					float angle = (float)(abilityData.numChargesRequired - 1) * 30f * 0.5f + (_isFlipped ? (-90f) : 90f);
					for (int j = 0; j < abilityData.numChargesRequired; j++)
					{
						tk2dSprite sprite = ObjectPool.GetObjectFromResource<tk2dSprite>("Prefabs/Sprites/GUISprite", default(Vector3), true);
						sprite.SetSprite("TTG_battlebar_abilityicon_backing_tripple_light");
						sprite.gameObject.SetLayerRecursively(LayerMask.NameToLayer("UI"));
						sprite.transform.parent = chargesContainer;
						sprite.transform.localScale = new Vector3(1f, 1f, 1f);
						localPosition.x = Mathf.Cos(angle * 0.017453292f) * 31f;
						localPosition.y = Mathf.Sin(angle * 0.017453292f) * 31f;
						sprite.transform.localPosition = localPosition;
						chargeSprites.Add(sprite);
						angle -= 30f;
					}
				}
			}
			if (_character != null)
			{
				_character.Updated += HandleCharacterUpdated;
				HandleCharacterUpdated();
			}
		}
		OnAbilityChanged(_abilityData);
	}

	public void ResetColorSet()
	{
		colorSet = new ColorSet(activatedColor, deactivatedColor, actionMeter.disabledColor);
	}

	public void FlashRed()
	{
		if (redFlashSequence != null)
		{
			redFlashSequence.Kill(true);
		}
		redFlashSequence = DOTween.Sequence().OnComplete(delegate
		{
			redFlashSequence = null;
		});
		redFlashSequence.Insert(0f, DOTween.To(() => backingSprite.color, delegate(Color x)
		{
			backingSprite.color = x;
		}, Color.red, 0.15f).SetEase(Ease.Linear).SetLoops(4, LoopType.Yoyo));
		redFlashSequence.Insert(0f, DOTween.To(() => iconSprite.color, delegate(Color x)
		{
			iconSprite.color = x;
		}, Color.red, 0.15f).SetEase(Ease.Linear).SetLoops(4, LoopType.Yoyo));
		redFlashSequence.Play();
	}

	private void HandleCharacterUpdated()
	{
		if (base.gameObject == null || !base.gameObject.activeSelf || _character == null || _abilityData == null)
		{
			return;
		}
		if (_abilityData.type == AbilityType.Attack || _abilityData.type == AbilityType.Heal || (_abilityData.type == AbilityType.StatusEffect && (_abilityData.statusEffect == StatusEffectName.AttackDrone || _abilityData.statusEffect == StatusEffectName.Poison)))
		{
			abilityButtonNumber.Init(_abilityData, _character, BattleController.instance, (float)position);
			abilityButtonNumber.gameObject.SetActive(_showDamageNumber && (_abilityData.type == AbilityType.Attack || _abilityData.type == AbilityType.Heal));
			if (abilityButtonNumber.isBonus)
			{
				if (!buffFire.gameObject.activeSelf)
				{
					buffFire.gameObject.SetActive(true);
				}
				else
				{
					buffFireAnimator.Play("intro");
				}
				debuffArrows.gameObject.SetActive(false);
			}
			else if (abilityButtonNumber.isReduced)
			{
				debuffArrows.gameObject.SetActive(true);
				buffFire.gameObject.SetActive(false);
			}
			else
			{
				buffFire.gameObject.SetActive(false);
				debuffArrows.gameObject.SetActive(false);
			}
		}
		else
		{
			abilityButtonNumber.gameObject.SetActive(false);
			buffFire.gameObject.SetActive(false);
			debuffArrows.gameObject.SetActive(false);
		}
		if (_abilityData.numChargesRequired >= 1)
		{
			HandleAbilityChargeUpdated(_character, _abilityData, actionMeter.GetAbilityChargeCount(_character, _abilityData));
		}
	}

	public void Press()
	{
		OnPressed();
	}

	public void ForceUpdate()
	{
		HandleCharacterUpdated();
	}

	private void HandleActionMeterUpdated(float percent)
	{
		if (!base.gameObject.activeSelf)
		{
			return;
		}
		if (!isActivated)
		{
			if (_canActivate && !(percent * 100f < (float)position))
			{
				Activate();
			}
		}
		else if (percent * 100f < (float)position || !_canActivate)
		{
			Deactivate();
		}
	}

	private void HandleActionMeterPaused()
	{
		if (activationSequence != null)
		{
			activationSequence.Kill(true);
			activationSequence = null;
		}
		if (redFlashSequence != null)
		{
			redFlashSequence.Kill(true);
			redFlashSequence = null;
		}
		tickSprite.color = colorSet.disabled;
		tickLightSprite.color = colorSet.disabled;
		backingSprite.color = colorSet.disabled;
		iconSprite.color = colorSet.disabled;
	}

	private void HandleActionMeterResumed()
	{
		if (activationSequence != null)
		{
			activationSequence.Kill(true);
			activationSequence = null;
		}
		if (redFlashSequence != null)
		{
			redFlashSequence.Kill(true);
			redFlashSequence = null;
		}
		tickSprite.color = colorSet.activated;
		tickLightSprite.color = Color.white;
		backingSprite.color = isActivated ? colorSet.activated : colorSet.deactivated;
		iconSprite.color = isActivated ? colorSet.activated : colorSet.deactivated;
	}

	private void HandleAbilityChargeUpdated(Character character, AbilityData abilityData, int charges)
	{
		if (abilityData == _abilityData)
		{
			for (int i = 0; i < chargeSprites.Count; i++)
			{
				chargeSprites[i].gameObject.SetActive(i < charges);
			}
		}
	}

	private void Activate()
	{
		if (isActivated)
		{
			return;
		}
		if (redFlashSequence != null)
		{
			redFlashSequence.Kill(true);
			redFlashSequence = null;
		}
		if (activationSequence != null)
		{
			activationSequence.Kill(true);
		}
		activationSequence = DOTween.Sequence().OnComplete(delegate
		{
			activationSequence = null;
		});
		activationSequence.Insert(0f, buttonContainer.DOScale(activatedScale, 0.25f).SetEase(Ease.OutBack));
		activationSequence.Insert(0f, DOTween.To(() => backingSprite.color, delegate(Color x)
		{
			backingSprite.color = x;
		}, actionMeter.isPaused ? colorSet.disabled : colorSet.activated, 0.25f).SetEase(Ease.OutBack));
		activationSequence.Insert(0f, DOTween.To(() => iconSprite.color, delegate(Color x)
		{
			iconSprite.color = x;
		}, actionMeter.isPaused ? colorSet.disabled : colorSet.activated, 0.25f).SetEase(Ease.OutBack));
		activationSequence.Insert(0f, DOTween.To(() => tickSprite.color, delegate(Color x)
		{
			tickSprite.color = x;
		}, actionMeter.isPaused ? colorSet.disabled : colorSet.activated, 0.25f).SetEase(Ease.OutBack));
		activationSequence.Play();
		tickLightSprite.gameObject.SetActive(true);
		if (playActivateSound)
		{
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_batte_abilityavailable", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
		isActivated = true;
	}

	private void Deactivate()
	{
		if (!isActivated)
		{
			return;
		}
		if (redFlashSequence != null)
		{
			redFlashSequence.Kill(true);
			redFlashSequence = null;
		}
		if (activationSequence != null)
		{
			activationSequence.Kill(true);
		}
		activationSequence = DOTween.Sequence().OnComplete(delegate
		{
			activationSequence = null;
		});
		activationSequence.Insert(0f, buttonContainer.DOScale(deactivatedScale, 0.25f).SetEase(Ease.OutBack));
		activationSequence.Insert(0f, DOTween.To(() => backingSprite.color, delegate(Color x)
		{
			backingSprite.color = x;
		}, actionMeter.isPaused ? colorSet.disabled : colorSet.deactivated, 0.25f));
		activationSequence.Insert(0f, DOTween.To(() => iconSprite.color, delegate(Color x)
		{
			iconSprite.color = x;
		}, actionMeter.isPaused ? colorSet.disabled : colorSet.deactivated, 0.25f));
		activationSequence.Insert(0f, DOTween.To(() => tickSprite.color, delegate(Color x)
		{
			tickSprite.color = x;
		}, actionMeter.isPaused ? colorSet.disabled : colorSet.deactivated, 0.25f));
		activationSequence.Play();
		tickLightSprite.gameObject.SetActive(false);
		isActivated = false;
	}

	private void UpdateFlipped()
	{
		Vector3 localPosition = buttonContainer.localPosition;
		if (!_isFlipped)
		{
			buttonContainer.localPosition = new Vector3(localPosition.x, 11f, localPosition.z);
			Vector3 itemPosition = uiItem.transform.localPosition;
			uiItem.transform.localPosition = new Vector3(itemPosition.x, 30f, itemPosition.z);
			iconSprite.FlipX = false;
			backingSprite.FlipY = false;
		}
		else
		{
			localPosition.y = -11f;
			buttonContainer.localPosition = localPosition;
			Vector3 itemPosition2 = uiItem.transform.localPosition;
			uiItem.transform.localPosition = new Vector3(itemPosition2.x, -30f, itemPosition2.z);
			iconSprite.FlipX = true;
			backingSprite.FlipY = true;
		}
		chargesContainer.localPosition = new Vector3(0f, 0f, -1f);
	}

	private void HandleOnDown()
	{
		isDown = true;
		downTimer = 0f;
	}

	private void HandleOnRelease()
	{
		isDown = false;
		if (!isLongPress)
		{
			OnPressed();
		}
		isLongPress = false;
	}

	protected void OnPressed()
	{
		if (Pressed__BackingField != null)
		{
			Pressed__BackingField(this);
		}
	}

	protected void OnLongPressed()
	{
		if (LongPressed__BackingField != null)
		{
			LongPressed__BackingField(this);
		}
	}

	protected void OnAbilityChanged(AbilityData ability)
	{
		if (AbilityChanged__BackingField != null)
		{
			AbilityChanged__BackingField(ability);
		}
	}

	public void ResetObject()
	{
	}
}
