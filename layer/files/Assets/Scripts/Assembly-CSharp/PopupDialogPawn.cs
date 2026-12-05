using TMPro;
using UnityEngine;

public class PopupDialogPawn : PopupDialog
{
	public TextMeshPro costText;

	private int _currencyReceived;

	public int currencyReceived
	{
		get
		{
			return _currencyReceived;
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		if (Player.instance.characters.Count < 2)
		{
			headerText.text = Language.Get("HOLDIT", "MENUS,GUI");
			descriptionText.text = Language.Get("PAWNLASTFIG", "MENUS,GUI");
			confirmButton.GetComponentInChildren<tk2dAnimationAdapter>(true).color = new Color(0.5f, 0.5f, 0.5f, 1f);
			confirmButton.OnClick -= base.HandleOnConfirmClick;
		}
		else
		{
			headerText.text = Language.Get("WARNING", "MENUS,GUI");
			confirmButton.GetComponentInChildren<tk2dAnimationAdapter>(true).color = Color.white;
		}
	}

	public void InitForCharacter(Character character)
	{
		int[] costs = character.characterDefinition.shopFigureCosts;
		int cost = costs[Mathf.Min(character.level - 1, costs.Length - 1)];
		if (cost == 0)
		{
			for (int i = costs.Length - 1; i >= 0; i--)
			{
				cost = costs[i];
				if (cost != 0)
				{
					break;
				}
			}
		}
		_currencyReceived = cost / 2;
		costText.text = Mathf.Max(cost / 2, 1).ToString();
	}
}
