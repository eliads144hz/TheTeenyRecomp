using DG.Tweening;
using System.Collections;
using System.Diagnostics;
using UnityEngine;

public class CoinPickup : CityPickup, IPoolable
{
	public Animator animator;

	public Renderer renderer;

	public BoxCollider2D boxCollider2D;

	public float duration = 6f;

	public bool cityCoin;

	public CoinSpawn coinSpawner;

	public int coinNumber;

	private ParticleSystem ps;

	[DebuggerHidden]
	private new IEnumerator Start()
	{
		if (cityCoin)
		{
			yield break;
		}
		base.transform.localPosition = base.transform.localPosition + new Vector3(0f, 0f, 50f);
		string[] spawnAnimNames = new string[3] { "spawn1", "spawn2", "spawn3" };
		animator.Play(spawnAnimNames[Random.Range(0, spawnAnimNames.Length)]);
		Vector3 startPosition = base.transform.localPosition;
		Vector3 randomDirection = new Vector3(-1f, Random.Range(-0.3f, 1f), 0f);
		randomDirection = new Vector3(randomDirection.x * 220f, randomDirection.y * 150f, randomDirection.z);
		base.transform.DOLocalMove(startPosition + randomDirection, duration * duration, false).SetEase(Ease.OutExpo);
		yield return new WaitForSeconds(duration);
		Collected();
	}

	private new void Collected()
	{
		if (_collected)
		{
			return;
		}
		_collected = true;
		base.transform.DOKill(false);
		animator.Play("select");
		boxCollider2D.enabled = false;
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_battle_tofu_coincollect", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		BattleController.instance.walletGUI.Show();
		base.transform.DOMove(BattleController.instance.walletGUI.transform.position, 0.3f, false).SetDelay(0.3f).SetEase(Ease.OutSine).OnComplete(delegate
		{
			base.transform.DOPunchScale(new Vector3(1f, 1f, 1f), 0.2f, 10, 1f).OnComplete(delegate
			{
				BattleController.instance.walletGUI.AddToWalletDontShow(5);
				base.transform.DOScale(0f, 0.1f).OnComplete(delegate
				{
					BattleObjectManager.instance.RemoveObject(base.gameObject);
					ObjectPool.PoolObject(base.gameObject);
				});
			});
		});
	}

	protected override void PlayerCollected()
	{
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_battle_tofu_coincollect", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		GameObject objectFromResource = ObjectPool.GetObjectFromResource("Prefabs/GUI/VictoryCoin_Particle System", Vector3.zero, true);
		ps = objectFromResource.GetComponent<ParticleSystem>();
		ps.maxParticles = 1;
		Vector3 vector = GUICamera.instance.ScreenToWorldPoint(Camera.main.WorldToScreenPoint(base.transform.position));
		objectFromResource.transform.position = new Vector3(vector.x, vector.y, 0f);
		CityController.instance.walletGUI.particleAttractor.AttractParticleSystem(ps);
		CityController.instance.walletGUI.particleAttractor.ParticleDestroyedParticleSystem += HandleParticleDestroyed;
		Player.instance.AddCurrencyNoEvent(5);
		coinSpawner.CoinPickedUp(coinNumber);
		base.gameObject.SetActive(false);
	}

	private void HandleParticleDestroyed(ParticleSystem psParticleDestroyed)
	{
		if (psParticleDestroyed != null && ps != null && psParticleDestroyed == ps)
		{
			CityController.instance.walletGUI.particleAttractor.ParticleDestroyedParticleSystem -= HandleParticleDestroyed;
			CityController.instance.walletGUI.BumpAmount(5);
		}
	}

	public void ResetObject()
	{
		boxCollider2D.enabled = true;
	}
}
