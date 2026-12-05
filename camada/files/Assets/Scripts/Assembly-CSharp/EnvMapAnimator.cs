using System.Collections;
using System.Diagnostics;
using TMPro;
using UnityEngine;

public class EnvMapAnimator : MonoBehaviour
{
	public Vector3 RotationSpeeds;

	private TMP_Text m_textMeshPro;

	private Material m_material;

	private void Awake()
	{
	}

	[DebuggerHidden]
	private IEnumerator Start()
	{
		return null;
	}
}
