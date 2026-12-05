using TMPro;
using UnityEngine;

public class EnemyPortrait : MonoBehaviour
{
	public tk2dSprite portraitSprite;

	public TextMeshPro levelText;

	private Character _character;

	public Character character
	{
		get
		{
			return _character;
		}
		set
		{
			if (_character != value)
			{
				_character = value;
				if (value != null)
				{
					portraitSprite.SetSprite(value.characterDefinition.portraitSpriedId);
					levelText.text = Language.Get("LVL", "MENUS,GUI") + " " + _character.level;
					levelText.color = (_character.level < _character.levelTable.maxLevel) ? Color.white : TTGColors.MAX_LEVEL_TEXT_COLOR;
				}
			}
		}
	}

	public void Init(Character character)
	{
		this.character = character;
	}
}
