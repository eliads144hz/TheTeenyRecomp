using System.Collections;
using System.Diagnostics;
using UnityEngine;

public class AbilityScript_BurpSurprise : AbilityScript
{
	private ObjectTosser objectTosser;

	private TossObjectData tossObjectData;

	private TossObject tossObject;

	[DebuggerHidden]
	public override IEnumerator Play()
	{
		if (string.IsNullOrEmpty(_abilityData.animName))
		{
			_caster.Play("burp surprise", 0f);
			_casterCamera.Play("burp surprise", 0f);
		}
		else
		{
			_caster.Play(_abilityData.animName, 0f);
			_casterCamera.Play(_abilityData.animName, 0f);
		}
		objectTosser = ObjectPool.GetObjectFromResource<ObjectTosser>("Prefabs/FX/SilkieObjectTosser", Vector3.zero, true);
		objectTosser.transform.localScale = _caster.transform.localScale;
		if (_abilityData.tossObjects.Count < 2)
		{
			tossObjectData = _abilityData.tossObjects[0];
		}
		else
		{
			int count = _abilityData.tossObjects.Count;
			int totalWeight = 0;
			for (int i = 0; i < count; i++)
			{
				totalWeight += _abilityData.tossObjects[i].weight;
			}
			int roll = Random.Range(0, totalWeight);
			int weight = 0;
			for (int j = 0; j < count; j++)
			{
				weight += _abilityData.tossObjects[j].weight;
				if (roll < weight)
				{
					tossObjectData = _abilityData.tossObjects[j];
					break;
				}
			}
		}
		tossObject = ObjectPool.GetObjectFromResource<TossObject>(tossObjectData.path, Vector3.zero, true);
		if (tossObject != null)
		{
			tossObject.transform.parent = objectTosser.objectContainer;
			tossObject.transform.localPosition = Vector3.zero;
			tossObject.transform.localRotation = Quaternion.identity;
			tossObject.transform.localScale = Vector3.one * 0.1f;
		}
		yield break;
	}

	protected override void HandleEventTriggered(AnimationEvent evt)
	{
		string stringParameter = evt.stringParameter;
		if (stringParameter == "launch")
		{
			if (isAbilityShiny && _abilityData.shinyEffect.triggerType == AbilityShinyEffectTriggerType.OnLaunch)
			{
				ProcessShinyEffect();
			}
		}
		else if (stringParameter == "hit")
		{
			int damage = Mathf.Max(1, Mathf.FloorToInt((float)_caster.character.AttackAbilityPositionModified(_abilityPosition) * _caster.character.attackModifier) + tossObjectData.damage + _caster.character.GetTempAttackBonusForSlotPosition(_abilityPosition));
			DamageResult damageResult = GetDamageResult(_caster.character, _target.character, damage, ImpactType.Normal, true);
			_target.character.DoDamage(damageResult);
			if (!damageResult.isDodged)
			{
				ShakeCamera(_casterCamera, tossObject.shakeIntensity);
				CheckForItemSpawns();
			}
		}
	}

	public override void CleanUp()
	{
		base.CleanUp();
		ObjectPool.PoolObject(tossObject.gameObject, false);
		ObjectPool.PoolObject(objectTosser.gameObject, false);
		tossObject = null;
		objectTosser = null;
	}
}
