using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using DG.Tweening;
using UnityEngine;

public abstract class AbilityScript
{
	public static Dictionary<CharacterClass, CharacterClass> classStrengths;

	public static Dictionary<CharacterClass, CharacterClass> classWeaknesses;

	private static int MODCHIP_SIMPLY_STUNNING_UID;

	protected AbilityData _abilityData;

	protected BattleCharacter _caster;

	protected BattleCharacter _target;

	protected BattleCamera _casterCamera;

	protected BattleCamera _targetCamera;

	protected List<Character> _casterParty;

	protected List<Character> _targetParty;

	protected ActionMeter _casterMeter;

	protected ActionMeter _targetMeter;

	protected PortraitSwitcher _casterPortraits;

	protected PortraitSwitcher _targetPortraits;

	protected float _abilityPosition;

	private List<BattleCharacter> otherTargetCharacters = new List<BattleCharacter>();

	protected bool isAbilityShiny;

	protected Vector3 targetTopPosition
	{
		get
		{
			Camera guiCamera = BattleController.instance.guiCamera;
			return guiCamera.ScreenToWorldPoint(_casterCamera.camera.WorldToScreenPoint(_target.top.position));
		}
	}

	static AbilityScript()
	{
		classStrengths = new Dictionary<CharacterClass, CharacterClass>();
		classStrengths.Add((CharacterClass)5, (CharacterClass)0);
		classStrengths.Add((CharacterClass)0, (CharacterClass)1);
		classStrengths.Add((CharacterClass)1, (CharacterClass)2);
		classStrengths.Add((CharacterClass)2, (CharacterClass)3);
		classStrengths.Add((CharacterClass)3, (CharacterClass)4);
		classStrengths.Add((CharacterClass)4, (CharacterClass)5);
		classWeaknesses = new Dictionary<CharacterClass, CharacterClass>();
		classWeaknesses.Add((CharacterClass)5, (CharacterClass)4);
		classWeaknesses.Add((CharacterClass)0, (CharacterClass)5);
		classWeaknesses.Add((CharacterClass)1, (CharacterClass)0);
		classWeaknesses.Add((CharacterClass)2, (CharacterClass)1);
		classWeaknesses.Add((CharacterClass)3, (CharacterClass)2);
		classWeaknesses.Add((CharacterClass)4, (CharacterClass)3);
		MODCHIP_SIMPLY_STUNNING_UID = 31;
	}

	public void Init(AbilityData abilityData, BattleCharacter caster, BattleCharacter target)
	{
		_abilityData = abilityData;
		_caster = caster;
		_target = target;
		_casterCamera = (caster == BattleController.instance.playerCharacter) ? BattleController.instance.playerBattleCamera : BattleController.instance.enemyBattleCamera;
		_targetCamera = (_target == BattleController.instance.playerCharacter) ? BattleController.instance.playerBattleCamera : BattleController.instance.enemyBattleCamera;
		_casterParty = new List<Character>();
		_casterParty.Add(caster.character);
		_targetParty = new List<Character>();
		_targetParty.Add(target.character);
		_casterPortraits = (_caster == BattleController.instance.playerCharacter) ? BattleController.instance.playerPortraits : BattleController.instance.enemyPortraits;
		_targetPortraits = (_target == BattleController.instance.playerCharacter) ? BattleController.instance.playerPortraits : BattleController.instance.enemyPortraits;
		InitMeters();
		OnInitialized();
	}

	public void Init(AbilityData abilityData, BattleCharacter caster, BattleCharacter target, List<Character> casterParty, List<Character> targetParty, float abilityPosition)
	{
		_abilityData = abilityData;
		_caster = caster;
		_target = target;
		_casterCamera = (caster == BattleController.instance.playerCharacter) ? BattleController.instance.playerBattleCamera : BattleController.instance.enemyBattleCamera;
		_targetCamera = (_target == BattleController.instance.playerCharacter) ? BattleController.instance.playerBattleCamera : BattleController.instance.enemyBattleCamera;
		_casterParty = casterParty;
		_targetParty = targetParty;
		_casterPortraits = (_caster == BattleController.instance.playerCharacter) ? BattleController.instance.playerPortraits : BattleController.instance.enemyPortraits;
		_targetPortraits = (_target == BattleController.instance.playerCharacter) ? BattleController.instance.playerPortraits : BattleController.instance.enemyPortraits;
		_abilityPosition = abilityPosition;
		InitMeters();
		OnInitialized();
	}

	private void InitMeters()
	{
		_casterMeter = (_caster == BattleController.instance.playerCharacter) ? BattleController.instance.playerActionMeter : BattleController.instance.enemyActionMeter;
		if (_abilityData.targetType == TargetType.Enemy)
		{
			_targetMeter = (_caster == BattleController.instance.playerCharacter) ? BattleController.instance.enemyActionMeter : BattleController.instance.playerActionMeter;
		}
		else
		{
			_targetMeter = (_caster == BattleController.instance.playerCharacter) ? BattleController.instance.playerActionMeter : BattleController.instance.enemyActionMeter;
		}
	}

