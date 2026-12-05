using System;
using UnityEngine;

[Serializable]
public class StatusEffectData
{
	[SerializeField]
	private float _probability = 1f;

	[SerializeField]
	private bool _ignoresDodge = true;

	[SerializeField]
	private int _intValue1;

	[SerializeField]
	private int _intValue2;

	[SerializeField]
	private float _floatValue1;

	[SerializeField]
	private float _floatValue2;

	[SerializeField]
	private string _stringValue1;

	public float probability
	{
		get
		{
			return _probability;
		}
	}

	public bool ignoresDodge
	{
		get
		{
			return _ignoresDodge;
		}
	}

	public int intValue1
	{
		get
		{
			return _intValue1;
		}
		set
		{
			_intValue1 = value;
		}
	}

	public int intValue2
	{
		get
		{
			return _intValue2;
		}
		set
		{
			_intValue2 = value;
		}
	}

	public float floatValue1
	{
		get
		{
			return _floatValue1;
		}
		set
		{
			_floatValue1 = value;
		}
	}

	public float floatValue2
	{
		get
		{
			return _floatValue2;
		}
		set
		{
			_floatValue2 = value;
		}
	}

	public string stringValue1
	{
		get
		{
			return _stringValue1;
		}
		set
		{
			_stringValue1 = value;
		}
	}

	public float duration
	{
		get
		{
			return _floatValue1;
		}
	}

	public BeatBoxType beatBoxType
	{
		get
		{
			return (BeatBoxType)_intValue2;
		}
	}

	public CharacterStatType statType
	{
		get
		{
			return (CharacterStatType)_intValue2;
		}
	}

	public StatusEffectData()
	{
	}

	public StatusEffectData(StatusEffectData data)
	{
		_intValue1 = data._intValue1;
		_intValue2 = data._intValue2;
		_floatValue1 = data._floatValue1;
		_floatValue2 = data._floatValue2;
		_stringValue1 = data._stringValue1;
	}
}
