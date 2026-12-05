using System;
using System.Collections.Generic;
using UnityEngine;

public class Character
{
	private Action Updated__BackingField;

	private Action<Character> UpdatedCharacter__BackingField;

	private Action Death__BackingField;

	private Action<Character> DeathCharacter__BackingField;

	private Action<DamageResult> IncomingDamage__BackingField;

	private Action<DamageResult> DamageReceived__BackingField;

	private Action<DamageResult> OutgoingDamage__BackingField;

	private Action<DamageResult> DamageDealt__BackingField;

	private Action Hurt__BackingField;

	private Action<HealResult> IncomingHeal__BackingField;

	private Action<HealResult> HealReceived__BackingField;

	private Action<HealResult> OutgoingHeal__BackingField;

	private Action<HealResult> HealDealt__BackingField;

	private Action Healed__BackingField;

	private Action<BuffResult> IncomingBuff__BackingField;

	private Action<BuffResult> BuffReceived__BackingField;

	private Action<DamageResult> Dodged__BackingField;

	private Action<InterruptResult> IncomingInterrupt__BackingField;

	private Action<InterruptResult> InterruptReceived__BackingField;

	private Action<StatusEffect> StatusEffectAdded__BackingField;

	private Action<StatusEffect> StatusEffectRemoved__BackingField;

	private Action Transformed__BackingField;

	private Action GainedXP__BackingField;

	private Action Leveled__BackingField;

	private Action<ModChipDefinition> ModChipEquipped__BackingField;

	private List<int> processedRewards = new List<int>();

	private int _level;

	private int _xp;

	private CharacterDefinition _characterDefinition;

	private LevelTable _levelTable;

	private List<AbilityData> _abilities;

	private List<int> _selectedRewards;

	private ModChipDefinition _modChip;

	private CharacterModChipSlot _modChipSlot;

	private float _baseHitPointsMultiplier = 1f;

	[NonSerialized]
	public int hitPointsTempIncrease;

	private int _hitPointsBonus;

	private int _hitPoints;

	private bool _isKnockedOut;

	private List<StatusEffect> _statusEffects = new List<StatusEffect>();

	[NonSerialized]
	public int attackTempIncrease;

	private float _baseAttackMultiplier = 1f;

	private float _attackModifier = 1f;

	private int _attackBonus;

	private int _tempAttackBonus;

	private float _baseSpeedMultiplier = 1f;

	private int _speedBonus;

	private int _tempSpeedBonus;

	private float _baseLuckMultiplier = 1f;

	private float _luckModifier = 1f;

	private int _luckBonus;

	private int _tempLuckBonus;

	private float _baseDodgeMultiplier = 1f;

	private float _dodgeModifier = 1f;

	private int _dodgeBonus;

	private int _tempDodgeBonus;

	private bool _isFavorite;

	private bool _isViewed;

	private int _lastRewardLevel = 1;

	private int _hitPointsTier;

	private int _attackTier;

	private int _speedTier;

	private int _luckTier;

	private int _dodgeTier;

	private bool _modChipUnlocked;

	private float _speedModifier = 1f;

	private float _castTimeModifier = 1f;

	private int _shinyPoints;

	private int _shinyRank;

	private CharacterTransformation _activeTransformation;


	public int level
	{
		get
		{
			return _level;
		}
		set
		{
			_level = value;
		}
	}

	public int xp
	{
		get
		{
			return _xp;
		}
		set
		{
			_xp = value;
		}
	}

	public CharacterDefinition characterDefinition
	{
		get
		{
			return _characterDefinition;
		}
	}

	public LevelTable levelTable
	{
		get
		{
			return _levelTable;
		}
	}

	public LevelData currentLevelData
	{
		get
		{
			LevelTable table = _levelTable;
			int index = _level - 1;
			if (index >= 0 && index < table.levelData.Count)
			{
				return table.levelData[index];
			}
			return null;
		}
	}

	public float currentLevelProgress
	{
		get
		{
			LevelData data = currentLevelData;
			float progress = (float)(_xp - data.xpStart) / (float)(data.xpToNextLevel - data.xpStart);
			if (0f <= progress)
			{
				if (1f < progress)
				{
					progress = 1f;
				}
				return progress;
			}
			return 0f;
		}
	}

	public bool isMaxLevel
	{
		get
		{
			return _level >= _levelTable.maxLevel;
		}
	}

	public List<AbilityData> abilities
	{
		get
		{
			return _abilities;
		}
	}

	public List<int> selectedRewards
	{
		get
		{
			return _selectedRewards;
		}
	}

	public ModChipDefinition modChip
	{
		get
		{
			return _modChip;
		}
	}

	public CharacterModChipSlot modChipSlot
	{
		get
		{
			return _modChipSlot;
		}
	}

	public int uid { get; private set; }

	public int baseHitPoints { get; private set; }

	public int baseAttack { get; private set; }

	public int baseSpeed { get; private set; }

	public int baseLuck { get; private set; }

	public int baseDodge { get; private set; }

	public int maxHitPoints
	{
		get
		{
			return _hitPointsBonus + Mathf.CeilToInt((float)baseHitPoints * Mathf.Max(0f, _baseHitPointsMultiplier)) + hitPointsTempIncrease + hitPointsTeamBoost;
		}
	}

	public float baseHitPointsMultiplier
	{
		get
		{
			return _baseHitPointsMultiplier;
		}
		set
		{
			if (_baseHitPointsMultiplier != value)
			{
				_baseHitPointsMultiplier = value;
				OnUpdated();
			}
		}
	}

	public int hitPointsTeamBoost
	{
		get
		{
			if (BattleController.battleDefinition != null && BattleController.battleDefinition.playerCharactersTeamBoosted.Count > 0 && BattleController.battleDefinition.playerStatTeamBoosted == CharacterStatType.HitPoints && BattleController.battleDefinition.playerCharactersTeamBoosted.Contains(this))
			{
				return BattleController.battleDefinition.playerStatTeamBoostAmount;
			}
			return 0;
		}
	}

