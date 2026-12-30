using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class GameLinkMenu : MenuScreen
{
	private const int MR_CHIBI_UID = 81;

	public tk2dUIItem getAppButton;

	public tk2dUIItem hoodedHoodButton;

	public tk2dSprite hoodedHoodSprite;

	public tk2dUIItem mrChibiButton;

	public tk2dSprite mrChibiSprite;

	public GameObject mrChibiQuestionMark;

	private Player _player;

	public Player player
	{
		get
		{
			return _player;
		}
		set
		{
			_player = value;
			Refresh();
		}
	}

	private void Awake()
	{
		Refresh();
	}

	private void OnEnable()
	{
		getAppButton.OnClick += GetAppButton_OnClick;
		hoodedHoodButton.OnClick += HoodedHoodButton_OnClick;
		mrChibiButton.OnClick += MrChibiButton_OnClick;
	}

	private void OnDisable()
	{
		getAppButton.OnClick -= GetAppButton_OnClick;
		hoodedHoodButton.OnClick -= HoodedHoodButton_OnClick;
		mrChibiButton.OnClick -= MrChibiButton_OnClick;
	}

	private void OnApplicationFocus(bool hasFocus)
	{
		if (hasFocus)
		{
			Refresh();
		}
	}

	public void Init(Player player)
	{
		_player = player;
		Refresh();
	}

	private void Refresh()
	{
		// Port-only: no Go Figure app to detect on PC; the figures are always shown (they export to gamelink.txt) and
		// "get the app" sits below them and opens the project page.
		getAppButton.transform.localPosition = new Vector3(0f, -175f, getAppButton.transform.localPosition.z);
		getAppButton.transform.localScale = new Vector3(0.7f, 0.7f, 1f);
		Transform logo = getAppButton.transform.parent.Find("GameLogo");
		if (logo != null)
		{
			logo.localPosition = new Vector3(0f, -60f, logo.localPosition.z);
			logo.localScale = new Vector3(0.75f, 0.75f, 1f);
		}
		RectTransform header = getAppButton.transform.parent.Find("Header") as RectTransform;
		if (header != null)
		{
			header.sizeDelta = new Vector2(320f, 50f); // the scene's 100x100 box wrapped the instructions one word per line
		}
		if (_player == null)
		{
			hoodedHoodButton.gameObject.SetActive(false);
			mrChibiButton.gameObject.SetActive(false);
			getAppButton.gameObject.SetActive(true);
			return;
		}
		getAppButton.gameObject.SetActive(true);
		hoodedHoodButton.gameObject.SetActive(true);
		mrChibiButton.gameObject.SetActive(true);
		if (_player.HasAcquiredCharacter(81))
		{
			mrChibiSprite.color = Color.white;
			mrChibiQuestionMark.SetActive(false);
		}
		else
		{
			mrChibiSprite.color = Color.black;
			mrChibiQuestionMark.SetActive(true);
		}
	}

	private void GetAppButton_OnClick()
	{
		Application.OpenURL("https://github.com/eliads144hz/TheTeenyRecomp"); // Port-only: was the Play Store page of the Android app
	}

	private void HoodedHoodButton_OnClick()
	{
		ExportFigures(); // Port-only: was OpenAndroidApp(unlockfig=hooded_hood)
	}

	private void MrChibiButton_OnClick()
	{
		if (_player.HasAcquiredCharacter(81))
		{
			ExportFigures(); // Port-only: was OpenAndroidApp(unlockfig=mr_chibi)
		}
		else
		{
			GameLinkPopupDialog.Show(Language.Get("GAMELINK_POPUP_TITLE_SECRETFIG", "MENUS,GUI"), Language.Get("GAMELINK_POPUP_MESSAGE_FIGLOCKED", "MENUS,GUI"), Language.Get("OK", "MENUS,GUI"));
		}
	}

	// Port-only: Go Figure for PC reads Documents\Teeny Titans\gamelink.txt (one unlockfig value per line, the same
	// values the phone game passed to the Android app) and unlocks those figures; the format is in the README.
	private void ExportFigures()
	{
		string text = "hooded_hood" + System.Environment.NewLine;
		if (_player.HasAcquiredCharacter(81))
		{
			text += "mr_chibi" + System.Environment.NewLine;
		}
		try
		{
			File.WriteAllText(Path.Combine(SaveUtility.dataPath, "gamelink.txt"), text);
		}
		catch (System.Exception e)
		{
			Debug.LogException(e);
			GameLinkPopupDialog.Show(Language.Get("GAMELINK", "MENUS,GUI"), Language.Get("PORT_GAMELINK_FAILED", "MENUS,GUI"), Language.Get("OK", "MENUS,GUI"));
			return;
		}
		GameLinkPopupDialog.Show(Language.Get("GAMELINK", "MENUS,GUI"), Language.Get("PORT_GAMELINK_SAVED", "MENUS,GUI"), Language.Get("OK", "MENUS,GUI"));
	}

	private void OpenAndroidApp(Dictionary<string, string> parameters)
	{
		string text = "com.turner.ttgfigures2";
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
		AndroidJavaObject androidJavaObject = @static.Call<AndroidJavaObject>("getPackageManager", new object[0]);
		AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("getLaunchIntentForPackage", new object[1] { text });
		foreach (string key in parameters.Keys)
		{
			androidJavaObject2.Call<AndroidJavaObject>("putExtra", new object[2] { key, parameters[key] });
		}
		@static.Call("startActivity", androidJavaObject2);
		androidJavaClass.Dispose();
		@static.Dispose();
		androidJavaObject.Dispose();
		androidJavaObject2.Dispose();
	}
}
