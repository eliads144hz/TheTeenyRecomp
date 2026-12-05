using UnityEngine;
public class PlayerAI_HoodedHood : PlayerAI
{
	private Character hoodedHood;

	protected override void Awake()
	{
		base.Awake();
		swapChance = 1f;
	}

	protected override void Start()
	{
		base.Start();
		hoodedHood = party.Find((Character obj) => obj.characterDefinition.characterName == "The Hooded Hood");
		if (hoodedHood != null)
		{
			hoodedHood.Death += HandleDeath;
		}
	}

	private void OnDestroy()
	{
		if (hoodedHood != null)
		{
			hoodedHood.Death -= HandleDeath;
		}
	}

	private void HandleDeath()
	{
		hoodedHood.Death -= HandleDeath;
		for (int i = 0; i < party.Count; i++)
		{
			if (party[i] != hoodedHood)
			{
				party[i].DoDamage(new DamageResult(party[i].hitPoints, ImpactType.None, true));
			}
		}
	}

	protected override bool CheckForSwap()
	{
		if (character.characterDefinition.characterName == "Shadow Fig")
		{
			return false;
		}
		if (!portraits.isEnabled || numAbilitiesToSwapCount < numAbilitiesToSwap || swapChance < Random.value)
		{
			return false;
		}
		Character swapCharacter = GetSwapCharacter();
		if (swapCharacter == null)
		{
			return false;
		}
		portraits.SelectCharacter(swapCharacter, false);
		return true;
	}
}
