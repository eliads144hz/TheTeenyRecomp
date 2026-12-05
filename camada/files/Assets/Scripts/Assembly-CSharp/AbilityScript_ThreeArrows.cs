using System.Collections;
using System.Diagnostics;
using UnityEngine;

public class AbilityScript_ThreeArrows : AbilityScript
{
	[DebuggerHidden]
	public override IEnumerator Play()
	{
		if (string.IsNullOrEmpty(_abilityData.animName))
		{
			yield return new WaitForSeconds(0.1f);
			ProcessAbility();
			yield return new WaitForSeconds(0.1f);
		}
		else
		{
			_caster.Play(_abilityData.animName, 0f);
			_casterCamera.Play(_abilityData.animName, 0f);
		}
	}

	protected override void HandleEventTriggered(AnimationEvent evt)
	{
		if (evt.stringParameter == "hit")
		{
			ProcessAbility();
		}
	}

	protected override void HandleExtrasEventTriggered(AnimationEvent evt)
	{
		string[] parts = evt.stringParameter.Split(':');
		if (parts[0] == "addExplosion")
		{
			Transform explosionPoint = _caster.extrasAnimator.transform.Find(parts[1]);
			if (explosionPoint != null)
			{
				ObjectPool.GetObjectFromResource("Prefabs/FX/OmniExplosion", explosionPoint.position, true);
				GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_abilities_beatboxexplode", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
				ShakeCamera(_casterCamera, 0.4f);
			}
		}
	}
}
