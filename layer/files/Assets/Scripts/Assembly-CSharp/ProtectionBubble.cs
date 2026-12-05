using UnityEngine;

public class ProtectionBubble : StatusEffect
{
	private static Vector3 targetScale = new Vector3(0.8f, 0.8f, 0.8f);

	private string bubblePath = string.Empty;

	private ActionMeter targetMeter;

	private BattleCharacter targetBC;

	private float duration;

	private int healOnBreak;

	private GameObject bubblePrefab;

	private BurpBubble bubble;

	private Character target;

	private float deathCounter;

	public override StatusEffectType type
	{
		get
		{
			return StatusEffectType.Buff;
		}
	}

	public override bool isStackable
	{
		get
		{
			return false;
		}
	}

	public override bool isResettable
	{
		get
		{
			return true;
		}
	}

	public override bool isZoomedOut
	{
		get
		{
			return true;
		}
	}

	public ProtectionBubble(string bubblePath, ActionMeter targetMeter, float duration, int healOnBreak = 0)
	{
		this.bubblePath = bubblePath;
		this.targetMeter = targetMeter;
		this.healOnBreak = healOnBreak;
		this.duration = duration;
	}

	public ProtectionBubble(GameObject bubblePrefab, ActionMeter targetMeter, float duration, int healOnBreak = 0)
	{
		this.healOnBreak = healOnBreak;
		this.bubblePrefab = bubblePrefab;
		this.targetMeter = targetMeter;
		this.duration = duration;
	}

	private void HandleCharacterChanged()
	{
		if (target != null)
		{
			target.IncomingDamage -= HandleIncomingDamage;
		}
		targetBC = targetMeter.character;
		target = ((!(targetBC == null)) ? targetBC.character : null);
		if (target != null)
		{
			target.IncomingDamage += HandleIncomingDamage;
		}
	}

	private void HandleIncomingDamage(DamageResult damageResult)
	{
		if (damageResult.abilityData == null || (damageResult.source != null && (!damageResult.source.IsAbilityShiny(damageResult.abilityData) || damageResult.abilityData.shinyEffect.effectType != AbilityShinyEffectType.AddPiercingDamage)))
		{
			damageResult.damage = 0;
			damageResult.luckBonusDamage = 0;
			damageResult.classBonusDamage = 0;
			damageResult.isDodged = false;
		}
		if (0 < healOnBreak)
		{
			bool isPlayerPickup = targetMeter == BattleController.instance.playerActionMeter;
			Vector3 positionInGUICamera = BattleDisplayManager.instance.GetPositionInGUICamera(targetBC, true);
			HeartPickup heartPickup = BattleObjectManager.instance.SpawnPickupAt<HeartPickup>("Prefabs/GUI/Pickups/HeartPickup", positionInGUICamera, isPlayerPickup);
			heartPickup.healAmount = healOnBreak;
		}
		Remove();
	}

	private void UpdateBubbleSize()
	{
		if (bubble != null)
		{
			bubble.scaleGroup.localScale = targetScale + (Vector3.one - targetScale) * (deathCounter / duration);
		}
	}

	protected override void InitEffect()
	{
		targetMeter.CharacterChanged += HandleCharacterChanged;
		HandleCharacterChanged();
		deathCounter = duration;
		if (bubblePrefab != null)
		{
			ObjectPool.instance.AddType(bubblePrefab, 1);
			bubble = ObjectPool.GetObject<BurpBubble>(bubblePrefab.name, Vector3.zero, true);
		}
		else
		{
			if (string.IsNullOrEmpty(bubblePath))
			{
				UpdateBubbleSize();
				return;
			}
			bubble = ObjectPool.GetObjectFromResource<BurpBubble>(bubblePath, Vector3.zero, true);
		}
		if (bubble != null)
		{
			bubble.transform.localScale = targetMeter.character.transform.localScale;
		}
		UpdateBubbleSize();
	}

	protected override void UpdateEffect()
	{
		if (target != null && !BattleController.instance.waiting && !(deathCounter <= 0f))
		{
			deathCounter -= Time.deltaTime;
			UpdateBubbleSize();
			if (deathCounter <= 0f)
			{
				Remove();
			}
		}
	}

	protected override void ResetEffect()
	{
		deathCounter = duration;
		UpdateBubbleSize();
	}

	protected override void RemoveEffect()
	{
		targetMeter.CharacterChanged -= HandleCharacterChanged;
		if (target != null)
		{
			target.IncomingDamage -= HandleIncomingDamage;
		}
		if (bubble != null)
		{
			bubble.Pop();
		}
		targetBC = null;
	}

	protected override void CleanUp()
	{
	}
}
