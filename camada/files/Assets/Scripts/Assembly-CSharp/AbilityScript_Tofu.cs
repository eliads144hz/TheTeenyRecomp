using System.Collections;
using System.Diagnostics;
using UnityEngine;

public class AbilityScript_Tofu : AbilityScript
{
	[DebuggerHidden]
	public override IEnumerator Play()
	{
		if (string.IsNullOrEmpty(_abilityData.animName))
		{
			_caster.Play("tofu", 0f);
			_casterCamera.Play("tofu", 0f);
		}
		else
		{
			_caster.Play(_abilityData.animName, 0f);
			_casterCamera.Play(_abilityData.animName, 0f);
		}
		yield break;
	}

	protected override void HandleEventTriggered(AnimationEvent evt)
	{
		string[] parts = evt.stringParameter.Split(':');
		if (parts[0] != "hit")
		{
			return;
		}
		Transform spawnPoint = null;
		if (!string.IsNullOrEmpty(_abilityData.stringValue1))
		{
			spawnPoint = _caster.animator.transform.Find(_abilityData.stringValue1);
		}
		if (spawnPoint == null)
		{
			spawnPoint = _caster.center;
			if (!(spawnPoint != null))
			{
				return;
			}
		}
		Vector3 position = BattleController.instance.guiCamera.ScreenToWorldPoint(_casterCamera.camera.WorldToScreenPoint(spawnPoint.position));
		position.x += _abilityData.vector3Value1.x * Mathf.Sign(_caster.transform.localScale.z);
		position.y += _abilityData.vector3Value1.y;
		BattleObjectManager.instance.SpawnTofuAt(position, _caster == BattleController.instance.playerCharacter);
		if (isAbilityShiny && _abilityData.shinyEffect.triggerType == AbilityShinyEffectTriggerType.OnHit)
		{
			ProcessShinyEffect();
		}
	}
}
