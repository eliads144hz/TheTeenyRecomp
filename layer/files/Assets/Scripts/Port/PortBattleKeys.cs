using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

// Port-only (1.5.5, from TT2): keyboard and controller play in battle (the phone game only had taps). Every key replays
// the tap the player would make (tk2dUIItem.SimulateClick on the same item, after the same tk2dUIManager hit test a mouse
// tap goes through), so cooldowns, tutorial blockers and ignorePress still decide whether anything happens.
// TT1 has no accessory or battery buttons, so pad up/down do nothing here.
public class PortBattleKeys : MonoBehaviour
{
	// Key table: rebind here — each action fires on the first key of its row that is pressed.
	public static KeyCode[][] AbilityKeys =
	{
		new[] { KeyCode.Alpha1, KeyCode.Keypad1, KeyCode.JoystickButton0 },
		new[] { KeyCode.Alpha2, KeyCode.Keypad2, KeyCode.JoystickButton1 },
		new[] { KeyCode.Alpha3, KeyCode.Keypad3, KeyCode.JoystickButton2 },
		new[] { KeyCode.Alpha4, KeyCode.Keypad4, KeyCode.JoystickButton3 }
	};
	public static KeyCode[] PrevFigureKeys = { KeyCode.LeftArrow, KeyCode.A, KeyCode.JoystickButton4 };
	public static KeyCode[] NextFigureKeys = { KeyCode.RightArrow, KeyCode.D, KeyCode.JoystickButton5 };
	public static KeyCode[] TofuKeys = { KeyCode.T, KeyCode.JoystickButton6, KeyCode.JoystickButton9 };
	// Long-press on the first ability (ability description). Pad L3.
	public static KeyCode[] InfoKeys = { KeyCode.I, KeyCode.JoystickButton8 };
	private Vector2 lastPad;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Boot()
	{
		GameObject go = new GameObject("@PortBattleKeys");
		DontDestroyOnLoad(go);
		go.AddComponent<PortBattleKeys>();
	}

	private static readonly MethodInfo raycastForUIItem = typeof(tk2dUIManager).GetMethod("RaycastForUIItem", BindingFlags.Instance | BindingFlags.NonPublic);

	private bool switching;

	private void Update()
	{
		BattleController bc = BattleController.instance;
		if (bc == null || !bc.isBattleRunning || switching || bc.playerActionMeter == null)
		{
			return;
		}
		// Only when the player drives the team (not AI-controlled battles) and the game accepts input.
		if (BattleController.battleDefinition != null && BattleController.battleDefinition.playerAIType != PlayerAIType.Default)
		{
			return;
		}
		tk2dUIManager ui = tk2dUIManager.Instance__NoCreate;
		if (ui == null || !ui.InputEnabled)
		{
			return;
		}
		Vector2 pad = PortKeys.PadDir();
		Vector2 padDown = pad != lastPad ? pad : Vector2.zero;
		lastPad = pad;
		for (int i = 0; i < AbilityKeys.Length; i++)
		{
			if (Pressed(AbilityKeys[i]))
			{
				PressAbility(bc, i);
				return;
			}
		}
		if (Pressed(InfoKeys))
		{
			LongPressAbility(bc);
		}
		else if (Pressed(PrevFigureKeys) || padDown.x < 0f)
		{
			StartCoroutine(SwitchFigure(bc, -1));
		}
		else if (Pressed(NextFigureKeys) || padDown.x > 0f)
		{
			StartCoroutine(SwitchFigure(bc, 1));
		}
		else if (Pressed(TofuKeys))
		{
			PressTofu();
		}
	}

	// While a dialogue wait polled Confirm this or last frame, the Confirm keys (Space/Enter/pad A) belong to that wait.
	private static bool Pressed(KeyCode[] keys)
	{
		bool waiting = PortKeys.ConfirmPolledFrame >= Time.frameCount - 1;
		for (int i = 0; i < keys.Length; i++)
		{
			if (waiting && System.Array.IndexOf(PortKeys.Confirm, keys[i]) >= 0) continue;
			if (PortKeys.Pressed(keys[i])) return true;
		}
		return false;
	}

	private static List<AbilityButton> LiveAbilities(BattleController bc)
	{
		List<AbilityButton> buttons = new List<AbilityButton>();
		foreach (AbilityButton b in bc.playerActionMeter.abilityButtons)
		{
			if (b != null && b.gameObject.activeInHierarchy && b.uiItem != null)
			{
				buttons.Add(b);
			}
		}
		// on-screen order: left to right, then top to bottom
		buttons.Sort((x, y) =>
		{
			Vector3 a = x.uiItem.transform.position, c = y.uiItem.transform.position;
			return Mathf.Approximately(a.x, c.x) ? c.y.CompareTo(a.y) : a.x.CompareTo(c.x);
		});
		return buttons;
	}

	private static void PressAbility(BattleController bc, int index)
	{
		List<AbilityButton> buttons = LiveAbilities(bc);
		if (index < buttons.Count)
		{
			Tap(buttons[index].uiItem);
		}
	}

