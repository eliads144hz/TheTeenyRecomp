using System.Globalization;
using System.Threading;
using UnityEngine;

// Port-only: the game parses its data with culture-sensitive Convert/Parse calls, which on the phone
// ran with an invariant culture. A Windows player inherits the OS locale (e.g. pt-BR uses "," as the
// decimal separator), so pin the invariant culture before any scene loads.
public static class PortCulture
{
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Pin()
	{
		Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
		Thread.CurrentThread.CurrentUICulture = CultureInfo.InvariantCulture;
	}
}
