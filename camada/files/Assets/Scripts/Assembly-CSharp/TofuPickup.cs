using System.Collections;
using System.Diagnostics;
using DG.Tweening;
using UnityEngine;

public class TofuPickup : MonoBehaviour, IPoolable
{
	public Animator animator;

	public Renderer renderer;

	public tk2dUIItem uiItem;

	public float duration = 6f;

	private float lifetime;

	private float enemyCollectTime;

	private bool blinking;

	private bool collected;

	private IEnumerator showBubbleCoroutine;

	private IEnumerator waitForUseCoroutine;

	private bool _isPlayerTofu = true;

	private int _direction;

	public bool isPlayerTofu
	{
		get
		{
			return _isPlayerTofu;
		}
		set
		{
			_isPlayerTofu = value;
			_direction = (!value) ? 1 : (-1);
			Material material = renderer.material;
			if (value)
			{
				material.color = Color.white;
				uiItem.enabled = true;
				return;
			}
			material.color = new Color(1f, 1f, 1f, 0.35f);
			uiItem.enabled = false;
			enemyCollectTime = Random.Range(1f, duration - 1f);
		}
	}

	private void Awake()
	{
		if (renderer == null)
		{
			renderer = GetComponentInChildren<Renderer>();
		}
	}

	private void OnEnable()
	{
		if (BattleController.instance != null)
		{
			BattleController.instance.BattleEnded += HandleBattleEnded;
		}
		StartCoroutine("Spawn");
	}

	private void OnDisable()
	{
		if (BattleController.instance != null)
		{
			BattleController.instance.BattleEnded -= HandleBattleEnded;
		}
	}

	private void Update()
	{
		lifetime -= Time.deltaTime;
		if (!collected && (!_isPlayerTofu || System.Environment.GetEnvironmentVariable("PORT_TOFU") != null)) // PORTDEBUG-TEMP: tests auto-collect player tofu
		{
			enemyCollectTime -= Time.deltaTime;
			if (enemyCollectTime <= 0f)
			{
				Collected();
			}
		}
		if (!(lifetime > 0f) && !collected)
		{
			BattleObjectManager.instance.RemoveObject(base.gameObject);
			base.transform.DOKill(false);
			ObjectPool.PoolObject(base.gameObject);
		}
	}

	public void Init(bool isPlayerTofu)
	{
		_isPlayerTofu = isPlayerTofu;
		_direction = (!isPlayerTofu) ? 1 : (-1);
		Material material = renderer.material;
		if (isPlayerTofu)
		{
			material.color = Color.white;
			uiItem.enabled = true;
			return;
		}
		material.color = new Color(1f, 1f, 1f, 0.35f);
		uiItem.enabled = false;
		enemyCollectTime = Random.Range(1f, duration - 1f);
	}

	public void Init(bool isPlayerTofu, int direction)
	{
		_isPlayerTofu = isPlayerTofu;
		_direction = direction;
		Material material = renderer.material;
		if (isPlayerTofu)
		{
			material.color = Color.white;
			uiItem.enabled = true;
			return;
		}
		material.color = new Color(1f, 1f, 1f, 0.35f);
		uiItem.enabled = false;
		enemyCollectTime = Random.Range(1f, duration - 1f);
	}

	[DebuggerHidden]
	private IEnumerator Spawn()
	{
		lifetime = duration;
		Vector3 startPosition = base.transform.localPosition;
		Vector3 randomDirection = new Vector3(_direction, Random.Range(-0.3f, 1f), 0f);
		randomDirection = new Vector3(randomDirection.x * 250f, randomDirection.y * 150f, randomDirection.z);
		base.transform.DOLocalMove(startPosition + randomDirection, duration * duration, false).SetEase(Ease.OutExpo);
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_battle_tofu_appear", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		yield return new WaitForSeconds(duration - 1f);
		StartCoroutine("Blink");
	}

	[DebuggerHidden]
	private IEnumerator Blink()
	{
		float decay = 0.015f;
		int blinks = 10;
		float blinkOnTime = 0.1f;
		float blinkOffTime = 0.1f;
		blinking = true;
		while (blinking)
		{
			renderer.enabled = false;
			yield return new WaitForSeconds(blinkOnTime);
			blinkOnTime -= decay;
			renderer.enabled = true;
			yield return new WaitForSeconds(blinkOffTime);
			blinks--;
			blinkOffTime -= decay;
			if (blinks < 1)
			{
				blinking = false;
			}
			yield return null;
		}
	}

