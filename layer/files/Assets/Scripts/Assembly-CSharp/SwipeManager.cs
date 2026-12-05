using System;
using System.Collections.Generic;
using UnityEngine;

public class SwipeManager : MonoBehaviour
{
	private Action<SwipeResult> SwipeOccurred__BackingField;

	public float swipeTimeRange = 0.2f;

	public float swipeDistance = 0.3f;

	public bool drawRaycast;

	private Vector3 prevMousePosition;

	private Vector3 curMousePosition;

	private Vector3 dragDiff;

	private bool isDown;

	private List<Vector3> points = new List<Vector3>();

	private List<float> timestamps = new List<float>();

	private SwipeResult _swipeResult;

	private float startTime;

	private static SwipeManager _instance;

	public static SwipeManager instance
	{
		get
		{
			return _instance;
		}
	}

	public event Action<SwipeResult> SwipeOccurred
	{
		add
		{
			SwipeOccurred__BackingField = (Action<SwipeResult>)Delegate.Combine(SwipeOccurred__BackingField, value);
		}
		remove
		{
			SwipeOccurred__BackingField = (Action<SwipeResult>)Delegate.Remove(SwipeOccurred__BackingField, value);
		}
	}

	private void Awake()
	{
		_instance = this;
		_swipeResult = default(SwipeResult);
	}

	private void OnDestroy()
	{
		_instance = null;
		SwipeOccurred__BackingField = null;
	}

	private void Update()
	{
		prevMousePosition = curMousePosition;
		curMousePosition = InputHelper.GetPosition(0);
		if (InputHelper.GetButtonDown(0))
		{
			_swipeResult.start = curMousePosition;
			dragDiff = Vector3.zero;
			isDown = true;
			points.Clear();
			timestamps.Clear();
			startTime = Time.time;
		}
		else if (InputHelper.GetButton(0))
		{
			if (isDown)
			{
				dragDiff = curMousePosition - prevMousePosition;
				dragDiff.z = 0f;
				points.Add(dragDiff);
				timestamps.Add(Time.unscaledTime);
			}
		}
		else if (InputHelper.GetButtonUp(0))
		{
			_swipeResult.end = curMousePosition;
			Released();
		}
	}

	private void Released()
	{
		dragDiff = curMousePosition - prevMousePosition;
		points.Add(dragDiff);
		timestamps.Add(Time.unscaledTime);
		float unscaledTime = Time.unscaledTime;
		Vector3 zero = Vector3.zero;
		int num = 0;
		for (int num2 = points.Count - 1; num2 >= 0; num2--)
		{
			if (timestamps[num2] < unscaledTime - swipeTimeRange)
			{
				break;
			}
			zero += points[num2];
			num++;
		}
		_swipeResult.direction = (zero / num).normalized;
		_swipeResult.magnitude = zero.magnitude;
		_swipeResult.length = _swipeResult.magnitude / (Screen.dpi > 0f ? Screen.dpi : 96f); // Port-only: desktop may report dpi 0
		_swipeResult.worldStart = InputHelper.instance.ScreenToWorldPoint(_swipeResult.start);
		_swipeResult.worldEnd = InputHelper.instance.ScreenToWorldPoint(_swipeResult.end);
		_swipeResult.worldDirection = Quaternion.Euler(0f, 0f, InputHelper.instance.mainCamera.transform.localRotation.eulerAngles.z) * _swipeResult.direction;
		isDown = false;
		if (_swipeResult.length >= swipeDistance && Time.time - startTime < 2f)
		{
			OnSwipeOccurred();
		}
	}

	protected void OnSwipeOccurred()
	{
		if (SwipeOccurred__BackingField != null)
		{
			SwipeOccurred__BackingField(_swipeResult);
		}
	}
}
