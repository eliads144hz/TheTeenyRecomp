using System.Collections;
using System.Diagnostics;
using DG.Tweening;
using UnityEngine;

public class AbilityScript_Portal : AbilityScript_Default
{
	[DebuggerHidden]
	public override IEnumerator Play()
	{
		yield return base.Play();
		_target.character.IncomingDamage += HandleIncomingDamage;
	}

	protected override void HandleEventTriggered(AnimationEvent evt)
	{
		base.HandleEventTriggered(evt);
		if (evt.stringParameter == "hit" && !_target.character.isDead)
		{
			_target.transform.DOLocalMoveY(-2.5f, 0.75f, false).SetEase(Ease.InCubic);
		}
	}

	private void HandleIncomingDamage(DamageResult damageResult)
	{
		damageResult.impactType = ImpactType.Small;
	}

	public override void CleanUp()
	{
		base.CleanUp();
		_target.character.IncomingDamage -= HandleIncomingDamage;
	}
}
