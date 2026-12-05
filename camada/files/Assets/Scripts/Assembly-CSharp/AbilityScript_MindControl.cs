using System.Collections;
using System.Diagnostics;
using UnityEngine;

public class AbilityScript_MindControl : AbilityScript
{
	private int amountToHeal;

	private int[] amountsToHeal;

	[DebuggerHidden]
	public override IEnumerator Play()
	{
		if (string.IsNullOrEmpty(_abilityData.animName))
		{
			_caster.Play("mind control", 0f);
			_casterCamera.Play("mind control", 0f);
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
		string stringParameter = evt.stringParameter;
		if (stringParameter == null)
		{
			return;
		}
		if (stringParameter == "hit")
		{
			if (_abilityData.targetCount != TargetCount.All)
			{
				int hitPoints = _target.character.hitPoints;
				ProcessAbility();
				amountToHeal = Mathf.Max(_abilityData.intValue2, Mathf.FloorToInt((float)(hitPoints - _target.character.hitPoints) * _abilityData.floatValue1));
				return;
			}
			int[] before = new int[_targetParty.Count];
			before[0] = _target.character.hitPoints;
			int num = 1;
			for (int i = 0; i < before.Length; i++)
			{
				if (_targetParty[i] != _target.character && _targetParty[i].characterDefinition.characterName != "Shadow Fig")
				{
					before[num++] = _targetParty[i].hitPoints;
				}
			}
			ProcessAbility();
			amountsToHeal = new int[before.Length];
			amountsToHeal[0] = before[0] - _target.character.hitPoints;
			int num2 = 1;
			for (int j = 0; j < amountsToHeal.Length; j++)
			{
				if (_targetParty[j] != _target.character && _targetParty[j].characterDefinition.characterName != "Shadow Fig")
				{
					amountsToHeal[num2] = Mathf.Max(0, before[num2] - _targetParty[j].hitPoints);
					num2++;
				}
			}
		}
		else if (stringParameter == "heal")
		{
			if (amountToHeal >= 1)
			{
				HealCaster(amountToHeal);
			}
		}
		else if (stringParameter == "heal1")
		{
			if (amountsToHeal.Length >= 1 && amountsToHeal[0] >= 1)
			{
				HealCaster(amountsToHeal[0]);
			}
		}
		else if (stringParameter == "heal2")
		{
			if (amountsToHeal.Length >= 2 && amountsToHeal[1] >= 1)
			{
				HealCaster(amountsToHeal[1]);
			}
		}
		else if (stringParameter == "heal3" && amountsToHeal.Length >= 3 && amountsToHeal[2] >= 1)
		{
			HealCaster(amountsToHeal[2]);
		}
	}

	private void HealCaster(int amount)
	{
		_caster.character.DoHeal(GetHealResult(_caster.character, _caster.character, Mathf.Max(0, amount)));
	}
}
