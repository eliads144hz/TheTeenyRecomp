using UnityEngine;
public class KnockedOut : StatusEffect
{
	private Character character;

	private float duration;

	private bool isPermanent;

	public float Duration
	{
		get
		{
			return duration;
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

	public KnockedOut(Character character, float duration)
	{
		this.character = character;
		this.duration = duration;
		if (duration < 0f)
		{
			isPermanent = true;
		}
	}

	protected override void InitEffect()
	{
		character.isKnockedOut = true;
	}

	protected override void UpdateEffect()
	{
		if (BattleController.instance.waiting || isPermanent)
		{
			return;
		}
		duration -= Time.deltaTime;
		if (duration <= 0f)
		{
			Remove();
		}
	}

	protected override void ResetEffect()
	{
	}

	protected override void RemoveEffect()
	{
		character.isKnockedOut = false;
	}

	protected override void CleanUp()
	{
	}
}
