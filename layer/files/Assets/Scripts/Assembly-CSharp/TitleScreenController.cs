using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using TMPro;
using UnityEngine;
using UnityEngine.Video;

public class TitleScreenController : MonoBehaviour
{
	private class BoundsRay
	{
		public string name;

		public Ray ray;

		public float distToHitBounds;

		public float distToCamera;

		public BoundsRay(string newName, Ray newRay)
		{
			name = newName;
			ray = newRay;
			distToHitBounds = 0f;
			distToCamera = 0f;
		}
	}

	public static bool shouldShowTitleScreen;

	public static TitleScreenController instance;

	private Action LanguageChanged__BackingField;

	private Action AudioMutingChanged__BackingField;

	private Action TitleScreenClosed__BackingField;

	public MenuScreen activeMenuScreen;

	public MenuScreen titleScreenMenu;

	public MenuScreen settingsMenu;

	public MenuScreen creditsScreen;

	public MenuScreen gameSettingsMenu;

	public MenuScreen unableToConnectAlert;

	public GameLinkMenu gameLinkMenu;

	public TextMeshPro languageTextMesh;

	public tk2dUIItem backButton;

	public GameObject canvasWatchTTG;

	public GameObject[] upperRightGameUI;

	public List<LanguageCode> languages = new List<LanguageCode>();

	public float moveSpeed = 0.33f;

	public float turnSpeedDegrees = 22f;

	public float innerOffset = 3f;

	public VideoPlayer videoPlayer;

	public CaptionsManager captionsManager;

	public GameObject mainMenuTouchBlocker;

	public AudioClip titleMusic;

	public AudioClip titleIntroSfx;

	public AudioClip titleGOSfx;

	public AudioClip[] titleVOClips;

	public PopupDialog exitGamePopup;

	private Vector3 curDirection;

	private Vector3 targetPosition;

	private bool cameraMoving;

	private Transform cameraHolder;

	private float originalApproachFactor;

	private List<MenuScreen> menuObjects = new List<MenuScreen>();

	private int currentLanguageIndex = -1;

	private bool hidingTitleScreen;

	private bool preLoadedMoreGames;

	private bool exitPopUpShowing;

	private bool isVideoDone;

	public GameObject popup;

	private bool acceptTermsPopupShowing;

	private bool _titleScreenActive;

	public bool titleScreenActive
	{
		get
		{
			return _titleScreenActive;
		}
	}

	public event Action LanguageChanged
	{
		add
		{
			LanguageChanged__BackingField = (Action)Delegate.Combine(LanguageChanged__BackingField, value);
		}
		remove
		{
			LanguageChanged__BackingField = (Action)Delegate.Remove(LanguageChanged__BackingField, value);
		}
	}

	public event Action AudioMutingChanged
	{
		add
		{
			AudioMutingChanged__BackingField = (Action)Delegate.Combine(AudioMutingChanged__BackingField, value);
		}
		remove
		{
			AudioMutingChanged__BackingField = (Action)Delegate.Remove(AudioMutingChanged__BackingField, value);
		}
	}

	public event Action TitleScreenClosed
	{
		add
		{
			TitleScreenClosed__BackingField = (Action)Delegate.Combine(TitleScreenClosed__BackingField, value);
		}
		remove
		{
			TitleScreenClosed__BackingField = (Action)Delegate.Remove(TitleScreenClosed__BackingField, value);
		}
	}

	private void Awake()
	{
		if (instance == null)
		{
			instance = this;
		}
		menuObjects.Add(titleScreenMenu);
		menuObjects.Add(settingsMenu);
		menuObjects.Add(unableToConnectAlert);
		menuObjects.Add(creditsScreen);
		menuObjects.Add(gameSettingsMenu);
		menuObjects.Add(gameLinkMenu);
		PortHidePublisherButtons();
		DisableAllMenuObjects();
		canvasWatchTTG.SetActive(false);
		backButton.gameObject.SetActive(false);
		currentLanguageIndex = GetIndexForLanguage(Language.CurrentLanguage());
		mainMenuTouchBlocker.SetActive(false);
		videoPlayer.gameObject.SetActive(false);
		videoPlayer.loopPointReached += OnVideoEnd;
		if (!shouldShowTitleScreen)
		{
			_titleScreenActive = false;
			StartCoroutine(DelayedStartInitialTutorial());
		}
		else
		{
			_titleScreenActive = true;
			StartCoroutine(ShowTitleScreenSequence(true, true));
		}
	}

