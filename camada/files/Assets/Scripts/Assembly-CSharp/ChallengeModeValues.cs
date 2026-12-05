using System;
using UnityEngine;

[Serializable]
public class ChallengeModeValues
{
	[SerializeField]
	private float _timer;

	[SerializeField]
	private float _floatValue1;

	[SerializeField]
	private float _floatValue2;

	[SerializeField]
	private int _intValue1;

	[SerializeField]
	private int _intValue2;

	[SerializeField]
	private bool _boolValue1;

	[SerializeField]
	private int _battleCoinReward;

	[SerializeField]
	private int _coinReward;

	[SerializeField]
	private int _xpReward;

	[SerializeField]
	private int _justicePoints;

	public float timer
	{
		get
		{
			return _timer;
		}
	}

	public float floatValue1
	{
		get
		{
			return _floatValue1;
		}
	}

	public float floatValue2
	{
		get
		{
			return _floatValue2;
		}
	}

	public int intValue1
	{
		get
		{
			return _intValue1;
		}
	}

	public int intValue2
	{
		get
		{
			return _intValue2;
		}
	}

	public bool boolValue1
	{
		get
		{
			return _boolValue1;
		}
	}

	public int battleCoinReward
	{
		get
		{
			return _battleCoinReward;
		}
	}

	public int coinReward
	{
		get
		{
			return _coinReward;
		}
	}

	public int xpReward
	{
		get
		{
			return _xpReward;
		}
	}

	public int justicePoints
	{
		get
		{
			return _justicePoints;
		}
	}
}
