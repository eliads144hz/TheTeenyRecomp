using System.Collections;
using System.Diagnostics;
using UnityEngine;

public class ADBMobileController : MonoBehaviour
{
	public string appName;

	private bool setContextComplete;

	private const string ADOBE_SDK_VERSION = "4.10.0";

	private void Awake()
	{
	}

	private void Start()
	{
	}

	[DebuggerHidden]
	private IEnumerator DelayPauseCalls()
	{
		return null;
	}

	private void OnApplicationPause(bool isPaused)
	{
	}
}
