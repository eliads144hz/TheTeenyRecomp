using System.Collections;
using System.Diagnostics;

public class AbilityScript_Charge : AbilityScript
{
	[DebuggerHidden]
	public override IEnumerator Play()
	{
		_caster.Play(_abilityData.animName + " charge", 0f);
		_casterCamera.Play(_abilityData.animName + " charge", 0f);
		yield break;
	}
}