	protected void OnInitialized()
	{
		if (_abilityData.numChargesRequired < 1)
		{
			if (!string.IsNullOrEmpty(_abilityData.soundPath))
			{
				GFAudioManager.instance.PlayClipFromResources(_abilityData.soundPath, GFAudioManager.SFX_GROUP, string.Empty, 1f, _abilityData.soundDelay, false, false);
			}
		}
		else
		{
			int chargeCount = _casterMeter.GetAbilityChargeCount(_caster.character, _abilityData);
			if (!string.IsNullOrEmpty(_abilityData.castSoundPath))
			{
				GFAudioManager.instance.PlayClipFromResources(_abilityData.castSoundPath, GFAudioManager.SFX_GROUP, string.Empty, 1f, _abilityData.castSoundDelay, false, false);
			}
			if (chargeCount == _abilityData.numChargesRequired && !string.IsNullOrEmpty(_abilityData.soundPath))
			{
				GFAudioManager.instance.PlayClipFromResources(_abilityData.soundPath, GFAudioManager.SFX_GROUP, string.Empty, 1f, _abilityData.soundDelay, false, false);
			}
		}
		if (_abilityData.voSoundPaths.Count > 0 && Random.value < _abilityData.voSoundProbability)
		{
			int index = Random.Range(0, _abilityData.voSoundPaths.Count);
			GFAudioManager.instance.PlayClipFromResources(_abilityData.voSoundPaths[index], GFAudioManager.VOICEOVER_GROUP, string.Empty, 1f, _abilityData.voSoundDelays[index], false, false);
		}
		_targetMeter.CharacterChanged += HandleCharacterChanged;
		_caster.animatorEventListener.EventTriggered += HandleEventTriggered;
		if (_caster.faceAnimatorEventListener != null)
		{
			_caster.faceAnimatorEventListener.EventTriggered += HandleFaceEventTriggered;
		}
		if (_caster.extrasAnimatorEventListener != null)
		{
			_caster.extrasAnimatorEventListener.EventTriggered += HandleExtrasEventTriggered;
		}
		_casterCamera.OffsetInStart += HandleOffsetInStart;
		_casterCamera.OffsetOutStart += HandleOffsetOutStart;
		if (_abilityData.targetType == TargetType.Friendly)
		{
			_casterCamera.OffsetInStart += HandleShowingTeam;
		}
		else
		{
			_casterCamera.OffsetInComplete += HandleShowingTeam;
		}
		_casterCamera.OffsetOutComplete += HandleRemovingTeam;
		isAbilityShiny = _caster.character.IsAbilityShiny(_abilityData);
		if (isAbilityShiny && _abilityData.shinyEffect.triggerType == AbilityShinyEffectTriggerType.OnInit)
		{
			ProcessShinyEffect();
		}
	}

	private bool IsHealOrBuffBlocked(AbilityData ability)
	{
		if (ability.type == AbilityType.StatusEffect)
		{
			StatusEffectName effect = ability.statusEffect;
			if (effect == StatusEffectName.ActionMeterSpeedModifier)
			{
				if (ability.intValue1 > 0)
				{
					return true;
				}
			}
			else if (effect == StatusEffectName.TeamStatBuff || effect == StatusEffectName.Immunity || effect == StatusEffectName.CharacterStatBuff)
			{
				return true;
			}
		}
		else
		{
			if (ability.type == AbilityType.Heal)
			{
				return true;
			}
			if (ability.type == AbilityType.ActionMeter && (ability.actionMeterEffect == ActionMeterEffect.Speed || ability.actionMeterEffect == ActionMeterEffect.SpeedBonus))
			{
				return true;
			}
		}
		return false;
	}

