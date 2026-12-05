using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using DG.Tweening;
using UnityEngine;

[SelectionBase]
public class ActionMeter : MonoBehaviour
{
	private static Dictionary<int, float> fillTimes;

	private static Dictionary<ActionMeterSize, float> meterSizes;

	private Action<float> Updated__BackingField;

	private Action<ActionMeter> CastStarted__BackingField;

	private Action<ActionMeter, AbilityButton> CastStartedAbility__BackingField;

	private Action<ActionMeter, Character, AbilityData> AbilityUsed__BackingField;

	private Action<ActionMeter, Character, AbilityData> AbilityFinished__BackingField;

	private Action<Character, AbilityData, int> AbilityChargeUpdated__BackingField;

	private Action Paused__BackingField;

	private Action Resumed__BackingField;

	private Action CharacterChanged__BackingField;

	private Action<StatusEffect> StatusEffectAdded__BackingField;

	private Action<StatusEffect> StatusEffectRemoved__BackingField;

	public ActionMeterColor color;

	public Transform barContainer;

	public Transform buttonContainer;

	public Transform barEnd;

	public tk2dSlicedSprite backSprite;

	public tk2dSlicedSpriteHelper fillSprite;

	public tk2dSlicedSpriteHelper fillCastSprite;

	public SpriteFlickerTk2d spriteFlicker;

	public List<AbilityButton> abilityButtons;

	public SimpleFaderTk2d blackFade;

	private Color _disabledColor = new Color(0.54901963f, 0.54901963f, 0.54901963f);

	private InterruptResult interruptResult;

	private Dictionary<Character, Dictionary<AbilityData, int>> abilityChargeCounts;

	private AbilityData lastAbilityUsed;

	private Character initialTarget;

	private bool _isCasting;

	private bool _isSetup;

	[SerializeField]
	private BattleCharacter _character;

	private List<StatusEffect> _statusEffects = new List<StatusEffect>();

	private float _fillSpeedModifier = 1f;

	private int _fillSpeedBonus;

	private float _stunDurationFactor = 1f;

	private float _maxScaleFactor = 1f;

	private bool _isEnabled = true;

	public Color disabledColor
	{
		get
		{
			return _disabledColor;
		}
	}

	public float maxWidth { get; private set; }

	public bool isCasting
	{
		get
		{
			return _isCasting;
		}
	}

	public bool isPaused { get; private set; }

	public BattleCharacter character
	{
		get
		{
			return _character;
		}
		set
		{
			if (_character != null)
			{
				_character.Transformed -= HandleTransformed;
			}
			_stunDurationFactor = 1f;
			_character = value;
			if (value != null)
			{
				_character.Transformed += HandleTransformed;
			}
			Init();
			OnCharacterChanged();
		}
	}

	public List<StatusEffect> statusEffects
	{
		get
		{
			return _statusEffects;
		}
	}

	public float fillSpeedModifier
	{
		get
		{
			return _fillSpeedModifier;
		}
		set
		{
			if (_fillSpeedModifier != value)
			{
				_fillSpeedModifier = Mathf.Clamp(value, 0.05f, 2f);
			}
		}
	}

	public int fillSpeedBonus
	{
		get
		{
			return _fillSpeedBonus;
		}
		set
		{
			if (_fillSpeedBonus != value)
			{
				_fillSpeedBonus = value;
			}
		}
	}

	public float stunDurationFactor
	{
		get
		{
			return _stunDurationFactor;
		}
		set
		{
			_stunDurationFactor = value;
		}
	}

	public float maxScaleFactor
	{
		get
		{
			return _maxScaleFactor;
		}
		set
		{
			if (_maxScaleFactor != value)
			{
				_maxScaleFactor = value;
				float max = maxWidth * _maxScaleFactor;
				if (max < fillSprite.width)
				{
					fillSprite.width = max;
					OnUpdated(fillSprite.width / maxWidth);
				}
			}
		}
	}

