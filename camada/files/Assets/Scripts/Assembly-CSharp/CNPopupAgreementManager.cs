using UnityEngine;
using UnityEngine.SceneManagement;

// Translated from decompiled/CNPopupAgreementManager.c.
public class CNPopupAgreementManager : MonoBehaviour
{
	public bool debugData;

	private void Awake()
	{
		if (debugData)
		{
			PlayerPrefs.SetInt("AgreementAccepted", 0);
		}
		CNPopup popup = MonoSingleton<CNPopup>.Instance;
		if (popup.LoadingScreen != null)
		{
			popup.LoadingScreen.SetActive(true);
		}
		else
		{
			Debug.unityLogger.Log(LogType.Error, "You need to assign a LoadingScreen");
		}
	}

	public void AcceptClicked()
	{
		PlayerPrefs.SetInt("AgreementAccepted", 1);
		MonoSingleton<CNPopup>.Instance.CacheDates();
		SceneManager.LoadScene(MonoSingleton<CNPopup>.Instance.nextSceneName);
	}
}
