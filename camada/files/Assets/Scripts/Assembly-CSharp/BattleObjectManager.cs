using System;
using System.Collections.Generic;
using UnityEngine;

public class BattleObjectManager : MonoBehaviour
{
	private Action SpawnedCoins__BackingField;

	private Action SpawnedTofu__BackingField;

	private Action<GameObject> ObjectAdded__BackingField;

	private List<GameObject> battleObjects = new List<GameObject>();

	private int maxItems = 3;

	private float _spawnChanceTofu = 0.4f;

	private float _spawnChanceCoin = 0.8f;

	private float _spawnChanceCoinBonus;

	private float _spawnChanceTofuBonus;

	private static BattleObjectManager _instance;

	public float spawnChanceTofu
	{
		get
		{
			return _spawnChanceTofu;
		}
		set
		{
			_spawnChanceTofu = Mathf.Clamp01(value);
		}
	}

	public float spawnChanceCoin
	{
		get
		{
			return _spawnChanceCoin;
		}
		set
		{
			_spawnChanceCoin = Mathf.Clamp01(value);
		}
	}

	public float spawnChanceCoinBonus
	{
		get
		{
			return _spawnChanceCoinBonus;
		}
		set
		{
			_spawnChanceCoinBonus = value;
		}
	}

	public float spawnChanceTofuBonus
	{
		get
		{
			return _spawnChanceTofuBonus;
		}
		set
		{
			_spawnChanceTofuBonus = value;
		}
	}

	public static BattleObjectManager instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new GameObject("BattleObjectManager").AddComponent<BattleObjectManager>();
				_instance.ResetSpawnChances();
			}
			return _instance;
		}
	}

	public event Action SpawnedCoins
	{
		add
		{
			SpawnedCoins__BackingField = (Action)Delegate.Combine(SpawnedCoins__BackingField, value);
		}
		remove
		{
			SpawnedCoins__BackingField = (Action)Delegate.Remove(SpawnedCoins__BackingField, value);
		}
	}

	public event Action SpawnedTofu
	{
		add
		{
			SpawnedTofu__BackingField = (Action)Delegate.Combine(SpawnedTofu__BackingField, value);
		}
		remove
		{
			SpawnedTofu__BackingField = (Action)Delegate.Remove(SpawnedTofu__BackingField, value);
		}
	}

	public event Action<GameObject> ObjectAdded
	{
		add
		{
			ObjectAdded__BackingField = (Action<GameObject>)Delegate.Combine(ObjectAdded__BackingField, value);
		}
		remove
		{
			ObjectAdded__BackingField = (Action<GameObject>)Delegate.Remove(ObjectAdded__BackingField, value);
		}
	}

	public void CheckForItemSpawns(Vector3 worldPoint, bool allowTofu = true)
	{
		float value = UnityEngine.Random.value;
		float value2 = UnityEngine.Random.value;
		int num = 0;
		if (value < _spawnChanceTofu + _spawnChanceTofuBonus && allowTofu && CanSpawnTofu())
		{
			SpawnTofuAt(worldPoint + new Vector3(0f, 50f, 0f), true);
			num = 1;
			if (SpawnedTofu__BackingField != null)
			{
				SpawnedTofu__BackingField();
			}
		}
		if (value2 < _spawnChanceCoin + _spawnChanceCoinBonus)
		{
			for (int i = 0; i < UnityEngine.Random.Range(1, maxItems + 1) - num; i++)
			{
				SpawnCoinAt(worldPoint + new Vector3(UnityEngine.Random.Range(-10f, 10f) + -40f, 50f - (float)i * 50f, (float)(i * 5)));
			}
			if (SpawnedCoins__BackingField != null)
			{
				SpawnedCoins__BackingField();
			}
		}
	}

	public void SpawnTofuAt(Vector3 position, bool isPlayerTofu = true)
	{
		SpawnTofuAt(position, isPlayerTofu, (!isPlayerTofu) ? 1 : (-1));
	}

	public void SpawnTofuAt(Vector3 position, bool isPlayerTofu, int direction)
	{
		TofuPickup tofuPickup = ObjectPool.GetObjectFromResource<TofuPickup>("Prefabs/GUI/Pickups/TofuPickup", new Vector3(position.x, position.y, -175f), false);
		tofuPickup.Init(isPlayerTofu, direction);
		tofuPickup.gameObject.SetActive(true);
		battleObjects.Add(tofuPickup.gameObject);
	}

	public void SpawnCoinAt(Vector3 position)
	{
		CoinPickup coinPickup = ObjectPool.GetObjectFromResource<CoinPickup>("Prefabs/GUI/Pickups/CoinPickup", position, true);
		battleObjects.Add(coinPickup.gameObject);
	}

	public T SpawnPickupAt<T>(string path, Vector3 position, bool isPlayerPickup = true) where T : BattlePickup
	{
		T objectFromResource = ObjectPool.GetObjectFromResource<T>(path, position, false);
		objectFromResource.Init(isPlayerPickup);
		objectFromResource.gameObject.SetActive(true);
		battleObjects.Add(objectFromResource.gameObject);
		return objectFromResource;
	}

	public void AddObject(GameObject obj)
	{
		if (obj != null)
		{
			battleObjects.Add(obj);
			OnObjectAdded(obj);
		}
	}

	public void RemoveObject(GameObject obj)
	{
		if (obj != null)
		{
			battleObjects.Remove(obj);
		}
	}

	public T GetObject<T>() where T : MonoBehaviour
	{
		for (int i = 0; i < battleObjects.Count; i++)
		{
			T component = battleObjects[i].GetComponent<T>();
			if (component != null)
			{
				return component;
			}
		}
		return (T)null;
	}

	public List<T> GetAllObjects<T>() where T : MonoBehaviour
	{
		List<T> list = new List<T>();
		for (int i = 0; i < battleObjects.Count; i++)
		{
			T component = battleObjects[i].GetComponent<T>();
			if (component != null)
			{
				list.Add(component);
			}
		}
		return list;
	}

	public void ResetSpawnChances()
	{
		_spawnChanceTofu = GameManager.instance.gameSettings.defaultTofuDropChance;
		if (System.Environment.GetEnvironmentVariable("PORT_TOFU") != null) _spawnChanceTofu = 1f; // PORTDEBUG-TEMP: every hit drops a tofu
		_spawnChanceCoin = GameManager.instance.gameSettings.defaultCoinDropChance;
	}

	private bool CanSpawnTofu()
	{
		for (int i = 0; i < instance.battleObjects.Count; i++)
		{
			if (battleObjects[i].GetComponent<TofuPickup>() != null)
			{
				return false;
			}
			if (battleObjects[i].GetComponent<TofuBubble>() != null)
			{
				return false;
			}
		}
		return true;
	}

	protected void OnObjectAdded(GameObject obj)
	{
		if (ObjectAdded__BackingField != null)
		{
			ObjectAdded__BackingField(obj);
		}
	}

	private void OnDestroy()
	{
		_instance = null;
	}
}
