using UnityEngine;

public class DebugEditorOnly : MonoBehaviour
{
	private void Awake()
	{
		// Port-only: the original destroys these debug objects outside the editor; keep them with -portdebug for the test hooks.
		if (!Application.isEditor && !PortFlags.Has("-portdebug"))
		{
			Object.Destroy(base.gameObject);
		}
	}
}
