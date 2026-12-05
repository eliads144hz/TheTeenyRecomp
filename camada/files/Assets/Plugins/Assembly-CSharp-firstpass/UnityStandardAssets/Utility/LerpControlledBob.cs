using System;
using System.Collections;
using System.Diagnostics;

namespace UnityStandardAssets.Utility
{
	[Serializable]
	public class LerpControlledBob
	{
		public float BobDuration;

		public float BobAmount;

		private float m_Offset;

		public float Offset()
		{
			return 0f;
		}

		[DebuggerHidden]
		public IEnumerator DoBobCycle()
		{
			return null;
		}
	}
}
