using System;
using System.Collections.Generic;
using System.Reflection;
using TMPro;
using UnityEngine;

// Port-only (1.5.5, from TT2 PortControls): the "Controles" page, third page of PortDisplaySettings (after Tela and Gráficos).
// One row per action of the PortKeys / PortBattleKeys tables, with a keyboard/mouse slot and a pad slot: click a slot, then press
// the new key or pad button. The left mouse button and Esc are never bound (they click and go back everywhere); Esc cancels.
// Changing a slot replaces every keyboard (or every pad) entry of that action and keeps the other kind.
// Saved as PlayerPrefs PORT_BIND_<field> = comma-separated KeyCode names (same scheme as TT2); "Padrão" restores the built-in tables.
// TT1 differences: no accessory/battery buttons, and Grab/Rotate are not used by TT1, so those rows are left out.
// shortcut: no conflict check (two actions may share a key, as the defaults already do with pad X); add one if players ask.
public class PortControls : MonoBehaviour
{
	private class Bind
	{
		public string label, suffix, id;
		public FieldInfo field;
		public int index = -1; // AbilityKeys row
		public string fixedKey, fixedPad; // shown instead of a slot that cannot be rebound

		public KeyCode[] Get()
		{
			object v = field.GetValue(null);
			return index < 0 ? (KeyCode[])v : ((KeyCode[][])v)[index];
		}

		public void Set(KeyCode[] keys)
		{
			if (index < 0) field.SetValue(null, keys);
			else ((KeyCode[][])field.GetValue(null))[index] = keys;
		}
	}

	private const int PerPage = 4; // 13 city rows + 8 battle rows; a new page starts at the battle section, so no page mixes the two
	private static List<Bind> binds;
	private static readonly Dictionary<string, KeyCode[]> defaults = new Dictionary<string, KeyCode[]>();

	private readonly List<GameObject> pages = new List<GameObject>();
	private readonly Dictionary<Bind, TextMeshPro[]> slotText = new Dictionary<Bind, TextMeshPro[]>();
	private readonly List<KeyValuePair<TextMeshPro, Bind>> labels = new List<KeyValuePair<TextMeshPro, Bind>>();
	private TextMeshPro sectionText, keyHead, padHead, defaultsText;
	private int page;
	private readonly List<int> pageFirst = new List<int>(); // index of each page's first bind
	private Bind capture;
	private bool capturePad;
	private int captureFrame;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Boot()
	{
		Load();
		CheckPad(); // DirectInput profile (TT2 d5)
	}

	// DirectInput (PlayStation) profile, from TT2: legacy Input reads a DS4/DualSense without Steam in another button/axis order,
	// so the built-in pad codes are remapped by position and the d-pad/right stick use the "...DI" axes. A saved PORT_BIND_ wins.
	// shortcut: with an Xbox and a PlayStation pad both connected the PlayStation order wins (JoystickButtonN reads every pad).
	internal static bool PlayStation;
	private static string padKey;
	private static float padCheckAt;
	private static readonly int[] diButton = { 1, 2, 0, 3, 4, 5, 8, 9, 10, 11 }; // Xbox A, B, X, Y, LB, RB, View, Menu, L3, R3 -> DS4 DirectInput
	private static readonly string[] psNames = { "Square", "Cross", "Circle", "Triangle", "L1", "R1", "L2", "R2", "Share", "Options", "L3", "R3", "PS", "Touchpad" };

	internal static bool IsPlayStation(string name)
	{
		if (string.IsNullOrEmpty(name)) return false;
		string n = name.ToLowerInvariant();
		return n.Contains("wireless controller") || n.Contains("dualsense") || n.Contains("dualshock") || n.Contains("ps4") || n.Contains("ps5");
	}

