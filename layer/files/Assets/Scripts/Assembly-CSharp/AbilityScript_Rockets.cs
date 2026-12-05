using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class AbilityScript_Rockets : AbilityScript
{
	private Dictionary<string, ParticleSystem> activeSmoke = new Dictionary<string, ParticleSystem>();

	[DebuggerHidden]
	public override IEnumerator Play()
	{
		int num = BattleController.instance.GetAbilityUseCount(_caster.character, _abilityData) % 3 + 1;
		_caster.Play("rockets" + num, 0f);
		_casterCamera.Play("rockets" + num, 0f);
		ObjectPool.GetObjectFromResource("Prefabs/FX/RocketsExplosion_Cyborg", Vector3.zero, true).transform.localScale = _target.transform.localScale;
		yield break;
	}

	protected override void HandleEventTriggered(AnimationEvent evt)
	{
		string stringParameter = evt.stringParameter;
		if (stringParameter == "smallHit")
		{
			ShakeCamera(_casterCamera, 0.2f);
			_target.PlaySmallHit();
		}
		else if (stringParameter == "hit")
		{
			ProcessAbility();
			ShakeCamera(_casterCamera, 0.4f);
		}
	}

	protected override void HandleExtrasEventTriggered(AnimationEvent evt)
	{
		string[] parts = evt.stringParameter.Split(':');
		string command = parts[0];
		if (command == "addSmoke")
		{
			Transform parent = _caster.extrasAnimator.transform.Find(parts[1]);
			ParticleSystem smoke = ObjectPool.GetObjectFromResource<ParticleSystem>("Prefabs/FX/rockets_smoke_particle", Vector3.zero, true);
			smoke.transform.parent = parent;
			smoke.transform.localPosition = new Vector3(0f, 0f, -0.175f);
			activeSmoke.Add(parts[1], smoke);
		}
		else if (command == "removeSmoke")
		{
			ParticleSystem smoke2 = activeSmoke[parts[1]];
			activeSmoke.Remove(parts[1]);
			smoke2.transform.parent = null;
			smoke2.Stop();
			SelfDestruct selfDestruct = smoke2.gameObject.AddComponent<SelfDestruct>();
			selfDestruct.destructType = SelfDestructType.Pool;
			selfDestruct.destroyComponent = true;
		}
	}
}
