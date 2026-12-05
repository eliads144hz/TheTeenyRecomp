using UnityEngine;

public class DebugEditorOnly : MonoBehaviour
{
	private void Awake()
	{
		// Port-only: the original destroys these debug objects outside the editor; keep them with -portdebug for the test hooks.
		if (!Application.isEditor && (!PortFlags.Has("-portdebug") || System.Environment.GetEnvironmentVariable("PORT_HIDE_DEBUG_UI") != null)) // PORTDEBUG-TEMP: env PORT_HIDE_DEBUG_UI=1 acts as a release build
		{
			Object.Destroy(base.gameObject);
		}
	}
}
