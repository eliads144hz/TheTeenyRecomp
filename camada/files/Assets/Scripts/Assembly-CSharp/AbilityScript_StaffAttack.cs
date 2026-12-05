using System.Collections;
using System.Diagnostics;
using DG.Tweening;
using UnityEngine;

public class AbilityScript_StaffAttack : AbilityScript_Default
{
	[DebuggerHidden]
	public override IEnumerator Play()
	{
		yield return base.Play();
		DOTween.Kill(_casterCamera.offset, false);
		Vector3 position = (!(_casterCamera.tag == "Player")) ? new Vector3(0f, -0.71f, -0.21f) : new Vector3(0f, 0.49f, 0.22f);
		_casterCamera.offset.DOLocalMove(position, 0.5f, false).SetEase(Ease.InOutSine);
		_casterCamera.offset.DOLocalRotate(Vector3.zero, 0.5f, RotateMode.Fast).SetEase(Ease.InOutSine);
	}
}
