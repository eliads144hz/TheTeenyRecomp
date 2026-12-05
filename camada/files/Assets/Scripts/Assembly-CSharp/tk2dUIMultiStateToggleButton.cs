using System;
using UnityEngine;

public class tk2dUIMultiStateToggleButton : tk2dUIBaseItemControl
{
	public GameObject[] states;

	public bool activateOnPress;

	private Action<tk2dUIMultiStateToggleButton> OnStateToggle__BackingField;

	private int index;

	public string SendMessageOnStateToggleMethodName = string.Empty;

	public int Index
	{
		get
		{
			return index;
		}
		set
		{
			if (value >= states.Length)
			{
				value = states.Length;
			}
			if (value < 0)
			{
				value = 0;
			}
			if (index != value)
			{
				index = value;
				SetState();
				if (OnStateToggle__BackingField != null)
				{
					OnStateToggle__BackingField(this);
				}
				DoSendMessage(SendMessageOnStateToggleMethodName, this);
			}
		}
	}

	public event Action<tk2dUIMultiStateToggleButton> OnStateToggle
	{
		add
		{
			OnStateToggle__BackingField = (Action<tk2dUIMultiStateToggleButton>)Delegate.Combine(OnStateToggle__BackingField, value);
		}
		remove
		{
			OnStateToggle__BackingField = (Action<tk2dUIMultiStateToggleButton>)Delegate.Remove(OnStateToggle__BackingField, value);
		}
	}

	private void Start()
	{
		SetState();
	}

	private void OnEnable()
	{
		if ((bool)uiItem)
		{
			uiItem.OnClick += ButtonClick;
			uiItem.OnDown += ButtonDown;
		}
	}

	private void OnDisable()
	{
		if ((bool)uiItem)
		{
			uiItem.OnClick -= ButtonClick;
			uiItem.OnDown -= ButtonDown;
		}
	}

	private void ButtonClick()
	{
		if (!activateOnPress)
		{
			ButtonToggle();
		}
	}

	private void ButtonDown()
	{
		if (activateOnPress)
		{
			ButtonToggle();
		}
	}

	private void ButtonToggle()
	{
		if (index + 1 < states.Length)
		{
			Index = index + 1;
		}
		else
		{
			Index = 0;
		}
	}

	private void SetState()
	{
		for (int i = 0; i < states.Length; i++)
		{
			if (!(states[i] != null))
			{
				continue;
			}
			if (i != index)
			{
				if (states[i].activeInHierarchy)
				{
					states[i].SetActive(false);
				}
			}
			else if (!states[i].activeInHierarchy)
			{
				states[i].SetActive(true);
			}
		}
	}
}
