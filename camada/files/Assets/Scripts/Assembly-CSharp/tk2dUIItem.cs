using System;
using UnityEngine;

public class tk2dUIItem : MonoBehaviour
{
	private Action OnDown__BackingField;

	private Action OnUp__BackingField;

	private Action OnClick__BackingField;

	private Action OnRelease__BackingField;

	private Action OnHoverOver__BackingField;

	private Action OnHoverOut__BackingField;

	private Action OnExit__BackingField;

	private Action<tk2dUIItem> OnDownUIItem__BackingField;

	private Action<tk2dUIItem> OnUpUIItem__BackingField;

	private Action<tk2dUIItem> OnClickUIItem__BackingField;

	private Action<tk2dUIItem> OnReleaseUIItem__BackingField;

	private Action<tk2dUIItem> OnHoverOverUIItem__BackingField;

	private Action<tk2dUIItem> OnHoverOutUIItem__BackingField;

	private Action<tk2dUIItem> OnExitUIItem__BackingField;

	public GameObject sendMessageTarget;

	public string SendMessageOnDownMethodName = string.Empty;

	public string SendMessageOnUpMethodName = string.Empty;

	public string SendMessageOnClickMethodName = string.Empty;

	public string SendMessageOnReleaseMethodName = string.Empty;

	[SerializeField]
	private bool isChildOfAnotherUIItem;

	public bool registerPressFromChildren;

	public bool isHoverEnabled;

	public Transform[] editorExtraBounds = new Transform[0];

	public Transform[] editorIgnoreBounds = new Transform[0];

	private bool isPressed;

	private bool isHoverOver;

	private tk2dUITouch touch;

	private tk2dUIItem parentUIItem;

	public bool IsPressed
	{
		get
		{
			return isPressed;
		}
	}

	public tk2dUITouch Touch
	{
		get
		{
			return touch;
		}
	}

	public tk2dUIItem ParentUIItem
	{
		get
		{
			return parentUIItem;
		}
	}

	public event Action OnDown
	{
		add
		{
			OnDown__BackingField = (Action)Delegate.Combine(OnDown__BackingField, value);
		}
		remove
		{
			OnDown__BackingField = (Action)Delegate.Remove(OnDown__BackingField, value);
		}
	}

	public event Action OnUp
	{
		add
		{
			OnUp__BackingField = (Action)Delegate.Combine(OnUp__BackingField, value);
		}
		remove
		{
			OnUp__BackingField = (Action)Delegate.Remove(OnUp__BackingField, value);
		}
	}

	public event Action OnClick
	{
		add
		{
			OnClick__BackingField = (Action)Delegate.Combine(OnClick__BackingField, value);
		}
		remove
		{
			OnClick__BackingField = (Action)Delegate.Remove(OnClick__BackingField, value);
		}
	}

	public event Action OnRelease
	{
		add
		{
			OnRelease__BackingField = (Action)Delegate.Combine(OnRelease__BackingField, value);
		}
		remove
		{
			OnRelease__BackingField = (Action)Delegate.Remove(OnRelease__BackingField, value);
		}
	}

	public event Action OnHoverOver
	{
		add
		{
			OnHoverOver__BackingField = (Action)Delegate.Combine(OnHoverOver__BackingField, value);
		}
		remove
		{
			OnHoverOver__BackingField = (Action)Delegate.Remove(OnHoverOver__BackingField, value);
		}
	}

	public event Action OnHoverOut
	{
		add
		{
			OnHoverOut__BackingField = (Action)Delegate.Combine(OnHoverOut__BackingField, value);
		}
		remove
		{
			OnHoverOut__BackingField = (Action)Delegate.Remove(OnHoverOut__BackingField, value);
		}
	}

	public event Action OnExit
	{
		add
		{
			OnExit__BackingField = (Action)Delegate.Combine(OnExit__BackingField, value);
		}
		remove
		{
			OnExit__BackingField = (Action)Delegate.Remove(OnExit__BackingField, value);
		}
	}

	public event Action<tk2dUIItem> OnDownUIItem
	{
		add
		{
			OnDownUIItem__BackingField = (Action<tk2dUIItem>)Delegate.Combine(OnDownUIItem__BackingField, value);
		}
		remove
		{
			OnDownUIItem__BackingField = (Action<tk2dUIItem>)Delegate.Remove(OnDownUIItem__BackingField, value);
		}
	}

	public event Action<tk2dUIItem> OnUpUIItem
	{
		add
		{
			OnUpUIItem__BackingField = (Action<tk2dUIItem>)Delegate.Combine(OnUpUIItem__BackingField, value);
		}
		remove
		{
			OnUpUIItem__BackingField = (Action<tk2dUIItem>)Delegate.Remove(OnUpUIItem__BackingField, value);
		}
	}

	public event Action<tk2dUIItem> OnClickUIItem
	{
		add
		{
			OnClickUIItem__BackingField = (Action<tk2dUIItem>)Delegate.Combine(OnClickUIItem__BackingField, value);
		}
		remove
		{
			OnClickUIItem__BackingField = (Action<tk2dUIItem>)Delegate.Remove(OnClickUIItem__BackingField, value);
		}
	}

