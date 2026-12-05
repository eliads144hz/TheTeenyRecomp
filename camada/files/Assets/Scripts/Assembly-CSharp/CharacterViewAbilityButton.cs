using UnityEngine;

public class CharacterViewAbilityButton : MonoBehaviour
{
	public tk2dUIItem uiItem;

	public tk2dSprite backingSprite;

	public tk2dSprite iconSprite;

	public tk2dSprite lockSprite;

	private AbilityData _ability;

	public AbilityData ability
	{
		get
		{
			return _ability;
		}
		set
		{
			if (value != _ability)
			{
				_ability = value;
				Refresh();
			}
		}
	}

	private void Awake()
	{
		Refresh();
	}

	public void Init(AbilityData ability, bool isShiny = false)
	{
		string spriteName;
		if (ability == null)
		{
			spriteName = "TTG_battlebar_abilityicon_backing";
		}
		else if (ability.castTime <= 0f)
		{
			spriteName = ((ability.numChargesRequired < 1) ? "TTG_battlebar_abilityicon_backing" : "TTG_battlebar_abilityicon_backing_tripple") + (isShiny ? "_gold" : string.Empty);
		}
		else
		{
			spriteName = "TTG_battlebar_abilityicon_backing_" + (isShiny ? "goldcast" : "cast");
		}
		backingSprite.SetSprite(spriteName);
		this.ability = ability;
	}

	private void Refresh()
	{
		if (_ability != null)
		{
			iconSprite.gameObject.SetActive(true);
			iconSprite.SetSprite(_ability.iconSpriteId);
			lockSprite.gameObject.SetActive(false);
		}
		else
		{
			iconSprite.gameObject.SetActive(false);
			lockSprite.gameObject.SetActive(true);
		}
	}
}
