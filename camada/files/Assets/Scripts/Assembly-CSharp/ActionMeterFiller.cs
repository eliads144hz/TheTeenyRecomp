public class ActionMeterFiller : StatusEffect
{
	private ActionMeter actionMeter;

	private float fillAmount;

	public override StatusEffectType type
	{
		get
		{
			return (!(0f < fillAmount)) ? StatusEffectType.Debuff : StatusEffectType.Buff;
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

	public ActionMeterFiller(ActionMeter actionMeter, float fillAmount)
	{
		this.fillAmount = fillAmount;
		this.actionMeter = actionMeter;
	}

	protected override void InitEffect()
	{
		actionMeter.progress = fillAmount + actionMeter.progress;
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
