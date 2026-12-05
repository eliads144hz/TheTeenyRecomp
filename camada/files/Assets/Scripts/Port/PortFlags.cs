using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

// Port-only command-line switches for development builds (e.g. -skipintro, -portdebug).
// Debug mode is also on when TeenyTitans_Data/debug.txt says "true" (the shipped file says "false"), so players can't stumble on it.
public static class PortFlags
{
	private static readonly string[] args = Environment.GetCommandLineArgs();

	private static bool? debug;

	public static bool Has(string flag)
	{
		return flag == "-portdebug" ? Debug : args.Contains(flag);
	}

	public static bool SkipIntro
	{
		get { return Has("-skipintro"); }
	}

	public static bool Debug
	{
		get
		{
			if (debug == null)
			{
				debug = args.Contains("-portdebug") || FileSaysTrue(Path.Combine(Application.dataPath, "debug.txt"));
			}
			return debug.Value;
		}
	}

	private static bool FileSaysTrue(string path)
	{
		try
		{
			return File.Exists(path) && File.ReadAllText(path).Trim().Equals("true", StringComparison.OrdinalIgnoreCase);
		}
		catch (Exception)
		{
			return false;
		}
	}

	// The original only hid the debug panels; their "DEBUG" toggle buttons (city and battle pause) stayed in release builds.
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void HideDebugToggles()
	{
		SceneManager.sceneLoaded += (scene, mode) =>
		{
			if (Debug && Environment.GetEnvironmentVariable("PORT_HIDE_DEBUG_UI") == null) return; // PORTDEBUG-TEMP: env PORT_HIDE_DEBUG_UI=1 hides them under -portdebug too
			foreach (GameObject root in scene.GetRootGameObjects())
			{
				foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
				{
					if (t.name == "DebugToggleBtn" || t.name == "DebugToggle")
					{
						t.gameObject.SetActive(false);
					}
				}
			}
		};
	}
}
