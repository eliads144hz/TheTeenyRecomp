using System.Collections;
using System.Diagnostics;
using UnityEngine;

public class SwipeTrail : MonoBehaviour
{
	public TrailRenderer trail;

	private bool allowedToMove;

	private int targetTouchId;

	public void StartTrail(SwipeResult swipeResult)
	{
	}

	public void SetTargetTouch(int touchID)
	{
	}

	private void Update()
	{
	}

	[DebuggerHidden]
	private IEnumerator DelayedDisable()
	{
		return null;
	}
}
