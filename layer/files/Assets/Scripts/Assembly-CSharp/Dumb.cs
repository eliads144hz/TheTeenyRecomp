using UnityEngine;

public class Dumb : MonoBehaviour
{
	public Animator animator;

	private void LateUpdate()
	{
		if (animator.runtimeAnimatorController != null)
		{
			Vector3 localPosition = base.transform.localPosition;
			base.transform.localPosition = new Vector3(localPosition.x, localPosition.y, 0f - localPosition.z);
			Vector3 eulerAngles = base.transform.localRotation.eulerAngles;
			base.transform.localRotation = Quaternion.Euler(0f - eulerAngles.x, 0f - eulerAngles.y, eulerAngles.z);
		}
	}
}
