using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class AbilityButtonNumber : MonoBehaviour
{
	private static Color normal;

	private static Color bonus;

	private static Color reduced;

	private static float widthTargets3;

	private static float widthTargets2;

	private static float widthTargets1;

	public tk2dSlicedSpriteHelper backingSprite;

	public TextMeshPro mainNumberText;

	public TextMeshPro leftNumberText;

	public TextMeshPro rightNumberText;

	public TextMeshPro leftPlus;

	public TextMeshPro rightPlus;

	private List<TextMeshPro> numberTextFields;

	private bool isAbilityShiny;

	private float abilitySlotPosition;

	private AbilityData _abilityData;

	private Character _character;

	private BattleController _controller;

	public bool isBonus
	{
		get
		{
			if (_abilityData == null)
			{
				return false;
			}
			if ((_abilityData.type == AbilityType.Attack || _abilityData.type == AbilityType.Heal) && mainNumberText.color == bonus)
			{
				return true;
			}
			if (_abilityData.type == AbilityType.StatusEffect && (_abilityData.statusEffect == StatusEffectName.AttackDrone || _abilityData.statusEffect == StatusEffectName.Poison) && mainNumberText.color == bonus)
			{
				return true;
			}
			return false;
		}
	}

	public bool isReduced
	{
		get
		{
			if (_abilityData == null)
			{
				return false;
			}
			if ((_abilityData.type == AbilityType.Attack || _abilityData.type == AbilityType.Heal) && mainNumberText.color == reduced)
			{
				return true;
			}
			if (_abilityData.type == AbilityType.StatusEffect && (_abilityData.statusEffect == StatusEffectName.AttackDrone || _abilityData.statusEffect == StatusEffectName.Poison) && mainNumberText.color == reduced)
			{
				return true;
			}
			return false;
		}
	}

	static AbilityButtonNumber()
	{
		normal = Color.white;
		bonus = new Color(0.2f, 0.9372549f, 0.88235295f, 1f);
		reduced = new Color(1f, 0.2509804f, 0.2509804f, 1f);
		widthTargets3 = 62f;
		widthTargets2 = 44f;
		widthTargets1 = 26f;
	}

	private void Awake()
	{
		numberTextFields = new List<TextMeshPro>();
		numberTextFields.Add(mainNumberText);
		numberTextFields.Add(leftNumberText);
		numberTextFields.Add(rightNumberText);
	}

	public void Init(AbilityData abilityData, Character character, BattleController controller, float abilityPosition)
	{
		_abilityData = abilityData;
		_character = character;
		_controller = controller;
		isAbilityShiny = character.IsAbilityShiny(abilityData);
		abilitySlotPosition = abilityPosition;
		Refresh();
	}

	private void Refresh()
	{
		List<Character> targets = GetTargets();
		Color color = Color.white;
		int amount = 0;
		bool attackFormula = _abilityData.type == AbilityType.Attack || (_abilityData.type == AbilityType.StatusEffect && (_abilityData.statusEffect == StatusEffectName.AttackDrone || _abilityData.statusEffect == StatusEffectName.Poison));
		if (attackFormula || _abilityData.type == AbilityType.Heal)
		{
			int baseValue = (isAbilityShiny && _abilityData.shinyEffect.effectType == AbilityShinyEffectType.ModifyAbilityValues) ? _abilityData.shinyEffect.intValue1 : _abilityData.intValue1;
			int total;
			if (attackFormula)
			{
				total = Mathf.FloorToInt((float)_character.AttackAbilityPositionModified(abilitySlotPosition) * _character.attackModifier) + baseValue + _character.GetTempAttackBonusForSlotPosition(abilitySlotPosition);
			}
			else
			{
				total = _character.AttackAbilityPositionModified(abilitySlotPosition) + baseValue + _character.GetTempAttackBonusForSlotPosition(abilitySlotPosition);
			}
			amount = Mathf.Max(1, total);
			if (_character.AttackAbilityPositionModified(abilitySlotPosition) + baseValue < amount)
			{
				color = bonus;
			}
			else if (amount < _character.AttackAbilityPositionModified(abilitySlotPosition) + baseValue)
			{
				color = reduced;
			}
			else
			{
				color = normal;
			}
		}
		mainNumberText.color = color;
		leftNumberText.color = color;
		rightNumberText.color = color;
		leftPlus.color = color;
		rightPlus.color = color;
		if (targets.Count == 3)
		{
			mainNumberText.gameObject.SetActive(true);
			leftNumberText.gameObject.SetActive(true);
			rightNumberText.gameObject.SetActive(true);
			leftPlus.gameObject.SetActive(true);
			rightPlus.gameObject.SetActive(true);
			mainNumberText.transform.localPosition = new Vector3(0f, 0f, -2f);
			leftNumberText.transform.localPosition = new Vector3(-16f, 0f, -2f);
			rightNumberText.transform.localPosition = new Vector3(16f, 0f, -2f);
			leftPlus.transform.localPosition = new Vector3(-8.8f, 0f, -2f);
			rightPlus.transform.localPosition = new Vector3(8.8f, 0f, -2f);
			backingSprite.width = widthTargets3;
		}
		else if (targets.Count == 2)
		{
			mainNumberText.gameObject.SetActive(true);
			leftNumberText.gameObject.SetActive(true);
			rightNumberText.gameObject.SetActive(false);
			leftPlus.gameObject.SetActive(true);
			rightPlus.gameObject.SetActive(false);
			mainNumberText.transform.localPosition = new Vector3(8f, 0f, -2f);
			leftNumberText.transform.localPosition = new Vector3(-8f, 0f, -2f);
			leftPlus.transform.localPosition = new Vector3(0f, 0f, -2f);
			backingSprite.width = widthTargets2;
		}
		else
		{
			mainNumberText.gameObject.SetActive(true);
			leftNumberText.gameObject.SetActive(false);
			rightNumberText.gameObject.SetActive(false);
			leftPlus.gameObject.SetActive(false);
			rightPlus.gameObject.SetActive(false);
			mainNumberText.transform.localPosition = new Vector3(0f, 0f, -2f);
			backingSprite.width = widthTargets1;
		}
		RefreshNumbers(targets, amount);
	}

	private void RefreshNumbers(List<Character> targets, int totalAmount)
	{
		if (_abilityData.type == AbilityType.Attack && _abilityData.damageType == DamageType.TossObject)
		{
			for (int i = 0; i < numberTextFields.Count; i++)
			{
				numberTextFields[i].text = "?";
			}
			return;
		}
		if (targets.Count < 2)
		{
			int value = totalAmount;
			if (_abilityData.type == AbilityType.Heal)
			{
				value = Mathf.Min(_character.maxHitPoints, _character.hitPoints + totalAmount) - _character.hitPoints;
			}
			mainNumberText.text = value.ToString();
			return;
		}
		int count = targets.Count;
		int split = Mathf.FloorToInt((float)totalAmount / (float)count);
		int main = totalAmount % count + split;
		List<int> amounts = new List<int>();
		if (_abilityData.type == AbilityType.Heal)
		{
			int overflow = 0;
			for (int j = 0; j < count; j++)
			{
				Character c = targets[j];
				int healed;
				if (c == _character)
				{
					amounts.Add(Mathf.Min(c.maxHitPoints, c.hitPoints + main) - c.hitPoints);
					healed = c.hitPoints + main;
				}
				else
				{
					amounts.Add(Mathf.Min(c.maxHitPoints, c.hitPoints + split) - c.hitPoints);
					healed = c.hitPoints + split;
				}
				overflow += Mathf.Max(healed, c.maxHitPoints) - c.maxHitPoints;
			}
			while (overflow > 0)
			{
				int remaining = overflow;
				bool done = false;
				for (int k = 0; k < count; k++)
				{
					if (targets[k].hitPoints + amounts[k] < targets[k].maxHitPoints)
					{
						amounts[k] = amounts[k] + 1;
						remaining--;
						if (remaining == 0)
						{
							done = true;
							break;
						}
					}
				}
				if (done || overflow == remaining)
				{
					break;
				}
				overflow = remaining;
			}
		}
		else
		{
			for (int m = 0; m < count; m++)
			{
				amounts.Add((m != 0) ? split : main);
			}
		}
		for (int n = 0; n < count; n++)
		{
			numberTextFields[n].text = amounts[n].ToString();
		}
	}

	private List<Character> GetTargets()
	{
		List<Character> list = new List<Character>();
		if (_abilityData.targetCount == TargetCount.All)
		{
			if (_abilityData.targetType == TargetType.Enemy)
			{
				List<Character> party;
				Character current;
				if (_controller.playerParty.Contains(_character))
				{
					party = _controller.enemyParty;
					current = _controller.enemyCharacter.character;
				}
				else
				{
					party = _controller.playerParty;
					current = _controller.playerCharacter.character;
				}
				int count = party.Count;
				int index = party.IndexOf(current);
				if (index >= 0 && count > 0)
				{
					for (int i = count; i != 0; i--)
					{
						Character c = party[index];
						if (!c.isDead && (c.characterDefinition.characterName != "Shadow Fig" || c == current))
						{
							list.Add(c);
						}
						index = (index + 1 < count) ? (index + 1) : 0;
					}
				}
			}
			else if (_abilityData.targetType == TargetType.Friendly)
			{
				List<Character> party2 = (!_controller.playerParty.Contains(_character)) ? _controller.enemyParty : _controller.playerParty;
				int count2 = party2.Count;
				int index2 = party2.IndexOf(_character);
				for (int j = count2; j > 0; j--)
				{
					if (!party2[index2].isDead)
					{
						list.Add(party2[index2]);
					}
					index2 = (index2 + 1 < count2) ? (index2 + 1) : 0;
				}
			}
		}
		else if (_abilityData.targetCount == TargetCount.Self)
		{
			list.Add(_character);
		}
		else if (_abilityData.targetType == TargetType.Enemy)
		{
			list.Add((_character == _controller.playerCharacter.character) ? _controller.enemyCharacter.character : _controller.playerCharacter.character);
		}
		return list;
	}
}
