public class TeamStatBuff : StatusEffect
{
	private ActionMeter targetMeter;

	private CharacterStatType statType;

	private int statBonus;

	private float statModifier;

	private Character target;

	public override StatusEffectType type
	{
		get
		{
			if (0 < statBonus)
			{
				return StatusEffectType.Buff;
			}
			return (!(0f < statModifier)) ? StatusEffectType.Debuff : StatusEffectType.Buff;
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
			return false;
		}
	}

	public override bool isZoomedOut
	{
		get
		{
			return false;
		}
	}

	public TeamStatBuff(ActionMeter targetMeter, CharacterStatType statType, int statBonus, float statModifier = 0f)
	{
		this.targetMeter = targetMeter;
		this.statType = statType;
		this.statBonus = statBonus;
		this.statModifier = statModifier;
	}

	private void HandleCharacterChanged()
	{
		if (target != null)
		{
			if (statBonus != 0)
			{
				target.DoBuff(new BuffResult(statType, -statBonus, null, null, false));
			}
			if (statModifier != 0f)
			{
				target.DoBuff(new BuffResult(0f - statModifier, statType, null, null, false));
			}
			target.DamageDealt -= HandleDamageDealt;
			target.HealDealt -= HandleHealDealt;
		}
		target = ((!(targetMeter.character == null)) ? targetMeter.character.character : null);
		if (target != null)
		{
			if (statBonus != 0)
			{
				target.DoBuff(new BuffResult(statType, statBonus, null, null, false));
			}
			if (statModifier != 0f)
			{
				target.DoBuff(new BuffResult(statModifier, statType, null, null, false));
			}
			target.DamageDealt += HandleDamageDealt;
			target.HealDealt += HandleHealDealt;
		}
	}

	private void HandleAbilityUsed(ActionMeter meter, Character character, AbilityData abilityData)
	{
		if (abilityData.type == AbilityType.StatusEffect && (abilityData.statusEffect == StatusEffectName.AttackDrone || abilityData.statusEffect == StatusEffectName.Poison))
		{
			Remove();
		}
	}

	protected virtual void HandleDamageDealt(DamageResult damageResult)
	{
		if (damageResult.isDirect && damageResult.isKillingBlow)
		{
			Remove();
		}
	}

	protected virtual void HandleHealDealt(HealResult healResult)
	{
		if (statType == CharacterStatType.Attack)
		{
			Remove();
		}
	}

	protected override void InitEffect()
	{
		UnityEngine.Debug.Log("[PortBattle] TeamStatBuff init stat=" + statType + " bonus=" + statBonus + " mod=" + statModifier); // PORTDEBUG-TEMP
		targetMeter.CharacterChanged += HandleCharacterChanged;
		targetMeter.AbilityUsed += HandleAbilityUsed;
		if (targetMeter.character != null && targetMeter.character.character != null)
		{
			target = targetMeter.character.character;
			if (statBonus != 0)
			{
				target.DoBuff(new BuffResult(statType, statBonus, null, null, statType == CharacterStatType.Attack));
			}
			if (statModifier != 0f)
			{
				target.DoBuff(new BuffResult(statModifier, statType, null, null, statType == CharacterStatType.Attack));
			}
			target.DamageDealt += HandleDamageDealt;
			target.HealDealt += HandleHealDealt;
		}
	}

	protected override void UpdateEffect()
	{
	}

	protected override void ResetEffect()
	{
	}

	protected override void RemoveEffect()
	{
		targetMeter.CharacterChanged -= HandleCharacterChanged;
		targetMeter.AbilityUsed -= HandleAbilityUsed;
		if (target != null)
		{
			if (statBonus != 0)
			{
				target.DoBuff(new BuffResult(statType, -statBonus, null, null, false));
			}
			if (statModifier != 0f)
			{
				target.DoBuff(new BuffResult(0f - statModifier, statType, null, null, false));
			}
			target.DamageDealt -= HandleDamageDealt;
			target.HealDealt -= HandleHealDealt;
		}
	}

	protected override void CleanUp()
	{
	}
}