	protected void ProcessAbility()
	{
		UnityEngine.Debug.Log("[PortBattle] processAbility " + _abilityData.abilityName + " type=" + _abilityData.type + " eff=" + _abilityData.statusEffect + " atk=" + _caster.character.tempAttackBonus); // PORTDEBUG-TEMP
		if (IsHealOrBuffBlocked(_abilityData) && _casterMeter.GetStatusEffect<HealBuffBlocker>() != null)
		{
			BattleDisplayManager.instance.ShowMessage(Language.Get("BLOCKED", "ABILS,CHIPS,ACHVS,LDBS"), _casterMeter.character, false);
			return;
		}
		switch (_abilityData.type)
		{
		case AbilityType.Attack:
		{
			int hits = 0;
			bool dodged = false;
			DamageResult result = null;
			if (_abilityData.targetCount == TargetCount.All)
			{
				int amount = (isAbilityShiny && _abilityData.shinyEffect.effectType == AbilityShinyEffectType.ModifyAbilityValues) ? _abilityData.shinyEffect.intValue1 : _abilityData.intValue1;
				Character casterCharacter = _caster.character;
				int attack = Mathf.FloorToInt((float)casterCharacter.AttackAbilityPositionModified(_abilityPosition) * casterCharacter.attackModifier);
				int total = Mathf.Max(1, attack + amount + _caster.character.GetTempAttackBonusForSlotPosition(_abilityPosition));
				int count = 0;
				for (int i = 0; i < _targetParty.Count; i++)
				{
					if (!_targetParty[i].isDead && (_targetParty[i].characterDefinition.characterName != "Shadow Fig" || _targetParty[i] == _target.character))
					{
						count++;
					}
				}
				int splitDamage = Mathf.FloorToInt((float)total / (float)count);
				int mainDamage = total % count + splitDamage;
				for (int j = 0; j < _targetParty.Count; j++)
				{
					if (_targetParty[j] == _target.character)
					{
						result = GetDamageResult(_caster.character, _targetParty[j], mainDamage, ImpactType.Normal, true);
						_targetParty[j].DoDamage(result);
						hits += (!result.isDodged) ? 1 : 0;
						if (result.isDodged)
						{
							dodged = true;
						}
					}
					else if (!_targetParty[j].isDead && _targetParty[j].characterDefinition.characterName != "Shadow Fig")
					{
						result = GetDamageResult(_caster.character, _targetParty[j], splitDamage, ImpactType.Normal, true);
						_targetParty[j].DoDamage(result);
						hits += (!result.isDodged) ? 1 : 0;
					}
				}
			}
			else if (_abilityData.targetCount == TargetCount.Single)
			{
				result = GetDamageResult(_caster.character, _target.character, _abilityData, ImpactType.Normal, true);
				_target.character.DoDamage(result);
				dodged = result.isDodged;
				hits = (!dodged) ? 1 : 0;
			}
			else if (_abilityData.targetCount == TargetCount.SelfAndTarget)
			{
				result = GetDamageResult(_caster.character, _target.character, _abilityData, ImpactType.Normal, true);
				_target.character.DoDamage(result);
				dodged = result.isDodged;
				_caster.character.DoDamage(GetDamageResult(_caster.character, _caster.character, _abilityData, ImpactType.None, true));
				hits = (!dodged) ? 1 : 0;
			}
			if (_abilityData.secondaryStatusEffect != StatusEffectName.None && _target.character.isAlive)
			{
				StatusEffectData secondaryData = _abilityData.secondaryStatusEffectData;
				if ((secondaryData.ignoresDodge || !dodged) && result.totalDamage >= 1 && secondaryData.probability > 0f && Random.value <= secondaryData.probability)
				{
					if (isAbilityShiny && _abilityData.shinyEffect.effectType == AbilityShinyEffectType.ModifySecondaryStatusEffect)
					{
						ProcessStatusEffect(_abilityData.secondaryStatusEffect, GetShinyStatusEffectData());
					}
					else
					{
						ProcessStatusEffect(_abilityData.secondaryStatusEffect, _abilityData.secondaryStatusEffectData);
					}
				}
			}
			if (hits > 0 || !dodged)
			{
				if (isAbilityShiny && hits > 0 && _abilityData.shinyEffect.triggerType == AbilityShinyEffectTriggerType.OnHit)
				{
					ProcessShinyEffect();
				}
				if (!dodged)
				{
					CheckForItemSpawns();
				}
			}
			break;
		}
		case AbilityType.BuffOrDebuff:
			StatusEffectManager.instance.AddActionMeterStatusEffect(_targetMeter, new TeamStatBuff(_targetMeter, _abilityData.statType, _abilityData.intValue1, _abilityData.floatValue1));
			break;
		case AbilityType.StatusEffect:
			if (isAbilityShiny && _abilityData.shinyEffect.effectType == AbilityShinyEffectType.ModifyAbilityValues)
			{
				ProcessStatusEffect(_abilityData.statusEffect, GetShinyStatusEffectData());
			}
			else
			{
				ProcessStatusEffect(_abilityData.statusEffect);
			}
			if (_abilityData.secondaryStatusEffect != StatusEffectName.None && !_target.character.isDead)
			{
				StatusEffectData secondaryData2 = _abilityData.secondaryStatusEffectData;
				if (secondaryData2.probability > 0f && Random.value <= secondaryData2.probability)
				{
					if (isAbilityShiny && _abilityData.shinyEffect.effectType == AbilityShinyEffectType.ModifySecondaryStatusEffect)
					{
						ProcessStatusEffect(_abilityData.secondaryStatusEffect, GetShinyStatusEffectData());
					}
					else
					{
						ProcessStatusEffect(_abilityData.secondaryStatusEffect, _abilityData.secondaryStatusEffectData);
					}
				}
			}
			if (isAbilityShiny && _abilityData.shinyEffect.triggerType == AbilityShinyEffectTriggerType.OnHit)
			{
				ProcessShinyEffect();
			}
			break;
		case AbilityType.ActionMeter:
			switch (_abilityData.actionMeterEffect)
			{
			case ActionMeterEffect.Speed:
				StatusEffectManager.instance.AddActionMeterStatusEffect(_targetMeter, new ActionMeterSpeedModifier(_targetMeter, _abilityData.floatValue1, _abilityData.floatValue2));
				break;
			case ActionMeterEffect.Block:
				StatusEffectManager.instance.AddActionMeterStatusEffect(_targetMeter, new ActionMeterBlocker(_targetMeter, _abilityData.floatValue1, _abilityData.floatValue2));
				break;
			case ActionMeterEffect.Fill:
				_targetMeter.progress += _abilityData.floatValue1;
				break;
			case ActionMeterEffect.SpeedBonus:
				StatusEffectManager.instance.AddActionMeterStatusEffect(_targetMeter, new ActionMeterSpeedModifier(_targetMeter, _abilityData.intValue1, _abilityData.floatValue2));
				break;
			case ActionMeterEffect.Disable:
				StatusEffectManager.instance.AddActionMeterStatusEffect(_targetMeter, new ActionMeterDisabler(_targetMeter, _targetPortraits, _abilityData.floatValue2));
				break;
			}
			break;
		case AbilityType.Heal:
		{
			int healAmount = (isAbilityShiny && _abilityData.shinyEffect.effectType == AbilityShinyEffectType.ModifyAbilityValues) ? _abilityData.shinyEffect.intValue1 : _abilityData.intValue1;
			int total2 = _caster.character.AttackAbilityPositionModified(_abilityPosition) + healAmount + _caster.character.GetTempAttackBonusForSlotPosition(_abilityPosition);
			List<Character> healed = new List<Character>();
			if (_abilityData.targetType == TargetType.Enemy || _abilityData.targetType == TargetType.All)
			{
				return;
			}
			if (_abilityData.targetCount == TargetCount.All)
			{
				int index = _targetParty.IndexOf(_caster.character);
				int count2 = 0;
				for (int k = 0; k < _targetParty.Count; k++)
				{
					if (!_targetParty[index].isDead && (_targetParty[index].characterDefinition.characterName != "Shadow Fig" || _targetParty[index] == _caster.character))
					{
						healed.Add(_targetParty[index]);
						count2++;
					}
					index++;
					if (index >= _targetParty.Count)
					{
						index = 0;
					}
				}
				int amountTotal = Mathf.Max(1, total2);
				int split = Mathf.FloorToInt((float)amountTotal / (float)count2);
				List<int> amounts = new List<int>();
				if (count2 > 0)
				{
					int casterAmount = amountTotal % count2 + split;
					int overflow = 0;
					for (int m = 0; m < count2; m++)
					{
						Character c = healed[m];
						int value;
						if (c == _caster.character)
						{
							amounts.Add(Mathf.Min(c.maxHitPoints, c.hitPoints + casterAmount) - c.hitPoints);
							value = c.hitPoints + casterAmount;
						}
						else
						{
							amounts.Add(Mathf.Min(c.maxHitPoints, c.hitPoints + split) - c.hitPoints);
							value = c.hitPoints + split;
						}
						overflow += Mathf.Max(value, c.maxHitPoints) - c.maxHitPoints;
					}
					while (overflow > 0)
					{
						int remaining = overflow;
						bool done = false;
						for (int n = 0; n < count2; n++)
						{
							if (healed[n].hitPoints + amounts[n] < healed[n].maxHitPoints)
							{
								amounts[n] = amounts[n] + 1;
								remaining--;
								if (remaining == 0)
								{
									done = true;
									break;
								}
							}
						}
						if (done || overflow == remaining)
						{
							break;
						}
						overflow = remaining;
					}
					for (int num = 0; num < count2; num++)
					{
						healed[num].DoHeal(GetHealResult(_caster.character, healed[num], amounts[num]));
					}
				}
			}
			else if (_abilityData.targetCount == TargetCount.Single)
			{
				healed.Add(_target.character);
				_target.character.DoHeal(GetHealResult(_caster.character, _target.character, Mathf.Max(1, total2)));
			}
			else
			{
				healed.Add(_caster.character);
				_caster.character.DoHeal(GetHealResult(_caster.character, _caster.character, Mathf.Max(1, total2)));
			}
			Character voiceCharacter = healed.FindAll((Character obj) => _caster.character != obj).GetRandomItem();
			if (voiceCharacter != null)
			{
				BattleCharacterSounds.BattleCharacterSoundData healSounds = voiceCharacter.characterDefinition.sounds.healSounds;
				if (healSounds.soundPaths.Count >= 1 && Random.value < healSounds.probability)
				{
					GFAudioManager.instance.PlayClipFromResources(healSounds.GetRandomSound(), GFAudioManager.VOICEOVER_GROUP, string.Empty, 1f, 0f, false, false);
				}
			}
			break;
		}
		}
	}

