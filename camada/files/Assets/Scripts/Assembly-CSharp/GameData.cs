using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

[Serializable]
public class GameData : ISerializable
{
	public int saveVersion = -1;

	public int sortIndex = -1;

	public string fileName = string.Empty;

	public List<SerializedStringData> keyValueStringData = new List<SerializedStringData>();

	public List<SerializedIntData> keyValueIntData = new List<SerializedIntData>();

	private int CURRENT_VERSION = 1;

	public GameData()
	{
	}

	public GameData(SerializationInfo info, StreamingContext ctxt)
	{
		try
		{
			saveVersion = (int)info.GetValue("saveVersion", typeof(int));
			sortIndex = (int)info.GetValue("sortIndex", typeof(int));
		}
		catch
		{
			sortIndex = -1;
		}
		keyValueStringData = new List<SerializedStringData>(info.GetValue("keyValueStringData", typeof(SerializedStringData[])) as SerializedStringData[]);
		keyValueIntData = new List<SerializedIntData>(info.GetValue("keyValueIntData", typeof(SerializedIntData[])) as SerializedIntData[]);
	}

	public void GetObjectData(SerializationInfo info, StreamingContext ctxt)
	{
		info.AddValue("saveVersion", CURRENT_VERSION);
		info.AddValue("sortIndex", sortIndex);
		info.AddValue("keyValueStringData", keyValueStringData.ToArray());
		info.AddValue("keyValueIntData", keyValueIntData.ToArray());
	}

	public void SetString(string key, string value)
	{
		foreach (SerializedStringData item in keyValueStringData)
		{
			if (item.key == key)
			{
				item.value = value;
				return;
			}
		}
		SerializedStringData data = new SerializedStringData();
		data.key = key;
		data.value = value;
		keyValueStringData.Add(data);
	}

	public void SetInt(string key, int value)
	{
		foreach (SerializedIntData item in keyValueIntData)
		{
			if (item.key == key)
			{
				item.value = value;
				return;
			}
		}
		SerializedIntData data = new SerializedIntData();
		data.key = key;
		data.value = value;
		keyValueIntData.Add(data);
	}

	public string GetString(string key)
	{
		foreach (SerializedStringData item in keyValueStringData)
		{
			if (item.key == key)
			{
				return item.value;
			}
		}
		return null;
	}

	public int GetInt(string key, int defaultValue = 0)
	{
		foreach (SerializedIntData item in keyValueIntData)
		{
			if (item.key == key)
			{
				return item.value;
			}
		}
		return defaultValue;
	}

	public bool HasKey(string key)
	{
		for (int i = 0; i < keyValueStringData.Count; i++)
		{
			if (keyValueStringData[i].key == key)
			{
				return true;
			}
		}
		for (int j = 0; j < keyValueIntData.Count; j++)
		{
			if (keyValueIntData[j].key == key)
			{
				return true;
			}
		}
		return false;
	}

	public void DeleteKey(string key)
	{
		for (int i = keyValueStringData.Count - 1; i >= 0; i--)
		{
			SerializedStringData item = keyValueStringData[i];
			if (item.key == key)
			{
				keyValueStringData.Remove(item);
			}
		}
		keyValueStringData.TrimExcess();
		for (int j = keyValueIntData.Count - 1; j >= 0; j--)
		{
			SerializedIntData item2 = keyValueIntData[j];
			if (item2.key == key)
			{
				keyValueIntData.Remove(item2);
			}
		}
		keyValueIntData.TrimExcess();
	}

	public void DeleteStringKeyContaining(string key)
	{
		for (int i = keyValueStringData.Count - 1; i >= 0; i--)
		{
			SerializedStringData item = keyValueStringData[i];
			if (item.key.Contains(key))
			{
				keyValueStringData.Remove(item);
			}
		}
		keyValueStringData.TrimExcess();
	}

	public void DeleteIntKeyContaining(string key)
	{
		for (int i = keyValueIntData.Count - 1; i >= 0; i--)
		{
			SerializedIntData item = keyValueIntData[i];
			if (item.key.Contains(key))
			{
				keyValueIntData.Remove(item);
			}
		}
		keyValueIntData.TrimExcess();
	}
}
