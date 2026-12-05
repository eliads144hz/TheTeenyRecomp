using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class AmplifyDamage : StatusEffect
{
	private ActionMeter targetMeter;

	private float duration;

	private float damageMultiplier;

	private BattleController battleController;

	private Character target;

	private Transform particle;

	private float deathCounter;

	private List<Character> targetParty = new List<Character>();

	public override StatusEffectType type
	{
		get
		{
			return StatusEffectType.Debuff;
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

	public AmplifyDamage(ActionMeter targetMeter, float duration, float damageMultiplier)
	{
		this.targetMeter = targetMeter;
		this.duration = duration;
		this.damageMultiplier = damageMultiplier;
		if (targetMeter == BattleController.instance.playerActionMeter)
		{
			targetParty = BattleController.instance.playerParty;
		}
		if (targetMeter == BattleController.instance.enemyActionMeter)
		{
			targetParty = BattleController.instance.enemyParty;
		}
	}

	private void HandleIncomingDamage(DamageResult obj)
	{
		obj.damage = Mathf.CeilToInt((float)obj.damage * damageMultiplier);
	}

	protected override void InitEffect()
	{
		battleController = BattleController.instance;
		for (int i = 0; i < targetParty.Count; i++)
		{
			targetParty[i].IncomingDamage += HandleIncomingDamage;
		}
		particle = ObjectPool.GetObjectFromResource("Prefabs/FX/BB_defDown_Particle", Vector3.zero, true).transform;
		particle.localScale = targetMeter.character.transform.localScale;
		deathCounter = duration;
		BattleDisplayManager.instance.ShowMessage(Language.Get("VULNERABLE", "ABILS,CHIPS,ACHVS,LDBS"), targetMeter.character, false);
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
		for (int i = 0; i < targetParty.Count; i++)
		{
			targetParty[i].IncomingDamage -= HandleIncomingDamage;
		}
		battleController.StartCoroutine(RemoveParticles());
		battleController = null;
	}

	protected override void CleanUp()
	{
	}

	[DebuggerHidden]
	private IEnumerator RemoveParticles()
	{
		ParticleSystem pSystem = particle.GetComponentInChildren<ParticleSystem>();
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
		ObjectPool.PoolObject(particle.gameObject);
	}
}
