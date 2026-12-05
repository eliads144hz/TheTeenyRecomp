using UnityEngine;

// Translated from decompiled-clean/RankUpAbilityButton.c (the export left an empty skeleton: the three ability medals
// of the Silkie rank-up screen kept the prefab's default icon and backing, so a medal could never show its own gold).
public class RankUpAbilityButton : MonoBehaviour
{
	public tk2dSprite backingSprite;

	public tk2dSprite backingGoldSprite;

	public tk2dSprite backingGoldWhiteSprite;

	public tk2dSprite iconSprite;

	private AbilityData _ability;

	public AbilityData ability
	{
		get
		{
			return _ability;
		}
		set
		{
			Init(value);
		}
	}

	private void Awake()
	{
	}

	public void Init(AbilityData ability)
	{
		if (ability != null)
		{
			string gold;
			if (ability.castTime > 0f)
			{
				backingSprite.SetSprite("TTG_battlebar_abilityicon_backing_cast");
				gold = "TTG_battlebar_abilityicon_backing_goldcast";
			}
			else if (ability.numChargesRequired < 1)
			{
				backingSprite.SetSprite("TTG_battlebar_abilityicon_backing");
				gold = "TTG_battlebar_abilityicon_backing_gold";
			}
			else
			{
				backingSprite.SetSprite("TTG_battlebar_abilityicon_backing_tripple");
				gold = "TTG_battlebar_abilityicon_backing_tripple_gold";
			}
			backingGoldSprite.SetSprite(gold);
			backingGoldWhiteSprite.SetSprite(gold);
		}
		if (ability == _ability)
		{
			return;
		}
		_ability = ability;
		Refresh();
	}

	private void Refresh()
	{
		if (_ability == null)
		{
			return;
		}
		int id = iconSprite.Collection.GetSpriteIdByName(_ability.iconSprite, -1);
		if (id == -1)
		{
			Debug.LogError("SetSprite - Sprite not found in collection: " + _ability.iconSprite);
		}
		else
		{
			iconSprite.spriteId = id;
		}
	}
}
