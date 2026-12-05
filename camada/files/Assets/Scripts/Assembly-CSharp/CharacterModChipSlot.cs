using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class CharacterModChipSlot
{
	private Dictionary<ModChipEffectTriggerType, bool> triggerCheckList = new Dictionary<ModChipEffectTriggerType, bool>();

	private Coroutine danceTickCoroutine;

	private int counterDamage;

	private Character counterTarget;

	private float danceTickCounter;

	private int currencyIncrement;

	private int leftover;

	private BattleController _battleController;

	private ActionMeter _actionMeter;

	private Character _character;

	private ModChipDefinition _modChip;

	public bool isActivated { get; private set; }

	public bool isBattleReady { get; private set; }

	public CharacterModChipSlot(Character character)
	{
		_character = character;
	}

	public void Insert(ModChipDefinition modChip)
	{
		if (modChip == _modChip)
		{
			return;
		}
		if (_modChip != null)
		{
			Remove();
		}
		_modChip = modChip;
		ActivateChip();
	}

	public void Remove()
	{
		if (_modChip != null)
		{
			DeactivateChip();
			_modChip = null;
		}
	}

	public void PrepareChipForBattle(BattleController battleController, ActionMeter actionMeter)
	{
		if (!isBattleReady)
		{
			_battleController = battleController;
			_actionMeter = actionMeter;
			isBattleReady = true;
			ActivateChipForBattle();
		}
	}

	public void UnprepareChipForBattle()
	{
		if (isBattleReady)
		{
			DeactivateChipForBattle();
			isBattleReady = false;
			_battleController = null;
			_actionMeter = null;
		}
	}

	public void ActivateChip()
	{
		if (_modChip == null || isActivated)
		{
			return;
		}
		triggerCheckList.Clear();
		for (int i = 0; i < _modChip.effects.Count; i++)
		{
			ModChipEffect effect = _modChip.effects[i];
			if (effect.triggerType == ModChipEffectTriggerType.OnEquip)
			{
				ProcessEffect(effect, false);
			}
		}
		isActivated = true;
		if (isBattleReady)
		{
			ActivateChipForBattle();
		}
	}

	public void DeactivateChip()
	{
		if (_modChip == null || !isActivated)
		{
			return;
		}
		for (int i = 0; i < _modChip.effects.Count; i++)
		{
			ModChipEffect effect = _modChip.effects[i];
			if (effect.triggerType == ModChipEffectTriggerType.OnEquip)
			{
				ProcessEffect(effect, true);
			}
		}
		if (isBattleReady)
		{
			DeactivateChipForBattle();
		}
		isActivated = false;
	}

	private void ActivateChipForBattle()
	{
		if (_modChip == null || !isActivated || !isBattleReady)
		{
			return;
		}
		_battleController.WaitingEnded += HandleWaitingEnded;
		for (int i = 0; i < _modChip.effects.Count; i++)
		{
			ModChipEffect effect = _modChip.effects[i];
			if (triggerCheckList.ContainsKey(effect.triggerType))
			{
				continue;
			}
			switch (effect.triggerType)
			{
			case ModChipEffectTriggerType.OnDefeatOpponent:
				_character.DamageDealt += HandleOnDefeatOpponent;
				UnityEngine.Debug.Log("Added listener for OnDefeatOpponent");
				break;
			case ModChipEffectTriggerType.OnDefeated:
				_character.Death += HandleOnDefeated;
				break;
			case ModChipEffectTriggerType.OnActive:
				_battleController.CharacterSwappedIn += HandleOnActive;
				_battleController.CharacterSwappedOut += HandleOnActiveReversed;
				UnityEngine.Debug.Log("Added listener for OnActive");
				break;
			case ModChipEffectTriggerType.OnFirstActive:
				_battleController.CharacterSwappedIn += HandleOnFirstActive;
				UnityEngine.Debug.Log("Added listener for OnFirstActive");
				break;
			case ModChipEffectTriggerType.OnIncomingInterrupt:
				_character.IncomingInterrupt += HandleOnIncomingInterrupt;
				UnityEngine.Debug.Log("Added listener for OnIncomingInterrupt");
				break;
			case ModChipEffectTriggerType.OnDamageReceived:
				_character.DamageReceived += HandleOnDamageReceived;
				break;
			case ModChipEffectTriggerType.OnLuckyDuckHit:
				_character.DamageDealt += HandleOnLuckyDuckHit;
				break;
			case ModChipEffectTriggerType.OnDodge:
				_character.Dodged += HandleOnDodge;
				break;
			case ModChipEffectTriggerType.OnOutgoingHeal:
				_character.OutgoingHeal += HandleOnOutgoingHeal;
				break;
			case ModChipEffectTriggerType.OnBattleIntroStarted:
				_battleController.BattleIntroStarted += HandleOnBattleIntroStarted;
				break;
			case ModChipEffectTriggerType.OnDeathComplete:
				break;
			case ModChipEffectTriggerType.OnDanceTick:
				danceTickCounter = 3f;
				danceTickCoroutine = _battleController.StartCoroutine(DanceTick());
				break;
			default:
				continue;
			}
			triggerCheckList.Add(effect.triggerType, true);
		}
	}

	private void DeactivateChipForBattle()
	{
		if (_modChip == null || !isActivated || !isBattleReady)
		{
			return;
		}
		_battleController.WaitingEnded -= HandleWaitingEnded;
		for (int i = 0; i < _modChip.effects.Count; i++)
		{
			ModChipEffect effect = _modChip.effects[i];
			if (effect.triggerType == ModChipEffectTriggerType.OnEquip)
			{
				continue;
			}
			ProcessEffect(effect, true);
			if (!triggerCheckList.ContainsKey(effect.triggerType))
			{
				continue;
			}
			switch (effect.triggerType)
			{
			case ModChipEffectTriggerType.OnDefeatOpponent:
				_character.DamageDealt -= HandleOnDefeatOpponent;
				break;
			case ModChipEffectTriggerType.OnDefeated:
				_character.Death -= HandleOnDefeated;
				break;
			case ModChipEffectTriggerType.OnActive:
				_battleController.CharacterSwappedIn -= HandleOnActive;
				_battleController.CharacterSwappedOut -= HandleOnActiveReversed;
				break;
			case ModChipEffectTriggerType.OnFirstActive:
				_battleController.CharacterSwappedIn -= HandleOnFirstActive;
				break;
			case ModChipEffectTriggerType.OnIncomingInterrupt:
				_character.IncomingInterrupt -= HandleOnIncomingInterrupt;
				break;
			case ModChipEffectTriggerType.OnDamageReceived:
				_character.DamageReceived -= HandleOnDamageReceived;
				break;
			case ModChipEffectTriggerType.OnLuckyDuckHit:
				_character.DamageDealt -= HandleOnLuckyDuckHit;
				break;
			case ModChipEffectTriggerType.OnDodge:
				_character.Dodged -= HandleOnDodge;
				break;
			case ModChipEffectTriggerType.OnOutgoingHeal:
				_character.OutgoingHeal -= HandleOnOutgoingHeal;
				break;
			case ModChipEffectTriggerType.OnBattleIntroStarted:
				_battleController.BattleIntroStarted -= HandleOnBattleIntroStarted;
				break;
			case ModChipEffectTriggerType.OnDeathComplete:
				break;
			case ModChipEffectTriggerType.OnDanceTick:
				if (danceTickCoroutine != null)
				{
					_battleController.StopCoroutine(danceTickCoroutine);
					danceTickCoroutine = null;
				}
				break;
			default:
				continue;
			}
			triggerCheckList.Remove(effect.triggerType);
		}
	}

	private void HandleWaitingEnded()
	{
		if (counterDamage > 0)
		{
			if (counterTarget != null && counterTarget.hitPoints > 0 && _character.hitPoints > 0)
			{
				DamageResult damageResult = new DamageResult(counterDamage, ImpactType.Small, true);
				damageResult.isCounter = true;
				counterTarget.DoDamage(damageResult);
			}
			counterDamage = 0;
			counterTarget = null;
		}
	}

	private void ProcessEffects(ModChipEffectTriggerType triggerType, bool reverse = false, params object[] args)
	{
		UnityEngine.Debug.Log("Process Mod Chip effects for " + triggerType);
		for (int i = 0; i < _modChip.effects.Count; i++)
		{
			ModChipEffect effect = _modChip.effects[i];
			if (effect.triggerType == triggerType && Random.value <= effect.probability)
			{
				ProcessEffect(effect, reverse, args);
			}
		}
	}

	private void ProcessEffect(ModChipEffect effect, bool reverse = false, params object[] args)
	{
		switch (effect.effectType)
		{
		case ModChipEffectType.StatBonus:
			ProcessStatBonusEffect(effect, reverse, args);
			break;
		case ModChipEffectType.StatMultiplier:
			ProcessStatMultiplierEffect(effect, reverse, args);
			break;
		case ModChipEffectType.ActionMeter:
			ProcessActionMeterEffect(effect, reverse, args);
			break;
		case ModChipEffectType.CastTimeMultiplier:
			ProcessCastTimeMultiplierEffect(effect, reverse, args);
			break;
		case ModChipEffectType.DropCoins:
			ProcessDropCoinsEffect(effect, reverse, args);
			break;
		case ModChipEffectType.DropTofu:
			ProcessDropTofuEffect(effect, reverse, args);
			break;
		case ModChipEffectType.CoinDropChance:
			ProcessCoinDropChanceEffect(effect, reverse, args);
			break;
		case ModChipEffectType.TofuDropChance:
			ProcessTofuDropChanceEffect(effect, reverse, args);
			break;
		case ModChipEffectType.CancelInterrupt:
			ProcessCancelInterrupt(effect, reverse, args);
			break;
		case ModChipEffectType.DoDamage:
			ProcessDoDamageEffect(effect, reverse, args);
			break;
		case ModChipEffectType.StatusEffect:
			ProcessStatusEffectEffect(effect, reverse, args);
			break;
		case ModChipEffectType.DoHeal:
			ProcessDoHealEffect(effect, reverse, args);
			break;
		case ModChipEffectType.ModifyHealResult:
			ProcessModifyHealResultEffect(effect, reverse, args);
			break;
		case ModChipEffectType.GoBonus:
			ProcessGoBonusEffect(effect, reverse, args);
			break;
		}
	}

	private void HandleOnDefeated()
	{
		ProcessEffects(ModChipEffectTriggerType.OnDefeated, false);
	}

	private void HandleOnActive(Character character)
	{
		if (_character == character)
		{
			ProcessEffects(ModChipEffectTriggerType.OnActive, false);
		}
	}

	private void HandleOnActiveReversed(Character character)
	{
		if (_character == character)
		{
			ProcessEffects(ModChipEffectTriggerType.OnActive, true);
		}
	}

	private void HandleOnFirstActive(Character character)
	{
		if (_character == character && _battleController.GetSwapInCount(character) == 1)
		{
			ProcessEffects(ModChipEffectTriggerType.OnFirstActive, false);
		}
	}

	private void HandleOnDefeatOpponent(DamageResult damageResult)
	{
		if (damageResult.isKillingBlow && damageResult.target != null && damageResult.target.hitPoints <= 0)
		{
			ProcessEffects(ModChipEffectTriggerType.OnDefeatOpponent, false, damageResult.target);
		}
	}

	private void HandleOnIncomingInterrupt(InterruptResult result)
	{
		ProcessEffects(ModChipEffectTriggerType.OnIncomingInterrupt, false, result);
	}

	private void HandleOnDamageReceived(DamageResult result)
	{
		if (!result.isDodged && !result.isCounter && result.isKillingBlow)
		{
			ProcessEffects(ModChipEffectTriggerType.OnDamageReceived, false);
		}
	}

	private void HandleOnLuckyDuckHit(DamageResult result)
	{
		if (!result.isDodged && result.luckBonusDamage >= 1)
		{
			ProcessEffects(ModChipEffectTriggerType.OnLuckyDuckHit, false);
		}
	}

	private void HandleOnDodge(DamageResult damageResult)
	{
		ProcessEffects(ModChipEffectTriggerType.OnDodge, false);
	}

	private void HandleOnOutgoingHeal(HealResult result)
	{
		ProcessEffects(ModChipEffectTriggerType.OnOutgoingHeal, false, result);
	}

	private void HandleOnBattleIntroStarted()
	{
		ProcessEffects(ModChipEffectTriggerType.OnBattleIntroStarted, false);
	}

	[DebuggerHidden]
	private IEnumerator DanceTick()
	{
		while (true)
		{
			if (_actionMeter.character != null && _character == _actionMeter.character.character && !_battleController.waiting)
			{
				danceTickCounter -= Time.deltaTime;
				if (danceTickCounter <= 0f)
				{
					ActionMeterSpeedModifier modifier = _actionMeter.GetStatusEffect<ActionMeterSpeedModifier>();
					if (modifier != null && modifier.type == StatusEffectType.Buff)
					{
						ProcessEffects(ModChipEffectTriggerType.OnDanceTick, false);
					}
					danceTickCounter += 3f;
				}
			}
			yield return null;
		}
	}

	private void ProcessActionMeterEffect(ModChipEffect effect, bool reverse = false, params object[] args)
	{
		if (!isBattleReady || effect.actionMeterEffect != ActionMeterEffect.SpeedBonus)
		{
			return;
		}
		if (reverse)
		{
			_actionMeter.RemoveStatusEffect<ActionMeterSpeedModifier>();
		}
		else
		{
			StatusEffectManager.instance.AddActionMeterStatusEffect(_actionMeter, new ActionMeterSpeedModifier(_actionMeter, effect.intValue, effect.floatValue));
		}
	}

	private void ProcessStatBonusEffect(ModChipEffect effect, bool reverse = false, params object[] args)
	{
		int amount = reverse ? (-effect.intValue) : effect.intValue;
		switch (effect.statType)
		{
		case CharacterStatType.HitPoints:
			_character.hitPointsBonus += amount;
			break;
		case CharacterStatType.Attack:
			_character.attackBonus += amount;
			break;
		case CharacterStatType.Speed:
			_character.speedBonus += amount;
			break;
		case CharacterStatType.Luck:
			_character.luckBonus += amount;
			break;
		case CharacterStatType.Dodge:
			_character.dodgeBonus += amount;
			break;
		}
	}

	private void ProcessStatMultiplierEffect(ModChipEffect effect, bool reverse = false, params object[] args)
	{
		float amount = reverse ? (0f - effect.floatValue) : effect.floatValue;
		switch (effect.statType)
		{
		case CharacterStatType.HitPoints:
			_character.baseHitPointsMultiplier += amount;
			break;
		case CharacterStatType.Attack:
			_character.baseAttackMultiplier += amount;
			break;
		case CharacterStatType.Speed:
			_character.baseSpeedMultiplier += amount;
			break;
		case CharacterStatType.Luck:
			_character.baseLuckMultiplier += amount;
			break;
		case CharacterStatType.Dodge:
			_character.baseDodgeMultiplier += amount;
			break;
		}
	}

	private void ProcessCastTimeMultiplierEffect(ModChipEffect effect, bool reverse = false, params object[] args)
	{
		_character.castTimeModifier += reverse ? (0f - effect.floatValue) : effect.floatValue;
		UnityEngine.Debug.Log("Adjust Cast Time Modifier by " + (reverse ? (0f - effect.floatValue) : effect.floatValue));
	}

	private void ProcessDropCoinsEffect(ModChipEffect effect, bool reverse = false, params object[] args)
	{
		if (!reverse)
		{
			Character character = (Character)args[0];
			BattleCharacter battleCharacter = (character == _battleController.playerCharacter.character) ? _battleController.playerCharacter : _battleController.enemyCharacter;
			_battleController.StartCoroutine(PlayCoinsplosion(effect.intValue, battleCharacter));
		}
	}

	[DebuggerHidden]
	private IEnumerator PlayCoinsplosion(int count, BattleCharacter character)
	{
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_results_coinsadd", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0.1f, false, false);
		ParticleSystem pSystem = ObjectPool.GetObjectFromResource<ParticleSystem>("Prefabs/GUI/VictoryCoin_Particle System", Vector3.zero, false);
		WalletGUI walletGUI = _battleController.walletGUI;
		currencyIncrement = Mathf.Max(1, Mathf.FloorToInt(count / pSystem.maxParticles));
		leftover = (pSystem.maxParticles < count) ? (count % pSystem.maxParticles) : 0;
		ParticleSystem.EmissionModule emission = pSystem.emission;
		emission.SetBursts(new ParticleSystem.Burst[1]
		{
			new ParticleSystem.Burst(0f, (short)count)
		});
		Vector3 newPosition = BattleDisplayManager.instance.GetPositionInGUICamera(character, true);
		newPosition.z = -300f;
		pSystem.transform.position = newPosition;
		pSystem.gameObject.SetActive(true);
		walletGUI.particleAttractor.ParticleDestroyed += HandleOnParticleDestroyed;
		walletGUI.particleAttractor.AttractParticleSystem(pSystem);
		while (walletGUI.particleAttractor.numParticleSystems >= 1)
		{
			yield return null;
		}
		walletGUI.particleAttractor.ParticleDestroyed -= HandleOnParticleDestroyed;
		ObjectPool.PoolObject(pSystem.gameObject, false);
	}

	private void HandleOnParticleDestroyed()
	{
		int amount = currencyIncrement;
		if (leftover > 0)
		{
			amount++;
			leftover--;
		}
		_battleController.walletGUI.AddToWallet(amount);
	}

	private void ProcessDropTofuEffect(ModChipEffect effect, bool reverse = false, params object[] args)
	{
	}

	private void ProcessCoinDropChanceEffect(ModChipEffect effect, bool reverse = false, params object[] args)
	{
		if (isBattleReady)
		{
			float amount = (float)effect.intValue * 0.01f;
			BattleObjectManager.instance.spawnChanceCoinBonus += reverse ? (0f - amount) : amount;
		}
	}

	private void ProcessTofuDropChanceEffect(ModChipEffect effect, bool reverse = false, params object[] args)
	{
		if (isBattleReady)
		{
			float amount = (float)effect.intValue * 0.01f;
			BattleObjectManager.instance.spawnChanceTofuBonus += reverse ? (0f - amount) : amount;
		}
	}

	private void ProcessCancelInterrupt(ModChipEffect effect, bool reverse = false, params object[] args)
	{
		if (isBattleReady && !reverse)
		{
			InterruptResult result = (InterruptResult)args[0];
			result.isInterrupted = false;
		}
	}

	private void ProcessDoDamageEffect(ModChipEffect effect, bool reverse = false, params object[] args)
	{
		if (!isBattleReady || reverse)
		{
			return;
		}
		if (counterTarget == null)
		{
			if (effect.targetType == TargetType.Friendly)
			{
				counterTarget = _battleController.playerParty.Contains(_character) ? _battleController.playerCharacter.character : _battleController.enemyCharacter.character;
			}
			else if (effect.targetType == TargetType.Enemy)
			{
				counterTarget = _battleController.playerParty.Contains(_character) ? _battleController.enemyCharacter.character : _battleController.playerCharacter.character;
			}
		}
		counterDamage += effect.intValue;
		if (!_battleController.waiting)
		{
			HandleWaitingEnded();
		}
	}

	private void ProcessStatusEffectEffect(ModChipEffect effect, bool reverse = false, params object[] args)
	{
		if (!isBattleReady)
		{
			return;
		}
		bool isPlayer = _character == _battleController.playerCharacter.character;
		BattleCharacter casterCharacter = isPlayer ? _battleController.playerCharacter : _battleController.enemyCharacter;
		BattleCharacter targetCharacter = null;
		Character target = null;
		ActionMeter targetMeter = null;
		PortraitSwitcher portraits = null;
		if (effect.targetType == TargetType.Friendly)
		{
			targetCharacter = isPlayer ? _battleController.playerCharacter : _battleController.enemyCharacter;
			target = targetCharacter.character;
			targetMeter = isPlayer ? _battleController.playerActionMeter : _battleController.enemyActionMeter;
			portraits = isPlayer ? _battleController.playerPortraits : _battleController.enemyPortraits;
		}
		else if (effect.targetType == TargetType.Enemy)
		{
			targetCharacter = isPlayer ? _battleController.enemyCharacter : _battleController.playerCharacter;
			target = targetCharacter.character;
			targetMeter = isPlayer ? _battleController.enemyActionMeter : _battleController.playerActionMeter;
			portraits = isPlayer ? _battleController.enemyPortraits : _battleController.playerPortraits;
		}
		StatusEffectData data = effect.statusEffectData;
		switch (effect.statusEffect)
		{
		case StatusEffectName.ActionMeterDisabler:
			if (!reverse)
			{
				StatusEffectManager.instance.AddActionMeterStatusEffect(targetMeter, new ActionMeterDisabler(targetMeter, portraits, effect.floatValue));
			}
			break;
		case StatusEffectName.ActionMeterSpeedModifier:
			if (!reverse)
			{
				StatusEffectManager.instance.AddActionMeterStatusEffect(targetMeter, new ActionMeterSpeedModifier(targetMeter, effect.intValue, effect.floatValue));
			}
			break;
		case StatusEffectName.AttackDrone:
			if (!reverse)
			{
				Drone drone = ObjectPool.GetObjectFromResource<Drone>(data.stringValue1, casterCharacter.model.position, true);
				if (drone != null)
				{
					drone.transform.localScale = casterCharacter.transform.localScale;
				}
				StatusEffectManager.instance.AddActionMeterStatusEffect(targetMeter, new AttackDrone(drone, targetMeter, _character, data.floatValue1, data.intValue1, data.floatValue2));
			}
			break;
		case StatusEffectName.BuffDropper:
			if (!reverse)
			{
				string path = string.IsNullOrEmpty(data.stringValue1) ? "Prefabs/FX/BeatBox" : data.stringValue1;
				Beatbox beatbox = ObjectPool.GetObjectFromResource<Beatbox>(path, targetCharacter.model.position, true);
				if (beatbox != null)
				{
					beatbox.transform.localScale = targetCharacter.transform.localScale;
				}
				StatusEffectManager.instance.AddActionMeterStatusEffect(targetMeter, new BuffDropper(beatbox, targetMeter, data.beatBoxType, data.intValue1, data.floatValue1, data.floatValue2));
			}
			break;
		case StatusEffectName.Smokescreen:
			if (!reverse)
			{
				SmokeBomb smokeBomb = ObjectPool.GetObjectFromResource<SmokeBomb>(data.stringValue1, targetCharacter.model.position, true);
				if (smokeBomb != null)
				{
					smokeBomb.InitWithCharacter(targetCharacter);
				}
				StatusEffectManager.instance.AddActionMeterStatusEffect(targetMeter, new Smokescreen(smokeBomb, targetMeter, data.floatValue1, Mathf.RoundToInt(data.floatValue2 * 100f), data.intValue1));
			}
			break;
		case StatusEffectName.TeamStatBuff:
			if (!reverse)
			{
				StatusEffectManager.instance.AddActionMeterStatusEffect(targetMeter, new TeamStatBuff(targetMeter, effect.statType, effect.intValue, 0f));
			}
			break;
		case StatusEffectName.Cute:
			if (!reverse)
			{
				StatusEffectManager.instance.AddCharacterStatusEffect(target, new Cute(target, targetMeter, effect.floatValue));
			}
			break;
		case StatusEffectName.KnockedOut:
			if (!reverse)
			{
				StatusEffectManager.instance.AddCharacterStatusEffect(target, new KnockedOut(target, effect.floatValue));
			}
			break;
		case StatusEffectName.AbilityBlocker:
			if (!reverse)
			{
				UnityEngine.Debug.Log(targetMeter.tag);
				StatusEffectManager.instance.AddActionMeterStatusEffect(targetMeter, new AbilityBlocker(targetMeter, data.floatValue1));
			}
			break;
		case StatusEffectName.Cuteness:
			if (!reverse)
			{
				StatusEffectManager.instance.AddActionMeterStatusEffect(targetMeter, new Cuteness(targetMeter, effect.floatValue, 0f));
			}
			break;
		}
	}

	private void ProcessDoHealEffect(ModChipEffect effect, bool reverse = false, params object[] args)
	{
		if (!isBattleReady || reverse)
		{
			return;
		}
		Character target = null;
		if (effect.targetType == TargetType.Friendly)
		{
			target = (_character == _battleController.playerCharacter.character) ? _character : _battleController.enemyCharacter.character;
		}
		else if (effect.targetType == TargetType.Enemy)
		{
			target = (_character != _battleController.playerCharacter.character) ? _character : _battleController.enemyCharacter.character;
		}
		target.DoHeal(new HealResult(null, target, effect.intValue));
	}

	private void ProcessModifyHealResultEffect(ModChipEffect effect, bool reverse = false, params object[] args)
	{
		if (isBattleReady && !reverse)
		{
			HealResult result = (HealResult)args[0];
			result.amount = Mathf.CeilToInt(effect.floatValue * (float)(effect.intValue + result.amount));
		}
	}

	private void ProcessGoBonusEffect(ModChipEffect effect, bool reverse = false, params object[] args)
	{
		if (isBattleReady)
		{
			_battleController.goTapBonusMultiplier += reverse ? (0f - effect.floatValue) : effect.floatValue;
		}
	}
}