	public int hitPointsBonus
	{
		get
		{
			return _hitPointsBonus;
		}
		set
		{
			if (_hitPointsBonus != value)
			{
				_hitPointsBonus = value;
				OnUpdated();
			}
		}
	}

	public int hitPoints
	{
		get
		{
			return _hitPoints;
		}
		set
		{
			int previous = _hitPoints;
			if (previous == value)
			{
				return;
			}
			if (GameManager.instance.gameSettings.healthCapEnabled)
			{
				_hitPoints = Mathf.Clamp(value, 0, maxHitPoints);
			}
			else
			{
				_hitPoints = Mathf.Max(value, 0);
			}
			OnUpdated();
			if (_hitPoints < previous)
			{
				OnHurt();
				if (_hitPoints <= 0)
				{
					RemoveAllStatusEffects();
					OnDeath();
				}
			}
			else if (_hitPoints > previous)
			{
				OnHealed();
			}
		}
	}

	public float hitPointsRatio
	{
		get
		{
			return (float)_hitPoints / (float)maxHitPoints;
		}
	}

	public bool isDead
	{
		get
		{
			return _hitPoints < 1;
		}
	}

	public bool isAlive
	{
		get
		{
			return _hitPoints > 0;
		}
	}

	public bool isKnockedOut
	{
		get
		{
			return _isKnockedOut;
		}
		set
		{
			if (_isKnockedOut != value)
			{
				_isKnockedOut = value;
				OnUpdated();
			}
		}
	}

	public List<StatusEffect> statusEffects
	{
		get
		{
			return _statusEffects;
		}
	}

	public int attack
	{
		get
		{
			return _attackBonus + Mathf.CeilToInt((float)baseAttack * Mathf.Max(0f, _baseAttackMultiplier)) + attackTempIncrease;
		}
	}

	public int attackTeamBoost
	{
		get
		{
			if (BattleController.battleDefinition != null && BattleController.battleDefinition.playerCharactersTeamBoosted.Count > 0 && BattleController.battleDefinition.playerStatTeamBoosted == CharacterStatType.Attack && BattleController.battleDefinition.playerCharactersTeamBoosted.Contains(this))
			{
				return BattleController.battleDefinition.playerStatTeamBoostAmount;
			}
			return 0;
		}
	}

	public float baseAttackMultiplier
	{
		get
		{
			return _baseAttackMultiplier;
		}
		set
		{
			if (_baseAttackMultiplier != value)
			{
				_baseAttackMultiplier = value;
				OnUpdated();
			}
		}
	}

	public float attackModifier
	{
		get
		{
			return _attackModifier;
		}
		set
		{
			if (_attackModifier != value)
			{
				_attackModifier = value;
				OnUpdated();
			}
		}
	}

	public int attackBonus
	{
		get
		{
			return _attackBonus;
		}
		set
		{
			if (_attackBonus != value)
			{
				_attackBonus = value;
				OnUpdated();
			}
		}
	}

	public int tempAttackBonus
	{
		get
		{
			return _tempAttackBonus;
		}
		set
		{
			if (_tempAttackBonus != value)
			{
				_tempAttackBonus = value;
				OnUpdated();
			}
		}
	}

	public int speed
	{
		get
		{
			return _speedBonus + Mathf.CeilToInt((float)baseSpeed * Mathf.Max(0f, _baseSpeedMultiplier)) + speedTeamBoost;
		}
	}

	public float baseSpeedMultiplier
	{
		get
		{
			return _baseSpeedMultiplier;
		}
		set
		{
			if (_baseSpeedMultiplier != value)
			{
				_baseSpeedMultiplier = value;
				OnUpdated();
			}
		}
	}

	public int speedBonus
	{
		get
		{
			return _speedBonus;
		}
		set
		{
			if (_speedBonus != value)
			{
				_speedBonus = value;
				OnUpdated();
			}
		}
	}

	public int tempSpeedBonus
	{
		get
		{
			return _tempSpeedBonus;
		}
		set
		{
			if (_tempSpeedBonus != value)
			{
				_tempSpeedBonus = value;
				OnUpdated();
			}
		}
	}

	public int speedTeamBoost
	{
		get
		{
			if (BattleController.battleDefinition != null && BattleController.battleDefinition.playerCharactersTeamBoosted.Count > 0 && BattleController.battleDefinition.playerStatTeamBoosted == CharacterStatType.Speed && BattleController.battleDefinition.playerCharactersTeamBoosted.Contains(this))
			{
				return BattleController.battleDefinition.playerStatTeamBoostAmount;
			}
			return 0;
		}
	}

	public int luck
	{
		get
		{
			return _luckBonus + Mathf.CeilToInt((float)baseLuck * Mathf.Max(0f, _baseLuckMultiplier)) + luckTeamBoost;
		}
	}

	public float baseLuckMultiplier
	{
		get
		{
			return _baseLuckMultiplier;
		}
		set
		{
			if (_baseLuckMultiplier != value)
			{
				_baseLuckMultiplier = value;
				OnUpdated();
			}
		}
	}

	public float luckModifier
	{
		get
		{
			return _luckModifier;
		}
		set
		{
			if (_luckModifier != value)
			{
				_luckModifier = value;
				OnUpdated();
			}
		}
	}

	public int luckBonus
	{
		get
		{
			return _luckBonus;
		}
		set
		{
			if (_luckBonus != value)
			{
				_luckBonus = value;
				OnUpdated();
			}
		}
	}

	public int tempLuckBonus
	{
		get
		{
			return _tempLuckBonus;
		}
		set
		{
			if (_tempLuckBonus != value)
			{
				_tempLuckBonus = value;
				OnUpdated();
			}
		}
	}

	public int luckTeamBoost
	{
		get
		{
			if (BattleController.battleDefinition != null && BattleController.battleDefinition.playerCharactersTeamBoosted.Count > 0 && BattleController.battleDefinition.playerStatTeamBoosted == CharacterStatType.Luck && BattleController.battleDefinition.playerCharactersTeamBoosted.Contains(this))
			{
				return BattleController.battleDefinition.playerStatTeamBoostAmount;
			}
			return 0;
		}
	}

