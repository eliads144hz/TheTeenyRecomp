using System;
using UnityEngine;

public class tk2dUIHoverItem : tk2dUIBaseItemControl
{
	public GameObject outStateGO;

	public GameObject overStateGO;

	private bool isOver;

	private Action<tk2dUIHoverItem> OnToggleHover__BackingField;

	public string SendMessageOnToggleHoverMethodName = string.Empty;

	public bool IsOver
	{
		get
		{
			return isOver;
		}
		set
		{
			if (isOver != value)
			{
				isOver = value;
				SetState();
				if (OnToggleHover__BackingField != null)
				{
					OnToggleHover__BackingField(this);
				}
				DoSendMessage(SendMessageOnToggleHoverMethodName, this);
			}
		}
	}

	public event Action<tk2dUIHoverItem> OnToggleHover
	{
		add
		{
			OnToggleHover__BackingField = (Action<tk2dUIHoverItem>)Delegate.Combine(OnToggleHover__BackingField, value);
		}
		remove
		{
			OnToggleHover__BackingField = (Action<tk2dUIHoverItem>)Delegate.Remove(OnToggleHover__BackingField, value);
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
			uiItem.OnHoverOver += HoverOver;
			uiItem.OnHoverOut += HoverOut;
		}
	}

	private void OnDisable()
	{
		if ((bool)uiItem)
		{
			uiItem.OnHoverOver -= HoverOver;
			uiItem.OnHoverOut -= HoverOut;
		}
	}

	private void HoverOver()
	{
		IsOver = true;
	}

	private void HoverOut()
	{
		IsOver = false;
	}

	public void SetState()
	{
		tk2dUIBaseItemControl.ChangeGameObjectActiveStateWithNullCheck(overStateGO, isOver);
		tk2dUIBaseItemControl.ChangeGameObjectActiveStateWithNullCheck(outStateGO, !isOver);
	}
}
