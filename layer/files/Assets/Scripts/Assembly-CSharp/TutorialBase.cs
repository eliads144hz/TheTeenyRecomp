using System.Collections;
using System.Diagnostics;
using UnityEngine;

public abstract class TutorialBase : MonoBehaviour
{
	private static TutorialBase tutorialRunning;

	public string triggerName;

	public string[] triggersRequired;

	private Player player;

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	[DebuggerHidden]
	private IEnumerator Start()
	{
		return null;
	}

	[DebuggerHidden]
	private IEnumerator WaitForTutorial()
	{
		return null;
	}

	[DebuggerHidden]
	private IEnumerator WaitInLine()
	{
		return null;
	}

	private void HandleTriggerSet(string obj)
	{
	}

	protected abstract bool CanRunTutorial();

	protected abstract IEnumerator RunTutorial();
}
