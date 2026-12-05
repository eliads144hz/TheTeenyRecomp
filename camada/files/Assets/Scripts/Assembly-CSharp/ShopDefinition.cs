using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ShopDefinition : ScriptableObject
{
	[SerializeField]
	public TimeOfDay timeOfDay;

	public ShopType shopType;

	public CityDistrictType district;

	public bool opensWithNewsFlash;

	public int opensWithNewsFlashUID;

	public int restocksInDays = 1;

	public List<int> newsFlashes = new List<int>();

	public ShopInventory defaultInventory;

	public List<ShopInventorySetup> additionalInventories = new List<ShopInventorySetup>();

	public string shopWallPrefab;

	public string shopRackPrefab;

	[SerializeField]
	private string _name = string.Empty;

	[SerializeField]
	private string _nameKey = string.Empty;

	[SerializeField]
	[HideInInspector]
	private int _uid = -1;

	public new string name
	{
		get
		{
			return _name;
		}
	}

	public string nameKey
	{
		get
		{
			return _nameKey;
		}
	}

	public int uid
	{
		get
		{
			return _uid;
		}
	}
}
