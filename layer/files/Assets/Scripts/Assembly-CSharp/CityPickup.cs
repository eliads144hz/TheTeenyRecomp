using System;
using UnityEngine;

public abstract class CityPickup : MonoBehaviour
{
	private Action OnPlayerCollected__BackingField;

	protected bool _collected;

	public bool collected
	{
		get
		{
			return _collected;
		}
		set
		{
			_collected = value;
		}
	}

	public event Action OnPlayerCollected
	{
		add
		{
			OnPlayerCollected__BackingField = (Action)Delegate.Combine(OnPlayerCollected__BackingField, value);
		}
		remove
		{
			OnPlayerCollected__BackingField = (Action)Delegate.Remove(OnPlayerCollected__BackingField, value);
		}
	}

	protected virtual void Start()
	{
	}

	protected virtual void OnEnable()
	{
		_collected = false;
	}

	protected virtual void OnDisable()
	{
	}

	protected abstract void PlayerCollected();

	public void Collected()
	{
		if (_collected)
		{
			return;
		}
		_collected = true;
		PlayerCollected();
		if (OnPlayerCollected__BackingField != null)
		{
			OnPlayerCollected__BackingField();
		}
	}
}
