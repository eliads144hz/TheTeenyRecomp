using System.Collections;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

// Partly translated from decompiled/CNPopup.c. Methods still empty are marked "not translated".
[RequireComponent(typeof(WebViewModalPresenter))]
public class CNPopup : MonoSingleton<CNPopup>
{
	private UniWebView _webView;

	[HideInInspector]
	public string termsHTML;

	[HideInInspector]
	public string privacyHTML;

	public static TextAsset termsOfUse;

	public static TextAsset privacyPolicy;

	private int lastPrivacyUpdate;

	private int lastToUUpdate;

	private int webPPDate;

	private int webToUDate;

	private int newPPDate;

	private int newToUDate;

	public GameObject LoadingScreen;

	public string nextSceneName;

	public bool UseCached { get; set; }

	public void Awake()
	{
		DontDestroyOnLoad(gameObject);
		StartCoroutine(getMobileTimeConfig());
		UseCached = false;
		termsOfUse = Resources.Load("terms") as TextAsset;
		termsHTML = termsOfUse.text;
		privacyPolicy = Resources.Load("privacy") as TextAsset;
		privacyHTML = privacyPolicy.text;
		if (PlayerPrefs.HasKey("PrivacyHTML"))
		{
			privacyHTML = PlayerPrefs.GetString("PrivacyHTML");
			UnityEngine.Debug.Log("loaded privacy from playerprefs ");
		}
		if (PlayerPrefs.HasKey("TermsHTML"))
		{
			termsHTML = PlayerPrefs.GetString("TermsHTML");
			UnityEngine.Debug.Log("loaded terms from playerprefs ");
		}
		// shortcut: the original also downloads fresh terms/privacy text from the publisher's site
		// (CachePrivacy/CacheTerms); left out of the PC port, restore if online legal text is wanted.
	}

	// not translated
	public void CacheText()
	{
	}

	// not translated (network download, unused in the PC port)
	[DebuggerHidden]
	private IEnumerator CachePrivacy(UnityWebRequest data)
	{
		return null;
	}

	// not translated (network download, unused in the PC port)
	[DebuggerHidden]
	private IEnumerator CacheTerms(UnityWebRequest data)
	{
		return null;
	}

	public void CacheDates()
	{
		PlayerPrefs.SetInt("TermsUpdate", newToUDate);
		PlayerPrefs.SetInt("PrivacyUpdate", newPPDate);
	}

	public void SkipToNextScene()
	{
		if (true || PlayerPrefs.GetInt("AgreementAccepted") == 1) // Port-only: no publisher terms/privacy agreement on PC (the port collects nothing); binary gated on the accepted pref
		{
			SceneManager.LoadScene(nextSceneName);
		}
		else if (LoadingScreen != null)
		{
			LoadingScreen.SetActive(false);
		}
		else
		{
			UnityEngine.Debug.unityLogger.Log(LogType.Error, "You need to assign a LoadingScreen");
		}
	}

	public void ShowLoadingScreen(bool show)
	{
		if (LoadingScreen != null)
		{
			LoadingScreen.SetActive(show);
		}
		else
		{
			UnityEngine.Debug.unityLogger.Log(LogType.Error, "You need to assign a LoadingScreen");
		}
	}

	public IEnumerator getMobileTimeConfig()
	{
		// shortcut: the original requests mobileConfigs.json from the publisher's server and compares
		// policy dates; the PC port always takes its request-failed path, which is SkipToNextScene().
		// Translate decompiled/CNPopup._getMobileTimeConfig_c__Iterator2.c if the online check is wanted.
		yield return null;
		SkipToNextScene();
	}

	// not translated
	public void Reprompt()
	{
	}

	// not translated
	private int compareEpochTime(int first, int second)
	{
		return 0;
	}

	// not translated
	private void checkCachedPrivacyDate()
	{
	}

	// not translated
	private void checkCachedToUDate()
	{
	}
}