	public float progress
	{
		get
		{
			float value = fillSprite.width / maxWidth;
			if (value < 0f)
			{
				return 0f;
			}
			if (value > 1f)
			{
				return 1f;
			}
			return value;
		}
		set
		{
			fillSprite.width = maxWidth * value;
			float max = maxWidth * _maxScaleFactor;
			if (max <= fillSprite.width)
			{
				fillSprite.width = max;
			}
			OnUpdated(fillSprite.width / maxWidth);
		}
	}

	public bool isEnabled
	{
		get
		{
			return _isEnabled;
		}
		set
		{
			_isEnabled = value;
		}
	}

	public event Action<float> Updated
	{
		add
		{
			Updated__BackingField = (Action<float>)Delegate.Combine(Updated__BackingField, value);
		}
		remove
		{
			Updated__BackingField = (Action<float>)Delegate.Remove(Updated__BackingField, value);
		}
	}

	public event Action<ActionMeter> CastStarted
	{
		add
		{
			CastStarted__BackingField = (Action<ActionMeter>)Delegate.Combine(CastStarted__BackingField, value);
		}
		remove
		{
			CastStarted__BackingField = (Action<ActionMeter>)Delegate.Remove(CastStarted__BackingField, value);
		}
	}

	public event Action<ActionMeter, AbilityButton> CastStartedAbility
	{
		add
		{
			CastStartedAbility__BackingField = (Action<ActionMeter, AbilityButton>)Delegate.Combine(CastStartedAbility__BackingField, value);
		}
		remove
		{
			CastStartedAbility__BackingField = (Action<ActionMeter, AbilityButton>)Delegate.Remove(CastStartedAbility__BackingField, value);
		}
	}

	public event Action<ActionMeter, Character, AbilityData> AbilityUsed
	{
		add
		{
			AbilityUsed__BackingField = (Action<ActionMeter, Character, AbilityData>)Delegate.Combine(AbilityUsed__BackingField, value);
		}
		remove
		{
			AbilityUsed__BackingField = (Action<ActionMeter, Character, AbilityData>)Delegate.Remove(AbilityUsed__BackingField, value);
		}
	}

	public event Action<ActionMeter, Character, AbilityData> AbilityFinished
	{
		add
		{
			AbilityFinished__BackingField = (Action<ActionMeter, Character, AbilityData>)Delegate.Combine(AbilityFinished__BackingField, value);
		}
		remove
		{
			AbilityFinished__BackingField = (Action<ActionMeter, Character, AbilityData>)Delegate.Remove(AbilityFinished__BackingField, value);
		}
	}

	public event Action<Character, AbilityData, int> AbilityChargeUpdated
	{
		add
		{
			AbilityChargeUpdated__BackingField = (Action<Character, AbilityData, int>)Delegate.Combine(AbilityChargeUpdated__BackingField, value);
		}
		remove
		{
			AbilityChargeUpdated__BackingField = (Action<Character, AbilityData, int>)Delegate.Remove(AbilityChargeUpdated__BackingField, value);
		}
	}

	public event Action Paused
	{
		add
		{
			Paused__BackingField = (Action)Delegate.Combine(Paused__BackingField, value);
		}
		remove
		{
			Paused__BackingField = (Action)Delegate.Remove(Paused__BackingField, value);
		}
	}

	public event Action Resumed
	{
		add
		{
			Resumed__BackingField = (Action)Delegate.Combine(Resumed__BackingField, value);
		}
		remove
		{
			Resumed__BackingField = (Action)Delegate.Remove(Resumed__BackingField, value);
		}
	}

	public event Action CharacterChanged
	{
		add
		{
			CharacterChanged__BackingField = (Action)Delegate.Combine(CharacterChanged__BackingField, value);
		}
		remove
		{
			CharacterChanged__BackingField = (Action)Delegate.Remove(CharacterChanged__BackingField, value);
		}
	}

