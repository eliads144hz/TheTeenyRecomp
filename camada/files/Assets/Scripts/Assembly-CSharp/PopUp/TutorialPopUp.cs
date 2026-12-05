using System.Collections;
using System.Diagnostics;
using TMPro;
using UnityEngine;

public class TutorialPopUp : MonoBehaviour
{
	public enum TailType
	{
		BottomLeft = 0,
		BottomRight = 1,
		TopRight = 2
	}

	public Animator animator;

	public TextMeshPro text;

	public GameObject tailBottomLeft;

	public GameObject tailBottomRight;

	public GameObject tailTopRight;

	private Transform targetFollowObj;

	private Vector3 targetFollowOffset;

	private Camera targetFollowObjCamera;

	private TailType targetTailType;

	private bool followTargetObj;

	public bool IsActive { get; private set; }

	public void PlayIntro()
	{
		StopCoroutine("CheckAnimationFinished");
		StopCoroutine("DelayedOutro");
		animator.gameObject.SetActive(true);
		animator.Play("Tutorial_PopUp_Intro", 0, 0f);
		IsActive = true;
	}

	public void PlayOutro()
	{
		animator.Play("Tutorial_PopUp_Outro", 0, 0f);
		StartCoroutine("CheckAnimationFinished");
	}

	public void ShowBottomLeftTail()
	{
		tailBottomLeft.SetActive(true);
		tailBottomRight.SetActive(false);
		tailTopRight.SetActive(false);
	}

	public void ShowTopRightTail()
	{
		tailBottomLeft.SetActive(false);
		tailBottomRight.SetActive(false);
		tailTopRight.SetActive(true);
	}

	public void ShowBottomRightTail()
	{
		tailBottomLeft.SetActive(false);
		tailBottomRight.SetActive(true);
		tailTopRight.SetActive(false);
	}

	public void SetUpPopUp(string info, TailType tail, Transform targetObj, Camera targetObjCamera, bool disableAfterDelay = false, float delay = -1f, Vector3 targetObjOffset = default(Vector3))
	{
		text.text = info;
		targetFollowObj = targetObj;
		targetFollowObjCamera = targetObjCamera;
		targetFollowOffset = targetObjOffset;
		targetTailType = tail;
		followTargetObj = true;
		PlayIntro();
		if (disableAfterDelay)
		{
			UnityEngine.Debug.Log("Delayed outro: " + delay);
			StartCoroutine("DelayedOutro", delay);
		}
	}

	private void LateUpdate()
	{
		if (!followTargetObj || !(targetFollowObj != null) || !(targetFollowObjCamera != null))
		{
			return;
		}
		Vector3 vector = GUICamera.instance.ScreenToWorldPoint(targetFollowObjCamera.WorldToScreenPoint(targetFollowObj.position + targetFollowOffset));
		switch (targetTailType)
		{
		case TailType.TopRight:
			base.transform.position = new Vector3(vector.x, vector.y, 0f) + Vector3.Scale(new Vector3(-148.802f, -291.2424f), base.transform.localScale);
			ShowTopRightTail();
			break;
		case TailType.BottomRight:
			base.transform.position = new Vector3(vector.x, vector.y, 0f) + Vector3.Scale(new Vector3(-148.802f, 0f), base.transform.localScale);
			ShowBottomRightTail();
			break;
		case TailType.BottomLeft:
			base.transform.position = new Vector3(vector.x, vector.y, 0f);
			ShowBottomLeftTail();
			break;
		}
	}

	[DebuggerHidden]
	private IEnumerator DelayedOutro(float delay)
	{
		float timer = 0f;
		while (timer < delay)
		{
			timer += Time.deltaTime;
			yield return null;
		}
		PlayOutro();
	}

	[DebuggerHidden]
	private IEnumerator CheckAnimationFinished()
	{
		yield return new WaitForEndOfFrame();
		while (animator.NormalizedTime() < 0.99f)
		{
			yield return new WaitForEndOfFrame();
		}
		followTargetObj = false;
		IsActive = false;
		animator.gameObject.SetActive(false);
	}
}
