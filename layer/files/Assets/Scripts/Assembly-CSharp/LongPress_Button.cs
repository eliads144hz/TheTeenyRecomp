using System;
using System.Collections;
using System.Diagnostics;
using TouchScript.Gestures;
using UnityEngine;

public class LongPress_Button : MonoBehaviour
{
	public GameObject Plane;

	private Transform button;

	private Transform thebase;

	private float timeToPress;

	private Vector3 startScale;

	private Vector3 targetScale;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void press()
	{
	}

	private void release()
	{
	}

	private void reset()
	{
	}

	private void changeColor()
	{
	}

	[DebuggerHidden]
	private IEnumerator grow()
	{
		return null;
	}

	private void longPressStateChangedHandler(object sender, GestureStateChangeEventArgs e)
	{
	}

	private void pressedHandler(object sender, EventArgs e)
	{
	}

	private void releasedHandler(object sender, EventArgs e)
	{
	}
}
