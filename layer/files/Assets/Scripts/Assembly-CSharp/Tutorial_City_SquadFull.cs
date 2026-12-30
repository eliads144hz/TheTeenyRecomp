using System.Collections;
using System.Diagnostics;
using UnityEngine;

// Port-only: CanRunTutorial/RunTutorial/HandleTitleScreenClosed translated from decompiled-clean (export left stubs).
public class Tutorial_City_SquadFull : TutorialBase
{
	public CityController cityController;

	public TitleScreenController titleScreenController;

	private bool isTitleScreenClosed;

	protected override bool CanRunTutorial()
	{
		return true;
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
		while (GameUI.instance.showingCinemaBars)
		{
			yield return new WaitForEndOfFrame();
		}
		while (CityReward.instance.showingRewards)
		{
			yield return new WaitForEndOfFrame();
		}
		while (cityController.pauseScreen.gameObject.activeSelf)
		{
			yield return new WaitForEndOfFrame();
		}
		while (!cityController.cityCharacter.AllowInput)
		{
			yield return new WaitForEndOfFrame();
		}
		LockCity(cityController);
		TutorialManager.ShowPopup(Language.Get("TUTORIAL_PARTYBAR_1", "TUTORIALS"), cityController.titanTowerBtnObj.transform, TutorialPopup.TailPosition.Top, new Vector3(-10f, -25f, 0f));
		yield return new WaitForTap();
		UnlockCity(cityController);
		TutorialManager.RemoveAllPopups();
	}

	private void HandleTitleScreenClosed()
	{
		titleScreenController.TitleScreenClosed -= HandleTitleScreenClosed;
		isTitleScreenClosed = true;
	}
}