	private StatusEffectData GetShinyStatusEffectData()
	{
		AbilityShinyEffect shiny = _abilityData.shinyEffect;
		StatusEffectData data = new StatusEffectData();
		data.intValue1 = shiny.intValue1;
		data.intValue2 = shiny.intValue2;
		data.floatValue1 = shiny.floatValue1;
		data.floatValue2 = shiny.floatValue2;
		data.stringValue1 = shiny.stringValue1;
		return data;
	}

	protected void ProcessStatusEffect(StatusEffectName effect, StatusEffectData data = null, Character character = null, ActionMeter meter = null, PortraitSwitcher portraits = null)
	{
		StatusEffectData effectData;
		if (data == null)
		{
			effectData = new StatusEffectData();
			effectData.intValue1 = _abilityData.intValue1;
			if (_abilityData.statusEffect == StatusEffectName.TeamStatBuff)
			{
				effectData.intValue2 = (int)_abilityData.statType;
			}
			else if (_abilityData.statusEffect == StatusEffectName.BuffDropper)
			{
				effectData.intValue2 = (int)_abilityData.beatBoxType;
			}
			else
			{
				effectData.intValue2 = _abilityData.intValue2;
			}
			effectData.floatValue1 = _abilityData.floatValue1;
			effectData.floatValue2 = _abilityData.floatValue2;
			effectData.stringValue1 = _abilityData.stringValue1;
		}
		else
		{
			effectData = new StatusEffectData(data);
		}
		if (effect == StatusEffectName.AttackDrone || effect == StatusEffectName.Poison)
		{
			effectData.intValue1 = effectData.intValue1 + _caster.character.GetPositionMultiplier(_abilityData) * _caster.character.baseAttack;
		}
		else if (effect == StatusEffectName.TeamStatBuff && effectData.statType == (CharacterStatType)1)
		{
			if (effectData.intValue1 > 0)
			{
				effectData.intValue1 = effectData.intValue1 + _caster.character.GetPositionMultiplier(_abilityData) * _caster.character.baseAttack;
			}
			else
			{
				effectData.intValue1 = effectData.intValue1 - Mathf.FloorToInt((float)_caster.character.GetPositionMultiplier(_abilityData) * (float)_caster.character.baseAttack * 0.5f);
			}
		}
		if (isAbilityShiny) UnityEngine.Debug.Log("[PortShinyFx] status " + effect + " from " + _abilityData.abilityNameKey + " i1=" + effectData.intValue1 + " f1=" + effectData.floatValue1 + " f2=" + effectData.floatValue2 + " shinyData=" + (data != null && data != _abilityData.secondaryStatusEffectData)); // PORTDEBUG-TEMP (E)
		if (character == null)
		{
			character = _target.character;
		}
		if (meter == null)
		{
			meter = _targetMeter;
		}
		if (portraits == null)
		{
			portraits = _targetPortraits;
		}
		switch (effect)
		{
		case StatusEffectName.ActionMeterDisabler:
		{
			float duration = effectData.floatValue1;
			if (_caster.character.modChip != null && _caster.character.modChip.uid == MODCHIP_SIMPLY_STUNNING_UID)
			{
				duration *= 1.5f;
			}
			StatusEffectManager.instance.AddActionMeterStatusEffect(meter, new ActionMeterDisabler(meter, portraits, duration * _casterMeter.stunDurationFactor));
			break;
		}
		case StatusEffectName.ActionMeterSpeedModifier:
			StatusEffectManager.instance.AddActionMeterStatusEffect(meter, new ActionMeterSpeedModifier(meter, effectData.intValue1, effectData.floatValue1));
			break;
		case StatusEffectName.AttackDrone:
		{
			Drone drone = ObjectPool.GetObjectFromResource<Drone>(effectData.stringValue1, _caster.model.position, true);
			if (drone != null)
			{
				drone.transform.localScale = _caster.transform.localScale;
				StatusEffectManager.instance.AddActionMeterStatusEffect(meter, new AttackDrone(drone, meter, _caster.character, effectData.floatValue1, effectData.intValue1, effectData.floatValue2));
			}
			break;
		}
		case StatusEffectName.BuffDropper:
		{
			Beatbox beatbox = (!string.IsNullOrEmpty(effectData.stringValue1)) ? ObjectPool.GetObjectFromResource<Beatbox>(effectData.stringValue1, _caster.model.position, true) : ObjectPool.GetObjectFromResource<Beatbox>("Prefabs/FX/BeatBox", _caster.model.position, true);
			beatbox.transform.localScale = _caster.transform.localScale;
			StatusEffectManager.instance.AddActionMeterStatusEffect(meter, new BuffDropper(beatbox, meter, effectData.beatBoxType, effectData.intValue1, effectData.floatValue1, effectData.floatValue2));
			break;
		}
		case StatusEffectName.Poison:
		{
			PoisonPellet poisonPellet = ObjectPool.GetObjectFromResource<PoisonPellet>(effectData.stringValue1, _caster.model.position, true);
			if (poisonPellet != null)
			{
				poisonPellet.transform.localScale = _caster.transform.localScale;
				StatusEffectManager.instance.AddActionMeterStatusEffect(meter, new Poison(poisonPellet, meter, _caster.character, effectData.floatValue1, effectData.intValue1, effectData.floatValue2));
			}
			break;
		}
		case StatusEffectName.ProtectionBubble:
			StatusEffectManager.instance.AddActionMeterStatusEffect(meter, new ProtectionBubble(effectData.stringValue1, meter, effectData.floatValue1, effectData.intValue1));
			break;
		case StatusEffectName.Smokescreen:
		{
			SmokeBomb smokeBomb = ObjectPool.GetObjectFromResource<SmokeBomb>(effectData.stringValue1, _caster.model.position, true);
			if (smokeBomb != null)
			{
				smokeBomb.InitWithCharacter(_caster);
				StatusEffectManager.instance.AddActionMeterStatusEffect(meter, new Smokescreen(smokeBomb, meter, effectData.floatValue1, Mathf.RoundToInt(effectData.floatValue2 * 100f), effectData.intValue1));
			}
			break;
		}
		case StatusEffectName.TeamStatBuff:
			StatusEffectManager.instance.AddActionMeterStatusEffect(meter, new TeamStatBuff(meter, effectData.statType, effectData.intValue1, effectData.floatValue1));
			break;
		case StatusEffectName.Cute:
			StatusEffectManager.instance.AddCharacterStatusEffect(character, new Cute(character, meter, effectData.floatValue1));
			break;
		case StatusEffectName.KnockedOut:
			StatusEffectManager.instance.AddCharacterStatusEffect(character, new KnockedOut(character, effectData.floatValue1));
			break;
		case StatusEffectName.AbilityBlocker:
			StatusEffectManager.instance.AddActionMeterStatusEffect(meter, new AbilityBlocker(meter, effectData.floatValue1));
			break;
		case StatusEffectName.Immunity:
			StatusEffectManager.instance.AddActionMeterStatusEffect(meter, new Immunity(meter, effectData.floatValue1));
			break;
		case StatusEffectName.Cuteness:
			StatusEffectManager.instance.AddActionMeterStatusEffect(meter, new Cuteness(meter, effectData.floatValue1, effectData.floatValue2));
			break;
		case StatusEffectName.ActionMeterFiller:
			StatusEffectManager.instance.AddActionMeterStatusEffect(meter, new ActionMeterFiller(meter, effectData.floatValue1));
			break;
		case StatusEffectName.ActionMeterDepleter:
			StatusEffectManager.instance.AddActionMeterStatusEffect(meter, new ActionMeterDepleter(meter, effectData.floatValue1));
			break;
		case StatusEffectName.HealAndBuffBlocker:
			StatusEffectManager.instance.AddActionMeterStatusEffect(meter, new HealBuffBlocker(meter, effectData.floatValue1));
			break;
		case StatusEffectName.AmplifyDamage:
			StatusEffectManager.instance.AddActionMeterStatusEffect(meter, new AmplifyDamage(meter, effectData.floatValue1, effectData.floatValue2));
			break;
		case StatusEffectName.CharacterStatBuff:
			StatusEffectManager.instance.AddCharacterStatusEffect(character, new CharacterStatBuff(character, meter, effectData.statType, effectData.intValue1, effectData.floatValue1));
			break;
		case StatusEffectName.ActionMeterFreeze:
			StatusEffectManager.instance.AddActionMeterStatusEffect(meter, new ActionMeterFreeze(meter, effectData.floatValue1));
			break;
		}
	}

