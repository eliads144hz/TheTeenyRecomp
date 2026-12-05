using System;
using TouchScript.Gestures;
using UnityEngine;

[Serializable]
public class TapJS_Spawner : MonoBehaviour
{
	public Transform CubePrefab;

	public Transform Container;

	public float Scale;

	public virtual void OnTap(Gesture sender)
	{
	}

	public virtual void Main()
	{
	}
}