	public int dodge
	{
		get
		{
			return _dodgeBonus + Mathf.CeilToInt((float)baseDodge * Mathf.Max(0f, _baseDodgeMultiplier)) + dodgeTeamBoost;
		}
	}

	public float baseDodgeMultiplier
	{
		get
		{
			return _baseDodgeMultiplier;
		}
		set
		{
			if (_baseDodgeMultiplier != value)
			{
				_baseDodgeMultiplier = value;
				OnUpdated();
			}
		}
	}

	public float dodgeModifier
	{
		get
		{
			return _dodgeModifier;
		}
		set
		{
			if (_dodgeModifier != value)
			{
				_dodgeModifier = value;
				OnUpdated();
			}
		}
	}

	public int dodgeBonus
	{
		get
		{
			return _dodgeBonus;
		}
		set
		{
			if (_dodgeBonus != value)
			{
				_dodgeBonus = value;
				OnUpdated();
			}
		}
	}

	public int tempDodgeBonus
	{
		get
		{
			return _tempDodgeBonus;
		}
		set
		{
			if (_tempDodgeBonus != value)
			{
				_tempDodgeBonus = value;
				OnUpdated();
			}
		}
	}

	public int dodgeTeamBoost
	{
		get
		{
			if (BattleController.battleDefinition != null && BattleController.battleDefinition.playerCharactersTeamBoosted.Count > 0 && BattleController.battleDefinition.playerStatTeamBoosted == CharacterStatType.Dodge && BattleController.battleDefinition.playerCharactersTeamBoosted.Contains(this))
			{
				return BattleController.battleDefinition.playerStatTeamBoostAmount;
			}
			return 0;
		}
	}

	public bool isFavorite
	{
		get
		{
			return _isFavorite;
		}
		set
		{
			if (_isFavorite != value)
			{
				_isFavorite = value;
				OnUpdated();
			}
		}
	}

	public bool isViewed
	{
		get
		{
			return _isViewed;
		}
		set
		{
			if (_isViewed != value)
			{
				_isViewed = value;
				OnUpdated();
			}
		}
	}

	public int lastRewardLevel
	{
		get
		{
			return _lastRewardLevel;
		}
	}

	public int hitPointsTier
	{
		get
		{
			return _hitPointsTier;
		}
	}

	public int attackTier
	{
		get
		{
			return _attackTier;
		}
	}

	public int speedTier
	{
		get
		{
			return _speedTier;
		}
	}

	public int luckTier
	{
		get
		{
			return _luckTier;
		}
	}

	public int dodgeTier
	{
		get
		{
			return _dodgeTier;
		}
	}

	public bool modChipUnlocked
	{
		get
		{
			return _modChipUnlocked;
		}
	}

	public float speedModifier
	{
		get
		{
			return _speedModifier;
		}
		set
		{
			if (_speedModifier != value)
			{
				_speedModifier = value;
				OnUpdated();
			}
		}
	}

	public float castTimeModifier
	{
		get
		{
			return _castTimeModifier;
		}
		set
		{
			if (_castTimeModifier != value)
			{
				_castTimeModifier = value;
			}
		}
	}

	public int shinyPoints
	{
		get
		{
			return _shinyPoints;
		}
		set
		{
			_shinyPoints = value;
			OnUpdated();
		}
	}

	public int shinyRank
	{
		get
		{
			return _shinyRank;
		}
		set
		{
			_shinyRank = value;
			OnUpdated();
		}
	}

	public string battleCharacterPath
	{
		get
		{
			if (_activeTransformation == null)
			{
				return _characterDefinition.battleCharacterPath;
			}
			return _activeTransformation.battleCharacterPath;
		}
	}

	public CharacterClass characterClass
	{
		get
		{
			return _characterDefinition.characterClass;
		}
	}

	public string portraitSprite
	{
		get
		{
			if (_activeTransformation == null)
			{
				return _characterDefinition.portraitSprite;
			}
			return _activeTransformation.portraitSprite;
		}
	}

	public ActionMeterSize actionMeterSize
	{
		get
		{
			if (_activeTransformation == null)
			{
				return _characterDefinition.actionMeterSize;
			}
			return _activeTransformation.actionMeterSize;
		}
	}

	public List<AbilitySlot> abilitySlots
	{
		get
		{
			if (_activeTransformation == null)
			{
				return _characterDefinition.abilitySlots;
			}
			return _activeTransformation.abilitySlots;
		}
	}

	public CharacterTransformation activeTransformation
	{
		get
		{
			return _activeTransformation;
		}
	}

	public Vector3 playerCameraOffsetPosition
	{
		get
		{
			if (_activeTransformation == null)
			{
				return _characterDefinition.playerCameraOffsetPosition;
			}
			return _activeTransformation.battleOffsets.playerCameraOffsetPosition;
		}
	}

	public Vector3 playerCameraOffsetRotation
	{
		get
		{
			if (_activeTransformation == null)
			{
				return _characterDefinition.playerCameraOffsetRotation;
			}
			return _activeTransformation.battleOffsets.playerCameraOffsetRotation;
		}
	}

	public Vector3 playerCameraOffsetPositionZoomedOut
	{
		get
		{
			if (_activeTransformation == null)
			{
				return _characterDefinition.playerCameraOffsetPositionZoomedOut;
			}
			return _activeTransformation.battleOffsets.playerCameraOffsetPositionZoomedOut;
		}
	}

	public Vector3 playerCameraOffsetRotationZoomedOut
	{
		get
		{
			if (_activeTransformation == null)
			{
				return _characterDefinition.playerCameraOffsetRotationZoomedOut;
			}
			return _activeTransformation.battleOffsets.playerCameraOffsetRotationZoomedOut;
		}
	}

	public Vector3 enemyCameraOffsetPosition
	{
		get
		{
			if (_activeTransformation == null)
			{
				return _characterDefinition.enemyCameraOffsetPosition;
			}
			return _activeTransformation.battleOffsets.enemyCameraOffsetPosition;
		}
	}

