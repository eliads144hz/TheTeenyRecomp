using System.Collections.Generic;
using UnityEngine;

public class ShopReceipt : MonoBehaviour
{
	public Transform lineItemStartPosition;

	public GameObject figureLineItemPrefab;

	private List<GameObject> figureLineItems = new List<GameObject>();

	public void BuildReceiptWithFigures()
	{
		foreach (GameObject figureLineItem in figureLineItems)
		{
			Object.Destroy(figureLineItem);
		}
		figureLineItems.Clear();
		List<GameObject> list = ShopController.instance.figuresInCart();
		int count = list.Count;
		float num;
		float num2;
		if (count < 4)
		{
			num = 100f;
			num2 = 1f;
		}
		else if (count == 4)
		{
			num = 75f;
			num2 = 0.8f;
		}
		else
		{
			num = 58f;
			num2 = 0.65f;
		}
		Vector3 localPosition = lineItemStartPosition.localPosition;
		for (int i = 0; i < count; i++)
		{
			ShopToyBox component = list[i].GetComponent<ShopToyBox>();
			Player.instance.AddFigureToPurchaseData(ShopController.inventory.name, string.Concat(new string[5]
			{
				component.hangerRack.ToString(),
				"-",
				component.hangerNumber.ToString(),
				"-",
				component.hangerSpot.ToString()
			}));
			if (!component.isModChip)
			{
				ShopFigure figureData = component.figureData;
				GameObject gameObject = Object.Instantiate(figureLineItemPrefab);
				gameObject.GetComponent<ShopReceiptFigureLineItem>().figureIcon.SetSprite(component.charDef.portraitSprite);
				gameObject.GetComponent<ShopReceiptFigureLineItem>().figureIcon.gameObject.transform.localScale = new Vector3(num2, num2, 1f);
				gameObject.GetComponent<ShopReceiptFigureLineItem>().figureName.text = Language.Get(figureData.characterAssetNameKey, "NPCS,FIGS");
				gameObject.GetComponent<ShopReceiptFigureLineItem>().figureLvl.text = ". . . " + Language.Get("LVL", "MENUS,GUI") + " " + figureData.level.ToString();
				gameObject.transform.parent = lineItemStartPosition.parent;
				gameObject.transform.localPosition = localPosition;
				gameObject.transform.localEulerAngles = Vector3.zero;
				gameObject.SetActive(true);
				figureLineItems.Add(gameObject);
				localPosition += new Vector3(0f, 0f - num, 0f);
				Player.instance.AddCharacter(component.rolledCharacter.GetCharacterData());
				Player.instance.AddToParty(Player.instance.characters.GetLastItem());
			}
			else
			{
				GameObject gameObject2 = Object.Instantiate(figureLineItemPrefab);
				gameObject2.GetComponent<ShopReceiptFigureLineItem>().figureIcon.gameObject.SetActive(false);
				gameObject2.GetComponent<ShopReceiptFigureLineItem>().figureName.text = Language.Get(component.modchipSelectPortrait.modChip.itemNameKey, "ABILS,CHIPS,ACHVS,LDBS");
				gameObject2.GetComponent<ShopReceiptFigureLineItem>().figureLvl.text = string.Empty;
				gameObject2.GetComponent<ShopReceiptFigureLineItem>().modchipPortrait.gameObject.SetActive(true);
				gameObject2.GetComponent<ShopReceiptFigureLineItem>().modchipPortrait.gameObject.transform.localScale = new Vector3(num2, num2, num2);
				gameObject2.GetComponent<ShopReceiptFigureLineItem>().modchipPortrait.modChip = component.modchipSelectPortrait.modChip;
				gameObject2.transform.parent = lineItemStartPosition.parent;
				gameObject2.transform.localPosition = localPosition;
				gameObject2.transform.localEulerAngles = Vector3.zero;
				gameObject2.SetActive(true);
				figureLineItems.Add(gameObject2);
				localPosition += new Vector3(0f, 0f - num, 0f);
				Player.instance.AddItem(component.modchipSelectPortrait.modChip);
			}
			Player.instance.Save();
		}
	}
}
