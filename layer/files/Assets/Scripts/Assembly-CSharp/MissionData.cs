using System;
using System.Collections.Generic;

[Serializable]
public class MissionData
{
	public int uid;

	public int currentAmount;

	public bool active;

	public bool completed;

	public bool collected;

	public bool pinned;

	public bool viewed;

	private List<int> _collectedUIDs = new List<int>();

	public List<int> collectedUIDs
	{
		get
		{
			if (_collectedUIDs == null)
			{
				_collectedUIDs = new List<int>();
			}
			return _collectedUIDs;
		}
		set
		{
			_collectedUIDs = value;
		}
	}
}
