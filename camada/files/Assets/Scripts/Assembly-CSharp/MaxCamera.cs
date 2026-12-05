using System;
using TouchScript.Gestures;
using UnityEngine;

public class MaxCamera : MonoBehaviour
{
	public Transform target;

	public Vector3 targetOffset;

	public float defaultDistance;

	public float defaultFOV;

	public float maxDistance;

	public float minDistance;

	public float maxFOV;

	public float minFOV;

	public int zoomRate;

	public float zoomDampening;

	public ScaleGesture scaleGesture;

	private Camera mainCamera;

	private float currentDistance;

	private float desiredDistance;

	private float currentFOV;

	private float desiredFOV;

	private float zoomDelta;

	private bool isInitialized;

	public float DesiredDistance
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float DesiredFOV
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	private void Start()
	{
	}

	private void OnEnable()
	{
	}

	public void Init()
	{
	}

	private void HandleScaleStarted(object sender, EventArgs e)
	{
	}

	private void HandleScaled(object sender, EventArgs e)
	{
	}

	private void HandleScaleCompleted(object sender, EventArgs e)
	{
	}

	private void OnGUI()
	{
	}

	private void LateUpdate()
	{
	}
}
