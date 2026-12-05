using System.Collections;
using System.Diagnostics;
using UnityEngine;

public class AbilityScript_MoneyTalks : AbilityScript_Default
{
	private int currencyIncrement;

	private int leftover;

	protected override void HandleExtrasEventTriggered(AnimationEvent evt)
	{
		base.HandleEventTriggered(evt);
		string[] parts = evt.stringParameter.Split(':');
		if (parts[0] == "spawnCoins" && _caster == BattleController.instance.playerCharacter)
		{
			Transform target = _caster.extrasAnimator.transform.Find(parts[1]);
			if (target != null)
			{
				BattleController.instance.StartCoroutine(PlayCoinsplosion(10, target));
			}
		}
	}

	[DebuggerHidden]
	private IEnumerator PlayCoinsplosion(int count, Transform target)
	{
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_results_coinsadd", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0.1f, false, false);
		ParticleSystem pSystem = ObjectPool.GetObjectFromResource<ParticleSystem>("Prefabs/GUI/VictoryCoin_Particle System", Vector3.zero, false);
		WalletGUI walletGUI = BattleController.instance.walletGUI;
		currencyIncrement = Mathf.Max(1, Mathf.FloorToInt(count / pSystem.maxParticles));
		leftover = (pSystem.maxParticles < count) ? (count % pSystem.maxParticles) : 0;
		ParticleSystem.EmissionModule emission = pSystem.emission;
		emission.SetBursts(new ParticleSystem.Burst[1]
		{
			new ParticleSystem.Burst(0f, (short)count)
		});
		Vector3 newPosition = BattleDisplayManager.instance.GetPositionInGUICamera(_caster, target);
		newPosition.z = -300f;
		pSystem.transform.position = newPosition;
		pSystem.gameObject.SetActive(true);
		walletGUI.particleAttractor.ParticleDestroyed += HandleOnParticleDestroyed;
		walletGUI.particleAttractor.AttractParticleSystem(pSystem);
		yield return new WaitWhile(() => walletGUI.particleAttractor.numParticleSystems > 0);
		walletGUI.particleAttractor.ParticleDestroyed -= HandleOnParticleDestroyed;
		ObjectPool.PoolObject(pSystem.gameObject, false);
	}

	private void HandleOnParticleDestroyed()
	{
		int amount = currencyIncrement;
		if (leftover > 0)
		{
			amount++;
			leftover--;
		}
		BattleController.instance.walletGUI.AddToWallet(amount);
	}
}