	public Vector3 enemyCameraOffsetRotation
	{
		get
		{
			if (_activeTransformation == null)
			{
				return _characterDefinition.enemyCameraOffsetRotation;
			}
			return _activeTransformation.battleOffsets.enemyCameraOffsetRotation;
		}
	}

	public Vector3 enemyCameraOffsetPositionZoomedOut
	{
		get
		{
			if (_activeTransformation == null)
			{
				return _characterDefinition.enemyCameraOffsetPositionZoomedOut;
			}
			return _activeTransformation.battleOffsets.enemyCameraOffsetPositionZoomedOut;
		}
	}

	public Vector3 enemyCameraOffsetRotationZoomedOut
	{
		get
		{
			if (_activeTransformation == null)
			{
				return _characterDefinition.enemyCameraOffsetRotationZoomedOut;
			}
			return _activeTransformation.battleOffsets.enemyCameraOffsetRotationZoomedOut;
		}
	}

	public Vector3 tofuBubbleOffsetPosition
	{
		get
		{
			if (_activeTransformation == null)
			{
				return _characterDefinition.tofuBubbleOffsetPosition;
			}
			return _activeTransformation.battleOffsets.tofuBubbleOffsetPosition;
		}
	}

	public event Action Updated
	{
		add { Updated__BackingField += value; }
		remove { Updated__BackingField -= value; }
	}

	public event Action<Character> UpdatedCharacter
	{
		add { UpdatedCharacter__BackingField += value; }
		remove { UpdatedCharacter__BackingField -= value; }
	}

	public event Action Death
	{
		add { Death__BackingField += value; }
		remove { Death__BackingField -= value; }
	}

	public event Action<Character> DeathCharacter
	{
		add { DeathCharacter__BackingField += value; }
		remove { DeathCharacter__BackingField -= value; }
	}

	public event Action<DamageResult> IncomingDamage
	{
		add { IncomingDamage__BackingField += value; }
		remove { IncomingDamage__BackingField -= value; }
	}

	public event Action<DamageResult> DamageReceived
	{
		add { DamageReceived__BackingField += value; }
		remove { DamageReceived__BackingField -= value; }
	}

	public event Action<DamageResult> OutgoingDamage
	{
		add { OutgoingDamage__BackingField += value; }
		remove { OutgoingDamage__BackingField -= value; }
	}

	public event Action<DamageResult> DamageDealt
	{
		add { DamageDealt__BackingField += value; }
		remove { DamageDealt__BackingField -= value; }
	}

	public event Action Hurt
	{
		add { Hurt__BackingField += value; }
		remove { Hurt__BackingField -= value; }
	}

	public event Action<HealResult> IncomingHeal
	{
		add { IncomingHeal__BackingField += value; }
		remove { IncomingHeal__BackingField -= value; }
	}

	public event Action<HealResult> HealReceived
	{
		add { HealReceived__BackingField += value; }
		remove { HealReceived__BackingField -= value; }
	}

	public event Action<HealResult> OutgoingHeal
	{
		add { OutgoingHeal__BackingField += value; }
		remove { OutgoingHeal__BackingField -= value; }
	}

	public event Action<HealResult> HealDealt
	{
		add { HealDealt__BackingField += value; }
		remove { HealDealt__BackingField -= value; }
	}

	public event Action Healed
	{
		add { Healed__BackingField += value; }
		remove { Healed__BackingField -= value; }
	}

	public event Action<BuffResult> IncomingBuff
	{
		add { IncomingBuff__BackingField += value; }
		remove { IncomingBuff__BackingField -= value; }
	}

	public event Action<BuffResult> BuffReceived
	{
		add { BuffReceived__BackingField += value; }
		remove { BuffReceived__BackingField -= value; }
	}

	public event Action<DamageResult> Dodged
	{
		add { Dodged__BackingField += value; }
		remove { Dodged__BackingField -= value; }
	}

	public event Action<InterruptResult> IncomingInterrupt
	{
		add { IncomingInterrupt__BackingField += value; }
		remove { IncomingInterrupt__BackingField -= value; }
	}

	public event Action<InterruptResult> InterruptReceived
	{
		add { InterruptReceived__BackingField += value; }
		remove { InterruptReceived__BackingField -= value; }
	}

	public event Action<StatusEffect> StatusEffectAdded
	{
		add { StatusEffectAdded__BackingField += value; }
		remove { StatusEffectAdded__BackingField -= value; }
	}

	public event Action<StatusEffect> StatusEffectRemoved
	{
		add { StatusEffectRemoved__BackingField += value; }
		remove { StatusEffectRemoved__BackingField -= value; }
	}

	public event Action Transformed
	{
		add { Transformed__BackingField += value; }
		remove { Transformed__BackingField -= value; }
	}

	public event Action GainedXP
	{
		add { GainedXP__BackingField += value; }
		remove { GainedXP__BackingField -= value; }
	}

	public event Action Leveled
	{
		add { Leveled__BackingField += value; }
		remove { Leveled__BackingField -= value; }
	}

	public event Action<ModChipDefinition> ModChipEquipped
	{
		add { ModChipEquipped__BackingField += value; }
		remove { ModChipEquipped__BackingField -= value; }
	}

	public Character(int uid)
	{
		this.uid = uid;
		_modChipSlot = new CharacterModChipSlot(this);
	}

	public Character(CharacterData data)
	{
		_modChipSlot = new CharacterModChipSlot(this);
		if (data != null)
		{
			Init(data);
		}
	}

	public Character(int uid, CharacterDefinition definition)
		: this(uid)
	{
		_characterDefinition = definition;
		_level = 1;
		_levelTable = definition.levelTable;
		_xp = _levelTable.GetDataForLevel(1).xpStart;
		attackTempIncrease = 0;
		_shinyPoints = 0;
		_shinyRank = 0;
		_isFavorite = false;
		_isViewed = false;
		_lastRewardLevel = 1;
		hitPointsTempIncrease = 0;
		_abilities = new List<AbilityData>();
		for (int i = 0; i < 2; i++)
		{
			if (i < definition.abilitySlots.Count)
			{
				_abilities.Add(GameManager.instance.abilityDatabase.GetAbility(definition.abilitySlots[i].abilityId));
			}
		}
		_selectedRewards = new List<int>();
		baseHitPoints = definition.baseHitPoints;
		baseAttack = definition.baseAttack;
		baseSpeed = definition.baseSpeed;
		baseLuck = definition.baseLuck;
		baseDodge = definition.baseDodge;
		_modChip = null;
		_hitPoints = maxHitPoints;
	}

