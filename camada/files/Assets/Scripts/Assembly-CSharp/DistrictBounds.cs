using System;
using UnityEngine;

[Serializable]
public class DistrictBounds
{
	public CityDistrictType district;

	public Color boundsColor;

	public Bounds bounds;

	public float boundsDiagonalLength
	{
		get
		{
			// Port-only: translated from decompiled-clean (export returned 0).
			return Vector3.Distance(bounds.min, bounds.max);
		}
	}
}