	public event Action<StatusEffect> StatusEffectAdded
	{
		add
		{
			StatusEffectAdded__BackingField = (Action<StatusEffect>)Delegate.Combine(StatusEffectAdded__BackingField, value);
		}
		remove
		{
			StatusEffectAdded__BackingField = (Action<StatusEffect>)Delegate.Remove(StatusEffectAdded__BackingField, value);
		}
	}

	public event Action<StatusEffect> StatusEffectRemoved
	{
		add
		{
			StatusEffectRemoved__BackingField = (Action<StatusEffect>)Delegate.Combine(StatusEffectRemoved__BackingField, value);
		}
		remove
		{
			StatusEffectRemoved__BackingField = (Action<StatusEffect>)Delegate.Remove(StatusEffectRemoved__BackingField, value);
		}
	}

	static ActionMeter()
	{
		fillTimes = new Dictionary<int, float>();
		fillTimes.Add(1, 16f);
		fillTimes.Add(2, 14.76f);
		fillTimes.Add(3, 13.54f);
		fillTimes.Add(4, 12.32f);
		fillTimes.Add(5, 11.1f);
		fillTimes.Add(6, 9.88f);
		fillTimes.Add(7, 8.66f);
		fillTimes.Add(8, 7.44f);
		fillTimes.Add(9, 6.22f);
		fillTimes.Add(10, 5f);
		fillTimes.Add(11, 3.78f);
		fillTimes.Add(12, 2.56f);
		fillTimes.Add(13, 1.34f);
		meterSizes = new Dictionary<ActionMeterSize, float>();
		meterSizes.Add(ActionMeterSize.Small, 226f);
		meterSizes.Add(ActionMeterSize.Medium, 226f);
		meterSizes.Add(ActionMeterSize.Large, 226f);
	}

	private void Start()
	{
		Setup();
	}

	private void OnEnable()
	{
		for (int i = 0; i < abilityButtons.Count; i++)
		{
			abilityButtons[i].Pressed += HandlePressed;
		}
	}

	private void OnDisable()
	{
		for (int i = 0; i < abilityButtons.Count; i++)
		{
			abilityButtons[i].Pressed -= HandlePressed;
		}
		if (initialTarget != null)
		{
			initialTarget.InterruptReceived -= HandleInterruptReceived;
			initialTarget = null;
		}
	}

	private void OnDestroy()
	{
		if (_character != null)
		{
			_character.Transformed -= HandleTransformed;
		}
	}

	private void Update()
	{
		if (isPaused || _isCasting || _character == null)
		{
			return;
		}
		if (maxWidth * _maxScaleFactor <= fillSprite.width)
		{
			return;
		}
		float widthPerSecond;
		if (GameManager.instance.gameSettings.actionMeterSizeEnabled)
		{
			widthPerSecond = 204f / ((float)_fillSpeedBonus * -1.22f + 10f);
		}
		else
		{
			widthPerSecond = maxWidth / fillTimes[_character.character.speed + _character.character.speedBonus + _fillSpeedBonus];
		}
		fillSprite.width = fillSprite.width + widthPerSecond * _fillSpeedModifier * Time.deltaTime;
		float max = maxWidth * _maxScaleFactor;
		if (max <= fillSprite.width)
		{
			fillSprite.width = max;
		}
		OnUpdated(fillSprite.width / maxWidth);
	}

	public void Pause()
	{
		if (!isPaused)
		{
			fillSprite.slicedSprite.color = _disabledColor;
			backSprite.color = _disabledColor;
			spriteFlicker.enabled = false;
			isPaused = true;
			if (Paused__BackingField != null)
			{
				Paused__BackingField();
			}
		}
	}

	public void Resume()
	{
		if (isPaused)
		{
			fillSprite.slicedSprite.color = Color.white;
			backSprite.color = Color.white;
			spriteFlicker.enabled = true;
			isPaused = false;
			if (Resumed__BackingField != null)
			{
				Resumed__BackingField();
			}
		}
	}

	public List<AbilityButton> GetActivatedAbilityButtons()
	{
		return abilityButtons.FindAll((AbilityButton obj) => obj.isActivated);
	}

