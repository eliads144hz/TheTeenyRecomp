using System;
using System.Collections;
using System.Diagnostics;
using UnityEngine;

public class CityHotel : MonoBehaviour, IInteractiveBuilding
{
	public PathNode entranceNode;

	public Animator animator;

	private bool isResting;

	private Action<bool> OpenStatusUpdated__BackingField;

	public Action interactionFunction
	{
		get
		{
			return HandleOnHotelDown;
		}
	}

	public event Action<bool> OpenStatusUpdated
	{
		add
		{
			OpenStatusUpdated__BackingField = (Action<bool>)Delegate.Combine(OpenStatusUpdated__BackingField, value);
		}
		remove
		{
			OpenStatusUpdated__BackingField = (Action<bool>)Delegate.Remove(OpenStatusUpdated__BackingField, value);
		}
	}

	private void OnEnable()
	{
		GetComponent<tk2dUIItem>().OnClick += HandleOnHotelDown;
	}

	private void OnDisable()
	{
		GetComponent<tk2dUIItem>().OnClick -= HandleOnHotelDown;
	}

	private void Start()
	{
		if (entranceNode == null && CityController.instance != null)
		{
			entranceNode = CityController.instance.GetNearestPathNodeToPosition(base.transform.position, false);
		}
	}

	private void HandleOnHotelDown()
	{
		if (FlashSaleController.instance.FlashSaleActive || Tutorial.instance.currentStep == Tutorial.Step.CityTutorialViewMapStart)
		{
			return;
		}
		if (entranceNode == null)
		{
			entranceNode = CityController.instance.GetNearestPathNodeToPosition(base.transform.position, false);
		}
		if (animator != null)
		{
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_wes_boing", GFAudioManager.SFX_GROUP, string.Empty);
			animator.Play("ShopBuilding_AnimTap");
		}
		if (CityController.instance.cityCharacter.CurrentNode == entranceNode)
		{
			EnterHotel();
			return;
		}
		CityController.instance.cityCharacter.MoveToInteractiveNode(entranceNode, EnterHotel);
		CityController.instance.pinchZoomer.ZoomIn();
	}

	private void EnterHotel()
	{
		if (!isResting)
		{
			string mainMessage = Language.Get("SKIPTO_NIGHT", "MENUS,GUI");
			if (!CityController.instance.communicator.isDayTime)
			{
				mainMessage = Language.Get("SKIPTO_DAY", "MENUS,GUI");
			}
			CityController.instance.cityCharacter.StopMove(true, true);
			CityController.instance.hotelDialogBox.ShowDialogBox(mainMessage, StartRest, null, Player.instance.currency >= GameManager.instance.gameSettings.hotelCost, StartRestDenied);
		}
	}

	private void StartRest()
	{
		StartCoroutine(StartRestDelayed());
	}

	[DebuggerHidden]
	private IEnumerator StartRestDelayed()
	{
		yield return new WaitForSeconds(0.5f);
		int time = 0;
		isResting = true;
		time = ((!CityController.instance.communicator.isDayTime) ? ((int)CityController.instance.communicator.fullCycleRealSeconds + 1) : ((int)(CityController.instance.communicator.fullCycleRealSeconds * 0.5f) + 1));
		CityController.instance.communicator.SetCurrentTime(time);
		CityController.instance.walletGUI.AddToWallet(-GameManager.instance.gameSettings.hotelCost);
		StartCoroutine("EndRest");
	}

	[DebuggerHidden]
	private IEnumerator EndRest()
	{
		yield return new WaitForSeconds(3f);
		isResting = false;
	}

	private void StartRestDenied()
	{
		CityController.instance.DisplayNotEnoughLooseChange(0.5f, 1.5f);
	}
}
