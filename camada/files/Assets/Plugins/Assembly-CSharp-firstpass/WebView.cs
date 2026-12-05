using System.Collections;
using System.Diagnostics;
using UnityEngine;

public class WebView : MonoBehaviour
{
	public string url;

	private void Awake()
	{
	}

	[DebuggerHidden]
	private IEnumerator Start()
	{
		return null;
	}

	public void CloseWebView()
	{
	}
}
