using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class AbilityScript_Kiss : AbilityScript
{
	[DebuggerHidden]
	public override IEnumerator Play()
	{
		if (string.IsNullOrEmpty(_abilityData.animName))
		{
			_caster.Play("nuhuh", 0f);
			_casterCamera.Play("nuhuh", 0f);
		}
		else
		{
			_caster.Play(_abilityData.animName, 0f);
			_casterCamera.Play(_abilityData.animName, 0f);
		}
		yield break;
	}

	protected override void HandleEventTriggered(AnimationEvent evt)
	{
		if (!(evt.stringParameter == "hit"))
		{
			return;
		}
		List<Character> party = (!(_caster == BattleController.instance.playerCharacter)) ? BattleController.instance.playerParty : BattleController.instance.enemyParty;
		ActionMeter meter = (!(_caster == BattleController.instance.playerCharacter)) ? BattleController.instance.playerActionMeter : BattleController.instance.enemyActionMeter;
		for (int i = 0; i < party.Count; i++)
		{
			if (!party[i].isDead)
			{
				party[i].RemoveAllStatusEffectsByType(StatusEffectType.Buff);
			}
		}
		meter.RemoveAllStatusEffectsByType(StatusEffectType.Buff);
		Vector3 center = GetCenterPosition(_caster);
		ObjectPool.GetObjectFromResource("Prefabs/FX/HealAndBuffBlocker_FX", new Vector3(center.x, center.y, -100f), true);
		Transform text = ObjectPool.GetObjectFromResource("Prefabs/FX/HealAndBuffBlocker_Text", Vector3.zero, true).transform;
		text.parent = BattleController.instance.guiCamera.transform;
		text.localPosition = new Vector3(0f, 0f, 50f);
		ProcessAbility();
	}
}
