using System.Collections.Generic;
using UnityEngine;

// Port-only (1.5.5, from TT2): data-driven 16:9 fix for phone-width dims and bands that no game script owns.
// Every 0.5 s, in landscape, each tk2d sprite seen for the first time gets PortWiden if it is a phone-height dark dim
// (IsPhoneDim) or its hierarchy path ends with one of Paths ("(Clone)" ignored; "^" = whole path).
// TT1's known cases are fixed by their owners (TournamentController, AbstractCamera, VictoryScreen...), so Paths holds only the ones without an owner.
// shortcut: an object activated between scans shows phone-width for up to 0.5 s; hook its owner if that shows.
public class PortWidenTable : MonoBehaviour
{
	public static readonly List<string> Paths = new List<string>
	{
		"Tofu_backing/yellowbacking/backing1", // round 7, from TT2: tournament enemy-portrait band (515 wide, phone-width under the FitVisible view)
		"Tofu_backing/yellowbacking/backing2",
		"Anchor (MiddleCenter)/gradienttest", // TT2 A3 29/12 city/title vignette (plain SpriteRenderer); inactive in TT1's CityTest, kept in case a script turns it on
	};

	private readonly HashSet<int> seen = new HashSet<int>();

	private float nextScan;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Boot()
	{
		GameObject go = new GameObject("@PortWidenTable");
		Object.DontDestroyOnLoad(go);
		go.AddComponent<PortWidenTable>();
	}

	private void Update()
	{
		if (Time.unscaledTime < nextScan || Screen.width <= Screen.height)
		{
			return;
		}
		nextScan = Time.unscaledTime + 0.5f;
		foreach (tk2dBaseSprite s in Object.FindObjectsOfType<tk2dBaseSprite>())
		{
			if (!seen.Add(s.GetInstanceID()) || s.GetComponent<PortWiden>() != null)
			{
				continue;
			}
			if (IsPhoneDim(s) || MatchesPath(s.transform))
			{
				PortWiden.Cover(s.transform);
			}
		}
		if (Paths.Count == 0)
		{
			return; // Port-only: perf (O3): Unity sprites only ever match by path, and TT1's list is empty: skip the scene-wide scan
		}
		foreach (SpriteRenderer sr in Object.FindObjectsOfType<SpriteRenderer>()) // Unity sprites too (TT2 gradienttest), by path only
		{
			if (!seen.Add(sr.GetInstanceID()) || sr.GetComponent<PortWiden>() != null) continue;
			if (MatchesPath(sr.transform)) PortWiden.Cover(sr.transform);
		}
	}

	// A dark-tinted sprite that spans the phone view's full height but not the landscape width is a full-screen dim laid
	// out for the portrait phone. PortWiden refits every frame, so later resolution or window changes are followed too.
	// shortcut: decided once per sprite on first sight (dark rgb tint, any alpha); a dim tinted dark later is missed, add it to Paths then.
	public static bool IsPhoneDim(tk2dBaseSprite s)
	{
		Color c = s.color;
		if (c.r > 0.25f || c.g > 0.25f || c.b > 0.25f)
		{
			return false;
		}
		Renderer rend = s.GetComponent<Renderer>();
		if (rend == null)
		{
			return false;
		}
		Camera cam = null;
		Camera[] all;
		int n = PortWiden.Cams(out all); // Port-only: perf (O3): no array allocation per new sprite
		for (int i = 0; i < n; i++)
		{
			Camera cc = all[i];
			if (cc.orthographic && (cc.cullingMask & (1 << s.gameObject.layer)) != 0 && (cam == null || cc.depth > cam.depth))
			{
				cam = cc;
			}
		}
		if (cam == null)
		{
			return false;
		}
		Bounds b = rend.bounds;
		float viewH = cam.orthographicSize * 2f;
		float viewW = viewH * cam.aspect;
		return b.size.y >= viewH * 0.9f && b.size.x >= viewH * 0.6f && b.size.x < viewW * 0.98f;
	}

	private static bool MatchesPath(Transform t)
	{
		if (Paths.Count == 0)
		{
			return false;
		}
		string path = t.name.Replace("(Clone)", "");
		for (Transform p = t.parent; p != null; p = p.parent)
		{
			path = p.name.Replace("(Clone)", "") + "/" + path;
		}
		path = "/" + path;
		foreach (string e in Paths)
		{
			if (e[0] == '^' ? path == "/" + e.Substring(1) : path.EndsWith("/" + e))
			{
				return true;
			}
		}
		return false;
	}
}