	public void ForceUpdateButtons()
	{
		for (int i = 0; i < abilityButtons.Count; i++)
		{
			abilityButtons[i].ForceUpdate();
		}
	}

	public void AddStatusEffect(StatusEffect effect)
	{
		effect.Removed += HandleStatusEffectRemoved;
		_statusEffects.Add(effect);
		OnStatusEffectAdded(effect);
	}

	public void RemoveStatusEffect(Type type)
	{
		StatusEffect effect = _statusEffects.Find((StatusEffect obj) => obj.GetType() == type);
		if (effect != null)
		{
			effect.Remove();
			OnUpdated(fillSprite.width / maxWidth);
		}
	}

	public void RemoveStatusEffect<T>()
	{
		StatusEffect effect = _statusEffects.Find((StatusEffect obj) => obj is T);
		if (effect != null)
		{
			effect.Remove();
			OnUpdated(fillSprite.width / maxWidth);
		}
	}

	public void RemoveAllStatusEffectsByType(StatusEffectType type)
	{
		for (int i = _statusEffects.Count - 1; i >= 0; i--)
		{
			if (_statusEffects[i].type == type)
			{
				_statusEffects[i].Remove();
			}
		}
		OnUpdated(fillSprite.width / maxWidth);
	}

	public void RemoveAllStatusEffects()
	{
		for (int i = _statusEffects.Count - 1; i >= 0; i--)
		{
			_statusEffects[i].Remove();
		}
		OnUpdated(fillSprite.width / maxWidth);
	}

	public bool HasZoomedOutStatusEffect()
	{
		return _statusEffects.Find((StatusEffect obj) => obj.isZoomedOut) != null;
	}

	public StatusEffect GetStatusEffect(Type type)
	{
		return _statusEffects.Find((StatusEffect obj) => obj.GetType() == type);
	}

	public T GetStatusEffect<T>() where T : StatusEffect
	{
		return (T)_statusEffects.Find((StatusEffect obj) => obj is T);
	}

	public bool HasStatusEffect(StatusEffectType type)
	{
		return _statusEffects.Find((StatusEffect obj) => obj.type == type) != null;
	}

	public void EnableAllButtons(bool enable = true)
	{
		for (int i = 0; i < abilityButtons.Count; i++)
		{
			abilityButtons[i].boxCollider2D.enabled = enable;
		}
	}

	private void HandleStatusEffectRemoved(StatusEffect effect)
	{
		effect.Removed -= HandleStatusEffectRemoved;
		_statusEffects.Remove(effect);
		OnStatusEffectRemoved(effect);
	}

	private void Setup()
	{
		if (_isSetup)
		{
			return;
		}
		abilityChargeCounts = new Dictionary<Character, Dictionary<AbilityData, int>>();
		maxWidth = fillSprite.width;
		fillSprite.width = 0f;
		string fillName = (color == ActionMeterColor.Red) ? "TTG_battlebar_fill_red" : ((color == ActionMeterColor.Green) ? "TTG_battlebar_fill_green" : string.Empty);
		fillSprite.slicedSprite.SetSprite(fillName);
		if (fillCastSprite.gameObject.activeSelf)
		{
			fillCastSprite.gameObject.SetActive(false);
		}
		_isSetup = true;
		Init();
	}

