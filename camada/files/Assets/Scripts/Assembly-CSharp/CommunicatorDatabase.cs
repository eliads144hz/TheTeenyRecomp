using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class CommunicatorDatabase : ScriptableObject
{
	[SerializeField]
	private List<Mission> _missions = new List<Mission>();

	[SerializeField]
	private List<MailMessage> _mail = new List<MailMessage>();

	[SerializeField]
	private List<NewsFlash> _newsFlashes = new List<NewsFlash>();

	[SerializeField]
	private int _nextMissionId = -1;

	[SerializeField]
	private int _nextMailId = -1;

	[SerializeField]
	private int _nextNewsFlashId = -1;

	public List<Mission> missions
	{
		get
		{
			return _missions;
		}
	}

	public List<MailMessage> mail
	{
		get
		{
			return _mail;
		}
	}

	public List<NewsFlash> newsFlashes
	{
		get
		{
			return _newsFlashes;
		}
	}

	private int nextMissionId
	{
		get
		{
			return ++_nextMissionId;
		}
	}

	private int nextMailId
	{
		get
		{
			return ++_nextMailId;
		}
	}

	private int nextNewsFlashId
	{
		get
		{
			return ++_nextNewsFlashId;
		}
	}

	public Mission GetMission(int uid)
	{
		int count = _missions.Count;
		for (int i = 0; i < count; i++)
		{
			if (_missions[i].uid == uid)
			{
				return _missions[i];
			}
		}
		return null;
	}

	public List<Mission> GetAllSideMissions()
	{
		List<Mission> list = new List<Mission>();
		for (int i = 0; i < _missions.Count; i++)
		{
			Mission mission = _missions[i];
			if (mission.type == MissionType.Side)
			{
				list.Add(mission);
			}
		}
		return list;
	}

	public List<Mission> GetAllMissionsOwnedByNPC(CharacterName npcName)
	{
		List<Mission> list = new List<Mission>();
		for (int i = 0; i < _missions.Count; i++)
		{
			Mission mission = _missions[i];
			if (mission.npcOwner == npcName)
			{
				list.Add(mission);
			}
		}
		return list;
	}

	public int GetMissionCountOwnedByNPC(CharacterName npcName)
	{
		int num = 0;
		for (int i = 0; i < _missions.Count; i++)
		{
			if (_missions[i].npcOwner == npcName)
			{
				num++;
			}
		}
		return num;
	}

	public MailMessage GetMailMessage(int uid)
	{
		int count = _mail.Count;
		for (int i = 0; i < count; i++)
		{
			if (_mail[i].uid == uid)
			{
				return _mail[i];
			}
		}
		return null;
	}

	public NewsFlash GetNewsFlash(int uid)
	{
		int count = _newsFlashes.Count;
		for (int i = 0; i < count; i++)
		{
			if (_newsFlashes[i].uid == uid)
			{
				return _newsFlashes[i];
			}
		}
		return null;
	}
}
