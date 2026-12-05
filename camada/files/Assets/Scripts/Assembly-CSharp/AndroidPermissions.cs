using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

[ExecuteInEditMode]
public class AndroidPermissions : MonoBehaviour
{
	private const string WRITE_STORAGE_PERMISSION = "android.permission.WRITE_EXTERNAL_STORAGE";

	public GameObject initialWindow;

	public GameObject tryAgainWindow;

	public GameObject closeWindow;

	public GameObject BGBackground;

	public GameObject BGButton;

	public LanguageCode[] languageCodes;

	public List<GameObject> EN = new List<GameObject>();

	public List<GameObject> FR = new List<GameObject>();

	public List<GameObject> IT = new List<GameObject>();

	public List<GameObject> RU = new List<GameObject>();

	public List<GameObject> TR = new List<GameObject>();

	public List<GameObject> ES = new List<GameObject>();

	public List<GameObject> PT = new List<GameObject>();

	public List<GameObject> KO = new List<GameObject>();

	public List<GameObject> JA = new List<GameObject>();

	public List<GameObject> CURRENT_GROUP;

	private bool waitingForResponse;

	private bool permissionGranted;

	private bool shouldShowReasoning;

	private void Awake()
	{
	}

	[DebuggerHidden]
	public IEnumerator StartAndroidPermissionsRoutine()
	{
		return null;
	}

	private void ShowInitialWindow()
	{
	}

	private void ShowTryAgainWindow()
	{
	}

	private void ShowBreadCrumbWindow()
	{
	}

	private void HideInitialWindow()
	{
	}

	private void HideTryAgainWindow()
	{
	}

	private void HideBreadCrumbWindow()
	{
	}

	private void HandlePermissionGranted(string permission)
	{
	}

	private void HandlePermissionsDenied(string permission)
	{
	}

	private void OnClickedInitialGotIt()
	{
	}

	private void OnClickedTryAgain()
	{
	}

	private void OnClickedClosed()
	{
	}

	public List<GameObject> GetGroupForLanguage(LanguageCode code)
	{
		return null;
	}

	public void GenerateLanguageGroups()
	{
	}
}