	public virtual void CleanUp()
	{
		_targetMeter.CharacterChanged -= HandleCharacterChanged;
		_caster.animatorEventListener.EventTriggered -= HandleEventTriggered;
		if (_caster.faceAnimatorEventListener != null)
		{
			_caster.faceAnimatorEventListener.EventTriggered -= HandleFaceEventTriggered;
		}
		if (_caster.extrasAnimatorEventListener != null)
		{
			_caster.extrasAnimatorEventListener.EventTriggered -= HandleExtrasEventTriggered;
		}
		_casterCamera.OffsetInStart -= HandleOffsetInStart;
		_casterCamera.OffsetOutStart -= HandleOffsetOutStart;
		_casterCamera.OffsetInStart -= HandleShowingTeam;
		_casterCamera.OffsetInComplete -= HandleShowingTeam;
		_casterCamera.OffsetOutComplete -= HandleRemovingTeam;
		otherTargetCharacters.Clear();
	}

	private void HandleCharacterChanged()
	{
		UnityEngine.Debug.Log("Handle Character Changed");
		_target = _targetMeter.character;
	}

	protected virtual void HandleEventTriggered(AnimationEvent evt)
	{
	}

	protected virtual void HandleFaceEventTriggered(AnimationEvent evt)
	{
	}

