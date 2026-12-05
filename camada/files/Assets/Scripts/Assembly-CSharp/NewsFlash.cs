using System;
using UnityEngine;

[Serializable]
public class NewsFlash : ScriptableObject
{
	[SerializeField]
	[HideInInspector]
	private int _uid;

	[SerializeField]
	private string _title;

	[SerializeField]
	private string _titleKey;

	[SerializeField]
	private string _message;

	[SerializeField]
	private string _messageKey;

	[SerializeField]
	private bool _hideOnCompleted;

	[SerializeField]
	private int _missionUIDRequired;

	[SerializeField]
	private int _newsFlashUIDRequired;

	[SerializeField]
	private int _daysAfter;

	[SerializeField]
	private int _timeOfDay;

	[SerializeField]
	private int _durationDays;

	[SerializeField]
	private int _durationTime;

	[SerializeField]
	private bool _foldout;

	[SerializeField]
	private bool _showTimer;

	[SerializeField]
	private bool _activateWithMission;

	[SerializeField]
	private NewsFlashType _newsFlashType;

	[SerializeField]
	private int _shopDiscountAmount;

	[SerializeField]
	private ShopFigure _shopFigure;

	public int uid
	{
		get
		{
			return _uid;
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

	public bool hideOnCompleted
	{
		get
		{
			return _hideOnCompleted;
		}
	}

	public int missionUIDRequired
	{
		get
		{
			return _missionUIDRequired;
		}
	}

	public int newsFlashUIDRequired
	{
		get
		{
			return _newsFlashUIDRequired;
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

	public int durationDays
	{
		get
		{
			return _durationDays;
		}
	}

	public int durationTime
	{
		get
		{
			return _durationTime;
		}
	}

	public bool foldout
	{
		get
		{
			return _foldout;
		}
	}

	public bool showTimer
	{
		get
		{
			return _showTimer;
		}
	}

	public bool activateWithMission
	{
		get
		{
			return _activateWithMission;
		}
	}

	public NewsFlashType newsFlashType
	{
		get
		{
			return _newsFlashType;
		}
	}

	public int shopDiscountAmount
	{
		get
		{
			return _shopDiscountAmount;
		}
	}

	public ShopFigure shopFigure
	{
		get
		{
			return _shopFigure;
		}
	}
}
