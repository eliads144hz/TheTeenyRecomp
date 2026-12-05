using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class HealBuffBlocker : StatusEffect
{
	private ActionMeter targetMeter;

	private float duration;

	private BattleController battleController;

	private Character target;

	private Transform barCleanse;

	private Transform particle;

	private float deathCounter;

	private List<StatusEffect> statusEffectsToRemove = new List<StatusEffect>();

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

	public HealBuffBlocker(ActionMeter targetMeter, float duration)
	{
		this.duration = duration;
		this.targetMeter = targetMeter;
	}

	private void HandleWaitingEnded()
	{
		if (statusEffectsToRemove.Count >= 1)
		{
			while (statusEffectsToRemove.Count >= 1)
			{
				statusEffectsToRemove.Pop().Remove();
			}
			BattleDisplayManager.instance.ShowMessage(Language.Get("BLOCKED", "ABILS,CHIPS,ACHVS,LDBS"), targetMeter.character, false);
		}
	}

	private void HandleCharacterChanged()
	{
		if (target != null)
		{
			target.StatusEffectAdded -= HandleStatusEffectAdded;
			target.IncomingHeal -= HandleIncomingHeal;
		}
		target = ((!(targetMeter.character == null)) ? targetMeter.character.character : null);
		if (target != null)
		{
			target.StatusEffectAdded += HandleStatusEffectAdded;
			target.IncomingHeal += HandleIncomingHeal;
		}
	}

	private void HandleStatusEffectAdded(StatusEffect effect)
	{
		if (effect.type == StatusEffectType.Buff)
		{
			if (battleController.waiting)
			{
				statusEffectsToRemove.Add(effect);
				return;
			}
			effect.Remove();
			BattleDisplayManager.instance.ShowMessage(Language.Get("BLOCKED", "ABILS,CHIPS,ACHVS,LDBS"), targetMeter.character, false);
		}
	}

	private void HandleIncomingHeal(HealResult healResult)
	{
		healResult.amount = 0;
		healResult.adjustedAmount = 0;
		healResult.display = false;
		BattleDisplayManager.instance.ShowMessage(Language.Get("BLOCKED", "ABILS,CHIPS,ACHVS,LDBS"), targetMeter.character, false);
	}

	protected override void InitEffect()
	{
		battleController = BattleController.instance;
		battleController.WaitingEnded += HandleWaitingEnded;
		targetMeter.StatusEffectAdded += HandleStatusEffectAdded;
		targetMeter.CharacterChanged += HandleCharacterChanged;
		HandleCharacterChanged();
		barCleanse = ObjectPool.GetObjectFromResource("Prefabs/FX/HealAndBufBlocker_Bar_FX", Vector3.zero, false).transform;
		barCleanse.parent = targetMeter.transform;
		barCleanse.localScale = Vector3.one;
		barCleanse.localPosition = targetMeter.backSprite.transform.localPosition + new Vector3(targetMeter.backSprite.dimensions.x * 0.5f, 0f, 0f);
		barCleanse.gameObject.SetActive(true);
		particle = ObjectPool.GetObjectFromResource("Prefabs/FX/HQ_noBuff_Particle", Vector3.zero, true).transform;
		particle.localScale = targetMeter.character.transform.localScale;
		deathCounter = duration;
	}

	protected override void UpdateEffect()
	{
		if (target != null && !battleController.waiting && !(deathCounter <= 0f))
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
		targetMeter.StatusEffectAdded -= HandleStatusEffectAdded;
		targetMeter.CharacterChanged -= HandleCharacterChanged;
		if (target != null)
		{
			target.StatusEffectAdded -= HandleStatusEffectAdded;
			target.IncomingHeal -= HandleIncomingHeal;
		}
		Animator animator = barCleanse.GetComponentInChildren<Animator>();
		AnimatorEventListener animatorEventListener = barCleanse.GetComponentInChildren<AnimatorEventListener>();
		Action<AnimationEvent> completeDelegate = null;
		completeDelegate = delegate(AnimationEvent obj)
		{
			if (obj.stringParameter.Equals("loopComplete"))
			{
				animator.Play("outro");
			}
			else if (obj.stringParameter.Equals("outroComplete"))
			{
				animatorEventListener.EventTriggered -= completeDelegate;
				ObjectPool.PoolObject(barCleanse.gameObject);
			}
		};
		animatorEventListener.EventTriggered += completeDelegate;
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
