using System.Collections;
using System.Diagnostics;
using DG.Tweening;
using UnityEngine;

public class AbilityScript_SoopaPortal : AbilityScript
{
	private int smallHitDamage;

	private int mainHitDamage;

	[DebuggerHidden]
	public override IEnumerator Play()
	{
		if (string.IsNullOrEmpty(_abilityData.animName))
		{
			_caster.Play("soopa portal", 0f);
			_casterCamera.Play("soopa portal", 0f);
		}
		else
		{
			_caster.Play(_abilityData.animName, 0f);
			_casterCamera.Play(_abilityData.animName, 0f);
		}
		int baseValue = (isAbilityShiny && _abilityData.shinyEffect.effectType == AbilityShinyEffectType.ModifyAbilityValues) ? _abilityData.shinyEffect.intValue1 : _abilityData.intValue1;
		int total = Mathf.Max(1, Mathf.FloorToInt((float)_caster.character.AttackAbilityPositionModified(_abilityPosition) * _caster.character.attackModifier) + baseValue + _caster.character.GetTempAttackBonusForSlotPosition(_abilityPosition));
		int hits = _abilityData.intValue2;
		smallHitDamage = Mathf.FloorToInt((float)total / (float)hits);
		mainHitDamage = total % hits + smallHitDamage;
		yield break;
	}

	protected override void HandleEventTriggered(AnimationEvent evt)
	{
		string stringParameter = evt.stringParameter;
		if (stringParameter == "lowerTarget")
		{
			_target.transform.DOLocalMoveY(-2.5f, (float)evt.intParameter / 60f, false).SetEase(Ease.InCubic);
		}
		else if (stringParameter == "resetTarget")
		{
			Vector3 localPosition = _target.transform.localPosition;
			_target.transform.localPosition = new Vector3(localPosition.x, 0f, localPosition.z);
		}
		else if (stringParameter == "smallHit")
		{
			DamageResult damageResult = GetDamageResult(_caster.character, _target.character, smallHitDamage, ImpactType.Small, false);
			_target.character.DoDamage(damageResult);
			if (!damageResult.isDodged)
			{
				DOTween.Kill(_casterCamera.camera.transform, true);
				_casterCamera.camera.transform.DOShakePosition(0.25f, new Vector3(0.2f, 0.2f, 0.2f), 35, 70f, false);
				if (isAbilityShiny && _abilityData.shinyEffect.triggerType == AbilityShinyEffectTriggerType.OnHit)
				{
					ProcessShinyEffect();
				}
			}
		}
		else if (stringParameter == "hit")
		{
			DamageResult damageResult2 = GetDamageResult(_caster.character, _target.character, mainHitDamage, ImpactType.Normal, true);
			_target.character.DoDamage(damageResult2);
			if (!damageResult2.isDodged)
			{
				DOTween.Kill(_casterCamera.camera.transform, true);
				_casterCamera.camera.transform.DOShakePosition(0.5f, new Vector3(0.4f, 0.4f, 0.4f), 35, 70f, false);
				if (isAbilityShiny && _abilityData.shinyEffect.triggerType == AbilityShinyEffectTriggerType.OnHit)
				{
					ProcessShinyEffect();
				}
				CheckForItemSpawns();
			}
		}
	}
}
