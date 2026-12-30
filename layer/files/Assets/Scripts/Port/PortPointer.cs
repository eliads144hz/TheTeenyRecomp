using System.Collections.Generic;
using TouchScript;
using TouchScript.InputSources;
using UnityEngine;

// Port-only: the single pointer the game's own InputHelper reads on PC (the Android build only read Input.touches,
// so swipes never fired with a mouse). Real mouse by default; under -portdebug, test scripts can queue fake input
// (taps, drags, held keys) through <Data>/portdebug-input.req, so tests never touch the user's real cursor.
public static class PortPointer
{
	public static bool Down, Held, Up, Fake;
	public static Vector2 Pos;
	public static Vector2 FakeKeys; // x: -1 A/left .. +1 D/right, y: -1 S/down .. +1 W/up

	private static int frame = -1;
	private static readonly Queue<string> commands = new Queue<string>();
	private static string current;
	private static int step, steps;
	private static Vector2 from, to;
	private static float t0, holdSec, totalSec; // "holddrag" runs on unscaled time, so any frame rate holds as long (TT2)
	private const float DragSec = 0.2f;

	// Drop-in replacements for Input.GetMouseButton*(0) / Input.mousePosition (used by tk2dUIManager).
	public static bool MouseDown() { Sample(); return Down; }
	public static bool MouseHeld() { Sample(); return Down || Held; }
	public static bool MouseUp() { Sample(); return Up; }
	public static Vector3 MousePos() { Sample(); return Pos; }

	public static void Enqueue(string line)
	{
		if (!string.IsNullOrEmpty(line.Trim())) commands.Enqueue(line.Trim());
	}

	public static void Sample()
	{
		if (frame == Time.frameCount) return;
		frame = Time.frameCount;
		Down = Held = Up = false;
		if (current == null && commands.Count > 0)
		{
			string cmd = commands.Dequeue();
			try { Start(cmd); }
			catch (System.Exception) { current = null; Debug.LogWarning("[PortInput] ignored malformed command: " + cmd); } // Port-only (from TT2): a typo in a debug command must not throw every frame
		}
		if (current == null)
		{
			Fake = false;
			FakeKeys = Vector2.zero;
			Down = Input.GetMouseButtonDown(0);
			Up = Input.GetMouseButtonUp(0);
			Held = Input.GetMouseButton(0) && !Down;
			Pos = Input.mousePosition;
			return;
		}
		Fake = true;
		if (current == "holddrag")
		{
			// press, hold still holdSec (a long-press drag starts), move for DragSec, hold holdSec, release
			float e = Time.unscaledTime - t0;
			Pos = Vector2.Lerp(from, to, Mathf.Clamp01((e - holdSec) / DragSec));
			Down = step == 0;
			Up = step > 0 && e >= totalSec;
			Held = !Down && !Up;
			step++;
			if (Up) current = null;
			return;
		}
		float t = steps <= 1 ? 1f : (float)step / (steps - 1);
		if (current == "tap" || current == "drag" || current == "hold")
		{
			Pos = Vector2.Lerp(from, to, t);
			Down = step == 0;
			Up = step == steps - 1;
			Held = !Down && !Up;
		}
		if (++step >= steps) current = null;
	}

