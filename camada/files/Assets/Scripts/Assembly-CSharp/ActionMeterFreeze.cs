using DG.Tweening;
using System.Collections;
using System.Diagnostics;
using UnityEngine;

public class ActionMeterFreeze : StatusEffect
{
	private ActionMeter targetMeter;

	private float amount;

	private BattleController battleController;

	private FreezeBar freezeBar;

	private SnowFlakeParticles freezeParticle;

	private SnowFlakeParticles freezeExplosion;

	private Coroutine freezeRoutine;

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
			return false;
		}
	}

	public override bool isZoomedOut
	{
		get
		{
			return false;
		}
	}

	public ActionMeterFreeze(ActionMeter targetMeter, float amount)
	{
		this.amount = amount;
		this.targetMeter = targetMeter;
	}

	[DebuggerHidden]
	private IEnumerator PlayFreezeSequence()
	{
		freezeBar = ObjectPool.GetObjectFromResource<FreezeBar>("Prefabs/GUI/Battle/FreezeBar", Vector3.zero, true);
		freezeBar.transform.parent = targetMeter.transform;
		freezeBar.transform.localPosition = new Vector3(0f, 0f, -15f);
		freezeBar.transform.localScale = Vector3.one;
		freezeBar.SetWidth(targetMeter.fillSprite.width);
		freezeBar.alpha = 0f;
		freezeParticle = ObjectPool.GetObjectFromResource<SnowFlakeParticles>("Prefabs/FX/Battle/freezeBar_particleEffect", Vector3.zero, true);
		freezeParticle.transform.parent = targetMeter.transform;
		Vector3 newPosition = freezeParticle.transform.localPosition;
		newPosition = new Vector3(targetMeter.fillSprite.transform.localPosition.x + targetMeter.maxWidth * 0.5f, 0f, -20f);
		freezeParticle.transform.localPosition = newPosition;
		freezeParticle.transform.localScale = Vector3.one;
		float boxWidth = targetMeter.maxWidth;
		ParticleSystem.ShapeModule newShape = freezeParticle.snowFlakePS.shape;
		Vector3 newBox = new Vector3(boxWidth, 1f, 1f);
		newShape.box = newBox;
		newShape = freezeParticle.snowFogPS.shape;
		newBox = new Vector3(boxWidth, 1f, 1f);
		newShape.box = newBox;
		newShape = freezeParticle.snowSparklePS.shape;
		newBox = new Vector3(boxWidth, 1f, 1f);
		newShape.box = newBox;
		freezeParticle.gameObject.SetActive(false);
		freezeParticle.gameObject.SetActive(true);
		Tweener tween = DOTween.To(() => freezeBar.alpha, delegate(float x)
		{
			freezeBar.alpha = x;
		}, 1f, 1f).SetEase(Ease.Linear);
		DOTween.To(() => targetMeter.backSprite.color, delegate(Color x)
		{
			targetMeter.backSprite.color = x;
		}, new Color(0f, 0.69803923f, 1f, 1f), 0.25f);
		yield return tween.WaitForCompletion();
		targetMeter.progress = targetMeter.progress - targetMeter.progress;
		if (targetMeter.character != null && targetMeter.character.character != null)
		{
			targetMeter.character.character.DoInterrupt(new InterruptResult(true, false));
		}
		targetMeter.Resumed += ActionMeterResumed;
		yield return new WaitForSeconds(amount);
		tween = freezeBar.transform.DOLocalMoveY(2.5f, 0.05f).SetRelative().SetLoops(10, LoopType.Yoyo)
			.SetEase(Ease.Linear);
		yield return tween.WaitForCompletion();
		freezeExplosion = ObjectPool.GetObjectFromResource<SnowFlakeParticles>("Prefabs/FX/Battle/freezeBar_particleExplosion", Vector3.zero, true);
		freezeExplosion.transform.parent = targetMeter.transform;
		freezeExplosion.transform.localPosition = freezeParticle.transform.localPosition;
		freezeExplosion.transform.localScale = Vector3.one;
		newShape = freezeExplosion.snowFlakePS.shape;
		newBox = new Vector3(boxWidth, 1f, 1f);
		newShape.box = newBox;
		newShape = freezeExplosion.snowFogPS.shape;
		newBox = new Vector3(boxWidth, 1f, 1f);
		newShape.box = newBox;
		newShape = freezeExplosion.snowSparklePS.shape;
		newBox = new Vector3(boxWidth, 1f, 1f);
		newShape.box = newBox;
		freezeBar.gameObject.SetActive(false);
		freezeParticle.EndParticles();
		targetMeter.Resumed -= ActionMeterResumed;
		yield return new WaitForSeconds(0.1f);
		DOTween.To(() => targetMeter.backSprite.color, delegate(Color x)
		{
			targetMeter.backSprite.color = x;
		}, Color.white, 0.25f);
	}

	protected override void InitEffect()
	{
		battleController = BattleController.instance;
		freezeRoutine = battleController.StartCoroutine(PlayFreezeSequence());
	}

	private void ActionMeterResumed()
	{
		targetMeter.backSprite.color = new Color(0f, 0.69803923f, 1f, 1f);
	}

	protected override void UpdateEffect()
	{
	}

	protected override void ResetEffect()
	{
	}

	protected override void RemoveEffect()
	{
		if (freezeBar != null)
		{
			ObjectPool.PoolObject(freezeBar.gameObject);
			freezeBar = null;
		}
	}

	protected override void CleanUp()
	{
	}
}
