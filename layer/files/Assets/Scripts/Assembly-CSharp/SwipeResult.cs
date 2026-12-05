using System.Runtime.InteropServices;
using UnityEngine;

[StructLayout((LayoutKind)0, Size = 80)]
public struct SwipeResult
{
	public Vector3 start;

	public Vector3 end;

	public Vector3 direction;

	public Vector3 worldStart;

	public Vector3 worldEnd;

	public Vector3 worldDirection;

	public float magnitude;

	public float length;

	public Vector2 start2D
	{
		get
		{
			return new Vector2(start.x, start.y);
		}
	}

	public Vector2 end2D
	{
		get
		{
			return new Vector2(end.x, end.y);
		}
	}

	public Vector2 direction2D
	{
		get
		{
			return new Vector2(direction.x, direction.y);
		}
	}

	public Vector2 worldStart2D
	{
		get
		{
			return new Vector2(worldStart.x, worldStart.y);
		}
	}

	public Vector2 worldEnd2D
	{
		get
		{
			return new Vector2(worldEnd.x, worldEnd.y);
		}
	}

	public Vector2 worldDirection2D
	{
		get
		{
			return new Vector2(worldDirection.x, worldDirection.y);
		}
	}
}
