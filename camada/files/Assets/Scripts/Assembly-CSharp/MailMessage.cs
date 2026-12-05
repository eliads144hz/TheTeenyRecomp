using System;
using UnityEngine;

[Serializable]
public class MailMessage : ScriptableObject
{
	[SerializeField]
	[HideInInspector]
	private int _uid;

	[SerializeField]
	private string _name;

	[SerializeField]
	private string _title;

	[SerializeField]
	private string _titleKey;

	[SerializeField]
	private string _message;

	[SerializeField]
	private string _messageKey;

	[SerializeField]
	private string _signature;

	[SerializeField]
	private string _signatureKey;

	[SerializeField]
	private int _missionUID;

	[SerializeField]
	private int _missionUIDRequired;

	[SerializeField]
	private int _daysAfter;

	[SerializeField]
	private int _timeOfDay;

	[SerializeField]
	private bool _foldout;

	public int uid
	{
		get
		{
			return _uid;
		}
	}

	public new string name
	{
		get
		{
			return _name;
		}
	}

	public string title
	{
		get
		{
			return _title;
		}
	}

	public string titleKey
	{
		get
		{
			return _titleKey;
		}
	}

	public string message
	{
		get
		{
			return _message;
		}
	}

	public string messageKey
	{
		get
		{
			return _messageKey;
		}
	}

	public string signature
	{
		get
		{
			return _signature;
		}
	}

	public string signatureKey
	{
		get
		{
			return _signatureKey;
		}
	}

	public int missionUID
	{
		get
		{
			return _missionUID;
		}
	}

	public int missionUIDRequired
	{
		get
		{
			return _missionUIDRequired;
		}
	}

	public int daysAfter
	{
		get
		{
			return _daysAfter;
		}
	}

	public int timeOfDay
	{
		get
		{
			return _timeOfDay;
		}
	}

	public bool foldout
	{
		get
		{
			return _foldout;
		}
	}
}