	public Character(int uid, TournamentRoundFigureData figureData)
		: this(uid)
	{
		_characterDefinition = GameManager.instance.characterDatabase.GetCharacter(figureData.characterUID);
		_levelTable = _characterDefinition.levelTable;
		_level = figureData.level;
		_xp = _levelTable.GetDataForLevel(figureData.level).xpStart;
		_shinyRank = figureData.shinyRank;
		_abilities = new List<AbilityData>();
		for (int i = 0; i < figureData.abilityUIDs.Count; i++)
		{
			_abilities.Add(GameManager.instance.abilityDatabase.GetAbility(_characterDefinition.abilitySlots[i].abilityId));
		}
		baseHitPoints = figureData.hitPoints;
		baseAttack = figureData.attack;
		baseSpeed = figureData.speed;
		baseLuck = figureData.luck;
		baseDodge = figureData.dodge;
		_hitPoints = maxHitPoints;
		hitPointsTempIncrease = 0;
		attackTempIncrease = 0;
		ModChipDefinition chip = null;
		if (figureData.modChipUID >= 0)
		{
			chip = (ModChipDefinition)GameManager.instance.itemDatabase.GetItem(figureData.modChipUID);
		}
		_modChip = chip;
		_modChipSlot.Insert(chip);
	}

	public void Init(CharacterData data)
	{
		uid = data.uid;
		_level = data.level;
		_xp = data.xp;
		_shinyPoints = data.shinyPoints;
		_shinyRank = data.shinyRank;
		_isFavorite = data.isFavorite;
		_isViewed = data.isViewed;
		_lastRewardLevel = data.lastRewardLevel;
		_characterDefinition = GameManager.instance.characterDatabase.GetCharacter(data.characterUID);
		_levelTable = _characterDefinition.levelTable;
		_selectedRewards = new List<int>(data.selectedRewards);
		_abilities = new List<AbilityData>();
		for (int i = 0; i < Mathf.Min(3, data.abilityUIDs.Count); i++)
		{
			_abilities.Add(GameManager.instance.abilityDatabase.GetAbility(_characterDefinition.abilitySlots[i].abilityId));
		}
		baseHitPoints = _characterDefinition.baseHitPoints;
		baseAttack = _characterDefinition.baseAttack;
		baseSpeed = _characterDefinition.baseSpeed;
		baseLuck = _characterDefinition.baseLuck;
		baseDodge = _characterDefinition.baseDodge;
		_hitPointsTier = data.hitPointsTier;
		_attackTier = data.attackTier;
		_speedTier = data.speedTier;
		_luckTier = data.luckTier;
		_dodgeTier = data.dodgeTier;
		hitPointsTempIncrease = 0;
		attackTempIncrease = 0;
		LevelData levelData = _levelTable.GetDataForLevel(_level);
		if (_xp < levelData.xpStart || _xp >= levelData.xpToNextLevel)
		{
			_xp = levelData.xpStart;
		}
		processedRewards.Clear();
		for (int j = 0; j < data.selectedRewards.Count; j++)
		{
			LevelUpReward reward = _levelTable.GetRewardById(data.selectedRewards[j]);
			if (reward.type == LevelUpRewardType.AbilityUnlock)
			{
				processedRewards.Add(reward.uid);
			}
			else
			{
				ProcessReward(reward);
			}
		}
		if (_modChipUnlocked)
		{
			ModChipDefinition chip = null;
			if (data.modChipUID >= 0)
			{
				chip = (ModChipDefinition)GameManager.instance.itemDatabase.GetItem(data.modChipUID);
			}
			_modChip = chip;
			_modChipSlot.Insert(chip);
		}
		if (data.hitPoints >= 0)
		{
			baseHitPoints = data.hitPoints;
		}
		if (data.attack >= 0)
		{
			baseAttack = data.attack;
		}
		if (data.luck >= 0)
		{
			baseLuck = data.luck;
		}
		if (data.dodge >= 0)
		{
			baseDodge = data.dodge;
		}
		_hitPoints = maxHitPoints;
	}

	public CharacterData GetCharacterData()
	{
		CharacterData data = new CharacterData();
		data.uid = uid;
		data.level = _level;
		data.xp = _xp;
		data.shinyPoints = _shinyPoints;
		data.shinyRank = _shinyRank;
		data.abilityUIDs = _abilities.ConvertAll((AbilityData input) => input.uid);
		data.isFavorite = _isFavorite;
		data.isViewed = _isViewed;
		data.characterUID = _characterDefinition.uid;
		data.lastRewardLevel = _lastRewardLevel;
		data.selectedRewards = _selectedRewards;
		data.hitPointsTier = _hitPointsTier;
		data.attackTier = _attackTier;
		data.speedTier = _speedTier;
		data.luckTier = _luckTier;
		data.dodgeTier = _dodgeTier;
		if (_modChip != null)
		{
			data.modChipUID = _modChip.uid;
		}
		return data;
	}

	public void EquipModChip(ModChipDefinition modChipDef)
	{
		if (modChipDef == null || !_modChipUnlocked)
		{
			return;
		}
		AchievementsDatabase.UnlockAchievementId("TTG_MODTHATBOD");
		_modChip = modChipDef;
		_modChipSlot.Insert(modChipDef);
		OnUpdated();
		OnModChipEquipped(modChipDef);
	}

	public void AddXP(int amount)
	{
		_xp += amount;
		OnGainedXP();
		while (_xp >= currentLevelData.xpToNextLevel)
		{
			_level++;
			if (_level >= _levelTable.maxLevel)
			{
				AchievementsDatabase.UnlockAchievementId("TTG_NOTSOTEENYNOW");
			}
			if (_level > 4)
			{
				Player.instance.SetTrigger("runTutorialEnhancementUnlocked");
			}
			OnLeveled();
		}
	}