	// Called at boot and once a second by PortKeyMove; acts only when the connected pad names change.
	internal static void CheckPad()
	{
		if (Time.unscaledTime < padCheckAt) return;
		padCheckAt = Time.unscaledTime + 1f;
		string[] names = Input.GetJoystickNames();
		string key = string.Join("|", names);
		if (key == padKey) return;
		padKey = key;
		bool ps = false;
		foreach (string n in names) ps |= IsPlayStation(n);
		if (ps == PlayStation) return;
		PlayStation = ps;
		Debug.Log("[Port] pad profile: " + (ps ? "PlayStation (DirectInput)" : "Xbox (XInput)"));
		foreach (Bind b in Binds())
		{
			if (defaults.ContainsKey(b.id) && !Apply(b)) b.Set(Profiled(defaults[b.id]));
		}
		string di = ps ? "DI" : "";
		PortKeys.PadAxesX = new[] { "PortPadX", "PortDpadX" + di };
		PortKeys.PadAxesY = new[] { "PortPadY", "PortDpadY" + di };
		PortKeys.RotateAxis = "PortPadRX" + di;
	}

	// The built-in defaults (Xbox order) in the active profile's order.
	private static KeyCode[] Profiled(KeyCode[] keys)
	{
		KeyCode[] r = (KeyCode[])keys.Clone();
		if (!PlayStation) return r;
		for (int i = 0; i < r.Length; i++)
		{
			int n = r[i] - KeyCode.JoystickButton0;
			if (n >= 0 && n < diButton.Length) r[i] = KeyCode.JoystickButton0 + diButton[n];
		}
		return r;
	}

	// Pad names for the "Controller found" line, with the profile tag; "-" when none (PortDisplaySettings' contract).
	internal static string PadNames()
	{
		List<string> names = new List<string>();
		foreach (string n in Input.GetJoystickNames()) if (!string.IsNullOrEmpty(n)) names.Add(n.Trim() + (IsPlayStation(n) ? " (" + Language.Get("PORT_CTRL_PS_LAYOUT") + ")" : ""));
		return names.Count == 0 ? "-" : string.Join(", ", names.ToArray());
	}

	private static List<Bind> Binds()
	{
		if (binds != null) return binds;
		string stick = "PORT_CTRL_STICK";
		binds = new List<Bind>
		{
			B("PORT_CTRL_MOVE", " ^", typeof(PortKeys), "Up", padFixed: stick),
			B("PORT_CTRL_MOVE", " v", typeof(PortKeys), "Down", padFixed: stick),
			B("PORT_CTRL_MOVE", " <", typeof(PortKeys), "Left", padFixed: stick),
			B("PORT_CTRL_MOVE", " >", typeof(PortKeys), "Right", padFixed: stick),
			B("PORT_CTRL_CONFIRM", "", typeof(PortKeys), "Confirm"),
			B("PORT_CTRL_BACK", "", typeof(PortKeys), "Back"),
			B("PORT_CTRL_PAUSE", "", typeof(PortKeys), "Pause", keyFixed: "Esc"),
			B("PORT_CTRL_HUD", "", typeof(PortKeys), "Focus"),
			B("PORT_CTRL_PAGE", " <", typeof(PortKeys), "PagePrev"),
			B("PORT_CTRL_PAGE", " >", typeof(PortKeys), "PageNext"),
			B("PORT_CTRL_MAP", "", typeof(PortKeys), "Map"),
			B("PORT_CTRL_INFO", "", typeof(PortKeys), "Info"),
			B("PORT_CTRL_GRAB", "", typeof(PortKeys), "Grab"), // round 20: pad grab and drop (PortMenuNav)
			B("PORT_CTRL_ABILITIES", " 1", typeof(PortBattleKeys), "AbilityKeys", 0),
			B("PORT_CTRL_ABILITIES", " 2", typeof(PortBattleKeys), "AbilityKeys", 1),
			B("PORT_CTRL_ABILITIES", " 3", typeof(PortBattleKeys), "AbilityKeys", 2),
			B("PORT_CTRL_ABILITIES", " 4", typeof(PortBattleKeys), "AbilityKeys", 3),
			B("PORT_CTRL_SWITCH", " <", typeof(PortBattleKeys), "PrevFigureKeys"),
			B("PORT_CTRL_SWITCH", " >", typeof(PortBattleKeys), "NextFigureKeys"),
			B("PORT_CTRL_TOFU", "", typeof(PortBattleKeys), "TofuKeys"),
			B("PORT_CTRL_INFO", "", typeof(PortBattleKeys), "InfoKeys")
		};
		binds.RemoveAll(b => b.field == null);
		return binds;
	}

