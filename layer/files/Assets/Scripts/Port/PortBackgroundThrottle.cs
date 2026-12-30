using UnityEngine;

// Port-only: perf (O3, 2026-12-30). The player has "run in background" on (as shipped), so an alt-tabbed game kept
// drawing at full rate next to the user's other game. While the window has no focus it is capped at 30 fps (it keeps
// running: music, timers and online play go on); focus gives back the exact VSync/FPS setting it had. Off with -portdebug,
// because the test scripts drive the game unfocused and measure its frame rate.
public class PortBackgroundThrottle : MonoBehaviour
{
	public static int BackgroundFps = 30; // mods: 0 = never throttle

	private bool throttled;
	private int vSync;
	private int fps;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Boot()
	{
		if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-portdebug") >= 0)
		{
			return;
		}
		GameObject go = new GameObject("@PortBackgroundThrottle");
		Object.DontDestroyOnLoad(go);
		go.AddComponent<PortBackgroundThrottle>();
	}

	private void OnApplicationFocus(bool focus)
	{
		if (!focus && !throttled && BackgroundFps > 0)
		{
			throttled = true;
			vSync = QualitySettings.vSyncCount;
			fps = Application.targetFrameRate;
			QualitySettings.vSyncCount = 0;
			Application.targetFrameRate = BackgroundFps;
		}
		else if (focus && throttled)
		{
			throttled = false;
			QualitySettings.vSyncCount = vSync;
			Application.targetFrameRate = fps;
		}
	}
}
