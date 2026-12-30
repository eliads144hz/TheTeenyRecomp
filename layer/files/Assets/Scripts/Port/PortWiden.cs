using UnityEngine;

// Port-only: the game was laid out for a 384x512 portrait phone. Keeps a phone-width backing (dim, band, ray backdrop)
// covering the whole landscape view, about its own center; portrait keeps the original layout. Sliced/tiled sprites get
// wider dimensions (their art repeats, never stretches), `uniform` art (rays) grows on both axes, flat sprites widen.
// Rechecked every LateUpdate because animators may reset the scale or position.
public class PortWiden : MonoBehaviour
{
	public bool uniform;

	// 1.5.5 (from TT2): extra cover past the view width (1 = just cover); art with a dark outer frame needs more
	public float margin = 1f;

	public float pivotY; // 0 = grow about the centre; e.g. 0.25 keeps a line 25% up from the bottom of the art in place

	private Renderer rend;

	private Camera cam;

	private bool hasSet;

	private Vector3 setScale;

	private Vector3 setPos;

	private Vector3 homePos;

	public static void Cover(Transform t, bool uniform = false)
	{
		if (t == null)
		{
			return;
		}
		PortWiden w = t.GetComponent<PortWiden>();
		if (w == null)
		{
			w = t.gameObject.AddComponent<PortWiden>();
		}
		w.uniform = uniform;
	}

	// Covers every descendant (inactive ones too) whose name is one of names.
	public static void CoverAll(Transform root, bool uniform, params string[] names)
	{
		foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
		{
			if (System.Array.IndexOf(names, t.name) >= 0)
			{
				Cover(t, uniform);
			}
		}
	}

	// 1.5.5 (from TT2): several GUI cameras share layers, so the top one by depth may be looking elsewhere;
	// only a camera whose view holds the sprite's centre may fit it.
	private static bool Sees(Camera c, Renderer r)
	{
		if (r == null)
		{
			return false;
		}
		Vector3 v = c.WorldToViewportPoint(r.bounds.center);
		return v.z > 0f && v.x >= 0f && v.x <= 1f && v.y >= 0f && v.y <= 1f;
	}

	// Port-only: perf (O3): Camera.allCameras allocates a new array on every call; this fills one shared buffer instead (same cameras, same order).
	private static Camera[] camBuf = new Camera[8];

	internal static int Cams(out Camera[] cams)
	{
		if (camBuf.Length < Camera.allCamerasCount)
		{
			camBuf = new Camera[Camera.allCamerasCount * 2];
		}
		cams = camBuf;
		return Camera.GetAllCameras(camBuf);
	}

	private void LateUpdate()
	{
		if (Screen.width <= Screen.height)
		{
			return;
		}
		if (rend == null)
		{
			rend = GetComponent<Renderer>();
		}
		if (rend != null && !rend.enabled)
		{
			return; // hidden (cinema bars wait off screen with the renderer off since round 11): a disabled renderer's bounds pick a wrong camera for good (E3, as TT2 A3 2912c)
		}
		if (cam != null && !cam.isActiveAndEnabled)
		{
			return; // 1.5.5: its camera was switched off; never refit to another scene's camera (TT2: stretched a BlackFade over the elevator)
		}
		if (cam == null)
		{
			Camera[] all;
			int n = Cams(out all); // Port-only: perf (O3)
			for (int i = 0; i < n; i++)
			{
				Camera c = all[i];
				if ((c.cullingMask & (1 << gameObject.layer)) != 0 && Sees(c, rend) && (cam == null || c.depth > cam.depth))
				{
					cam = c;
				}
			}
		}
		if (rend == null || cam == null)
		{
			return;
		}
		// An animator reset only our scale: drop our old recentering shift too, so it never piles up.
		if (hasSet && transform.localPosition == setPos && transform.localScale != setScale)
		{
			transform.localPosition = homePos;
		}
		Bounds b = rend.bounds;
		float depth = Vector3.Dot(b.center - cam.transform.position, cam.transform.forward);
		float left = cam.ViewportToWorldPoint(new Vector3(0f, 0.5f, depth)).x;
		float right = cam.ViewportToWorldPoint(new Vector3(1f, 0.5f, depth)).x;
		float need = margin * 2.04f * Mathf.Max(b.center.x - left, right - b.center.x);
		if (b.size.x <= 0.01f || b.size.x >= need)
		{
			return;
		}
		float k = need / b.size.x;
		if (k > 8f)
		{
			if (debug && !warned) { warned = true; Debug.LogWarning("[PortWiden] " + name + " would grow x" + k + ": skipped"); }
			return; // Port-only (F3 f8): sanity stop, no backdrop needs 8x; a bad measure must never multiply a sprite every frame
		}
		homePos = transform.localPosition;
		tk2dTiledSprite tiled = GetComponent<tk2dTiledSprite>();
		tk2dSlicedSprite sliced = GetComponent<tk2dSlicedSprite>();
		if (tiled != null)
		{
			tiled.dimensions = new Vector2(tiled.dimensions.x * k, tiled.dimensions.y);
			ShiftGrown(tiled.anchor, b.size.x * (k - 1f));
			return;
		}
		else if (sliced != null)
		{
			sliced.dimensions = new Vector2(sliced.dimensions.x * k, sliced.dimensions.y);
			ShiftGrown(sliced.anchor, b.size.x * (k - 1f));
			return; // centre anchors grow evenly about their own pivot: no world-space recentring (TT2: a parent scaled 0 -> 1 in y threw the band away)
		}
		else
		{
			transform.localScale = Vector3.Scale(transform.localScale, new Vector3(k, uniform ? k : 1f, 1f));
		}
		Vector3 c2 = rend.bounds.center;
		// y only for uniform art (as before) or a tilted sprite, whose centre moves in y when widened
		bool tilted = Quaternion.Angle(transform.rotation, Quaternion.identity) > 0.5f;
		transform.position += new Vector3(b.center.x - c2.x, (uniform || tilted ? b.center.y - c2.y : 0f) + pivotY * (rend.bounds.size.y - b.size.y), 0f);
		MarkSet();
	}

	private static readonly bool debug = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-portdebug") >= 0;
	private bool warned;

	// Port-only (F3 f8): a sliced/tiled sprite anchored left or right grows to one side; shift it back by that known growth.
	// rend.bounds read right after the resize could still hold the old box (PreBattle Roulette_backing/Tint, LowerLeft:
	// shift 0, centre drifted right, never fit, width multiplied every frame and 63-125 "abnormal mesh bounds" per spin).
	private void ShiftGrown(tk2dBaseSprite.Anchor a, float grown)
	{
		if (!CentreX(a))
		{
			bool left = a == tk2dBaseSprite.Anchor.LowerLeft || a == tk2dBaseSprite.Anchor.MiddleLeft || a == tk2dBaseSprite.Anchor.UpperLeft;
			transform.position += new Vector3((left ? -0.5f : 0.5f) * grown * Mathf.Sign(transform.lossyScale.x), 0f, 0f); // flipped parent: grows the other way
		}
		MarkSet();
	}

	private void MarkSet()
	{
		setScale = transform.localScale;
		setPos = transform.localPosition;
		hasSet = true;
	}

	private static bool CentreX(tk2dBaseSprite.Anchor a)
	{
		return a == tk2dBaseSprite.Anchor.LowerCenter || a == tk2dBaseSprite.Anchor.MiddleCenter || a == tk2dBaseSprite.Anchor.UpperCenter;
	}
}