	private void Init()
	{
		if (!_isSetup)
		{
			Setup();
			return;
		}
		string ticName = (color == ActionMeterColor.Red) ? "TTG_battlebar_bar_tic_red" : ((color == ActionMeterColor.Green) ? "TTG_battlebar_bar_tic_green" : string.Empty);
		if (_character == null)
		{
			for (int i = 0; i < abilityButtons.Count; i++)
			{
				abilityButtons[i].tickLightSprite.SetSprite(ticName);
				abilityButtons[i].gameObject.SetActive(false);
			}
			return;
		}
		if (GameManager.instance.gameSettings.actionMeterSizeEnabled)
		{
			float width = meterSizes[_character.character.actionMeterSize];
			backSprite.dimensions = new Vector2(width, backSprite.dimensions.y);
			maxWidth = width - 22f;
			fillSprite.width = Mathf.Min(fillSprite.width, maxWidth);
		}
		int count = abilityButtons.Count;
		for (int j = 0; j < count; j++)
		{
			AbilityButton button = abilityButtons[j];
			button.tickLightSprite.SetSprite(ticName);
			if (j < _character.character.abilities.Count)
			{
				button.position = _character.character.abilitySlots[j].position;
				Vector3 localPosition = button.transform.localPosition;
				button.transform.localPosition = new Vector3(maxWidth * (float)button.position * 0.01f, localPosition.y, (float)j * -10f);
				button.gameObject.SetActive(true);
				button.Init(_character.character, _character.character.abilities[j]);
				UnityEngine.Debug.Log(string.Format("{0} at position {1} has multiplier of {2}", button.abilityData.abilityName, button.position, _character.character.abilitySlots[j].positionMultiplier));
			}
			else
			{
				button.gameObject.SetActive(false);
				button.Init(null, null);
			}
		}
		abilityButtons.Sort(delegate(AbilityButton x, AbilityButton y)
		{
			if (x.gameObject.activeSelf && y.gameObject.activeSelf)
			{
				return x.position.CompareTo(y.position);
			}
			return x.gameObject.activeSelf ? (-1) : 1;
		});
		OnUpdated(fillSprite.width / maxWidth);
	}

	private void HandlePressed(AbilityButton button)
	{
		if (!_isEnabled || isPaused || _isCasting)
		{
			return;
		}
		if (button.isActivated)
		{
			int healthCost = button.abilityData.GetHealthCost(_character.character);
			if (healthCost > 0 && _character.character.hitPoints <= healthCost)
			{
				GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_battle_abilitynotready", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
				button.FlashRed();
				PortraitSwitcher portraits = (this == BattleController.instance.playerActionMeter) ? BattleController.instance.playerPortraits : BattleController.instance.enemyPortraits;
				portraits.selectedPortrait.healthText.transform.DOKill(true);
				portraits.selectedPortrait.healthText.transform.DOScale(new Vector3(1.7f, 1.7f, 1f), 0.15f).SetEase(Ease.OutSine).SetLoops(4, LoopType.Yoyo);
				return;
			}
			if (button.abilityData.numUses < 0 || BattleController.instance.GetAbilityUseCount(_character.character, button.abilityData) < button.abilityData.numUses)
			{
				if (_character == BattleController.instance.playerCharacter)
				{
					GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_gui_button_press", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
				}
				StartCoroutine(PlayAbility(button));
				return;
			}
		}
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_battle_abilitynotready", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		button.FlashRed();
	}

