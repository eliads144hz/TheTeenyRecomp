using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

// Port-only: Start/HandleCastStartedAbility/WaitForHalfCast translated from decompiled-clean (export left stubs).
public class Tutorial_Battle_CastAbility : MonoBehaviour
{
	public BattleController battleController;

	public List<string> triggersRequired;

	private void Start()
	{
		if (!Player.instance.HasTriggered("tutorialCastAbility") && Time.frameCount != 1 && PortDisplaySettings.TipsOn) // Port-only: TipsOn (DISPLAY screen)
		{
			battleController.playerActionMeter.CastStartedAbility += HandleCastStartedAbility;
			return;
		}
		UnityEngine.Object.Destroy(this);
	}

	private void HandleCastStartedAbility(ActionMeter meter, AbilityButton button)
	{
		battleController.playerActionMeter.CastStartedAbility -= HandleCastStartedAbility;
		StartCoroutine(WaitForHalfCast(meter, button));
	}

	[DebuggerHidden]
	private IEnumerator WaitForHalfCast(ActionMeter meter, AbilityButton button)
	{
		battleController.enemyActionMeter.GetComponent<PlayerAI>().isEnabled = false;
		yield return null;
		float maxCastWidth = meter.maxWidth * (float)button.position * 0.01f;
		float halfCastWidth = maxCastWidth * 0.5f;
		while (meter.fillCastSprite.width < halfCastWidth && !battleController.battleEnded)
		{
			yield return null;
		}
		if (battleController.battleEnded) yield break; // Port-only: softlock guard (E3): never freeze time (or leave pause off) over the victory/defeat screen
		PauseManager.instance.isEnabled = false;
		Time.timeScale = 0f;
		Vector3 position = meter.fillCastSprite.transform.position + new Vector3(meter.fillCastSprite.width, 0f, 0f);
		TutorialPopup popup = ObjectPool.GetObjectFromResource<TutorialPopup>("Prefabs/GUI/Tutorial/Tutorial_PopUp_Battle", default(Vector3), true);
		popup.gameObject.SetLayerRecursively(LayerMask.NameToLayer("UI"));
		popup.messageText.text = Language.Get("PURPLECHARGE", "TUTORIALS");
		popup.transform.position = position + new Vector3(0f, 10f, 0f);
		do
		{
			yield return null;
		}
		while (!(PortPointer.MouseDown() || PortKeys.ConfirmDown())); // Port-only: PortPointer + Enter/Space/pad A (PortKeys.Confirm) instead of raw Input
		popup.messageText.text = Language.Get("PURPLECHARGE2", "TUTORIALS");
		do
		{
			yield return null;
		}
		while (!(PortPointer.MouseDown() || PortKeys.ConfirmDown())); // Port-only: PortPointer + Enter/Space/pad A (PortKeys.Confirm) instead of raw Input
		ObjectPool.PoolObject(popup.gameObject, false);
		Time.timeScale = 1f;
		PauseManager.instance.isEnabled = true;
		bool abilityUsed = false;
		Action<ActionMeter, Character, AbilityData> abilityUsedDelegate = null;
		abilityUsedDelegate = delegate
		{
			abilityUsed = true;
			meter.AbilityUsed -= abilityUsedDelegate;
		};
		meter.AbilityUsed += abilityUsedDelegate;
		yield return new WaitWhile(() => !abilityUsed);
		battleController.enemyActionMeter.GetComponent<PlayerAI>().isEnabled = true;
		Player.instance.SetTrigger("tutorialCastAbility");
	}
}
