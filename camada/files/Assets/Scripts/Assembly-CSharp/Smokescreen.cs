public class Smokescreen : StatusEffect
{
	private SmokeBomb smokeBomb;

	private ActionMeter targetMeter;

	private float duration;

	private int dodgeBonus;

	private int counterDamage;

	private BattleController battleController;

	private Character target;

	private float deathCounter;

	private Character counterTarget;

	public override StatusEffectType type
	{
		get
		{
			return StatusEffectType.Buff;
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

	public Smokescreen(SmokeBomb smokeBomb, ActionMeter targetMeter, float duration = 5f, int dodgeBonus = 25, int counterDamage = 0)
	{
		this.smokeBomb = smokeBomb;
		this.targetMeter = targetMeter;
		this.duration = duration;
		this.dodgeBonus = dodgeBonus;
		this.counterDamage = counterDamage;
	}

	private void HandleCharacterChanged()
	{
		if (target != null)
		{
			target.tempDodgeBonus -= dodgeBonus;
			target.Dodged -= HandleDodged;
			target.Hurt -= HandleHurt;
		}
		target = ((!(targetMeter.character == null)) ? targetMeter.character.character : null);
		if (target != null)
		{
			target.tempDodgeBonus += dodgeBonus;
			target.Dodged += HandleDodged;
			target.Hurt += HandleHurt;
		}
	}

	private void HandleDodged(DamageResult damageResult)
	{
		if (0 < counterDamage && damageResult.source != null)
		{
			if (battleController.waiting)
			{
				counterTarget = damageResult.source;
				battleController.WaitingEnded += HandleWaitingEnded;
			}
			else
			{
				damageResult.source.DoDamage(new DamageResult(counterDamage, ImpactType.Small, true));
			}
		}
		Remove();
	}

	private void HandleHurt()
	{
		Remove();
	}

	private void HandleWaitingEnded()
	{
		battleController.WaitingEnded -= HandleWaitingEnded;
		if (counterTarget != null)
		{
			counterTarget.DoDamage(new DamageResult(counterDamage, ImpactType.Small, true));
		}
	}

	protected override void InitEffect()
	{
		deathCounter = duration;
		battleController = BattleController.instance;
		targetMeter.CharacterChanged += HandleCharacterChanged;
		HandleCharacterChanged();
	}

	protected override void UpdateEffect()
	{
		if (!BattleController.instance.waiting && !(deathCounter <= 0f))
		{
			deathCounter -= UnityEngine.Time.deltaTime;
			if (deathCounter <= 0f)
			{
				Remove();
			}
		}
	}

	protected override void ResetEffect()
	{
	}

	protected override void RemoveEffect()
	{
		targetMeter.CharacterChanged -= HandleCharacterChanged;
		if (target != null)
		{
			target.tempDodgeBonus -= dodgeBonus;
			target.Dodged -= HandleDodged;
			target.Hurt -= HandleHurt;
		}
	}

	protected override void CleanUp()
	{
		smokeBomb.TurnOff();
	}
}
