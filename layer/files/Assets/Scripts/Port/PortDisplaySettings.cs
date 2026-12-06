using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Port-only "Display" screen (orientation, window mode, resolution, FPS limit), built from the original MoreGameSettingsMenu
// so it keeps the game's art: the language row "< value >" is reused for every option.
// Unity 2017.4 only has Screen.fullScreen; with d3d11FullscreenMode=1 fullscreen is borderless (no exclusive mode).
public class PortDisplaySettings : MonoBehaviour
{
	private TextMeshPro titleText;
	private TextMeshPro orientText;
	private TextMeshPro modeText;
	private TextMeshPro resText;
	private TextMeshPro fpsText;
	private TextMeshPro applyText;
	private TextMeshPro backText;
	private bool portrait; // 9:16, the Android phone shape the game was made for
	private bool fullScreen;
	private int resIndex;
	private int fpsIndex;
	private readonly List<int> fpsOptions = new List<int>(); // 0 = the monitor's own rate (VSync)
	private readonly List<Resolution> resolutions = new List<Resolution>();

	public Action onBack;

	// root: an instance of the MoreGameSettingsMenu prefab (or the title scene's copy of it).
	public static PortDisplaySettings Build(GameObject root, bool withBackButton)
	{
		Transform group = root.transform.Find("MoreSettingsObjectGroup");
		foreach (string n in new[] { "MuteMusic", "MuteSFXBtn", "MuteVOBtn", "GameLinkBtn" })
		{
			Transform t = group.Find(n);
			if (t != null)
			{
				UnityEngine.Object.Destroy(t.gameObject);
			}
		}
		PortDisplaySettings s = root.AddComponent<PortDisplaySettings>();
		s.titleText = Text(group.Find("TitleText"));

		// Rows are the original language row (orientation) plus three copies of it (mode, resolution, FPS), scaled to fit the panel.
		foreach (string n in new[] { "ChangeLanguageLeft", "CurrentLanguage", "ChangeLanguageRight" })
		{
			Transform orig = group.Find(n);
			Vector3 p = orig.localPosition;
			Vector3 scale = orig.localScale * 0.85f;
			string[] suffixes = { "", "Mode", "Res", "Fps" };
			for (int i = 0; i < suffixes.Length; i++)
			{
				Transform row = i == 0 ? orig : UnityEngine.Object.Instantiate(orig.gameObject, group).transform;
				row.name = orig.name + suffixes[i];
				row.localPosition = p + new Vector3(0f, 98f - 58f * i, 0f);
				row.localScale = scale;
			}
		}
		s.orientText = Text(group.Find("CurrentLanguage"));
		s.modeText = Text(group.Find("CurrentLanguageMode"));
		s.resText = Text(group.Find("CurrentLanguageRes"));
		s.fpsText = Text(group.Find("CurrentLanguageFps"));
		Action flipOrient = () => { s.portrait = !s.portrait; s.FillResolutions(); s.ShowValues(); };
		Action flipMode = () => { s.fullScreen = !s.fullScreen; s.ShowValues(); };
		Click(group.Find("ChangeLanguageLeft"), flipOrient);
		Click(group.Find("ChangeLanguageRight"), flipOrient);
		Click(group.Find("ChangeLanguageLeftMode"), flipMode);
		Click(group.Find("ChangeLanguageRightMode"), flipMode);
		Click(group.Find("ChangeLanguageLeftRes"), () => s.StepRes(-1));
		Click(group.Find("ChangeLanguageRightRes"), () => s.StepRes(1));
		Click(group.Find("ChangeLanguageLeftFps"), () => s.StepFps(-1));
		Click(group.Find("ChangeLanguageRightFps"), () => s.StepFps(1));

		Transform apply = group.Find("ResetDataBtn");
		apply.localPosition += new Vector3(0f, -85f, 0f);
		s.applyText = Text(apply);
		Click(apply, () => s.Apply());
		if (withBackButton)
		{
			Transform back = UnityEngine.Object.Instantiate(apply.gameObject, group).transform;
			apply.localPosition += new Vector3(-85f, 0f, 0f);
			back.localPosition = apply.localPosition + new Vector3(170f, 0f, 0f);
			s.backText = Text(back);
			Click(back, () => { if (s.onBack != null) s.onBack(); });
			if (Screen.width < Screen.height)
			{
				// portrait is 384 units wide: the two full-size buttons ran past both screen edges (orientation flips reload the scene, so Build runs again)
				float mid = apply.localPosition.x + 85f;
				foreach (Transform t in new[] { apply, back })
				{
					t.localScale *= 0.75f;
					t.localPosition = new Vector3(mid + (t.localPosition.x - mid) * 0.75f, t.localPosition.y, t.localPosition.z);
				}
			}
		}
		return s;
	}

