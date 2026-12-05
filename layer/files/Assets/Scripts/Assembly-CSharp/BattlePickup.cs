using DG.Tweening;
using System.Collections;
using System.Diagnostics;
using UnityEngine;

public abstract class BattlePickup : MonoBehaviour, IPoolable
{
	public Animator animator;

	public Renderer renderer;

	public tk2dUIItem uiItem;

	public BoxCollider2D boxCollider2D;

	public float duration = 6f;

	public string appearSoundPath = string.Empty;

	public string collectSoundPath = string.Empty;

	public float spawnFactorX = -1f;

	public float spawnMinY = -0.3f;

	public float spawnMaxY = 1f;

	private float lifetime;

	private float enemyCollectTime;

	private bool isBlinking;

	private bool isCollected;

	protected bool _isPlayerPickup = true;

	public bool isPlayerPickup
	{
		get
		{
			return _isPlayerPickup;
		}
		set
		{
			_isPlayerPickup = value;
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

	private void OnEnable()
	{
		uiItem.OnDown += HandleOnDown;
		StartCoroutine("Spawn");
	}

	private void OnDisable()
	{
		uiItem.OnDown -= HandleOnDown;
	}

	private void Update()
	{
		lifetime -= Time.deltaTime;
		if (!isCollected && _isPlayerPickup && System.Environment.GetEnvironmentVariable("PORT_PLAYER_AI") != null && duration - lifetime > 1f) HandleOnDown(); // PORTDEBUG-TEMP (E): the AI side also collects its pickups
		if (!isCollected && !_isPlayerPickup)
		{
			enemyCollectTime -= Time.deltaTime;
			if (enemyCollectTime <= 0f)
			{
				HandleOnDown();
			}
		}
		if (!(lifetime > 0f) && !isCollected)
		{
			BattleObjectManager.instance.RemoveObject(base.gameObject);
			base.transform.DOKill(false);
			ObjectPool.PoolObject(base.gameObject);
		}
	}

	public void Init(bool isPlayerPickup)
	{
		this.isPlayerPickup = isPlayerPickup;
	}

	[DebuggerHidden]
	private IEnumerator Spawn()
	{
		lifetime = duration;
		Vector3 startPosition = base.transform.localPosition;
		Vector3 randomDirection = new Vector3(spawnFactorX, Random.Range(spawnMinY, spawnMaxY), 0f);
		randomDirection = new Vector3(randomDirection.x * 250f, randomDirection.y * 150f, randomDirection.z);
		base.transform.DOLocalMove(startPosition + randomDirection, duration * duration, false).SetEase(Ease.OutExpo);
		GFAudioManager.instance.PlayClipFromResources(appearSoundPath, GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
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
		isBlinking = true;
		while (isBlinking)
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
				isBlinking = false;
			}
			yield return null;
		}
	}

	private void HandleOnDown()
	{
		if (isCollected)
		{
			return;
		}
		UnityEngine.Debug.Log("[PortShinyFx] pickup collected " + GetType().Name + " player=" + _isPlayerPickup); // PORTDEBUG-TEMP (E)
		isBlinking = false;
		isCollected = true;
		base.transform.DOKill(false);
		renderer.enabled = true;
		boxCollider2D.enabled = false;
		StopCoroutine("Spawn");
		StopCoroutine("Blink");
		animator.Play("select");
		if (_isPlayerPickup)
		{
			GFAudioManager.instance.PlayClipFromResources(collectSoundPath, GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
		Vector3 destination = GetDestination();
		Vector3 endValue = new Vector3(destination.x, destination.y, base.transform.position.z);
		base.transform.DOMove(endValue, 0.333f, false).SetDelay(0.3f).SetEase(Ease.OutSine).OnComplete(delegate
		{
			base.transform.DOPunchScale(Vector3.one, 0.2f, 10, 1f).OnComplete(delegate
			{
				base.transform.DOScale(0f, 0.1f).OnComplete(delegate
				{
					Collected();
					BattleObjectManager.instance.RemoveObject(base.gameObject);
					ObjectPool.PoolObject(base.gameObject);
				});
			});
		});
	}

	protected abstract Vector3 GetDestination();

	protected abstract void Collected();

	public void ResetObject()
	{
		isBlinking = false;
		isCollected = false;
		renderer.enabled = true;
		base.transform.localScale = Vector3.one;
		boxCollider2D.enabled = true;
	}
}
