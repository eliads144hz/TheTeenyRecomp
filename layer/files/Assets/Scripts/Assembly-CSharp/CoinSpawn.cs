using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

[ExecuteInEditMode]
public class CoinSpawn : MonoBehaviour
{
	public string guid;

	[HideInInspector]
	public int instanceID = -1;

	public int amount = 1;

	public float spacing = 0.2f;

	public float spawnChance = 1f;

	public TimeOfDay timeOfDay;

	private bool isDayTime;

	private List<CoinPickup> coins = new List<CoinPickup>();

	private bool isSetup;

	[DebuggerHidden]
	private IEnumerator Start()
	{
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();
		if (Application.isPlaying)
		{
			CityController.instance.communicator.StartDayTime += HandleStartDayTime;
			CityController.instance.communicator.StartNightTime += HandleStartNightTime;
			isDayTime = CityController.instance.communicator.isDayTime;
			isSetup = true;
			CheckShouldSpawn();
		}
	}

	private void OnDisable()
	{
		if (isSetup && Application.isPlaying)
		{
			if (CityController.instance != null)
			{
				CityController.instance.communicator.StartDayTime -= HandleStartDayTime;
				CityController.instance.communicator.StartNightTime -= HandleStartNightTime;
			}
			isSetup = false;
		}
	}

	private void OnEnable()
	{
		if (!isSetup && Application.isPlaying && !(CityController.instance == null))
		{
			CityController.instance.communicator.StartDayTime += HandleStartDayTime;
			CityController.instance.communicator.StartNightTime += HandleStartNightTime;
			isSetup = true;
			isDayTime = CityController.instance.communicator.isDayTime;
			CheckShouldSpawn();
		}
	}

	private void OnDestroy()
	{
		if (Application.isPlaying)
		{
			if (CityController.instance != null)
			{
				CityController.instance.communicator.StartDayTime -= HandleStartDayTime;
			}
			if (CityController.instance != null)
			{
				CityController.instance.communicator.StartNightTime -= HandleStartNightTime;
			}
		}
	}

	private void HandleStartDayTime()
	{
		isDayTime = true;
		CheckShouldSpawn();
	}

	private void HandleStartNightTime()
	{
		isDayTime = false;
		CheckShouldSpawn();
	}

	private void CheckShouldSpawn()
	{
		if ((Tutorial.instance != null && !Tutorial.instance.CheckShouldAllowCoinSpawn()) || (timeOfDay == TimeOfDay.Night && isDayTime) || (timeOfDay == TimeOfDay.Day && !isDayTime))
		{
			HideCoins();
		}
		else if (base.gameObject.activeInHierarchy && (!(spawnChance < 1f) || !(spawnChance <= Random.value)))
		{
			SpawnCoins();
		}
	}

	private void HideCoins()
	{
		for (int i = 0; i < coins.Count; i++)
		{
			coins[i].gameObject.SetActive(false);
		}
	}

	private string shortGUID()
	{
		return guid.Substring(0, Mathf.Min(6, guid.Length));
	}

	public void CoinPickedUp(int coinNumber)
	{
		SaveUtility.SetInt(shortGUID() + "_COIN_" + coinNumber.ToString(), 1, false);
	}

	private bool HasPickedUpCoinForDay(int coinNumber)
	{
		return SaveUtility.GetInt(shortGUID() + "_COIN_" + coinNumber.ToString()) == 1;
	}

	private void ClearSavedPickedUpCoins()
	{
		int savedDay = SaveUtility.GetInt(shortGUID() + "_DAY", 0);
		int currentDay = CityController.instance.communicator.currentDay;
		if (savedDay >= currentDay)
		{
			return;
		}
		SaveUtility.SetInt(shortGUID() + "_DAY", currentDay, false);
		for (int i = 0; i < amount; i++)
		{
			SaveUtility.GameSaveData.DeleteKey(shortGUID() + "_COIN_" + i.ToString());
		}
		for (int j = 0; j < coins.Count; j++)
		{
			coins[j].collected = false;
		}
	}

	private void SpawnCoins()
	{
		ClearSavedPickedUpCoins();
		if (coins.Count < 1)
		{
			Vector3 position = base.transform.position;
			for (int i = 0; i < amount; i++)
			{
				CoinPickup coinPickup = ObjectPool.GetObjectFromResource<CoinPickup>("Prefabs/GUI/CityCoin", position, true);
				coinPickup.collected = false;
				coinPickup.coinSpawner = this;
				coinPickup.coinNumber = i;
				coinPickup.transform.parent = base.transform;
				coinPickup.transform.localEulerAngles = Vector3.zero;
				position += base.transform.forward * spacing;
				coins.Add(coinPickup);
				if (HasPickedUpCoinForDay(i))
				{
					coinPickup.gameObject.SetActive(false);
				}
			}
			return;
		}
		for (int j = 0; j < coins.Count; j++)
		{
			CoinPickup coinPickup2 = coins[j];
			if (coinPickup2.collected || HasPickedUpCoinForDay(coinPickup2.coinNumber))
			{
				coinPickup2.gameObject.SetActive(false);
			}
			else
			{
				coinPickup2.gameObject.SetActive(true);
			}
		}
	}

	// not translated: editor-only gizmo drawing
	private void OnDrawGizmosSelected()
	{
	}
}
