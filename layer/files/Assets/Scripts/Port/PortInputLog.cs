using TouchScript;
using UnityEngine;

// Port-only diagnostics (-portdebug): logs mouse and TouchScript touches, to trace click-to-move.
public class PortInputLog : MonoBehaviour
{
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Boot()
	{
		if (!PortFlags.Has("-portdebug")) return;
		GameObject go = new GameObject("@PortInputLog");
		DontDestroyOnLoad(go);
		go.AddComponent<PortInputLog>();
	}

	private bool hooked;

	private float nextShotCheck;

	private void Update()
	{
		// Screenshot on request: test scripts create <Data>/portdebug-shot.req instead of capturing the desktop.
		if (Time.unscaledTime > nextShotCheck)
		{
			nextShotCheck = Time.unscaledTime + 0.5f;
			string req = Application.dataPath + "/portdebug-shot.req";
			if (System.IO.File.Exists(req))
			{
				System.IO.File.Delete(req);
				ScreenCapture.CaptureScreenshot(Application.dataPath + "/portdebug-shot.png");
			}
			// Fake input on request: one command per line (tap fx fy | drag fx1 fy1 fx2 fy2 | key W|A|S|D seconds | wait seconds).
			string inReq = Application.dataPath + "/portdebug-input.req";
			if (System.IO.File.Exists(inReq))
			{
				// Added only once a test asks for it: an extra input source at boot could stop TouchScript creating its mouse input.
				if (GetComponent<PortTapInput>() == null) gameObject.AddComponent<PortTapInput>();
				foreach (string line in System.IO.File.ReadAllLines(inReq)) PortPointer.Enqueue(line);
				System.IO.File.Delete(inReq);
			}
		}
		if (Input.GetMouseButtonDown(0)) Debug.Log("[PortInput] mouse down " + Input.mousePosition);
		if (!hooked && TouchManager.Instance != null)
		{
			hooked = true;
			TouchManager.Instance.TouchesBegan += (s, e) => Debug.Log("[PortInput] TouchScript began inputs=" + FindObjectsOfType<TouchScript.InputSources.InputSource>().Length + " " + e.Touches.Count + " at " + e.Touches[0].Position + " hit=" + (e.Touches[0].Hit != null && e.Touches[0].Hit.Transform != null ? e.Touches[0].Hit.Transform.name : "none"));
			Debug.Log("[PortInput] TouchManager hooked, layers=" + TouchManager.Instance.Layers.Count + " inputs=" + string.Join(",", System.Array.ConvertAll(FindObjectsOfType<TouchScript.InputSources.InputSource>(), i => i.GetType().Name + "@" + i.name + (i.enabled ? "" : "(off)"))));
		}
	}
}
