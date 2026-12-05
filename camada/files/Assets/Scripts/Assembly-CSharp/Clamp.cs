using UnityEngine;

// Port-only: method bodies translated from decompiled-clean (export left them empty).
public class Clamp : MonoBehaviour
{
	public bool ScaleDownHide;

	public bool ForceBehind;

	public bool ForceScale;

	public float maxScale = 1f;

	private void LateUpdate()
	{
		Vector3 s = transform.localScale;
		if (!ForceScale)
		{
			if (s.x <= 0.5f && s.y <= 0.5f)
			{
				transform.localScale = new Vector3(0f, 0f, s.z);
			}
			s = transform.localScale;
			if (s.x >= maxScale && s.y >= maxScale)
			{
				transform.localScale = new Vector3(maxScale, maxScale, s.z);
			}
			if (ScaleDownHide)
			{
				transform.localScale = new Vector3(0f, 0f, transform.localScale.z);
			}
			if (ForceBehind)
			{
				transform.position = new Vector3(transform.position.x, transform.position.y, -1f);
			}
		}
		else if (s.x == 0.2f)
		{
			transform.localScale = new Vector3(0.35f, 0.2f, s.z);
		}
	}
}
