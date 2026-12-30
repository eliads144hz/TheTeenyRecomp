using System.Collections;
using System.Diagnostics;
using UnityEngine;

// Port-only: CanRunTutorial/RunTutorial/HandleTitleScreenClosed translated from decompiled-clean (export left stubs).
public class Tutorial_City_EnhancementUnlocked : TutorialBase
{
	public CityController cityController;

	public TitleScreenController titleScreenController;

	private bool isTitleScreenClosed;

	protected override bool CanRunTutorial()
	{
		foreach (Character character in Player.instance.characters)
		{
			if (character.level > 4)
			{
				return true;
			}
		}
		return false;
	}

	[DebuggerHidden]
	protected override IEnumerator RunTutorial()
	{
		if (cityController == null)
		{
			cityController = CityController.instance;
		}
		if (titleScreenController == null)
		{
			titleScreenController = TitleScreenController.instance;
		}
		if (titleScreenController.titleScreenActive)
		{
			titleScreenController.TitleScreenClosed += HandleTitleScreenClosed;
			while (!isTitleScreenClosed)
			{
				yield return new WaitForEndOfFrame();
			}
		}
		while (DialogueActive())
		{
			yield return new WaitForEndOfFrame();
		}
		while (CityController.instance.communicator.MissionScrollerActive())
		{
			yield return new WaitForEndOfFrame();
		}
		while (GameUI.instance.showingCinemaBars)
		{
			yield return new WaitForEndOfFrame();
		}
		while (CityReward.instance.showingRewards)
		{
			yield return new WaitForEndOfFrame();
		}
		while (!cityController.cityCharacter.AllowInput)
		{
			yield return new WaitForEndOfFrame();
		}
		LockCity(cityController);
		TutorialManager.ShowPopup(Language.Get("TUTORIAL_SHORTCUTTOWER", "TUTORIALS"), cityController.titanTowerBtnObj.transform, TutorialPopup.TailPosition.Top, new Vector3(-10f, -25f, 0f));
		while (!LoadingScreenCover.isLoading)
		{
			yield return null;
		}
		TutorialManager.RemoveAllPopups();
		UnlockCity(cityController);
		Player.instance.SetTrigger("runTutorialEnhancement");
	}

	private void HandleTitleScreenClosed()
	{
		titleScreenController.TitleScreenClosed -= HandleTitleScreenClosed;
		isTitleScreenClosed = true;
	}
}
