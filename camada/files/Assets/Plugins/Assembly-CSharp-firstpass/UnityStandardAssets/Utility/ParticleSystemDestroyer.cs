using System.Collections;
using System.Diagnostics;
using UnityEngine;

namespace UnityStandardAssets.Utility
{
	public class ParticleSystemDestroyer : MonoBehaviour
	{
		public float minDuration;

		public float maxDuration;

		private float m_MaxLifetime;

		private bool m_EarlyStop;

		[DebuggerHidden]
		private IEnumerator Start()
		{
			return null;
		}

		public void Stop()
		{
		}
	}
}
