using System.Collections;
using System.Diagnostics;
using UnityEngine;

public class CinemaBars : MonoBehaviour
{
	public bool movingUpOrDown;

	private Vector3 idleLocalPosition;

	private Vector3 onScreenLocalPosition;

	private float currentLerp;

	private float lerpTime;

	private Coroutine animationRoutine;

	private void Start()
	{
		idleLocalPosition = base.transform.localPosition;
		PortWiden.Cover(base.transform); // Port-only (TT2): the bars were phone-width and left the landscape sides open
		GetComponent<PortWiden>().margin = 1.5f; // Port-only: solid black, so overshoot is free (TT2 A3 29/12: 1.0 still stopped short at 1280x720)
		if (!movingUpOrDown)
		{
			onScreenLocalPosition = new Vector3(base.transform.localPosition.x, 80f, base.transform.localPosition.z);
		}
		else
		{
			onScreenLocalPosition = new Vector3(base.transform.localPosition.x, -80f, base.transform.localPosition.z);
		}
	}

	public void ShowCinemaBars(float t = 1f)
	{
		if (animationRoutine != null)
		{
			StopCoroutine(animationRoutine);
		}
		animationRoutine = StartCoroutine(ShowingCinemaBars(t));
	}

	[DebuggerHidden]
	private IEnumerator ShowingCinemaBars(float time)
	{
		if (base.transform.localPosition.Equals(onScreenLocalPosition) && GetComponent<Renderer>().enabled)
		{
			yield break;
		}
		float t = 0f;
		currentLerp = 0f;
		lerpTime = time;
		GetComponent<Renderer>().enabled = true;
		while (t < 1f && lerpTime > 0f)
		{
			currentLerp += Time.unscaledDeltaTime;
			if (currentLerp >= lerpTime)
			{
				currentLerp = lerpTime;
			}
			t = currentLerp / lerpTime;
			t = t * t * (3f - 2f * t);
			base.transform.localPosition = Vector3.Lerp(idleLocalPosition, onScreenLocalPosition, t);
			yield return null;
		}
		base.transform.localPosition = onScreenLocalPosition;
	}

	public void HideCinemaBars(float t = 1f, float delay = 0f)
	{
		if (animationRoutine != null)
		{
			StopCoroutine(animationRoutine);
		}
		animationRoutine = StartCoroutine(HidingCinemaBars(t, delay));
	}

	[DebuggerHidden]
	private IEnumerator HidingCinemaBars(float time, float delay = 0f)
	{
		yield return new WaitForSeconds(delay);
		if (base.transform.localPosition.Equals(idleLocalPosition) && !GetComponent<Renderer>().enabled)
		{
			yield break;
		}
		float t = 0f;
		currentLerp = 0f;
		lerpTime = time;
		while (t < 1f && lerpTime > 0f)
		{
			currentLerp += Time.unscaledDeltaTime;
			if (currentLerp >= lerpTime)
			{
				currentLerp = lerpTime;
			}
			t = currentLerp / lerpTime;
			t = t * t * (3f - 2f * t);
			base.transform.localPosition = Vector3.Lerp(onScreenLocalPosition, idleLocalPosition, t);
			yield return null;
		}
		base.transform.localPosition = idleLocalPosition;
		GetComponent<Renderer>().enabled = false;
	}
}
