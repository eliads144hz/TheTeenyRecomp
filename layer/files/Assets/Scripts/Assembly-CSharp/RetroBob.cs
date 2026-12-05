using UnityEngine;

// Port-only: method bodies translated from decompiled-clean (export left them empty).
public class RetroBob : MonoBehaviour
{
	public float startY;

	public float endY;

	public float interval = 0.5f;

	private float counter;

	private bool atEndY;

	private void OnEnable()
	{
		Vector3 p = transform.localPosition;
		p.y = startY;
		transform.localPosition = p;
		atEndY = false;
		counter = interval;
	}

	private void Update()
	{
		if (counter > 0f)
		{
			counter -= Time.deltaTime;
			if (counter <= 0f)
			{
				Vector3 p = transform.localPosition;
				p.y = atEndY ? startY : endY;
				transform.localPosition = p;
				atEndY = !atEndY;
				counter += interval;
			}
		}
	}
}
