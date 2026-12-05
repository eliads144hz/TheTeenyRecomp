using System;
using UnityEngine;

[Serializable]
public class ThirdPersonCamera : MonoBehaviour
{
	public Transform cameraTransform;

	private Transform _target;

	public float distance;

	public float height;

	public float angularSmoothLag;

	public float angularMaxSpeed;

	public float heightSmoothLag;

	public float snapSmoothLag;

	public float snapMaxSpeed;

	public float clampHeadPositionScreenSpace;

	public float lockCameraTimeout;

	private Vector3 headOffset;

	private Vector3 centerOffset;

	private float heightVelocity;

	private float angleVelocity;

	private bool snap;

	private ThirdPersonController controller;

	private float targetHeight;

	public virtual void Awake()
	{
	}

	public virtual void DebugDrawStuff()
	{
	}

	public virtual float AngleDistance(float a, float b)
	{
		return 0f;
	}

	public virtual void Apply(Transform dummyTarget, Vector3 dummyCenter)
	{
	}

	public virtual void LateUpdate()
	{
	}

	public virtual void Cut(Transform dummyTarget, Vector3 dummyCenter)
	{
	}

	public virtual void SetUpRotation(Vector3 centerPos, Vector3 headPos)
	{
	}

	public virtual Vector3 GetCenterOffset()
	{
		return default(Vector3);
	}

	public virtual void Main()
	{
	}
}
