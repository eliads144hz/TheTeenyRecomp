using UnityEngine;

public class Poison : StatusEffect
{
	private PoisonPellet poisonPellet;

	private ActionMeter targetMeter;

	private Character caster;

	private float duration;

	private int damage;

	private float damageInterval;

	private Character target;

	private float deathCounter;

	private float attackCounter;

	private int damagePerAttack;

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
			return false;
		}
	}

	public override bool isZoomedOut
	{
		get
		{
			return true;
		}
	}

	public Poison(PoisonPellet poisonPellet, ActionMeter targetMeter, Character caster, float duration = 12f, int damage = 1, float damageInterval = 3f)
	{
		this.poisonPellet = poisonPellet;
		this.targetMeter = targetMeter;
		this.damageInterval = damageInterval;
		this.caster = caster;
		this.duration = duration;
		this.damage = damage;
	}

	private void HandleCharacterChanged()
	{
		target = ((!(targetMeter.character == null)) ? targetMeter.character.character : null);
	}

	protected override void InitEffect()
	{
		deathCounter = duration;
		attackCounter = damageInterval;
		int num = (int)(duration / damageInterval);
		damagePerAttack = ((num != 0) ? (damage / num) : 0);
		targetMeter.CharacterChanged += HandleCharacterChanged;
		target = ((!(targetMeter.character == null)) ? targetMeter.character.character : null);
	}

	protected override void UpdateEffect()
	{
		if (target == null || BattleController.instance.waiting || deathCounter <= 0f)
		{
			return;
		}
		attackCounter -= Time.deltaTime;
		if (attackCounter <= 0f)
		{
			target.DoDamage(GetDamageResult());
			attackCounter += damageInterval;
		}
		deathCounter -= Time.deltaTime;
		if (deathCounter <= 0f)
		{
			Remove();
		}
	}

	protected override void ResetEffect()
	{
	}

	protected override void RemoveEffect()
	{
		targetMeter.CharacterChanged -= HandleCharacterChanged;
	}

	protected override void CleanUp()
	{
		if (poisonPellet != null)
		{
			poisonPellet.TurnOff();
		}
	}

	private DamageResult GetDamageResult()
	{
		DamageResult damageResult = new DamageResult(damagePerAttack, ImpactType.Small, true);
		damageResult.source = caster;
		damageResult.target = target;
		damageResult.isDirect = false;
		if (Random.Range(1, 100) <= Mathf.FloorToInt((float)caster.luck * caster.luckModifier) + caster.tempLuckBonus)
		{
			damageResult.luckBonusDamage = Mathf.CeilToInt((float)damage * GameManager.instance.gameSettings.luckyBonusDamage);
		}
		if (AbilityScript.classStrengths.ContainsKey(caster.characterDefinition.characterClass) && AbilityScript.classStrengths[caster.characterDefinition.characterClass] == target.characterDefinition.characterClass)
		{
			damageResult.classBonusDamage = (int)Mathf.Max(1f, (float)damage * GameManager.instance.gameSettings.classBonusDamage);
		}
		damageResult.bonusClass = caster.characterDefinition.characterClass;
		if (target.isAlive && Random.Range(1, 100) <= Mathf.FloorToInt((float)target.dodge * target.dodgeModifier) + target.tempDodgeBonus)
		{
			damageResult.isDodged = true;
		}
		return damageResult;
	}
}