	public void Transform(string id)
	{
		CharacterTransformation transformation = _characterDefinition.GetCharacterTransformationById(id);
		if (transformation == _activeTransformation)
		{
			return;
		}
		_activeTransformation = transformation;
		int count = _abilities.Count;
		_abilities.Clear();
		if (_activeTransformation == null)
		{
			for (int i = 0; i < count; i++)
			{
				_abilities.Add(GameManager.instance.abilityDatabase.GetAbility(_characterDefinition.abilitySlots[i].abilityId));
			}
		}
		else
		{
			for (int j = 0; j < count; j++)
			{
				_abilities.Add(GameManager.instance.abilityDatabase.GetAbility(_activeTransformation.abilitySlots[j].abilityId));
			}
		}
		OnTransformed();
	}

	public void ResetTransformation()
	{
		if (_activeTransformation == null)
		{
			return;
		}
		int count = _abilities.Count;
		_abilities.Clear();
		for (int i = 0; i < count; i++)
		{
			_abilities.Add(GameManager.instance.abilityDatabase.GetAbility(_characterDefinition.abilitySlots[i].abilityId));
		}
		_activeTransformation = null;
	}

	public void DoDamage(DamageResult damageResult)
	{
		if (damageResult.source != null)
		{
			damageResult.source.OnOutgoingDamage(damageResult);
		}
		OnIncomingDamage(damageResult);
		if (!damageResult.isDodged)
		{
			hitPoints = _hitPoints - damageResult.totalDamage;
			UnityEngine.Debug.Log("[PortBattle] damage " + characterDefinition.characterName + " -" + damageResult.totalDamage + " hp=" + _hitPoints + "/" + maxHitPoints); // PORTDEBUG-TEMP
			if (damageResult.totalDamage > 0)
			{
				InterruptResult interruptResult = new InterruptResult(true, true);
				OnIncomingInterrupt(interruptResult);
				OnInterruptReceived(interruptResult);
			}
		}
		else
		{
			OnDodged(damageResult);
		}
		OnDamageReceived(damageResult);
		if (damageResult.source != null)
		{
			damageResult.source.OnDamageDealt(damageResult);
		}
	}

	public void DoHeal(HealResult healResult)
	{
		if (healResult.source != null)
		{
			healResult.source.OnOutgoingHeal(healResult);
		}
		OnIncomingHeal(healResult);
		hitPoints = healResult.amount + _hitPoints;
		OnHealReceived(healResult);
		if (healResult.source != null)
		{
			healResult.source.OnHealDealt(healResult);
		}
	}

	public void DoBuff(BuffResult buffResult)
	{
		OnIncomingBuff(buffResult);
		switch (buffResult.statType)
		{
		case CharacterStatType.Attack:
			if (buffResult.isBonus)
			{
				tempAttackBonus += buffResult.amount;
			}
			else
			{
				attackModifier += buffResult.modifier;
			}
			break;
		case CharacterStatType.Speed:
			if (buffResult.isBonus)
			{
				tempSpeedBonus += buffResult.amount;
			}
			else
			{
				speedModifier += buffResult.modifier;
			}
			break;
		case CharacterStatType.Luck:
			if (buffResult.isBonus)
			{
				tempLuckBonus += buffResult.amount;
			}
			else
			{
				luckModifier += buffResult.modifier;
				Debug.Log(string.Format("Modified Luck Modifier by {0}. New luckModifier value is {1}", buffResult.modifier, _luckModifier));
			}
			break;
		case CharacterStatType.Dodge:
			if (buffResult.isBonus)
			{
				tempDodgeBonus += buffResult.amount;
			}
			else
			{
				dodgeModifier += buffResult.modifier;
			}
			break;
		}
		OnBuffReceived(buffResult);
	}

	public void DoInterrupt(InterruptResult result)
	{
		OnIncomingInterrupt(result);
		OnInterruptReceived(result);
	}

	public void AddStatusEffect(StatusEffect effect)
	{
		effect.Removed += HandleStatusEffectRemoved;
		_statusEffects.Add(effect);
		OnStatusEffectAdded(effect);
		OnUpdated();
	}

	public void RemoveStatusEffect(Type type)
	{
		StatusEffect effect = _statusEffects.Find((StatusEffect obj) => obj.GetType() == type);
		if (effect != null)
		{
			effect.Remove();
			OnUpdated();
		}
	}

	// shortcut: generic body has no pseudo-C (shared generic); rebuilt from the <RemoveStatusEffect`1>m__1<T> lambda and the Type overload
	public void RemoveStatusEffect<T>()
	{
		StatusEffect effect = _statusEffects.Find((StatusEffect obj) => obj is T);
		if (effect != null)
		{
			effect.Remove();
			OnUpdated();
		}
	}

	public void RemoveAllStatusEffectsByType(StatusEffectType type)
	{
		int i = _statusEffects.Count;
		while (--i >= 0)
		{
			if (_statusEffects[i].type == type)
			{
				_statusEffects[i].Remove();
			}
		}
		OnUpdated();
	}

	public void RemoveAllStatusEffects()
	{
		int i = _statusEffects.Count;
		while (--i >= 0)
		{
			_statusEffects[i].Remove();
		}
		OnUpdated();
	}

	public StatusEffect GetStatusEffect(Type type)
	{
		return _statusEffects.Find((StatusEffect obj) => obj.GetType() == type);
	}

	// shortcut: generic body has no pseudo-C (shared generic); rebuilt from the <GetStatusEffect`1>m__2<T> lambda
	public T GetStatusEffect<T>() where T : StatusEffect
	{
		return (T)_statusEffects.Find((StatusEffect obj) => obj is T);
	}

	public bool HasStatusEffect(Type type)
	{
		return GetStatusEffect(type) != null;
	}

	// shortcut: generic body has no pseudo-C (shared generic); mirrors the Type overload
	public bool HasStatusEffect<T>() where T : StatusEffect
	{
		return GetStatusEffect<T>() != null;
	}

