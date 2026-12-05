using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Port-only: translated from decompiled-clean/SilkieCheatSheet.c (the export left empty bodies, so the bubble kept the
// prefab's placeholder portrait/class icons instead of the shown figure, its class and the five other classes).
public class SilkieCheatSheet : MonoBehaviour, IPoolable
{
	public tk2dSprite largePortraitSprite;

	public tk2dSprite smallPortraitSprite;

	public tk2dSprite classIconSprite;

	public TextMeshPro toEnhanceText;

	public TextMeshPro feedMeText;

	public GameObject questionMarkObj;

	public GameObject enhanceTable;

	public tk2dSprite[] remainingClassIconSprites = new tk2dSprite[5];

	private Character _character;

	public Character character
	{
		get
		{
			return _character;
		}
		set
		{
			Init(value);
		}
	}

	public void Init(Character character)
	{
		if (_character == character)
		{
			return;
		}
		_character = character;
		Refresh();
	}

	private void Refresh()
	{
		if (_character == null)
		{
			return;
		}
		largePortraitSprite.SetSprite(_character.characterDefinition.portraitSprite);
		smallPortraitSprite.SetSprite(_character.characterDefinition.portraitSprite);
		CharacterClass characterClass = _character.characterDefinition.characterClass;
		if ((int)characterClass == 6)
		{
			questionMarkObj.SetActive(true);
			enhanceTable.SetActive(false);
			return;
		}
		questionMarkObj.SetActive(false);
		enhanceTable.SetActive(true);
		classIconSprite.SetSprite(ClassBonusBox.classIconSpriteNames[characterClass]);
		Dictionary<CharacterClass, string> others = new Dictionary<CharacterClass, string>(ClassBonusBox.classIconSpriteNames);
		others.Remove(characterClass);
		List<string> names = new List<string>(others.Values);
		for (int i = 0; i < remainingClassIconSprites.Length; i++)
		{
			remainingClassIconSprites[i].SetSprite(names[0]);
			names.RemoveAt(0);
		}
	}

	public void ResetObject()
	{
		base.transform.localScale = Vector3.one;
	}
}
