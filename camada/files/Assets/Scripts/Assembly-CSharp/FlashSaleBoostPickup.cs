using System.Collections;
using System.Diagnostics;
using DG.Tweening;
using UnityEngine;

// Port-only: method bodies translated from decompiled-clean (export left them empty).
public class FlashSaleBoostPickup : CityPickup
{
	public enum BoostType
	{
		Normal = 0,
		Negative = 1
	}

	public enum PatrolLoopType
	{
		Loop = 0,
		PingPong = 1
	}

	public BoostType boostType;

	public Animator animator;

	public tk2dBaseSprite sprite;

	private PathNode currentNode;

	private PathNode nextNode;

	private int direction;

	private int nodeIndex;

	private Tweener patrolTween;

	private bool canLoop;

	private bool _shouldPatrol;

	private PathNode _spawnNode;

	private PathNode[] _patrolPath;

	private bool _startMovingTowardStartNode;

	private float _patrolSpeed;

	private PatrolLoopType _loopType;

	public bool shouldPatrol
	{
		get
		{
			return _shouldPatrol;
		}
		set
		{
			_shouldPatrol = value;
		}
	}

	public PathNode spawnNode
	{
		get
		{
			return _spawnNode;
		}
		set
		{
			_spawnNode = value;
		}
	}

	public PathNode[] patrolPath
	{
		get
		{
			return _patrolPath;
		}
		set
		{
			_patrolPath = value;
		}
	}

	public bool startMovingTowardStartNode
	{
		get
		{
			return _startMovingTowardStartNode;
		}
		set
		{
			_startMovingTowardStartNode = value;
		}
	}

	public float patrolSpeed
	{
		get
		{
			return _patrolSpeed;
		}
		set
		{
			_patrolSpeed = value;
		}
	}

	public PatrolLoopType loopType
	{
		get
		{
			return _loopType;
		}
		set
		{
			_loopType = value;
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		animator.Play("FlashSale_Boost_Loop", 0, 0f);
		FlashSaleController.instance.FlashSaleStarted += StartPatrol;
		StartCoroutine(CheckTint());
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		if (FlashSaleController.instance != null)
		{
			FlashSaleController.instance.FlashSaleStarted -= StartPatrol;
		}
	}

	protected override void Start()
	{
		GetComponent<TransformLink>().linkTo = CityController.instance.cameraHolder;
	}

	[DebuggerHidden]
	private IEnumerator CheckTint()
	{
		yield return new WaitForEndOfFrame();
		if (boostType == BoostType.Normal)
		{
			sprite.SetSprite("gui_flashsale_boost");
		}
		else if (boostType == BoostType.Negative)
		{
			sprite.SetSprite("gui_flashsale_reverseboost");
		}
	}

	protected override void PlayerCollected()
	{
		if (boostType == BoostType.Negative)
		{
			animator.Play("FlashSale_Boost_Select_negative", 0, 0f);
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_flashsale_slowdown", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
		else if (boostType == BoostType.Normal)
		{
			animator.Play("FlashSale_Boost_Select", 0, 0f);
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_flashsale_speedboost", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
		CityController.instance.cityCharacter.CollectedFlashSaleBoost(boostType);
		if (patrolTween != null)
		{
			patrolTween.Kill();
		}
		StartCoroutine(WaitForAnimationEnd());
	}

	[DebuggerHidden]
	private IEnumerator WaitForAnimationEnd()
	{
		yield return new WaitForEndOfFrame();
		while (animator.NormalizedTime() < 0.99f)
		{
			yield return null;
		}
		ObjectPool.PoolObject(base.gameObject);
	}

	private void StartPatrol()
	{
		FlashSaleController.instance.FlashSaleStarted -= StartPatrol;
		if (!_shouldPatrol)
		{
			return;
		}
		nodeIndex = -1;
		for (int i = 0; i < _patrolPath.Length; i++)
		{
			if (_patrolPath[i] == _spawnNode)
			{
				nodeIndex = i;
			}
		}
		if (nodeIndex == -1)
		{
			UnityEngine.Debug.LogWarning("Spawn Node not on Patrol Path! Stopping patrol.", base.gameObject);
			return;
		}
		canLoop = _patrolPath[0] == _patrolPath[_patrolPath.Length - 1];
		direction = _startMovingTowardStartNode ? -1 : 1;
		currentNode = _patrolPath[nodeIndex];
		// Original also wraps back to 0 / last when loopType is Loop; the direction check keeps a
		// backwards loop (startMovingTowardStartNode) from stepping to index -1.
		int last = _patrolPath.Length - 1;
		if (nodeIndex == 0)
		{
			if (canLoop && _loopType == PatrolLoopType.Loop)
			{
				if (direction < 0)
				{
					nodeIndex = last;
				}
			}
			else
			{
				direction = 1;
			}
		}
		else if (nodeIndex == last)
		{
			if (!canLoop || _loopType == PatrolLoopType.PingPong)
			{
				direction = -1;
			}
			else if (direction > 0)
			{
				nodeIndex = 0;
			}
		}
		nodeIndex += direction;
		nextNode = _patrolPath[nodeIndex];
		patrolTween = base.transform.DOMove(nextNode.transform.position, _patrolSpeed).SetSpeedBased().SetEase(Ease.Linear).OnComplete(ReachedNextNode);
	}

	private void ReachedNextNode()
	{
		currentNode = nextNode;
		// Original also wraps back to 0 / last when loopType is Loop; the direction check keeps a
		// backwards loop (startMovingTowardStartNode) from stepping to index -1.
		int last = _patrolPath.Length - 1;
		if (nodeIndex == 0)
		{
			if (canLoop && _loopType == PatrolLoopType.Loop)
			{
				if (direction < 0)
				{
					nodeIndex = last;
				}
			}
			else
			{
				direction = 1;
			}
		}
		else if (nodeIndex == last)
		{
			if (!canLoop || _loopType == PatrolLoopType.PingPong)
			{
				direction = -1;
			}
			else if (direction > 0)
			{
				nodeIndex = 0;
			}
		}
		nodeIndex += direction;
		nextNode = _patrolPath[nodeIndex];
		if (patrolTween != null)
		{
			patrolTween.Kill();
		}
		patrolTween = base.transform.DOMove(nextNode.transform.position, _patrolSpeed).SetSpeedBased().SetEase(Ease.Linear).OnComplete(ReachedNextNode);
	}
}
