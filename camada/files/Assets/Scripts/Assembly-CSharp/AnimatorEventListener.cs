using System;
using UnityEngine;

// Translated from decompiled-clean/AnimatorEventListener.c. Animation events in the clips call these by name.
public class AnimatorEventListener : MonoBehaviour
{
	public event Action<AnimationEvent> EventTriggered;

	private void HandleEvent(AnimationEvent evt)
	{
		Debug.Log("[PortCam] event " + name + " " + evt.stringParameter + " " + evt.intParameter + " t=" + Time.time); // PORTDEBUG-TEMP
		if (EventTriggered != null)
		{
			EventTriggered(evt);
		}
	}

	// The binary inlines GFAudioManager.PlayClipFromResources(path, SFX_GROUP, "").
	private void PlaySound(AnimationEvent evt)
	{
		GFAudioManager.instance.PlayClipFromResources(evt.stringParameter, GFAudioManager.SFX_GROUP, string.Empty);
	}

	// Plays "<stringParameter><n>" with n random in [floatParameter, intParameter].
	private void PlayRandomSound(AnimationEvent evt)
	{
		int n = UnityEngine.Random.Range((int)evt.floatParameter, evt.intParameter + 1);
		GFAudioManager.instance.PlayClipFromResources(evt.stringParameter + n.ToString(), GFAudioManager.SFX_GROUP, string.Empty);
	}
}
