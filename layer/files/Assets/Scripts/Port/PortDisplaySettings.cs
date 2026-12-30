using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Port-only "Display" screen (orientation, window mode, resolution, FPS limit, tips on/off), built from the original MoreGameSettingsMenu
// so it keeps the game's art: the language row "< value >" is reused for every option.
// Unity 2017.4 only has Screen.fullScreen; with d3d11FullscreenMode=1 fullscreen is borderless (no exclusive mode).
public class PortDisplaySettings : MonoBehaviour
{
	private TextMeshPro titleText;
	private TextMeshPro padText; // 1.5.5: "Controller found: <name>", a smaller copy of a row text between the last row and the buttons
	private TextMeshPro orientText;
	private TextMeshPro modeText;
	private TextMeshPro resText;
	private TextMeshPro fpsText;
	private TextMeshPro tipsText;
	private bool tipsOn;
	private TextMeshPro applyText;
	private TextMeshPro backText;
	private bool portrait; // 9:16, the Android phone shape the game was made for
	private bool fullScreen;
	private int resIndex;
	private int fpsIndex;
	private readonly List<int> fpsOptions = new List<int>(); // 0 = the monitor's own rate (VSync)
	private readonly List<Resolution> resolutions = new List<Resolution>();
	// 1.5.5: second page "Gráficos" (PortGraphics), switched with "< >" arrows beside the title. It reuses rows 0-3
	// (AA, textures, texture filter, FPS) and hides the tips row and Apply: graphics choices apply at once.
	// 1.5.5 round 10: third page "Controles" (PortControls, from TT2). It hides every row and Apply and shows its own panel.
	private int page; // 0 Tela, 1 Gráficos, 2 Controles
	private bool gfx { get { return page == 1; } }
	private PortControls controls;
	private GameObject controlsIcon;
	private readonly List<GameObject> rowObjects = new List<GameObject>(); // rows 0-3 (the tips row is in displayOnly)
	private Vector3 padTextPos;
	private float padTextWidth;
	private TextMeshPro[] rowTexts;
	private float[] rowFontSizes;
	private readonly List<GameObject> displayOnly = new List<GameObject>();
	private string pads = "-";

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

		// Rows are the original language row (orientation) plus four copies of it (mode, resolution, FPS, tips), scaled to fit the panel.
		foreach (string n in new[] { "ChangeLanguageLeft", "CurrentLanguage", "ChangeLanguageRight" })
		{
			Transform orig = group.Find(n);
			Vector3 p = orig.localPosition;
			Vector3 scale = orig.localScale * 0.8f;
			string[] suffixes = { "", "Mode", "Res", "Fps", "Tips" };
			for (int i = 0; i < suffixes.Length; i++)
			{
				Transform row = i == 0 ? orig : UnityEngine.Object.Instantiate(orig.gameObject, group).transform;
				row.name = orig.name + suffixes[i];
				row.localPosition = p + new Vector3(0f, 102f - 50f * i, 0f);
				row.localScale = scale;
			}
		}
		s.orientText = Text(group.Find("CurrentLanguage"));
		s.modeText = Text(group.Find("CurrentLanguageMode"));
		s.resText = Text(group.Find("CurrentLanguageRes"));
		s.fpsText = Text(group.Find("CurrentLanguageFps"));
		s.tipsText = Text(group.Find("CurrentLanguageTips"));
		s.padText = UnityEngine.Object.Instantiate(s.tipsText.gameObject, group).GetComponent<TextMeshPro>();
		s.padText.name = "PortPadText";
		s.padText.transform.localPosition = new Vector3(0f, -128f, group.InverseTransformPoint(s.tipsText.transform.position).z); // between the last row (-103) and the buttons (-165)
		s.padText.transform.localScale = new Vector3(0.6f, 0.78f, 1f); // a row text is 0.8 x 1.3 in group space
		s.padText.rectTransform.sizeDelta = new Vector2(400f, s.padText.rectTransform.sizeDelta.y); // long Windows pad names
		s.padText.enableWordWrapping = false;
		s.padText.enableAutoSizing = true;
		s.padText.fontSizeMin = 6f;
		s.padText.fontSizeMax = s.tipsText.fontSize;
		s.rowTexts = new[] { s.orientText, s.modeText, s.resText, s.fpsText };
		s.rowFontSizes = Array.ConvertAll(s.rowTexts, t => t.fontSize);
		Action flipOrient = () => { s.portrait = !s.portrait; s.FillResolutions(); s.ShowValues(); };
		Action flipMode = () => { s.fullScreen = !s.fullScreen; s.ShowValues(); };
		Click(group.Find("ChangeLanguageLeft"), s.OrGfx(0, -1, flipOrient));
		Click(group.Find("ChangeLanguageRight"), s.OrGfx(0, 1, flipOrient));
		Click(group.Find("ChangeLanguageLeftMode"), s.OrGfx(1, -1, flipMode));
		Click(group.Find("ChangeLanguageRightMode"), s.OrGfx(1, 1, flipMode));
		Click(group.Find("ChangeLanguageLeftRes"), s.OrGfx(2, -1, () => s.StepRes(-1)));
		Click(group.Find("ChangeLanguageRightRes"), s.OrGfx(2, 1, () => s.StepRes(1)));
		Click(group.Find("ChangeLanguageLeftFps"), s.OrGfx(3, -1, () => s.StepFps(-1)));
		Click(group.Find("ChangeLanguageRightFps"), s.OrGfx(3, 1, () => s.StepFps(1)));
		Action flipTips = () => { s.tipsOn = !s.tipsOn; s.ShowValues(); };
		Click(group.Find("ChangeLanguageLeftTips"), flipTips);
		Click(group.Find("ChangeLanguageRightTips"), flipTips);
		foreach (string n in new[] { "ChangeLanguageLeftTips", "CurrentLanguageTips", "ChangeLanguageRightTips" })
		{
			s.displayOnly.Add(group.Find(n).gameObject);
		}
		// page arrows: copies of the first row's arrows, on the title's line
		Transform titleT = group.Find("TitleText");
		foreach (string n in new[] { "ChangeLanguageLeft", "ChangeLanguageRight" })
		{
			Transform arrow = group.Find(n);
			Transform page = UnityEngine.Object.Instantiate(arrow.gameObject, group).transform;
			page.name = "PortPage" + n.Substring(14); // PortPageLeft / PortPageRight
			page.localPosition = new Vector3(arrow.localPosition.x, titleT.localPosition.y, arrow.localPosition.z);
			page.localScale = arrow.localScale;
			int step = n.EndsWith("Left") ? -1 : 1;
			Click(page, () => { s.page = (s.page + step + 3) % 3; s.ShowValues(); }); // OnClick is an event, not cloned with the copy
		}

