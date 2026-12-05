using System;
using UnityEngine;

public class AndroidPermissionCallback : AndroidJavaProxy
{
	private Action<string> OnPermissionGrantedAction__BackingField;

	private Action<string> OnPermissionDeniedAction__BackingField;

	private event Action<string> OnPermissionGrantedAction
	{
		add
		{
		}
		remove
		{
		}
	}

	private event Action<string> OnPermissionDeniedAction
	{
		add
		{
		}
		remove
		{
		}
	}

	public AndroidPermissionCallback(Action<string> onGrantedCallback, Action<string> onDeniedCallback)
		: base((string)null)
	{
	}

	public virtual void OnPermissionGranted(string permissionName)
	{
	}

	public virtual void OnPermissionDenied(string permissionName)
	{
	}
}
