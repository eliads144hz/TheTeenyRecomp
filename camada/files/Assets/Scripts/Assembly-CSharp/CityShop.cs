using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using TMPro;
using UnityEngine;

public class CityShop : MonoBehaviour, IInteractiveBuilding
{
	[HideInInspector]
	public ShopType shopType;

	public bool isFlashSaleShop;

	[HideInInspector]
	public ShopInventory inventory;

	[HideInInspector]
	public int shopUID;

	[HideInInspector]
	public TimeOfDay timeOfDay;

	[HideInInspector]
	public bool handleBreakingNews;

	[HideInInspector]
	public int newsFlashUID = -1;

	public PathNode entranceNode;

	private bool isDayTime;

	private bool isOpen;

	private bool isSetup;

	private bool isForceClosed;

	private ShopDefinition shopDef;

	private CityShopSign shopSign;

	private Animator _animator;

	private float previousMinScale = 0.4f;

	private GameObject landmarkIconTimerObj;

	private AnimatorDisabler _animatorDisabler;

	private Action<bool> OpenStatusUpdated__BackingField;

	private Animator animator
	{
		get
		{
			if (_animator == null)
			{
				Transform target = base.transform;
				if (isFlashSaleShop)
				{
					target = target.parent;
				}
				_animator = target.GetComponent<Animator>();
			}
			return _animator;
		}
	}

	private AnimatorDisabler animatorDisabler
	{
		get
		{
			if (_animatorDisabler == null)
			{
				_animatorDisabler = animator.gameObject.GetComponent<AnimatorDisabler>();
			}
			return _animatorDisabler;
		}
	}

