using System.Collections.Generic;
using UnityEngine;

public class PlayerAI : MonoBehaviour
{
	private static int defaultAbilityUseLimit = 3;

	private static Dictionary<AbilityType, int> abilityUseLimits = new Dictionary<AbilityType, int> { { AbilityType.Transformation, 1 } };

	private static Dictionary<string, int> scriptUseLimits = new Dictionary<string, int>
	{
		{ "AbilityScript_Nuhuh", 1 },
		{ "AbilityScript_Tofu", 1 }
	};

	public float thinkDelay = 0.5f;

	public float indecisiveChance = 0.9f;

	public float abilityDelay = 2f;

	public float healthThreshold = 0.3f;

	public int numAbilitiesToSwap = 2;

	public float swapChance = 0.03f;

	public int numConsecutiveAbilitiesToForce = 5;

	protected BattleController battleController;

	protected ActionMeter actionMeter;

	protected BattleCharacter battleCharacter;

	protected Character character;

	protected PortraitSwitcher portraits;

	protected List<Character> party;

	protected ActionMeter enemyActionMeter;

	protected BattleCharacter enemyCharacter;

	protected List<Character> enemyParty;

	protected int numEnemyAbilityUsesSinceLast;

	private float thinkCounter;

	private bool forceDecision;

	private AbilityData lastUsedAbility;

	private int lastUsedConsecutiveCount;

	protected int numAbilitiesToSwapCount; // Port-only: protected so PlayerAI_HoodedHood.CheckForSwap compiles (IL2CPP ignores access).

	private Dictionary<AbilityData, int> consecutiveUseCounts = new Dictionary<AbilityData, int>();

	private Dictionary<Character, int> consecutiveDodgeCounts = new Dictionary<Character, int>();

	private Dictionary<Character, int> consecutiveDodgeMaxCounts = new Dictionary<Character, int>();

	private bool _isEnabled = true;

	public bool isEnabled
	{
		get
		{
			return _isEnabled;
		}
		set
		{
			_isEnabled = value;
		}
	}

	protected virtual void Awake()
	{
		actionMeter = GetComponent<ActionMeter>();
		thinkCounter = thinkDelay;
	}

	protected virtual void Start()
	{
		battleController = BattleController.instance;
		if (actionMeter == battleController.playerActionMeter)
		{
			portraits = battleController.playerPortraits;
			party = battleController.playerParty;
			enemyActionMeter = battleController.enemyActionMeter;
			enemyParty = battleController.enemyParty;
		}
		else
		{
			portraits = battleController.enemyPortraits;
			party = battleController.enemyParty;
			enemyActionMeter = battleController.playerActionMeter;
			enemyParty = battleController.playerParty;
		}
		actionMeter.AbilityUsed += HandleAbilityUsed;
		actionMeter.CharacterChanged += HandleCharacterChanged;
		HandleCharacterChanged();
		enemyActionMeter.AbilityUsed += HandleEnemyAbilityUsed;
		enemyActionMeter.CharacterChanged += HandleEnemyCharacterChanged;
		HandleEnemyCharacterChanged();
		SetInputEnabled(false);
	}

	private void HandleAbilityUsed(ActionMeter actionMeter, Character character, AbilityData ability)
	{
		numEnemyAbilityUsesSinceLast = 0;
	}

	private void HandleEnemyAbilityUsed(ActionMeter actionMeter, Character character, AbilityData ability)
	{
		numEnemyAbilityUsesSinceLast++;
		if (numConsecutiveAbilitiesToForce <= numEnemyAbilityUsesSinceLast)
		{
			forceDecision = true;
		}
	}

	private void OnEnable()
	{
		SetInputEnabled(false);
	}

	private void OnDisable()
	{
		SetInputEnabled(true);
	}

