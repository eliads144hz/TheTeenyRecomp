using UnityEngine;

public class ParentConstraint : MonoBehaviour
{
	public Transform parent;

	public bool constrainPosition;

	public Vector3 positionOffset;

	public bool constrainRotation;

	public Vector3 rotationOffset;

	public bool constrainScale;

	public Vector3 scaleOffset;

	private void LateUpdate()
	{
	}
}
