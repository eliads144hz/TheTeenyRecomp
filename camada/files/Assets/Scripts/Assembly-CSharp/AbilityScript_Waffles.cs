using System.Collections;
using System.Diagnostics;

public class AbilityScript_Waffles : AbilityScript_Default
{
	[DebuggerHidden]
	public override IEnumerator Play()
	{
		string animName = (!string.IsNullOrEmpty(_abilityData.animName)) ? _abilityData.animName : "waffle";
		animName += (!(_caster == BattleController.instance.playerCharacter)) ? " p2" : " p1";
		_caster.Play(animName, 0f);
		_casterCamera.Play(animName, 0f);
		yield break;
	}
}
