using System.Runtime.InteropServices;
using UnityEngine;

[StructLayout((LayoutKind)0, Size = 28)]
public struct tk2dUITouch
{
	public const int MOUSE_POINTER_FINGER_ID = 9999;

	public TouchPhase phase { get; private set; }

	public int fingerId { get; private set; }

	public Vector2 position { get; private set; }

	public Vector2 deltaPosition { get; private set; }

	public float deltaTime { get; private set; }

	public tk2dUITouch(TouchPhase _phase, int _fingerId, Vector2 _position, Vector2 _deltaPosition, float _deltaTime) : this()
	{
		phase = _phase;
		fingerId = _fingerId;
		position = _position;
		deltaPosition = _deltaPosition;
		deltaTime = _deltaTime;
	}

	public tk2dUITouch(Touch touch) : this()
	{
		phase = touch.phase;
		fingerId = touch.fingerId;
		position = touch.position;
		// the original never copies touch.deltaPosition/deltaTime (self-assignment in tk2d), so they stay zero
		deltaPosition = deltaPosition;
		deltaTime = deltaTime;
	}

	public override string ToString()
	{
		return string.Concat(phase, ",", fingerId, ",", position, ",", deltaPosition, ",", deltaTime);
	}
}
