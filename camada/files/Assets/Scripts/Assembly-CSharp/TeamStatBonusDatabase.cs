using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class TeamStatBonusDatabase : ScriptableObject
{
	[SerializeField]
	private List<TeamStatBonusDefinition> _items = new List<TeamStatBonusDefinition>();

	[SerializeField]
	private int _nextId = -1;

	public List<TeamStatBonusDefinition> items
	{
		get
		{
			return _items;
		}
	}

	private int nextId
	{
		get
		{
			return ++_nextId;
		}
	}

	private void OnEnable()
	{
		if (_items == null)
		{
			_items = new List<TeamStatBonusDefinition>();
		}
	}

	public TeamStatBonusDefinition GetItem(int uid)
	{
		return _items.Find((TeamStatBonusDefinition x) => x.uid == uid);
	}

	public List<TeamStatBonusDefinition> GetItems(List<int> uids)
	{
		List<TeamStatBonusDefinition> list = new List<TeamStatBonusDefinition>();
		int count = uids.Count;
		for (int i = 0; i < count; i++)
		{
			list.Add(_items.Find((TeamStatBonusDefinition x) => x.uid == uids[i]));
		}
		return list;
	}
}
