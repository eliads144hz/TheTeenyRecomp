using DG.Tweening;
using UnityEngine;

// Port-only: the game was built against a DOTween whose core still had AudioSource.DOFade; the
// DOTween 1.2.420 placed in Plugins moved it to an optional module, so it is provided here.
public static class DOTweenAudioShortcuts
{
	public static Tweener DOFade(this AudioSource target, float endValue, float duration)
	{
		endValue = Mathf.Clamp01(endValue);
		return DOTween.To(() => target.volume, x => target.volume = x, endValue, duration).SetTarget(target);
	}
}
