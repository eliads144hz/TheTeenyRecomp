using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class AbilityScript_Nuhuh : AbilityScript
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
		if (_casterMeter.GetStatusEffect<HealBuffBlocker>() != null)
		{
			BattleDisplayManager.instance.ShowMessage(Language.Get("BLOCKED", "ABILS,CHIPS,ACHVS,LDBS"), _casterMeter.character, false);
			return;
		}
		for (int i = 0; i < _casterParty.Count; i++)
		{
			if (!_casterParty[i].isDead)
			{
				_casterParty[i].RemoveAllStatusEffectsByType(StatusEffectType.Debuff);
			}
		}
		_casterMeter.RemoveAllStatusEffectsByType(StatusEffectType.Debuff);
		List<Character> party = (!(_caster == BattleController.instance.playerCharacter)) ? BattleController.instance.playerParty : BattleController.instance.enemyParty;
		ActionMeter meter = (!(_caster == BattleController.instance.playerCharacter)) ? BattleController.instance.playerActionMeter : BattleController.instance.enemyActionMeter;
		for (int j = 0; j < party.Count; j++)
		{
			if (!party[j].isDead)
			{
				party[j].RemoveAllStatusEffectsByType(StatusEffectType.Buff);
			}
		}
		meter.RemoveAllStatusEffectsByType(StatusEffectType.Buff);
		Vector3 center = GetCenterPosition(_caster);
		ObjectPool.GetObjectFromResource("Prefabs/FX/Cleanse_Tofu_FX", new Vector3(center.x, center.y, -100f), true);
		Transform text = ObjectPool.GetObjectFromResource("Prefabs/FX/Cleanse_Text", Vector3.zero, true).transform;
		text.parent = BattleController.instance.guiCamera.transform;
		text.localPosition = new Vector3(0f, 0f, 50f);
		ProcessAbility();
	}
}
