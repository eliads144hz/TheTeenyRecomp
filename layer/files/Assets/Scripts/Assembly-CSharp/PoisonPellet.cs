using DG.Tweening;
using UnityEngine;

public class PoisonPellet : MonoBehaviour, IPoolable
{
	public AnimatorEventListener animatorEventListener;

	public Transform pellet;

	public Transform emitTransform;

	public Vector3 offset;

	private ParticleSystem pSystem;

	private void OnEnable()
	{
		animatorEventListener.EventTriggered += HandleEventTriggered;
	}

	private void OnDisable()
	{
		animatorEventListener.EventTriggered -= HandleEventTriggered;
		pSystem = null;
	}

	public void TurnOff()
	{
		if (pSystem != null)
		{
			pSystem.EnableEmission(false);
			pSystem.gameObject.AddComponent<SelfDestruct>().Init(pSystem.duration, SelfDestructType.Pool, null, true);
		}
		ObjectPool.GetObjectFromResource("Prefabs/FX/OmniExplosion", pellet.position, true);
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_abilities_beatboxexplode", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		ObjectPool.PoolObject(base.gameObject);
	}

	private void HandleEventTriggered(AnimationEvent evt)
	{
		string stringParameter = evt.stringParameter;
		if (stringParameter == null)
		{
			return;
		}
		if (stringParameter == "startOffset")
		{
			animatorEventListener.transform.DOLocalMove(offset + new Vector3(Random.Range(-0.75f, 0.75f), 0f, Random.Range(-0.75f, 0.75f)), (float)evt.intParameter / 60f, false).SetEase(Ease.Linear);
		}
		else if (stringParameter == "open")
		{
			pSystem = ObjectPool.GetObjectFromResource<ParticleSystem>("Prefabs/FX/PoisonPellet_ParticleSystem", (!(emitTransform == null)) ? emitTransform.position : pellet.position, true);
			ParticleSystem.EmissionModule emission = pSystem.emission;
			emission.enabled = true;
		}
	}

	public void ResetObject()
	{
		animatorEventListener.transform.localPosition = Vector3.zero;
	}
}
