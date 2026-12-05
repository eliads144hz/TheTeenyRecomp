using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Translated from decompiled/FirstInitController.c and FirstInitController._Start_c__Iterator0.c.
public class FirstInitController : MonoBehaviour
{
	public static FirstInitController instance;

	public AndroidPermissions androidPermissions;

	public LocalizationSettings localizationSettings;

	private void Awake()
	{
		instance = this;
	}

	private void OnDestroy()
	{
		instance = null;
	}

	private IEnumerator Start()
	{
		Debug.Log("Unity " + Application.unityVersion);
		// shortcut: the original activates androidPermissions and waits on its Android storage-permission
		// dialog; a PC build has no such permission, so it continues right away.
		yield return null;
		PlayerPrefs.SetString("M2H_lastLanguage", string.Empty);
		SceneManager.LoadScene("InitTwo");
	}
}