	private static void Start(string line)
	{
		string[] p = line.Split(' ');
		float[] f = new float[p.Length];
		for (int i = 1; i < p.Length; i++) float.TryParse(p[i], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out f[i]);
		Vector2 size = new Vector2(Screen.width, Screen.height);
		current = p[0];
		step = 0;
		switch (current)
		{
			case "tap": // tap fx fy (fractions of the window, y from the top)
				from = to = Frac(f[1], f[2], size); steps = 3; break;
			case "hold": // hold fx fy seconds (press and hold in place, e.g. ability info long-press)
				from = to = Frac(f[1], f[2], size); steps = Mathf.Max(3, (int)(f[3] * 60)); break;
			case "drag": // drag fx1 fy1 fx2 fy2
				from = Frac(f[1], f[2], size); to = Frac(f[3], f[4], size); steps = 12; break;
			case "holddrag": // holddrag fx1 fy1 fx2 fy2 [seconds]: press, hold still, move, hold, release (pad grab and drop, PortMenuNav)
				from = Frac(f[1], f[2], size); to = Frac(f[3], f[4], size);
				t0 = Time.unscaledTime; holdSec = p.Length > 5 ? f[5] : 0.35f; totalSec = 2f * holdSec + DragSec; steps = 1; break;
			case "key": // key W|A|S|D seconds
				FakeKeys = p[1] == "W" ? Vector2.up : p[1] == "S" ? Vector2.down : p[1] == "A" ? Vector2.left : Vector2.right;
				steps = Mathf.Max(1, (int)(f[2] * 60)); break;
			case "shop": // shop: tap the first open city shop, as a tap on it would (tests the shop scene)
				CityCharacter robin = Object.FindObjectOfType<CityCharacter>();
				CityShop nearest = null;
				foreach (CityShop shop in Object.FindObjectsOfType<CityShop>())
				{
					if (nearest == null || (robin != null && Vector3.Distance(shop.transform.position, robin.transform.position) < Vector3.Distance(nearest.transform.position, robin.transform.position))) nearest = shop;
				}
				if (nearest != null) { Debug.Log("[PortInput] shop " + nearest.name); nearest.SendMessage(p.Length > 1 && p[1] == "force" ? "EnterShop" : "HandleOnShopDown"); } // "shop force": enter even when closed or mid-dialogue
				steps = 1; break;
			case "boxes": // boxes N: relabel the shop boxes with active figures N, N+1, ... one figure per hanger stack (packaging check)
				if (ShopController.instance != null)
				{
					List<CharacterDefinition> all = GameManager.instance.characterDatabase.characters.FindAll(c => c.isActive);
					Dictionary<Vector2, CharacterDefinition> perStack = new Dictionary<Vector2, CharacterDefinition>();
					int k = (int)f[1];
					foreach (GameObject go in ShopController.instance.allFigures)
					{
						ShopToyBox box = go.GetComponent<ShopToyBox>();
						if (box == null || box.isModChip || box.blindBox) continue;
						Vector2 key = new Vector2(Mathf.Round(go.transform.position.x * 2f), Mathf.Round(go.transform.position.y * 2f));
						CharacterDefinition def;
						if (!perStack.TryGetValue(key, out def))
						{
							def = perStack[key] = all[k++ % all.Count];
							Debug.Log("[PortInput] box " + (k - 1) + "/" + all.Count + " uid " + def.uid + " at " + key);
						}
						box.UpdateBoxForCharacter(def);
					}
				}
				steps = 1; break;
			case "missionflag": // missionflag UID: show the shop mission banner for buy mission UID with a throwaway MissionData (save untouched)
				MissionFlag flag = null;
				foreach (MissionFlag m in Resources.FindObjectsOfTypeAll<MissionFlag>()) if (m.gameObject.scene.IsValid()) flag = m;
				Mission buy = GameManager.instance.communicatorDatabase.GetMission((int)f[1]);
				Debug.Log("[PortInput] missionflag flag=" + (flag != null ? flag.name + " active=" + flag.gameObject.activeInHierarchy + " parent=" + (flag.transform.parent != null ? flag.transform.parent.name : "-") + " layer=" + flag.gameObject.layer : "none") + " mission=" + (buy != null ? buy.sideType + " need " + buy.amountNeeded : "none"));
				if (flag != null && buy != null && buy.amountNeeded > 1 && GameManager.instance != null)
				{
					CharacterDefinition kind = GameManager.instance.characterDatabase.characters.Find(c => c.isActive && (buy.buyCharacterClass == CharacterClass.None || c.characterClass == buy.buyCharacterClass));
					Character buyer = new Character(-1);
					buyer.Init(CharacterRoller.RollCharacterData(kind, buyer.uid, kind.uid, 1));
					MissionData fake = new MissionData();
					fake.uid = buy.uid;
					fake.currentAmount = 0; // stays below amountNeeded (>1), so the mission is never collected
					Debug.Log("[PortInput] missionflag " + buy.uid + " side " + buy.sideType + " need " + buy.amountNeeded);
					typeof(MissionFlag).GetMethod("CheckBuyMission", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(flag, new object[] { fake, buy, buyer });
				}
				steps = 1; break;
			case "dump": // dump: log the [PortDebug] scene dump now (cameras, covering renderers)
				PortDebugDump.DumpNow(); steps = 1; break;
			case "wait": // wait seconds
				FakeKeys = Vector2.zero; steps = Mathf.Max(1, (int)(f[1] * 60)); break;
			default:
				Debug.Log("[PortInput] unknown command " + line); current = null; return;
		}
		Debug.Log("[PortInput] fake " + line);
	}

	private static Vector2 Frac(float fx, float fy, Vector2 size)
	{
		return new Vector2(fx * size.x, (1f - fy) * size.y);
	}
}

// Feeds the fake pointer into TouchScript, so injected taps reach TapGesture like a real click.
public class PortTapInput : InputSource
{
	private int touchId = -1;

	protected override void Update()
	{
		base.Update();
		PortPointer.Sample();
		if (!PortPointer.Fake) return;
		if (PortPointer.Down) touchId = beginTouch(PortPointer.Pos).Id;
		else if (touchId != -1 && PortPointer.Held) moveTouch(touchId, PortPointer.Pos);
		else if (touchId != -1 && PortPointer.Up) { moveTouch(touchId, PortPointer.Pos); endTouch(touchId); touchId = -1; }
	}
}
