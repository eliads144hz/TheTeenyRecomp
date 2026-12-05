using UnityEngine;

public class CharacterAbilityBlocker : StatusEffect
{
	private static Color chilledColor = new Color(0f, 0.69803923f, 1f, 1f);

	private Character character;

	private ActionMeter meter;

	private AbilityData ability;

	private float duration;

	private BattleController controller;

	private AbilityButton _button;

	private SnowFlakeParticles snowFlakeParticles;

	private float deathCounter;

	public AbilityButton button
	{
		get
		{
			return _button;
		}
	}

	public override StatusEffectType type
	{
		get
		{
			return StatusEffectType.Debuff;
		}
	}

	public override bool isStackable
	{
		get
		{
			return true;
		}
	}

	public override bool isResettable
	{
		get
		{
			return true;
		}
	}

	public override bool isZoomedOut
	{
		get
		{
			return false;
		}
	}

	public CharacterAbilityBlocker(Character character, ActionMeter meter, AbilityData ability, float duration)
	{
		this.character = character;
		this.meter = meter;
		this.duration = duration;
		this.ability = ability;
	}

	private void HandleCharacterChanged()
	{
		if (!(meter.character != null) || meter.character.character == null)
		{
			return;
		}
		if (meter.character.character == character)
		{
			if (_button != null)
			{
				_button.canActivate = !StatusEffectManager.instance.MeterHasAbilityBlockerOnButton(meter, _button);
			}
			_button = meter.abilityButtons.Find((AbilityButton obj) => obj.abilityData.uid == ability.uid);
			if (_button != null)
			{
				if (snowFlakeParticles == null)
				{
					snowFlakeParticles = ObjectPool.GetObjectFromResource<SnowFlakeParticles>("Prefabs/GUI/Snowflake_PS", Vector3.zero, true);
					snowFlakeParticles.transform.parent = _button.transform;
					snowFlakeParticles.transform.localScale = Vector3.one;
					snowFlakeParticles.transform.localPosition = new Vector3(0f, _button.uiItem.transform.localPosition.y, -10f);
				}
				_button.SetStandardSprites();
				_button.colorSet = new AbilityButton.ColorSet(chilledColor);
				_button.canActivate = false;
			}
			else if (snowFlakeParticles != null)
			{
				snowFlakeParticles.transform.parent = null;
				snowFlakeParticles.EndParticles();
				snowFlakeParticles = null;
			}
			return;
		}
		if (snowFlakeParticles != null)
		{
			snowFlakeParticles.transform.parent = null;
			snowFlakeParticles.EndParticles();
			snowFlakeParticles = null;
		}
		if (_button != null)
		{
			_button.ResetColorSet();
			_button.ResetSprites();
			_button.canActivate = !StatusEffectManager.instance.MeterHasAbilityBlockerOnButton(meter, _button);
			_button = null;
		}
	}

	protected override void InitEffect()
	{
		controller = BattleController.instance;
		deathCounter = duration;
		meter.CharacterChanged += HandleCharacterChanged;
		HandleCharacterChanged();
	}

	protected override void UpdateEffect()
	{
		if (_button != null && _button.canActivate)
		{
			_button.canActivate = false;
		}
		if (!controller.waiting && !(deathCounter <= 0f))
		{
			deathCounter -= Time.deltaTime;
			if (deathCounter <= 0f)
			{
				Remove();
			}
		}
	}

	protected override void ResetEffect()
	{
		deathCounter = duration;
	}

	protected override void RemoveEffect()
	{
		if (_button != null)
		{
			_button.ResetColorSet();
			_button.ResetSprites();
			_button.canActivate = !StatusEffectManager.instance.MeterHasAbilityBlockerOnButton(meter, _button);
			_button = null;
		}
		if (snowFlakeParticles != null)
		{
			snowFlakeParticles.transform.parent = null;
			snowFlakeParticles.EndParticles();
			snowFlakeParticles = null;
		}
		meter.CharacterChanged -= HandleCharacterChanged;
		controller = null;
		meter = null;
		ability = null;
		character = null;
	}

	protected override void CleanUp()
	{
	}
}
