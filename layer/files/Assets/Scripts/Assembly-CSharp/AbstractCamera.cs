using DG.Tweening;
using UnityEngine;

public class AbstractCamera : MonoBehaviour
{
	public tk2dSprite whiteFade;

	public Transform centerAnchor;

	private Transform _background;

	private static AbstractCamera _instance;

	public Camera camera { get; private set; }

	public static AbstractCamera instance
	{
		get
		{
			return _instance;
		}
	}

	private void Awake()
	{
		_instance = this;
		camera = GetComponent<Camera>();
		whiteFade.gameObject.SetActive(false);
		PortWiden.Cover(whiteFade.transform); // Port-only: the flash covered the 384-wide phone view only
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	public void Show(Object background)
	{
		ObjectPool.instance.AddType((GameObject)background, 1);
		_background = ObjectPool.GetObject(background.name, Vector3.zero, true).transform;
		camera.enabled = true;
		whiteFade.color = Color.white;
		whiteFade.gameObject.SetActive(true);
		DOTween.ToAlpha(() => whiteFade.color, delegate(Color x)
		{
			whiteFade.color = x;
		}, 0f, 0.2f).SetEase(Ease.InSine);
		_background.parent = centerAnchor;
		_background.localPosition = Vector3.zero;
		_background.gameObject.SetActive(true);
		PortCover(); // Port-only
	}

	// Port-only (1.5.5; TT2 2812i rule: widest sprite for the whole backdrop, full-height plates alone): the abstract backdrops (heroic pose "SO HEROIC", mind control...) were
	// drawn ~545 wide for the phone; at 4:3/16:9/21:9 the sides showed black or the battle. Scale the whole backdrop uniformly
	// about the centre anchor until its widest sprite covers the view (never stretched). Pooled, so reset to 1 each time.
	private void PortCover()
	{
		_background.localScale = Vector3.one;
		foreach (Transform t in _background.GetComponentsInChildren<Transform>(true))
		{
			Vector3 baseScale;
			if (portPlateBase.TryGetValue(t, out baseScale)) t.localScale = baseScale; // pooled: undo last show's plate fit
		}
		if (Screen.width <= Screen.height)
		{
			return;
		}
		// 1) the whole backdrop, uniformly about the anchor, by its widest sprite (passes Heroic Pose, mind control, raspberry at 4:3-21:9).
		Renderer widest = null;
		foreach (Renderer r in _background.GetComponentsInChildren<Renderer>())
		{
			if (!(r is ParticleSystemRenderer) && (widest == null || r.bounds.size.x > widest.bounds.size.x)) widest = r;
		}
		if (widest == null) return;
		float k = PortSideFactor(widest.bounds, centerAnchor.position.x);
		if (k > 1f) _background.localScale = new Vector3(k, k, 1f);
		// 2) a flat plate that fills the height but not the width (WonderTwins_BG "bg" behind its spikes) grows alone about its own pivot,
		// so the rest keeps the framing (scaling everything until that plate covered pushed the rings off screen, A3 2812h).
		foreach (Renderer r in _background.GetComponentsInChildren<Renderer>())
		{
			if (r is ParticleSystemRenderer || r == widest) continue;
			Bounds b = r.bounds;
			Vector3 lo = camera.WorldToViewportPoint(new Vector3(b.center.x, b.min.y, b.center.z));
			Vector3 hi = camera.WorldToViewportPoint(new Vector3(b.center.x, b.max.y, b.center.z));
			if (lo.z <= camera.nearClipPlane || lo.y > 0.02f || hi.y < 0.98f) continue;
			float kr = PortSideFactor(b, r.transform.position.x);
			if (kr <= 1f) continue;
			kr *= 1.15f; // the plate art ends inside its quad (TT2 A3 2812i); after the check so covering plates keep size
			if (!portPlateBase.ContainsKey(r.transform)) portPlateBase[r.transform] = r.transform.localScale;
			r.transform.localScale = Vector3.Scale(r.transform.localScale, new Vector3(kr, kr, 1f));
		}
		if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-portdebug") >= 0) Debug.Log("[PortCover] " + _background.name + " " + Screen.width + "x" + Screen.height + " k=" + k); // Port-only test log
	}

	private static readonly System.Collections.Generic.Dictionary<Transform, Vector3> portPlateBase = new System.Collections.Generic.Dictionary<Transform, Vector3>();

	// Port-only: uniform factor about pivot x so bounds b reach both view sides at their depth (one side only when it spans the pivot), x1.02, max 4.
	private float PortSideFactor(Bounds b, float pivot)
	{
		float depth = Vector3.Dot(b.center - camera.transform.position, camera.transform.forward);
		if (depth <= camera.nearClipPlane) return 1f;
		float left = camera.ViewportToWorldPoint(new Vector3(0f, 0.5f, depth)).x;
		float right = camera.ViewportToWorldPoint(new Vector3(1f, 0.5f, depth)).x;
		float k = 1f;
		if (b.min.x < pivot && b.min.x > left) k = Mathf.Max(k, (pivot - left) / (pivot - b.min.x));
		if (b.max.x > pivot && b.max.x < right) k = Mathf.Max(k, (right - pivot) / (b.max.x - pivot));
		return k > 1f ? Mathf.Min(k * 1.02f, 4f) : 1f;
	}

	public void Hide()
	{
		camera.enabled = false;
		_background.gameObject.SetActive(false);
		whiteFade.gameObject.SetActive(false);
		ObjectPool.PoolObject(_background.gameObject, false);
		_background = null;
	}
}
