using System.Collections;
using System.Diagnostics;
using UnityEngine;

// Port-only: CanRunTutorial/RunTutorial translated from decompiled-clean (export left stubs).
public class Tutorial_TitanTower_Enhancement : TutorialBase
{
	public TitanTowerController titanTowerController;

	private CharacterSelect characterSelect;

	private CharacterView characterView;

	private CombineScreen combineScreen;

	protected override bool CanRunTutorial()
	{
		foreach (Character character in Player.instance.characters)
		{
			if (character.level > 4 && character.shinyRank != 3)
			{
				return true;
			}
		}
		return false;
	}

	private void SetPaging(PageController pages, bool enable)
	{
		pages.dotNavigationEnabled = enable;
		pages.dragEnabled = enable;
		pages.dragNavigationEnabled = enable;
		pages.portraitSelectionEnabled = enable;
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
		combineScreen = titanTowerController.combineScreen;
		combineScreen.showWarning = false;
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
		Character character = pages.filteredCharacters.Find((Character obj) => obj.level >= 5 && obj.shinyRank != 3);
		Page page = null;
		if (character != null)
		{
			pages.GoToPageWithCharacter(character);
			yield return new WaitForSeconds(0.3f);
			pages.portraitSelectionEnabled = true;
			page = pages.GetPageWithCharacter(character);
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
			characterView.EnableButtons(false);
			characterView.combineButton.uiItem.enabled = true;
			yield return new WaitForSeconds(0.3f);
			TutorialManager.ShowPopup(Language.Get("TUTORIAL_ENHANCE1", "TUTORIALS"), characterView.combineButton.transform, TutorialPopup.TailPosition.Top, new Vector3(0f, -25f, 0f));
			while (!combineScreen.gameObject.activeSelf)
			{
				yield return null;
			}
			TutorialManager.RemoveAllPopups();
			characterView.EnableButtons(true);
			SetPaging(combineScreen.pageController, false);
			combineScreen.EnableSortButtons(false);
			combineScreen.slotCharButton.enabled = false;
			combineScreen.silkieButton.enabled = false;
			yield return new WaitForSeconds(0.3f);
			TutorialManager.ShowBlackFade(0.3f);
			TutorialManager.ShowHeader(Language.Get("TUTORIAL_ENHANCE2B", "TUTORIALS"), 234f);
			do
			{
				yield return null;
			}
			while (!(PortPointer.MouseDown() || PortKeys.ConfirmDown())); // Port-only: PortPointer + Enter/Space/pad A (PortKeys.Confirm) instead of raw Input
			TutorialManager.ShowHeader(Language.Get("TUTORIAL_ENHANCE2", "TUTORIALS"), 234f);
			do
			{
				yield return null;
			}
			while (!(PortPointer.MouseDown() || PortKeys.ConfirmDown())); // Port-only: PortPointer + Enter/Space/pad A (PortKeys.Confirm) instead of raw Input
			TutorialManager.RemoveBlackFade();
			TutorialManager.RemoveHeader();
			// The tutorial gives the player a level-1 figure (uid 0) to feed.
			Player.instance.AddCharacter(GameManager.instance.characterDatabase.GetCharacter(0), 1);
			Character testFigure = Player.instance.characters.GetLastItem();
			combineScreen.pageController.GoToPageWithCharacter(testFigure);
			yield return new WaitForSeconds(0.3f);
			combineScreen.pageController.portraitSelectionEnabled = true;
			page = combineScreen.pageController.GetPageWithCharacter(testFigure);
			for (int k = 0; k < page.items.Count; k++)
			{
				if (page.items[k].character == testFigure)
				{
					portrait = page.items[k];
				}
				else
				{
					page.items[k].uiItem.enabled = false;
				}
			}
			TutorialManager.ShowPopup(Language.Get("TUTORIAL_ENHANCE3", "TUTORIALS"), portrait.transform, TutorialPopup.TailPosition.Bottom, new Vector3(0f, 25f, 0f));
			while (combineScreen.childCombineCharacter == null)
			{
				yield return null;
			}
			TutorialManager.RemoveAllPopups();
			TutorialManager.ShowArrow(combineScreen.feedButton.transform, TutorialArrowDirection.Up, new Vector3(0f, -15f, 0f));
			while (combineScreen.feedButton.gameObject.activeSelf)
			{
				yield return null;
			}
			TutorialManager.RemoveArrow();
			while (!combineScreen.backButton.enabled)
			{
				yield return null;
			}
			combineScreen.backButton.enabled = false;
			SetPaging(combineScreen.pageController, false);
			combineScreen.EnableSortButtons(false);
			combineScreen.slotCharButton.enabled = false;
			yield return new WaitForSeconds(1f);
			TutorialManager.ShowPopup(Language.Get("TUTORIAL_ENHANCE4", "TUTORIALS"), combineScreen.currentShininess.transform, TutorialPopup.TailPosition.Top, new Vector3(combineScreen.currentShininess.dimensions.x, -8f, 0f));
			do
			{
				yield return null;
			}
			while (!(PortPointer.MouseDown() || PortKeys.ConfirmDown())); // Port-only: PortPointer + Enter/Space/pad A (PortKeys.Confirm) instead of raw Input
			TutorialManager.RemoveAllPopups();
			combineScreen.silkieButton.enabled = true;
			TutorialManager.ShowPopup(Language.Get("TUTORIAL_ENHANCE5", "TUTORIALS"), combineScreen.silkieAnimator.transform, TutorialPopup.TailPosition.Top, new Vector3(0f, -50f, 0f));
			TutorialManager.ShowTap(combineScreen.silkieButton.transform, new Vector3(0f, -20f, 0f));
			while (combineScreen.silkieCheatSheet == null)
			{
				yield return null;
			}
			TutorialManager.RemoveAllPopups();
			TutorialManager.RemoveTutorialHands();
			while (combineScreen.silkieCheatSheet != null)
			{
				yield return null;
			}
			TutorialManager.ShowBlackFade(0.3f);
			TutorialManager.ShowHeader(Language.Get("TUTORIAL_ENHANCE6B", "TUTORIALS"), 234f);
			do
			{
				yield return null;
			}
			while (!(PortPointer.MouseDown() || PortKeys.ConfirmDown())); // Port-only: PortPointer + Enter/Space/pad A (PortKeys.Confirm) instead of raw Input
			TutorialManager.ShowHeader(Language.Get("TUTORIAL_ENHANCE8", "TUTORIALS"), 234f);
			do
			{
				yield return null;
			}
			while (!(PortPointer.MouseDown() || PortKeys.ConfirmDown())); // Port-only: PortPointer + Enter/Space/pad A (PortKeys.Confirm) instead of raw Input
			TutorialManager.RemoveBlackFade();
			TutorialManager.RemoveHeader();
			for (int l = 0; l < page.items.Count; l++)
			{
				page.items[l].uiItem.enabled = true;
			}
		}
		combineScreen.showWarning = true;
		combineScreen.backButton.enabled = true;
		SetPaging(combineScreen.pageController, true);
		combineScreen.EnableSortButtons(true);
		combineScreen.slotCharButton.enabled = true;
		titanTowerController.mySquad.EnableSlotButtons(true);
		// Port-only: the binary never re-enables the tower exit here (the ModChip tutorial does); without it the player cannot leave the tower.
		titanTowerController.exitButton.enabled = true;
	}
}
