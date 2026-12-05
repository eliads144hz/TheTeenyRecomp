using System.Collections;
using System.Diagnostics;
using DG.Tweening;
using UnityEngine;

public class AbilityScript_BatteryDrain : AbilityScript
{
	[DebuggerHidden]
	public override IEnumerator Play()
	{
		if (string.IsNullOrEmpty(_abilityData.animName))
		{
			_caster.Play("batterydrain", 0f);
			_casterCamera.Play("batterydrain", 0f);
		}
		else
		{
			_caster.Play(_abilityData.animName, 0f);
			_casterCamera.Play(_abilityData.animName, 0f);
		}
		yield return null;
	}

	protected override void HandleEventTriggered(AnimationEvent evt)
	{
		if (!(evt.stringParameter == "hit"))
		{
			return;
		}
		DOTween.To(() => _targetMeter.progress, delegate(float x)
		{
			_targetMeter.progress = x;
		}, Mathf.Clamp01(_targetMeter.progress + _abilityData.floatValue1), (float)evt.intParameter / 60f).SetEase(Ease.Linear);
		_caster.character.DoDamage(new DamageResult(_abilityData.GetHealthCost(_caster.character), ImpactType.None, false));
		if (isAbilityShiny && _abilityData.shinyEffect.triggerType == AbilityShinyEffectTriggerType.OnHit)
		{
			ProcessShinyEffect();
		}
	}
}