	public Action interactionFunction
	{
		get
		{
			return HandleOnShopDown;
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
		GetComponent<tk2dUIItem>().OnClick += HandleOnShopDown;
		if (isFlashSaleShop)
		{
			shopSign = base.transform.parent.GetComponentInChildren<CityShopSign>(true);
		}
		else
		{
			shopSign = GetComponentInChildren<CityShopSign>(true);
		}
		StartCoroutine("DelayStart");
	}

	private void OnDisable()
	{
		GetComponent<tk2dUIItem>().OnClick -= HandleOnShopDown;
		entranceNode = null;
		if (isSetup)
		{
			isSetup = false;
			if (CityController.instance != null)
			{
				CityController.instance.communicator.NewsFlashStarted -= HandleNewsFlashStarted;
				CityController.instance.communicator.NewsFlashEnded -= HandleNewsFlashEnded;
				CityController.instance.communicator.StartDayTime -= HandleStartDayTime;
				CityController.instance.communicator.StartNightTime -= HandleStartNightTime;
				CityController.instance.cityShops.Remove(this);
			}
		}
	}

	[DebuggerHidden]
	private IEnumerator DelayStart()
	{
		yield return new WaitForEndOfFrame();
		SetupCityShop();
	}

	[DebuggerHidden]
	private IEnumerator Start()
	{
		yield return new WaitForEndOfFrame();
		SetupCityShop();
		if (!isFlashSaleShop && System.Environment.GetEnvironmentVariable("PORT_SHOP") != null) StartCoroutine(PortEnterShop()); // PORTDEBUG-TEMP
	}

	private void SetupCityShop()
	{
		if (isSetup)
		{
			return;
		}
		isSetup = true;
		if (GetComponent<Landmark>() != null)
		{
			Landmark landmark = GetComponent<Landmark>();
			if (landmark != null)
			{
				landmark.zoomedInSettings.hideAtMinScale = true;
				landmark.zoomedInSettings.minScale = 0.4f;
				landmark.UpdateZoomSettings();
			}
			if (landmark.icon == null)
			{
				landmark.ResetLandmarkIcon();
			}
		}
		CityController.instance.communicator.NewsFlashStarted += HandleNewsFlashStarted;
		CityController.instance.communicator.NewsFlashEnded += HandleNewsFlashEnded;
		CityController.instance.communicator.StartDayTime += HandleStartDayTime;
		CityController.instance.communicator.StartNightTime += HandleStartNightTime;
		CityController.instance.cityShops.Add(this);
		if (isFlashSaleShop)
		{
			FlashSaleController.instance.FlashSaleStarted += HandleFlashSaleStarted;
			FlashSaleController.instance.FlashSaleEnded += HandleFlashSaleEnded;
		}
		shopDef = GameManager.instance.shopDatabase.GetShopDef(shopUID);
		shopType = shopDef.shopType;
		isOpen = false;
		timeOfDay = shopDef.timeOfDay;
		isDayTime = CityController.instance.communicator.isDayTime;
		CheckShouldBeOpen();
		if (entranceNode == null)
		{
			List<PathNode> nodes = new List<PathNode>(UnityEngine.Object.FindObjectsOfType<PathNode>());
			PathNode closest = null;
			float closestDistance = float.PositiveInfinity;
			for (int i = 0; i < nodes.Count; i++)
			{
				PathNode node = nodes[i];
				float distance = Vector3.Distance(node.transform.position, base.transform.position);
				if (distance < closestDistance)
				{
					closest = node;
					closestDistance = distance;
				}
			}
			if (closest != null)
			{
				entranceNode = closest;
			}
		}
		CheckShouldHandleNewsFlash();
	}

	private void CheckShouldHandleNewsFlash()
	{
		handleBreakingNews = false;
		for (int i = 0; i < shopDef.newsFlashes.Count; i++)
		{
			if (CityController.instance.communicator.IsActiveNewsFlash(shopDef.newsFlashes[i]))
			{
				handleBreakingNews = true;
				break;
			}
		}
	}

	private void HandleStartDayTime()
	{
		isDayTime = true;
		CheckShouldBeOpen();
	}

	private void HandleStartNightTime()
	{
		isDayTime = false;
		CheckShouldBeOpen();
	}

	private void HandleNewsFlashEnded(NewsFlash obj)
	{
		if (handleBreakingNews)
		{
			Landmark landmark = GetComponent<Landmark>();
			if (landmark != null)
			{
				landmark.ResetSpriteIcon();
				landmark.zoomedInSettings.hideAtMinScale = true;
				landmark.zoomedInSettings.minScale = previousMinScale;
				landmark.UpdateZoomSettings();
			}
			if (landmarkIconTimerObj != null)
			{
				UnityEngine.Object.Destroy(landmarkIconTimerObj);
			}
		}
		CheckShouldHandleNewsFlash();
	}

	private void HandleNewsFlashStarted(NewsFlash obj)
	{
		CheckShouldHandleNewsFlash();
		if (shopDef.opensWithNewsFlash)
		{
			CheckShouldBeOpen();
		}
		if (handleBreakingNews)
		{
			Landmark landmark = GetComponent<Landmark>();
			landmark.UpdateSpriteIcon("gui_citynotifiers_newsflash");
			landmark.zoomedInSettings.hideAtMinScale = false;
			previousMinScale = landmark.zoomedInSettings.minScale;
			landmark.zoomedInSettings.minScale = 0.85f;
			landmark.UpdateZoomSettings();
			if (obj.showTimer)
			{
				landmarkIconTimerObj = UnityEngine.Object.Instantiate(Resources.Load("Prefabs/GUI/LandmarkIconCountdownText") as GameObject);
				landmarkIconTimerObj.transform.parent = landmark.icon.sprite.transform;
				landmarkIconTimerObj.transform.localPosition = new Vector3(-14.8f, -0.01f);
				landmarkIconTimerObj.transform.localScale = Vector3.one;
				StartCoroutine(UpdateLandmarkIconTimer(obj));
			}
		}
	}

	[DebuggerHidden]
	private IEnumerator UpdateLandmarkIconTimer(NewsFlash newsFlash)
	{
		float durationTimer = newsFlash.durationTime;
		TextMeshPro timerText = landmarkIconTimerObj.GetComponent<TextMeshPro>();
		NewsFlashData newsFlashData = Player.instance.GetNewsFlashData(newsFlash.uid);
		Communicator communicator = CityController.instance.communicator;
		float displayTime = newsFlashData.timeActive;
		float currentTime = communicator.currentTime;
		while (landmarkIconTimerObj != null)
		{
			currentTime = communicator.currentTime;
			float timeLeft = (float)newsFlash.durationTime - (currentTime - displayTime);
			if (timeLeft <= 0f)
			{
				timeLeft = 0f;
			}
			int mins = (int)timeLeft / 60;
			int sec = (int)(timeLeft % 60f);
			if (mins < 0)
			{
				mins = 0;
			}
			if (sec < 0)
			{
				sec = 0;
			}
			string minStr = ((mins >= 10) ? mins.ToString() : ("0" + mins));
			string secStr = ((sec >= 10) ? sec.ToString() : ("0" + sec));
			timerText.text = minStr + ":" + secStr;
			yield return new WaitForEndOfFrame();
		}
	}

	private void HandleFlashSaleStarted()
	{
		Landmark landmark = GetComponent<Landmark>();
		if (landmark != null)
		{
			landmark.icon.hideAtMinScale = false;
		}
	}

	private void HandleFlashSaleEnded()
	{
		Landmark landmark = GetComponent<Landmark>();
		if (landmark != null)
		{
			landmark.icon.hideAtMinScale = true;
		}
	}

	private void CheckShouldBeOpen()
	{
		bool showIcon = false;
		if (shopDef.opensWithNewsFlash && Player.instance.GetNewsFlashData(shopDef.opensWithNewsFlashUID) == null && !Player.instance.HasCompletedNewsFlash(shopDef.opensWithNewsFlashUID))
		{
			isOpen = false;
			ShowComingSoonSign();
		}
		else
		{
			if (shopDef.opensWithNewsFlash)
			{
				isOpen = true;
			}
			bool unlocked = shopDef.district == CityDistrictType.Downtown;
			int missionUID = -1;
			if (shopDef.district == CityDistrictType.Shady)
			{
				missionUID = 8;
			}
			if (shopDef.district == CityDistrictType.Beach)
			{
				missionUID = 13;
			}
			if (shopDef.district == CityDistrictType.Uptown)
			{
				missionUID = 18;
			}
			if (shopDef.district == CityDistrictType.Prison)
			{
				missionUID = 20;
			}
			if (missionUID >= 0 && Player.instance.GetMissionCompletedData(missionUID) != null)
			{
				unlocked = true;
			}
			if (!unlocked || isForceClosed)
			{
				isOpen = false;
				ShowClosedSign();
			}
			else if (timeOfDay == TimeOfDay.Night && isDayTime)
			{
				ShowClosedUntilNightSign();
				isOpen = false;
			}
			else if (timeOfDay == TimeOfDay.Day && !isDayTime)
			{
				ShowClosedUntilDaySign();
				isOpen = false;
			}
			else
			{
				HideShopSign();
				isOpen = true;
				showIcon = true;
			}
		}
		StartCoroutine(showIcon ? "ShowLandmarkIcon" : "HideLandmarkIcon");
		if (OpenStatusUpdated__BackingField != null)
		{
			OpenStatusUpdated__BackingField(isOpen);
		}
	}

	[DebuggerHidden]
	private IEnumerator ShowLandmarkIcon()
	{
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();
		Landmark landmark = GetComponent<Landmark>();
		if (landmark != null && landmark.icon != null)
		{
			landmark.icon.visible = true;
			landmark.zoomedInSettings.visible = true;
			landmark.zoomedOutSettings.visible = true;
			landmark.icon.gameObject.SetActive(true);
		}
	}

	[DebuggerHidden]
	private IEnumerator HideLandmarkIcon()
	{
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();
		Landmark landmark = GetComponent<Landmark>();
		if (landmark != null && landmark.icon != null)
		{
			landmark.icon.visible = false;
			landmark.zoomedInSettings.visible = false;
			landmark.zoomedOutSettings.visible = false;
			landmark.icon.gameObject.SetActive(false);
		}
	}

	public void ForceClosed()
	{
		ShowClosedSign();
		isOpen = false;
		isForceClosed = true;
		StopShopAnimation();
		if (OpenStatusUpdated__BackingField != null)
		{
			OpenStatusUpdated__BackingField(isOpen);
		}
	}

	public void ForceOpen()
	{
		HideShopSign();
		isOpen = true;
		isForceClosed = false;
		if (OpenStatusUpdated__BackingField != null)
		{
			OpenStatusUpdated__BackingField(true);
		}
		StartCoroutine("ShowLandmarkIcon");
	}

	public void ForceUpdateOpenStatus()
	{
		CheckShouldBeOpen();
	}

	private void HideShopSign()
	{
		if (shopSign != null)
		{
			shopSign.gameObject.SetActive(false);
		}
		PlayShopAnimation();
	}

	private void ShowClosedSign()
	{
		if (shopSign != null)
		{
			shopSign.gameObject.SetActive(true);
			shopSign.ShowClosedSign();
			StopShopAnimation();
		}
	}

	private void ShowComingSoonSign()
	{
		if (shopSign != null)
		{
			shopSign.gameObject.SetActive(true);
			shopSign.ShowComingSoonSign();
			StopShopAnimation();
		}
	}

	private void ShowClosedUntilDaySign()
	{
		if (shopSign != null)
		{
			shopSign.gameObject.SetActive(true);
			shopSign.ShowClosedUntilDaySign();
			StopShopAnimation();
		}
	}

	private void ShowClosedUntilNightSign()
	{
		if (shopSign != null)
		{
			shopSign.gameObject.SetActive(true);
			shopSign.ShowClosedUntilNightSign();
			StopShopAnimation();
		}
	}

	private void PlayShopAnimation()
	{
		if (animator != null)
		{
			if (animatorDisabler != null)
			{
				animatorDisabler.enabled = true;
			}
			animator.Play("ShopBuilding_AnimLoop");
		}
	}

	private void StopShopAnimation()
	{
		if (animator != null)
		{
			animator.Play("ShopBuilding_AnimLoop", 0, 0f);
			animator.enabled = false;
			if (animatorDisabler != null)
			{
				animatorDisabler.enabled = false;
			}
			animator.transform.localScale = Vector3.one;
		}
	}

	private void CheckInventories()
	{
		ShopController.inventory = shopDef.defaultInventory;
		int highestPriority = -1;
		for (int i = 0; i < shopDef.additionalInventories.Count; i++)
		{
			ShopInventorySetup setup = shopDef.additionalInventories[i];
			if (setup.newsFlashInitiated && setup.newsFlashUID >= 0 && Player.instance.GetNewsFlashData(setup.newsFlashUID) != null && setup.inventoryFile != null && setup.priority > highestPriority)
			{
				ShopController.inventory = setup.inventoryFile;
				highestPriority = setup.priority;
			}
		}
	}

	private void HandleOnShopDown()
	{
		if ((Tutorial.instance != null && Tutorial.instance.currentStep == Tutorial.Step.CityTutorialViewMapStart) || (TitleScreenController.instance != null && TitleScreenController.instance.titleScreenActive) || CityReward.instance.showingRewards || !isOpen || (!isFlashSaleShop && FlashSaleController.instance.FlashSaleActive) || !CityController.instance.cityCharacter.AllowInput)
		{
			return;
		}
		UnityEngine.Debug.Log("destory finger");
		UnityEngine.Object.Destroy(Tutorial.instance.findShopTapHand);
		if (CityController.instance.cityCharacter.CurrentNode == entranceNode)
		{
			PreEnterShop();
		}
		else
		{
			CityController.instance.cityCharacter.MoveToInteractiveNode(entranceNode, PreEnterShop);
			CityController.instance.pinchZoomer.ZoomIn(true);
		}
		if (animator != null && animator.enabled)
		{
			animator.Play("ShopBuilding_AnimTap");
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_wes_boing", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
	}

	private void PreEnterShop()
	{
		CityController.instance.cityCharacter.StopMove(true, true);
		if ((TitleScreenController.instance != null && TitleScreenController.instance.titleScreenActive) || CityReward.instance.showingRewards || DayNightCard.instance.isActive)
		{
			return;
		}
		if (isFlashSaleShop)
		{
			if (!FlashSaleController.instance.FlashSaleActive)
			{
				if (!FlashSaleController.instance.FailureObjActive)
				{
					bool freeFlashSale = false;
					if (handleBreakingNews)
					{
						newsFlashUID = -1;
						for (int i = 0; i < shopDef.newsFlashes.Count; i++)
						{
							if (CityController.instance.communicator.IsActiveNewsFlash(shopDef.newsFlashes[i]))
							{
								newsFlashUID = shopDef.newsFlashes[i];
							}
						}
						if (newsFlashUID >= 0)
						{
							freeFlashSale = GameManager.instance.communicatorDatabase.GetNewsFlash(newsFlashUID).newsFlashType == NewsFlashType.FreeFlashSale;
						}
					}
					FlashSaleController.instance.ShowFlashSaleDialogBox(freeFlashSale);
				}
				return;
			}
			if (FlashSaleController.instance.FailureObjActive || FlashSaleController.instance.EnterShopDelayed)
			{
				return;
			}
			FlashSaleController.instance.EndFlashSale(true);
		}
		EnterShop();
	}

	// PORTDEBUG-TEMP: env PORT_SHOP=1 enters the first open, non flash-sale shop 6 s after the city shows (once per run).
	private static bool portShopEntered; // PORTDEBUG-TEMP
	private IEnumerator PortEnterShop() // PORTDEBUG-TEMP
	{
		while (TitleScreenController.instance != null && TitleScreenController.instance.titleScreenActive) yield return null;
		yield return new WaitForSeconds(6f);
		if (portShopEntered || !isOpen) yield break;
		portShopEntered = true;
		UnityEngine.Debug.Log("[PortShop] enter " + name);
		EnterShop();
	}

	private void EnterShop()
	{
		if (CityController.instance.exitingCityScene)
		{
			return;
		}
		CityController.prevPosition = CityController.instance.cityCharacter.transform.position;
		CityController.prevCameraAngleIndex = CityController.instance.curCameraAngleIndex;
		CityController.usePrevPosition = true;
		CityController.instance.communicator.SaveDayAndTime(true);
		SaveUtility.SetString("PlayerPosition", CityController.instance.cityCharacter.gameObject.transform.position.ToString(), false);
		CheckInventories();
		ShopController.shopDef = shopDef;
		ShopController.isFlashSaleShop = isFlashSaleShop;
		CheckShouldHandleNewsFlash();
		if (!handleBreakingNews)
		{
			ShopController.newsFlashUID = -1;
		}
		else
		{
			newsFlashUID = -1;
			for (int i = 0; i < shopDef.newsFlashes.Count; i++)
			{
				if (CityController.instance.communicator.IsActiveNewsFlash(shopDef.newsFlashes[i]))
				{
					newsFlashUID = shopDef.newsFlashes[i];
				}
			}
			ShopController.newsFlashUID = newsFlashUID;
		}
		CityController.instance.ExitCityScene();
		LoadingScreenCover.LoadScene("ShopTest", true, null);
	}
}
