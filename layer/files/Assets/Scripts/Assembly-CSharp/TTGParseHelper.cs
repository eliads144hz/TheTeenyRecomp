using System.Text.RegularExpressions;
using UnityEngine;

public static class TTGParseHelper
{
	public static string GetAbilityEffectText(AbilityData ability, Character character)
	{
		string text = Language.Get(ability.effectDescriptionKey, "ABILS,CHIPS,ACHVS,LDBS").Trim();
		int count = Regex.Matches(text, "{[0-9]}").Count;
		if (count > 0)
		{
			object[] array = new object[count];
			for (int i = 0; i < count; i++)
			{
				AbilitySlot abilitySlot = character.GetAbilitySlot(ability);
				int value;
				switch (ability.type)
				{
				case AbilityType.Attack:
				{
					int num = ability.damage;
					if (character != null)
					{
						num = Mathf.Max(1, Mathf.FloorToInt((float)character.AttackAbilityPositionModified((float)abilitySlot.position) * character.attackModifier) + num + character.GetTempAttackBonusForSlotPosition((float)abilitySlot.position));
					}
					array[i] = num;
					if (i == 1 && ability.damageType == DamageType.LifeSteal)
					{
						array[i] = Mathf.Max(ability.minLifeSteal, Mathf.FloorToInt((float)num * ability.lifeStealPercent));
					}
					continue;
				}
				case AbilityType.BuffOrDebuff:
					value = ability.bonus;
					if (ability.statType == CharacterStatType.Attack)
					{
						value = ((value >= 1) ? (ability.bonus + abilitySlot.positionMultiplier * character.baseAttack) : (Mathf.FloorToInt((float)abilitySlot.positionMultiplier * (float)character.baseAttack * 0.5f) - ability.bonus));
						array[i] = value;
						continue;
					}
					break;
				case AbilityType.StatusEffect:
					if (ability.statusEffect != StatusEffectName.TeamStatBuff)
					{
						continue;
					}
					value = ability.intValue1;
					if (ability.statType == CharacterStatType.Attack)
					{
						value = ((value >= 1) ? (ability.intValue1 + abilitySlot.positionMultiplier * character.baseAttack) : (Mathf.FloorToInt((float)abilitySlot.positionMultiplier * (float)character.baseAttack * 0.5f) - ability.intValue1));
						array[i] = value;
						continue;
					}
					break;
				case AbilityType.ActionMeter:
					if (ability.actionMeterEffect != ActionMeterEffect.Fill)
					{
						continue;
					}
					value = ability.GetHealthCost(character);
					break;
				case AbilityType.Heal:
					value = ability.healAmount;
					break;
				default:
					continue;
				}
				array[i] = Mathf.Abs(value);
			}
			text = string.Format(text, array);
		}
		return text;
	}

	public static string GetShinyEffectDescription(AbilityData ability)
	{
		string text = Language.Get(ability.shinyEffectDescriptionKey, "ABILS,CHIPS,ACHVS,LDBS").Trim();
		int count = Regex.Matches(text, "{[0-9]}").Count;
		if (count > 0)
		{
			AbilityShinyEffect shinyEffect = ability.shinyEffect;
			object[] array = new object[count];
			for (int i = 0; i < count; i++)
			{
				if (shinyEffect.effectType == AbilityShinyEffectType.AddStatusEffect)
				{
					if (shinyEffect.statusEffect == StatusEffectName.ActionMeterDepleter)
					{
						array[i] = Mathf.RoundToInt(shinyEffect.statusEffectData.floatValue1 * 100f) + "%";
					}
				}
				else
				{
					if (shinyEffect.effectType != AbilityShinyEffectType.ModifyAbilityValues)
					{
						continue;
					}
					switch (ability.type)
					{
					case AbilityType.Attack:
					case AbilityType.Heal:
						array[i] = Mathf.Abs(shinyEffect.intValue1 - ability.intValue1);
						break;
					case AbilityType.StatusEffect:
						if (ability.statusEffect == StatusEffectName.AttackDrone)
						{
							if (ability.intValue1 != shinyEffect.intValue1)
							{
								array[i] = Mathf.Abs(shinyEffect.intValue1 - ability.intValue1);
							}
						}
						else if (ability.statusEffect == StatusEffectName.Poison)
						{
							if (ability.floatValue1 != shinyEffect.floatValue1)
							{
								array[i] = Mathf.Abs(shinyEffect.floatValue1 - ability.floatValue1);
							}
							else if (ability.intValue1 != shinyEffect.intValue1)
							{
								array[i] = Mathf.Abs(shinyEffect.intValue1 - ability.intValue1);
							}
							else if (ability.floatValue2 != shinyEffect.floatValue2)
							{
								array[i] = Mathf.Abs(shinyEffect.floatValue2 - ability.floatValue2);
							}
						}
						break;
					}
				}
			}
			text = string.Format(text, array);
		}
		return text;
	}

	public static string GetModChipDescription(ModChipDefinition modChip)
	{
		string text = Language.Get(modChip.itemDescriptionKey, "ABILS,CHIPS,ACHVS,LDBS").Trim();
		int num = text.Split('{').Length - 1;
		if (num > 0)
		{
			string[] array = new string[num];
			int count = modChip.effects.Count;
			int num2 = 0;
			for (int i = 0; i < count; i++)
			{
				ModChipEffect modChipEffect = modChip.effects.Find((ModChipEffect x) => x.effectOrderIntVal == i || x.effectOrderFloatVal == i);
				if (modChipEffect == null)
				{
					continue;
				}
				string text2 = string.Empty;
				bool flag = modChipEffect.effectType != ModChipEffectType.StatMultiplier && modChipEffect.effectType != ModChipEffectType.CastTimeMultiplier;
				if (modChipEffect.effectOrderIntVal == i)
				{
					text2 = ((!flag) ? ((modChipEffect.intValue * 100).ToString() + "%") : modChipEffect.intValue.ToString());
				}
				else if (modChipEffect.effectOrderFloatVal == i)
				{
					text2 = ((!flag) ? ((modChipEffect.floatValue * 100f).ToString() + "%") : modChipEffect.floatValue.ToString());
				}
				if (!string.IsNullOrEmpty(text2))
				{
					array[num2++] = text2;
				}
			}
			text = string.Format(text, array);
		}
		return text;
	}
}