	// A real hold (PortPointer) on the leftmost ability, longer than AbilityButton's 0.5 s timer, so LongPressed fires.
	private static void LongPressAbility(BattleController bc)
	{
		List<AbilityButton> buttons = LiveAbilities(bc);
		Vector2 s;
		Camera host;
		if (buttons.Count == 0 || !HitTest(buttons[0].uiItem, out s, out host)) return;
		PortPointer.Enqueue(string.Format(System.Globalization.CultureInfo.InvariantCulture, "hold {0} {1} {2}", s.x / Screen.width, 1f - s.y / Screen.height, 0.65f));
	}

	// Same two taps as the mouse: open the selector on the main portrait, then tap the neighbour (dead/KO figures skipped).
	private IEnumerator SwitchFigure(BattleController bc, int dir)
	{
		PortraitSwitcher ps = bc.playerPortraits;
		if (ps == null || ps.portraits == null || ps.portraits.Count < 2)
		{
			yield break;
		}
		switching = true;
		if (!ps.IsSelectMode)
		{
			if (!Tap(ps.uiItem))
			{
				switching = false;
				yield break;
			}
			yield return null;
			yield return null;
		}
		if (ps.IsSelectMode && bc.playerCharacter != null)
		{
			int count = ps.portraits.Count;
			int current = 0;
			for (int i = 0; i < count; i++)
			{
				if (ps.portraits[i].character == bc.playerCharacter.character)
				{
					current = i;
				}
			}
			int target = current;
			for (int step = 1; step < count; step++)
			{
				int idx = ((current + dir * step) % count + count) % count;
				Character c = ps.portraits[idx].character;
				if (c != null && !c.isDead && !c.isKnockedOut)
				{
					target = idx;
					break;
				}
			}
			// The selector already passed the gated first tap; its portraits sit above the black fade, so tap them directly.
			tk2dUIItem item = ps.portraits[target].uiItem;
			if (item != null && item.enabled && item.gameObject.activeInHierarchy)
			{
				item.SimulateClick();
			}
		}
		switching = false;
	}

	// Tofu bubble if one is up, otherwise the first player tofu or battle pickup still on screen.
	private static void PressTofu()
	{
		TofuBubble bubble = FindObjectOfType<TofuBubble>();
		if (bubble != null && bubble.gameObject.activeInHierarchy)
		{
			bubble.PortKeyPress();
			return;
		}
		BattleObjectManager objects = BattleObjectManager.instance;
		if (objects == null)
		{
			return;
		}
		foreach (TofuPickup pickup in objects.GetAllObjects<TofuPickup>())
		{
			if (pickup.isPlayerTofu && Tap(pickup.uiItem))
			{
				return;
			}
		}
		foreach (BattlePickup pickup in objects.GetAllObjects<BattlePickup>())
		{
			if (Tap(pickup.uiItem))
			{
				return;
			}
		}
	}

	// A tap only lands if the item is live and is what a mouse tap at its centre would hit (blockers/overlays win).
	// Also used by PortKeyMove (map key on the magnifier).
	internal static bool Tap(tk2dUIItem item)
	{
		Vector2 screen;
		Camera host;
		if (item == null || !item.enabled || !item.gameObject.activeInHierarchy || !HitTest(item, out screen, out host))
		{
			return false;
		}
		item.SimulateClick();
		return true;
	}

	// screen = the item's collider centre on its tk2d camera (host).
	internal static bool HitTest(tk2dUIItem item, out Vector2 screen, out Camera host)
	{
		screen = Vector2.zero;
		host = null;
		// shortcut: if tk2dUIManager.RaycastForUIItem is ever renamed, fall back to "item is enabled and active".
		if (raycastForUIItem == null)
		{
			return true;
		}
		Vector3 center = item.transform.position;
		Collider c3 = item.GetComponent<Collider>();
		Collider2D c2 = item.GetComponent<Collider2D>();
		if (c3 != null)
		{
			if (!c3.enabled) return false;
			center = c3.bounds.center;
		}
		else if (c2 != null)
		{
			if (!c2.enabled) return false;
			center = c2.bounds.center;
		}
		tk2dUICamera[] cams = FindObjectsOfType<tk2dUICamera>();
		System.Array.Sort(cams, (a, b) => (b.HostCamera != null ? b.HostCamera.depth : 0f).CompareTo(a.HostCamera != null ? a.HostCamera.depth : 0f)); // top camera first, as tk2dUIManager sorts
		foreach (tk2dUICamera cam in cams)
		{
			host = cam.HostCamera;
			if (host == null || !host.isActiveAndEnabled || ((1 << item.gameObject.layer) & cam.FilteredMask) == 0)
			{
				continue;
			}
			Vector3 s = host.WorldToScreenPoint(center);
			if (s.z < 0f || s.x < 0f || s.y < 0f || s.x > Screen.width || s.y > Screen.height)
			{
				continue;
			}
			screen = s;
			object hit;
			// a scene change can leave a destroyed tk2dUICamera in tk2dUIManager.sortedCameras for a frame (NRE inside)
			try { hit = raycastForUIItem.Invoke(tk2dUIManager.Instance__NoCreate, new object[] { (Vector2)screen }); }
			catch (TargetInvocationException) { return false; }
			// the hit item or one of its parents (a child press reaches its parents, as in tk2dUIItem.Press)
			for (tk2dUIItem h = (tk2dUIItem)hit; h != null; h = h.ParentUIItem) if (h == item) return true;
		}
		return false;
	}
}
