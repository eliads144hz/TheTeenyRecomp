using System.Collections.Generic;

public static class UniqueIdRegistry
{
	public static Dictionary<string, int> mapping;

	public static void Deregister(string key)
	{
	}

	public static void Register(string key, int value)
	{
	}

	public static int GetInstanceId(string key)
	{
		return 0;
	}
}