	public bool HasStatusEffect(StatusEffectType type)
	{
		return _statusEffects.Find((StatusEffect obj) => obj.type == type) != null;
	}

	public bool HasZoomedOutStatusEffect()
	{
		return _statusEffects.Find((StatusEffect obj) => obj.isZoomedOut) != null;
	}

	private void HandleStatusEffectRemoved(StatusEffect effect)
	{
		effect.Removed -= HandleStatusEffectRemoved;
		_statusEffects.Remove(effect);
		OnStatusEffectRemoved(effect);
		OnUpdated();
	}

	public int GetBaseStatByType(CharacterStatType type)
	{
		switch (type)
		{
		case CharacterStatType.HitPoints:
			return baseHitPoints;
		case CharacterStatType.Attack:
			return baseAttack;
		case CharacterStatType.Speed:
			return baseSpeed;
		case CharacterStatType.Luck:
			return baseLuck;
		default:
			return baseDodge;
		}
	}

	public int GetModifiedBaseStatByType(CharacterStatType type)
	{
		switch (type)
		{
		case CharacterStatType.HitPoints:
			return maxHitPoints;
		case CharacterStatType.Attack:
			return attack;
		case CharacterStatType.Speed:
			return speed;
		case CharacterStatType.Luck:
			return luck;
		default:
			return dodge;
		}
	}

	public int GetBaseStatOffsetByType(CharacterStatType type)
	{
		switch (type)
		{
		case CharacterStatType.HitPoints:
			return _characterDefinition.baseHitPointsOffset;
		case CharacterStatType.Attack:
			return _characterDefinition.baseAttackOffset;
		case CharacterStatType.Speed:
			return _characterDefinition.baseSpeedOffset;
		case CharacterStatType.Luck:
			return _characterDefinition.baseLuckOffset;
		default:
			return _characterDefinition.baseDodgeOffset;
		}
	}

	public int GetBaseStatPlusOffsetByType(CharacterStatType type)
	{
		switch (type)
		{
		case CharacterStatType.HitPoints:
			return baseHitPoints + _characterDefinition.baseHitPointsOffset;
		case CharacterStatType.Attack:
			return baseAttack + _characterDefinition.baseAttackOffset;
		case CharacterStatType.Speed:
			return baseSpeed + _characterDefinition.baseSpeedOffset;
		case CharacterStatType.Luck:
			return baseLuck + _characterDefinition.baseLuckOffset;
		default:
			return baseDodge + _characterDefinition.baseDodgeOffset;
		}
	}

	public int GetStatBonusByType(CharacterStatType type)
	{
		switch (type)
		{
		case CharacterStatType.HitPoints:
			return _hitPointsBonus;
		case CharacterStatType.Attack:
			return _attackBonus;
		case CharacterStatType.Speed:
			return _speedBonus;
		case CharacterStatType.Luck:
			return _luckBonus;
		default:
			return _dodgeBonus;
		}
	}

	public void SelectReward(LevelUpReward reward)
	{
		if (_selectedRewards.Contains(reward.uid))
		{
			return;
		}
		_selectedRewards.Add(reward.uid);
		ProcessReward(reward);
		if (reward.type == LevelUpRewardType.StatUpgrade)
		{
			switch (reward.statType)
			{
			case CharacterStatType.HitPoints:
				_hitPointsTier++;
				Debug.Log("Increased HitPoints tier level");
				break;
			case CharacterStatType.Attack:
				_attackTier++;
				Debug.Log("Increased Attack tier level");
				break;
			case CharacterStatType.Speed:
				_speedTier++;
				Debug.Log("Increased Speed tier level");
				break;
			case CharacterStatType.Luck:
				_luckTier++;
				Debug.Log("Increased Luck tier level");
				break;
			case CharacterStatType.Dodge:
				_dodgeTier++;
				Debug.Log("Increased Dodge tier level");
				break;
			}
		}
		_lastRewardLevel++;
		Debug.Log("lastRewardLevel is now " + _lastRewardLevel);
		OnUpdated();
	}

	public bool IsAbilityShiny(AbilityData ability)
	{
		List<AbilitySlot> slots = (_activeTransformation == null) ? _characterDefinition.orderedSlots : _activeTransformation.orderedSlots;
		for (int i = 0; i < slots.Count; i++)
		{
			if (slots[i].abilityId == ability.uid)
			{
				return i + 1 <= _shinyRank;
			}
		}
		return false;
	}

	public AbilitySlot GetAbilitySlot(AbilityData ability)
	{
		return abilitySlots.Find((AbilitySlot obj) => obj.abilityId == ability.uid);
	}

	private void ProcessReward(LevelUpReward reward)
	{
		if (processedRewards.Contains(reward.uid))
		{
			return;
		}
		switch (reward.type)
		{
		case LevelUpRewardType.ModChipUnlock:
			_modChipUnlocked = true;
			break;
		case LevelUpRewardType.AbilityUnlock:
			_abilities.Add(GameManager.instance.abilityDatabase.GetAbility(_characterDefinition.abilitySlots.GetLastItem().abilityId));
			break;
		case LevelUpRewardType.StatUpgrade:
			switch (reward.statType)
			{
			case CharacterStatType.HitPoints:
				baseHitPoints = Mathf.Min(baseHitPoints + reward.statValueInt, _characterDefinition.maxHitPoints - _characterDefinition.baseHitPointsOffset);
				break;
			case CharacterStatType.Attack:
				baseAttack = Mathf.Min(baseAttack + reward.statValueInt, _characterDefinition.maxAttack - _characterDefinition.baseAttackOffset);
				break;
			case CharacterStatType.Speed:
				baseSpeed = Mathf.Min(baseSpeed + reward.statValueInt, _characterDefinition.maxSpeed - _characterDefinition.baseSpeedOffset);
				break;
			case CharacterStatType.Luck:
				baseLuck = Mathf.Min(baseLuck + reward.statValueInt, _characterDefinition.maxLuck - _characterDefinition.baseLuckOffset);
				break;
			case CharacterStatType.Dodge:
				baseDodge = Mathf.Min(baseDodge + reward.statValueInt, _characterDefinition.maxDodge - _characterDefinition.baseDodgeOffset);
				break;
			}
			break;
		}
		processedRewards.Add(reward.uid);
	}