	// The binary inlines this loop in Start, OnEnable and OnDisable: the AI side ignores taps on its buttons and portraits.
	private void SetInputEnabled(bool enabled)
	{
		if (actionMeter == null)
		{
			return;
		}
		int count = actionMeter.abilityButtons.Count;
		for (int i = 0; i < count; i++)
		{
			actionMeter.abilityButtons[i].boxCollider2D.enabled = enabled;
		}
		if (portraits != null)
		{
			portraits.boxCollider2D.enabled = enabled;
		}
	}

	private void OnDestroy()
	{
		if (character != null)
		{
			character.IncomingDamage -= HandleIncomingDamage;
			character.DamageReceived -= HandleDamageReceived;
			character = null;
		}
		if (actionMeter != null)
		{
			actionMeter.AbilityUsed -= HandleAbilityUsed;
			actionMeter.CharacterChanged -= HandleCharacterChanged;
			actionMeter = null;
		}
		if (enemyActionMeter != null)
		{
			enemyActionMeter.AbilityUsed -= HandleEnemyAbilityUsed;
			enemyActionMeter.CharacterChanged -= HandleEnemyCharacterChanged;
			enemyActionMeter = null;
		}
	}

	private void Update()
	{
		if (Time.frameCount % 120 == 0) Debug.Log("[PortAI] update en=" + _isEnabled + " paused=" + actionMeter.isPaused + " waiting=" + battleController.waiting + " casting=" + actionMeter.isCasting); // PORTDEBUG-TEMP
		if (!_isEnabled || actionMeter.isPaused || battleController.waiting || actionMeter.isCasting)
		{
			return;
		}
		if (thinkCounter <= 0f)
		{
			MakeDecision();
			thinkCounter += thinkDelay;
		}
		else
		{
			thinkCounter -= Time.deltaTime;
		}
	}

	// The binary inlines this lookup: limit by ability type or by script name, defaultAbilityUseLimit otherwise.
	private static int GetUseLimit(AbilityData ability, bool byScript)
	{
		if (byScript)
		{
			return scriptUseLimits.ContainsKey(ability.scriptName) ? scriptUseLimits[ability.scriptName] : defaultAbilityUseLimit;
		}
		return abilityUseLimits.ContainsKey(ability.type) ? abilityUseLimits[ability.type] : defaultAbilityUseLimit;
	}

