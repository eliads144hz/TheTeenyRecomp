using UnityEngine;

// Port-only: the game was laid out for a 384x512 portrait phone. Keeps a phone-width backing (dim, band, ray backdrop)
// covering the whole landscape view, about its own center; portrait keeps the original layout. Sliced/tiled sprites get
// wider dimensions (their art repeats, never stretches), `uniform` art (rays) grows on both axes, flat sprites widen.
// Rechecked every LateUpdate because animators may reset the scale or position.
public class PortWiden : MonoBehaviour
{
	public bool uniform;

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
		if (cam == null || !cam.isActiveAndEnabled)
		{
			cam = null;
			foreach (Camera c in Camera.allCameras)
			{
				if ((c.cullingMask & (1 << gameObject.layer)) != 0 && (cam == null || c.depth > cam.depth))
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
		float need = 2.04f * Mathf.Max(b.center.x - left, right - b.center.x);
		if (b.size.x <= 0.01f || b.size.x >= need)
		{
			return;
		}
		float k = need / b.size.x;
		homePos = transform.localPosition;
		tk2dTiledSprite tiled = GetComponent<tk2dTiledSprite>();
		tk2dSlicedSprite sliced = GetComponent<tk2dSlicedSprite>();
		if (tiled != null)
		{
			tiled.dimensions = new Vector2(tiled.dimensions.x * k, tiled.dimensions.y);
		}
		else if (sliced != null)
		{
			sliced.dimensions = new Vector2(sliced.dimensions.x * k, sliced.dimensions.y);
		}
		else
		{
			transform.localScale = Vector3.Scale(transform.localScale, new Vector3(k, uniform ? k : 1f, 1f));
		}
		Vector3 c2 = rend.bounds.center;
		transform.position += new Vector3(b.center.x - c2.x, uniform ? b.center.y - c2.y : 0f, 0f);
		setScale = transform.localScale;
		setPos = transform.localPosition;
		hasSet = true;
	}
}