	private void Collected()
	{
		if (collected)
		{
			return;
		}
		blinking = false;
		collected = true;
		base.transform.DOKill(false);
		renderer.enabled = true;
		StopCoroutine("Spawn");
		StopCoroutine("Blink");
		animator.Play("select");
		Component component;
		if (_isPlayerTofu)
		{
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_battle_tofu_collect", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
			component = BattleController.instance.playerPortraits.uiItem;
		}
		else
		{
			component = BattleController.instance.enemyPortraits;
		}
		Vector3 position = component.transform.position;
		Vector3 position2 = base.transform.position;
		position2.x = position.x;
		position2.y = position.y;
		base.transform.DOMove(position2, 0.333f, false).SetDelay(0.3f).SetEase(Ease.OutSine)
			.OnComplete(delegate
			{
				base.transform.DOPunchScale(new Vector3(1f, 1f, 1f), 0.2f, 10, 1f).OnComplete(delegate
				{
					base.transform.DOScale(0f, 0.1f).OnComplete(OnCollectedComplete);
				});
			});
	}

	private void OnCollectedComplete()
	{
		if (!_isPlayerTofu)
		{
			PreWaitToUse();
		}
		else
		{
			PreShowBubble();
		}
		BattleObjectManager.instance.RemoveObject(base.gameObject);
		ObjectPool.PoolObject(base.gameObject);
	}

	private void HandleBattleEnded()
	{
		StopCoroutine("Spawn");
		StopCoroutine("Blink");
		if (showBubbleCoroutine != null)
		{
			Coroutiner.instance.StopCoroutine(showBubbleCoroutine);
			showBubbleCoroutine = null;
		}
		if (waitForUseCoroutine != null)
		{
			Coroutiner.instance.StopCoroutine(waitForUseCoroutine);
			waitForUseCoroutine = null;
		}
		DOTween.Kill(base.transform, false);
		BattleObjectManager.instance.RemoveObject(base.gameObject);
		ObjectPool.PoolObject(base.gameObject);
	}

	private void PreShowBubble()
	{
		if (showBubbleCoroutine == null)
		{
			showBubbleCoroutine = ShowBubble();
			Coroutiner.instance.StartCoroutine(showBubbleCoroutine);
		}
	}

	[DebuggerHidden]
	private IEnumerator ShowBubble()
	{
		BattleController battleController = BattleController.instance;
		while (battleController != null && (battleController.waiting || battleController.playerActionMeter.isCasting))
		{
			yield return null;
		}
		if (battleController != null && battleController.isBattleRunning)
		{
			TofuBubble existing = BattleObjectManager.instance.GetObject<TofuBubble>();
			if (existing != null)
			{
				BattleObjectManager.instance.RemoveObject(existing.gameObject);
				ObjectPool.PoolObject(existing.gameObject);
			}
			TofuBubble bubble = ObjectPool.GetObjectFromResource<TofuBubble>("Prefabs/GUI/TofuBubble", Vector3.zero, true);
			bubble.Init(BattleController.instance.playerCharacter);
			BattleObjectManager.instance.AddObject(bubble.gameObject);
		}
		showBubbleCoroutine = null;
	}

	private void PreWaitToUse()
	{
		if (waitForUseCoroutine == null)
		{
			waitForUseCoroutine = WaitToUse(Random.Range(0f, 2f));
			Coroutiner.instance.StartCoroutine(waitForUseCoroutine);
		}
	}

	[DebuggerHidden]
	private IEnumerator WaitToUse(float delay = 0f)
	{
		yield return new WaitForSeconds(delay);
		BattleController battleController = BattleController.instance;
		while (battleController != null && battleController.waiting && battleController.isBattleRunning)
		{
			yield return null;
		}
		if (battleController != null && battleController.isBattleRunning)
		{
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_battle_tofu_collect", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
			int tofuType = Random.Range(0, 4);
			new GameObject("TofuEffect - " + battleController.enemyCharacter.characterDefinition.characterName).AddComponent<TofuEffect>().StartEffectForTarget((TofuType)tofuType, battleController.enemyCharacter, null);
			if ((uint)(tofuType - 3) < 2u)
			{
				BattleDisplayManager.instance.ShowMessage(Language.Get("TOFUD", "ABILS,CHIPS,ACHVS,LDBS"), battleController.playerCharacter, false);
			}
		}
		waitForUseCoroutine = null;
	}

	public void ResetObject()
	{
		blinking = false;
		collected = false;
		renderer.enabled = true;
		base.transform.localScale = Vector3.one;
	}
}
