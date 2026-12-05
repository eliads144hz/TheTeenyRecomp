using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class ChallengeModeManager : MonoBehaviour
{
	public static bool useTestMode;

	public static ChallengeModeType testMode;

	public static ChallengeModeDefinition modeDefinition;

	public static ChallengeModeValues currentModeValues;

	public static bool isChallengeModeActive;

	public static bool challengeWon;

	public static bool challengeModeDirty;

	public static bool challengeModeHard;

	private ChallengeModeType modeType;

	private BattleController battleController;

	private ActionMeter playerActionMeter;

	private ActionMeter enemyActionMeter;

	private AbilityBlocker playerWaffle;

	private AbilityBlocker enemyWaffle;

	private StatusEffect playerDanceEffect;

	private StatusEffect enemyDanceEffect;

	private bool playerSwapDirty;

	private bool enemySwapDirty;

	private CharacterStatBuff keepItClassyBuff;

	private float reapplyDelay = 1f;

	private float keepItClassyBuffTimer;

	private float keepItClassySwitchTimer;

	private bool updateSwitchTimerWhenWaiting;

	private GameObject hotPotato;

	private float blinkTimer;

	private float blinkSpeed;

	private float startSpeed = 1f;

	private float totalSpeedIncrease = 3.5f;

	private float timeElapsed;

	private float maxTimeElapsed = 20f;

	private float currentPotatoTimer = 20f;

	private bool potatoMoving;

	private static ChallengeModeManager _instance;

	public float skillChillCooldownTime
	{
		get
		{
			if (currentModeValues == null)
			{
				return 3f;
			}
			return currentModeValues.floatValue1;
		}
	}

	public static ChallengeModeManager instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new GameObject("ChallengeModeManager").AddComponent<ChallengeModeManager>();
			}
			return _instance;
		}
	}

	public void Init()
	{
		battleController = BattleController.instance;
		playerActionMeter = battleController.playerActionMeter;
		enemyActionMeter = battleController.enemyActionMeter;
		if (modeDefinition == null)
		{
			return;
		}
		modeType = modeDefinition.challengeModeType;
		if (modeType == ChallengeModeType.ChatteringTeeth)
		{
			StartCoroutine("ChatteringTeethRoutine");
		}
		if (modeType == ChallengeModeType.CrazyTofu)
		{
			StartCoroutine("CrazyTofuRoutine");
		}
		if (modeType == ChallengeModeType.Waffles)
		{
			StartWaffles();
		}
		if (modeType == ChallengeModeType.DanceParty)
		{
			StartDanceParty();
		}
		if (modeType == ChallengeModeType.SkillChill)
		{
			StartSkillChill();
		}
		if (modeType == ChallengeModeType.FigFlipper)
		{
			StartFigFlipper();
		}
		if (modeType == ChallengeModeType.KeepItClassy)
		{
			StartKeepItClassy();
		}
		if (modeType == ChallengeModeType.BossFight)
		{
			StartBossFight();
		}
		if (modeType == ChallengeModeType.HotPotato)
		{
			StartCoroutine("HotPotatoRoutine");
		}
	}

	private IEnumerator ChatteringTeethRoutine()
	{
		yield return null;
		while (currentModeValues != null)
		{
			if (BattleController.instance != null && BattleController.instance.isBattleRunning)
			{
				BattleCharacter playerCharacter = BattleController.instance.playerCharacter;
				BattleCharacter enemyCharacter = BattleController.instance.enemyCharacter;
				ActionMeter playerMeter = BattleController.instance.playerActionMeter;
				ActionMeter enemyMeter = BattleController.instance.enemyActionMeter;
				if (playerCharacter != null && enemyCharacter != null && currentModeValues != null)
				{
					SpawnTeeth(playerCharacter, enemyMeter);
					SpawnTeeth(enemyCharacter, playerMeter);
				}
			}
			yield return new WaitForSeconds(currentModeValues.timer);
		}
	}

	// Port-only helper: the original inlines this block twice (teeth spawn on one fig and bite the other meter).
	private void SpawnTeeth(BattleCharacter from, ActionMeter targetMeter)
	{
		Drone drone = ObjectPool.GetObjectFromResource<Drone>("Prefabs/FX/JokerTeeth", from.model.position, true);
		if (drone != null)
		{
			drone.transform.localScale = from.transform.localScale;
		}
		StatusEffectManager.instance.AddActionMeterStatusEffect(targetMeter, new AttackDrone(drone, targetMeter, null, currentModeValues.floatValue1, currentModeValues.intValue1, currentModeValues.floatValue2));
	}

	private IEnumerator CrazyTofuRoutine()
	{
		yield return null;
		while (currentModeValues != null)
		{
			if (BattleController.instance != null && BattleController.instance.isBattleRunning && !BattleController.instance.waiting)
			{
				BattleCharacter playerCharacter = BattleController.instance.playerCharacter;
				BattleCharacter enemyCharacter = BattleController.instance.enemyCharacter;
				BattleObjectManager.instance.SpawnTofuAt(GetCenterPosition(playerCharacter, BattleController.instance.playerBattleCamera), true, 1);
				BattleObjectManager.instance.SpawnTofuAt(GetCenterPosition(enemyCharacter, BattleController.instance.enemyBattleCamera), false, -1);
			}
			yield return new WaitForSeconds(currentModeValues.timer);
		}
	}

	private void StartWaffles()
	{
		playerActionMeter = BattleController.instance.playerActionMeter;
		enemyActionMeter = BattleController.instance.enemyActionMeter;
		enemyActionMeter.AbilityUsed += HandleEnemyAbilityUsed;
		playerActionMeter.AbilityUsed += HandlePlayerAbilityUsed;
		StartCoroutine("PlayerWaffles");
		StartCoroutine("EnemyWaffles");
	}

	private IEnumerator PlayerWaffles()
	{
		yield return null;
		while (currentModeValues != null)
		{
			if (BattleController.instance != null && BattleController.instance.isBattleRunning)
			{
				ActionMeter meter = BattleController.instance.playerActionMeter;
				if (playerWaffle == null && !HasEffect<Immunity>(meter))
				{
					playerWaffle = new AbilityBlocker(meter, -1f);
					StatusEffectManager.instance.AddActionMeterStatusEffect(meter, playerWaffle);
				}
			}
			yield return new WaitForSeconds(1f);
		}
	}

	private IEnumerator EnemyWaffles()
	{
		yield return null;
		while (currentModeValues != null)
		{
			if (BattleController.instance != null && BattleController.instance.isBattleRunning)
			{
				ActionMeter meter = BattleController.instance.enemyActionMeter;
				if (enemyWaffle == null && !HasEffect<Immunity>(meter))
				{
					enemyWaffle = new AbilityBlocker(meter, -1f);
					StatusEffectManager.instance.AddActionMeterStatusEffect(meter, enemyWaffle);
				}
			}
			yield return new WaitForSeconds(1f);
		}
	}

	// Port-only helper for the inlined "any status effect is T" loops; a null meter counts as none.
	private static bool HasEffect<T>(ActionMeter meter) where T : StatusEffect
	{
		if (meter == null)
		{
			return false;
		}
		for (int i = 0; i < meter.statusEffects.Count; i++)
		{
			if (meter.statusEffects[i] is T)
			{
				return true;
			}
		}
		return false;
	}

	public Vector3 GetCenterPosition(BattleCharacter battleCharacter, BattleCamera casterCamera)
	{
		Vector3 screen = casterCamera.camera.WorldToScreenPoint(battleCharacter.center.position);
		return BattleController.instance.guiCamera.ScreenToWorldPoint(screen);
	}

	private void StartDanceParty()
	{
		StartCoroutine("DanceParty");
	}

	private IEnumerator DanceParty()
	{
		yield return new WaitForEndOfFrame();
		if (currentModeValues == null)
		{
			yield break;
		}
		playerActionMeter.StatusEffectAdded += HandlePlayerStatusEffectAdded_DanceParty;
		enemyActionMeter.StatusEffectAdded += HandleEnemyStatusEffectAdded_DanceParty;
		while (true)
		{
			if (battleController.isBattleRunning && !battleController.waiting)
			{
				// Original checks the opposite meter for Immunity before applying each side's dance effect.
				if (playerDanceEffect == null && !BlocksDance(playerActionMeter) && !HasEffect<Immunity>(enemyActionMeter))
				{
					playerDanceEffect = new ActionMeterSpeedModifier(playerActionMeter, currentModeValues.intValue1, -1f);
					playerDanceEffect.Removed += HandlePlayerDanceEffectRemoved;
					StatusEffectManager.instance.AddActionMeterStatusEffect(playerActionMeter, playerDanceEffect);
				}
				if (enemyDanceEffect == null && !BlocksDance(enemyActionMeter) && !HasEffect<Immunity>(playerActionMeter))
				{
					enemyDanceEffect = new ActionMeterSpeedModifier(enemyActionMeter, currentModeValues.intValue1, -1f);
					enemyDanceEffect.Removed += HandleEnemyDanceEffectRemoved;
					StatusEffectManager.instance.AddActionMeterStatusEffect(enemyActionMeter, enemyDanceEffect);
				}
			}
			yield return null;
		}
	}

	// A slowing speed modifier or a HealBuffBlocker on the meter holds the dance effect back.
	private static bool BlocksDance(ActionMeter meter)
	{
		for (int i = 0; i < meter.statusEffects.Count; i++)
		{
			StatusEffect effect = meter.statusEffects[i];
			if ((effect is ActionMeterSpeedModifier && effect.type == StatusEffectType.Debuff) || effect is HealBuffBlocker)
			{
				return true;
			}
		}
		return false;
	}

	private void HandlePlayerStatusEffectAdded_DanceParty(StatusEffect effect)
	{
		if (playerDanceEffect != effect && effect is ActionMeterSpeedModifier && effect.type == StatusEffectType.Buff)
		{
			effect.Remove();
		}
	}

	private void HandleEnemyStatusEffectAdded_DanceParty(StatusEffect effect)
	{
		if (enemyDanceEffect != effect && effect is ActionMeterSpeedModifier && effect.type == StatusEffectType.Buff)
		{
			effect.Remove();
		}
	}

	private void HandlePlayerDanceEffectRemoved(StatusEffect effect)
	{
		effect.Removed -= HandlePlayerDanceEffectRemoved;
		playerDanceEffect = null;
	}

	private void HandleEnemyDanceEffectRemoved(StatusEffect effect)
	{
		effect.Removed -= HandleEnemyDanceEffectRemoved;
		enemyDanceEffect = null;
	}

	private void StartSkillChill()
	{
		playerActionMeter.AbilityUsed += HandleAbilityUsedSkillChill;
		enemyActionMeter.AbilityUsed += HandleAbilityUsedSkillChill;
	}

	private void HandleAbilityUsedSkillChill(ActionMeter meter, Character character, AbilityData ability)
	{
		if (HasEffect<Immunity>(meter))
		{
			return;
		}
		StatusEffectManager.instance.AddCharacterStatusEffect(character, new CharacterAbilityBlocker(character, meter, ability, skillChillCooldownTime));
	}

	private void StartFigFlipper()
	{
		playerActionMeter = BattleController.instance.playerActionMeter;
		enemyActionMeter = BattleController.instance.enemyActionMeter;
		enemyActionMeter.AbilityUsed += HandleEnemyAbilityUsed;
		playerActionMeter.AbilityUsed += HandlePlayerAbilityUsed;
		StartCoroutine("FigFlipper");
	}

	private IEnumerator FigFlipper()
	{
		yield return new WaitForEndOfFrame();
		while (currentModeValues != null)
		{
			if (BattleController.instance != null && BattleController.instance.isBattleRunning)
			{
				BattleController.instance.playerPortraits.isEnabled = false;
				BattleController.instance.enemyPortraits.isEnabled = false;
				if (playerSwapDirty && !BattleController.instance.waiting && !playerActionMeter.isCasting)
				{
					playerSwapDirty = false;
					Character character = GetPlayerSwapCharacter();
					if (character != null)
					{
						BattleController.instance.playerPortraits.SelectCharacter(character, false);
					}
				}
				if (enemySwapDirty && !BattleController.instance.waiting && !enemyActionMeter.isCasting)
				{
					enemySwapDirty = false;
					Character character2 = GetEnemySwapCharacter();
					if (character2 != null)
					{
						BattleController.instance.enemyPortraits.SelectCharacter(character2, false);
					}
				}
			}
			yield return null;
		}
	}

	protected Character GetPlayerSwapCharacter()
	{
		return GetSwapCharacter(BattleController.instance.playerParty, BattleController.instance.playerCharacter);
	}

	protected Character GetEnemySwapCharacter()
	{
		return GetSwapCharacter(BattleController.instance.enemyParty, BattleController.instance.enemyCharacter);
	}

	// Port-only: shared body of the two original swap pickers (random living fig other than the active one).
	private static Character GetSwapCharacter(List<Character> party, BattleCharacter active)
	{
		if (party.Count < 2)
		{
			return null;
		}
		List<Character> list = new List<Character>();
		for (int i = 0; i < party.Count; i++)
		{
			if (party[i] != active.character && !party[i].isDead && !party[i].isKnockedOut)
			{
				list.Add(party[i]);
			}
		}
		if (list.Count > 0)
		{
			return list[Random.Range(0, list.Count)];
		}
		return null;
	}

	private void StartKeepItClassy()
	{
		BattleController.instance.BattleStarted += HandleBattleStarted;
	}

	private void HandleBattleStarted()
	{
		BattleController.instance.BattleStarted -= HandleBattleStarted;
		playerActionMeter.CharacterChanged += HandleCharacterChanged_KeepItClassy;
		enemyActionMeter.CharacterChanged += HandleCharacterChanged_KeepItClassy;
		HandleCharacterChanged_KeepItClassy();
		BattleController.instance.BattleEnded += HandleBattleEnded;
		StartCoroutine("UpdateKeepItClassy");
	}

	private void HandleBattleEnded()
	{
		BattleController.instance.BattleEnded -= HandleBattleEnded;
		StopCoroutine("UpdateKeepItClassy");
		playerActionMeter.CharacterChanged -= HandleCharacterChanged_KeepItClassy;
		enemyActionMeter.CharacterChanged -= HandleCharacterChanged_KeepItClassy;
		BattleController.instance.playerPortraits.Enabled -= HandlePlayerPortraitsEnabled;
		BattleController.instance.enemyPortraits.Enabled -= HandleEnemyPortraitsEnabled;
		BattleController.instance.playerPortraitSwitcherTimer.gameObject.SetActive(false);
		BattleController.instance.enemyPortraitSwitcherTimer.gameObject.SetActive(false);
	}

	private IEnumerator UpdateKeepItClassy()
	{
		while (true)
		{
			if (!BattleController.instance.waiting && keepItClassyBuffTimer > 0f)
			{
				keepItClassyBuffTimer -= Time.deltaTime;
				if (keepItClassyBuffTimer <= 0f)
				{
					HandleCharacterChanged_KeepItClassy();
				}
			}
			if (keepItClassySwitchTimer > 0f && (updateSwitchTimerWhenWaiting || !BattleController.instance.waiting))
			{
				keepItClassySwitchTimer -= Time.deltaTime;
				if (keepItClassySwitchTimer <= 0f)
				{
					DisableSwitchTimer();
				}
				else
				{
					string text = Mathf.CeilToInt(keepItClassySwitchTimer).ToString();
					BattleController.instance.playerPortraitSwitcherTimer.text = text;
					BattleController.instance.enemyPortraitSwitcherTimer.text = text;
				}
			}
			yield return null;
		}
	}

	// Port-only helper: the original inlines this block in UpdateKeepItClassy and HandleCharacterChanged_KeepItClassy.
	private void DisableSwitchTimer()
	{
		BattleController.instance.playerPortraitSwitcherTimer.gameObject.SetActive(false);
		BattleController.instance.enemyPortraitSwitcherTimer.gameObject.SetActive(false);
		BattleController.instance.playerPortraits.Enabled -= HandlePlayerPortraitsEnabled;
		BattleController.instance.enemyPortraits.Enabled -= HandleEnemyPortraitsEnabled;
		if (!BattleController.instance.waiting)
		{
			BattleController.instance.playerPortraits.isEnabled = true;
			BattleController.instance.enemyPortraits.isEnabled = true;
		}
	}

	private void HandleCharacterChanged_KeepItClassy()
	{
		if (keepItClassyBuff != null)
		{
			keepItClassyBuff.Removed -= HandleKeepItClassyBuffRemoved;
			keepItClassyBuff.Remove();
			keepItClassyBuff = null;
		}
		if (keepItClassySwitchTimer > 0f)
		{
			keepItClassySwitchTimer = 0f;
			DisableSwitchTimer();
		}
		Character playerChar = playerActionMeter.character.character;
		Character enemyChar = enemyActionMeter.character.character;
		Character stronger = GetStrongerCharacter(playerChar, enemyChar);
		if (stronger == null)
		{
			return;
		}
		ActionMeter meter = (stronger == playerChar) ? playerActionMeter : enemyActionMeter;
		keepItClassyBuff = new CharacterStatBuff(stronger, meter, CharacterStatType.Attack, 0, currentModeValues.floatValue1);
		keepItClassyBuff.Removed += HandleKeepItClassyBuffRemoved;
		StatusEffectManager.instance.AddCharacterStatusEffect(stronger, keepItClassyBuff);
		keepItClassySwitchTimer = currentModeValues.floatValue2;
		BattleController.instance.playerPortraitSwitcherTimer.text = keepItClassySwitchTimer.ToString();
		BattleController.instance.enemyPortraitSwitcherTimer.text = keepItClassySwitchTimer.ToString();
		BattleController.instance.playerPortraitSwitcherTimer.gameObject.SetActive(true);
		BattleController.instance.enemyPortraitSwitcherTimer.gameObject.SetActive(true);
		BattleController.instance.playerPortraits.Enabled += HandlePlayerPortraitsEnabled;
		BattleController.instance.enemyPortraits.Enabled += HandleEnemyPortraitsEnabled;
		HandlePlayerPortraitsEnabled();
		HandleEnemyPortraitsEnabled();
	}

	private void HandlePlayerPortraitsEnabled()
	{
		BattleController.instance.playerPortraits.isEnabled = false;
	}

	private void HandleEnemyPortraitsEnabled()
	{
		BattleController.instance.enemyPortraits.isEnabled = false;
	}

	private void HandleKeepItClassyBuffRemoved(StatusEffect obj)
	{
		obj.Removed -= HandleKeepItClassyBuffRemoved;
		keepItClassyBuffTimer = reapplyDelay;
	}

	private Character GetStrongerCharacter(Character character1, Character character2)
	{
		CharacterClass strength1 = AbilityScript.classStrengths[character1.characterClass];
		CharacterClass strength2 = AbilityScript.classStrengths[character2.characterClass];
		if (strength1 == character2.characterClass)
		{
			return character1;
		}
		if (strength2 == character1.characterClass)
		{
			return character2;
		}
		return null;
	}

	private void StartBossFight()
	{
		StartCoroutine("BossFightRoutine");
	}

	private IEnumerator BossFightRoutine()
	{
		yield return null;
		while (currentModeValues != null)
		{
			if (BattleController.instance != null && BattleController.instance.isBattleRunning)
			{
				BattleCharacter enemyCharacter = BattleController.instance.enemyCharacter;
				BattleObjectManager.instance.SpawnTofuAt(GetCenterPosition(enemyCharacter, BattleController.instance.enemyBattleCamera), false);
			}
			yield return new WaitForSeconds(currentModeValues.floatValue1);
		}
	}

	private void StartHotPotato()
	{
		StartCoroutine("HotPotatoRoutine");
	}

	private IEnumerator HotPotatoRoutine()
	{
		yield return null;
		while (currentModeValues != null)
		{
			BattleController bc = BattleController.instance;
			if (bc != null && bc.isBattleRunning && GUICamera.instance != null)
			{
				if (hotPotato != null)
				{
					BlinkPotato();
				}
				if (!bc.waiting)
				{
					UpdatePotato(bc);
				}
			}
			yield return null;
		}
	}

	private void BlinkPotato()
	{
		blinkSpeed = startSpeed + totalSpeedIncrease * (timeElapsed / maxTimeElapsed);
		blinkTimer += Time.deltaTime * blinkSpeed;
		tk2dSprite sprite = hotPotato.GetComponent<tk2dSprite>();
		if (sprite.color == Color.red && blinkTimer > 0.16f)
		{
			sprite.color = Color.white;
		}
		if (blinkTimer >= 1f)
		{
			blinkTimer = 0f;
			if (sprite.color == Color.white)
			{
				sprite.color = Color.red;
			}
		}
	}

	private void UpdatePotato(BattleController bc)
	{
		if (hotPotato == null)
		{
			hotPotato = Object.Instantiate(Resources.Load("Prefabs/GUI/HotPotato") as GameObject);
			hotPotato.transform.parent = GUICamera.instance.anchorMiddleCenter.transform;
			hotPotato.transform.localScale = Vector3.zero;
			hotPotato.transform.localRotation = Quaternion.identity;
			hotPotato.transform.localPosition = Vector3.zero;
			potatoMoving = true;
			hotPotato.transform.DOScale(new Vector3(2f, 2f, 2f), 0.15f).SetEase(Ease.InOutSine).OnComplete(SendPotatoToRandomMeter);
		}
		if (potatoMoving)
		{
			return;
		}
		currentPotatoTimer -= Time.deltaTime;
		timeElapsed += Time.deltaTime;
		if (currentPotatoTimer <= 0f)
		{
			if (hotPotato.transform.parent == bc.playerActionMeter.barEnd)
			{
				ExplodePotato(bc.playerActionMeter);
				Character character = bc.playerCharacter.character;
				character.DoDamage(new DamageResult(character.hitPoints, ImpactType.Normal, true));
			}
			if (hotPotato != null && hotPotato.transform.parent == bc.enemyActionMeter.barEnd)
			{
				ExplodePotato(bc.enemyActionMeter);
				if (bc.enemyCharacter != null && bc.enemyCharacter.character != null)
				{
					Character character2 = bc.enemyCharacter.character;
					character2.DoDamage(new DamageResult(character2.hitPoints, ImpactType.Normal, true));
				}
			}
		}
		if (bc.playerActionMeter.progress >= 1f && hotPotato != null && hotPotato.transform.parent == bc.playerActionMeter.barEnd)
		{
			PassPotato(bc.enemyActionMeter, new Vector3(1.25f, 1.25f, 1.25f));
		}
		if (bc.enemyActionMeter.progress >= 1f && hotPotato != null && hotPotato.transform.parent == bc.enemyActionMeter.barEnd)
		{
			PassPotato(bc.playerActionMeter, Vector3.one);
		}
	}

	private void PassPotato(ActionMeter toMeter, Vector3 scale)
	{
		potatoMoving = true;
		hotPotato.GetComponent<tk2dSprite>().color = Color.white;
		hotPotato.transform.parent = toMeter.barEnd;
		hotPotato.transform.localScale = scale;
		hotPotato.transform.DOLocalMove(Vector3.zero, 0.4f, false).SetEase(Ease.OutSine).OnComplete(delegate
		{
			potatoMoving = false;
		});
	}

	private void ExplodePotato(ActionMeter meter)
	{
		currentPotatoTimer = Random.Range(currentModeValues.floatValue1, currentModeValues.floatValue2);
		maxTimeElapsed = currentPotatoTimer;
		timeElapsed = 0f;
		Object.Destroy(hotPotato);
		hotPotato = null; // Port-only: Unity's destroyed-object null check only turns true at end of frame.
		GameObject explosion = Object.Instantiate(Resources.Load("Prefabs/GUI/HotPotatoExplosion") as GameObject);
		explosion.transform.parent = meter.barEnd;
		explosion.transform.localScale = new Vector3(50f, 50f, 50f);
		explosion.transform.localEulerAngles = new Vector3(-90f, 0f, 0f);
		explosion.transform.localPosition = Vector3.zero;
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_boom", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
	}

	private void SendPotatoToRandomMeter()
	{
		Transform potato = hotPotato.transform;
		ActionMeter meter = (Random.Range(0f, 1f) > 0.5f) ? BattleController.instance.enemyActionMeter : BattleController.instance.playerActionMeter;
		potato.parent = meter.barEnd;
		hotPotato.transform.DOLocalMove(Vector3.zero, 0.66f, false).SetDelay(0.7f).SetEase(Ease.OutSine).OnComplete(delegate
		{
			potatoMoving = false;
		});
		Vector3 scale = (hotPotato.transform.parent == BattleController.instance.enemyActionMeter.barEnd) ? new Vector3(-1.25f, 1.25f, 1.25f) : Vector3.one;
		hotPotato.transform.DOScale(scale, 0.3f);
	}

	private void HandlePlayerAbilityUsed(ActionMeter actionMeter, Character arg2, AbilityData arg3)
	{
		if (modeType == ChallengeModeType.Waffles)
		{
			if (playerWaffle != null)
			{
				playerWaffle.Remove();
			}
			if (BattleController.instance != null && !BattleController.instance.isBattleRunning)
			{
				return;
			}
			if (!HasEffect<Immunity>(playerActionMeter))
			{
				playerWaffle = new AbilityBlocker(actionMeter, -1f);
				StatusEffectManager.instance.AddActionMeterStatusEffect(actionMeter, playerWaffle);
			}
		}
		if (modeType == ChallengeModeType.FigFlipper)
		{
			playerSwapDirty = true;
		}
	}

	private void HandleEnemyAbilityUsed(ActionMeter actionMeter, Character arg2, AbilityData arg3)
	{
		if (modeType == ChallengeModeType.Waffles)
		{
			if (enemyWaffle != null)
			{
				enemyWaffle.Remove();
			}
			if (BattleController.instance != null && !BattleController.instance.isBattleRunning)
			{
				return;
			}
			if (!HasEffect<Immunity>(enemyActionMeter))
			{
				enemyWaffle = new AbilityBlocker(actionMeter, -1f);
				StatusEffectManager.instance.AddActionMeterStatusEffect(actionMeter, enemyWaffle);
			}
		}
		if (modeType == ChallengeModeType.FigFlipper)
		{
			enemySwapDirty = true;
		}
	}

	// Port-only: unhooks every mode's handlers (the original switches on modeType; removing an absent delegate is a no-op).
	private void CleanUpModes()
	{
		if (playerActionMeter != null)
		{
			playerActionMeter.AbilityUsed -= HandleAbilityUsedSkillChill;
			playerActionMeter.AbilityUsed -= HandlePlayerAbilityUsed;
			playerActionMeter.StatusEffectAdded -= HandlePlayerStatusEffectAdded_DanceParty;
		}
		if (enemyActionMeter != null)
		{
			enemyActionMeter.AbilityUsed -= HandleAbilityUsedSkillChill;
			enemyActionMeter.AbilityUsed -= HandleEnemyAbilityUsed;
			enemyActionMeter.StatusEffectAdded -= HandleEnemyStatusEffectAdded_DanceParty;
		}
		if (playerDanceEffect != null)
		{
			playerDanceEffect.Removed -= HandlePlayerDanceEffectRemoved;
		}
		if (enemyDanceEffect != null)
		{
			enemyDanceEffect.Removed -= HandleEnemyDanceEffectRemoved;
		}
	}

	private void OnDestroy()
	{
		CleanUpModes();
		_instance = null;
	}
}