	private void OnDestroy()
	{
		videoPlayer.loopPointReached -= OnVideoEnd;
		instance = null;
		AudioMutingChanged__BackingField = null;
		TitleScreenClosed__BackingField = null;
		LanguageChanged__BackingField = null;
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	public void ShowTitleScreen(bool setRandomCameraPos = false, bool cameFromLaunchScreen = false)
	{
		_titleScreenActive = true;
		StartCoroutine(ShowTitleScreenSequence(setRandomCameraPos, cameFromLaunchScreen));
	}

	[DebuggerHidden]
	private IEnumerator ShowTitleScreenSequence(bool setRandomCameraPos, bool cameFromLaunchScreen)
	{
		yield return new WaitForEndOfFrame();
		shouldShowTitleScreen = false;
		cameraHolder = CityController.instance.cameraHolder;
		PauseManager.instance.Resume();
		SwipeManager.instance.enabled = false;
		CityController.instance.zoomType = ZoomType.TitleScreen;
		originalApproachFactor = CityController.instance.pinchZoomer.approachFactor;
		CityController.instance.pinchZoomer.approachFactor = 1f;
		CityController.instance.pinchZoomer.ZoomOut(true);
		CityController.instance.pinchZoomer.ZoomIn(20f, true);
		CityController.instance.pinchZoomer.allowPinchZoom = false;
		CityController.instance.viewDeobstructer.paused = true;
		CityController.instance.viewDeobstructer.ResetAllObstructionsNow();
		cameraHolder.GetComponent<CameraFollow>().enabled = false;
		backButton.gameObject.SetActive(false);
		if (SaveUtility.GetInt("GAME_PLAYED_INITIAL_DIALOGUE") != 0 || cameFromLaunchScreen)
		{
			SetGameUIActive(false);
		}
		while (!LoadingScreenCover.allowInit)
		{
			yield return null;
		}
		ActivateMenuObject(titleScreenMenu);
		yield return new WaitForEndOfFrame();
		innerOffset = Mathf.Max(innerOffset, 0.1f);
		if (setRandomCameraPos)
		{
			Bounds bounds = CityController.instance.currentDistrictBounds.bounds;
			CityController.instance.cameraHolder.position = new Vector3(UnityEngine.Random.Range(bounds.min.x + innerOffset, bounds.max.x - innerOffset), 0f, UnityEngine.Random.Range(bounds.min.z + innerOffset, bounds.max.z - innerOffset));
		}
		CityController.instance.cityCharacter.StopMove(true, true);
		CityController.instance.PlayMusic(titleMusic, true);
		GFAudioManager.instance.PlayClip(titleIntroSfx, 1f, false, 0f, 128, GFAudioManager.SFX_GROUP);
		MoveCameraToRandomPos(true);
		yield return new WaitForSeconds(0.15f);
		canvasWatchTTG.gameObject.SetActive(false);
		GFAudioManager.instance.PlayClip(titleVOClips[UnityEngine.Random.Range(0, titleVOClips.Length)], 1f, false, 0f, 128, GFAudioManager.VOICEOVER_GROUP);
	}

	public void HideTitleScreen()
	{
		if (!hidingTitleScreen)
		{
			StartCoroutine("HideTitleScreenSequence");
		}
	}

	[DebuggerHidden]
	private IEnumerator HideTitleScreenSequence()
	{
		hidingTitleScreen = true;
		TitleScreen titleScreen = titleScreenMenu.GetComponent<TitleScreen>();
		titleScreen.PlayOutro();
		GFAudioManager.instance.PlayClip(titleGOSfx, 1f, false, 0f, 128, GFAudioManager.SFX_GROUP);
		yield return new WaitForEndOfFrame();
		while (!titleScreen.IsOutroFinished())
		{
			yield return null;
		}
		cameraMoving = false;
		_titleScreenActive = false;
		if (SaveUtility.GetInt("GAME_PLAYED_INITIAL_DIALOGUE") == 0 || Tutorial.instance == null || ((int)Tutorial.instance.GetPreviousTutorialStep() < 20 && Tutorial.instance.GetPreviousTutorialStep() != 0))
		{
			SetGameUIActiveTutorial(true);
		}
		else
		{
			SetGameUIActive(true);
		}
		DisableAllMenuObjects();
		backButton.gameObject.SetActive(false);
		canvasWatchTTG.SetActive(false);
		if (SwipeManager.instance != null)
		{
			SwipeManager.instance.enabled = true;
		}
		if (CityController.instance != null)
		{
			CityController.instance.zoomType = ZoomType.Normal;
			CityController.instance.pinchZoomer.approachFactor = originalApproachFactor;
			CityController.instance.pinchZoomer.ZoomOut(true);
			CityController.instance.pinchZoomer.ZoomIn(true);
			CityController.instance.pinchZoomer.allowPinchZoom = true;
			CityController.instance.viewDeobstructer.paused = false;
			cameraHolder.GetComponent<CameraFollow>().enabled = true;
			CityController.instance.PlayMusic(CityController.instance.GetThemeForCurrentDistrict(), true);
			CityController.instance.pinchZoomer.CamReachedTargetPos += CameraReachedPlayerStartTutorial;
		}
		hidingTitleScreen = false;
		yield return new WaitForSeconds(1f);
		yield return Resources.UnloadUnusedAssets();
	}

	private void CameraReachedPlayerStartTutorial()
	{
		CityController.instance.pinchZoomer.CamReachedTargetPos -= CameraReachedPlayerStartTutorial;
		if (TitleScreenClosed__BackingField != null)
		{
			TitleScreenClosed__BackingField();
		}
		Tutorial.instance.ContinueFromPreviousTutorial();
		StartCoroutine(CityController.instance.PlayInitialTutorial());
	}

	[DebuggerHidden]
	private IEnumerator DelayedStartInitialTutorial()
	{
		yield return new WaitForEndOfFrame();
		StartCoroutine(CityController.instance.PlayInitialTutorial());
	}

	public void ShowMainSettingsMenu()
	{
		if (!preLoadedMoreGames)
		{
			preLoadedMoreGames = true;
		}
		ActivateMenuObject(settingsMenu);
		PortAddDisplayButton(); // after activation, once PlatformSpecific has placed the original cards
		SetBackButtonOnClick(CloseMainSettingsMenu);
	}

	// Port-only: "Display" card in the free third slot of the MENU, opening PortDisplaySettings.
	private MenuScreen portDisplayMenu;

	private void PortAddDisplayButton()
	{
		Transform group = settingsMenu.transform.Find("SettingsObjectGroup");
		Transform settingsBtn = group.Find("SettingsBtn");
		Transform creditsBtn = group.Find("CreditsBtn");
		if (settingsBtn == null || creditsBtn == null)
		{
			return;
		}
		Transform btn = group.Find("PortDisplayBtn");
		if (btn == null)
		{
			btn = UnityEngine.Object.Instantiate(settingsBtn.gameObject, group).transform;
			btn.name = "PortDisplayBtn";
			UnityEngine.Object.DestroyImmediate(btn.GetComponent<PlatformSpecific>()); // it would move the copy onto the original's spot
			btn.GetComponent<tk2dUIItem>().SendMessageOnClickMethodName = "PortShowDisplaySettings";
			tk2dBaseSprite icon = Array.Find(btn.GetComponentsInChildren<tk2dBaseSprite>(true), sp => sp.CurrentSprite != null && sp.CurrentSprite.name == "mainmenu_settings_settings");
			if (icon != null)
			{
			float oldH = icon.GetBounds().size.y;
			icon.SetSprite("mainmenu_settings_more"); // the game controller card art (its More Games button is hidden on PC)
			float newH = icon.GetBounds().size.y;
			if (newH > 0f)
			{
				icon.scale *= oldH / newH;
			}
			}
		}
		btn.gameObject.SetActive(true);
		// next slot after Configurações, using the positions PlatformSpecific gave the originals
		btn.localPosition = settingsBtn.localPosition + new Vector3(settingsBtn.localPosition.x - creditsBtn.localPosition.x, 0f, 0f);
		TextMeshPro label = btn.GetComponentInChildren<TextMeshPro>(true);
		LocalizedText lt = label.GetComponent<LocalizedText>();
		lt.key = "PORT_DISPLAY"; // from <LANG>_MENUS,GUI.txt; LocalizedText re-reads it when the language changes
		lt.ignoreKey = false;
		label.text = Language.Get(lt.key);
	}

	public void PortShowDisplaySettings()
	{
		if (portDisplayMenu == null)
		{
			portDisplayMenu = UnityEngine.Object.Instantiate(gameSettingsMenu.gameObject, gameSettingsMenu.transform.parent).GetComponent<MenuScreen>();
			portDisplayMenu.name = "PortDisplayMenu";
			PortDisplaySettings.Build(portDisplayMenu.gameObject, false);
			menuObjects.Add(portDisplayMenu);
		}
		ActivateMenuObject(portDisplayMenu);
		portDisplayMenu.GetComponent<PortDisplaySettings>().Refresh();
		SetBackButtonOnClick(ShowMainSettingsMenu);
	}

	public void ShowGameSettingsMenu()
	{
		UpdateCurrentLanguage();
		// Port-only: the shipped scene keeps the Game Link button hidden; on PC it exports gamelink.txt (GameLinkMenu), so show it under Reset data.
		Transform gameLinkBtn = gameSettingsMenu.transform.Find("MoreSettingsObjectGroup/GameLinkBtn");
		if (gameLinkBtn != null)
		{
			gameLinkBtn.gameObject.SetActive(true);
			gameLinkBtn.localPosition = new Vector3(0f, -105f, gameLinkBtn.localPosition.z);
		}
		ActivateMenuObject(gameSettingsMenu);
		SetBackButtonOnClick(CloseGameSettingsMenu);
	}

	public void ShowCredits()
	{
		ActivateMenuObject(creditsScreen);
		SetBackButtonOnClick(CloseCredits);
	}

	public void ShowAchievementsMenu()
	{
	}

	public void ShowMoreGamesMenu()
	{
		return; // Port-only: no publisher "More Games" page on PC (its button is hidden too)
#pragma warning disable 0162
		if (Application.internetReachability != NetworkReachability.NotReachable)
		{
			Application.OpenURL("https://www.cartoonnetwork.com/mobile");
			return;
		}
		ActivateMenuObject(unableToConnectAlert);
		SetBackButtonOnClick(ShowMainSettingsMenu);
#pragma warning restore 0162
	}

	public void ShowGameLinkMenu()
	{
		gameLinkMenu.gameObject.SetActive(true); // Port-only: the shipped city scene keeps the GameLinkMenu object itself inactive
		gameLinkMenu.Init(Player.instance);
		ActivateMenuObject(gameLinkMenu);
		SetBackButtonOnClick(ShowGameSettingsMenu);
	}

	public void ResetDataClicked()
	{
		StartCoroutine("ShowResetDataWarning");
	}

	private void ShowTermsOfService()
	{
		if (MonoSingleton<CNPopup>.Instance != null)
		{
			MonoSingleton<CNPopup>.Instance.gameObject.GetComponent<WebViewModalPresenter>().TermsOfUseClicked();
		}
		else
		{
			UnityEngine.Debug.LogError("CNPopup's gameobject should have DontDestroyOnLoad, and instantiate in the the Agreement scene.");
		}
	}

	private void ShowPrivacyPolicy()
	{
		if (MonoSingleton<CNPopup>.Instance != null)
		{
			MonoSingleton<CNPopup>.Instance.gameObject.GetComponent<WebViewModalPresenter>().PrivacyClicked();
		}
		else
		{
			UnityEngine.Debug.LogError("CNPopup's gameobject should have DontDestroyOnLoad, and instantiate in the the Agreement scene.");
		}
	}

	private void CloseMainSettingsMenu()
	{
		ActivateMenuObject(titleScreenMenu);
		backButton.gameObject.SetActive(false);
		canvasWatchTTG.SetActive(false);
	}

	private void CloseGameSettingsMenu()
	{
		ActivateMenuObject(settingsMenu);
		SetBackButtonOnClick(CloseMainSettingsMenu);
	}

	private void CloseCredits()
	{
		ActivateMenuObject(settingsMenu);
		SetBackButtonOnClick(CloseMainSettingsMenu);
	}

	private void CloseAchievementsMenu()
	{
	}

	private void CloseMoreGamesMenu()
	{
	}

	private void CloseUnableToConnect()
	{
		ActivateMenuObject(settingsMenu);
		SetBackButtonOnClick(CloseMainSettingsMenu);
	}

	// Port-only: no publisher privacy/terms/More Games on PC. Those buttons (title corners, MENU, FirstLaunchWindow) are
	// hidden and taken out of every MenuScreen.menuItems, so showing a menu cannot turn them back on.
	private void PortHidePublisherButtons()
	{
		string[] methods = { "ShowPrivacyPolicy", "ShowTermsOfService", "ShowMoreGamesMenu" };
		List<GameObject> hidden = new List<GameObject>();
		foreach (tk2dUIItem item in titleScreenMenu.transform.root.GetComponentsInChildren<tk2dUIItem>(true)) // the GUI root holds every such button
		{
			if (Array.IndexOf(methods, item.SendMessageOnClickMethodName) >= 0)
			{
				item.gameObject.SetActive(false);
				hidden.Add(item.gameObject);
			}
		}
		foreach (MenuScreen menu in menuObjects)
		{
			if (menu != null && menu.menuItems != null)
			{
				menu.menuItems = Array.FindAll(menu.menuItems, go => !hidden.Contains(go));
			}
		}
	}

	private void ActivateMenuObject(MenuScreen menuObj)
	{
		for (int i = 0; i < menuObjects.Count; i++)
		{
			menuObjects[i].SetScreenActive(menuObjects[i] == menuObj);
		}
		activeMenuScreen = menuObj;
	}

	private void DisableAllMenuObjects()
	{
		foreach (MenuScreen menuObject in menuObjects)
		{
			menuObject.SetScreenActive(false);
		}
	}

	private void SetBackButtonOnClick(Action method)
	{
		backButton.gameObject.SetActive(true);
		backButton.SendMessageOnClickMethodName = method.Method.Name;
	}

	private void MoveCameraToRandomPos(bool isInitialMove = false)
	{
		float boundsDiagonalLength = CityController.instance.currentDistrictBounds.boundsDiagonalLength;
		List<BoundsRay> list = new List<BoundsRay>();
		Vector3 upPos = cameraHolder.transform.position + Vector3.forward * boundsDiagonalLength;
		Vector3 upRightPos = cameraHolder.transform.position + (Vector3.forward + Vector3.right) * boundsDiagonalLength;
		Vector3 rightPos = cameraHolder.transform.position + Vector3.right * boundsDiagonalLength;
		Vector3 downRightPos = cameraHolder.transform.position + (Vector3.back + Vector3.right) * boundsDiagonalLength;
		Vector3 downPos = cameraHolder.transform.position + Vector3.back * boundsDiagonalLength;
		Vector3 downLeftPos = cameraHolder.transform.position + (Vector3.back + Vector3.left) * boundsDiagonalLength;
		Vector3 leftPos = cameraHolder.transform.position + Vector3.left * boundsDiagonalLength;
		Vector3 upLeftPos = cameraHolder.transform.position + (Vector3.forward + Vector3.left) * boundsDiagonalLength;
		list.Add(new BoundsRay("up", new Ray(upPos, Vector3.back)));
		list.Add(new BoundsRay("upRight", new Ray(upRightPos, Vector3.back + Vector3.left)));
		list.Add(new BoundsRay("right", new Ray(rightPos, Vector3.left)));
		list.Add(new BoundsRay("downRight", new Ray(downRightPos, Vector3.forward + Vector3.left)));
		list.Add(new BoundsRay("down", new Ray(downPos, Vector3.forward)));
		list.Add(new BoundsRay("downLeft", new Ray(downLeftPos, Vector3.forward + Vector3.right)));
		list.Add(new BoundsRay("left", new Ray(leftPos, Vector3.right)));
		list.Add(new BoundsRay("upLeft", new Ray(upLeftPos, Vector3.back + Vector3.right)));
		for (int i = 0; i < list.Count; i++)
		{
			BoundsRay boundsRay = list[i];
			CityController.instance.currentDistrictBounds.bounds.IntersectRay(boundsRay.ray, out boundsRay.distToHitBounds);
			boundsRay.distToCamera = Vector3.Distance(boundsRay.ray.GetPoint(boundsRay.distToHitBounds), cameraHolder.position);
		}
		list.Sort((BoundsRay x, BoundsRay y) => y.distToCamera.CompareTo(x.distToCamera));
		BoundsRay target = list[UnityEngine.Random.Range(0, 3)];
		targetPosition = target.ray.GetPoint(target.distToHitBounds + innerOffset);
		if (isInitialMove)
		{
			curDirection = (targetPosition - cameraHolder.position).normalized;
		}
		cameraMoving = true;
	}

	private void Update()
	{
		if (!cameraMoving)
		{
			return;
		}
		float distance = Vector3.Distance(cameraHolder.position, targetPosition);
		float step = moveSpeed * Time.deltaTime;
		if (distance <= step)
		{
			cameraHolder.position = targetPosition;
			MoveCameraToRandomPos(false);
			return;
		}
		cameraHolder.position = cameraHolder.position + curDirection * step;
		Vector3 desiredDirection = (targetPosition - cameraHolder.position).normalized;
		curDirection = Vector3.RotateTowards(curDirection, desiredDirection, turnSpeedDegrees * Time.deltaTime * 0.017453292f, 0f);
	}

	private void LateUpdate()
	{
		if (_titleScreenActive && activeMenuScreen != null && activeMenuScreen == titleScreenMenu && !hidingTitleScreen && !exitPopUpShowing && Input.GetKeyDown(KeyCode.Escape) && Time.time - AndroidBackListener.lastUsed > 0.01f)
		{
			exitPopUpShowing = true;
			exitGamePopup.gameObject.SetActive(true);
			exitGamePopup.Confirmed += delegate
			{
				exitPopUpShowing = false;
				Application.Quit();
			};
			exitGamePopup.Canceled += delegate
			{
				exitPopUpShowing = false;
			};
		}
	}

	private void SetGameUIActive(bool active)
	{
		CityController.instance.pauseButton.gameObject.SetActive(active);
		for (int i = 0; i < upperRightGameUI.Length; i++)
		{
			upperRightGameUI[i].SetActive(active);
		}
		tk2dCameraAnchor[] anchors = CityController.instance.guiCamera2.GetComponentsInChildren<tk2dCameraAnchor>(true);
		for (int j = 0; j < anchors.Length; j++)
		{
			anchors[j].gameObject.SetActive(active);
		}
		CityController.instance.communicator.gameObject.SetActive(active);
	}

	private void SetGameUIActiveTutorial(bool active)
	{
		CityController.instance.pauseButton.gameObject.SetActive(active);
		tk2dCameraAnchor[] anchors = CityController.instance.guiCamera2.GetComponentsInChildren<tk2dCameraAnchor>(true);
		for (int i = 0; i < anchors.Length; i++)
		{
			if (anchors[i].AnchorPoint != tk2dBaseSprite.Anchor.UpperCenter)
			{
				anchors[i].gameObject.SetActive(active);
			}
		}
	}

	[DebuggerHidden]
	private IEnumerator ShowResetDataWarning()
	{
		PopupDialog dialog = ObjectPool.GetObjectFromResource<PopupDialog>("Prefabs/GUI/PopUP_Window", Vector3.zero, false);
		dialog.transform.parent = GUICamera.instance.anchorMiddleCenter;
		dialog.transform.localPosition = new Vector3(0f, 0f, -200f);
		dialog.headerText.text = Language.Get("RESET_DATA_2", "MENUS,GUI");
		dialog.descriptionText.text = Language.Get("RESET_CONFIRMATION", "MENUS,GUI");
		dialog.gameObject.SetActive(true);
		while (dialog.gameObject.activeSelf)
		{
			yield return null;
		}
		if (dialog.isConfirmed)
		{
			Player.instance.ResetPlayerData();
			PauseManager.instance.Resume();
			shouldShowTitleScreen = true;
			LoadingScreenCover.ReloadActiveScene(true);
		}
		else
		{
			ObjectPool.PoolObject(dialog.gameObject, false);
		}
	}

	public void PreviousLanguage()
	{
		currentLanguageIndex--;
		if (currentLanguageIndex < 0)
		{
			currentLanguageIndex = languages.Count - 1;
		}
		UpdateCurrentLanguage();
		StopCoroutine("UnloadUnusedAssets");
		StartCoroutine("UnloadUnusedAssets");
		if (LanguageChanged__BackingField != null)
		{
			LanguageChanged__BackingField();
		}
	}

	public void NextLanguage()
	{
		currentLanguageIndex++;
		if (currentLanguageIndex > languages.Count - 1)
		{
			currentLanguageIndex = 0;
		}
		UpdateCurrentLanguage();
		StopCoroutine("UnloadUnusedAssets");
		StartCoroutine("UnloadUnusedAssets");
		if (LanguageChanged__BackingField != null)
		{
			LanguageChanged__BackingField();
		}
	}

	[DebuggerHidden]
	private IEnumerator UnloadUnusedAssets()
	{
		yield return new WaitForSeconds(1f);
		yield return Resources.UnloadUnusedAssets();
	}

	private string GetLanguageNameForCode(LanguageCode langCode)
	{
		string key;
		switch (langCode)
		{
		case LanguageCode.EN:
			key = "ENGLISH";
			break;
		case LanguageCode.ES:
			key = "SPANISH";
			break;
		case LanguageCode.FR:
			key = "FRENCH";
			break;
		case LanguageCode.IT:
			key = "ITALIAN";
			break;
		case LanguageCode.JA:
			key = "JAPANESE";
			break;
		case LanguageCode.KO:
			key = "KOREAN";
			break;
		case LanguageCode.PT:
			key = "PORTUGUESE";
			break;
		case LanguageCode.RU:
			key = "RUSSIAN";
			break;
		case LanguageCode.TR:
			key = "TURKISH";
			break;
		default:
			return "English";
		}
		return Language.Get(key, "MENUS,GUI");
	}

	private int GetIndexForLanguage(LanguageCode langCode)
	{
		for (int i = 0; i < languages.Count; i++)
		{
			if (languages[i] == langCode)
			{
				return i;
			}
		}
		return 0;
	}

	private void UpdateCurrentLanguage()
	{
		Language.SwitchLanguage(languages[Mathf.Max(0, currentLanguageIndex)]);
		languageTextMesh.text = GetLanguageNameForCode(languages[currentLanguageIndex]).ToUpper();
	}

	private void OnVideoEnd(VideoPlayer vp)
	{
		isVideoDone = true;
	}

	private void ReplayIntroPressed()
	{
		StartCoroutine("StartIntroVideo");
	}

	[DebuggerHidden]
	private IEnumerator StartIntroVideo()
	{
		canvasWatchTTG.SetActive(false);
		int musicOffBeforeVideo = PlayerPrefs.GetInt("Game_Music_Off");
		PlayerPrefs.SetInt(GFAudioManager.PORT_MUSIC_OFF_BEFORE_VIDEO, musicOffBeforeVideo); // Port-only: lets GFAudioManager.Awake undo the mute if the game closes mid-video
		PlayerPrefs.SetInt("Game_Music_Off", 1);
		GFAudioManager.instance.MuteGroup(GFAudioManager.MUSIC_GROUP, true);
		mainMenuTouchBlocker.SetActive(true);
		Screen.autorotateToLandscapeLeft = true;
		Screen.autorotateToLandscapeRight = true;
		Screen.autorotateToPortrait = true;
		Screen.autorotateToPortraitUpsideDown = true;
		Screen.orientation = ScreenOrientation.AutoRotation;
		videoPlayer.url = Application.streamingAssetsPath + "/Videos/TTG_cinematic_intro.mp4";
		videoPlayer.Play();
		yield return new WaitForEndOfFrame();
		videoPlayer.gameObject.SetActive(true);
		captionsManager.gameObject.SetActive(true);
		captionsManager.StartVideoCaption("IntroVideoCaptions");
		CityController.instance.cameraHolder.GetComponentInChildren<Camera>().enabled = false;
		float portVideoStart = Time.unscaledTime;
		while (!isVideoDone)
		{
			yield return null;
			if ((videoPlayer.isPlaying || Time.unscaledTime - portVideoStart > 3f) && (PortPointer.MouseDown() || PortKeys.ConfirmDown())) // Port-only: Enter/Space/pad A too (PortKeys.Confirm)
			{
				videoPlayer.Stop();
				break;
			}
			if (!videoPlayer.isPlaying && Time.unscaledTime - portVideoStart > 10f) // Port-only: softlock guard (E3): a video that never plays (no codec) never sends loopPointReached; Init's videos have the same 10 s timeout
			{
				videoPlayer.Stop();
				break;
			}
		}
		PlayerPrefs.SetInt("Game_Music_Off", musicOffBeforeVideo);
		PlayerPrefs.DeleteKey(GFAudioManager.PORT_MUSIC_OFF_BEFORE_VIDEO); // Port-only
		GFAudioManager.instance.MuteGroup(GFAudioManager.MUSIC_GROUP, PlayerPrefs.GetInt("Game_Music_Off") == 1);
		CityController.instance.cameraHolder.GetComponentInChildren<Camera>().enabled = true;
		Screen.autorotateToLandscapeLeft = false;
		Screen.autorotateToLandscapeRight = false;
		Screen.autorotateToPortrait = true;
		Screen.autorotateToPortraitUpsideDown = true;
		if (!(Input.deviceOrientation == DeviceOrientation.Portrait && Input.deviceOrientation == DeviceOrientation.PortraitUpsideDown))
		{
			Screen.orientation = ScreenOrientation.Portrait;
			yield return new WaitForEndOfFrame();
			yield return new WaitForEndOfFrame();
			Screen.orientation = ScreenOrientation.AutoRotation;
		}
		isVideoDone = false;
		captionsManager.gameObject.SetActive(false);
		videoPlayer.gameObject.SetActive(false);
		yield return new WaitForSeconds(0.1f);
		mainMenuTouchBlocker.SetActive(false);
	}

	private void ShowTermsPrivacyMessage()
	{
		if (PlayerPrefs.GetInt("AcceptedTerms", 0) == 0)
		{
			acceptTermsPopupShowing = true;
			popup.SetActive(true);
		}
	}

	[DebuggerHidden]
	private IEnumerator SendUpsightGameLaunchAfterDelay()
	{
		yield return new WaitForSeconds(1f);
	}

	public void AcceptedTerms()
	{
		if (PlayerPrefs.GetInt("AcceptedTerms", 0) == 0)
		{
			PlayerPrefs.SetInt("AcceptedTerms", 1);
			PlayerPrefs.Save();
			popup.SetActive(false);
			acceptTermsPopupShowing = false;
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_gui_button_press", GFAudioManager.SFX_GROUP, string.Empty);
		}
	}

	private void onBillboardAppearEvent(string scope)
	{
		if (scope.Equals("game_moregames"))
		{
			preLoadedMoreGames = false;
		}
	}

	private void onBillboardDismissEvent(string scope)
	{
		if (scope.Equals("game_moregames") && !preLoadedMoreGames)
		{
			preLoadedMoreGames = true;
		}
	}
}
