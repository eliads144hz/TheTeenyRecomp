using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

// Port-only diagnostics, inert unless the player is started with -portdebug.
// Logs cameras and sprite state a few seconds after each scene loads.
public class PortDebugDump : MonoBehaviour
{
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Boot()
	{
		if (!PortFlags.Has("-portdebug"))
		{
			return;
		}
		GameObject go = new GameObject("@PortDebugDump");
		DontDestroyOnLoad(go);
		go.AddComponent<PortDebugDump>();
	}

	private void Awake()
	{
		SceneManager.sceneLoaded += (scene, mode) =>
		{
			// -lang XX: language picked at Init (before Language.Setup runs in Start), to test each translation.
			string[] args = Environment.GetCommandLineArgs();
			int li = Array.IndexOf(args, "-lang");
			if (scene.name == "InitTwo" && li >= 0 && li + 1 < args.Length)
			{
				PlayerPrefs.SetString("M2H_lastLanguage", args[li + 1]);
			}
			StartCoroutine(Dump(scene.name));
		};
	}

	public static void DumpNow()
	{
		PortDebugDump d = FindObjectOfType<PortDebugDump>();
		if (d != null) d.StartCoroutine(d.Dump(SceneManager.GetActiveScene().name + "(manual)"));
	}

	private IEnumerator Dump(string sceneName)
	{
		yield return new WaitForSeconds(4f);
		Debug.Log("[PortDebug] scene " + sceneName + " screen " + Screen.width + "x" + Screen.height);
		foreach (Camera c in Camera.allCameras.OrderBy(c => c.depth))
		{
			Debug.Log(string.Format("[PortDebug] camera {0} depth={1} clear={2} mask={3} ortho={4} size={5} fov={6} rect={7} pos={8} near={9} far={10}",
				Path(c.transform), c.depth, c.clearFlags, c.cullingMask, c.orthographic, c.orthographicSize, c.fieldOfView,
				c.rect, c.transform.position, c.nearClipPlane, c.farClipPlane));
			Debug.Log("[PortDebug]   proj " + c.projectionMatrix.ToString().Replace("\n", " | ") + " tk2d=" + (c.GetComponent<tk2dCamera>() != null)
				+ " target=" + (c.targetTexture != null) + " pixelRect=" + c.pixelRect + " enabled=" + c.enabled + " fwd=" + c.transform.forward.ToString("F2") + " lossy=" + c.transform.lossyScale);
		}
		foreach (MonoBehaviour mb in FindObjectsOfType<SplitCameras>().Cast<MonoBehaviour>().Concat(FindObjectsOfType<BattleCamera>().Cast<MonoBehaviour>()))
		{
			string s = "[PortDebug] " + mb.GetType().Name + " " + Path(mb.transform) + " goActive=" + mb.gameObject.activeInHierarchy + " pos=" + mb.transform.position;
			foreach (var f in mb.GetType().GetFields(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic))
			{
				object v = f.GetValue(mb);
				Component comp = v as Component;
				s += " " + f.Name + "=" + (comp != null ? comp.name + (comp is Behaviour ? "(en=" + ((Behaviour)comp).enabled + ")" : "") + "@" + comp.transform.position : (v != null ? v.ToString() : "null"));
			}
			Debug.Log(s);
		}
		foreach (BattleCharacter bc in FindObjectsOfType<BattleCharacter>())
		{
			Debug.Log("[PortDebug] battlechar " + Path(bc.transform) + " active=" + bc.gameObject.activeInHierarchy + " pos=" + bc.transform.position + " scale=" + bc.transform.lossyScale
				+ " hasChar=" + (bc.character != null));
			foreach (Renderer r in bc.GetComponentsInChildren<Renderer>(true))
			{
				Debug.Log("[PortDebug]   r " + r.name + " active=" + r.gameObject.activeInHierarchy + " enabled=" + r.enabled + " layer=" + LayerMask.LayerToName(r.gameObject.layer)
					+ " bounds=" + r.bounds + " visible=" + r.isVisible + " shader=" + (r.sharedMaterial ? r.sharedMaterial.shader.name : "-") + " scale=" + r.transform.lossyScale);
			}
		}
		Renderer[] renderers = FindObjectsOfType<Renderer>();
		Debug.Log("[PortDebug] renderers active=" + renderers.Length + " enabled=" + renderers.Count(r => r.enabled)
			+ " visible=" + renderers.Count(r => r.isVisible));
		foreach (var g in renderers.Where(r => r.enabled).GroupBy(r => LayerMask.LayerToName(r.gameObject.layer)))
		{
			Debug.Log("[PortDebug]   layer " + g.Key + ": " + g.Count() + " enabled, " + g.Count(r => r.isVisible) + " visible");
		}
		foreach (Camera c in Camera.allCameras)
		{
			Plane[] planes = GeometryUtility.CalculateFrustumPlanes(c);
			var big = renderers.Where(r => r.enabled && (c.cullingMask & (1 << r.gameObject.layer)) != 0 && GeometryUtility.TestPlanesAABB(planes, r.bounds))
				.Select(r => new { r, area = ScreenArea(c, r.bounds) }).Where(x => x.area > 0.25f).OrderByDescending(x => x.area).Take(8);
			foreach (var x in big)
			{
				tk2dBaseSprite sp = x.r.GetComponent<tk2dBaseSprite>();
				Material mat = x.r.sharedMaterial;
				Debug.Log(string.Format("[PortDebug]   cover cam={0} area={1:F2} {2} type={3} shader={4} color={5} matColor={6} tex={7} queue={8}",
					c.name, x.area, Path(x.r.transform), x.r.GetType().Name, mat ? mat.shader.name : "-",
					sp ? sp.color.ToString() : "-", mat && mat.HasProperty("_Color") ? mat.color.ToString() : "-",
					mat && mat.HasProperty("_MainTex") && mat.mainTexture ? mat.mainTexture.name : "null", mat ? mat.renderQueue : -1));
			}
		}
		tk2dBaseSprite[] sprites = FindObjectsOfType<tk2dBaseSprite>();
		int noCollection = sprites.Count(s => s.Collection == null);
		int noMesh = sprites.Count(s => { MeshFilter f = s.GetComponent<MeshFilter>(); return f == null || f.sharedMesh == null || f.sharedMesh.vertexCount == 0; });
		int noMaterial = sprites.Count(s => { Renderer r = s.GetComponent<Renderer>(); return r == null || r.sharedMaterial == null; });
		Debug.Log("[PortDebug] tk2d sprites=" + sprites.Length + " noCollection=" + noCollection + " noMesh=" + noMesh + " noMaterial=" + noMaterial);
		foreach (tk2dBaseSprite s in sprites.Take(5))
		{
			Renderer r = s.GetComponent<Renderer>();
			MeshFilter f = s.GetComponent<MeshFilter>();
			Debug.Log(string.Format("[PortDebug]   sprite {0} id={1} pos={2} layer={3} verts={4} bounds={5} shader={6}",
				Path(s.transform), s.spriteId, s.transform.position, LayerMask.LayerToName(s.gameObject.layer),
				f && f.sharedMesh ? f.sharedMesh.vertexCount : -1, r ? r.bounds.ToString() : "-",
				r && r.sharedMaterial ? r.sharedMaterial.shader.name : "-"));
			if (f && f.sharedMesh && f.sharedMesh.vertexCount > 0)
			{
				Mesh m = f.sharedMesh;
				Material mat = r ? r.sharedMaterial : null;
				Debug.Log("[PortDebug]     v0=" + m.vertices[0].ToString("F4") + " v2=" + m.vertices[Mathf.Min(2, m.vertexCount - 1)].ToString("F4")
					+ " uv0=" + (m.uv.Length > 0 ? m.uv[0].ToString("F4") : "none") + " uv2=" + (m.uv.Length > 2 ? m.uv[2].ToString("F4") : "none")
					+ " col0=" + (m.colors32.Length > 0 ? m.colors32[0].ToString() : "none") + " tris=" + m.triangles.Length
					+ " tex=" + (mat && mat.mainTexture ? mat.mainTexture.name + " " + mat.mainTexture.width + "x" + mat.mainTexture.height : "null")
					+ " queue=" + (mat ? mat.renderQueue : -1) + " supported=" + (mat ? mat.shader.isSupported : false)
					+ " spriteColor=" + s.color + " scale=" + s.scale + " lossyScale=" + s.transform.lossyScale);
			}
		}
		foreach (Renderer hr in renderers.Where(r => r != null && Path(r.transform).Contains("Tutorial_Hands")))
		{
			Material hm = hr.sharedMaterial;
			tk2dBaseSprite hs = hr.GetComponent<tk2dBaseSprite>();
			Debug.Log("[PortDebug] hand " + Path(hr.transform) + " enabled=" + hr.enabled + " type=" + hr.GetType().Name + " shader=" + (hm ? hm.shader.name + " supported=" + hm.shader.isSupported : "-")
				+ " tex=" + (hm && hm.mainTexture ? hm.mainTexture.name : "null") + " sprite=" + (hs ? hs.Collection.name + "#" + hs.spriteId + " color=" + hs.color : "-"));
		}
		Debug.Log("[PortDebug] language=" + Language.CurrentLanguage());
		int shownL = 0;
		foreach (LocalizedText lt in FindObjectsOfType<LocalizedText>())
		{
			if (shownL++ >= 10) break;
			Debug.Log("[PortDebug]   loc " + lt.name + " key=" + lt.key + " sheet=" + lt.sheet + " ignoreKey=" + lt.ignoreKey + " get='" + Language.Get(lt.key, lt.sheet) + "'");
		}
		int shown = 0;
		foreach (TMPro.TMP_Text t in FindObjectsOfType<TMPro.TMP_Text>())
		{
			if (string.IsNullOrEmpty(t.text) || shown++ >= 12) continue;
			Mesh tm = t.mesh;
			Renderer tr = t.GetComponent<Renderer>();
			Debug.Log("[PortDebug]   tmp " + t.name + " text='" + t.text + "' font=" + (t.font ? t.font.name : "null")
				+ " size=" + t.fontSize + " color=" + t.color + " verts=" + (tm ? tm.vertexCount : -1)
				+ " v0=" + (tm && tm.vertexCount > 0 ? tm.vertices[0].ToString("F3") : "-")
				+ " uv1=" + (tm && tm.uv2.Length > 0 ? tm.uv2[0].ToString("F3") : "-")
				+ " col0=" + (tm && tm.colors32.Length > 0 ? tm.colors32[0].ToString() : "-")
				+ " bounds=" + (tm ? tm.bounds.ToString() : "-") + " enabled=" + (tr ? tr.enabled : false)
				+ " mat=" + (tr && tr.sharedMaterial ? tr.sharedMaterial.name + " ratioA=" + tr.sharedMaterial.GetFloat("_ScaleRatioA") + " grad=" + tr.sharedMaterial.GetFloat("_GradientScale") : "null"));
		}
		// 1.5.5: every greenish text (tournament text cut under "VS"), with its path and where each camera puts it (viewport y < 0 = below the screen)
		foreach (TMPro.TMP_Text t in FindObjectsOfType<TMPro.TMP_Text>())
		{
			Color c = t.color;
			Renderer tr = t.GetComponent<Renderer>();
			// round 13: no tournament text has a green vertex colour; LocalizedText.customColor tints the font material's face/outline instead
			if (tr != null && tr.sharedMaterial != null && tr.sharedMaterial.HasProperty("_FaceColor")) c *= tr.sharedMaterial.GetColor("_FaceColor");
			Color o = tr != null && tr.sharedMaterial != null && tr.sharedMaterial.HasProperty("_OutlineColor") ? tr.sharedMaterial.GetColor("_OutlineColor") : Color.black;
			if (string.IsNullOrEmpty(t.text) || tr == null || !((c.g > c.r + 0.15f && c.g > c.b + 0.15f) || (o.g > o.r + 0.15f && o.g > o.b + 0.15f))) continue;
			string where = "";
			foreach (Camera cam in Camera.allCameras)
			{
				if ((cam.cullingMask & (1 << t.gameObject.layer)) == 0) continue;
				Vector3 lo = cam.WorldToViewportPoint(tr.bounds.min), hi = cam.WorldToViewportPoint(tr.bounds.max);
				where += " " + cam.name + ":y" + lo.y.ToString("F2") + ".." + hi.y.ToString("F2") + " x" + lo.x.ToString("F2") + ".." + hi.x.ToString("F2");
			}
			Debug.Log("[PortDebug] green " + Path(t.transform) + " text='" + t.text + "' color=" + c + " enabled=" + tr.enabled + " bounds=" + tr.bounds + where);
		}
		ScreenCapture.CaptureScreenshot("portdebug-" + sceneName + ".png");
	}

	// Fraction of the camera's viewport covered by the screen-space rectangle of a world AABB.
	private static float ScreenArea(Camera c, Bounds b)
	{
		Vector3 mn = b.min, mx = b.max;
		float x0 = 1, y0 = 1, x1 = 0, y1 = 0;
		for (int i = 0; i < 8; i++)
		{
			Vector3 p = c.WorldToViewportPoint(new Vector3((i & 1) == 0 ? mn.x : mx.x, (i & 2) == 0 ? mn.y : mx.y, (i & 4) == 0 ? mn.z : mx.z));
			if (p.z < 0) return 0;
			x0 = Mathf.Min(x0, p.x); y0 = Mathf.Min(y0, p.y); x1 = Mathf.Max(x1, p.x); y1 = Mathf.Max(y1, p.y);
		}
		return Mathf.Max(0, Mathf.Min(1, x1) - Mathf.Max(0, x0)) * Mathf.Max(0, Mathf.Min(1, y1) - Mathf.Max(0, y0));
	}

	private static string Path(Transform t)
	{
		return t.parent == null ? t.name : Path(t.parent) + "/" + t.name;
	}
}
