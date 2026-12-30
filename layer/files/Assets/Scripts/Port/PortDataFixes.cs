using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// Port-only: the port's edits to scene and prefab data, applied in code. The quick install (Setup) uses the scenes and
// prefabs of the player's own APK unchanged, so these values must not live only in the Unity project's data.
// List taken from a runtime dump of both builds (the PortSceneDump tool, removed in v1.2); values the APK version itself changed are not here.
public static class PortDataFixes
{
	private static readonly Rule[] Rules =
	{
		// Battle: a leftover ability box in the scene showed its white tail arrow mid-screen.
		new Rule("Anchor (MiddleCenter)/AbilityInfoBoxBattle", t => t.gameObject.SetActive(false), "Battle"),
		// Battle dims and the level-up backdrop/touch blocker were phone-width.
		new Rule("GUICamera/Anchor (MiddleCenter)/BlackFade", t => Widen(t, 390f, 1560f), "Battle"),
		new Rule("PauseScreen/BlackFade", t => Widen(t, 390f, 1560f), "Battle"),
		new Rule("VictoryScreen/Anchor (UpperCenter)/BlackFade", t => Widen(t, 511.08f, 2044.32f), "Battle"),
		new Rule("LevelUpScreen/Levelup_BG_Anim_GRP/BG/bg", t =>
		{
			t.localPosition = new Vector3(-795.81f, t.localPosition.y, t.localPosition.z);
			Dim(t, 1600f);
		}, "Battle"),
		new Rule("LevelUpScreen/TouchBlocker", t => Box(t, 2000f), "Battle"),
		// Figure reveal (shop, challenge, tournament, city reward) and the cinema bars: phone-width art.
		new Rule("NewFigureRevealScreen/RevealBox_Fig/white_fill", t => Dim(t, 45f), null),
		new Rule("NewFigureRevealScreen/SpriteScale/BG", t => ScaleX(t, 24f), null),
		new Rule("CinemaBars/Anchor (Lower Center)/CinemaBarBottomSprite", t => ScaleX(t, 45f), null),
		new Rule("CinemaBars/Anchor (Upper Center)/CinemaBarTopSprite", t => ScaleX(t, 45f), null),
		// Values of the APK version the port was tested on (the other APK version differs): kept as the Unity build has them.
		new Rule("lid_jnt/TeamBonusStatGroup", t => t.gameObject.SetActive(true), "PreBattle"),
		new Rule("CharacterSelect/Anchor (MiddleRight)/ClassFilter", t => t.localPosition = new Vector3(-73f, t.localPosition.y, t.localPosition.z), "TitanTower"),
		new Rule("DayTime_Plate/TitleCard_AnimGRP/bg", t => t.GetComponent<tk2dBaseSprite>().scale = Vector3.one, "CityTest"),
		new Rule("PauseScreen/PlayPetTournyBtn", t => t.gameObject.SetActive(false), "CityTest"),
		new Rule("PauseScreen/PlayShadyTournyBtn", t => t.gameObject.SetActive(false), "CityTest"),
		new Rule("PauseScreen/PlayBeachTournyBtn", t => t.gameObject.SetActive(false), "CityTest"),
		new Rule("PauseScreen/PlayUptownTournyBtn", t => t.gameObject.SetActive(false), "CityTest"),
		new Rule("PauseScreen/PlayJailTournyBtn", t => t.gameObject.SetActive(false), "CityTest"),
		new Rule("PauseScreen/PlayFinalTournyBtn", t => t.gameObject.SetActive(false), "CityTest"),
		// Loading cover: fit the height (the widescreen layout with copies on the sides), not fill (zoomed in).
		new Rule("LoadingScreenCover/Anim_GRP/Camera", t =>
		{
			foreach (tk2dCameraResolutionOverride o in t.GetComponent<tk2dCamera>().resolutionOverride)
			{
				o.autoScaleMode = tk2dCameraResolutionOverride.AutoScaleMode.FitHeight;
			}
		}, null)
	};

	// Held here so the patched prefabs are never unloaded and reloaded unpatched from disk.
	private static readonly GameObject[] Prefabs = { Resources.Load<GameObject>("Prefabs/GUI/LoadingScreenCover"), Resources.Load<GameObject>("Prefabs/Shop/NewFigureRevealScreen") };

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Boot()
	{
		// The pooled prefabs are patched once in memory; every copy made afterwards carries the fix.
		foreach (GameObject g in Prefabs)
		{
			Apply(g, null);
		}
		SceneManager.sceneLoaded += (scene, mode) =>
		{
			foreach (GameObject root in scene.GetRootGameObjects())
			{
				Apply(root, scene.name);
			}
		};
	}

	private static void Apply(GameObject root, string scene)
	{
		if (root == null)
		{
			return;
		}
		foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
		{
			string path = Path(t);
			UnstretchCamera(t, path);
			foreach (Rule r in Rules)
			{
				if ((r.scene == null || r.scene == scene) && path.EndsWith("/" + r.suffix, StringComparison.Ordinal))
				{
					try
					{
						r.fix(t);
					}
					catch (Exception e)
					{
						Debug.LogWarning("[PortDataFixes] " + path + ": " + e.Message);
					}
				}
			}
		}
	}

	// Some APK versions set GUI cameras (GUICamera2: city dialogues, Titan Tower, pre-battle) to StretchToFit, which only
	// distorts a little on a phone but stretched the dialogue art ~2.4x sideways in landscape (Reddit report, 08/12).
	// Fit the visible area instead, as the other APK version does; tk2d then scales both axes evenly.
	private static void UnstretchCamera(Transform t, string path)
	{
		tk2dCamera cam = t.GetComponent<tk2dCamera>();
		if (cam == null || cam.resolutionOverride == null)
		{
			return;
		}
		foreach (tk2dCameraResolutionOverride o in cam.resolutionOverride)
		{
			if (o.autoScaleMode == tk2dCameraResolutionOverride.AutoScaleMode.StretchToFit)
			{
				o.autoScaleMode = tk2dCameraResolutionOverride.AutoScaleMode.FitVisible;
				Debug.Log("[PortDataFixes] StretchToFit -> FitVisible: " + path + " (" + o.name + ")");
			}
		}
	}

	private static string Path(Transform t)
	{
		string p = "";
		for (; t != null; t = t.parent)
		{
			p = "/" + t.name + p;
		}
		return p;
	}

	private static void ScaleX(Transform t, float x)
	{
		tk2dBaseSprite s = t.GetComponent<tk2dBaseSprite>();
		s.scale = new Vector3(x, s.scale.y, s.scale.z);
	}

	private static void Widen(Transform t, float x, float boxX)
	{
		ScaleX(t, x);
		Box(t, boxX);
	}

	private static void Box(Transform t, float x)
	{
		BoxCollider2D b = t.GetComponent<BoxCollider2D>();
		b.size = new Vector2(x, b.size.y);
	}

	private static void Dim(Transform t, float x)
	{
		tk2dSlicedSprite s = t.GetComponent<tk2dSlicedSprite>();
		s.dimensions = new Vector2(x, s.dimensions.y);
		tk2dAnimationAdapter a = t.GetComponent<tk2dAnimationAdapter>();
		if (a != null)
		{
			a.dimensions = new Vector2(x, a.dimensions.y);
		}
	}

	private class Rule
	{
		public readonly string suffix;
		public readonly Action<Transform> fix;
		public readonly string scene;

		public Rule(string suffix, Action<Transform> fix, string scene)
		{
			this.suffix = suffix;
			this.fix = fix;
			this.scene = scene;
		}
	}
}
