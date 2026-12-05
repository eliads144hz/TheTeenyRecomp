using UnityEngine;

namespace GlowEffect
{
	public class Demo : MonoBehaviour
	{
		public bool enableGlow;

		public GlowEffect.GlowMode glowMode;

		public GlowEffect.BlendMode blendMode;

		public int downsamplePower;

		public float glowStrength;

		public int blurIterations;

		public float blurSpread;

		public GameObject glowGroup;

		public GameObject alphaGlowGroup;

		public GlowEffect glowEffect;

		private Rect glowControlsVisibleRect;

		private Rect glowControlsNotVisibleRect;

		private bool showGlowControls;

		private float updateInterval;

		private float accum;

		private int frames;

		private float timeleft;

		private float fps;

		public void Start()
		{
		}

		public void OnGUI()
		{
		}

		private void UpdateGlow()
		{
		}

		private void ActiveRecursively(Transform obj, bool active)
		{
		}

		public void Update()
		{
		}
	}
}
