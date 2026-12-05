using UnityEngine;

public class FaceCamera : MonoBehaviour
{
	private void LateUpdate()
	{
		// The arm64 code negates x and z of the camera position and keeps this object's own y.
		Vector3 position = Camera.main.transform.position;
		Vector3 position2 = base.transform.position;
		base.transform.LookAt(new Vector3(0f - position.x, position2.y, 0f - position.z));
	}
}
