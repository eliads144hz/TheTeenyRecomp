using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using DG.Tweening;
using UnityEngine;

public class Tutorial_Battle_Part1 : MonoBehaviour
{
	public BattleController battleController;

	public List<string> triggersRequired;

	private Character playerCharacter;

	[DebuggerHidden]
	private IEnumerator Start()
	{
		if (Player.instance.HasTriggered("tutorialFirstBattle") || Time.frameCount == 1)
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
		while (battleController.enemyCharacter == null)
		{
			yield return null;
		}
		playerCharacter = battleController.playerCharacter.character;
		BattleController.battleDefinition.xpReward = battleController.playerParty[0].currentLevelData.xpToNextLevel - battleController.playerParty[0].xp;
		battleController.enemyActionMeter.GetComponent<PlayerAI>().isEnabled = false;
		battleController.playerPortraits.boxCollider2D.enabled = false;
		battleController.ignoreLongPress = true;
		while (battleController.playerActionMeter.character == null)
		{
			yield return null;
		}
		battleController.playerActionMeter.abilityButtons[0].gameObject.SetActive(false);
		BattleObjectManager.instance.spawnChanceTofu = 0f;
		BattleObjectManager.instance.spawnChanceCoin = 0f;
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
		while (!battleController.isBattleRunning)
		{
			yield return null;
		}
		battleController.BattleEnded += HandleBattleEnded;
		AbilityButton abilityButton = battleController.playerActionMeter.abilityButtons[1];
		while (!abilityButton.isActivated)
		{
			yield return null;
		}
		TutorialHands tutorialHands = ObjectPool.GetObjectFromResource<TutorialHands>("Prefabs/GUI/Tutorial/Tutorial_Hands_Battle", Vector3.zero, true);
		tutorialHands.gameObject.SetLayerRecursively(LayerMask.NameToLayer("UI"));
		tutorialHands.ShowArrow(abilityButton.uiItem.transform.position + new Vector3(0f, 20f, 0f), TutorialArrowDirection.Down);
		bool abilityUsed = false;
		Action<ActionMeter, Character, AbilityData> abilityUsedDelegate = null;
		abilityUsedDelegate = delegate
		{
			abilityUsed = true;
			battleController.playerActionMeter.AbilityUsed -= abilityUsedDelegate;
		};
		battleController.playerActionMeter.AbilityUsed += abilityUsedDelegate;
		yield return new WaitWhile(() => !abilityUsed);
		ObjectPool.PoolObject(tutorialHands.gameObject, false);
		bool cameraBehind = false;
		Action<AnimationEvent> cameraBehindDelegate = null;
		cameraBehindDelegate = delegate
		{
			PauseManager.instance.isEnabled = false;
			cameraBehind = true;
			Time.timeScale = 0f;
			GFAudioManager.instance.PauseGroup(GFAudioManager.SFX_GROUP);
			battleController.playerBattleCamera.animatorEventListener.EventTriggered -= cameraBehindDelegate;
		};
		battleController.playerBattleCamera.animatorEventListener.EventTriggered += cameraBehindDelegate;
		yield return new WaitWhile(() => !cameraBehind);
		TutorialPopup popup = ObjectPool.GetObjectFromResource<TutorialPopup>("Prefabs/GUI/Tutorial/Tutorial_PopUp_Battle", Vector3.zero, true);
		popup.gameObject.SetLayerRecursively(LayerMask.NameToLayer("UI"));
		popup.messageText.text = Language.Get("TUTORIAL_BATTLE_5", "TUTORIALS");
		popup.transform.position = abilityButton.abilityButtonNumber.transform.position + new Vector3(7f, 12f, 0f);
		do
		{
			yield return null;
		}
		while (!(PortPointer.MouseDown() || PortKeys.ConfirmDown())); // Port-only: PortPointer + Enter/Space/pad A (PortKeys.Confirm) instead of raw Input
		ObjectPool.PoolObject(popup.gameObject, false);
		Time.timeScale = 1f;
		GFAudioManager.instance.UnPauseGroup(GFAudioManager.SFX_GROUP);
		PauseManager.instance.isEnabled = true;
		while (battleController.waiting)
		{
			yield return null;
		}
		abilityButton.boxCollider2D.enabled = false;
		abilityButton = battleController.playerActionMeter.abilityButtons[0];
		abilityButton.gameObject.SetActive(true);
		Tweener tween = abilityButton.transform.DOScale(0.01f, 0.25f).From().SetEase(Ease.OutBack);
		yield return tween.WaitForCompletion();
		while (!abilityButton.isActivated)
		{
			yield return null;
		}
		tutorialHands = ObjectPool.GetObjectFromResource<TutorialHands>("Prefabs/GUI/Tutorial/Tutorial_Hands_Battle", Vector3.zero, true);
		tutorialHands.gameObject.SetLayerRecursively(LayerMask.NameToLayer("UI"));
		tutorialHands.ShowArrow(abilityButton.uiItem.transform.position + new Vector3(0f, 20f, 0f), TutorialArrowDirection.Down);
		abilityUsed = false;
		battleController.playerActionMeter.AbilityUsed += abilityUsedDelegate;
		yield return new WaitWhile(() => !abilityUsed);
		ObjectPool.PoolObject(tutorialHands.gameObject, false);
		while (battleController.waiting)
		{
			yield return null;
		}
		battleController.playerActionMeter.isEnabled = false;
		yield return new WaitForSeconds(1f);
		if (battleController.battleEnded) yield break; // Port-only: softlock guard (E3): never freeze time (or leave pause off) over the victory/defeat screen
		PauseManager.instance.isEnabled = false;
		Time.timeScale = 0f;
		GFAudioManager.instance.PauseGroup(GFAudioManager.SFX_GROUP);
		tutorialHands = ObjectPool.GetObjectFromResource<TutorialHands>("Prefabs/GUI/Tutorial/Tutorial_Hands_Battle", Vector3.zero, true);
		tutorialHands.gameObject.SetLayerRecursively(LayerMask.NameToLayer("UI"));
		tutorialHands.ShowDrag(abilityButton.uiItem.transform.position, abilityButton.uiItem.transform.position, 1f, 1f);
		popup = ObjectPool.GetObjectFromResource<TutorialPopup>("Prefabs/GUI/Tutorial/Tutorial_PopUp_Battle", Vector3.zero, true);
		popup.gameObject.SetLayerRecursively(LayerMask.NameToLayer("UI"));
		popup.messageText.text = Language.Get("TUTORIAL_BATTLE_6", "TUTORIALS");
		popup.transform.position = abilityButton.uiItem.transform.position + new Vector3(0f, 20f, 0f);
		battleController.ignoreLongPress = false;
		while (!battleController.isViewingAbilityDescriptions)
		{
			yield return null;
		}
		ObjectPool.PoolObject(tutorialHands.gameObject, false);
		ObjectPool.PoolObject(popup.gameObject, false);
		battleController.playerActionMeter.abilityButtons[1].boxCollider2D.enabled = true;
		while (Time.timeScale == 0f)
		{
			yield return null;
		}
		PauseManager.instance.isEnabled = true;
		battleController.playerActionMeter.isEnabled = true;
		battleController.enemyActionMeter.GetComponent<PlayerAI>().isEnabled = true;
		playerCharacter.UpdatedCharacter += HandlePlayerCharacterUpdate;
		BattleObjectManager.instance.spawnChanceCoin = 1f;
		bool coinsSpawned = false;
		Action coinsSpawnedDelegate = null;
		coinsSpawnedDelegate = delegate
		{
			coinsSpawned = true;
			BattleObjectManager.instance.SpawnedCoins -= coinsSpawnedDelegate;
		};
		BattleObjectManager.instance.SpawnedCoins += coinsSpawnedDelegate;
		yield return new WaitWhile(() => !coinsSpawned && !battleController.battleEnded); // Port-only (TT2 B3): a battle that ends first must not wait forever
		List<CoinPickup> allCoins = BattleObjectManager.instance.GetAllObjects<CoinPickup>();
		for (int l = 0; l < allCoins.Count; l++)
		{
			allCoins[l].boxCollider2D.enabled = false;
		}
		while (battleController.waiting && !battleController.battleEnded)
		{
			yield return null;
		}
		if (battleController.battleEnded || allCoins.Count == 0) // Port-only (TT2 B3): never freeze time over the victory/defeat screen
		{
			BattleObjectManager.instance.SpawnedCoins -= coinsSpawnedDelegate;
			BattleObjectManager.instance.ResetSpawnChances();
			BattleObjectManager.instance.spawnChanceTofu = 0f;
			PauseManager.instance.isEnabled = true;
			yield break;
		}
		PauseManager.instance.isEnabled = false;
		Time.timeScale = 0f;
		GFAudioManager.instance.PauseGroup(GFAudioManager.SFX_GROUP);
		CoinPickup coinPickup = allCoins[0];
		TutorialManager.ShowTap(coinPickup.transform, Vector3.zero);
		TutorialManager.ShowPopup(Language.Get("TUTORIAL_BATTLE_7", "TUTORIALS"), coinPickup.transform, TutorialPopup.TailPosition.Top, new Vector3(0f, -5f, 0f));
		for (int m = 0; m < allCoins.Count; m++)
		{
			allCoins[m].boxCollider2D.enabled = true;
		}
		do
		{
			yield return null;
		}
		while (!(PortPointer.MouseDown() || PortKeys.ConfirmDown())); // Port-only: PortPointer + Enter/Space/pad A (PortKeys.Confirm) instead of raw Input
		TutorialManager.RemoveTutorialHands();
		TutorialManager.RemoveAllPopups();
		BattleObjectManager.instance.ResetSpawnChances();
		BattleObjectManager.instance.spawnChanceTofu = 0f;
		Time.timeScale = 1f;
		GFAudioManager.instance.UnPauseGroup(GFAudioManager.SFX_GROUP);
		PauseManager.instance.isEnabled = true;
	}

	private void HandlePlayerCharacterUpdate(Character character)
	{
		if (character.hitPoints <= 5)
		{
			battleController.enemyActionMeter.GetComponent<PlayerAI>().isEnabled = false;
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
		playerCharacter.UpdatedCharacter -= HandlePlayerCharacterUpdate;
		if (BattleController.battleResult.isVictory)
		{
			Player.instance.SetTrigger("tutorialFirstBattle");
			Player.instance.UnsetTrigger("runBattleTutorials");
		}
	}
}
