using System.Collections;
using System.Diagnostics;
using UnityEngine;

// Port-only: method bodies translated from decompiled-clean (export left them empty).
public abstract class TutorialBase : MonoBehaviour
{
	private static TutorialBase tutorialRunning;

	public string triggerName = string.Empty;

	public string[] triggersRequired;

	private Player player;

	private void Awake()
	{
		player = Player.instance;
		if (player.HasTriggered(triggerName))
		{
			Object.Destroy(this);
		}
	}

	private void OnDestroy()
	{
		if (player != null)
		{
			player.TriggerSet -= HandleTriggerSet;
		}
	}

	[DebuggerHidden]
	private IEnumerator Start()
	{
		while (!LoadingScreenCover.allowInit)
		{
			yield return null;
		}
		// Port-only: the city runs under the title screen, so wait until it closes (same event the city tips wait for)
		// before reading the Tips box, which can be turned off on the title screen
		TitleScreenController title = TitleScreenController.instance;
		if (title != null && title.titleScreenActive)
		{
			bool closed = false;
			System.Action onClosed = () => closed = true;
			title.TitleScreenClosed += onClosed;
			while (!closed && title != null)
			{
				yield return null;
			}
			if (title != null)
			{
				title.TitleScreenClosed -= onClosed;
			}
		}
		if (tutorialRunning != null)
		{
			StartCoroutine(WaitInLine());
			yield break;
		}
		for (int i = 0; i < triggersRequired.Length; i++)
		{
			if (!player.HasTriggered(triggersRequired[i]))
			{
				player.TriggerSet += HandleTriggerSet;
				yield break;
			}
		}
		if (PortDisplaySettings.TipsOn && CanRunTutorial()) // Port-only: tips can be turned off in the DISPLAY screen
		{
			StartCoroutine(WaitForTutorial());
		}
	}

	[DebuggerHidden]
	private IEnumerator WaitForTutorial()
	{
		tutorialRunning = this;
		player.isSavingEnabled = false;
		yield return StartCoroutine(RunTutorial());
		player.SetTrigger(triggerName);
		player.isSavingEnabled = true;
		player.Save();
		tutorialRunning = null;
	}

	[DebuggerHidden]
	private IEnumerator WaitInLine()
	{
		while (tutorialRunning != null)
		{
			yield return null;
		}
		StartCoroutine(Start());
	}

	private void HandleTriggerSet(string obj)
	{
		player.TriggerSet -= HandleTriggerSet;
		StartCoroutine(Start());
	}

	// Port-only helpers: the binary inlines these blocks in each city tutorial's RunTutorial.
	protected static void LockCity(CityController cityController)
	{
		cityController.cityCharacter.AllowInput = false;
		cityController.PreventManualWayPoint(true);
		cityController.communicator.pauseTime = true;
		cityController.cityCharacter.StopMove(true, true);
		cityController.pinchZoomer.allowPinchZoom = false;
		cityController.pinchZoomer.allowPan = false;
		cityController.pinchZoomer.allowDoubleClickZoomIn = false;
		cityController.magnifyingGlassObj.GetComponent<BoxCollider2D>().enabled = false;
		GameUI.instance.HideMySquad();
		GameUI.instance.HideAllLandmarksBut(null);
		GameUI.instance.communicator.SetActive(false);
		GameUI.instance.pauseButton.SetActive(false);
		PauseManager.instance.isEnabled = false;
	}

	protected static void UnlockCity(CityController cityController)
	{
		PauseManager.instance.isEnabled = true;
		cityController.cityCharacter.AllowInput = true;
		cityController.PreventManualWayPoint(false);
		cityController.communicator.pauseTime = false;
		cityController.pinchZoomer.allowPinchZoom = true;
		cityController.pinchZoomer.allowPan = true;
		cityController.pinchZoomer.allowDoubleClickZoomIn = true;
		cityController.magnifyingGlassObj.GetComponent<BoxCollider2D>().enabled = true;
		GameUI.instance.ShowMySquad();
		GameUI.instance.ShowAllLandmarks();
		GameUI.instance.communicator.SetActive(true);
		GameUI.instance.pauseButton.SetActive(true);
	}

	protected static bool DialogueActive()
	{
		return DialogueTree.instance != null && DialogueTree.instance.gameObject.activeInHierarchy;
	}

	protected abstract bool CanRunTutorial();

	protected abstract IEnumerator RunTutorial();
}
