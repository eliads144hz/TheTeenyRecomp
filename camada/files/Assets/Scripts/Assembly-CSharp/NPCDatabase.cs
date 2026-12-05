using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class NPCDatabase : ScriptableObject
{
	[SerializeField]
	private List<NPCDefinition> _npcs;

	[SerializeField]
	private int _nextId = -1;

	public List<NPCDefinition> npcs
	{
		get
		{
			return _npcs;
		}
	}

	private int nextId
	{
		get
		{
			return ++_nextId;
		}
	}

	public NPCDefinition GetNPCDef(int uid)
	{
		for (int i = 0; i < _npcs.Count; i++)
		{
			if (_npcs[i].uid == uid)
			{
				return _npcs[i];
			}
		}
		return null;
	}

	public NPCDefinition GetNPCDefByType(CharacterName characterType)
	{
		for (int i = 0; i < _npcs.Count; i++)
		{
			if (_npcs[i].characterType == characterType)
			{
				return _npcs[i];
			}
		}
		return null;
	}
}
