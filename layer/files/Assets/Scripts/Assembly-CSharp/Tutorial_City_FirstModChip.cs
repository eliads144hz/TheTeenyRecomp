using System.Collections;
using System.Diagnostics;
using UnityEngine;

// Port-only: CanRunTutorial/RunTutorial/HandleTitleScreenClosed translated from decompiled-clean (export left stubs).
public class Tutorial_City_FirstModChip : TutorialBase
{
	public CityController cityController;

	public TitleScreenController titleScreenController;

	private bool isTitleScreenClosed;

	protected override bool CanRunTutorial()
	{
		return Player.instance.HasItemOfType<ModChipDefinition>();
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
		while (cityController.communicator.MissionScrollerActive())
		{
			yield return new WaitForEndOfFrame();
		}
		while (cityController.pauseScreen.gameObject.activeSelf)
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
		yield return new WaitForEndOfFrame();
		LockCity(cityController);
		TutorialManager.ShowBlackFade(0.3f);
		TutorialManager.ShowHeader(Language.Get("TUTORIAL_MODCHIP1", "TUTORIALS"), 234f);
		yield return new WaitForTap();
		if (Player.instance.HasCharacterAtLevel(5))
		{
			TutorialManager.RemoveBlackFade();
			TutorialManager.RemoveHeader();
			TutorialManager.ShowPopup(Language.Get("TUTORIAL_REMOTETOWER", "TUTORIALS"), cityController.titanTowerBtnObj.transform, TutorialPopup.TailPosition.Top, new Vector3(-10f, -25f, 0f));
			while (!LoadingScreenCover.isLoading)
			{
				yield return null;
			}
			TutorialManager.RemoveAllPopups();
		}
		else
		{
			TutorialManager.ShowHeader(Language.Get("TUTORIAL_MODCHIP2B", "TUTORIALS"), 234f);
			yield return new WaitForTap();
			TutorialManager.ShowHeader(Language.Get("TUTORIAL_MODCHIP6", "TUTORIALS"), 234f);
			yield return new WaitForTap();
			TutorialManager.RemoveBlackFade();
			TutorialManager.RemoveHeader();
		}
		UnlockCity(cityController);
		Player.instance.SetTrigger("runTutorialFirstModChip");
	}

	private void HandleTitleScreenClosed()
	{
		titleScreenController.TitleScreenClosed -= HandleTitleScreenClosed;
		isTitleScreenClosed = true;
	}
}
