using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;

// Port-only (1.5.5, from TT2): keyboard/pad menu navigation outside battle (the phone game only had taps). Arrows/WASD/stick/
// d-pad move a highlight to the nearest live target in that direction; Confirm presses it by queueing a PortPointer tap at its
// centre, so the game's own mouse path decides (tk2dUIManager hit test, parent items, tutorial blockers, ShopController raycasts).
// Targets are the tk2dUIItems a mouse tap at their centre would hit (PortBattleKeys.HitTest), plus the shop rack figures.
// Back clicks the screen's AndroidBackListener button exactly as Esc does. LB/RB turn pages. Bindings: PortKeys.
// Inert in battle (PortBattleKeys), during dialogue, while a text field has focus, while tk2d input is disabled, while a
// tap-to-continue wait owns Confirm (PortKeys.ConfirmDown), and the moment the real mouse moves or clicks. In the city the
// arrows walk Robin (PortKeyMove) unless a popup/pause is open or PortKeys.Focus (Tab/pad Y) turned the HUD highlight on.
// Grab (PortKeys.Grab) + Confirm drops with a "holddrag" (1.5.5 round 20, from TT2). Not ported: figure rotation, the key-hint footer, the centre tap.
public class PortMenuNav : MonoBehaviour
{
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Boot()
	{
		GameObject go = new GameObject("@PortMenuNav");
		DontDestroyOnLoad(go);
		go.AddComponent<PortMenuNav>();
	}

	// Read by PortKeyMove: true while the arrows belong to the menu highlight in the city.
	public static bool OwnsArrows;

	public static Color HighlightTint = new Color(1f, 0.9f, 0.1f, 1f);
	public static float RepeatDelay = 0.35f, RepeatRate = 0.12f;

	private static readonly MethodInfo raycastForUIItem = typeof(tk2dUIManager).GetMethod("RaycastForUIItem", BindingFlags.Instance | BindingFlags.NonPublic);
	private static readonly FieldInfo pageMax = typeof(PageController).GetField("maxPageIndex", BindingFlags.Instance | BindingFlags.NonPublic);
	private static readonly FieldInfo chipPageMax = typeof(PageControllerModChip).GetField("maxPageIndex", BindingFlags.Instance | BindingFlags.NonPublic);

	private class Target
	{
		public tk2dUIItem item;
		public GameObject figure; // shop rack figure (Physics raycast, no tk2dUIItem)
		public Vector2 screen;
	}

	private Target focus;
	private Target grab; // PortKeys.Grab (TT2): picked up for a drag; Confirm drops it on the focus, Back cancels
	private static bool worldItems; // outside the city, items on perspective cameras are targets too
	private int missFrames;
	private string lastLog;
	private static readonly bool debug = PortFlags.Has("-portdebug");
	private bool cityFocus;
	private Vector2 heldDir;
	private float nextRepeat;
	private Vector3 lastMouse;
	private bool movedLast;

	private static bool InWindow(Vector3 p)
	{
		return p.x >= 0f && p.y >= 0f && p.x <= Screen.width && p.y <= Screen.height;
	}

	// Highlight state: tint on tk2d sprites plus a scale pulse. Restored only if the game did not change it meanwhile.
	private static readonly tk2dBaseSprite[] NoSprites = new tk2dBaseSprite[0];
	private tk2dBaseSprite[] glowSprites = NoSprites;
	private Color[] glowOrig = new Color[0], glowSet = new Color[0];
	private Transform glowScaled;
	private Vector3 scaleOrig, scaleSet;