	private static TextMeshPro Text(Transform t)
	{
		TextMeshPro tmp = t.GetComponentInChildren<TextMeshPro>(true);
		LocalizedText lt = tmp.GetComponent<LocalizedText>();
		if (lt != null)
		{
			lt.ignoreKey = true; // keep the per-language font swap, but our text instead of its key
		}
		return tmp;
	}

	private static void Click(Transform t, Action a)
	{
		tk2dUIItem item = t.GetComponent<tk2dUIItem>();
		item.sendMessageTarget = null;
		item.SendMessageOnClickMethodName = string.Empty;
		item.OnClick += a;
	}

	// Call every time the screen is shown: re-reads the real window state and the current language.
	public void Refresh()
	{
		portrait = Screen.width < Screen.height;
		fullScreen = Screen.fullScreen;
		FillResolutions();
		FillFps();
		titleText.text = Language.Get("PORT_DISPLAY"); // Port-only texts live in Resources/languages/<LANG>_MENUS,GUI.txt
		applyText.text = Language.Get("PORT_APPLY");
		if (backText != null)
		{
			backText.text = Language.Get("PORT_BACK");
		}
		ShowValues();
	}

	// Landscape lists the monitor's resolutions; portrait lists 9:16 sizes that fit inside the monitor's height.
	private void FillResolutions()
	{
		resolutions.Clear();
		if (portrait)
		{
			int maxH = Screen.currentResolution.height - (fullScreen ? 0 : 100); // a window needs room for the title bar and taskbar
			foreach (int ph in new[] { 640, 800, 960, 1080, 1280, 1440, 1600, 1920, 2160 })
			{
				if (ph <= maxH || ph == 640)
				{
					Add(ph * 9 / 16, ph);
				}
			}
		}
		else
		{
			foreach (Resolution r in Screen.resolutions)
			{
				Add(r.width, r.height);
			}
		}
		resIndex = resolutions.FindIndex(x => x.width == Screen.width && x.height == Screen.height);
		if (resIndex < 0)
		{
			if (portrait == Screen.width < Screen.height)
			{
				// a window's client area is the chosen size minus the title bar (1920x1080 -> 1920x1009): show the nearest listed size
				int best = int.MaxValue;
				for (int i = 0; i < resolutions.Count; i++)
				{
					int d = Mathf.Abs(resolutions[i].width - Screen.width) + Mathf.Abs(resolutions[i].height - Screen.height);
					if (d < best)
					{
						best = d;
						resIndex = i;
					}
				}
			}
			if (resIndex < 0)
			{
				resIndex = resolutions.Count - 1; // the largest one when the orientation changed
			}
		}
	}

	private void Add(int w, int h)
	{
		if (!resolutions.Exists(x => x.width == w && x.height == h))
		{
			Resolution r = default(Resolution);
			r.width = w;
			r.height = h;
			resolutions.Add(r);
		}
	}

	private void ShowValues()
	{
		orientText.text = Language.Get(portrait ? "PORT_PORTRAIT" : "PORT_LANDSCAPE");
		modeText.text = Language.Get(fullScreen ? "PORT_FULLSCREEN" : "PORT_WINDOWED");
		resText.text = resolutions[resIndex].width + " x " + resolutions[resIndex].height;
		fpsText.text = fpsOptions[fpsIndex] == 0 ? Language.Get("PORT_FPS_MONITOR") : fpsOptions[fpsIndex] + " FPS";
	}

