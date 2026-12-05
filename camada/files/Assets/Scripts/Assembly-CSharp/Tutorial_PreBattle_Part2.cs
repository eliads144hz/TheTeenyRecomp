using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class Tutorial_PreBattle_Part2 : MonoBehaviour
{
	public PreBattleController preBattleController;

	public List<string> triggersRequired;

	private PreBattleParty preBattleParty;

	private Animator handheldAnimator;

	private void Awake()
	{
		if (Player.instance.HasTriggered("tutorialSecondBattle"))
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	[DebuggerHidden]
	private IEnumerator Start()
	{
		for (int i = 0; i < triggersRequired.Count; i++)
		{
			if (!Player.instance.HasTriggered(triggersRequired[i]))
			{
				yield break;
			}
		}
		preBattleParty = preBattleController.teamSelectScreen.preBattleParty;
		handheldAnimator = preBattleController.handheld;
		preBattleController.exitButtonSprite.gameObject.SetActive(false);
		yield return null;
		for (int j = 0; j < preBattleParty.slots.Count; j++)
		{
			preBattleParty.slots[j].boxCollider2D.enabled = false;
		}
		while (!handheldAnimator.GetCurrentAnimatorStateInfo(0).IsName("appear_loop"))
		{
			yield return null;
		}
		Vector3 screenPoint = preBattleParty.lowerCamera.WorldToScreenPoint(preBattleParty.slots[1].transform.position + new Vector3(0f, 20f, 0f));
		Vector3 worldPoint = preBattleParty.upperCamera.ScreenToWorldPoint(screenPoint);
		TutorialHands tutorialHands = ObjectPool.GetObjectFromResource<TutorialHands>("Prefabs/GUI/Tutorial/Tutorial_Hands_Battle", Vector3.zero, true);
		tutorialHands.gameObject.SetLayerRecursively(LayerMask.NameToLayer("UI2"));
		tutorialHands.ShowArrow(worldPoint, TutorialArrowDirection.Down);
		preBattleParty.slots[1].boxCollider2D.enabled = true;
		preBattleParty.isDragEnabled = false;
		TutorialPopup popup = ObjectPool.GetObjectFromResource<TutorialPopup>("Prefabs/GUI/Tutorial/Tutorial_PopUp_Battle", Vector3.zero, true);
		popup.gameObject.SetLayerRecursively(LayerMask.NameToLayer("UI2"));
		popup.messageText.text = Language.Get("TAPVIEWFIG", "TUTORIALS");
		popup.transform.position = worldPoint + new Vector3(20f, 12f, 0f);
		bool figSelected = false;
		Action<Character> figSelectedDelegate = null;
		figSelectedDelegate = delegate
		{
			figSelected = true;
			preBattleParty.CharacterSelected -= figSelectedDelegate;
		};
		preBattleParty.CharacterSelected += figSelectedDelegate;
		yield return new WaitWhile(() => !figSelected);
		ObjectPool.PoolObject(tutorialHands.gameObject, false);
		ObjectPool.PoolObject(popup.gameObject, false);
		preBattleParty.slots[1].boxCollider2D.enabled = false;
		preBattleParty.handheldConsole.leftArrow.uiItem.enabled = false;
		preBattleParty.handheldConsole.centerArrow.uiItem.enabled = false;
		preBattleParty.handheldConsole.rightArrow.uiItem.enabled = false;
		yield return null;
		preBattleParty.characterInfoBox.EnableButtons(false);
		CharacterViewAbilityButton abilityButton = preBattleParty.characterInfoBox.abilityButtons.Find((CharacterViewAbilityButton obj) => obj.ability != null);
		abilityButton.uiItem.enabled = true;
		tutorialHands = ObjectPool.GetObjectFromResource<TutorialHands>("Prefabs/GUI/Tutorial/Tutorial_Hands_Battle", Vector3.zero, true);
		tutorialHands.gameObject.SetLayerRecursively(LayerMask.NameToLayer("UI2"));
		tutorialHands.ShowArrow(abilityButton.transform.position + new Vector3(0f, 10f, 0f), TutorialArrowDirection.Down);
		popup = ObjectPool.GetObjectFromResource<TutorialPopup>("Prefabs/GUI/Tutorial/Tutorial_PopUp_Battle", Vector3.zero, true);
		popup.gameObject.SetLayerRecursively(LayerMask.NameToLayer("UI2"));
		popup.messageText.text = Language.Get("TAPLEARNABILITIES", "TUTORIALS");
		popup.transform.position = abilityButton.transform.position + new Vector3(12f, 12f, 0f);
		bool abilitySelected = false;
		Action abilitySelectedDelegate = null;
		abilitySelectedDelegate = delegate
		{
			abilitySelected = true;
			abilityButton.uiItem.OnClick -= abilitySelectedDelegate;
		};
		abilityButton.uiItem.OnClick += abilitySelectedDelegate;
		yield return new WaitWhile(() => !abilitySelected);
		ObjectPool.PoolObject(tutorialHands.gameObject, false);
		ObjectPool.PoolObject(popup.gameObject, false);
		preBattleController.teamSelectScreen.minFigsToGo = 2;
		preBattleParty.characterInfoBox.EnableButtons(true);
		preBattleParty.handheldConsole.leftArrow.uiItem.enabled = true;
		preBattleParty.handheldConsole.centerArrow.uiItem.enabled = true;
		preBattleParty.handheldConsole.rightArrow.uiItem.enabled = true;
		preBattleParty.slots[0].boxCollider2D.enabled = true;
		preBattleParty.slots[1].boxCollider2D.enabled = true;
		preBattleParty.isDragEnabled = true;
		yield return new WaitWhile(() => Player.instance.activeTeam.Count < 1);
		HandheldConsole console = preBattleController.handheldConsole;
		PreBattleArrow filledArrow = (console.leftArrow.character != null) ? console.leftArrow : ((console.centerArrow.character != null) ? console.centerArrow : console.rightArrow);
		filledArrow.uiItem.enabled = false;
		MySquadSlot freeSlot = preBattleParty.slots.Find((MySquadSlot obj) => !Player.instance.activeTeam.Contains(obj.character));
		screenPoint = preBattleParty.lowerCamera.WorldToScreenPoint(freeSlot.transform.position);
		Vector3 startPoint = preBattleParty.upperCamera.ScreenToWorldPoint(screenPoint);
		PreBattleArrow targetArrow = (console.centerArrow.character != null) ? console.leftArrow : console.centerArrow;
		screenPoint = Camera.main.WorldToScreenPoint(targetArrow.transform.position);
		Vector3 endPoint = preBattleParty.upperCamera.ScreenToWorldPoint(screenPoint) + new Vector3(0f, -80f, 0f);
		endPoint.z = startPoint.z;
		tutorialHands = ObjectPool.GetObjectFromResource<TutorialHands>("Prefabs/GUI/Tutorial/Tutorial_Hands_Battle", Vector3.zero, true);
		tutorialHands.gameObject.SetLayerRecursively(LayerMask.NameToLayer("UI2"));
		tutorialHands.ShowDrag(startPoint, endPoint, 300f, 0.25f);
		yield return new WaitWhile(() => Player.instance.activeTeam.Count < 2);
		ObjectPool.PoolObject(tutorialHands.gameObject, false);
		preBattleParty.slots[0].boxCollider2D.enabled = false;
		preBattleParty.slots[1].boxCollider2D.enabled = false;
		console.leftArrow.uiItem.enabled = false;
		console.centerArrow.uiItem.enabled = false;
		console.rightArrow.uiItem.enabled = false;
		screenPoint = preBattleParty.lowerCamera.WorldToScreenPoint(preBattleController.teamSelectScreen.goButton.transform.position + new Vector3(0f, 30f, 0f));
		worldPoint = preBattleParty.upperCamera.ScreenToWorldPoint(screenPoint);
		tutorialHands = ObjectPool.GetObjectFromResource<TutorialHands>("Prefabs/GUI/Tutorial/Tutorial_Hands_Battle", Vector3.zero, true);
		tutorialHands.gameObject.SetLayerRecursively(LayerMask.NameToLayer("UI2"));
		tutorialHands.ShowArrow(worldPoint, TutorialArrowDirection.Down);
		bool goClicked = false;
		Action goClickedDelegate = null;
		goClickedDelegate = delegate
		{
			goClicked = true;
			preBattleController.teamSelectScreen.goButton.OnClick -= goClickedDelegate;
		};
		preBattleController.teamSelectScreen.goButton.OnClick += goClickedDelegate;
		yield return new WaitWhile(() => !goClicked);
		ObjectPool.PoolObject(tutorialHands.gameObject, false);
	}
}