	private static Bind B(string label, string suffix, Type type, string field, int index = -1, string keyFixed = null, string padFixed = null)
	{
		Bind b = new Bind { label = label, suffix = suffix, field = type.GetField(field, BindingFlags.Public | BindingFlags.Static), index = index };
		b.id = field + (index >= 0 ? index.ToString() : "");
		b.fixedKey = keyFixed;
		b.fixedPad = padFixed;
		return b;
	}

	private static bool IsPad(KeyCode k)
	{
		return k >= KeyCode.JoystickButton0 && k <= KeyCode.Joystick8Button19;
	}

	private static void Load()
	{
		foreach (Bind b in Binds())
		{
			if (!defaults.ContainsKey(b.id)) defaults[b.id] = (KeyCode[])b.Get().Clone();
			Apply(b);
		}
	}

	// Loads a saved bind into the active pad profile; false when none is saved.
	// A saved list ending in "PS" was made with the PlayStation profile (older saves have no tag: Xbox order),
	// so its pad codes are moved by position when the other profile is active (TT2 B3 b6: a keyboard-only rebind kept Xbox pad codes on a DS4).
	private static bool Apply(Bind b)
	{
		string saved = PlayerPrefs.GetString("PORT_BIND_" + b.id, null);
		if (string.IsNullOrEmpty(saved)) return false;
		List<KeyCode> keys = new List<KeyCode>();
		bool savedPs = false;
		foreach (string n in saved.Split(','))
		{
			if (n == "PS") { savedPs = true; continue; }
			try { keys.Add((KeyCode)Enum.Parse(typeof(KeyCode), n)); }
			catch (ArgumentException) { } // a name from another Unity version: skip it
		}
		for (int i = 0; i < keys.Count && savedPs != PlayStation; i++)
		{
			int n = keys[i] - KeyCode.JoystickButton0;
			int to = savedPs ? Array.IndexOf(diButton, n) : (n >= 0 && n < diButton.Length ? diButton[n] : -1);
			if (to >= 0) keys[i] = KeyCode.JoystickButton0 + to; // no counterpart (DS4 L2/R2/PS/touchpad): kept as is
		}
		if (keys.Count > 0) b.Set(keys.ToArray());
		return keys.Count > 0;
	}

	private static void Save(Bind b)
	{
		List<string> names = new List<string>();
		foreach (KeyCode k in b.Get()) names.Add(k.ToString());
		if (PlayStation) names.Add("PS"); // profile tag, see Apply
		PlayerPrefs.SetString("PORT_BIND_" + b.id, string.Join(",", names.ToArray()));
		PlayerPrefs.Save();
	}

