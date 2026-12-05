using UnityEngine;

// Port-only: method bodies translated from decompiled-clean (export left them empty).
public class LoaderRing : MonoBehaviour
{
	private float _rotateSpeed = -270f;

	private void Update()
	{
		transform.localRotation *= Quaternion.Euler(0f, 0f, _rotateSpeed * Time.unscaledDeltaTime);
	}
}
