using TMPro;
using UnityEngine;

// Port-only: after the Display screen applies a new window size or mode, ask whether to keep it. REVERT, or no answer
// in 15 s, brings the previous one back, so a size the monitor cannot show never leaves the player stuck.
// Built from the Game Link popup (its own camera, so it works in every scene) and kept across the scene reload an
// orientation flip causes.
public class PortResolutionConfirm : MonoBehaviour
{
	private const float Seconds = 15f;

	private static PortResolutionConfirm current;

	private int prevWidth;
	private int prevHeight;
	private bool prevFullScreen;
	private float endTime;
	private TextMeshPro message;

	public static void Show(int prevWidth, int prevHeight, bool prevFullScreen)
	{
		Close();
		GameObject go = Instantiate(Resources.Load<GameObject>("Prefabs/GUI/GameLinkPopupDialog"), new Vector3(3600f, 0f, 0f), Quaternion.identity);
		go.name = "@PortResolutionConfirm";
		DontDestroyOnLoad(go);
		// The APK's copy of the prefab still has the Game Link script; its OK handler would pool this object.
		GameLinkPopupDialog link = go.GetComponent<GameLinkPopupDialog>();
		if (link != null)
		{
			DestroyImmediate(link);
		}
		PortResolutionConfirm c = go.AddComponent<PortResolutionConfirm>();
		c.prevWidth = prevWidth;
		c.prevHeight = prevHeight;
		c.prevFullScreen = prevFullScreen;
		c.endTime = Time.unscaledTime + Seconds;
		current = c;

		Transform keep = null;
		float panel = 0f; // widest "Backing" = the popup's own panel (the button has a small one)
		// CJK glyphs blur when shrunk (画面設定 smudged): only Latin/Cyrillic texts get smaller to fit.
		bool cjk = Language.CurrentLanguage() == LanguageCode.JA || Language.CurrentLanguage() == LanguageCode.KO;
		float shrink = cjk ? 1f : 0.85f;
		foreach (Transform t in go.GetComponentsInChildren<Transform>(true))
		{
			switch (t.name)
			{
			case "Tint":
				// the dim was phone-sized: grow it to cover any window shape, about its own center
				Renderer r = t.GetComponent<Renderer>();
				Vector3 center = r.bounds.center;
				t.localScale *= 8f;
				t.position += center - r.bounds.center;
				break;
			case "Title": Label(t, Language.Get("PORT_RES_TITLE")).fontSize *= shrink; break;
			case "Message": c.message = Label(t, ""); c.message.fontSize *= shrink; break;
			case "OkButton": keep = t; break;
			case "Backing": panel = Mathf.Max(panel, t.GetComponent<Renderer>().bounds.size.x); break;
			}
		}
		Transform revert = Instantiate(keep.gameObject, keep.parent).transform;
		revert.name = "RevertButton";
		TextMeshPro keepText = Label(keep.Find("Text"), Language.Get("PORT_RES_KEEP"));
		TextMeshPro revertText = Label(revert.Find("Text"), Language.Get("PORT_RES_REVERT"));
		// Two buttons side by side where the one OK button was, spaced by their (smaller) labels so they never touch.
		// at least an icon and a half apart: TMP under-measures fallback (CJK) glyphs
		float widest = keep.GetComponentInChildren<Renderer>().bounds.size.x * 1.7f;
		foreach (TextMeshPro l in new[] { keepText, revertText })
		{
			l.fontSize *= 0.65f;
			l.enableWordWrapping = false;
			widest = Mathf.Max(widest, l.GetPreferredValues(l.text).x * l.transform.lossyScale.x);
		}
		// long labels (RU "ОТМЕНИТЬ") must still end inside the panel: outer edge at 1.05 * widest from center
		float fit = panel * 0.43f;
		if (widest > fit)
		{
			foreach (TextMeshPro l in new[] { keepText, revertText }) l.fontSize *= fit / widest;
			widest = fit;
		}
		foreach (Transform b in new[] { keep, revert })
		{
			BoxCollider2D box = b.GetComponent<BoxCollider2D>();
			if (box != null)
			{
				box.size = new Vector2(Mathf.Max(box.size.x, widest * 1.1f / b.lossyScale.x), box.size.y); // the whole word is clickable
			}
		}
		Vector3 mid = keep.position;
		keep.position = mid - new Vector3(widest * 0.55f, 0f, 0f);
		revert.position = mid + new Vector3(widest * 0.55f, 0f, 0f);
		keep.GetComponent<tk2dUIItem>().OnClick += Close;
		revert.GetComponent<tk2dUIItem>().OnClick += c.Revert;
		c.UpdateMessage();
	}

	private static TextMeshPro Label(Transform t, string text)
	{
		TextMeshPro tmp = t.GetComponent<TextMeshPro>();
		LocalizedText lt = tmp.GetComponent<LocalizedText>();
		if (lt != null)
		{
			lt.ignoreKey = true; // keep the per-language font, show our text instead of its key
		}
		tmp.text = text;
		return tmp;
	}

	private static void Close()
	{
		if (current != null)
		{
			Destroy(current.gameObject);
			current = null;
		}
	}

	private void Revert()
	{
		Screen.SetResolution(prevWidth, prevHeight, prevFullScreen);
		Close();
	}

	private void UpdateMessage()
	{
		message.text = string.Format(Language.Get("PORT_RES_MESSAGE"), Mathf.Max(0, Mathf.CeilToInt(endTime - Time.unscaledTime)));
	}

	private void Update()
	{
		if (Time.unscaledTime >= endTime)
		{
			Revert();
			return;
		}
		UpdateMessage();
	}
}
