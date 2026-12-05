using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Port-only "Display" screen (orientation, window mode, resolution), built from the original MoreGameSettingsMenu
// so it keeps the game's art: the language row "< value >" is reused for every option.
// Unity 2017.4 only has Screen.fullScreen; with d3d11FullscreenMode=1 fullscreen is borderless (no exclusive mode).
public class PortDisplaySettings : MonoBehaviour
{
	private TextMeshPro titleText;
	private TextMeshPro orientText;
	private TextMeshPro modeText;
	private TextMeshPro resText;
	private TextMeshPro applyText;
	private TextMeshPro backText;
	private bool portrait; // 9:16, the Android phone shape the game was made for
	private bool fullScreen;
	private int resIndex;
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

		// Rows are the original language row (orientation) plus two copies of it (mode, resolution).
		foreach (string n in new[] { "ChangeLanguageLeft", "CurrentLanguage", "ChangeLanguageRight" })
		{
			Transform orig = group.Find(n);
			foreach (string suffix in new[] { "Mode", "Res" })
			{
				Transform copy = UnityEngine.Object.Instantiate(orig.gameObject, group).transform;
				copy.name = orig.name + suffix;
				copy.localPosition = orig.localPosition + new Vector3(0f, suffix == "Mode" ? 3f : -63f, 0f);
			}
			orig.localPosition += new Vector3(0f, 70f, 0f);
		}
		s.orientText = Text(group.Find("CurrentLanguage"));
		s.modeText = Text(group.Find("CurrentLanguageMode"));
		s.resText = Text(group.Find("CurrentLanguageRes"));
		Action flipOrient = () => { s.portrait = !s.portrait; s.FillResolutions(); s.ShowValues(); };
		Action flipMode = () => { s.fullScreen = !s.fullScreen; s.ShowValues(); };
		Click(group.Find("ChangeLanguageLeft"), flipOrient);
		Click(group.Find("ChangeLanguageRight"), flipOrient);
		Click(group.Find("ChangeLanguageLeftMode"), flipMode);
		Click(group.Find("ChangeLanguageRightMode"), flipMode);
		Click(group.Find("ChangeLanguageLeftRes"), () => s.StepRes(-1));
		Click(group.Find("ChangeLanguageRightRes"), () => s.StepRes(1));

		Transform apply = group.Find("ResetDataBtn");
		apply.localPosition += new Vector3(0f, -55f, 0f);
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
	}

	private void StepRes(int d)
	{
		resIndex = (resIndex + d + resolutions.Count) % resolutions.Count;
		ShowValues();
	}

	private void Apply()
	{
		Screen.SetResolution(resolutions[resIndex].width, resolutions[resIndex].height, fullScreen); // Unity saves this itself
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