	public event Action<tk2dUIItem> OnReleaseUIItem
	{
		add
		{
			OnReleaseUIItem__BackingField = (Action<tk2dUIItem>)Delegate.Combine(OnReleaseUIItem__BackingField, value);
		}
		remove
		{
			OnReleaseUIItem__BackingField = (Action<tk2dUIItem>)Delegate.Remove(OnReleaseUIItem__BackingField, value);
		}
	}

	public event Action<tk2dUIItem> OnHoverOverUIItem
	{
		add
		{
			OnHoverOverUIItem__BackingField = (Action<tk2dUIItem>)Delegate.Combine(OnHoverOverUIItem__BackingField, value);
		}
		remove
		{
			OnHoverOverUIItem__BackingField = (Action<tk2dUIItem>)Delegate.Remove(OnHoverOverUIItem__BackingField, value);
		}
	}

	public event Action<tk2dUIItem> OnHoverOutUIItem
	{
		add
		{
			OnHoverOutUIItem__BackingField = (Action<tk2dUIItem>)Delegate.Combine(OnHoverOutUIItem__BackingField, value);
		}
		remove
		{
			OnHoverOutUIItem__BackingField = (Action<tk2dUIItem>)Delegate.Remove(OnHoverOutUIItem__BackingField, value);
		}
	}

	public event Action<tk2dUIItem> OnExitUIItem
	{
		add
		{
			OnExitUIItem__BackingField = (Action<tk2dUIItem>)Delegate.Combine(OnExitUIItem__BackingField, value);
		}
		remove
		{
			OnExitUIItem__BackingField = (Action<tk2dUIItem>)Delegate.Remove(OnExitUIItem__BackingField, value);
		}
	}

	private void Awake()
	{
		if (isChildOfAnotherUIItem)
		{
			UpdateParent();
		}
	}

	private void OnDestroy()
	{
		parentUIItem = null;
		OnDown__BackingField = null;
		OnUp__BackingField = null;
		OnClick__BackingField = null;
		OnRelease__BackingField = null;
		OnHoverOver__BackingField = null;
		OnHoverOut__BackingField = null;
		OnExit__BackingField = null;
		OnDownUIItem__BackingField = null;
		OnUpUIItem__BackingField = null;
		OnClickUIItem__BackingField = null;
		OnReleaseUIItem__BackingField = null;
		OnHoverOverUIItem__BackingField = null;
		OnHoverOutUIItem__BackingField = null;
		OnExitUIItem__BackingField = null;
		sendMessageTarget = null;
	}

	private void Start()
	{
		if (tk2dUIManager.Instance == null)
		{
			Debug.LogError("Unable to find tk2dUIManager. Please create a tk2dUIManager in the scene before proceeding.");
		}
		if (isChildOfAnotherUIItem && parentUIItem == null)
		{
			UpdateParent();
		}
	}

	public void UpdateParent()
	{
		parentUIItem = GetParentUIItem();
	}

	public void ManuallySetParent(tk2dUIItem newParentUIItem)
	{
		parentUIItem = newParentUIItem;
	}

	public void RemoveParent()
	{
		parentUIItem = null;
	}

	public bool Press(tk2dUITouch touch)
	{
		return Press(touch, null);
	}

	public bool Press(tk2dUITouch touch, tk2dUIItem sentFromChild)
	{
		if (isPressed)
		{
			return false;
		}
		this.touch = touch;
		if ((registerPressFromChildren || sentFromChild == null) && base.enabled)
		{
			isPressed = true;
			if (OnDown__BackingField != null)
			{
				OnDown__BackingField();
			}
			if (OnDownUIItem__BackingField != null)
			{
				OnDownUIItem__BackingField(this);
			}
			DoSendMessage(SendMessageOnDownMethodName);
		}
		if (parentUIItem != null)
		{
			parentUIItem.Press(touch, this);
		}
		return true;
	}

	public void UpdateTouch(tk2dUITouch touch)
	{
		this.touch = touch;
		if (parentUIItem != null)
		{
			parentUIItem.UpdateTouch(touch);
		}
	}

	private void DoSendMessage(string methodName)
	{
		if (sendMessageTarget != null && methodName.Length > 0)
		{
			sendMessageTarget.SendMessage(methodName, this, SendMessageOptions.RequireReceiver);
		}
	}

	public void Release(bool ignoreParent = false)
	{
		if (isPressed)
		{
			isPressed = false;
			if (OnUp__BackingField != null)
			{
				OnUp__BackingField();
			}
			if (OnUpUIItem__BackingField != null)
			{
				OnUpUIItem__BackingField(this);
			}
			DoSendMessage(SendMessageOnUpMethodName);
			if (OnClick__BackingField != null)
			{
				OnClick__BackingField();
			}
			if (OnClickUIItem__BackingField != null)
			{
				OnClickUIItem__BackingField(this);
			}
			DoSendMessage(SendMessageOnClickMethodName);
		}
		if (OnRelease__BackingField != null)
		{
			OnRelease__BackingField();
		}
		if (OnReleaseUIItem__BackingField != null)
		{
			OnReleaseUIItem__BackingField(this);
		}
		DoSendMessage(SendMessageOnReleaseMethodName);
		if (!ignoreParent && parentUIItem != null)
		{
			parentUIItem.Release();
		}
	}

