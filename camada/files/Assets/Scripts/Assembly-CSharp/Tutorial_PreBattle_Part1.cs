using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class Tutorial_PreBattle_Part1 : MonoBehaviour
{
	public PreBattleController preBattleController;

	public List<string> triggersRequired;

	private PreBattleParty preBattleParty;

	private Animator handheldAnimator;

	private void Awake()
	{
		if (Player.instance.HasTriggered("tutorialFirstBattle"))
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
		Vector3 screenPoint = preBattleParty.lowerCamera.WorldToScreenPoint(preBattleParty.slots[0].transform.position);
		Vector3 startPoint = preBattleParty.upperCamera.ScreenToWorldPoint(screenPoint);
		screenPoint = Camera.main.WorldToScreenPoint(preBattleController.handheldConsole.centerArrow.transform.position);
		Vector3 endPoint = preBattleParty.upperCamera.ScreenToWorldPoint(screenPoint) + new Vector3(0f, -80f, 0f);
		endPoint.z = startPoint.z;
		TutorialHands tutorialHands = ObjectPool.GetObjectFromResource<TutorialHands>("Prefabs/GUI/Tutorial/Tutorial_Hands_Battle", Vector3.zero, true);
		tutorialHands.gameObject.SetLayerRecursively(LayerMask.NameToLayer("UI2"));
		tutorialHands.ShowDrag(startPoint, endPoint, 300f, 0.25f);
		preBattleParty.slots[0].boxCollider2D.enabled = true;
		bool dragStarted = false;
		Action dragStartedDelegate = null;
		dragStartedDelegate = delegate
		{
			dragStarted = true;
			preBattleParty.DragStarted -= dragStartedDelegate;
		};
		preBattleParty.DragStarted += dragStartedDelegate;
		yield return new WaitWhile(() => !dragStarted && Player.instance.activeTeam.Count == 0);
		ObjectPool.PoolObject(tutorialHands.gameObject, false);
		while (Player.instance.activeTeam.Count == 0)
		{
			yield return null;
		}
		preBattleParty.slots[0].boxCollider2D.enabled = false;
		preBattleController.handheldConsole.leftArrow.uiItem.enabled = false;
		preBattleController.handheldConsole.centerArrow.uiItem.enabled = false;
		preBattleController.handheldConsole.rightArrow.uiItem.enabled = false;
		screenPoint = preBattleParty.lowerCamera.WorldToScreenPoint(preBattleController.teamSelectScreen.goButton.transform.position + new Vector3(0f, 30f, 0f));
		startPoint = preBattleParty.upperCamera.ScreenToWorldPoint(screenPoint);
		tutorialHands = ObjectPool.GetObjectFromResource<TutorialHands>("Prefabs/GUI/Tutorial/Tutorial_Hands_Battle", Vector3.zero, true);
		tutorialHands.gameObject.SetLayerRecursively(LayerMask.NameToLayer("UI2"));
		tutorialHands.ShowArrow(startPoint, TutorialArrowDirection.Down);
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
