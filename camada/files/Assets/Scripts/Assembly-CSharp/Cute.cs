using DG.Tweening;
using UnityEngine;
public class Cute : StatusEffect
{
	private Character character;

	private ActionMeter actionMeter;

	private float duration;

	private float deathCounter;

	private DamageResult resultToCounter;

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
			return false;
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

	public Cute(Character character, ActionMeter actionMeter, float duration)
	{
		this.character = character;
		this.actionMeter = actionMeter;
		this.duration = duration;
	}

	private void HandleDamageReceived(DamageResult damageResult)
	{
		if (damageResult.source != null && damageResult.isDirect)
		{
			resultToCounter = damageResult;
		}
	}

	private void HandleCharacterChanged()
	{
		if (actionMeter.character != null && actionMeter.character.character == character)
		{
			actionMeter.character.cuteWeight = 1f;
		}
	}

	protected override void InitEffect()
	{
		character.DamageReceived += HandleDamageReceived;
		actionMeter.CharacterChanged += HandleCharacterChanged;
		HandleCharacterChanged();
		deathCounter = duration;
	}

	protected override void UpdateEffect()
	{
		if (BattleController.instance.waiting)
		{
			return;
		}
		if (resultToCounter != null)
		{
			Character source = resultToCounter.source;
			DamageResult damageResult = new DamageResult(Mathf.CeilToInt((float)resultToCounter.totalDamage * 0.5f), ImpactType.Small, true);
			source.DoDamage(damageResult);
			resultToCounter = null;
		}
		deathCounter -= Time.deltaTime;
		if (deathCounter <= 0f)
		{
			Remove();
		}
	}

	protected override void ResetEffect()
	{
		deathCounter = duration;
	}

	protected override void RemoveEffect()
	{
		actionMeter.CharacterChanged -= HandleCharacterChanged;
		if (actionMeter.character != null && actionMeter.character.character == character)
		{
			DOTween.To(() => actionMeter.character.cuteWeight, delegate(float x)
			{
				actionMeter.character.cuteWeight = x;
			}, 0f, 0.25f);
		}
		character.DamageReceived -= HandleDamageReceived;
		character = null;
	}

	protected override void CleanUp()
	{
	}
}