	// Built inside the Display screen's group (group space: rows at rowY[0..4], arrows at x +-100). Templates: a row arrow,
	// the Apply button and a row text. defaultsPos is where Apply sits; the page hides Apply and shows "Padrão" there.
	public static PortControls Build(Transform group, Transform arrowL, Transform arrowR, Transform button, Vector3 defaultsPos, TextMeshPro text, float[] rowY, float z)
	{
		GameObject panel = new GameObject("PortControls");
		panel.layer = group.gameObject.layer;
		panel.transform.SetParent(group, false);
		PortControls pc = panel.AddComponent<PortControls>();

		// header row: "< CIDADE E MENUS 1/3 >" over the label column, then the two column titles
		float hy = rowY[0];
		pc.Arrow(arrowL, panel.transform, new Vector3(-125f, hy, arrowL.localPosition.z), () => pc.Page(-1));
		pc.Arrow(arrowR, panel.transform, new Vector3(-35f, hy, arrowR.localPosition.z), () => pc.Page(1));
		pc.sectionText = Text(text, panel.transform, new Vector3(-80f, hy, z), 64f, TextAlignmentOptions.Center);
		pc.keyHead = Text(text, panel.transform, new Vector3(5f, hy, z), 76f, TextAlignmentOptions.Center);
		pc.padHead = Text(text, panel.transform, new Vector3(85f, hy, z), 76f, TextAlignmentOptions.Center);

		List<Bind> all = Binds();
		int row = 0;
		for (int i = 0; i < all.Count; i++)
		{
			bool newSection = i > 0 && all[i].field.DeclaringType != all[i - 1].field.DeclaringType;
			if (i == 0 || newSection || row == PerPage)
			{
				row = 0;
				pc.pageFirst.Add(i);
				GameObject p = new GameObject("Page" + pc.pages.Count);
				p.layer = panel.layer;
				p.transform.SetParent(panel.transform, false);
				pc.pages.Add(p);
			}
			Bind b = all[i];
			Transform parent = pc.pages[pc.pages.Count - 1].transform;
			float y = rowY[1 + row++];
			pc.labels.Add(new KeyValuePair<TextMeshPro, Bind>(Text(text, parent, new Vector3(-80f, y, z), 100f, TextAlignmentOptions.Left), b));
			TextMeshPro[] slots = new TextMeshPro[2];
			for (int s = 0; s < 2; s++)
			{
				bool pad = s == 1;
				Vector3 pos = new Vector3(pad ? 85f : 5f, y, button.localPosition.z);
				if ((pad ? b.fixedPad : b.fixedKey) == null)
				{
					Transform btn = UnityEngine.Object.Instantiate(button.gameObject, parent).transform;
					btn.name = "PortBind" + b.id + (pad ? "Pad" : "Key");
					btn.gameObject.SetActive(true);
					btn.localPosition = pos;
					btn.localScale = button.localScale * 0.45f;
					PortDisplaySettings.Click(btn, () => pc.StartCapture(b, pad));
					slots[s] = PortDisplaySettings.Text(btn);
					slots[s].enableWordWrapping = false;
					slots[s].enableAutoSizing = true;
					slots[s].fontSizeMin = 4f;
					slots[s].fontSizeMax = slots[s].fontSize;
				}
				else
				{
					slots[s] = Text(text, parent, new Vector3(pos.x, y, z), 76f, TextAlignmentOptions.Center);
				}
			}
			pc.slotText[b] = slots;
		}

		Transform def = UnityEngine.Object.Instantiate(button.gameObject, panel.transform).transform;
		def.name = "PortBindDefaults";
		def.gameObject.SetActive(true);
		def.localPosition = defaultsPos;
		PortDisplaySettings.Click(def, pc.ResetAll);
		pc.defaultsText = PortDisplaySettings.Text(def);
		pc.Page(0);
		return pc;
	}

	private void Arrow(Transform template, Transform parent, Vector3 pos, Action a)
	{
		Transform t = UnityEngine.Object.Instantiate(template.gameObject, parent).transform;
		t.gameObject.SetActive(true);
		t.localPosition = pos;
		t.localScale = template.localScale * 0.6f;
		PortDisplaySettings.Click(t, a);
	}

	// A small copy of a row text (as PortDisplaySettings' pad line): a row text is 0.8 x 1.3 in group space.
	private static TextMeshPro Text(TextMeshPro template, Transform parent, Vector3 pos, float width, TextAlignmentOptions align)
	{
		TextMeshPro t = UnityEngine.Object.Instantiate(template.gameObject, parent).GetComponent<TextMeshPro>();
		t.gameObject.SetActive(true);
		t.transform.localPosition = pos;
		t.transform.localScale = new Vector3(0.5f, 0.65f, 1f);
		t.rectTransform.sizeDelta = new Vector2(width * 2f, t.rectTransform.sizeDelta.y); // width in group units / x scale
		t.enableWordWrapping = false;
		t.enableAutoSizing = true;
		t.fontSizeMin = 4f;
		t.fontSizeMax = template.fontSize;
		t.alignment = align;
		return t;
	}

	private void Page(int step)
	{
		CancelCapture();
		page = (page + step + pages.Count) % pages.Count;
		for (int i = 0; i < pages.Count; i++) pages[i].SetActive(i == page);
		Refresh();
	}

	// Xbox-layout names on Windows (PortKeys header); other pads report the same JoystickButton numbers.
	private static readonly string[] padNames = { "A", "B", "X", "Y", "LB", "RB", "View", "Menu", "L3", "R3" };