	protected void OnUpdated()
	{
		if (Updated__BackingField != null)
		{
			Updated__BackingField();
		}
		if (UpdatedCharacter__BackingField != null)
		{
			UpdatedCharacter__BackingField(this);
		}
	}

	protected void OnDeath()
	{
		if (Death__BackingField != null)
		{
			Death__BackingField();
		}
		if (DeathCharacter__BackingField != null)
		{
			DeathCharacter__BackingField(this);
		}
	}

	protected void OnOutgoingDamage(DamageResult damageResult)
	{
		if (OutgoingDamage__BackingField != null)
		{
			OutgoingDamage__BackingField(damageResult);
		}
	}

	protected void OnIncomingDamage(DamageResult damageResult)
	{
		if (IncomingDamage__BackingField != null)
		{
			IncomingDamage__BackingField(damageResult);
		}
	}

	protected void OnDamageReceived(DamageResult damageResult)
	{
		if (DamageReceived__BackingField != null)
		{
			DamageReceived__BackingField(damageResult);
		}
	}

	protected void OnDamageDealt(DamageResult damageResult)
	{
		if (DamageDealt__BackingField != null)
		{
			DamageDealt__BackingField(damageResult);
		}
	}

	protected void OnOutgoingHeal(HealResult healResult)
	{
		if (OutgoingHeal__BackingField != null)
		{
			OutgoingHeal__BackingField(healResult);
		}
	}

	protected void OnIncomingHeal(HealResult healResult)
	{
		if (IncomingHeal__BackingField != null)
		{
			IncomingHeal__BackingField(healResult);
		}
	}

	protected void OnHealReceived(HealResult healResult)
	{
		if (HealReceived__BackingField != null)
		{
			HealReceived__BackingField(healResult);
		}
	}

	protected void OnHealDealt(HealResult healResult)
	{
		if (HealDealt__BackingField != null)
		{
			HealDealt__BackingField(healResult);
		}
	}

	protected void OnIncomingBuff(BuffResult buffResult)
	{
		if (IncomingBuff__BackingField != null)
		{
			IncomingBuff__BackingField(buffResult);
		}
	}

	protected void OnBuffReceived(BuffResult buffResult)
	{
		if (BuffReceived__BackingField != null)
		{
			BuffReceived__BackingField(buffResult);
		}
	}

	protected void OnHurt()
	{
		if (Hurt__BackingField != null)
		{
			Hurt__BackingField();
		}
	}

	protected void OnHealed()
	{
		if (Healed__BackingField != null)
		{
			Healed__BackingField();
		}
	}

	protected void OnDodged(DamageResult result)
	{
		if (Dodged__BackingField != null)
		{
			Dodged__BackingField(result);
		}
	}

	protected void OnIncomingInterrupt(InterruptResult result)
	{
		if (IncomingInterrupt__BackingField != null)
		{
			IncomingInterrupt__BackingField(result);
		}
	}

	protected void OnInterruptReceived(InterruptResult result)
	{
		if (InterruptReceived__BackingField != null)
		{
			InterruptReceived__BackingField(result);
		}
	}

	protected void OnStatusEffectAdded(StatusEffect effect)
	{
		if (StatusEffectAdded__BackingField != null)
		{
			StatusEffectAdded__BackingField(effect);
		}
	}

	protected void OnStatusEffectRemoved(StatusEffect effect)
	{
		if (StatusEffectRemoved__BackingField != null)
		{
			StatusEffectRemoved__BackingField(effect);
		}
	}

	protected void OnTransformed()
	{
		if (Transformed__BackingField != null)
		{
			Transformed__BackingField();
		}
	}

	protected void OnGainedXP()
	{
		if (GainedXP__BackingField != null)
		{
			GainedXP__BackingField();
		}
	}

	protected void OnLeveled()
	{
		if (Leveled__BackingField != null)
		{
			Leveled__BackingField();
		}
	}

	protected void OnModChipEquipped(ModChipDefinition modChipDef)
	{
		if (ModChipEquipped__BackingField != null)
		{
			ModChipEquipped__BackingField(modChipDef);
		}
	}

	public int AttackAbilityPositionModified(float abilitySlotPosition)
	{
		int tier = Mathf.FloorToInt((abilitySlotPosition - 1f) / (100f / (float)GameManager.instance.gameSettings.actionMeterMultiplierTiers));
		tier = Mathf.Clamp(tier + 1, 1, GameManager.instance.gameSettings.actionMeterMultiplierTiers);
		int value = _attackBonus + Mathf.CeilToInt(Mathf.Max(0f, _baseAttackMultiplier) * (float)((baseAttack + attackTeamBoost) * tier)) + attackTempIncrease;
		if (value < 1)
		{
			value = 1;
		}
		return value;
	}

	public int AttackAbilityPositionModified(AbilityData ability)
	{
		AbilitySlot slot = abilitySlots.Find((AbilitySlot obj) => obj.abilityId == ability.uid);
		if (slot == null)
		{
			return 0;
		}
		return AttackAbilityPositionModified((float)slot.position);
	}

	public int GetTempAttackBonusForSlotPosition(float abilitySlotPosition)
	{
		return _tempAttackBonus;
	}

	public int GetTempAttackBonusForSlotPosition(AbilityData ability)
	{
		AbilitySlot slot = abilitySlots.Find((AbilitySlot obj) => obj.abilityId == ability.uid);
		if (slot == null)
		{
			return 0;
		}
		return _tempAttackBonus;
	}

	public int GetPositionMultiplier(AbilityData ability)
	{
		AbilitySlot slot = GetAbilitySlot(ability);
		if (slot == null)
		{
			return 1;
		}
		int tier = Mathf.FloorToInt((float)(slot.position - 1) / (100f / (float)GameManager.instance.gameSettings.actionMeterMultiplierTiers));
		return Mathf.Clamp(tier + 1, 1, GameManager.instance.gameSettings.actionMeterMultiplierTiers);
	}
}
