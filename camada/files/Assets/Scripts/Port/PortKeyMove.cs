using UnityEngine;

// Port-only: WASD and arrow keys move Robin in the city (the phone game only had tap and swipe).
// A press starts a swipe-like walk; holding the key keeps walking whenever Robin stops at a node.
public class PortKeyMove : MonoBehaviour
{
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Boot()
	{
		GameObject go = new GameObject("@PortKeyMove");
		DontDestroyOnLoad(go);
		go.AddComponent<PortKeyMove>();
	}

	private CityCharacter robin;
	private Vector2 lastDir;
	private float nextFind;

	private void Update()
	{
		// Keep the cursor inside the game window while it has focus (Alt+Tab releases it).
		CursorLockMode lockMode = Application.isFocused ? CursorLockMode.Confined : CursorLockMode.None;
		if (Cursor.lockState != lockMode) Cursor.lockState = lockMode;
		PortPointer.Sample();
		Vector2 dir = PortPointer.FakeKeys;
		if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) dir.y += 1f;
		if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) dir.y -= 1f;
		if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) dir.x += 1f;
		if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) dir.x -= 1f;
		if (dir == Vector2.zero)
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
		if (dir != lastDir || !robin.IsMoving)
		{
			bool moved = robin.PortKeyMove(dir.normalized);
			if (dir != lastDir && PortFlags.Has("-portdebug")) Debug.Log("[PortInput] key " + dir + " moved=" + moved);
			lastDir = dir;
		}
	}
}