	private static string KeyName(KeyCode k)
	{
		if (IsPad(k))
		{
			int n = ((int)k - (int)KeyCode.JoystickButton0) % 20; // JoystickNButtonM repeats every 20 codes
			if (PlayStation) return n < psNames.Length ? psNames[n] : "Btn" + n; // TT2: every pad label follows the active profile
			return n < padNames.Length ? padNames[n] : "Btn" + n;
		}
		string s = k.ToString();
		if (s.StartsWith("Alpha")) return s.Substring(5);
		if (s.StartsWith("Keypad")) return "Num" + s.Substring(6);
		if (s.EndsWith("Arrow")) return s.Substring(0, s.Length - 5);
		if (k == KeyCode.Return) return "Enter";
		if (s.StartsWith("Mouse")) return "M" + s.Substring(5);
		return s;
	}

	private static string SlotLabel(KeyCode[] keys, bool pad)
	{
		List<string> part = new List<string>();
		foreach (KeyCode k in keys) if (IsPad(k) == pad && part.Count < 2 && !part.Contains(KeyName(k))) part.Add(KeyName(k));
		return part.Count == 0 ? "-" : string.Join(" / ", part.ToArray());
	}

	// Also called by PortDisplaySettings when the page is shown (language may have changed).
	public void Refresh()
	{
		Bind first = Binds()[pageFirst[page]];
		sectionText.text = Language.Get(first.field.DeclaringType == typeof(PortBattleKeys) ? "PORT_CTRL_BATTLE" : "PORT_CTRL_CITY") + " " + (page + 1) + "/" + pages.Count;
		keyHead.text = Language.Get("PORT_CTRL_KEYBOARD");
		padHead.text = Language.Get("PORT_CTRL_PADCOL");
		defaultsText.text = Language.Get("PORT_CTRL_DEFAULTS");
		foreach (KeyValuePair<TextMeshPro, Bind> kv in labels) kv.Key.text = Language.Get(kv.Value.label) + kv.Value.suffix;
		foreach (KeyValuePair<Bind, TextMeshPro[]> kv in slotText)
		{
			for (int s = 0; s < 2; s++)
			{
				bool pad = s == 1;
				string fixedText = pad ? kv.Key.fixedPad : kv.Key.fixedKey;
				if (fixedText != null) kv.Value[s].text = pad ? Language.Get(fixedText) : fixedText;
				else kv.Value[s].text = kv.Key == capture && capturePad == pad ? Language.Get("PORT_CTRL_PRESS") : SlotLabel(kv.Key.Get(), pad);
			}
		}
	}

	private void StartCapture(Bind b, bool pad)
	{
		capture = b;
		capturePad = pad;
		captureFrame = Time.frameCount;
		PortKeys.Suspended = true; // menu keys (and Esc in AndroidBackListener) must not act on the key being bound
		Refresh();
	}

	private void CancelCapture()
	{
		if (capture == null) return;
		capture = null;
		PortKeys.ResumeNextFrame();
		Refresh();
	}

	private void ResetAll()
	{
		CancelCapture();
		foreach (Bind b in Binds())
		{
			if (!defaults.ContainsKey(b.id)) continue;
			b.Set(Profiled(defaults[b.id])); // defaults of the active pad profile
			PlayerPrefs.DeleteKey("PORT_BIND_" + b.id);
		}
		PlayerPrefs.Save();
		Refresh();
	}

	private void OnDisable()
	{
		CancelCapture();
	}

	private void Update()
	{
		if (capture == null || Time.frameCount <= captureFrame) return;
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			CancelCapture();
			return;
		}
		KeyCode hit = KeyCode.None;
		foreach (KeyCode k in allCodes)
		{
			if (Input.GetKeyDown(k)) { hit = k; break; }
		}
		if (hit == KeyCode.None || hit == KeyCode.Escape || hit == KeyCode.Mouse0) return;
		if (capturePad != IsPad(hit)) return; // the keyboard slot only takes keys/mouse buttons, the pad slot only pad buttons
		if (capturePad && hit > KeyCode.JoystickButton19) return; // Joystick1Button0... twins of the "any pad" codes
		List<KeyCode> keys = new List<KeyCode>();
		foreach (KeyCode k in capture.Get()) if (IsPad(k) != capturePad) keys.Add(k);
		keys.Insert(capturePad ? keys.Count : 0, hit);
		capture.Set(keys.ToArray());
		Save(capture);
		CancelCapture();
	}

	private static readonly KeyCode[] allCodes = (KeyCode[])Enum.GetValues(typeof(KeyCode));
}
