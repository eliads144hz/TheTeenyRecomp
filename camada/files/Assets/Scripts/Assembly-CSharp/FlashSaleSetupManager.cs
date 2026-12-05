using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class FlashSaleSetupManager : MonoBehaviour
{
	public static FlashSaleSetupManager instance;

	private FlashSaleSetup[] allSetups;

	public FlashSaleSetup[] AllSetups
	{
		get
		{
			return allSetups;
		}
	}

	private void Awake()
	{
		instance = this;
	}

	private void OnDestroy()
	{
		instance = null;
	}

	[DebuggerHidden]
	private IEnumerator Start()
	{
		yield return new WaitForEndOfFrame();
		allSetups = GetComponentsInChildren<FlashSaleSetup>(true);
		FlashSaleSetup[] array = allSetups;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].gameObject.SetActive(true);
		}
		yield return new WaitForEndOfFrame();
		base.gameObject.SetActive(false);
	}

	public void CreateRandomSaleSetup(out List<GameObject> boostObjs, out List<GameObject> ticketObjs)
	{
		List<PathNode> reachableNodes = CityController.instance.cityCharacter.GetReachableNodes();
		List<FlashSaleSetup> list = new List<FlashSaleSetup>(allSetups);
		boostObjs = new List<GameObject>();
		ticketObjs = new List<GameObject>();
		for (int num = list.Count - 1; num >= 0; num--)
		{
			FlashSaleSetupObj[] flashSaleObjs = list[num].FlashSaleObjs;
			for (int i = 0; i < flashSaleObjs.Length; i++)
			{
				if (!reachableNodes.Contains(flashSaleObjs[i].spawnNode))
				{
					list.RemoveAt(num);
					break;
				}
			}
		}
		FlashSaleSetup flashSaleSetup = list[Random.Range(0, list.Count)];
		FlashSaleSetupObj[] flashSaleObjs2 = flashSaleSetup.FlashSaleObjs;
		for (int j = 0; j < flashSaleObjs2.Length; j++)
		{
			FlashSaleSetupObj flashSaleSetupObj = flashSaleObjs2[j];
			if (flashSaleSetupObj is BoostSetupObj)
			{
				BoostSetupObj boostSetupObj = (BoostSetupObj)flashSaleSetupObj;
				GameObject objectFromResource = ObjectPool.GetObjectFromResource("Prefabs/FlashSale/FlashSale_Boost", boostSetupObj.spawnNode.transform.position, true);
				FlashSaleBoostPickup component = objectFromResource.GetComponent<FlashSaleBoostPickup>();
				component.boostType = (FlashSaleBoostPickup.BoostType)(boostSetupObj.isNegativeBoost ? 1 : 0);
				component.shouldPatrol = boostSetupObj.shouldPatrol;
				component.loopType = boostSetupObj.patrolLoopType;
				if (boostSetupObj.shouldPatrol)
				{
					component.patrolPath = boostSetupObj.patrolPath;
					component.spawnNode = boostSetupObj.spawnNode;
					component.startMovingTowardStartNode = boostSetupObj.startMovingTowardStartNode;
					if (!boostSetupObj.overridePatrolSpeed)
					{
						if (component.boostType == FlashSaleBoostPickup.BoostType.Normal)
						{
							component.patrolSpeed = GameManager.instance.flashSaleSettings.normalBoostPatrolSpeed;
						}
						else
						{
							component.patrolSpeed = GameManager.instance.flashSaleSettings.negativeBoostPatrolSpeed;
						}
					}
					else
					{
						component.patrolSpeed = boostSetupObj.patrolSpeed;
					}
				}
				boostObjs.Add(objectFromResource);
			}
			else if (flashSaleSetupObj is TicketSetupObj)
			{
				GameObject objectFromResource2 = ObjectPool.GetObjectFromResource("Prefabs/FlashSale/FlashSaleTicket", flashSaleSetupObj.spawnNode.transform.position, true);
				ticketObjs.Add(objectFromResource2);
			}
		}
	}
}