	public void CurrentOverUIItem(tk2dUIItem overUIItem)
	{
		if (!(overUIItem != this))
		{
			return;
		}
		if (isPressed)
		{
			if (CheckIsUIItemChildOfMe(overUIItem))
			{
				return;
			}
			Exit();
		}
		if (parentUIItem != null)
		{
			parentUIItem.CurrentOverUIItem(overUIItem);
		}
	}

	public bool CheckIsUIItemChildOfMe(tk2dUIItem uiItem)
	{
		tk2dUIItem tk2dUIItem2 = null;
		if (uiItem != null)
		{
			tk2dUIItem2 = uiItem.parentUIItem;
		}
		while (tk2dUIItem2 != null)
		{
			if (tk2dUIItem2 == this)
			{
				return true;
			}
			tk2dUIItem2 = tk2dUIItem2.parentUIItem;
		}
		return false;
	}

	public void Exit()
	{
		if (isPressed)
		{
			isPressed = false;
			if (OnExit__BackingField != null)
			{
				OnExit__BackingField();
			}
			if (OnExitUIItem__BackingField != null)
			{
				OnExitUIItem__BackingField(this);
			}
			if (OnUp__BackingField != null)
			{
				OnUp__BackingField();
			}
			if (OnUpUIItem__BackingField != null)
			{
				OnUpUIItem__BackingField(this);
			}
			DoSendMessage(SendMessageOnUpMethodName);
		}
	}

	public bool HoverOver(tk2dUIItem prevHover)
	{
		tk2dUIItem tk2dUIItem2 = null;
		if (!isHoverOver)
		{
			if (OnHoverOver__BackingField != null)
			{
				OnHoverOver__BackingField();
			}
			if (OnHoverOverUIItem__BackingField != null)
			{
				OnHoverOverUIItem__BackingField(this);
			}
			isHoverOver = true;
		}
		bool flag = prevHover == this;
		if (parentUIItem != null && parentUIItem.isHoverEnabled)
		{
			tk2dUIItem2 = parentUIItem;
		}
		if (tk2dUIItem2 == null)
		{
			return flag;
		}
		return tk2dUIItem2.HoverOver(prevHover) || flag;
	}

	public void HoverOut(tk2dUIItem currHoverButton)
	{
		if (isHoverOver)
		{
			if (OnHoverOut__BackingField != null)
			{
				OnHoverOut__BackingField();
			}
			if (OnHoverOutUIItem__BackingField != null)
			{
				OnHoverOutUIItem__BackingField(this);
			}
			isHoverOver = false;
		}
		if (parentUIItem != null && parentUIItem.isHoverEnabled)
		{
			if (currHoverButton == null)
			{
				parentUIItem.HoverOut(currHoverButton);
			}
			else if (!parentUIItem.CheckIsUIItemChildOfMe(currHoverButton) && currHoverButton != parentUIItem)
			{
				parentUIItem.HoverOut(currHoverButton);
			}
		}
	}

	private tk2dUIItem GetParentUIItem()
	{
		Transform parent = base.transform.parent;
		while (parent != null)
		{
			tk2dUIItem component = parent.GetComponent<tk2dUIItem>();
			if (component != null)
			{
				return component;
			}
			parent = parent.parent;
		}
		return null;
	}

	public void SimulateClick()
	{
		if (OnDown__BackingField != null)
		{
			OnDown__BackingField();
		}
		if (OnDownUIItem__BackingField != null)
		{
			OnDownUIItem__BackingField(this);
		}
		DoSendMessage(SendMessageOnDownMethodName);
		if (OnUp__BackingField != null)
		{
			OnUp__BackingField();
		}
		if (OnUpUIItem__BackingField != null)
		{
			OnUpUIItem__BackingField(this);
		}
		DoSendMessage(SendMessageOnUpMethodName);
		if (OnClick__BackingField != null)
		{
			OnClick__BackingField();
		}
		if (OnClickUIItem__BackingField != null)
		{
			OnClickUIItem__BackingField(this);
		}
		DoSendMessage(SendMessageOnClickMethodName);
		if (OnRelease__BackingField != null)
		{
			OnRelease__BackingField();
		}
		if (OnReleaseUIItem__BackingField != null)
		{
			OnReleaseUIItem__BackingField(this);
		}
		DoSendMessage(SendMessageOnReleaseMethodName);
	}

	public void InternalSetIsChildOfAnotherUIItem(bool state)
	{
		isChildOfAnotherUIItem = state;
	}

	public bool InternalGetIsChildOfAnotherUIItem()
	{
		return isChildOfAnotherUIItem;
	}
}
