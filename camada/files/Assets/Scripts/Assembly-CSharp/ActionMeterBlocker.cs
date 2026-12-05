using UnityEngine;

public class ActionMeterBlocker : StatusEffect
{
	private ActionMeter _actionMeter;

	private float amount;

	private float timeRemaining;

	private Transform waffle;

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

	public ActionMeterBlocker(ActionMeter meter, float amount, float duration)
	{
		_actionMeter = meter;
		this.amount = amount;
		timeRemaining = duration;
	}

	protected override void InitEffect()
	{
		_actionMeter.maxScaleFactor = _actionMeter.maxScaleFactor - amount;
		waffle = ObjectPool.GetObjectFromResource("Prefabs/FX/BarWaffle", Vector3.zero, false).transform;
		waffle.parent = _actionMeter.transform;
		waffle.localPosition = new Vector3(175f, 2f, -6f);
		waffle.gameObject.SetActive(true);
	}

	protected override void UpdateEffect()
	{
		if (!BattleController.instance.waiting)
		{
			timeRemaining -= Time.deltaTime;
			if (timeRemaining <= 0f)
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
		_actionMeter.maxScaleFactor = amount + _actionMeter.maxScaleFactor;
		ObjectPool.PoolObject(waffle.gameObject);
		waffle = null;
	}

	protected override void CleanUp()
	{
	}
}
