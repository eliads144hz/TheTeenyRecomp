public class ActionMeterDepleter : StatusEffect
{
	private ActionMeter actionMeter;

	private float amount;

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
			return false;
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

	public ActionMeterDepleter(ActionMeter actionMeter, float amount)
	{
		this.amount = amount;
		this.actionMeter = actionMeter;
	}

	protected override void InitEffect()
	{
		actionMeter.progress = actionMeter.progress - actionMeter.progress * amount;
		Remove();
	}

	protected override void UpdateEffect()
	{
	}

	protected override void ResetEffect()
	{
	}

	protected override void RemoveEffect()
	{
		actionMeter = null;
	}

	protected override void CleanUp()
	{
	}
}