	protected virtual void HandleExtrasEventTriggered(AnimationEvent evt)
	{
	}

	protected void CheckForItemSpawns()
	{
		if (BattleController.instance.enemyParty.Contains(_target.character))
		{
			BattleObjectManager.instance.CheckForItemSpawns(targetTopPosition, !BattleController.instance.isEnemyPartyDead);
		}
	}

	protected void ProcessShinyEffect()
	{
		AbilityShinyEffect shinyEffect = _abilityData.shinyEffect;
		float portRoll = (shinyEffect.probability <= 0f) ? -1f : Random.value; // PORTDEBUG-TEMP (10.0k): same Random call as the original, logged
		UnityEngine.Debug.Log("[PortShinyFx] Process " + _abilityData.abilityNameKey + " type=" + shinyEffect.effectType + " p=" + shinyEffect.probability + " roll=" + portRoll + " fired=" + !(shinyEffect.probability <= 0f || shinyEffect.probability < portRoll)); // PORTDEBUG-TEMP
		if (shinyEffect.probability <= 0f || shinyEffect.probability < portRoll)
		{
			return;
		}
		BattleCharacter battleCharacter;
		ActionMeter meter;
		PortraitSwitcher portraits;
		if (shinyEffect.targetType == TargetType.Friendly)
		{
			battleCharacter = _caster;
			meter = _casterMeter;
			portraits = _casterPortraits;
		}
		else if (BattleController.instance.playerParty.Contains(_caster.character))
		{
			battleCharacter = BattleController.instance.enemyCharacter;
			meter = BattleController.instance.enemyActionMeter;
			portraits = BattleController.instance.enemyPortraits;
		}
		else
		{
			battleCharacter = BattleController.instance.playerCharacter;
			meter = BattleController.instance.playerActionMeter;
			portraits = BattleController.instance.playerPortraits;
		}
		Character character = battleCharacter.character;
		bool isPlayer = _caster == BattleController.instance.playerCharacter;
		switch (shinyEffect.effectType)
		{
		case AbilityShinyEffectType.DropTofu:
			BattleObjectManager.instance.SpawnTofuAt(GetCenterPosition(battleCharacter), isPlayer, (!isPlayer) ? 1 : (-1));
			break;
		case AbilityShinyEffectType.DropBuff:
			if (shinyEffect.intValue2 == 0)
			{
				BattleObjectManager.instance.SpawnPickupAt<HeartPickup>("Prefabs/GUI/Pickups/HeartPickup", GetCenterPosition(_target), isPlayer).healAmount = shinyEffect.intValue1;
			}
			else if (shinyEffect.intValue2 == 1)
			{
				BattleObjectManager.instance.SpawnPickupAt<FirePickup>("Prefabs/GUI/Pickups/FirePickup", GetCenterPosition(_target), isPlayer).attackAmount = shinyEffect.intValue1;
			}
			break;
		case AbilityShinyEffectType.AddStatusEffect:
			ProcessStatusEffect(shinyEffect.statusEffect, shinyEffect.statusEffectData, character, meter, portraits);
			break;
		}
	}

