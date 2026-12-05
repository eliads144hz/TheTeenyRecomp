using System.Collections;
using System.Diagnostics;
using UnityEngine;

public class SphereBounce : MonoBehaviour
{
	public float force;

	public float torque;

	public float interval;

	private Rigidbody thisRigidbody;

	private Mesh thisMesh;

	private Color[] startColor;

	private float[] startTime;

	private float[] duration;

	private Color targetColor;

	private bool needToLerp;

	private WaitForSeconds delay;

	public void Start()
	{
	}

	public void Update()
	{
	}

	public void OnCollisionEnter(Collision collision)
	{
	}

	private void lerpColors()
	{
	}

	[DebuggerHidden]
	private IEnumerator applyForceAndTorque()
	{
		return null;
	}
}
