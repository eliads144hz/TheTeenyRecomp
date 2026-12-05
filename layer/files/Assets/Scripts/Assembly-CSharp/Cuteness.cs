using DG.Tweening;
using System.Collections;
using System.Diagnostics;
using UnityEngine;

public class Cuteness : StatusEffect
{
	private ActionMeter targetMeter;

	private float duration;

	private float stunDuration;

	private BattleController battleController;

	private Character target;

	private ActionMeter otherMeter;

	private PortraitSwitcher otherPortaits;

	private Transform kittenParticle;

	private int counterDamage;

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
			return false;
		}
	}

	public Cuteness(ActionMeter targetMeter, float duration, float stunDuration = 0f)
	{
		this.targetMeter = targetMeter;
		this.duration = duration;
		this.stunDuration = stunDuration;
	}

	private void HandleWaitingEnded()
	{
		if (counterDamage > 0)
		{
			battleController.StartCoroutine(DoCounterDamage(counterDamage));
			counterDamage = 0;
		}
	}

	private void HandleCharacterChanged()
	{
		if (target != null)
		{
			target.DamageReceived -= HandleDamageReceived;
		}
		target = ((!(targetMeter.character == null)) ? targetMeter.character.character : null);
		if (target != null)
		{
			target.DamageReceived += HandleDamageReceived;
			targetMeter.character.cuteWeight = 1f;
		}
	}

	private void HandleDamageReceived(DamageResult damageResult)
	{
		if (damageResult.isDodged || damageResult.isCounter)
		{
			return;
		}
		int num = damageResult.damage + damageResult.classBonusDamage + damageResult.luckBonusDamage;
		if (battleController.waiting)
		{
			if (num > 1)
			{
				counterDamage += num;
			}
		}
		else if (num > 0)
		{
			battleController.StartCoroutine(DoCounterDamage(num));
		}
	}

	[DebuggerHidden]
	private IEnumerator DoCounterDamage(int damage)
	{
		if (!(otherMeter.character != null) || otherMeter.character.character == null)
		{
			yield break;
		}
		battleController.ForceStartWaiting();
		Transform kittenHead = ObjectPool.GetObjectFromResource("Prefabs/FX/KittenHead_Activate", Vector3.zero, true).transform;
		Camera camera = ((!(targetMeter == battleController.playerActionMeter)) ? battleController.playerBattleCamera : battleController.enemyBattleCamera).camera;
		Vector3 screenPoint = camera.WorldToScreenPoint(otherMeter.character.center.position);
		Vector3 worldPoint = battleController.guiCamera.ScreenToWorldPoint(screenPoint);
		worldPoint.z = -200f;
		kittenHead.position = worldPoint;
		yield return new WaitForInactive(kittenHead.gameObject);
		otherMeter.character.character.DoDamage(new DamageResult(Mathf.CeilToInt((float)damage * 0.5f), ImpactType.Small, true));
		if (stunDuration > 0f)
		{
			StatusEffectManager.instance.AddActionMeterStatusEffect(otherMeter, new ActionMeterDisabler(otherMeter, otherPortaits, stunDuration));
		}
		if (otherMeter.character.character.isDead)
		{
			battleController.CheckCharacterDeath();
		}
		else
		{
			battleController.ForceEndWaiting();
		}
	}

	protected override void InitEffect()
	{
		battleController = BattleController.instance;
		battleController.WaitingEnded += HandleWaitingEnded;
		targetMeter.CharacterChanged += HandleCharacterChanged;
		HandleCharacterChanged();
		otherMeter = ((!(targetMeter == battleController.playerActionMeter)) ? battleController.playerActionMeter : battleController.enemyActionMeter);
		otherPortaits = ((!(targetMeter == battleController.playerActionMeter)) ? battleController.playerPortraits : battleController.enemyPortraits);
		kittenParticle = ObjectPool.GetObjectFromResource("Prefabs/FX/KittenHead_Particle", Vector3.zero, true).transform;
		kittenParticle.localScale = targetMeter.character.transform.localScale;
		counterDamage = 0;
		deathCounter = duration;
	}

	protected override void UpdateEffect()
	{
		if (!battleController.waiting)
		{
			deathCounter -= Time.deltaTime;
			if (deathCounter <= 0f)
			{
				Remove();
			}
		}
	}

	protected override void ResetEffect()
	{
		deathCounter = duration;
	}

	protected override void RemoveEffect()
	{
		targetMeter.CharacterChanged -= HandleCharacterChanged;
		if (targetMeter.character != null && targetMeter.character.character == target)
		{
			DOTween.To(() => targetMeter.character.cuteWeight, delegate(float x)
			{
				targetMeter.character.cuteWeight = x;
			}, 0f, 0.25f);
		}
		target.DamageReceived -= HandleDamageReceived;
		target = null;
		battleController.StartCoroutine(RemoveParticles());
		battleController.WaitingEnded -= HandleWaitingEnded;
		battleController = null;
	}

	protected override void CleanUp()
	{
	}

	[DebuggerHidden]
	private IEnumerator RemoveParticles()
	{
		ParticleSystem pSystem = kittenParticle.GetComponentInChildren<ParticleSystem>();
		pSystem.EnableEmission(false);
		DOTween.To(() => pSystem.playbackSpeed, delegate(float x)
		{
			pSystem.playbackSpeed = x;
		}, 4f, 0.5f).SetEase(Ease.Linear);
		while (pSystem.particleCount >= 1)
		{
			yield return null;
		}
		pSystem.EnableEmission(true);
		pSystem.playbackSpeed = 1f;
		ObjectPool.PoolObject(kittenParticle.gameObject);
	}
}