	protected virtual void MakeDecision()
	{
		List<AbilityButton> activated = actionMeter.GetActivatedAbilityButtons();
		Debug.Log("[PortAI] decide " + name + " activated=" + activated.Count + "/" + actionMeter.abilityButtons.Count + " progress=" + actionMeter.progress + " force=" + forceDecision); // PORTDEBUG-TEMP
		if (CheckForSwap() || activated.Count < 1)
		{
			return;
		}
		if (!forceDecision && Random.value <= indecisiveChance && actionMeter.progress != 1f)
		{
			return;
		}
		AbilityButton button = null;
		bool notHurt = true;
		if (IsPartyHurt(party, healthThreshold))
		{
			notHurt = false;
			List<AbilityButton> heals = activated.FindAll((AbilityButton b) => b.abilityData != null && b.abilityData.type == AbilityType.Heal);
			if (heals.Count > 0 && Random.value <= 0.25f)
			{
				while (heals.Count > 0)
				{
					int idx = Random.Range(0, heals.Count);
					AbilityButton candidate = heals[idx];
					heals.RemoveAt(idx);
					if (CanUseAbility(candidate.abilityData))
					{
						button = candidate;
						break;
					}
				}
			}
		}
		if (button == null)
		{
			List<AbilityButton> list = (!notHurt || !IsPartyHurt(party) || Random.value >= 0.5f) ? activated.FindAll((AbilityButton b) => b.abilityData.type != AbilityType.Heal) : new List<AbilityButton>(activated);
			AbilityButton found;
			if (actionMeter.progress >= 0.85f)
			{
				found = list.Find((AbilityButton b) => b.abilityData.type == AbilityType.ActionMeter && b.abilityData.actionMeterEffect == ActionMeterEffect.Fill);
				if (found != null)
				{
					list.Remove(found);
				}
			}
			found = list.Find((AbilityButton b) => b.abilityData.type == AbilityType.StatusEffect && b.abilityData.statusEffect == StatusEffectName.ActionMeterSpeedModifier && b.abilityData.bonus > 0);
			if (found != null)
			{
				ActionMeterSpeedModifier speedModifier = actionMeter.GetStatusEffect<ActionMeterSpeedModifier>();
				if (speedModifier != null && speedModifier.isBonus)
				{
					list.Remove(found);
				}
			}
			found = list.Find((AbilityButton b) => b.abilityData.type == AbilityType.StatusEffect && b.abilityData.statusEffect == StatusEffectName.ProtectionBubble);
			if (found != null && actionMeter.GetStatusEffect<ProtectionBubble>() != null)
			{
				list.Remove(found);
			}
			found = list.Find((AbilityButton b) => b.abilityData.scriptName == "AbilityScript_Nuhuh");
			if (found != null)
			{
				bool enemyBuffed = enemyCharacter.character.HasStatusEffect(StatusEffectType.Buff) || enemyActionMeter.HasStatusEffect(StatusEffectType.Buff);
				bool selfDebuffed = character.HasStatusEffect(StatusEffectType.Debuff) || actionMeter.HasStatusEffect(StatusEffectType.Debuff);
				if (!enemyBuffed && !selfDebuffed)
				{
					list.Remove(found);
				}
			}
			while (list.Count > 0)
			{
				int idx2 = Random.Range(0, list.Count);
				AbilityButton candidate2 = list[idx2];
				list.RemoveAt(idx2);
				if (CanUseAbility(candidate2.abilityData))
				{
					button = candidate2;
					break;
				}
			}
		}
		if (button != null)
		{
			if (button.abilityData.scriptName == "AbilityScript_Tofu")
			{
				List<TofuPickup> tofus = BattleObjectManager.instance.GetAllObjects<TofuPickup>();
				if (tofus.Count > 0 && (bool)tofus.Find((TofuPickup t) => !t.isPlayerTofu))
				{
					Debug.Log("Tofu Pickup already exists, so not using Tofu ability");
					button = null;
				}
			}
			PressButton(button);
			return;
		}
		Character swapCharacter = GetSwapCharacter();
		if (swapCharacter != null)
		{
			portraits.SelectCharacter(swapCharacter);
			return;
		}
		bool allBlocked = true;
		int count = actionMeter.abilityButtons.Count;
		for (int i = 0; i < count; i++)
		{
			AbilityData data = actionMeter.abilityButtons[i].abilityData;
			if (data == null)
			{
				continue;
			}
			int uses = consecutiveUseCounts[data];
			bool atLimit = data == lastUsedAbility && (uses >= GetUseLimit(data, false) || uses >= GetUseLimit(data, true));
			if (data.type != AbilityType.Heal || !IsPartyHurt(party))
			{
				if (data.type == AbilityType.Transformation && lastUsedAbility != null && lastUsedAbility.type != AbilityType.Transformation)
				{
					atLimit = false;
				}
			}
			if (!atLimit)
			{
				allBlocked = false;
			}
		}
		if (allBlocked)
		{
			lastUsedAbility = null;
			lastUsedConsecutiveCount = 0;
			consecutiveUseCounts.Clear();
		}
	}

	protected bool IsPartyHurt(List<Character> checkParty, float threshold = 1f)
	{
		int count = checkParty.Count;
		for (int i = 0; i < count; i++)
		{
			if (checkParty[i].isAlive && checkParty[i].hitPointsRatio < threshold)
			{
				return true;
			}
		}
		return false;
	}

	protected bool CanUseAbility(AbilityData ability)
	{
		if (ability == null)
		{
			return false;
		}
		if (lastUsedAbility != null && ability.type == AbilityType.Transformation && lastUsedAbility.type == AbilityType.Transformation)
		{
			return false;
		}
		if (character.level > 2 && ability == lastUsedAbility)
		{
			int typeLimit = GetUseLimit(ability, false);
			int scriptLimit = GetUseLimit(ability, true);
			int uses = consecutiveUseCounts[ability];
			if (typeLimit <= uses || scriptLimit <= uses)
			{
				return false;
			}
		}
		return true;
	}