		foreach (string n in new[] { "", "Mode", "Res", "Fps" })
		{
			foreach (string r in new[] { "ChangeLanguageLeft", "CurrentLanguage", "ChangeLanguageRight" })
			{
				s.rowObjects.Add(group.Find(r + n).gameObject);
			}
		}
		Transform apply = group.Find("ResetDataBtn");
		s.displayOnly.Add(apply.gameObject);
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
		// Controles page: rows at the Display rows' heights, "Padrão" where Apply is (Apply is hidden on that page)
		Transform rowArrowL = group.Find("ChangeLanguageLeft");
		float z = group.InverseTransformPoint(s.tipsText.transform.position).z;
		float[] rowY = new float[5];
		string[] rowNames = { "", "Mode", "Res", "Fps", "Tips" };
		for (int i = 0; i < 5; i++)
		{
			rowY[i] = group.Find("ChangeLanguageLeft" + rowNames[i]).localPosition.y;
		}
		s.controls = PortControls.Build(group, rowArrowL, group.Find("ChangeLanguageRight"), apply, apply.localPosition, s.tipsText, rowY, z);
		s.padTextPos = s.padText.transform.localPosition;
		s.padTextWidth = s.padText.rectTransform.sizeDelta.x;
		s.controlsIcon = ControlsIcon(group, new Vector3(-118f, s.padTextPos.y, z));
		s.controls.gameObject.SetActive(false); // ShowValues shows it on page 2
		return s;
	}

	// The game-controller art TT1's own MENU card uses ("mainmenu_settings_more", IndicatorSpriteCollection, which this
	// screen's sprites come from), shown left of the "Controle detectado" line. Null when no sprite of the group has it.
	private static GameObject ControlsIcon(Transform group, Vector3 pos)
	{
		foreach (tk2dBaseSprite sp in group.GetComponentsInChildren<tk2dBaseSprite>(true))
		{
			if (sp.Collection == null) continue;
			int id = sp.Collection.GetSpriteIdByName("mainmenu_settings_more", -1);
			if (id < 0) continue;
			GameObject go = new GameObject("PortControlsIcon");
			go.layer = group.gameObject.layer;
			go.transform.SetParent(group, false);
			go.transform.localPosition = pos;
			tk2dSprite icon = tk2dSprite.AddComponent(go, sp.Collection, id);
			float h = icon.GetBounds().size.y;
			if (h > 0f) icon.scale = Vector3.one * (20f / h); // about the pad line's height
			return go;
		}
		return null;
	}

	internal static TextMeshPro Text(Transform t)
	{
		TextMeshPro tmp = t.GetComponentInChildren<TextMeshPro>(true);
		LocalizedText lt = tmp.GetComponent<LocalizedText>();
		if (lt != null)
		{
			lt.ignoreKey = true; // keep the per-language font swap, but our text instead of its key
		}
		return tmp;
	}

	internal static void Click(Transform t, Action a)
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
		tipsOn = TipsOn;
		applyText.text = Language.Get("PORT_APPLY"); // Port-only texts live in Resources/languages/<LANG>_MENUS,GUI.txt
		if (backText != null)
		{
			backText.text = Language.Get("PORT_BACK");
		}
		pads = PortControls.PadNames(); // re-read on every open; tags a PlayStation pad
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

	// 1.5.5 (from TT2 PortOptions): aspect label for the resolution row; portrait sizes and odd ratios get none.
	private static string Ratio(int w, int h)
	{
		float a = (float)w / h;
		string[] names = { "4:3", "5:4", "16:10", "16:9", "21:9", "32:9" };
		float[] vals = { 4f / 3f, 1.25f, 1.6f, 16f / 9f, 2.37f, 32f / 9f };
		for (int i = 0; i < vals.Length; i++) if (Mathf.Abs(a - vals[i]) < 0.04f) return " (" + names[i] + ")";
		return "";
	}

	private void ShowValues()
	{
		titleText.text = Case(Language.Get(page == 2 ? "PORT_CONTROLS" : gfx ? "PORT_GRAPHICS" : "PORT_DISPLAY"));
		padText.text = gfx ? Language.Get("PORT_GFX_RESTART") : Language.Get("PORT_CTRL_PAD") + ": " + (pads == "-" ? Language.Get("PORT_CTRL_NO_PAD") : pads);
		// TT2 A3 2912a: the restart note auto-sized down to a ~2 px line; on Gráficos it is a fixed size (set below from the rows) wrapped over two lines
		padText.enableAutoSizing = !gfx;
		padText.enableWordWrapping = gfx;
		padText.overflowMode = TextOverflowModes.Overflow;
		foreach (GameObject g in displayOnly)
		{
			g.SetActive(page == 0);
		}
		foreach (GameObject g in rowObjects)
		{
			g.SetActive(page != 2);
		}
		controls.gameObject.SetActive(page == 2);
		// the icon takes the left end of the pad line on the Controles page
		if (controlsIcon != null) controlsIcon.SetActive(page == 2);
		if (controlsIcon != null) controlsIcon.transform.localPosition = new Vector3(-118f, padTextPos.y - 75f, controlsIcon.transform.localPosition.z); // with the pad line, below the panel (it crossed "Padrão", A3 1.5.5)
		padText.transform.localPosition = padTextPos + (page == 2 && controlsIcon != null ? new Vector3(12f, -75f, 0f) : gfx ? new Vector3(0f, -6f, 0f) : new Vector3(0f, -75f, 0f)); // two note lines: room above the rows' last line; on Tela below the panel, bottom centre (it sat on APLICAR, user 30/12)
		padText.rectTransform.sizeDelta = new Vector2(page == 2 && controlsIcon != null ? padTextWidth - 45f : padTextWidth, padText.rectTransform.sizeDelta.y);
		if (page == 2)
		{
			controls.Refresh();
			return;
		}
		for (int i = 0; i < rowTexts.Length; i++)
		{
			// "Label: value" is longer than the Display values: shrink to fit on this page only
			rowTexts[i].enableAutoSizing = true; // A3 1.5.5: Tela values were cut to "HORIZ...", "1920 x 1..."; shrink to fit on both pages
			rowTexts[i].enableWordWrapping = false;
			rowTexts[i].fontSizeMin = rowFontSizes[i] * 0.35f; // Gráficos "Label: value" still cut at 0.5 (A3 1.5.5)
			rowTexts[i].fontSizeMax = rowFontSizes[i];
			if (!gfx) rowTexts[i].fontSize = rowFontSizes[i];
		}
		if (gfx)
		{
			orientText.text = Case(Language.Get("PORT_GFX_AA") + ": " + (PortGraphics.Aa == 0 ? Language.Get("PORT_OFF") : PortGraphics.Aa + "x MSAA"));
			modeText.text = Case(Language.Get("PORT_GFX_TEXTURES") + ": " + Language.Get(PortGraphics.HighTextures ? "PORT_GFX_TEX_HIGH" : "PORT_GFX_TEX_AUTO"));
			resText.text = Case(Language.Get("PORT_GFX_ANISO") + ": " + Language.Get(PortGraphics.Aniso ? "PORT_ON" : "PORT_OFF"));
			fpsText.text = Case(Language.Get("PORT_GFX_FPS") + ": " + FpsLabel(fpsOptions[fpsIndex]));
			// TT2 RowLabelsSameSize: the four rows share the smallest auto-size so they line up
			float min = float.MaxValue;
			for (int i = 0; i < 4; i++) { rowTexts[i].ForceMeshUpdate(); min = Mathf.Min(min, rowTexts[i].fontSize); }
			for (int i = 0; i < 4; i++) { rowTexts[i].fontSizeMax = min; rowTexts[i].ForceMeshUpdate(); }
			padText.fontSize = min * 0.8f * rowTexts[0].transform.lossyScale.y / Mathf.Max(0.0001f, padText.transform.lossyScale.y); // TT2 30/12: 0.8 x the rows' real auto-sized size on screen (the note is scaled 0.78 vs the rows' 1.3)
			return;
		}
		orientText.text = Language.Get(portrait ? "PORT_PORTRAIT" : "PORT_LANDSCAPE");
		modeText.text = Language.Get(fullScreen ? "PORT_FULLSCREEN" : "PORT_WINDOWED");
		resText.text = resolutions[resIndex].width + " x " + resolutions[resIndex].height + Ratio(resolutions[resIndex].width, resolutions[resIndex].height); // 1.5.5: "1024 x 768 (4:3)"
		fpsText.text = FpsLabel(fpsOptions[fpsIndex]);
		tipsText.text = Language.Get(tipsOn ? "PORT_TIPS_ON" : "PORT_TIPS_OFF");
	}

	// TT2 PortOptions.Case: our labels follow the case of the screen's own label (TT1's "TELA" text is upper case in most languages).
	private static string Case(string text)
	{
		string stock = Language.Get("PORT_DISPLAY");
		return stock.Length > 0 && stock == stock.ToUpperInvariant() ? text.ToUpperInvariant() : text;
	}

	// The small tip pop-ups (TutorialBase subclasses, Tutorial_Battle_CastAbility); the main tutorial is not affected.
	// Off only keeps them from starting: they are not marked as seen, so turning tips back on shows the unseen ones.
	public static bool TipsOn
	{
		get { return PlayerPrefs.GetInt("PortTips", 1) != 0; }
	}

	private static string FpsLabel(int fps)
	{
		return fps == 0 ? Language.Get("PORT_FPS_MONITOR") : fps < 0 ? Language.Get("PORT_GFX_UNLIMITED") : fps + " FPS";
	}

	// 30/60/120/144, only up to the monitor's rate (more frames than it shows only cost power and tear), then -1 = unlimited (1.5.5).
	private void FillFps()
	{
		fpsOptions.Clear();
		int hz = Screen.currentResolution.refreshRate;
		foreach (int f in PortGraphics.FpsOptions)
		{
			if (f <= hz + 1 || hz <= 0)
			{
				fpsOptions.Add(f);
			}
		}
		fpsIndex = Mathf.Max(0, fpsOptions.IndexOf(PlayerPrefs.GetInt(FpsKey, 0)));
	}

	// On the Gráficos page a row's arrows change a PortGraphics pref at once; on the Display page they run the original action.
	private Action OrGfx(int row, int d, Action display)
	{
		return () =>
		{
			if (!gfx)
			{
				display();
				return;
			}
			if (row == 0)
			{
				int i = Array.IndexOf(PortGraphics.AaOptions, PortGraphics.Aa);
				PortGraphics.Set("PORT_GFX_AA", PortGraphics.AaOptions[(Mathf.Max(0, i) + d + PortGraphics.AaOptions.Length) % PortGraphics.AaOptions.Length]);
			}
			else if (row == 1 || row == 2)
			{
				string key = row == 1 ? "PORT_GFX_TEX" : "PORT_GFX_ANISO";
				PortGraphics.Set(key, (row == 1 ? PortGraphics.HighTextures : PortGraphics.Aniso) ? 0 : 1); // current value, defaults included
			}
			else
			{
				StepFps(d);
				PortGraphics.Set(FpsKey, fpsOptions[fpsIndex]); // the Display page's Apply saves the same index, so the two pages agree
			}
			ShowValues();
		};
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
		PortGraphics.ApplyFps(); // 1.5.5: moved to the shared PortGraphics (same logic, plus -1 = unlimited); name kept for the callers
	}

	private void StepRes(int d)
	{
		resIndex = (resIndex + d + resolutions.Count) % resolutions.Count;
		ShowValues();
	}

	private void Apply()
	{
		int prevW = Screen.width;
		int prevH = Screen.height;
		bool prevFull = Screen.fullScreen;
		if (resolutions[resIndex].width != prevW || resolutions[resIndex].height != prevH || fullScreen != prevFull)
		{
			PortResolutionConfirm.Show(prevW, prevH, prevFull);
		}
		Screen.SetResolution(resolutions[resIndex].width, resolutions[resIndex].height, fullScreen); // Unity saves this itself
		PlayerPrefs.SetInt(FpsKey, fpsOptions[fpsIndex]);
		PlayerPrefs.SetInt("PortTips", tipsOn ? 1 : 0);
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