	// 30/60/120/144, only up to the monitor's rate (more frames than it shows only cost power and tear).
	private void FillFps()
	{
		fpsOptions.Clear();
		fpsOptions.Add(0);
		int hz = Screen.currentResolution.refreshRate;
		foreach (int f in new[] { 30, 60, 120, 144 })
		{
			if (f <= hz + 1 || hz <= 0)
			{
				fpsOptions.Add(f);
			}
		}
		fpsIndex = Mathf.Max(0, fpsOptions.IndexOf(PlayerPrefs.GetInt(FpsKey, 0)));
	}

	private void StepFps(int d)
	{
		fpsIndex = (fpsIndex + d + fpsOptions.Count) % fpsOptions.Count;
		ShowValues();
	}

	private const string FpsKey = "PortFps";

	// Init, City and Challenge set Application.targetFrameRate = 60 when they load (a phone cap); they call this instead.
	// On PC the VSync setting wins over targetFrameRate, so a cap needs VSync off, unless the monitor's rate is a multiple
	// of it (60 on 60/120 Hz, 30 on 60 Hz): then VSync every n-th refresh gives even frame pacing and no tearing.
	public static void ApplyFps()
	{
		int fps = PlayerPrefs.GetInt(FpsKey, 0);
		string env = Environment.GetEnvironmentVariable("PORT_FPS"); // PORTDEBUG-TEMP: tests set the limit without touching the shared PlayerPrefs
		if (env != null) fps = int.Parse(env);
		int hz = Screen.currentResolution.refreshRate;
		QualitySettings.vSyncCount = 1;
		Application.targetFrameRate = -1;
		if (fps == 0)
		{
			return;
		}
		for (int n = 1; n <= 4; n++)
		{
			if (Mathf.Abs(hz - fps * n) <= 1)
			{
				QualitySettings.vSyncCount = n;
				return;
			}
		}
		QualitySettings.vSyncCount = 0;
		Application.targetFrameRate = fps;
	}

	private void StepRes(int d)
	{
		resIndex = (resIndex + d + resolutions.Count) % resolutions.Count;
		ShowValues();
	}

	private void Apply()
	{
		Screen.SetResolution(resolutions[resIndex].width, resolutions[resIndex].height, fullScreen); // Unity saves this itself
		PlayerPrefs.SetInt(FpsKey, fpsOptions[fpsIndex]);
		PlayerPrefs.Save();
		ApplyFps();
	}

	// Screens lay themselves out for the orientation they load with (the port widens art only when landscape),
	// so when the window flips orientation (Apply, maximize, dragging a border) reload the current scene.
	// shortcut: a flip mid-battle restarts that scene too; fine while orientation is only changed from menus.
	private static bool sceneLoadedPortrait;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void StartWatcher()
	{
		GameObject go = new GameObject("@PortOrientationWatcher");
		DontDestroyOnLoad(go);
		go.AddComponent<OrientationWatcher>();
		ApplyFps();
		if (Environment.GetEnvironmentVariable("PORT_FPSLOG") != null) go.AddComponent<FpsLog>(); // PORTDEBUG-TEMP: tests read the real frame rate from the log
		sceneLoadedPortrait = Screen.width < Screen.height;
		SceneManager.sceneLoaded += (scene, mode) => sceneLoadedPortrait = Screen.width < Screen.height;
	}

	// Leaving fullscreen keeps the cursor clipped to the old fullscreen game area (seen going portrait fullscreen -> landscape window).
	// Port-only: user32 exists only on Windows; other platforms get a no-op.
#if UNITY_STANDALONE_WIN
	[System.Runtime.InteropServices.DllImport("user32.dll")]
	private static extern bool ClipCursor(IntPtr rect);
#else
	private static bool ClipCursor(IntPtr rect) { return false; }
#endif