	[DebuggerHidden]
	private IEnumerator PlayAbility(AbilityButton button)
	{
		AbilityData ability = button.abilityData;
		bool isShiny = _character.character.IsAbilityShiny(ability);
		bool portInstant = false; // PORTDEBUG-TEMP (10.0k): same Random call as the original condition, logged
		if (ability.castTime > 0f && isShiny && ability.shinyEffect.effectType == AbilityShinyEffectType.InstantCast) { float portRoll = UnityEngine.Random.value; portInstant = portRoll <= (System.Environment.GetEnvironmentVariable("PORT_SHINY_P1") != null ? 1f : ability.shinyEffect.probability); UnityEngine.Debug.Log("[PortShinyFx] InstantCast " + ability.abilityNameKey + " p=" + ability.shinyEffect.probability + " roll=" + portRoll + " fired=" + portInstant); } // PORTDEBUG-TEMP
		if (isShiny) UnityEngine.Debug.Log("[PortShinyFx] use " + _character.character.characterDefinition.characterName + " " + ability.abilityNameKey + " type=" + ability.shinyEffect.effectType + " trigger=" + ability.shinyEffect.triggerType + " p=" + ability.shinyEffect.probability); // PORTDEBUG-TEMP
		if (ability.castTime > 0f && !portInstant) // PORTDEBUG-TEMP: was (!isShiny || effectType != InstantCast || Random.value > probability)
		{
			_isCasting = true;
			interruptResult = null;
			OnCastStarted(button);
			if (!string.IsNullOrEmpty(ability.castSoundPath))
			{
				GFAudioManager.instance.PlayClipFromResources(ability.castSoundPath, GFAudioManager.SFX_GROUP, string.Empty, 1f, ability.castSoundDelay, false, false);
			}
			if (ability.castVOSoundPaths.Count > 0 && UnityEngine.Random.value < ability.castVOSoundProbability)
			{
				int index = UnityEngine.Random.Range(0, ability.castVOSoundPaths.Count);
				GFAudioManager.instance.PlayClipFromResources(ability.castVOSoundPaths[index], GFAudioManager.VOICEOVER_GROUP, string.Empty, 1f, ability.castVOSoundDelays[index], false, false);
			}
			float maxCastWidth = maxWidth * (float)button.position * 0.01f;
			float widthPerSecond = maxCastWidth / ability.castTime;
			fillCastSprite.width = 0f;
			fillCastSprite.gameObject.SetActive(true);
			initialTarget = _character.character;
			if (isShiny && ability.shinyEffect.effectType == AbilityShinyEffectType.IgnoreInterrupt) UnityEngine.Debug.Log("[PortShinyFx] IgnoreInterrupt " + ability.abilityNameKey); // PORTDEBUG-TEMP
			if (!isShiny || ability.shinyEffect.effectType != AbilityShinyEffectType.IgnoreInterrupt)
			{
				initialTarget.InterruptReceived += HandleInterruptReceived;
			}
			_character.Play(ability.animName + " cast intro", 0f);
			while (_isCasting)
			{
				yield return null;
				if (interruptResult != null && interruptResult.isInterrupted)
				{
					_isCasting = false;
					fillCastSprite.gameObject.SetActive(false);
					break;
				}
				if (!isPaused)
				{
					if (_character.animator.IsName("idle"))
					{
						_character.Play(ability.animName + " cast intro", 0f);
					}
					fillCastSprite.width = fillCastSprite.width + widthPerSecond * Time.deltaTime * _character.character.castTimeModifier;
					if (maxCastWidth <= fillCastSprite.width)
					{
						fillCastSprite.width = maxCastWidth;
						fillCastSprite.gameObject.SetActive(false);
						_isCasting = false;
					}
				}
			}
			initialTarget.InterruptReceived -= HandleInterruptReceived;
			if (_character.character != initialTarget)
			{
				yield break;
			}
			if (interruptResult != null && interruptResult.isInterrupted)
			{
				if (!interruptResult.isCausedByDamage)
				{
					_character.Play("idle", 0f);
				}
				tk2dSlicedSpriteHelper barChunk2 = UnityEngine.Object.Instantiate(fillSprite);
				barChunk2.transform.parent = fillSprite.transform.parent;
				barChunk2.transform.localPosition = fillSprite.transform.localPosition;
				barChunk2.transform.localRotation = fillSprite.transform.localRotation;
				barChunk2.transform.localScale = fillSprite.transform.localScale;
				barChunk2.width = maxWidth * (float)button.position * 0.01f;
				fillSprite.width = Mathf.Max(0f, fillSprite.width - barChunk2.width);
				OnUpdated(fillSprite.width / maxWidth);
				Vector3 newPosition2 = fillSprite.transform.localPosition;
				newPosition2.x = barChunk2.width;
				fillSprite.transform.localPosition = newPosition2;
				Sequence seq = DOTween.Sequence();
				seq.Append(DOTween.ToAlpha(() => barChunk2.slicedSprite.color, delegate(Color x)
				{
					barChunk2.slicedSprite.color = x;
				}, 0f, 0.25f));
				seq.AppendInterval(0.25f);
				seq.Append(fillSprite.transform.DOLocalMoveX(0f, 0.5f, false).SetEase(Ease.OutBounce));
				seq.Play();
				yield return seq.WaitForCompletion();
				UnityEngine.Object.Destroy(barChunk2.gameObject);
				yield break;
			}
		}
		OnAbilityUsed(ability);
		if (isShiny && ability.shinyEffect.effectType == AbilityShinyEffectType.NoBarCost) UnityEngine.Debug.Log("[PortShinyFx] NoBarCost " + ability.abilityNameKey); // PORTDEBUG-TEMP
		if (!isShiny || ability.shinyEffect.effectType != AbilityShinyEffectType.NoBarCost)
		{
			tk2dSlicedSpriteHelper barChunk = UnityEngine.Object.Instantiate(fillSprite);
			barChunk.transform.parent = fillSprite.transform.parent;
			barChunk.transform.localPosition = fillSprite.transform.localPosition;
			barChunk.transform.localRotation = fillSprite.transform.localRotation;
			barChunk.transform.localScale = fillSprite.transform.localScale;
			barChunk.width = maxWidth * (float)button.position * 0.01f;
			fillSprite.width = fillSprite.width - barChunk.width;
			OnUpdated(fillSprite.width / maxWidth);
			Vector3 newPosition = fillSprite.transform.localPosition;
			newPosition.x = barChunk.width;
			fillSprite.transform.localPosition = newPosition;
			tk2dTintAdapter chunkTint = barChunk.GetComponent<tk2dTintAdapter>();
			Sequence sequence = DOTween.Sequence();
			sequence.Append(DOTween.To(() => chunkTint.tintColor, delegate(Color x)
			{
				chunkTint.tintColor = x;
			}, Color.white, 0.033333335f).SetLoops(6, LoopType.Yoyo));
			sequence.Append(DOTween.ToAlpha(() => barChunk.slicedSprite.color, delegate(Color x)
			{
				barChunk.slicedSprite.color = x;
			}, 0f, 0.25f));
			sequence.AppendInterval(0.25f);
			sequence.Append(fillSprite.transform.DOLocalMoveX(0f, 0.5f, false).SetEase(Ease.OutBounce));
			sequence.Play();
			yield return new WaitForSeconds(0.5f);
			UnityEngine.Object.Destroy(barChunk.gameObject);
		}
		BattleCharacter target = null;
		List<Character> targetParty;
		if (ability.targetCount == TargetCount.Self || ability.targetType == TargetType.Friendly)
		{
			target = _character;
			targetParty = (_character == BattleController.instance.playerCharacter) ? BattleController.instance.playerParty : BattleController.instance.enemyParty;
		}
		else
		{
			target = (_character == BattleController.instance.playerCharacter) ? BattleController.instance.enemyCharacter : BattleController.instance.playerCharacter;
			targetParty = (_character == BattleController.instance.playerCharacter) ? BattleController.instance.enemyParty : BattleController.instance.playerParty;
		}
		List<Character> casterParty = (_character == BattleController.instance.playerCharacter) ? BattleController.instance.playerParty : BattleController.instance.enemyParty;
		Type scriptType = null;
		int chargeCount = 0;
		if (ability.numChargesRequired < 1)
		{
			scriptType = Type.GetType(ability.scriptName);
			if (scriptType == null)
			{
				UnityEngine.Debug.LogError("The specified ability script does not exist, so falling back to the default");
				scriptType = typeof(AbilityScript_Default);
			}
		}
		else
		{
			TrackAbilityCharge(_character.character, ability);
			chargeCount = GetAbilityChargeCount(_character.character, ability);
			scriptType = (chargeCount != ability.numChargesRequired) ? typeof(AbilityScript_Charge) : Type.GetType(ability.scriptName);
		}
		AbilityScript script = Activator.CreateInstance(scriptType) as AbilityScript;
		script.Init(ability, _character, target, casterParty, targetParty, (float)button.position);
		yield return StartCoroutine(script.Play());
		while (BattleController.instance.playerBattleCamera.isPlaying || BattleController.instance.enemyBattleCamera.isPlaying)
		{
			yield return null;
		}
		script.CleanUp();
		if (ability.numChargesRequired > 0 && chargeCount == ability.numChargesRequired)
		{
			ClearAbilityCharges(_character.character, ability);
		}
		OnAbilityFinished(ability);
	}

