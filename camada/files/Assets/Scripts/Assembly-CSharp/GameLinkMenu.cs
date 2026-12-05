using System.Collections.Generic;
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
		if (_player == null || !CheckURLExists.AndroidAppInstalled("com.turner.ttgfigures2"))
		{
			hoodedHoodButton.gameObject.SetActive(false);
			mrChibiButton.gameObject.SetActive(false);
			getAppButton.gameObject.SetActive(true);
			return;
		}
		getAppButton.gameObject.SetActive(false);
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
		Debug.Log("Calling Android link");
		Application.OpenURL("market://details?id=com.turner.ttgfigures2");
	}

	private void HoodedHoodButton_OnClick()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("unlockfig", "hooded_hood");
		OpenAndroidApp(dictionary);
	}

	private void MrChibiButton_OnClick()
	{
		if (_player.HasAcquiredCharacter(81))
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("unlockfig", "mr_chibi");
			OpenAndroidApp(dictionary);
		}
		else
		{
			GameLinkPopupDialog.Show(Language.Get("GAMELINK_POPUP_TITLE_SECRETFIG", "MENUS,GUI"), Language.Get("GAMELINK_POPUP_MESSAGE_FIGLOCKED", "MENUS,GUI"), Language.Get("OK", "MENUS,GUI"));
		}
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
