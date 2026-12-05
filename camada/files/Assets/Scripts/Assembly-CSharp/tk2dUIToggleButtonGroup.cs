using System;
using UnityEngine;

public class tk2dUIToggleButtonGroup : MonoBehaviour
{
	[SerializeField]
	private tk2dUIToggleButton[] toggleBtns;

	public GameObject sendMessageTarget;

	[SerializeField]
	private int selectedIndex;

	private tk2dUIToggleButton selectedToggleButton;

	private Action<tk2dUIToggleButtonGroup> OnChange__BackingField;

	public string SendMessageOnChangeMethodName = string.Empty;

	public tk2dUIToggleButton[] ToggleBtns
	{
		get
		{
			return toggleBtns;
		}
	}

	public int SelectedIndex
	{
		get
		{
			return selectedIndex;
		}
		set
		{
			if (selectedIndex != value)
			{
				selectedIndex = value;
				SetToggleButtonUsingSelectedIndex();
			}
		}
	}

	public tk2dUIToggleButton SelectedToggleButton
	{
		get
		{
			return selectedToggleButton;
		}
		set
		{
			ButtonToggle(value);
		}
	}

	public event Action<tk2dUIToggleButtonGroup> OnChange
	{
		add
		{
			OnChange__BackingField = (Action<tk2dUIToggleButtonGroup>)Delegate.Combine(OnChange__BackingField, value);
		}
		remove
		{
			OnChange__BackingField = (Action<tk2dUIToggleButtonGroup>)Delegate.Remove(OnChange__BackingField, value);
		}
	}

	protected virtual void Awake()
	{
		Setup();
	}

	protected void Setup()
	{
		tk2dUIToggleButton[] array = toggleBtns;
		foreach (tk2dUIToggleButton tk2dUIToggleButton2 in array)
		{
			if (tk2dUIToggleButton2 != null)
			{
				tk2dUIToggleButton2.IsInToggleGroup = true;
				tk2dUIToggleButton2.IsOn = false;
				tk2dUIToggleButton2.OnToggle += ButtonToggle;
			}
		}
		SetToggleButtonUsingSelectedIndex();
	}

	public void AddNewToggleButtons(tk2dUIToggleButton[] newToggleBtns)
	{
		ClearExistingToggleBtns();
		toggleBtns = newToggleBtns;
		Setup();
	}

	private void ClearExistingToggleBtns()
	{
		if (toggleBtns != null && toggleBtns.Length > 0)
		{
			tk2dUIToggleButton[] array = toggleBtns;
			foreach (tk2dUIToggleButton tk2dUIToggleButton2 in array)
			{
				tk2dUIToggleButton2.IsInToggleGroup = false;
				tk2dUIToggleButton2.OnToggle -= ButtonToggle;
				tk2dUIToggleButton2.IsOn = false;
			}
		}
	}

	private void SetToggleButtonUsingSelectedIndex()
	{
		if (selectedIndex >= 0 && selectedIndex < toggleBtns.Length)
		{
			toggleBtns[selectedIndex].IsOn = true;
		}
	}

	private void ButtonToggle(tk2dUIToggleButton toggleButton)
	{
		if (!(toggleButton == null) && !toggleButton.IsOn)
		{
			return;
		}
		tk2dUIToggleButton[] array = toggleBtns;
		foreach (tk2dUIToggleButton tk2dUIToggleButton2 in array)
		{
			if (tk2dUIToggleButton2 != toggleButton)
			{
				tk2dUIToggleButton2.IsOn = false;
			}
		}
		if (toggleButton != selectedToggleButton)
		{
			selectedToggleButton = toggleButton;
			SetSelectedIndexFromSelectedToggleButton();
			if (OnChange__BackingField != null)
			{
				OnChange__BackingField(this);
			}
			if (sendMessageTarget != null && SendMessageOnChangeMethodName.Length > 0)
			{
				sendMessageTarget.SendMessage(SendMessageOnChangeMethodName, this, SendMessageOptions.RequireReceiver);
			}
		}
	}

	private void SetSelectedIndexFromSelectedToggleButton()
	{
		selectedIndex = -1;
		for (int i = 0; i < toggleBtns.Length; i++)
		{
			if (toggleBtns[i] == selectedToggleButton)
			{
				selectedIndex = i;
				break;
			}
		}
	}
}
