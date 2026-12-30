using System.Collections;
using System.Diagnostics;
using UnityEngine;

// Port-only: CanRunTutorial/RunTutorial translated from decompiled-clean (export left stubs).
public class Tutorial_TitanTower_ModChip : TutorialBase
{
	public TitanTowerController titanTowerController;

	private CharacterSelect characterSelect;

	private CharacterView characterView;

	private ModChipScreen modChipScreen;

	protected override bool CanRunTutorial()
	{
		foreach (Character character in Player.instance.characters)
		{
			if (character.level > 4 && character.modChipUnlocked)
			{
				return true;
			}
		}
		return false;
	}

	[DebuggerHidden]
	protected override IEnumerator RunTutorial()
	{
		if (titanTowerController == null)
		{
			titanTowerController = TitanTowerController.instance;
		}
		characterSelect = titanTowerController.characterSelect;
		characterView = titanTowerController.characterView;
		modChipScreen = titanTowerController.modChipScreen;
		if (titanTowerController.topMenu.activeSelf)
		{
			titanTowerController.libraryButton.enabled = false;
			titanTowerController.awardsButton.enabled = false;
			titanTowerController.exitButton.enabled = false;
			while (titanTowerController.topMenuAnimator.IsPlaying())
			{
				yield return null;
			}
			TutorialManager.ShowPopup(Language.Get("TUTORIAL_MANAGEFIGS", "TUTORIALS"), titanTowerController.toyboxButton.transform, TutorialPopup.TailPosition.Top, new Vector3(20f, -30f, 0f));
			while (!titanTowerController.characterSelect.gameObject.activeSelf)
			{
				yield return null;
			}
			TutorialManager.RemoveAllPopups();
			titanTowerController.libraryButton.enabled = true;
			titanTowerController.awardsButton.enabled = true;
			PageController pages = characterSelect.pageController;
			characterSelect.EnableFilterButtons(false);
			characterSelect.EnableSortButtons(false);
			pages.dragEnabled = false;
			pages.dragNavigationEnabled = false;
			pages.dotNavigationEnabled = false;
			pages.portraitSelectionEnabled = false;
			titanTowerController.mySquad.EnableSlotButtons(false);
			yield return new WaitForSeconds(0.3f);
			Character character = pages.filteredCharacters.Find((Character obj) => obj.level > 4);
			if (character != null)
			{
				pages.GoToPageWithCharacter(character);
				yield return new WaitForSeconds(0.3f);
				pages.portraitSelectionEnabled = true;
				Page page = pages.GetPageWithCharacter(character);
				CharacterSelectPortrait portrait = null;
				TutorialPopup.TailPosition tailPosition = TutorialPopup.TailPosition.Bottom;
				Vector3 offset = Vector3.zero;
				for (int i = 0; i < page.items.Count; i++)
				{
					if (page.items[i].character == character)
					{
						portrait = page.items[i];
						tailPosition = (i < 6) ? TutorialPopup.TailPosition.Top : TutorialPopup.TailPosition.Bottom;
						offset = new Vector3(0f, (i < 6) ? -25f : 25f, 0f);
					}
					else
					{
						page.items[i].uiItem.enabled = false;
					}
				}
				TutorialManager.ShowPopup(Language.Get("TUTORIAL_VIEWINFO", "TUTORIALS"), portrait.transform, tailPosition, offset);
				while (!characterView.gameObject.activeSelf)
				{
					yield return null;
				}
				TutorialManager.RemoveAllPopups();
				for (int j = 0; j < page.items.Count; j++)
				{
					page.items[j].uiItem.enabled = true;
				}
				characterSelect.EnableFilterButtons(true);
				characterSelect.EnableSortButtons(true);
				pages.dragEnabled = true;
				pages.dragNavigationEnabled = true;
				pages.dotNavigationEnabled = true;
			}
		}
		else
		{
			// Started while a figure's page is already open (the top menu is hidden).
			while (!characterView.gameObject.activeSelf)
			{
				yield return null;
			}
			titanTowerController.exitButton.enabled = false;
		}
		characterView.EnableButtons(false);
		characterView.modChipButton.uiItem.enabled = true;
		yield return new WaitForSeconds(0.3f);
		TutorialManager.ShowPopup(Language.Get("TUTORIAL_MODCHIP3", "TUTORIALS"), characterView.modChipButton.transform, TutorialPopup.TailPosition.Top, new Vector3(0f, -25f, 0f));
		while (!modChipScreen.gameObject.activeSelf)
		{
			yield return null;
		}
		TutorialManager.RemoveAllPopups();
		characterView.EnableButtons(true);
		modChipScreen.modChipSelector.uiItem.enabled = false;
		yield return new WaitForSeconds(0.3f);
		TutorialManager.ShowBlackFade(0.3f);
		TutorialManager.ShowHeader(Language.Get("TUTORIAL_MODCHIP4B", "TUTORIALS"));
		do
		{
			yield return null;
		}
		while (!(PortPointer.MouseDown() || PortKeys.ConfirmDown())); // Port-only: PortPointer + Enter/Space/pad A (PortKeys.Confirm) instead of raw Input
		TutorialManager.ShowHeader(Language.Get("TUTORIAL_MODCHIP5", "TUTORIALS"));
		do
		{
			yield return null;
		}
		while (!(PortPointer.MouseDown() || PortKeys.ConfirmDown())); // Port-only: PortPointer + Enter/Space/pad A (PortKeys.Confirm) instead of raw Input
		TutorialManager.RemoveBlackFade();
		TutorialManager.RemoveHeader();
		titanTowerController.exitButton.enabled = true;
		modChipScreen.modChipSelector.uiItem.enabled = true;
		titanTowerController.mySquad.EnableSlotButtons(true);
	}
}
