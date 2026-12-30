using UnityEngine;

// Port-only: optional PC graphics settings (Settings → "Gráficos" card). Same file in the TT1 and TT2 ports.
// Nothing here changes game content: MSAA, anisotropic filtering, always using the game's own 4x texture set
// (the APK ships 1x/2x/4x and picks by screen size), and the frame-rate cap. Defaults = the shipped look.
// Prefs: PORT_GFX_AA (0/2/4/8), PORT_GFX_ANISO (0/1), PORT_GFX_TEX (0 auto / 1 high), PortFps (0 = VSync, else cap; the TT1 port's existing key).
public static class PortGraphics
{
	public static readonly int[] AaOptions = { 0, 2, 4, 8 };
	public static readonly int[] FpsOptions = { 0, 30, 60, 120, 144, -1 }; // 0 = VSync (monitor rate), -1 = unlimited

	// Unset prefs keep the build's own quality level (Standalone = "Fantastic": 2x MSAA, anisotropic forced on), i.e. the shipped look.
	private static int shippedAa = -1;
	private static bool shippedAniso;
	public static int Aa { get { return PlayerPrefs.GetInt("PORT_GFX_AA", shippedAa); } }
	public static bool Aniso { get { return PlayerPrefs.GetInt("PORT_GFX_ANISO", shippedAniso ? 1 : 0) == 1; } }
	public static bool HighTextures { get { return PlayerPrefs.GetInt("PORT_GFX_TEX", 0) == 1; } }
	public static int Fps { get { return PlayerPrefs.GetInt("PortFps", 0); } }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Boot()
	{
		shippedAa = QualitySettings.antiAliasing;
		shippedAniso = QualitySettings.anisotropicFiltering == AnisotropicFiltering.ForceEnable;
		Apply();
	}

	public static void Set(string key, int value)
	{
		PlayerPrefs.SetInt(key, value);
		PlayerPrefs.Save();
		Apply();
	}

	public static void Apply()
	{
		QualitySettings.antiAliasing = Aa;
		QualitySettings.anisotropicFiltering = Aniso ? AnisotropicFiltering.ForceEnable : AnisotropicFiltering.Enable;
		ApplyFps();
	}

	// InitController picks the texture set once at boot (tk2dSystem.CurrentPlatform), so this applies on the next start.
	public static int Scale(int gameScale)
	{
		return HighTextures ? 4 : gameScale;
	}

	// Init, City and Challenge set Application.targetFrameRate = 60 when they load (a phone cap); they call this instead.
	// On PC VSync wins over targetFrameRate, so a cap needs VSync off, unless the monitor's rate is a multiple of it
	// (60 on 60/120 Hz, 30 on 60 Hz): then VSync every n-th refresh gives even pacing and no tearing. (From TT1 PortDisplaySettings.)
	public static void ApplyFps()
	{
		int fps = Fps;
		int hz = Screen.currentResolution.refreshRate;
		QualitySettings.vSyncCount = 1;
		Application.targetFrameRate = -1;
		if (fps == 0) return;
		if (fps > 0)
		{
			for (int n = 1; n <= 4; n++)
			{
				if (Mathf.Abs(hz - fps * n) <= 1)
				{
					QualitySettings.vSyncCount = n;
					return;
				}
			}
		}
		QualitySettings.vSyncCount = 0;
		Application.targetFrameRate = fps; // -1 = unlimited
	}
}
