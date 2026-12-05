using System;
using UnityEngine;

public class WebViewObject : MonoBehaviour
{
	private static WebViewObject _instance;

	private Action<bool> callback;

	private AndroidJavaObject webView;

	public bool visibility;

	public static WebViewObject Instance
	{
		get
		{
			return null;
		}
	}

	public void Init(Action<bool> cb = null)
	{
	}

	public WebViewObjectMessage PollMessage()
	{
		return null;
	}

	private void OnDestroy()
	{
	}

	public void SetVisibleWithMargins(int left, int top, int right, int bottom)
	{
	}

	public void SetInvisible()
	{
	}

	private void SetMargins(int left, int top, int right, int bottom)
	{
	}

	private void SetVisibility(bool v)
	{
	}

	public void makeBlackWebViewBackground()
	{
	}

	public void LoadURL(string url)
	{
	}

	public void EvaluateJS(string js)
	{
	}

	public void CallFromJS(string message)
	{
	}

	private void LoadComplete(string message)
	{
	}
}
