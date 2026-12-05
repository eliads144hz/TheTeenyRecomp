using DG.Tweening;
using UnityEngine;
public class ActionMeterDisabler : StatusEffect
{
	private ActionMeter _actionMeter;

	private PortraitSwitcher _portraits;

	private float timeRemaining;

	private Character character;

	private DizzySymbol dizzySymbol;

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

	public ActionMeterDisabler(ActionMeter meter, PortraitSwitcher portraits, float duration)
	{
		_actionMeter = meter;
		_portraits = portraits;
		timeRemaining = duration;
		Debug.Log("Duration of Stun is " + duration);
	}

	protected override void InitEffect()
	{
		_actionMeter.Pause();
		_portraits.isEnabled = false;
		_actionMeter.Resumed += HandleResumed;
		_portraits.Enabled += HandleEnabled;
		DOTween.To(() => _actionMeter.character.dizzyWeight, delegate(float x)
		{
			_actionMeter.character.dizzyWeight = x;
		}, 1f, 0.25f);
		dizzySymbol = ObjectPool.GetObjectFromResource<DizzySymbol>("Prefabs/FX/Dizzy_Symbol", Vector3.zero, false);
		dizzySymbol.Init(_actionMeter.character);
		dizzySymbol.gameObject.SetActive(true);
		character = _actionMeter.character.character;
		character.Death += HandleDeath;
		character.IncomingDamage += HandleIncomingDamage;
		character.DamageReceived += HandleDamageReceived;
		character.DoInterrupt(new InterruptResult(true, false));
		if (character.isDead)
		{
			Remove();
		}
	}

	private void HandleResumed()
	{
		_actionMeter.Pause();
	}

	private void HandleEnabled()
	{
		_portraits.isEnabled = false;
	}

	private void HandleDeath()
	{
		Remove();
	}

	private void HandleIncomingDamage(DamageResult result)
	{
		result.isDodged = false;
	}

	private void HandleDamageReceived(DamageResult result)
	{
		if (!result.isDodged && result.totalDamage >= 1)
		{
			Remove();
		}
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
		_actionMeter.Resumed -= HandleResumed;
		_portraits.Enabled -= HandleEnabled;
		DOTween.To(() => _actionMeter.character.dizzyWeight, delegate(float x)
		{
			_actionMeter.character.dizzyWeight = x;
		}, 0f, 0.25f);
		if (dizzySymbol != null)
		{
			ObjectPool.PoolObject(dizzySymbol.gameObject);
		}
		if (character != null)
		{
			character.Death -= HandleDeath;
			character.IncomingDamage -= HandleIncomingDamage;
			character.DamageReceived -= HandleDamageReceived;
			character = null;
		}
		if (!BattleController.instance.waiting)
		{
			_actionMeter.Resume();
			_portraits.isEnabled = true;
		}
	}

	protected override void CleanUp()
	{
	}
}
