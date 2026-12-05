using System.Collections;
using System.Diagnostics;
using UnityEngine;

namespace TMPro.Examples
{
	public class ShaderPropAnimator : MonoBehaviour
	{
		private Renderer m_Renderer;

		private Material m_Material;

		public AnimationCurve GlowCurve;

		public float m_frame;

		private void Awake()
		{
		}

		private void Start()
		{
		}

		[DebuggerHidden]
		private IEnumerator AnimateProperties()
		{
			return null;
		}
	}
}
