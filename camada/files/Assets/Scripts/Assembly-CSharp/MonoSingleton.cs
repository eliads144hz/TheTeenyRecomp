using UnityEngine;

// Translated from the decompiled MonoSingleton<object> generic instance (decompiled-generic/MonoSingleton_generic.c).
public abstract class MonoSingleton<T> : MonoBehaviour where T : MonoSingleton<T>
{
	private static T s_Instance;

	public static T Instance
	{
		get
		{
			if (s_Instance == null)
			{
				s_Instance = FindHelper.FindInstance(typeof(T)) as T;
				if (s_Instance == null)
				{
					Debug.LogWarningFormat("[MonoSingleton] No instance of {0} found.", typeof(T));
					return null;
				}
				s_Instance.OnSingletonInstantiated();
			}
			return s_Instance;
		}
	}

	public static bool isSingletonAvailable
	{
		get
		{
			return s_Instance != null;
		}
	}

	public static T FindInstance()
	{
		if (s_Instance)
		{
			return s_Instance;
		}
		return FindHelper.FindInstance<T>();
	}

	public static void TouchInstance()
	{
		if (s_Instance == null && Instance == null)
		{
			Debug.unityLogger.Log(LogType.Error, "[MonoSingleton] Error initializing singleton");
		}
	}

	public virtual void OnSingletonInstantiated()
	{
	}

	public virtual void OnApplicationQuit()
	{
		s_Instance = null;
	}

	public virtual void OnDestroy()
	{
		s_Instance = null;
	}
}