	private void TrackAbilityCharge(Character character, AbilityData abilityData)
	{
		if (!abilityChargeCounts.ContainsKey(character))
		{
			abilityChargeCounts.Add(character, new Dictionary<AbilityData, int>());
		}
		if (abilityChargeCounts[character].ContainsKey(abilityData))
		{
			abilityChargeCounts[character][abilityData] = abilityChargeCounts[character][abilityData] + 1;
		}
		else
		{
			abilityChargeCounts[character].Add(abilityData, 1);
		}
		if (AbilityChargeUpdated__BackingField != null)
		{
			AbilityChargeUpdated__BackingField(character, abilityData, abilityChargeCounts[character][abilityData]);
		}
	}

	public int GetAbilityChargeCount(Character character, AbilityData abilityData)
	{
		if (abilityChargeCounts.ContainsKey(character) && abilityChargeCounts[character].ContainsKey(abilityData))
		{
			return abilityChargeCounts[character][abilityData];
		}
		return 0;
	}

	private void ClearAbilityCharges(Character character, AbilityData abilityData)
	{
		if (abilityChargeCounts.ContainsKey(character) && abilityChargeCounts[character].ContainsKey(abilityData))
		{
			abilityChargeCounts[character][abilityData] = 0;
			if (AbilityChargeUpdated__BackingField != null)
			{
				AbilityChargeUpdated__BackingField(character, abilityData, 0);
			}
		}
	}