	protected void ShakeCamera(BattleCamera battleCamera, float strength)
	{
		DOTween.Kill(battleCamera.camera.transform, true);
		battleCamera.camera.transform.DOShakePosition(strength + 0.1f, new Vector3(strength, strength, strength), 35, 70f, false);
	}

	private void HandleOffsetInStart()
	{
		if (_abilityData.type == AbilityType.Attack)
		{
			DOTween.To(() => _target.straightLookWeight, delegate(float x)
			{
				_target.straightLookWeight = x;
			}, 1f, 0.25f);
		}
	}

	private void HandleOffsetOutStart()
	{
		if (_abilityData.type == AbilityType.Attack)
		{
			DOTween.To(() => _target.straightLookWeight, delegate(float x)
			{
				_target.straightLookWeight = x;
			}, 0f, 0.25f);
		}
	}

	private void HandleShowingTeam()
	{
		if (_abilityData.targetCount != TargetCount.All)
		{
			return;
		}
		otherTargetCharacters.Clear();
		int index = _targetParty.IndexOf(_target.character) + 1;
		if (index >= _targetParty.Count)
		{
			index = 0;
		}
		int shown = 0;
		for (int i = 0; i < _targetParty.Count - 1; i++)
		{
			Character character = _targetParty[index];
			if (!character.isDead && character.characterDefinition.characterName != "Shadow Fig")
			{
				CharacterTransformation transformation = character.activeTransformation;
				string path;
				if (_targetParty == BattleController.instance.playerParty)
				{
					path = (transformation == null) ? character.characterDefinition.battleCharacterPath : transformation.battleCharacterPath;
				}
				else if (transformation == null)
				{
					path = (!string.IsNullOrEmpty(character.characterDefinition.battleCharacterPathP2)) ? character.characterDefinition.battleCharacterPathP2 : character.characterDefinition.battleCharacterPath;
				}
				else
				{
					path = (!string.IsNullOrEmpty(transformation.battleCharacterPathP2)) ? transformation.battleCharacterPathP2 : transformation.battleCharacterPath;
				}
				BattleCharacter battleCharacter = ObjectPool.GetObject<BattleCharacter>(Path.GetFileNameWithoutExtension(path), Vector3.zero, true);
				battleCharacter.transform.localScale = _target.transform.localScale;
				Vector3 offset;
				if (_caster == BattleController.instance.playerCharacter)
				{
					offset = ((shown != 0) ? BattleController.instance.thirdCharacterOffset : BattleController.instance.secondCharacterOffset) * -1f;
				}
				else
				{
					offset = (shown != 0) ? BattleController.instance.secondCharacterOffset : BattleController.instance.thirdCharacterOffset;
				}
				battleCharacter.transform.localPosition = _target.transform.localPosition + offset;
				battleCharacter.character = _targetParty[index];
				battleCharacter.Play("swap in", 0f);
				if (_target.dancingWeight == 1f)
				{
					battleCharacter.dancingWeight = 1f;
				}
				else if (_abilityData.targetType == TargetType.Enemy)
				{
					battleCharacter.straightLookWeight = 1f;
				}
				otherTargetCharacters.Add(battleCharacter);
				shown++;
			}
			index++;
			if (index >= _targetParty.Count)
			{
				index = 0;
			}
		}
	}

