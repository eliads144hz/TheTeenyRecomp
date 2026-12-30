using UnityEngine;

// Port-only (1.5.5, from TT2): keyboard and controller bindings. Rebind by editing the static tables.
// JoystickButton0..9 = Xbox-layout A, B, X, Y, LB, RB, View, Menu, L3, R3 on Windows (legacy Input, any pad).
public static class PortKeys
{
	public static KeyCode[] Up = { KeyCode.W, KeyCode.UpArrow };
	public static KeyCode[] Down = { KeyCode.S, KeyCode.DownArrow };
	public static KeyCode[] Left = { KeyCode.A, KeyCode.LeftArrow };
	public static KeyCode[] Right = { KeyCode.D, KeyCode.RightArrow };
	// Confirm advances dialogue bubbles (same wait a tap ends).
	public static KeyCode[] Confirm = { KeyCode.Return, KeyCode.KeypadEnter, KeyCode.Space, KeyCode.JoystickButton0 };
	// Menus (needs menu navigation, not ported yet): Back = the screen's AndroidBackListener button, as Esc.
	public static KeyCode[] Back = { KeyCode.Backspace, KeyCode.JoystickButton1 };
	public static KeyCode[] Pause = { KeyCode.JoystickButton7 }; // Menu/Start: same as Esc everywhere, battle included
	public static KeyCode[] PagePrev = { KeyCode.Q, KeyCode.PageUp, KeyCode.JoystickButton4 };
	public static KeyCode[] PageNext = { KeyCode.E, KeyCode.PageDown, KeyCode.JoystickButton5 };
	public static KeyCode[] Focus = { KeyCode.Tab, KeyCode.JoystickButton3 };
	// City only: the magnifier (map view). Pad X or View (the "two screens" button, BACKLOG-CONTROLES 1).
	public static KeyCode[] Map = { KeyCode.M, KeyCode.JoystickButton2, KeyCode.JoystickButton6 };
	public static float MapPanSpeed = 1.2f; // map view pan, screen heights per second (TT2)
	public static KeyCode[] Grab = { KeyCode.F, KeyCode.JoystickButton2 };
	public static KeyCode[] Info = { KeyCode.I, KeyCode.JoystickButton3 };
	public static KeyCode[] Interact = { KeyCode.E }; // city: the nearest NPC, shop, glint or manhole (keyboard; the pad uses A)
	public static KeyCode[] RotateLeft = { KeyCode.Z };
	public static KeyCode[] RotateRight = { KeyCode.C };
	public static string RotateAxis = "PortPadRX";

	private static bool rotateAxisMissing;

	// -1..1: left/right rotate keys or the right stick.
	public static float RotateDir()
	{
		float v = Held(RotateRight) ? 1f : Held(RotateLeft) ? -1f : 0f;
		if (v == 0f && !rotateAxisMissing)
		{
			try { float a = Input.GetAxisRaw(RotateAxis); if (Mathf.Abs(a) >= PadDeadZone) v = a; }
			catch (System.ArgumentException) { rotateAxisMissing = true; } // axis not in InputManager
		}
		return v;
	}

	// Pad axes (Port entries in ProjectSettings/InputManager.asset): left stick, then d-pad. Missing axes are skipped.
	public static string[] PadAxesX = { "PortPadX", "PortDpadX" };
	public static string[] PadAxesY = { "PortPadY", "PortDpadY" };
	public static float PadDeadZone = 0.5f;

	private static bool[] axisMissing;

	// Pad direction quantized to -1/0/1 per axis (y +1 = up).
	public static Vector2 PadDir()
	{
		int nx = PadAxesX.Length, n = nx + PadAxesY.Length;
		if (axisMissing == null || axisMissing.Length != n) axisMissing = new bool[n];
		Vector2 d = Vector2.zero;
		for (int i = 0; i < n; i++)
		{
			if (axisMissing[i]) continue;
			float v;
			try { v = Input.GetAxisRaw(i < nx ? PadAxesX[i] : PadAxesY[i - nx]); }
			catch (System.ArgumentException) { axisMissing[i] = true; continue; } // axis not in InputManager
			if (Mathf.Abs(v) < PadDeadZone) continue;
			if (i < nx) d.x = Mathf.Sign(v); else d.y = Mathf.Sign(v);
		}
		return d;
	}

	// Up/Down/Left/Right keys over the pad, quantized, plus test input (FakeKeys: "key W 1").
	public static Vector2 Dir()
	{
		if (Quiet()) return Vector2.zero;
		PortPointer.Sample();
		Vector2 d = PadDir() + PortPointer.FakeKeys;
		if (Held(Up)) d.y = 1f;
		if (Held(Down)) d.y = -1f;
		if (Held(Right)) d.x = 1f;
		if (Held(Left)) d.x = -1f;
		return d;
	}

	// A key-capture screen (rebinding, not ported yet) sets Suspended; keys stay quiet until the frame after.
	public static bool Suspended;
	private static int resumeFrame = -1;

	public static void ResumeNextFrame()
	{
		Suspended = false;
		resumeFrame = Time.frameCount + 1;
	}

