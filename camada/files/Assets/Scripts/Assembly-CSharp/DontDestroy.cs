using UnityEngine;

// Port-only: method bodies translated from decompiled-clean (export left them empty).
public class DontDestroy : MonoBehaviour
{
	private void Awake()
	{
		Object.DontDestroyOnLoad(gameObject);
	}
}
