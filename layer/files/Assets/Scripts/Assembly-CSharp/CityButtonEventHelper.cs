using System;
using System.Collections.Generic;
using UnityEngine;

public class CityButtonEventHelper : MonoBehaviour
{
	public static CityButtonEventHelper instance;

	public List<tk2dUIItem> touchDownEvents = new List<tk2dUIItem>();

	private Action<tk2dUIItem> tk2dUIItemOnDown__BackingField;

	private Action<tk2dUIItem> tk2dUIItemOnRelease__BackingField;

	public event Action<tk2dUIItem> tk2dUIItemOnDown
	{
		add
		{
			tk2dUIItemOnDown__BackingField = (Action<tk2dUIItem>)Delegate.Combine(tk2dUIItemOnDown__BackingField, value);
		}
		remove
		{
			tk2dUIItemOnDown__BackingField = (Action<tk2dUIItem>)Delegate.Remove(tk2dUIItemOnDown__BackingField, value);
		}
	}

	public event Action<tk2dUIItem> tk2dUIItemOnRelease
	{
		add
		{
			tk2dUIItemOnRelease__BackingField = (Action<tk2dUIItem>)Delegate.Combine(tk2dUIItemOnRelease__BackingField, value);
		}
		remove
		{
			tk2dUIItemOnRelease__BackingField = (Action<tk2dUIItem>)Delegate.Remove(tk2dUIItemOnRelease__BackingField, value);
		}
	}

	private void Awake()
	{
		instance = this;
	}

	private void OnDestroy()
	{
		instance = null;
		tk2dUIItemOnDown__BackingField = null;
		tk2dUIItemOnRelease__BackingField = null;
		for (int i = 0; i < touchDownEvents.Count; i++)
		{
			if (touchDownEvents[i] != null)
			{
				touchDownEvents[i].OnDownUIItem -= HandleOnDown;
				touchDownEvents[i].OnReleaseUIItem -= HandleOnRelease;
			}
		}
	}

	private void Start()
	{
		for (int i = 0; i < touchDownEvents.Count; i++)
		{
			if (touchDownEvents[i] != null)
			{
				touchDownEvents[i].OnDownUIItem += HandleOnDown;
				touchDownEvents[i].OnReleaseUIItem += HandleOnRelease;
			}
		}
	}

	private void HandleOnDown(tk2dUIItem uiItem)
	{
		if (tk2dUIItemOnDown__BackingField != null)
		{
			tk2dUIItemOnDown__BackingField(uiItem);
		}
	}

	private void HandleOnRelease(tk2dUIItem uiItem)
	{
		if (tk2dUIItemOnRelease__BackingField != null)
		{
			tk2dUIItemOnRelease__BackingField(uiItem);
		}
	}
}