	private class FpsLog : MonoBehaviour // PORTDEBUG-TEMP
	{
		private int frames;
		private float start = -1f;

		private void Update()
		{
			if (start < 0f) { start = Time.realtimeSinceStartup; frames = 0; return; }
			frames++;
			float t = Time.realtimeSinceStartup - start;
			if (t >= 5f)
			{
				Debug.Log("[PortFps] " + (frames / t).ToString("0.0") + " fps (setting " + PlayerPrefs.GetInt(FpsKey, 0) + ", vSync " + QualitySettings.vSyncCount + ", target " + Application.targetFrameRate + ", monitor " + Screen.currentResolution.refreshRate + " Hz, scene " + SceneManager.GetActiveScene().name + ")");
				start = Time.realtimeSinceStartup;
				frames = 0;
			}
		}
	}

	private class OrientationWatcher : MonoBehaviour
	{
		// tk2d anchors place HUD corners only in their Start, so a new window size (e.g. window -> fullscreen mid-battle)
		// left the pause button and portraits where the old edges were.
		private IEnumerator Reanchor()
		{
			yield return null;
			foreach (tk2dCamera cam in FindObjectsOfType<tk2dCamera>())
			{
				cam.UpdateCameraMatrix();
			}
			foreach (tk2dCameraAnchor anchor in Resources.FindObjectsOfTypeAll<tk2dCameraAnchor>())
			{
				if (anchor.gameObject.scene.IsValid())
				{
					anchor.ForceUpdateTransform();
				}
			}
		}

		private IEnumerator Start()
		{
			int lastW = Screen.width;
			int lastH = Screen.height;
			bool lastFull = Screen.fullScreen;
			while (true)
			{
				yield return new WaitForSecondsRealtime(0.5f);
				if (Screen.width != lastW || Screen.height != lastH || Screen.fullScreen != lastFull)
				{
					lastW = Screen.width;
					lastH = Screen.height;
					lastFull = Screen.fullScreen;
					if (!Screen.fullScreen && Application.platform == RuntimePlatform.WindowsPlayer)
					{
						ClipCursor(IntPtr.Zero);
					}
					StartCoroutine(Reanchor());
				}
				string scene = SceneManager.GetActiveScene().name;
				if ((Screen.width < Screen.height) != sceneLoadedPortrait && scene != "Init" && scene != "InitTwo" && scene != "Transition")
				{
					sceneLoadedPortrait = Screen.width < Screen.height;
					TitleScreenController.shouldShowTitleScreen = TitleScreenController.instance != null && TitleScreenController.instance.titleScreenActive;
					// The flip is usually made from the pause's Display screen: the persistent PauseManager stayed paused and
					// Time.timeScale at 0, so the reloaded scene (loading cover, battle intro countdown) froze. Unpause first.
					if (PauseManager.instance != null && PauseManager.instance.isPaused)
					{
						bool wasEnabled = PauseManager.instance.isEnabled;
						PauseManager.instance.isEnabled = true;
						PauseManager.instance.Resume();
						PauseManager.instance.isEnabled = wasEnabled;
					}
					Time.timeScale = 1f;
					// A JLA pre-battle reloaded before its roulette picked a mode would start without one (GO threw): spin it again.
					if (scene == "PreBattle" && ChallengeModeManager.isChallengeModeActive && ChallengeModeManager.modeDefinition == null)
					{
						ChallengeModeManager.challengeModeDirty = true;
					}
					TournamentController.portReloadedByFlip = scene == "Tournament"; // resume the bracket, don't replay the last battle result
					if (GFAudioManager.instance != null)
					{
						GFAudioManager.instance.UnPauseGroup(GFAudioManager.SFX_GROUP);
						GFAudioManager.instance.UnPauseGroup(GFAudioManager.VOICEOVER_GROUP);
					}
					LoadingScreenCover.ReloadActiveScene(true);
				}
			}
		}
	}
}