	protected Character GetSwapCharacter()
	{
		if (!portraits.isEnabled || party.Count < 2)
		{
			return null;
		}
		List<Character> candidates = new List<Character>();
		int count = party.Count;
		for (int i = 0; i < count; i++)
		{
			if (party[i] != battleCharacter.character && !party[i].isDead && !party[i].isKnockedOut)
			{
				candidates.Add(party[i]);
			}
		}
		if (candidates.Count > 0)
		{
			return candidates[Random.Range(0, candidates.Count)];
		}
		return null;
	}

	protected virtual bool CheckForSwap()
	{
		if (!portraits.isEnabled || numAbilitiesToSwapCount < numAbilitiesToSwap || swapChance < Random.value)
		{
			return false;
		}
		Character swapCharacter = GetSwapCharacter();
		if (swapCharacter == null)
		{
			return false;
		}
		portraits.SelectCharacter(swapCharacter);
		return true;
	}

	private void PressButton(AbilityButton button)
	{
		if (button == null || !button.isActivated)
		{
			return;
		}
		button.Press();
		forceDecision = false;
		if (button.abilityData == lastUsedAbility)
		{
			lastUsedConsecutiveCount++;
			consecutiveUseCounts[button.abilityData] = consecutiveUseCounts[button.abilityData] + 1;
		}
		else
		{
			lastUsedAbility = button.abilityData;
			lastUsedConsecutiveCount = 1;
			int count = character.abilities.Count;
			for (int i = 0; i < count; i++)
			{
				AbilityData other = character.abilities[i];
				if (other != button.abilityData && consecutiveUseCounts[other] > 0)
				{
					consecutiveUseCounts[other] = consecutiveUseCounts[other] - 1;
				}
			}
		}
		numAbilitiesToSwapCount++;
		thinkCounter += abilityDelay;
	}

	private void HandleCharacterChanged()
	{
		if (character != null)
		{
			character.IncomingDamage -= HandleIncomingDamage;
			character.DamageReceived -= HandleDamageReceived;
			if (actionMeter.character.character != character)
			{
				lastUsedAbility = null;
				lastUsedConsecutiveCount = 0;
				numAbilitiesToSwapCount = 0;
				numAbilitiesToSwap = Random.Range(2, 4);
				consecutiveUseCounts.Clear();
			}
		}
		battleCharacter = actionMeter.character;
		character = battleCharacter.character;
		if (character != null)
		{
			character.IncomingDamage += HandleIncomingDamage;
			character.DamageReceived += HandleDamageReceived;
			if (!consecutiveDodgeMaxCounts.ContainsKey(character))
			{
				consecutiveDodgeMaxCounts.Add(character, Random.Range(1, 3));
			}
			consecutiveUseCounts.Clear();
			int count = character.abilities.Count;
			for (int i = 0; i < count; i++)
			{
				consecutiveUseCounts.Add(character.abilities[i], 0);
			}
		}
	}

	private void HandleIncomingDamage(DamageResult damageResult)
	{
		if (consecutiveDodgeCounts.ContainsKey(character) && consecutiveDodgeMaxCounts[character] <= consecutiveDodgeCounts[character])
		{
			damageResult.isDodged = false;
		}
	}

	private void HandleDamageReceived(DamageResult damageResult)
	{
		if (!damageResult.isDodged)
		{
			consecutiveDodgeCounts[character] = 0;
			consecutiveDodgeMaxCounts[character] = Random.Range(1, 3);
		}
		else if (!consecutiveDodgeCounts.ContainsKey(character))
		{
			consecutiveDodgeCounts.Add(character, 1);
		}
		else
		{
			consecutiveDodgeCounts[character] = consecutiveDodgeCounts[character] + 1;
		}
	}

	private void HandleEnemyCharacterChanged()
	{
		enemyCharacter = enemyActionMeter.character;
	}
}
