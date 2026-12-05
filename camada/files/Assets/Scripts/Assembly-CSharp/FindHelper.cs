using System;
using UnityEngine;

// Translated from decompiled/FindHelper.c.
public static class FindHelper
{
	public static T FindInstance<T>() where T : MonoBehaviour
	{
		// The generic overload was not decompiled; it is assumed to forward to the Type overload.
		return FindInstance(typeof(T)) as T;
	}

	public static UnityEngine.Object FindInstance(Type type)
	{
		UnityEngine.Object found = UnityEngine.Object.FindObjectOfType(type);
		if (!found)
		{
			// Falls back to inactive objects, which FindObjectOfType skips.
			UnityEngine.Object[] all = Resources.FindObjectsOfTypeAll(type);
			if (all.Length == 0)
			{
				return null;
			}
			if (all.Length > 1)
			{
				Debug.LogError("[MonoSingleton] Found multiple instances of singleton: " + type);
			}
			found = all[0];
		}
		return found;
	}
}