	internal static bool Quiet()
	{
		return Suspended || Time.frameCount <= resumeFrame;
	}

	public static bool Held(KeyCode[] keys)
	{
		if (Quiet()) return false;
		for (int i = 0; i < keys.Length; i++) if (Input.GetKey(keys[i])) return true;
		return false;
	}

	public static bool Pressed(KeyCode[] keys)
	{
		if (Quiet()) return false;
		for (int i = 0; i < keys.Length; i++) if (Input.GetKeyDown(keys[i])) return true;
		return false;
	}

	public static bool Pressed(KeyCode key)
	{
		return !Quiet() && Input.GetKeyDown(key);
	}

	// Called every frame by tap waits (DialogueTree); ConfirmPolledFrame tells PortBattleKeys a wait owns Confirm.
	public static int ConfirmPolledFrame = -10;

	// DialogueBubble.Print (TT2 30/12): the text is being typed, so a Confirm press is used (no "can't" sound); holding it shows the whole bubble.
	public static bool ConfirmHeldForDialogue()
	{
		ConfirmPolledFrame = Time.frameCount;
		return Held(Confirm);
	}

	// Port-only (user 30/12, from TT2): Confirm pressed while nothing can take it (a bubble still entering, a scripted pause):
	// a short soft sound so a pad player knows the press arrived. Rate limited. TT1 has no "decline" sfx: the GUI back click, quieter.
	private static float deniedAt = -10f;

	public static void Denied()
	{
		if (Time.unscaledTime - deniedAt < 0.3f || GFAudioManager.instance == null) return;
		deniedAt = Time.unscaledTime;
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_gui_buttonback", GFAudioManager.SFX_GROUP, string.Empty, 0.45f, 0f, false, false);
	}

	public static bool ConfirmDown()
	{
		ConfirmPolledFrame = Time.frameCount;
		return Pressed(Confirm);
	}

	// Connected controllers as Windows names them (empty slots skipped).
	public static string PadNames()
	{
		System.Collections.Generic.List<string> names = new System.Collections.Generic.List<string>();
		foreach (string n in Input.GetJoystickNames()) if (!string.IsNullOrEmpty(n)) names.Add(n.Trim());
		return names.Count == 0 ? "-" : string.Join(", ", names.ToArray());
	}
}

// Port-only: WASD, arrows, left stick and d-pad move Robin in the city (the phone game only had tap and swipe).
// A press starts a swipe-like walk; holding keeps walking whenever Robin stops at a node.
public class PortKeyMove : MonoBehaviour
{
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Boot()
	{
		GameObject go = new GameObject("@PortKeyMove");
		DontDestroyOnLoad(go);
		go.AddComponent<PortKeyMove>();
		Debug.Log("[PortInput] controllers: " + PortKeys.PadNames());
	}

	private CityCharacter robin;
	private Vector2 lastDir;
	private float nextFind;

	private void Update()
	{
		PortControls.CheckPad(); // Xbox/PlayStation pad profile follows the connected pad (hot-plug)
		// Keep the cursor inside the game window while it has focus (Alt+Tab releases it).
		CursorLockMode lockMode = Application.isFocused ? CursorLockMode.Confined : CursorLockMode.None;
		if (Cursor.lockState != lockMode) Cursor.lockState = lockMode;
		// Map key = a tap on the magnifier (same hit test as a mouse tap, so tutorials that block it still win)
		if (PortKeys.Pressed(PortKeys.Map) && !PortMenuNav.OwnsArrows && CityController.instance != null && CityController.instance.magnifyingGlassObj != null && CityController.instance.magnifyingGlassObj.activeInHierarchy)
		{
			tk2dUIItem glass = CityController.instance.magnifyingGlassObj.GetComponentInChildren<tk2dUIItem>();
			if (glass != null) PortBattleKeys.Tap(glass);
		}
		Vector2 dir = PortKeys.Dir();
		if (dir == Vector2.zero || PortMenuNav.OwnsArrows) // the arrows drive the menu highlight (city popup open, or Tab/pad Y)
		{
			lastDir = Vector2.zero;
			return;
		}
		if (robin == null)
		{
			if (Time.unscaledTime < nextFind) return;
			nextFind = Time.unscaledTime + 1f;
			robin = FindObjectOfType<CityCharacter>();
			if (robin == null) return;
		}
		CameraPinchZoomer zoomer = robin.pinchZoomer;
		if (zoomer != null && zoomer.isZoomedOut) // map view (TT2): Robin can't walk, so stick/d-pad/arrows pan like a drag (PortPanBy honours allowPan)
		{
			Vector2 c = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
			if (!PortPointer.Held) zoomer.PortPanBy(c - dir.normalized * (PortKeys.MapPanSpeed * Screen.height * Time.unscaledDeltaTime), c);
			lastDir = Vector2.zero;
			return;
		}
		if (dir != lastDir || !robin.IsMoving)
		{
			bool moved = robin.PortKeyMove(dir.normalized);
			if (dir != lastDir && PortFlags.Has("-portdebug")) Debug.Log("[PortInput] key " + dir + " moved=" + moved);
			lastDir = dir;
		}
	}
}
