using System.Collections;
using System.Diagnostics;
using System.IO;
using UnityEngine;

public class AbilityScript_Transformation : AbilityScript
{
	private BattleCharacter newBattleCharacter;

	[DebuggerHidden]
	public override IEnumerator Play()
	{
		CharacterTransformation transformation = _caster.characterDefinition.GetCharacterTransformationById(_abilityData.stringValue1);
		string path;
		if (_caster == BattleController.instance.playerCharacter)
		{
			path = (transformation == null) ? _caster.characterDefinition.battleCharacterPath : transformation.battleCharacterPath;
		}
		else if (transformation != null)
		{
			path = (!string.IsNullOrEmpty(transformation.battleCharacterPathP2)) ? transformation.battleCharacterPathP2 : transformation.battleCharacterPath;
		}
		else
		{
			path = (!string.IsNullOrEmpty(_caster.characterDefinition.battleCharacterPathP2)) ? _caster.characterDefinition.battleCharacterPathP2 : _caster.characterDefinition.battleCharacterPath;
		}
		newBattleCharacter = ObjectPool.GetObject<BattleCharacter>(Path.GetFileNameWithoutExtension(path), Vector3.zero, true);
		newBattleCharacter.transform.localScale = _caster.transform.localScale;
		newBattleCharacter.character = _caster.character;
		_caster.Play("transform out", 0f);
		_casterCamera.Play("transform out", 0f);
		newBattleCharacter.Play("transform in", 0f);
		yield break;
	}

	protected override void HandleEventTriggered(AnimationEvent evt)
	{
		if (evt.stringParameter == "transform")
		{
			_caster.character.Transform(_abilityData.stringValue1);
		}
	}

	public override void CleanUp()
	{
		base.CleanUp();
		BattleController.instance.SwapBattleCharacter(newBattleCharacter, _casterCamera.tag.Equals("Player"));
	}
}
