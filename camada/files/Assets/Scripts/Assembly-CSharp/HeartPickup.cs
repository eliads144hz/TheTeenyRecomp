using UnityEngine;

public class HeartPickup : BattlePickup
{
	public int healAmount = 2;

	private BonusDropSettings bonusDropSettings;

	private void Start()
	{
		bonusDropSettings = GameManager.instance.gameSettings.bonusDropSettings;
	}

	protected override Vector3 GetDestination()
	{
		return ((!_isPlayerPickup) ? BattleController.instance.enemyPortraits : BattleController.instance.playerPortraits).uiItem.transform.position;
	}

	protected override void Collected()
	{
		ActionMeter actionMeter = ((!_isPlayerPickup) ? BattleController.instance.enemyActionMeter : BattleController.instance.playerActionMeter);
		if (actionMeter.character != null && actionMeter.character.character != null && !actionMeter.character.character.isDead)
		{
			int amount = Mathf.Max(bonusDropSettings.heartHealMin, Mathf.CeilToInt((float)actionMeter.character.character.maxHitPoints * bonusDropSettings.heartHealPercent));
			actionMeter.character.character.DoHeal(new HealResult(null, actionMeter.character.character, amount));
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_battle_tofu_use_heal", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
	}
}
