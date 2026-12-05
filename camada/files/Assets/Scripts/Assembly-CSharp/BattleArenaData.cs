using System;
using UnityEngine;

[Serializable]
public class BattleArenaData
{
	[SerializeField]
	private int _uid = -1;

	[SerializeField]
	private string _arenaName = string.Empty;

	[SerializeField]
	private string _prefabPath = string.Empty;

	public int uid
	{
		get
		{
			return _uid;
		}
	}

	public string arenaName
	{
		get
		{
			return _arenaName;
		}
	}

	public string prefabPath
	{
		get
		{
			return _prefabPath;
		}
	}
}
