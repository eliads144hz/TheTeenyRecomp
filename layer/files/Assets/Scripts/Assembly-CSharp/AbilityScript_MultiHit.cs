using System.Collections;
using System.Diagnostics;
using UnityEngine;

public class AbilityScript_MultiHit : AbilityScript
{
	private int smallHitDamage;

	private int mainHitDamage;

	[DebuggerHidden]
	public override IEnumerator Play()
	{
		if (string.IsNullOrEmpty(_abilityData.animName))
		{
			yield return new WaitForSeconds(0.25f);
			ProcessAbility();
			yield return new WaitForSeconds(0.25f);
		}
		else
		{
			_caster.Play(_abilityData.animName, 0f);
			_casterCamera.Play(_abilityData.animName, 0f);
		}
		int baseValue = (isAbilityShiny && _abilityData.shinyEffect.effectType == AbilityShinyEffectType.ModifyAbilityValues) ? _abilityData.shinyEffect.intValue1 : _abilityData.intValue1;
		int totalDamageAmount = Mathf.Max(1, Mathf.FloorToInt((float)_caster.character.AttackAbilityPositionModified(_abilityPosition) * _caster.character.attackModifier) + baseValue + _caster.character.GetTempAttackBonusForSlotPosition(_abilityPosition));
		int numHits = _abilityData.intValue2;
		smallHitDamage = Mathf.FloorToInt((float)totalDamageAmount / (float)numHits);
		mainHitDamage = totalDamageAmount % numHits + smallHitDamage;
	}

	protected override void HandleEventTriggered(AnimationEvent evt)
	{
		string[] parts = evt.stringParameter.Split(':');
		string command = parts[0];
		if (command == "smallHit")
		{
			DamageResult damageResult = GetDamageResult(_caster.character, _target.character, smallHitDamage, ImpactType.Small, false);
			_target.character.DoDamage(damageResult);
			if (damageResult.isDodged)
			{
				return;
			}
			if (parts.Length > 1 && parts[1].Equals("shake"))
			{
				ShakeCamera(_casterCamera, evt.floatParameter);
			}
			// Port-only fix: the binary skips a team-buff shiny effect on the small hits (else it stacks once per hit)
			if (isAbilityShiny && _abilityData.shinyEffect.triggerType == AbilityShinyEffectTriggerType.OnHit && !(_abilityData.shinyEffect.effectType == AbilityShinyEffectType.AddStatusEffect && _abilityData.shinyEffect.statusEffect == StatusEffectName.TeamStatBuff))
			{
				ProcessShinyEffect();
			}
		}
		else if (command == "hit")
		{
			DamageResult damageResult2 = GetDamageResult(_caster.character, _target.character, mainHitDamage, ImpactType.Normal, true);
			_target.character.DoDamage(damageResult2);
			if (_abilityData.secondaryStatusEffect != StatusEffectName.None && _target.character.isAlive)
			{
				StatusEffectData secondaryData = _abilityData.secondaryStatusEffectData;
				if ((secondaryData.ignoresDodge || (!damageResult2.isDodged && damageResult2.totalDamage > 0)) && secondaryData.probability > 0f && Random.value <= secondaryData.probability)
				{
					StatusEffectData data = secondaryData;
					if (isAbilityShiny && _abilityData.shinyEffect.effectType == AbilityShinyEffectType.ModifySecondaryStatusEffect)
					{
						data = new StatusEffectData();
						data.intValue1 = _abilityData.shinyEffect.intValue1;
						data.intValue2 = _abilityData.shinyEffect.intValue2;
						data.floatValue1 = _abilityData.shinyEffect.floatValue1;
						data.floatValue2 = _abilityData.shinyEffect.floatValue2;
						data.stringValue1 = _abilityData.shinyEffect.stringValue1;
					}
					ProcessStatusEffect(_abilityData.secondaryStatusEffect, data);
				}
			}
			if (damageResult2.isDodged)
			{
				return;
			}
			if (parts.Length > 1 && parts[1].Equals("shake"))
			{
				ShakeCamera(_casterCamera, evt.floatParameter);
			}
			if (isAbilityShiny && _abilityData.shinyEffect.triggerType == AbilityShinyEffectTriggerType.OnHit)
			{
				ProcessShinyEffect();
			}
			CheckForItemSpawns();
		}
	}
}
