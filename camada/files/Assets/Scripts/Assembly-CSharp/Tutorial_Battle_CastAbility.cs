using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class Tutorial_Battle_CastAbility : MonoBehaviour
{
	public BattleController battleController;

	public List<string> triggersRequired;

	private void Start()
	{
	}

	private void HandleCastStartedAbility(ActionMeter meter, AbilityButton button)
	{
	}

	[DebuggerHidden]
	private IEnumerator WaitForHalfCast(ActionMeter meter, AbilityButton button)
	{
		return null;
	}
}