	private void Update()
	{
		// a move counts only inside the focused window, on 2 frames in a row (screenshots/desktop cursor give one-frame jumps)
		Vector3 m = Input.mousePosition;
		bool moved = InWindow(m) && InWindow(lastMouse) && (m - lastMouse).sqrMagnitude > 64f;
		bool mouseUsed = Application.isFocused && ((moved && movedLast) || Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1) || Input.mouseScrollDelta.y != 0f);
		movedLast = moved;
		// Port-only (user 30/12): the guide arrows are for the controller only; the mouse, the keyboard or an unplugged pad hides them
		bool padUsed = PortKeys.PadDir().sqrMagnitude > 0.25f;
		for (KeyCode k = KeyCode.JoystickButton0; k <= KeyCode.JoystickButton19 && !padUsed; k++) padUsed = Input.GetKeyDown(k);
		if (padUsed && padCount != 0) keysActive = true;
		else if (mouseUsed || Input.anyKeyDown) keysActive = false;
		if (Time.unscaledTime >= padCheckAt)
		{
			padCheckAt = Time.unscaledTime + 1f;
			int pads = 0;
			foreach (string n in Input.GetJoystickNames()) if (!string.IsNullOrEmpty(n)) pads++;
			if (pads < padCount || pads == 0) { keysActive = false; Drop(); grab = null; if (pads < padCount) Debug.Log("[PortNav] controller disconnected: arrows hidden"); }
			padCount = pads;
		}
		lastMouse = m;
		BattleController bc = BattleController.instance;
		tk2dUIManager ui = tk2dUIManager.Instance__NoCreate;
		bool dialogue = DialogueTree.instance != null && DialogueTree.instance.gameObject.activeInHierarchy && !DialogueButtons(); // NPC action buttons shown: the highlight picks them (a pad player had no way to choose chat/battle/shop/travel)
		if (dialogue && !mouseUsed && PortKeys.Pressed(PortKeys.Confirm) && PortKeys.ConfirmPolledFrame < Time.frameCount - 1) PortKeys.Denied(); // no wait owns Confirm (bubble entering, a pause)
		if ((bc != null && bc.isBattleRunning) || ui == null || !ui.InputEnabled || dialogue || mouseUsed)
		{
			if (focus != null) Log("drop: " + (mouseUsed ? "mouse" : dialogue ? "dialogue" : ui == null || !ui.InputEnabled ? "tk2d input off" : "battle"));
			Drop();
			grab = null;
			cityFocus = cityFocus && !mouseUsed;
			OwnsArrows = cityFocus;
			return;
		}
		CityController cc = CityController.instance;
		bool cityScene = cc != null && cc.cityCharacter != null && cc.cityCharacter.gameObject.activeInHierarchy;
		bool title = TitleScreenController.instance != null && TitleScreenController.instance.titleScreenActive; // title menus sit over the city scene
		bool city = cityScene && !title;
		bool modal = city && CityModal(cc);
		if (!city || modal) cityFocus = false;
		else if (!keysActive) cityFocus = false; // Port-only (user 30/12): HUD focus mode is pad-only; keyboard arrows keep walking
		else if (PortKeys.Pressed(PortKeys.Focus) || (cityFocus && PortKeys.Pressed(PortKeys.Back)))
		{
			cityFocus = !cityFocus;
			Drop();
			if (cityFocus)
			{
				worldItems = true;
				Refocus(Collect());
			}
		}
		OwnsArrows = cityScene && (title || modal || cityFocus);
		if (city && !OwnsArrows)
		{
			Drop();
			grab = null;
			if (cc.pinchZoomer != null && cc.pinchZoomer.isZoomedOut) MapAim(cc); // Port-only (round 22, TT2): map view crosshair
			else CityTalk(cc); // Port-only (round 21, TT2 F3): Confirm while walking talks to / enters the nearest NPC or shop
			return;
		}
		if (!keysActive && (focus != null || grab != null)) { Drop(); grab = null; } // Port-only (user 30/12): selection is pad-only; keyboard/mouse never hold a focus
		if (grab != null && !Live(grab)) { Log("grab lost"); grab = null; }
		grabbing = grab != null;
		// Grab (TT2): pre-battle figure on an arrow (or a roster slot's long-press drag). Not in the city, where pad X is the map.
		if (!cityScene && PortKeys.Pressed(PortKeys.Grab) && !TextFieldFocused())
		{
			if (grab != null) { Log("grab cancelled"); grab = null; }
			else if (focus != null) { grab = focus; Log("grab " + Name(grab)); }
			Glow();
			return;
		}
		worldItems = !cityScene || cityFocus; // city HUD mode (Tab/pad Y): NPCs, shops and glints are targets too, so a pad can reach them
		if (focus != null && PortKeys.Pressed(PortKeys.Info) && !(city && !modal) && !TextFieldFocused()) // city HUD mode: pad Y is Focus
		{
			Log("info hold " + Name(focus));
			// AbilityButton and the other long-press items fire after 0.5 s
			PortPointer.Enqueue(string.Format(CultureInfo.InvariantCulture, "hold {0} {1} {2}", focus.screen.x / Screen.width, 1f - focus.screen.y / Screen.height, 0.65f));
			Glow();
			return;
		}
		Vector2 dir = DirDown();
		// a tap-to-continue wait (PortKeys.ConfirmDown) polled this or last frame: Confirm is its, not the highlight's
		bool confirm = PortKeys.Pressed(PortKeys.Confirm) && PortKeys.ConfirmPolledFrame < Time.frameCount - 1;
		bool back = PortKeys.Pressed(PortKeys.Back) && !(city && !modal);
		int page = PortKeys.Pressed(PortKeys.PageNext) ? 1 : PortKeys.Pressed(PortKeys.PagePrev) ? -1 : 0;
		if (!keysActive) { dir = Vector2.zero; confirm = false; } // keyboard keeps Back and the page keys only
		// a target can fail the hit test for a few frames (button animation, tween): drop it only if that lasts
		if (focus != null && !Live(focus) && ++missFrames > 15)
		{
			Log("drop: target gone or covered");
			Drop();
		}
		else if (focus != null) missFrames = 0;
		if (dir == Vector2.zero && !confirm && !back && page == 0)
		{
			Glow();
			return;
		}
		if (TextFieldFocused())
		{
			Drop();
			return;
		}
		if (back && grab != null)
		{
			Log("grab cancelled");
			grab = null;
			return;
		}
		if (back)
		{
			FireBack();
			Drop();
			return;
		}
		if (page != 0)
		{
			Page(page);
			Drop();
			return;
		}
		if (dir != Vector2.zero)
		{
			List<Target> all = Collect();
			if (focus == null) Refocus(all);
			else Move(all, dir);
		}
		else if (focus != null && grab != null)
		{
			// on another target: drag there; on itself: drag it out upward (pre-battle: off the arrow = out of the team)
			Vector2 to = Same(focus, grab) ? grab.screen + new Vector2(0f, Screen.height * 0.2f) : focus.screen;
			Log("drop " + Name(grab) + " on " + (Same(focus, grab) ? "open space" : Name(focus)));
			PortPointer.Enqueue(string.Format(CultureInfo.InvariantCulture, "holddrag {0} {1} {2} {3}", grab.screen.x / Screen.width, 1f - grab.screen.y / Screen.height, to.x / Screen.width, 1f - to.y / Screen.height)); // the game's own long-press drag and drop decide
			grab = null;
		}
		else if (focus != null)
		{
			Tap(focus.screen);
		}
		else
		{
			Refocus(Collect());
		}
		Glow();
	}

	private static bool CityModal(CityController cc)
	{
		return (cc.communicator != null && cc.communicator.PopUpActive)
			|| (PauseManager.instance != null && PauseManager.instance.isPaused)
			|| (CityReward.instance != null && CityReward.instance.showingRewards)
			|| CityDialogBox.IsDialogBoxActive;
	}

	// First press moves at once, holding repeats.
	private Vector2 DirDown()
	{
		Vector2 d = PortKeys.Dir();
		if (d.x != 0f && d.y != 0f) d.y = 0f; // diagonals: horizontal wins
		if (d == Vector2.zero || d != heldDir)
		{
			heldDir = d;
			nextRepeat = Time.unscaledTime + RepeatDelay;
			return d;
		}
		if (Time.unscaledTime < nextRepeat) return Vector2.zero;
		nextRepeat = Time.unscaledTime + RepeatRate;
		return d;
	}

	private static bool TextFieldFocused()
	{
		foreach (tk2dUITextInput t in FindObjectsOfType<tk2dUITextInput>()) if (t.IsFocus) return true;
		GameObject sel = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
		UnityEngine.UI.InputField field = sel != null ? sel.GetComponent<UnityEngine.UI.InputField>() : null;
		return field != null && field.isFocused;
	}

	// Same as Esc (AndroidBackListener.Update): the highest-priority live back button gets a SimulateClick.
	private static void FireBack()
	{
		if (AndroidBackListener.inputDirty || FindObjectOfType<AndroidBackListener>() == null) return;
		AndroidBackListener.lastUsed = Time.time;
		AndroidBackListener.lastInputNotUsed = false;
		AndroidBackListener.inputDirty = true;
	}

	// Port-only (round 21, from TT2): while walking, the nearest NPC or open shop near the character gets the guide arrow and Confirm
	// taps it, the same click a mouse player makes (CityNPC.OnNPCClicked / CityShop.HandleOnShopDown walk over and open it).
	private tk2dUIItem cityNear;
	private Vector2 cityNearScreen;
	private float cityScanAt;
	private int cityNearFrame = -10;

	private void CityTalk(CityController cc)
	{
		CityCharacter me = cc.cityCharacter;
		if (Time.unscaledTime >= cityScanAt)
		{
			cityScanAt = Time.unscaledTime + 0.2f;
			cityNear = NearestCityItem(cc, out cityNearScreen);
		}
		if (cityNear == null || !me.AllowInput || (cc.pinchZoomer != null && cc.pinchZoomer.isZoomedOut) || (DialogueTree.instance != null && DialogueTree.instance.gameObject.activeInHierarchy)) return; // a bubble owns Confirm
		cityNearFrame = Time.frameCount;
		if (PortKeys.Pressed(PortKeys.Confirm) || PortKeys.Pressed(PortKeys.Interact)) // Interact (E): keyboard players, no arrow (user 30/12)
		{
			cityNear = NearestCityItem(cc, out cityNearScreen); // fresh position: the camera follows the walk
			if (cityNear == null) return;
			Log("city confirm: " + cityNear.name);
			Tap(cityNearScreen);
		}
	}

	private static tk2dUIItem NearestCityItem(CityController cc, out Vector2 at)
	{
		at = Vector2.zero;
		Camera cam = cc.pinchZoomer != null && cc.pinchZoomer.thisCamera != null ? cc.pinchZoomer.thisCamera : Camera.main;
		if (cam == null || cc.cityCharacter == null) return null;
		Vector3 mine = cam.WorldToScreenPoint(cc.cityCharacter.transform.position);
		float best = Screen.height * 0.3f; // shortcut: screen distance from the character, not path distance; tune if a far NPC is picked across a wall
		tk2dUIItem pick = null;
		List<tk2dUIItem> items = new List<tk2dUIItem>();
		foreach (CityNPC npc in FindObjectsOfType<CityNPC>()) items.Add(npc.uiItem);
		foreach (CityShop shop in FindObjectsOfType<CityShop>()) items.Add(shop.GetComponent<tk2dUIItem>());
		foreach (CityGlint glint in FindObjectsOfType<CityGlint>()) items.Add(glint.GetComponent<tk2dUIItem>()); // trash-can and other glints (user 30/12)
		foreach (Tunnel tunnel in FindObjectsOfType<Tunnel>()) items.Add(tunnel.uiItem); // manholes
		foreach (tk2dUIItem it in items)
		{
			if (it == null || !it.enabled || !it.gameObject.activeInHierarchy) continue;
			Collider col = it.GetComponent<Collider>();
			Vector3 sp = cam.WorldToScreenPoint(col != null ? col.bounds.center : it.transform.position);
			if (sp.z <= 0f || !InWindow(sp)) continue;
			float d = Vector2.Distance(sp, mine);
			if (d < best)
			{
				best = d;
				pick = it;
				at = sp;
			}
		}
		return pick;
	}

	// Port-only (round 22, from TT2): map view on pad/keyboard. A crosshair stays at the screen centre while the stick pans the map
	// (PortKeyMove); the clickable icon nearest to it gets the guide arrow, Confirm taps it (or the centre when none is near),
	// Back taps the magnifier to close the map, like the Map key.
	private tk2dUIItem mapNear;
	private Vector2 mapNearScreen;
	private int mapAimFrame = -10;

	private void MapAim(CityController cc)
	{
		mapAimFrame = Time.frameCount;
		if (Time.unscaledTime >= cityScanAt)
		{
			cityScanAt = Time.unscaledTime + 0.1f;
			mapNear = NearestToCentre(out mapNearScreen);
		}
		if (PortKeys.Pressed(PortKeys.Confirm))
		{
			mapNear = NearestToCentre(out mapNearScreen);
			Vector2 at = mapNear != null ? mapNearScreen : new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
			Log("map confirm: " + (mapNear != null ? mapNear.name : "centre"));
			Tap(at);
		}
		else if (PortKeys.Pressed(PortKeys.Back) && cc.magnifyingGlassObj != null && cc.magnifyingGlassObj.activeInHierarchy)
		{
			tk2dUIItem glass = cc.magnifyingGlassObj.GetComponentInChildren<tk2dUIItem>(); // same item the Map key taps (PortKeyMove)
			if (glass != null) PortBattleKeys.Tap(glass);
		}
	}

	// shortcut: scans every tk2dUIItem 10 times a second; cache the city's icon list if the map view shows a frame-time cost
	private static tk2dUIItem NearestToCentre(out Vector2 at)
	{
		at = Vector2.zero;
		Vector2 c = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
		float best = Screen.height * 0.12f; // the snap radius around the crosshair
		tk2dUIItem pick = null;
		Transform hud = GameUI.instance != null ? GameUI.instance.transform : null;
		Transform glass = CityController.instance != null && CityController.instance.magnifyingGlassObj != null ? CityController.instance.magnifyingGlassObj.transform : null;
		foreach (tk2dUIItem it in FindObjectsOfType<tk2dUIItem>())
		{
			if (!it.enabled || (hud != null && it.transform.IsChildOf(hud)) || (glass != null && it.transform.IsChildOf(glass))) continue; // HUD buttons are not map icons
			Vector2 s;
			Camera host;
			if (!PortBattleKeys.HitTest(it, out s, out host)) continue; // visible and not covered
			float d = Vector2.Distance(s, c);
			if (d < best)
			{
				best = d;
				pick = it;
				at = s;
			}
		}
		return pick;
	}

	private static bool grabbing; // Collect adds the empty pre-battle arrows

	private static List<Target> Collect()
	{
		List<Target> list = new List<Target>();
		float screenArea = (float)Screen.width * Screen.height;
		foreach (tk2dUIItem item in FindObjectsOfType<tk2dUIItem>())
		{
			Vector2 s;
			Camera host;
			// world items on perspective cameras (city NPCs, shops) are left to the mouse; menus and the HUD are orthographic
			if (!item.enabled || !PortBattleKeys.HitTest(item, out s, out host) || host == null || (!host.orthographic && !worldItems) || !OnScreen(s) || !Visible(item.transform)) continue;
			Collider c = item.GetComponent<Collider>();
			Collider2D c2 = item.GetComponent<Collider2D>();
			if (c == null && c2 == null) continue;
			Bounds b = c != null ? c.bounds : c2.bounds;
			Vector3 lo = host.WorldToScreenPoint(b.min), hi = host.WorldToScreenPoint(b.max);
			if (Mathf.Abs((hi.x - lo.x) * (hi.y - lo.y)) > screenArea * 0.4f) continue; // full-screen blockers / drag areas
			Target t = new Target();
			t.item = item;
			t.screen = s;
			list.Add(t);
		}
		// While a roster figure is held, the empty team arrows are drop targets even before the game shows them (ShowArrows runs when the drag starts).
		PreBattleParty party = grabbing ? FindObjectOfType<PreBattleParty>() : null;
		if (party != null && party.handheldConsole != null && party.handheldConsole.arrows != null)
		{
			foreach (PreBattleArrow arrow in party.handheldConsole.arrows)
			{
				if (arrow == null || arrow.uiItem == null || arrow.character != null) continue;
				Target t = new Target();
				t.item = arrow.uiItem;
				if (Live(t) && !list.Exists(o => o.item == arrow.uiItem)) list.Add(t);
			}
		}
		ShopController shop = ShopController.instance;
		if (shop != null && shop.allFigures != null && Camera.main != null)
		{
			foreach (GameObject fig in shop.allFigures)
			{
				Target t = new Target();
				t.figure = fig;
				if (Live(t)) list.Add(t);
			}
		}
		return list;
	}

	// TT1's NPC dialogue choices are TempDialogueButtons (chat, battle, trade, buy, travel, shop), not TT2's left/right pair.
	private static bool DialogueButtons()
	{
		DialogueTree d = DialogueTree.instance;
		return d != null && d.gameObject.activeInHierarchy && (Shown(d.chatButton) || Shown(d.battleButton) || Shown(d.tradeButton) || Shown(d.buyButton) || Shown(d.travelButton) || Shown(d.shopButton));
	}

	private static bool Shown(TempDialogueButton b)
	{
		return b != null && b.gameObject.activeInHierarchy && b.uiItem != null && b.uiItem.enabled;
	}

	// Port-only (user 30/12, from TT2): a bouncing arrow over the pad/keyboard selection, drawn in screen space (IMGUI) so it
	// keeps one size on every camera. TT1 has no grab/drag-drop, so TT2's held-figure arrow and dotted path are left out.
	public static bool ShowGuide = true;
	private static bool keysActive; // a key, button or stick was used since the last mouse use or pad unplug
	private static int padCount = -1;
	private static float padCheckAt;
	private static Texture2D arrowTex, dotTex, ringTex;

	private static Texture2D GuideTex(bool arrow, bool ring = false)
	{
		const int n = 64;
		Texture2D t = new Texture2D(n, n, TextureFormat.RGBA32, false);
		Color fill = HighlightTint, edge = new Color(0.25f, 0.12f, 0f, 1f), clear = new Color(0f, 0f, 0f, 0f);
		for (int y = 0; y < n; y++)
		{
			for (int x = 0; x < n; x++)
			{
				float r2 = (x - 31.5f) * (x - 31.5f) + (y - 31.5f) * (y - 31.5f);
				bool outer = arrow ? InArrow(x, y, 0f) : r2 <= 31f * 31f, inner = arrow ? InArrow(x, y, 5f) : r2 <= 24f * 24f;
				if (ring && r2 <= 14f * 14f) outer = r2 > 9f * 9f; // ring: a hole in the middle, its own dark rim
				if (ring && r2 <= 19f * 19f) inner = false;
				t.SetPixel(x, n - 1 - y, !outer ? clear : inner ? fill : edge); // rows go bottom-up; the shape is drawn top-down
			}
		}
		t.Apply();
		return t;
	}

	// Down-pointing arrow in a 64 px box, y from the top: a shaft, then a head whose tip is at the bottom. m shrinks it (outline).
	private static bool InArrow(int x, int y, float m)
	{
		float dx = Mathf.Abs(x - 31.5f);
		bool shaft = y >= 2f + m && y <= 32f && dx <= 11f - m;
		bool head = y >= 26f + m * 0.5f && y <= 61f - m && dx <= (61f - m - y) * 0.85f;
		return shaft || head;
	}

	private void OnGUI()
	{
		bool walkingNear = cityNear != null && cityNearFrame >= Time.frameCount - 1 && focus == null;
		bool mapView = mapAimFrame >= Time.frameCount - 1 && focus == null;
		if (!ShowGuide || !keysActive || (focus == null && grab == null && !walkingNear && !mapView) || Event.current.type != EventType.Repaint) return;
		if (arrowTex == null) { arrowTex = GuideTex(true); dotTex = GuideTex(false); ringTex = GuideTex(false, true); }
		float size = Mathf.Max(18f, Screen.height * 0.05f);
		Color keep = GUI.color;
		if (grab != null && focus != null && !Same(focus, grab)) // dots crawl from the held figure to where Confirm drops it
		{
			Vector2 a = new Vector2(grab.screen.x, Screen.height - grab.screen.y), b = new Vector2(focus.screen.x, Screen.height - focus.screen.y);
			int dots = Mathf.Clamp(Mathf.RoundToInt(Vector2.Distance(a, b) / (size * 0.6f)), 2, 40);
			float d = size * 0.28f, shift = Time.unscaledTime * 1.5f % 1f;
			GUI.color = new Color(1f, 1f, 1f, 0.85f);
			for (int i = 0; i < dots; i++)
			{
				Vector2 p = Vector2.Lerp(a, b, (i + shift) / dots);
				GUI.DrawTexture(new Rect(p.x - d * 0.5f, p.y - d * 0.5f, d, d), dotTex);
			}
		}
		if (grab != null) DrawArrow(grab.screen, size * 0.8f, new Color(0.55f, 1f, 0.55f, 1f)); // held: greener, smaller
		if (focus != null) DrawArrow(focus.screen, size, Color.white);
		if (walkingNear) DrawArrow(cityNearScreen, size * 0.8f, Color.white); // walking: Confirm talks to / enters this one
		if (mapView)
		{
			float rs = size * 0.9f;
			GUI.color = new Color(1f, 1f, 1f, 0.9f);
			GUI.DrawTexture(new Rect(Screen.width * 0.5f - rs * 0.5f, Screen.height * 0.5f - rs * 0.5f, rs, rs), ringTex); // the crosshair
			if (mapNear != null) DrawArrow(mapNearScreen, size * 0.8f, Color.white);
		}
		GUI.color = keep;
	}

	private static void DrawArrow(Vector2 screen, float size, Color tint)
	{
		float gx = screen.x, gy = Screen.height - screen.y;
		float bob = Mathf.Sin(Time.unscaledTime * 6f) * size * 0.15f;
		bool below = gy < size * 2.4f; // too near the top: point up from under the target
		Rect r = new Rect(gx - size * 0.5f, below ? gy + size * 0.9f - bob : gy - size * 1.9f + bob, size, size);
		Matrix4x4 keep = GUI.matrix;
		if (below) GUIUtility.RotateAroundPivot(180f, r.center);
		GUI.color = tint;
		GUI.DrawTexture(r, arrowTex);
		GUI.matrix = keep;
	}

	private static bool Same(Target a, Target b)
	{
		return a.item != null ? a.item == b.item : a.figure == b.figure;
	}

	private static string Name(Target t)
	{
		return t.item != null ? t.item.name : t.figure != null ? t.figure.name : "?";
	}

	// Refreshes t.screen; false when the target is gone, covered or off screen.
	private static bool Live(Target t)
	{
		if (t.item != null)
		{
			Vector2 s;
			Camera host;
			if (!t.item.enabled || !PortBattleKeys.HitTest(t.item, out s, out host) || !OnScreen(s)) return false;
			t.screen = s;
			return true;
		}
		if (t.figure == null || !t.figure.activeInHierarchy || Camera.main == null) return false;
		Collider c = t.figure.GetComponentInChildren<Collider>();
		if (c == null || !c.enabled) return false;
		Vector3 p = Camera.main.WorldToScreenPoint(c.bounds.center);
		RaycastHit hit;
		if (p.z < 0f || !OnScreen(p) || !Physics.Raycast(Camera.main.ScreenPointToRay(p), out hit) || !hit.transform.IsChildOf(t.figure.transform)) return false;
		t.screen = p;
		return true;
	}

	// Skips invisible hit areas (no enabled renderer under the item), which would take the highlight without showing it.
	private static bool Visible(Transform t)
	{
		foreach (Renderer r in t.GetComponentsInChildren<Renderer>()) if (r.enabled) return true;
		return false;
	}

	private static bool OnScreen(Vector2 s)
	{
		return s.x >= 0f && s.y >= 0f && s.x <= Screen.width && s.y <= Screen.height;
	}

	private void Log(string msg)
	{
		if (debug && msg != lastLog) Debug.Log("[PortNav] " + msg);
		lastLog = msg;
	}

	private void Refocus(List<Target> all)
	{
		Log("refocus: " + all.Count + " targets");
		Vector2 centre = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
		Target best = null;
		foreach (Target t in all) if (best == null || (t.screen - centre).sqrMagnitude < (best.screen - centre).sqrMagnitude) best = t;
		SetFocus(best);
	}

	// Nearest target within ~60 degrees of the pressed direction, off-axis distance weighted double. No wrap.
	private void Move(List<Target> all, Vector2 dir)
	{
		Target best = null;
		float bestScore = float.MaxValue;
		foreach (Target t in all)
		{
			if (Same(t, focus)) continue;
			Vector2 v = t.screen - focus.screen;
			float along = Vector2.Dot(v, dir);
			float perp = Mathf.Abs(v.x * dir.y - v.y * dir.x);
			if (along <= 1f || perp > along * 1.8f) continue;
			float score = along + perp * 2f;
			if (score < bestScore)
			{
				bestScore = score;
				best = t;
			}
		}
		if (best != null) SetFocus(best);
	}

	internal static void Tap(Vector2 s)
	{
		PortPointer.Enqueue(string.Format(CultureInfo.InvariantCulture, "tap {0} {1}", s.x / Screen.width, 1f - s.y / Screen.height));
	}

	private static void Page(int step)
	{
		foreach (PageController pc in FindObjectsOfType<PageController>())
		{
			if (!pc.isActiveAndEnabled || pc.uiItem == null || !pc.uiItem.gameObject.activeInHierarchy) continue;
			int max = pageMax != null ? (int)pageMax.GetValue(pc) : int.MaxValue;
			pc.pageIndex = Mathf.Clamp(pc.pageIndex + step, 0, max);
			return;
		}
		foreach (PageControllerModChip pc in FindObjectsOfType<PageControllerModChip>())
		{
			if (!pc.isActiveAndEnabled) continue;
			int max = chipPageMax != null ? (int)chipPageMax.GetValue(pc) : int.MaxValue;
			pc.pageIndex = Mathf.Clamp(pc.pageIndex + step, 0, max);
			return;
		}
		// Shop: scroll the racks with the same drag a mouse would make, on a row where it starts on nothing.
		tk2dUIManager ui = tk2dUIManager.Instance__NoCreate;
		if (ShopController.instance != null && Camera.main != null)
		{
			float[] rows = { 0.5f, 0.35f, 0.65f, 0.2f, 0.8f };
			foreach (float fy in rows)
			{
				Vector2 at = new Vector2(Screen.width * 0.5f, Screen.height * (1f - fy));
				if (Physics.Raycast(Camera.main.ScreenPointToRay(at)) || (raycastForUIItem != null && ui != null && raycastForUIItem.Invoke(ui, new object[] { at }) != null)) continue;
				float from = step > 0 ? 0.7f : 0.3f;
				PortPointer.Enqueue(string.Format(CultureInfo.InvariantCulture, "drag {0} {1} {2} {1}", from, fy, 1f - from));
				return;
			}
		}
	}

	private void SetFocus(Target t)
	{
		Drop();
		focus = t;
		missFrames = 0;
		if (t == null) return;
		Log("focus: " + Name(t) + " at " + t.screen);
		Transform root = t.item != null ? t.item.transform : t.figure.transform;
		glowSprites = root.GetComponentsInChildren<tk2dBaseSprite>();
		if (glowSprites.Length > 12) System.Array.Resize(ref glowSprites, 12);
		glowOrig = new Color[glowSprites.Length];
		glowSet = new Color[glowSprites.Length];
		for (int i = 0; i < glowSprites.Length; i++) glowOrig[i] = glowSet[i] = glowSprites[i].color;
		glowScaled = root; // scale pulse on every target (tint alone is faint on dark or coloured art)
		scaleOrig = scaleSet = root.localScale;
	}

	private void Glow()
	{
		if (focus == null) return;
		float k = 0.6f + 0.25f * Mathf.Sin(Time.unscaledTime * 7f);
		for (int i = 0; i < glowSprites.Length; i++)
		{
			tk2dBaseSprite s = glowSprites[i];
			if (s == null) continue;
			if (s.color != glowSet[i]) glowOrig[i] = s.color; // the game recoloured it (e.g. disabled grey): pulse from that
			Color c = Color.Lerp(glowOrig[i], HighlightTint, k);
			c.a = glowOrig[i].a;
			s.color = glowSet[i] = c;
		}
		if (glowScaled != null)
		{
			if (glowScaled.localScale != scaleSet) scaleOrig = glowScaled.localScale;
			glowScaled.localScale = scaleSet = scaleOrig * (1.05f + 0.04f * Mathf.Sin(Time.unscaledTime * 7f));
		}
	}

	private void Drop()
	{
		for (int i = 0; i < glowSprites.Length; i++)
		{
			if (glowSprites[i] != null && glowSprites[i].color == glowSet[i]) glowSprites[i].color = glowOrig[i];
		}
		if (glowScaled != null && glowScaled.localScale == scaleSet) glowScaled.localScale = scaleOrig;
		glowSprites = NoSprites; // Port-only: perf (O3): Drop runs every frame in battle and city walking; no new empty array each time
		glowScaled = null;
		focus = null;
	}
}
