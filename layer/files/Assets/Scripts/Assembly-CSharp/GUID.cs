using System;
using UnityEngine;

[ExecuteInEditMode]
[DisallowMultipleComponent]
public class GUID : MonoBehaviour
{
	[SerializeField]
	private string guid;

	public string ID
	{
		get
		{
			return guid;
		}
		set
		{
			guid = value;
		}
	}

	private void Awake()
	{
		if (string.IsNullOrEmpty(guid))
		{
			guid = Guid.NewGuid().ToString();
		}
	}

	public void GenerateNewGUID()
	{
		guid = Guid.NewGuid().ToString();
	}
}
