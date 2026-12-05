using System.Collections;
using System.Diagnostics;
using UnityEngine;

// Port-only: method bodies translated from decompiled-clean (export left them empty).
public class SnowFlakeParticles : MonoBehaviour, IPoolable
{
	public ParticleSystem snowFlakePS;

	public ParticleSystem snowSparklePS;

	public ParticleSystem snowFogPS;

	public float deathDelayTime = 5f;

	private bool endingParticles;

	private float deathCounter;

	public void EndParticles()
	{
		if (!endingParticles)
		{
			endingParticles = true;
			snowFlakePS.EnableEmission(false);
			snowSparklePS.EnableEmission(false);
			snowFogPS.EnableEmission(false);
			StartCoroutine(WaitForDeath());
		}
	}

	[DebuggerHidden]
	private IEnumerator WaitForDeath()
	{
		yield return new WaitForSeconds(deathDelayTime);
		ObjectPool.PoolObject(base.gameObject);
	}

	public void ResetObject()
	{
		snowFlakePS.EnableEmission(true);
		snowSparklePS.EnableEmission(true);
		snowFogPS.EnableEmission(true);
		endingParticles = false;
		base.transform.localScale = Vector3.one;
	}
}
