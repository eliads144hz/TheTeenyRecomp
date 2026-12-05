using System.Collections;
using System.Diagnostics;
using UnityEngine;

namespace TMPro.Examples
{
	public class TextMeshProFloatingText : MonoBehaviour
	{
		public Font TheFont;

		private GameObject m_floatingText;

		private TextMeshPro m_textMeshPro;

		private TextMesh m_textMesh;

		private Transform m_transform;

		private Transform m_floatingText_Transform;

		private Transform m_cameraTransform;

		private Vector3 lastPOS;

		private Quaternion lastRotation;

		public int SpawnType;

		private void Awake()
		{
		}

		private void Start()
		{
		}

		[DebuggerHidden]
		public IEnumerator DisplayTextMeshProFloatingText()
		{
			return null;
		}

		[DebuggerHidden]
		public IEnumerator DisplayTextMeshFloatingText()
		{
			return null;
		}
	}
}
