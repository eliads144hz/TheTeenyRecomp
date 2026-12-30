using System.Collections;
using System.Diagnostics;
using UnityEngine;

// Port-only: CanRunTutorial/RunTutorial translated from decompiled-clean (export left stubs).
public class Tutorial_Shop_SquadFull : TutorialBase
{
	public ShopController shopController;

	public ShopUI shopUI;

	protected override bool CanRunTutorial()
	{
		return true;
	}

	[DebuggerHidden]
	protected override IEnumerator RunTutorial()
	{
		if (shopController == null)
		{
			shopController = ShopController.instance;
		}
		if (shopUI == null)
		{
			shopUI = ShopUI.instance;
		}
		while (DialogueActive())
		{
			yield return new WaitForEndOfFrame();
		}
		while (!shopUI.receiptGroup.activeSelf)
		{
			yield return new WaitForEndOfFrame();
		}
		yield return new WaitForSeconds(0.25f); // Port-only: the receipt slides in for 0.2 s; placing the popup at once left it below the screen
		TutorialManager.ShowPopup(Language.Get("TUTORIAL_SHIPPEDTOWER", "TUTORIALS"), shopUI.receiptTowerButton.transform, TutorialPopup.TailPosition.Bottom, new Vector3(0f, 20f, 0f));
		yield return new WaitForTap();
		TutorialManager.RemoveAllPopups();
	}
}
