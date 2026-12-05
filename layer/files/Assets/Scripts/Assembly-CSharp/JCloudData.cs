using UnityEngine;

public class JCloudData : MonoBehaviour
{
	public delegate void CloudDataExternalChangesCallbackFunction(JCloudDataExternalChange change);

	private static CloudDataExternalChangesCallbackFunction externalChanges;

	public static bool AcceptJailbrokenDevices;

	public static CloudDataExternalChangesCallbackFunction ExternalChanges
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public static void SetInt(string key, int value)
	{
	}

	public static int GetInt(string key, int defaultValue)
	{
		return 0;
	}

	public static int GetInt(string key)
	{
		return 0;
	}

	public static void SetFloat(string key, float value)
	{
	}

	public static float GetFloat(string key, float defaultValue)
	{
		return 0f;
	}

	public static float GetFloat(string key)
	{
		return 0f;
	}

	public static void SetString(string key, string value)
	{
	}

	public static string GetString(string key, string defaultValue)
	{
		return null;
	}

	public static string GetString(string key)
	{
		return null;
	}

	public static bool HasKey(string key)
	{
		return false;
	}

	public static void DeleteKey(string key)
	{
	}

	public static void DeleteAll()
	{
	}

	public static void Save()
	{
	}

	public static bool PollCloudDataAvailability()
	{
		return false;
	}

	public static bool RegisterCloudDataExternalChanges(Component componentOrGameObject)
	{
		return false;
	}

	public static bool UnregisterCloudDataExternalChanges(Component componentOrGameObject)
	{
		return false;
	}
}
