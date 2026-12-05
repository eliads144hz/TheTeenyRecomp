using System;
using TouchScript.Gestures;
using UnityEngine;

[Serializable]
public class TapJS_Breaker : MonoBehaviour
{
	public float Power;

	private Vector3[] directions;

	public virtual void OnTap(Gesture sender)
	{
	}

	public virtual void Main()
	{
	}
}