	private void HandleRemovingTeam()
	{
		if (_abilityData.targetCount == TargetCount.All)
		{
			for (int i = 0; i < otherTargetCharacters.Count; i++)
			{
				BattleController.instance.StartCoroutine(CharacterExitSequence(otherTargetCharacters[i]));
			}
		}
	}

	[DebuggerHidden]
	private IEnumerator CharacterExitSequence(BattleCharacter character)
	{
		if (!character.character.isDead)
		{
			character.Play("swap out", 0f);
			yield return null;
		}
		while (character.animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
		{
			yield return null;
		}
		character.character = null;
		ObjectPool.PoolObject(character.gameObject, false);
	}

	protected DamageResult GetDamageResult(Character caster, Character target, int initialDamage, ImpactType impactType = ImpactType.Normal, bool isKillingBlow = true)
	{
		DamageResult damageResult = new DamageResult(caster, target);
		damageResult.isKillingBlow = isKillingBlow;
		damageResult.impactType = impactType;
		damageResult.abilityData = _abilityData;
		damageResult.damage = initialDamage;
		if (Random.Range(1, 100) <= Mathf.FloorToInt((float)caster.luck * caster.luckModifier) + caster.tempLuckBonus)
		{
			damageResult.luckBonusDamage = Mathf.CeilToInt((float)initialDamage * GameManager.instance.gameSettings.luckyBonusDamage);
		}
		if (isKillingBlow && classStrengths.ContainsKey(caster.characterDefinition.characterClass) && classStrengths[caster.characterDefinition.characterClass] == target.characterDefinition.characterClass)
		{
			float bonus = (float)(int)Mathf.Max(1f, (float)initialDamage * GameManager.instance.gameSettings.classBonusDamage);
			damageResult.classBonusDamage = (int)bonus;
			damageResult.bonusClass = caster.characterDefinition.characterClass;
		}
		bool isDodgeable = (_caster.character.IsAbilityShiny(_abilityData) && _abilityData.shinyEffect.effectType == AbilityShinyEffectType.ModifyAbilityValues) ? _abilityData.shinyEffect.isDodgeable : _abilityData.isDodgeable;
		if (isDodgeable && !target.isDead && Random.Range(1, 100) <= Mathf.FloorToInt((float)target.dodge * target.dodgeModifier) + target.tempDodgeBonus)
		{
			damageResult.isDodged = true;
		}
		return damageResult;
	}

	protected DamageResult GetDamageResult(Character caster, Character target, AbilityData ability, ImpactType impactType = ImpactType.Normal, bool isKillingBlow = true)
	{
		int amount = (caster.IsAbilityShiny(ability) && ability.shinyEffect.effectType == AbilityShinyEffectType.ModifyAbilityValues) ? ability.shinyEffect.intValue1 : ability.intValue1;
		if (caster.IsAbilityShiny(ability) && ability.shinyEffect.effectType == AbilityShinyEffectType.ModifyAbilityValues) UnityEngine.Debug.Log("[PortShinyFx] ModifyAbilityValues " + ability.abilityNameKey + " amount " + ability.intValue1 + "->" + amount); // PORTDEBUG-TEMP (10.0k)
		int attack = Mathf.FloorToInt((float)caster.AttackAbilityPositionModified(_abilityPosition) * caster.attackModifier);
		int damage = Mathf.Max(1, attack + amount + caster.GetTempAttackBonusForSlotPosition(_abilityPosition));
		return GetDamageResult(caster, target, damage, impactType, isKillingBlow);
	}

	protected DamageResult GetSplashDamage(BattleCharacter caster, BattleCharacter target, AbilityData ability)
	{
		int attack = Mathf.FloorToInt((float)caster.character.AttackAbilityPositionModified(_abilityPosition) * caster.character.attackModifier);
		int damage = Mathf.Max(1, attack + ability.intValue2 + caster.character.GetTempAttackBonusForSlotPosition(_abilityPosition));
		return new DamageResult(damage, 0, caster.characterDefinition.characterClass, caster.character, target.character);
	}

	protected HealResult GetHealResult(Character caster, Character target, int initialAmount)
	{
		return new HealResult(caster, target, initialAmount);
	}

	public Vector3 GetTopPosition(BattleCharacter battleCharacter)
	{
		Camera guiCamera = BattleController.instance.guiCamera;
		return guiCamera.ScreenToWorldPoint(_casterCamera.camera.WorldToScreenPoint(battleCharacter.top.position));
	}

	public Vector3 GetCenterPosition(BattleCharacter battleCharacter)
	{
		Camera guiCamera = BattleController.instance.guiCamera;
		return guiCamera.ScreenToWorldPoint(_casterCamera.camera.WorldToScreenPoint(battleCharacter.center.position));
	}

	public abstract IEnumerator Play();
}
