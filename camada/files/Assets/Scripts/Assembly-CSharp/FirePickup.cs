using UnityEngine;

public class FirePickup : BattlePickup
{
	public int attackAmount = 2;

	private BonusDropSettings bonusDropSettings;

	private void Start()
	{
		bonusDropSettings = GameManager.instance.gameSettings.bonusDropSettings;
	}

	protected override Vector3 GetDestination()
	{
		if (!_isPlayerPickup)
		{
			return BattleController.instance.enemyActionMeter.backSprite.transform.position + new Vector3(BattleController.instance.enemyActionMeter.backSprite.dimensions.x * 0.75f * -0.5f, 0f, 0f);
		}
		return BattleController.instance.playerActionMeter.backSprite.transform.position + new Vector3(BattleController.instance.playerActionMeter.backSprite.dimensions.x * 0.5f, 0f, 0f);
	}

	protected override void Collected()
	{
		ActionMeter actionMeter = ((!_isPlayerPickup) ? BattleController.instance.enemyActionMeter : BattleController.instance.playerActionMeter);
		if (BattleController.instance.isBattleRunning)
		{
			TofuSettings.SpicyTofuTier blueFireTier = bonusDropSettings.GetBlueFireTier(BattleController.instance.averageCharacterLevelInBattle);
			StatusEffectManager.instance.AddActionMeterStatusEffect(actionMeter, new TeamStatBuff(actionMeter, CharacterStatType.Attack, blueFireTier.bonus, 0f));
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_battle_tofu_use_spicy", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
	}
}
