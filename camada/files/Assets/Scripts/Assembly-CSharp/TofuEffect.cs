using System.Collections;
using System.Diagnostics;
using UnityEngine;

public class TofuEffect : MonoBehaviour
{
	private BattleCharacter targetCharacter;

	private TofuType type;

	private TofuBubble tofuBubble;

	private TofuSettings tofuSettings;

	public void StartEffectForTarget(TofuType tofuType, BattleCharacter target, TofuBubble bubble)
	{
		tofuBubble = bubble;
		type = tofuType;
		targetCharacter = target;
		tofuSettings = GameManager.instance.gameSettings.tofuSettings;
		StartCoroutine("StartEffect");
	}

	[DebuggerHidden]
	private IEnumerator StartEffect()
	{
		yield return new WaitForEndOfFrame();
		BattleController battleController = BattleController.instance;
		ActionMeter targetMeter = null;
		string useSoundPath = string.Empty;
		switch (type)
		{
		case TofuType.Tasty:
			targetCharacter.character.DoHeal(new HealResult(null, targetCharacter.character, Mathf.Max(tofuSettings.healMin, Mathf.FloorToInt((float)targetCharacter.character.maxHitPoints * tofuSettings.healPercent))));
			useSoundPath = "Audio/SFX/sfx_battle_tofu_use_heal";
			break;
		case TofuType.Spicy:
			targetMeter = ((!(targetCharacter == battleController.playerCharacter)) ? battleController.enemyActionMeter : battleController.playerActionMeter);
			StatusEffectManager.instance.AddActionMeterStatusEffect(targetMeter, new TeamStatBuff(targetMeter, CharacterStatType.Attack, tofuSettings.GetSpicyTofuTier(BattleController.instance.averageCharacterLevelInBattle).bonus, 0f));
			useSoundPath = "Audio/SFX/sfx_battle_tofu_use_spicy";
			break;
		case TofuType.Speedy:
			targetMeter = ((!(targetCharacter == battleController.playerCharacter)) ? battleController.enemyActionMeter : battleController.playerActionMeter);
			targetMeter.progress += 0.3f;
			useSoundPath = "Audio/SFX/sfx_battle_tofu_use_speedy";
			break;
		case TofuType.Sleepy:
		{
			targetMeter = ((!(targetCharacter == battleController.playerCharacter)) ? battleController.playerActionMeter : battleController.enemyActionMeter);
			PortraitSwitcher portraits = ((!(targetCharacter == battleController.playerCharacter)) ? battleController.playerPortraits : battleController.enemyPortraits);
			StatusEffectManager.instance.AddActionMeterStatusEffect(targetMeter, new ActionMeterDisabler(targetMeter, portraits, 3f));
			useSoundPath = "Audio/SFX/sfx_battle_tofu_use_sleepy";
			break;
		}
		case TofuType.Cleanse:
			targetMeter = BattleController.instance.playerActionMeter;
			targetMeter.RemoveAllStatusEffectsByType(StatusEffectType.Debuff);
			targetCharacter.character.RemoveAllStatusEffectsByType(StatusEffectType.Debuff);
			StatusEffectManager.instance.AddActionMeterStatusEffect(targetMeter, new Immunity(targetMeter, 3f));
			BattleController.instance.enemyActionMeter.RemoveAllStatusEffectsByType(StatusEffectType.Buff);
			BattleController.instance.enemyCharacter.character.RemoveAllStatusEffectsByType(StatusEffectType.Buff);
			if (tofuBubble != null)
			{
				Vector3 position = BattleController.instance.playerBattleCamera.camera.WorldToScreenPoint(tofuBubble.tofuSprite.transform.position);
				position = BattleController.instance.guiCamera.ScreenToWorldPoint(position);
				ObjectPool.GetObjectFromResource("Prefabs/FX/Cleanse_Tofu_FX", new Vector3(position.x, position.y, 0f), true);
				Transform transform = ObjectPool.GetObjectFromResource("Prefabs/FX/Cleanse_Text", Vector3.zero, true).transform;
				transform.parent = BattleController.instance.guiCamera.transform;
				transform.localPosition = new Vector3(0f, 0f, 50f);
			}
			useSoundPath = "Audio/SFX/sfx_tofu_cleanse";
			break;
		}
		if (!string.IsNullOrEmpty(useSoundPath))
		{
			GFAudioManager.instance.PlayClipFromResources(useSoundPath, GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
		Object.Destroy(base.gameObject);
	}
}
