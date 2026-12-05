using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

public class ActionMeterSpeedModifier : StatusEffect
{
	private static List<ActionMeterSpeedModifier> _instances = new List<ActionMeterSpeedModifier>();

	private ActionMeter _actionMeter;

	private int bonus;

	private float modifier;

	private float timeRemaining;

	private ActionMeterArrows barArrows;

	private ParticleSystem barParticles;

	public bool isBonus { get; private set; }

	public bool isDestroyed { get; private set; }

	public override StatusEffectType type
	{
		get
		{
			return (bonus < 1) ? StatusEffectType.Debuff : StatusEffectType.Buff;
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

	public ActionMeterSpeedModifier(ActionMeter meter, int bonus, float duration)
	{
		isBonus = true;
		_actionMeter = meter;
		this.bonus = bonus;
		timeRemaining = duration;
	}

	public ActionMeterSpeedModifier(ActionMeter meter, float modifier, float duration)
	{
		_actionMeter = meter;
		this.modifier = modifier;
		timeRemaining = duration;
		isBonus = false;
	}

	protected override void InitEffect()
	{
		_instances.Add(this);
		if (!isBonus)
		{
			_actionMeter.fillSpeedModifier += modifier;
		}
		else
		{
			_actionMeter.fillSpeedBonus += bonus;
		}
		if ((!isBonus) ? (modifier > 0f) : (bonus > 0))
		{
			_actionMeter.fillSprite.slicedSprite.SetSprite("TTG_battlebar_fill_white");
			_actionMeter.backSprite.SetSprite("TTG_battlebar_bar_dance");
			Transform transform = ObjectPool.GetObjectFromResource("Prefabs/GUI/Battle/BarSpeedUpArrow", Vector3.zero, true).transform;
			transform.localPosition = _actionMeter.transform.position + ((!(_actionMeter.tag == "Enemy")) ? new Vector3(60f, 125f, -140f) : new Vector3(-60f, -75f, -140f));
			barArrows = ObjectPool.GetObjectFromResource<ActionMeterArrows>("Prefabs/GUI/Battle/ActionMeterArrows", Vector3.zero, true);
			barArrows.transform.parent = _actionMeter.transform;
			barArrows.transform.localPosition = Vector3.zero;
			barArrows.transform.localScale = Vector3.one;
			barArrows.speedDownArrows.SetActive(false);
			barArrows.speedUpArrows.SetActive(true);
			UpdateBarArrows();
			barParticles = ObjectPool.GetObjectFromResource<ParticleSystem>("Prefabs/FX/DanceBar_Music_ParticleSystem", Vector3.zero, true);
			barParticles.transform.parent = _actionMeter.transform;
			barParticles.transform.localScale = Vector3.one;
			if (!GFAudioManager.instance.IsPlaying("danceloop"))
			{
				GFAudioManager.instance.Pause("battleTheme");
				GFAudioManager.instance.PlayClipFromResources("Audio/Music/music_danceloop", GFAudioManager.MUSIC_GROUP, "danceloop", 1f, 0f, true, false);
			}
			if (_actionMeter == BattleController.instance.playerActionMeter)
			{
				AchievementsDatabase.UnlockAchievementId("TTG_IJUSTGOTTADANCE", 1, 0f);
			}
		}
		else
		{
			_actionMeter.fillSprite.slicedSprite.SetSprite("TTG_battlebar_fill_pink");
			_actionMeter.backSprite.SetSprite("TTG_battlebar_bar_curse");
			Transform transform2 = ObjectPool.GetObjectFromResource("Prefabs/GUI/Battle/BarSpeedDownArrow", Vector3.zero, true).transform;
			transform2.localPosition = _actionMeter.transform.position + ((!(_actionMeter.tag == "Enemy")) ? new Vector3(60f, 75f, -140f) : new Vector3(-60f, -125f, -140f));
			barArrows = ObjectPool.GetObjectFromResource<ActionMeterArrows>("Prefabs/GUI/Battle/ActionMeterArrows", Vector3.zero, true);
			barArrows.transform.parent = _actionMeter.transform;
			barArrows.transform.localPosition = Vector3.zero;
			barArrows.transform.localScale = Vector3.one;
			barArrows.speedDownArrows.SetActive(true);
			barArrows.speedUpArrows.SetActive(false);
			UpdateBarArrows();
			barParticles = ObjectPool.GetObjectFromResource<ParticleSystem>("Prefabs/FX/CurseBar_Skulls_ParticleSystem", Vector3.zero, true);
			barParticles.transform.parent = _actionMeter.transform;
			barParticles.transform.localScale = Vector3.one;
		}
		_actionMeter.CharacterChanged += HandleCharacterChanged;
		HandleCharacterChanged();
		BattleController.instance.BattleEnded += HandleOnBattleEnded;
	}

	private void HandleCharacterChanged()
	{
		if ((!isBonus) ? (modifier > 0f) : (bonus > 0))
		{
			DOTween.To(() => _actionMeter.character.dancingWeight, delegate(float x)
			{
				_actionMeter.character.dancingWeight = x;
			}, 1f, 0.25f);
		}
		else
		{
			_actionMeter.character.SetFloatParameter("idleSpeed", 0.5f);
		}
		if (barParticles != null)
		{
			ParticleSystem.ShapeModule shape = barParticles.shape;
			shape.box = new Vector3(_actionMeter.backSprite.dimensions.x, 1f, 1f);
			Vector3 localPosition = _actionMeter.backSprite.transform.localPosition;
			barParticles.transform.localPosition = new Vector3(localPosition.x + _actionMeter.backSprite.dimensions.x * 0.5f, 0f, -20f);
		}
	}

	private void HandleOnBattleEnded()
	{
		Remove();
	}

	private void UpdateBarArrows()
	{
		if (barArrows != null)
		{
			Vector3 localPosition = barArrows.leftMask.localPosition;
			localPosition.x = _actionMeter.fillSprite.transform.localPosition.x;
			barArrows.leftMask.localPosition = localPosition;
			localPosition = barArrows.rightMask.localPosition;
			localPosition.x = _actionMeter.fillSprite.width;
			barArrows.rightMask.localPosition = localPosition;
		}
	}

	protected override void UpdateEffect()
	{
		if (!BattleController.instance.waiting && timeRemaining > 0f)
		{
			timeRemaining -= Time.deltaTime;
			if (timeRemaining <= 0f)
			{
				Remove();
			}
		}
		UpdateBarArrows();
	}

	protected override void ResetEffect()
	{
	}

	protected override void RemoveEffect()
	{
		if (!isBonus)
		{
			_actionMeter.fillSpeedModifier -= modifier;
		}
		else
		{
			_actionMeter.fillSpeedBonus -= bonus;
		}
		_actionMeter.fillSprite.slicedSprite.SetSprite((_actionMeter.color == ActionMeterColor.Green) ? "TTG_battlebar_fill_green" : "TTG_battlebar_fill_red");
		_actionMeter.backSprite.SetSprite("TTG_battlebar_bar");
		if (_instances.Count == 1)
		{
			GFAudioManager.instance.StopById("danceloop");
			GFAudioManager.instance.UnPause("battleTheme");
		}
		_actionMeter.CharacterChanged -= HandleCharacterChanged;
		BattleController.instance.BattleEnded -= HandleOnBattleEnded;
		if (bonus < 1)
		{
			_actionMeter.character.SetFloatParameter("idleSpeed", 1f);
		}
		else if (!BattleController.instance.battleEnded)
		{
			DOTween.To(() => _actionMeter.character.dancingWeight, delegate(float x)
			{
				_actionMeter.character.dancingWeight = x;
			}, 0f, 0.25f);
		}
		else
		{
			_actionMeter.character.dancingWeight = 0f;
		}
		if (barArrows != null)
		{
			ObjectPool.PoolObject(barArrows.gameObject);
		}
		if (barParticles != null)
		{
			ObjectPool.PoolObject(barParticles.gameObject);
		}
		_instances.Remove(this);
	}

	protected override void CleanUp()
	{
	}
}
