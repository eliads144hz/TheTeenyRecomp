using System.Collections;
using System.Diagnostics;
using UnityEngine;

public class DFPManager : MonoBehaviour
{
	public string GameName;

	public DFPConfiguration Config;

	private string ConfigURL;

	private int TargetVersion;

	private static DFPManager instance;

	private int attempts;

	public static DFPManager Instance
	{
		get
		{
			return null;
		}
	}

	private void Awake()
	{
	}

	private void Start()
	{
	}

	[DebuggerHidden]
	private IEnumerator GetConfig()
	{
		return null;
	}

	private void Initialize(string json)
	{
	}

	public static float DeviceDiagonalSizeInInches()
	{
		return 0f;
	}

	public void SetPhoneOrTablet()
	{
	}

	private void OnApplicationQuit()
	{
	}
}
