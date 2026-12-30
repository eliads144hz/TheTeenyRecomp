using System.Collections;
using System.Diagnostics;
using DG.Tweening;
using UnityEngine;

public class SwipeTrail : MonoBehaviour
{
	public TrailRenderer trail;

	private bool allowedToMove = true;

	private int targetTouchId = -1;

	public void StartTrail(SwipeResult swipeResult)
	{
		if (GameManager.instance.gameSettings.useSwipeFXOnlyOnSwipe)
		{
			Vector3 vector = GUICamera.instance.ScreenToWorldPoint(swipeResult.start);
			Vector3 vector2 = GUICamera.instance.ScreenToWorldPoint(swipeResult.end);
			base.transform.position = new Vector3(vector.x, vector.y, 0f);
			base.transform.DOMove(new Vector3(vector2.x, vector2.y, 0f), trail.time).SetEase(Ease.OutQuad);
		}
	}

	public void SetTargetTouch(int touchID)
	{
		targetTouchId = touchID;
	}

	private void Update()
	{
		if (GameManager.instance.gameSettings.useSwipeFXOnlyOnSwipe || targetTouchId == -1)
		{
			return;
		}
		Touch touch = default(Touch);
		Touch[] touches = Input.touches;
		for (int i = 0; i < touches.Length; i++)
		{
			if (touches[i].fingerId == targetTouchId)
			{
				touch = touches[i];
			}
		}
		if (targetTouchId == -1)
		{
			return;
		}
		bool flag = touch.phase != TouchPhase.Moved && touch.phase != TouchPhase.Stationary;
		bool flag2 = targetTouchId == -1 || (touch.phase != TouchPhase.Canceled && touch.phase != TouchPhase.Ended);
		if (flag || !allowedToMove)
		{
			if (!flag2)
			{
				allowedToMove = false;
				targetTouchId = -1;
				StartCoroutine(DelayedDisable());
			}
			return;
		}
		Vector3 position = Vector3.zero;
		if (touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary)
		{
			position = touch.position;
		}
		Vector3 vector = GUICamera.instance.ScreenToWorldPoint(position);
		base.transform.position = new Vector3(vector.x, vector.y, 0f);
	}

	[DebuggerHidden]
	private IEnumerator DelayedDisable()
	{
		yield return new WaitForSeconds(trail.time);
		allowedToMove = true;
		ObjectPool.PoolObject(base.gameObject, false);
	}
}
