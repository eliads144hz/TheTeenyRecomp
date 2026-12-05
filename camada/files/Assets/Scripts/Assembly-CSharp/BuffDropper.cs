using System.Collections.Generic;
using UnityEngine;

public class BuffDropper : StatusEffect
{
	private static Dictionary<ActionMeter, List<BuffDropper>> activeDroppers = new Dictionary<ActionMeter, List<BuffDropper>>();

	private static List<Vector3> dropperPositions = new List<Vector3>
	{
		new Vector3(-1.18f, 0f, 0.18f),
		new Vector3(0.66f, 0f, 0.04f)
	};

	private static int maxBoxes = 2;

	private Beatbox beatbox;

	private ActionMeter targetMeter;

	private BeatBoxType beatBoxType;

	private int amount;

	private float duration;

	private float interval;

	private Character target;

	private float deathCounter;

	private float intervalCounter;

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
			return true;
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
			return true;
		}
	}

	public BuffDropper(Beatbox beatbox, ActionMeter targetMeter, BeatBoxType beatBoxType, int amount, float duration, float interval)
	{
		this.beatbox = beatbox;
		this.targetMeter = targetMeter;
		this.beatBoxType = beatBoxType;
		this.amount = amount;
		this.duration = duration;
		this.interval = interval;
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
		}
	}

	private void HandleDamageReceived(DamageResult result)
	{
		if (result.abilityData != null && result.abilityData.type == AbilityType.Attack && result.abilityData.targetCount == TargetCount.All)
		{
			Remove();
		}
	}

	protected override void InitEffect()
	{
		deathCounter = duration;
		intervalCounter = interval;
		Vector3 localPosition;
		if (activeDroppers.ContainsKey(targetMeter))
		{
			List<BuffDropper> list = activeDroppers[targetMeter];
			if (list.Count == maxBoxes)
			{
				BuffDropper buffDropper = list[0];
				for (int i = 1; i < list.Count; i++)
				{
					if (list[i].deathCounter < buffDropper.deathCounter)
					{
						buffDropper = list[i];
					}
				}
				localPosition = buffDropper.beatbox.animator.transform.localPosition;
				buffDropper.Remove();
				if (!activeDroppers.ContainsKey(targetMeter))
				{
					activeDroppers.Add(targetMeter, new List<BuffDropper>());
				}
			}
			else
			{
				List<Vector3> list2 = new List<Vector3>(dropperPositions);
				for (int j = 0; j < list.Count; j++)
				{
					list2.Remove(list[j].beatbox.animator.transform.localPosition);
				}
				localPosition = list2[0];
			}
			activeDroppers[targetMeter].Add(this);
		}
		else
		{
			localPosition = dropperPositions[0];
			List<BuffDropper> list3 = new List<BuffDropper>();
			list3.Add(this);
			activeDroppers.Add(targetMeter, list3);
		}
		beatbox.animator.transform.localPosition = localPosition;
		targetMeter.CharacterChanged += HandleCharacterChanged;
		HandleCharacterChanged();
	}

	protected override void UpdateEffect()
	{
		if (target == null || BattleController.instance.waiting || deathCounter <= 0f)
		{
			return;
		}
		intervalCounter -= Time.deltaTime;
		if (intervalCounter <= 0f)
		{
			bool flag = targetMeter == BattleController.instance.playerActionMeter;
			BattleCamera battleCamera = ((!flag) ? BattleController.instance.enemyBattleCamera : BattleController.instance.playerBattleCamera);
			Vector3 position = battleCamera.camera.WorldToScreenPoint(beatbox.spawner.position);
			position = tk2dCamera.CameraForLayer(LayerMask.NameToLayer("UI")).ScreenCamera.ScreenToWorldPoint(position);
			BeatBoxType beatBoxType = this.beatBoxType;
			if (beatBoxType == BeatBoxType.Random)
			{
				beatBoxType = (BeatBoxType)Random.Range(0, 2);
			}
			if (beatBoxType == BeatBoxType.Heal)
			{
				BattleObjectManager.instance.SpawnPickupAt<HeartPickup>("Prefabs/GUI/Pickups/HeartPickup", position, flag).healAmount = amount;
			}
			else if (beatBoxType == BeatBoxType.AttackUp)
			{
				BattleObjectManager.instance.SpawnPickupAt<FirePickup>("Prefabs/GUI/Pickups/FirePickup", position, flag).attackAmount = amount;
			}
			intervalCounter += interval;
		}
		deathCounter -= Time.deltaTime;
		if (deathCounter <= 0f)
		{
			Remove();
		}
	}

	protected override void ResetEffect()
	{
	}

	protected override void RemoveEffect()
	{
		targetMeter.CharacterChanged -= HandleCharacterChanged;
		if (target != null)
		{
			target.DamageReceived -= HandleDamageReceived;
		}
		activeDroppers[targetMeter].Remove(this);
		if (activeDroppers[targetMeter].Count == 0)
		{
			activeDroppers.Remove(targetMeter);
		}
	}

	protected override void CleanUp()
	{
		beatbox.PlayOutro();
	}
}
