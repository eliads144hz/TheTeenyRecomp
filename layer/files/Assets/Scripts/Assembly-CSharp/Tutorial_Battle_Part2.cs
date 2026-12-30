using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class Tutorial_Battle_Part2 : MonoBehaviour
{
	public BattleController battleController;

	public List<string> triggersRequired;

	private PortraitSwitcher playerPortraits;

	private ActionMeter playerActionMeter;

	private Character currentCharacter;

	[DebuggerHidden]
	private IEnumerator Start()
	{
		if (Player.instance.HasTriggered("tutorialSecondBattle") || Time.frameCount == 1)
		{
			UnityEngine.Object.Destroy(this);
			yield break;
		}
		for (int i = 0; i < triggersRequired.Count; i++)
		{
			if (!Player.instance.HasTriggered(triggersRequired[i]))
			{
				yield break;
			}
		}
		battleController.pauseScreen.showHomeButton = false;
		TutorialHands tutorialHands = null;
		TutorialPopup popup = null;
		bool selectModeEntered = false;
		Action selectModeEnteredDelegate = null;
		bool characterChanged = false;
		Action<Character> characterChangedDelegate = null;
		Character storeyCurrentCharacter = null;
		Character characterBeforeSwitch = null;
		playerPortraits = battleController.playerPortraits;
		playerActionMeter = battleController.playerActionMeter;
		while (battleController.enemyCharacter == null)
		{
			yield return null;
		}
		while (!battleController.isBattleRunning)
		{
			yield return null;
		}
		battleController.BattleEnded += HandleBattleEnded;
		BattleObjectManager.instance.spawnChanceTofu = 0f;
		for (int j = 0; j < battleController.playerParty.Count; j++)
		{
			battleController.playerParty[j].luckModifier = 0f;
			battleController.playerParty[j].dodgeModifier = 0f;
		}
		for (int k = 0; k < battleController.enemyParty.Count; k++)
		{
			battleController.enemyParty[k].luckModifier = 0f;
			battleController.enemyParty[k].dodgeModifier = 0f;
		}
		playerPortraits.boxCollider2D.enabled = false;
		if (battleController.playerCharacter.characterDefinition.characterName.Equals("Robin"))
		{
			PauseManager.instance.isEnabled = false;
			Time.timeScale = 0f;
			battleController.playerActionMeter.EnableAllButtons(false);
			tutorialHands = ObjectPool.GetObjectFromResource<TutorialHands>("Prefabs/GUI/Tutorial/Tutorial_Hands_Battle", Vector3.zero, true);
			tutorialHands.gameObject.SetLayerRecursively(LayerMask.NameToLayer("UI"));
			tutorialHands.ShowArrow(playerPortraits.transform.position + new Vector3(0f, 20f, 0f), TutorialArrowDirection.Down);
			popup = ObjectPool.GetObjectFromResource<TutorialPopup>("Prefabs/GUI/Tutorial/Tutorial_PopUp_Battle", Vector3.zero, true);
			popup.gameObject.SetLayerRecursively(LayerMask.NameToLayer("UI"));
			popup.messageText.text = Language.Get("TUTORIAL_BATTLE_8", "TUTORIALS");
			popup.transform.position = playerPortraits.transform.position + new Vector3(20f, 20f, 0f);
			playerPortraits.boxCollider2D.enabled = true;
			characterBeforeSwitch = battleController.playerCharacter.character;
			selectModeEntered = false;
			selectModeEnteredDelegate = delegate
			{
				selectModeEntered = true;
				playerPortraits.SelectModeEntered -= selectModeEnteredDelegate;
			};
			playerPortraits.SelectModeEntered += selectModeEnteredDelegate;
			yield return new WaitWhile(() => !selectModeEntered);
			ObjectPool.PoolObject(tutorialHands.gameObject, false);
			ObjectPool.PoolObject(popup.gameObject, false);
			storeyCurrentCharacter = battleController.playerCharacter.character;
			EnablePortraitsForCharacter(storeyCurrentCharacter, false);
			playerPortraits.blackFade.collider2D.enabled = false;
			playerPortraits.boxCollider2D.enabled = false;
			yield return new WaitForSecondsIndependent(0.25f);
			Portrait portrait = playerPortraits.portraits.Find((Portrait obj) => obj.character != storeyCurrentCharacter && Mathf.RoundToInt(obj.alpha) == 1);
			TutorialManager.ShowTap(portrait.transform, Vector3.zero);
			characterChanged = false;
			characterChangedDelegate = delegate
			{
				characterChanged = true;
				playerPortraits.CharacterChanged -= characterChangedDelegate;
			};
			playerPortraits.CharacterChanged += characterChangedDelegate;
			while (!characterChanged)
			{
				if (characterBeforeSwitch != battleController.playerCharacter.character)
				{
					characterChanged = true;
				}
				yield return null;
			}
			TutorialManager.RemoveTutorialHands();
			battleController.playerActionMeter.EnableAllButtons(true);
			EnableAllPortraits(false);
			playerPortraits.blackFade.collider2D.enabled = true;
			PauseManager.instance.isEnabled = true;
		}
		int numAbilitiesUsed = 0;
		Action<ActionMeter, Character, AbilityData> abilityUsedDelegate = delegate
		{
			numAbilitiesUsed++;
		};
		battleController.playerActionMeter.AbilityUsed += abilityUsedDelegate;
		yield return new WaitWhile(() => numAbilitiesUsed <= 1 && battleController.playerCharacter.character.hitPoints > 10);
		battleController.playerActionMeter.AbilityUsed -= abilityUsedDelegate;
		float waitTime = 1f;
		while (true)
		{
			yield return null;
			if (battleController.waiting || battleController.playerActionMeter.isCasting || battleController.playerActionMeter.isPaused)
			{
				continue;
			}
			waitTime -= Time.deltaTime;
			if (waitTime <= 0f)
			{
				break;
			}
		}
		if (battleController.battleEnded) yield break; // Port-only: softlock guard (E3): never freeze time (or leave pause off) over the victory/defeat screen
		PauseManager.instance.isEnabled = false;
		Time.timeScale = 0f;
		battleController.playerActionMeter.EnableAllButtons(false);
		battleController.playerActionMeter.isEnabled = false;
		tutorialHands = ObjectPool.GetObjectFromResource<TutorialHands>("Prefabs/GUI/Tutorial/Tutorial_Hands_Battle", Vector3.zero, true);
		tutorialHands.gameObject.SetLayerRecursively(LayerMask.NameToLayer("UI"));
		tutorialHands.ShowArrow(playerPortraits.transform.position + new Vector3(0f, 20f, 0f), TutorialArrowDirection.Down);
		popup = ObjectPool.GetObjectFromResource<TutorialPopup>("Prefabs/GUI/Tutorial/Tutorial_PopUp_Battle", Vector3.zero, true);
		popup.gameObject.SetLayerRecursively(LayerMask.NameToLayer("UI"));
		popup.messageText.text = Language.Get("TUTORIAL_BATTLE_8", "TUTORIALS");
		popup.transform.position = playerPortraits.transform.position + new Vector3(20f, 20f, 0f);
		playerPortraits.boxCollider2D.enabled = true;
		characterBeforeSwitch = battleController.playerCharacter.character;
		selectModeEntered = false;
		selectModeEnteredDelegate = delegate
		{
			selectModeEntered = true;
			playerPortraits.SelectModeEntered -= selectModeEnteredDelegate;
		};
		playerPortraits.SelectModeEntered += selectModeEnteredDelegate;
		yield return new WaitWhile(() => !selectModeEntered);
		ObjectPool.PoolObject(tutorialHands.gameObject, false);
		ObjectPool.PoolObject(popup.gameObject, false);
		storeyCurrentCharacter = battleController.playerCharacter.character;
		EnablePortraitsForCharacter(storeyCurrentCharacter, false);
		playerPortraits.blackFade.collider2D.enabled = false;
		playerPortraits.boxCollider2D.enabled = false;
		yield return new WaitForSecondsIndependent(0.25f);
		Portrait portrait2 = playerPortraits.portraits.Find((Portrait obj) => obj.character != storeyCurrentCharacter && Mathf.RoundToInt(obj.alpha) == 1);
		TutorialManager.ShowTap(portrait2.transform, Vector3.zero);
		characterChanged = false;
		characterChangedDelegate = delegate
		{
			characterChanged = true;
			playerPortraits.CharacterChanged -= characterChangedDelegate;
		};
		playerPortraits.CharacterChanged += characterChangedDelegate;
		while (!characterChanged)
		{
			if (characterBeforeSwitch != battleController.playerCharacter.character)
			{
				characterChanged = true;
			}
			yield return null;
		}
		TutorialManager.RemoveTutorialHands();
		battleController.playerActionMeter.EnableAllButtons(true);
		battleController.playerActionMeter.isEnabled = true;
		EnableAllPortraits(false);
		playerPortraits.blackFade.collider2D.enabled = true;
		yield return new WaitWhile(() => battleController.waiting);
		if (battleController.battleEnded) yield break; // Port-only: softlock guard (E3): never freeze time (or leave pause off) over the victory/defeat screen
		Time.timeScale = 0f;
		Vector3 position = battleController.playerActionMeter.fillSprite.transform.position + new Vector3(battleController.playerActionMeter.fillSprite.width, 0f, 0f);
		popup = ObjectPool.GetObjectFromResource<TutorialPopup>("Prefabs/GUI/Tutorial/Tutorial_PopUp_Battle", Vector3.zero, true);
		popup.gameObject.SetLayerRecursively(LayerMask.NameToLayer("UI"));
		popup.messageText.text = Language.Get("TUTORIAL_BATTLE_11", "TUTORIALS");
		popup.transform.position = position + new Vector3(0f, 10f, 0f);
		do
		{
			yield return null;
		}
		while (!(PortPointer.MouseDown() || PortKeys.ConfirmDown())); // Port-only: PortPointer + Enter/Space/pad A (PortKeys.Confirm) instead of raw Input
		ObjectPool.PoolObject(popup.gameObject, false);
		Time.timeScale = 1f;
		PauseManager.instance.isEnabled = true;
		battleController.playerActionMeter.abilityButtons[1].boxCollider2D.enabled = false;
		AbilityButton abilityButton = battleController.playerActionMeter.abilityButtons[0];
		while (!abilityButton.isActivated)
		{
			yield return null;
		}
		battleController.enemyActionMeter.GetComponent<PlayerAI>().isEnabled = false;
		tutorialHands = ObjectPool.GetObjectFromResource<TutorialHands>("Prefabs/GUI/Tutorial/Tutorial_Hands_Battle", Vector3.zero, true);
		tutorialHands.gameObject.SetLayerRecursively(LayerMask.NameToLayer("UI"));
		tutorialHands.ShowArrow(abilityButton.uiItem.transform.position + new Vector3(0f, 20f, 0f), TutorialArrowDirection.Down);
		bool abilityUsed = false;
		Action<ActionMeter, Character, AbilityData> abilityUsedDelegate2 = null;
		abilityUsedDelegate2 = delegate
		{
			abilityUsed = true;
			battleController.playerActionMeter.AbilityUsed -= abilityUsedDelegate2;
		};
		battleController.playerActionMeter.AbilityUsed += abilityUsedDelegate2;
		yield return new WaitWhile(() => !abilityUsed);
		ObjectPool.PoolObject(tutorialHands.gameObject, false);
		battleController.playerActionMeter.EnableAllButtons(false);
		yield return new WaitWhile(() => battleController.waiting);
		if (battleController.battleEnded) yield break; // Port-only: softlock guard (E3): never freeze time (or leave pause off) over the victory/defeat screen
		PauseManager.instance.isEnabled = false;
		Time.timeScale = 0f;
		tutorialHands = ObjectPool.GetObjectFromResource<TutorialHands>("Prefabs/GUI/Tutorial/Tutorial_Hands_Battle", Vector3.zero, true);
		tutorialHands.gameObject.SetLayerRecursively(LayerMask.NameToLayer("UI"));
		tutorialHands.ShowArrow(playerPortraits.transform.position + new Vector3(0f, 20f, 0f), TutorialArrowDirection.Down);
		popup = ObjectPool.GetObjectFromResource<TutorialPopup>("Prefabs/GUI/Tutorial/Tutorial_PopUp_Battle", Vector3.zero, true);
		popup.gameObject.SetLayerRecursively(LayerMask.NameToLayer("UI"));
		popup.messageText.text = Language.Get("TUTORIAL_BATTLE_12", "TUTORIALS");
		popup.transform.position = playerPortraits.transform.position + new Vector3(20f, 20f, 0f);
		playerPortraits.boxCollider2D.enabled = true;
		characterBeforeSwitch = battleController.playerCharacter.character;
		selectModeEntered = false;
		selectModeEnteredDelegate = delegate
		{
			selectModeEntered = true;
			playerPortraits.SelectModeEntered -= selectModeEnteredDelegate;
		};
		playerPortraits.SelectModeEntered += selectModeEnteredDelegate;
		yield return new WaitWhile(() => !selectModeEntered);
		ObjectPool.PoolObject(tutorialHands.gameObject, false);
		ObjectPool.PoolObject(popup.gameObject, false);
		storeyCurrentCharacter = battleController.playerCharacter.character;
		EnablePortraitsForCharacter(storeyCurrentCharacter, false);
		playerPortraits.blackFade.collider2D.enabled = false;
		playerPortraits.boxCollider2D.enabled = false;
		characterChanged = false;
		characterChangedDelegate = delegate
		{
			characterChanged = true;
			playerPortraits.CharacterChanged -= characterChangedDelegate;
		};
		playerPortraits.CharacterChanged += characterChangedDelegate;
		while (!characterChanged)
		{
			if (characterBeforeSwitch != battleController.playerCharacter.character)
			{
				characterChanged = true;
			}
			yield return null;
		}
		battleController.playerActionMeter.EnableAllButtons(true);
		EnableAllPortraits(false);
		playerPortraits.blackFade.collider2D.enabled = true;
		yield return new WaitWhile(() => battleController.waiting);
		if (battleController.battleEnded) yield break; // Port-only: softlock guard (E3): never freeze time (or leave pause off) over the victory/defeat screen
		Time.timeScale = 0f;
		abilityButton = battleController.playerActionMeter.abilityButtons.Find((AbilityButton obj) => obj.abilityData != null && obj.abilityData.type == AbilityType.Attack);
		popup = ObjectPool.GetObjectFromResource<TutorialPopup>("Prefabs/GUI/Tutorial/Tutorial_PopUp_Battle", Vector3.zero, true);
		popup.gameObject.SetLayerRecursively(LayerMask.NameToLayer("UI"));
		popup.messageText.text = string.Format(Language.Get("TUTORIAL_BATTLE_13", "TUTORIALS"), battleController.playerCharacter.characterDefinition.characterName);
		popup.transform.position = abilityButton.abilityButtonNumber.transform.position + new Vector3(7f, 12f, 0f);
		do
		{
			yield return null;
		}
		while (!(PortPointer.MouseDown() || PortKeys.ConfirmDown())); // Port-only: PortPointer + Enter/Space/pad A (PortKeys.Confirm) instead of raw Input
		ObjectPool.PoolObject(popup.gameObject, false);
		Time.timeScale = 1f;
		PauseManager.instance.isEnabled = true;
		playerPortraits.boxCollider2D.enabled = true;
		BattleObjectManager.instance.ResetSpawnChances();
		battleController.enemyActionMeter.GetComponent<PlayerAI>().isEnabled = true;
		playerActionMeter.CharacterChanged += HandlePlayerCharacterChanged;
		HandlePlayerCharacterChanged();
	}

	private void HandlePlayerCharacterChanged()
	{
		if (currentCharacter != null)
		{
			currentCharacter.UpdatedCharacter -= HandlePlayerCharacterUpdated;
		}
		currentCharacter = playerActionMeter.character.character;
		if (currentCharacter != null)
		{
			currentCharacter.UpdatedCharacter += HandlePlayerCharacterUpdated;
			HandlePlayerCharacterUpdated(currentCharacter);
		}
	}

	private void HandlePlayerCharacterUpdated(Character character)
	{
		battleController.enemyActionMeter.GetComponent<PlayerAI>().isEnabled = battleController.numAliveInPlayerParty != 1 || character.hitPoints >= 11;
	}

	private Portrait GetPortraitForCharacter(Character character)
	{
		for (int i = 0; i < playerPortraits.portraits.Count; i++)
		{
			if (playerPortraits.portraits[i].character == character)
			{
				return playerPortraits.portraits[i];
			}
		}
		return null;
	}

	private void EnablePortraitsForCharacter(Character character, bool enable = true)
	{
		for (int i = 0; i < playerPortraits.portraits.Count; i++)
		{
			if (playerPortraits.portraits[i].character == character)
			{
				playerPortraits.portraits[i].uiItemCollider.enabled = enable;
			}
		}
	}

	private void EnableAllPortraits(bool enable = true)
	{
		for (int i = 0; i < playerPortraits.portraits.Count; i++)
		{
			playerPortraits.portraits[i].uiItemCollider.enabled = enable;
		}
	}

	private void HandleBattleEnded()
	{
		battleController.BattleEnded -= HandleBattleEnded;
		for (int i = 0; i < battleController.playerParty.Count; i++)
		{
			battleController.playerParty[i].luckModifier = 0f;
			battleController.playerParty[i].dodgeModifier = 0f;
		}
		for (int j = 0; j < battleController.enemyParty.Count; j++)
		{
			battleController.enemyParty[j].luckModifier = 0f;
			battleController.enemyParty[j].dodgeModifier = 0f;
		}
		playerActionMeter.CharacterChanged -= HandlePlayerCharacterChanged;
		if (currentCharacter != null)
		{
			currentCharacter.UpdatedCharacter -= HandlePlayerCharacterUpdated;
		}
		Player.instance.SetTrigger("tutorialSecondBattle");
		Player.instance.UnsetTrigger("runBattleTutorials");
	}
}
