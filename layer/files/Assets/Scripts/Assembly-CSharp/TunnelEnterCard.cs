using System;
using System.Collections;
using System.Diagnostics;
using UnityEngine;

public class TunnelEnterCard : MonoBehaviour
{
	public static TunnelEnterCard instance;

	private Action OnScreenObscured__BackingField;

	private Action OnAnimationFinish__BackingField;

	public Animator animator;

	public tk2dBaseSprite card;

	public event Action OnScreenObscured
	{
		add
		{
			OnScreenObscured__BackingField = (Action)Delegate.Combine(OnScreenObscured__BackingField, value);
		}
		remove
		{
			OnScreenObscured__BackingField = (Action)Delegate.Remove(OnScreenObscured__BackingField, value);
		}
	}

	public event Action OnAnimationFinish
	{
		add
		{
			OnAnimationFinish__BackingField = (Action)Delegate.Combine(OnAnimationFinish__BackingField, value);
		}
		remove
		{
			OnAnimationFinish__BackingField = (Action)Delegate.Remove(OnAnimationFinish__BackingField, value);
		}
	}

	private void Awake()
	{
		if (instance == null)
		{
			instance = this;
		}
	}

	public void ShowTunnelCard()
	{
		StartCoroutine(PlayAnimation());
	}

	[DebuggerHidden]
	private IEnumerator PlayAnimation()
	{
		animator.Play("DayNight_Titlecard_AnimTemp", 0, 0f);
		card.gameObject.SetActive(true);
		yield return new WaitForSeconds(0.41666666f);
		if (OnScreenObscured__BackingField != null)
		{
			OnScreenObscured__BackingField();
		}
		while (animator.NormalizedTime() < 0.99f)
		{
			yield return null;
		}
		if (OnAnimationFinish__BackingField != null)
		{
			OnAnimationFinish__BackingField();
		}
		card.gameObject.SetActive(false);
	}
}
