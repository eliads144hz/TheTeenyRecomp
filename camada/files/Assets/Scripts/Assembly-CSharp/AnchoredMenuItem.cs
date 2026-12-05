using UnityEngine;

public class AnchoredMenuItem : MonoBehaviour
{
	public tk2dCameraAnchor cameraAnchor;

	public Vector3 localPositionToAnchor;

	private void Start()
	{
		if (cameraAnchor != null)
		{
			base.transform.parent = cameraAnchor.transform;
			base.transform.localPosition = localPositionToAnchor;
		}
	}
}