	private void HandleInterruptReceived(InterruptResult result)
	{
		if (result.isInterrupted && _character != null && _character.character != null)
		{
			_character.character.InterruptReceived -= HandleInterruptReceived;
		}
		interruptResult = result;
	}

	protected void OnUpdated(float percent)
	{
		if (Updated__BackingField != null)
		{
			Updated__BackingField(percent);
		}
	}

	protected void OnCastStarted(AbilityButton button)
	{
		if (CastStarted__BackingField != null)
		{
			CastStarted__BackingField(this);
		}
		if (CastStartedAbility__BackingField != null)
		{
			CastStartedAbility__BackingField(this, button);
		}
	}

	protected void OnAbilityUsed(AbilityData abilityData)
	{
		if (AbilityUsed__BackingField != null)
		{
			AbilityUsed__BackingField(this, _character.character, abilityData);
		}
		if (abilityData == lastAbilityUsed && abilityData.type == AbilityType.StatusEffect && abilityData.statusEffect == StatusEffectName.ActionMeterDisabler)
		{
			_stunDurationFactor = Mathf.Max(_stunDurationFactor + GameManager.instance.gameSettings.stunDurationReduction, GameManager.instance.gameSettings.minStunDurationFactor);
			UnityEngine.Debug.Log(string.Format("Stun Duration Factor is now {0}", _stunDurationFactor));
		}
		else
		{
			_stunDurationFactor = 1f;
			UnityEngine.Debug.Log("Stun Duration Factor reset to 1");
		}
		lastAbilityUsed = abilityData;
	}

	protected void OnAbilityFinished(AbilityData abilityData)
	{
		if (AbilityFinished__BackingField != null)
		{
			AbilityFinished__BackingField(this, _character.character, abilityData);
		}
	}

	protected void OnCharacterChanged()
	{
		if (CharacterChanged__BackingField != null)
		{
			CharacterChanged__BackingField();
		}
	}

	protected void OnStatusEffectAdded(StatusEffect effect)
	{
		if (StatusEffectAdded__BackingField != null)
		{
			StatusEffectAdded__BackingField(effect);
		}
	}

	protected void OnStatusEffectRemoved(StatusEffect effect)
	{
		if (StatusEffectRemoved__BackingField != null)
		{
			StatusEffectRemoved__BackingField(effect);
		}
	}

	private void HandleTransformed()
	{
		Init();
	}
}
