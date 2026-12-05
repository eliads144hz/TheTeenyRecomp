using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

public class AbilityBlocker : StatusEffect
{
	private static Dictionary<AbilityButton, AbilityBlocker> blockedButtons = new Dictionary<AbilityButton, AbilityBlocker>();

	private static float targetYDistance = 16f;

	private ActionMeter _actionMeter;

	private AbilityButton _button;

	private float duration;

	private Transform waffle;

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

	public AbilityBlocker(ActionMeter meter, float duration)
	{
		this.duration = duration;
		_actionMeter = meter;
	}

	// translated from the arm64 at 0x7D7198 (Ghidra lost it): the waffle sinks targetYDistance as the timer runs out
	private void UpdateWafflePosition()
	{
		Vector3 p = waffle.localPosition;
		waffle.localPosition = new Vector3(p.x, targetYDistance * (deathCounter / duration) - targetYDistance, p.z);
	}

	protected override void InitEffect()
	{
		deathCounter = duration;
		List<AbilityButton> list = _actionMeter.abilityButtons.FindAll((AbilityButton obj) => obj.gameObject.activeSelf && !blockedButtons.ContainsKey(obj));
		if (list.Count == 0)
		{
			List<AbilityButton> list2 = new List<AbilityButton>(blockedButtons.Keys);
			AbilityButton abilityButton = list2[0];
			for (int i = 1; i < list2.Count; i++)
			{
				if (blockedButtons[list2[i]].deathCounter < blockedButtons[abilityButton].deathCounter)
				{
					abilityButton = list2[i];
				}
			}
			blockedButtons[abilityButton].Remove();
			_button = abilityButton;
		}
		else
		{
			_button = list[Random.Range(0, list.Count)];
		}
		blockedButtons.Add(_button, this);
		_button.canActivate = false;
		waffle = ObjectPool.GetObjectFromResource("Prefabs/FX/BarWaffle", Vector3.zero, true).transform;
		waffle.parent = _button.uiItem.transform;
		waffle.localScale = Vector3.one;
		waffle.localPosition = new Vector3(0f, 0f, -15f);
		waffle.gameObject.SetActive(true);
		UnityEngine.Debug.Log("[PortWaffle] on " + _actionMeter.tag + " button=" + _button.name + " duration=" + duration); // PORTDEBUG-TEMP (10.0d)
	}

	protected override void UpdateEffect()
	{
		if (!BattleController.instance.waiting && !(deathCounter <= 0f))
		{
			deathCounter -= Time.deltaTime;
			UpdateWafflePosition();
			if (deathCounter <= 0f)
			{
				UnityEngine.Debug.Log("[PortWaffle] timed out on " + _actionMeter.tag + " y=" + waffle.localPosition.y); // PORTDEBUG-TEMP (10.0d)
				Remove();
			}
		}
	}

	protected override void ResetEffect()
	{
	}

	protected override void RemoveEffect()
	{
		if (_button != null)
		{
			_button.canActivate = _actionMeter == null || _actionMeter.character == null || !StatusEffectManager.instance.CharacterHasAbilityBlockerOnButton(_actionMeter.character.character, _button);
			blockedButtons.Remove(_button);
		}
		if (waffle != null)
		{
			waffle.parent = null;
			waffle.DOMoveY(-600f, 700f).SetRelative().SetSpeedBased()
				.SetEase(Ease.InSine)
				.OnComplete(delegate
				{
					waffle.GetComponentInChildren<Animator>().Play("intro", 0, 0f);
					ObjectPool.PoolObject(waffle.gameObject, 0.01f);
				});
		}
	}

	protected override void CleanUp()
	{
	}
}
