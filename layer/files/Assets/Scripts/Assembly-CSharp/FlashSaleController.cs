using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using TouchScript.Gestures;
using TMPro;
using UnityEngine;

public class FlashSaleController : MonoBehaviour
{
	public static FlashSaleController instance;

	private Action FlashSaleStarted__BackingField;

	private Action FlashSaleIntroStarted__BackingField;

	private Action FlashSaleEnded__BackingField;

	public GameObject flashSaleTitle;

	public GameObject flashSaleFailedTitle;

	public AudioClip flashSaleMusic;

	private float flashSaleTimer;

	private float originalMoveSpeed;

	private List<GameObject> ticketObjs;

	private List<GameObject> boostObjs;

	private GameObject countdownObj;

	private BattleCountdown battleCountdown;

	private float originalApproachFactor;

	private GameObject endCountdown;

	private TextMeshPro endCountdownText;

	private Animator endCountdownAnimator;

	private bool endingCountdownStarted;

	private bool headBackMessagePlayed;

	private int entryFee;

	private string[] flashSaleVONames = new string[7] { "sfx_vo_robin_flashsale1_kpr1", "sfx_vo_robin_flashsale1_kpr2", "sfx_vo_robin_flashsale2_kpr1", "sfx_vo_robin_flashsale2_kpr2", "sfx_vo_robin_flashsale3_kpr", "sfx_vo_robin_flashsale4_kpr", "sfx_vo_robin_flashsale4_kpr2" };

	private bool hasBoughtFlashSale;

	private float elapsedTime;

	private float sfxTimer;

	private bool introSequenceActive;

	private bool flashSaleActive;

	private bool failureObjActive;

	private float timeFlashSaleStarted;

	public bool IntroSequenceActive
	{
		get
		{
			return introSequenceActive;
		}
	}

	public bool FlashSaleActive
	{
		get
		{
			return flashSaleActive;
		}
	}

	public bool FailureObjActive
	{
		get
		{
			return failureObjActive;
		}
	}

	public bool EnterShopDelayed
	{
		get
		{
			if (!flashSaleActive)
			{
				return false;
			}
			return Time.time < timeFlashSaleStarted + 5f;
		}
	}

	public event Action FlashSaleStarted
	{
		add
		{
			FlashSaleStarted__BackingField = (Action)Delegate.Combine(FlashSaleStarted__BackingField, value);
		}
		remove
		{
			FlashSaleStarted__BackingField = (Action)Delegate.Remove(FlashSaleStarted__BackingField, value);
		}
	}

	public event Action FlashSaleIntroStarted
	{
		add
		{
			FlashSaleIntroStarted__BackingField = (Action)Delegate.Combine(FlashSaleIntroStarted__BackingField, value);
		}
		remove
		{
			FlashSaleIntroStarted__BackingField = (Action)Delegate.Remove(FlashSaleIntroStarted__BackingField, value);
		}
	}

	public event Action FlashSaleEnded
	{
		add
		{
			FlashSaleEnded__BackingField = (Action)Delegate.Combine(FlashSaleEnded__BackingField, value);
		}
		remove
		{
			FlashSaleEnded__BackingField = (Action)Delegate.Remove(FlashSaleEnded__BackingField, value);
		}
	}

	private void Awake()
	{
		if (instance == null)
		{
			instance = this;
		}
	}

	private void OnDestroy()
	{
		if (instance == this)
		{
			instance = null;
		}
	}

	private void OnEnable()
	{
		Player.instance.RemoveCurrencyTickets(Player.instance.currencyTickets);
	}

	private void OnDisable()
	{
		if (CityController.instance != null)
		{
			CityController.instance.pinchZoomer.CamReachedTargetPos -= HandleCameraZoomIn_StartGame;
		}
	}

	public void ShowFlashSaleDialogBox(bool freeFlashSale = false)
	{
		CityDialogBox flashSaleDialogBox = CityController.instance.flashSaleDialogBox;
		hasBoughtFlashSale = false;
		entryFee = ((!freeFlashSale) ? GameManager.instance.flashSaleSettings.entryFee : 0);
		flashSaleDialogBox.ShowDialogBox(StartFlashSale, BuyFlashSale, entryFee <= Player.instance.currency, BuyFlashSaleDenied);
		flashSaleDialogBox.Cancelled += CancelledFlashSaleDialog;
		if (flashSaleDialogBox.confirmBtnMessageTextSecondary != null)
		{
			flashSaleDialogBox.confirmBtnMessageTextSecondary.text = entryFee.ToString();
		}
	}

	private void BuyFlashSale()
	{
		hasBoughtFlashSale = true;
		CityController.instance.walletGUI.AddToWallet(-entryFee);
	}

	private void BuyFlashSaleDenied()
	{
		CityController.instance.DisplayNotEnoughLooseChange(0.5f, 1.5f);
	}

	private void CancelledFlashSaleDialog()
	{
		if (hasBoughtFlashSale)
		{
			hasBoughtFlashSale = false;
			CityController.instance.walletGUI.AddToWallet(entryFee);
		}
	}

	public void StartFlashSale()
	{
		if (FlashSaleIntroStarted__BackingField != null)
		{
			FlashSaleIntroStarted__BackingField();
		}
		StartCoroutine(IntroSequence());
	}

	[DebuggerHidden]
	private IEnumerator IntroSequence()
	{
		introSequenceActive = true;
		headBackMessagePlayed = false;
		endingCountdownStarted = false;
		CityController.instance.cityCharacter.StopMove(true, true);
		CityController.instance.cityCharacter.AllowInput = false;
		GUICamera.instance.anchorUpperLeft.gameObject.SetActive(false);
		yield return new WaitForEndOfFrame();
		CityController.instance.StopMusic();
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_flashsale_logointro", GFAudioManager.SFX_GROUP, string.Empty);
		CityController.instance.pauseScreen.SetTitleButtonAllowed(false);
		CityController.instance.pinchZoomer.allowPinchZoom = false;
		CityController.instance.pinchZoomer.allowDoubleClickZoomIn = false;
		GUICamera.instance.anchorUpperRight.gameObject.SetActive(false);
		GameUI.instance.HideCommunicator();
		GameUI.instance.HideMySquad();
		GameUI.instance.mySquad.SetActive(false);
		yield return new WaitForSeconds(0.5f);
		flashSaleTitle.SetActive(true);
		Animator flashSaleAnimator = flashSaleTitle.GetComponentInChildren<Animator>();
		while (flashSaleAnimator.NormalizedTime() < 0.99f)
		{
			yield return null;
		}
		CityController.instance.PlayMusic(flashSaleMusic, false);
		flashSaleTitle.SetActive(false);
		originalApproachFactor = CityController.instance.pinchZoomer.approachFactor;
		CityController.instance.zoomType = ZoomType.FlashSale;
		CityController.instance.pinchZoomer.approachFactor = 3f;
		CityController.instance.pinchZoomer.ZoomOut(225f, true);
		StartCoroutine(LerpCameraToCenterMap());
		PanGesture panGesture = CityController.instance.cameraHolder.GetComponentInChildren<PanGesture>();
		panGesture.enabled = false;
		if (!GameManager.instance.flashSaleSettings.useRandomItemSetups)
		{
			FlashSaleSetupManager.instance.CreateRandomSaleSetup(out boostObjs, out ticketObjs);
		}
		else
		{
			SetUpFlashSaleObjs();
		}
		yield return StartCoroutine(CascadeLandmarkIcons());
		GameUI.instance.ShowCommunicator();
		GameUI.instance.ShowMySquad();
		// The binary calls the private Communicator.ActivateFlashSale, whose compiled body is shared with the public ShowFlashSaleTimer.
		CityController.instance.communicator.ShowFlashSaleTimer(GameManager.instance.flashSaleSettings.duration);
		countdownObj = ObjectPool.GetObjectFromResource("Prefabs/GUI/Battle/Battle_CountDown", Vector3.zero, true);
		countdownObj.transform.parent = GUICamera.instance.anchorMiddleCenter;
		countdownObj.transform.localPosition = Vector3.zero;
		countdownObj.GetComponent<BattleCountdown>().allowBonusTapping = false;
		battleCountdown = countdownObj.GetComponent<BattleCountdown>();
		for (int i = 3; i >= 1; i--)
		{
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_flashsale_countdown", GFAudioManager.SFX_GROUP, string.Empty);
			battleCountdown.ShowNumber(i);
			yield return new WaitForSeconds(1.05f);
		}
		GUICamera.instance.anchorUpperLeft.gameObject.SetActive(true);
		GUICamera.instance.anchorUpperRight.gameObject.SetActive(true);
		panGesture.enabled = true;
		CityController.instance.walletGUI.Show();
		CityController.instance.SetMagnifyingGlassActive(false);
		CityController.instance.SetTitanTowerBtnActive(false);
		CityController.instance.pinchZoomer.approachFactor = originalApproachFactor;
		CityController.instance.pinchZoomer.ZoomIn(20f, true);
		CityController.instance.pinchZoomer.CamReachedTargetPos += HandleCameraZoomIn_StartGame;
	}

	private void HandleCameraZoomIn_StartGame()
	{
		CityController.instance.pinchZoomer.CamReachedTargetPos -= HandleCameraZoomIn_StartGame;
		battleCountdown.ShowGo();
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_flashsale_go", GFAudioManager.SFX_GROUP, string.Empty);
		introSequenceActive = false;
		originalMoveSpeed = CityController.instance.cityCharacter.moveSpeed;
		CityController.instance.cityCharacter.SetMoveSpeed(GameManager.instance.flashSaleSettings.moveSpeedBase);
		CityController.instance.communicator.StartFlashSale();
		CityController.instance.cityCharacter.AllowInput = true;
		flashSaleActive = true;
		flashSaleTimer = GameManager.instance.flashSaleSettings.duration;
		UnityEngine.Debug.Log("Set Start Time!");
		timeFlashSaleStarted = Time.time;
		if (FlashSaleStarted__BackingField != null)
		{
			FlashSaleStarted__BackingField();
		}
	}

	[DebuggerHidden]
	private IEnumerator LerpCameraToCenterMap()
	{
		float currentLerp = 0f;
		float lerpTime = 0.5f;
		float t = 0f;
		Transform cameraHolder = CityController.instance.cameraHolder;
		Vector3 startingPos = cameraHolder.position;
		Vector3 endPos = new Vector3(3.6f, 0f, -11.5f);
		while (t < 1f)
		{
			currentLerp += Time.deltaTime;
			if (currentLerp > lerpTime)
			{
				currentLerp = lerpTime;
			}
			t = currentLerp / lerpTime;
			cameraHolder.position = Vector3.Lerp(startingPos, endPos, t);
			yield return null;
		}
		cameraHolder.position = endPos;
	}

	private void Update()
	{
		if (!flashSaleActive)
		{
			return;
		}
		flashSaleTimer -= Time.deltaTime;
		if (flashSaleTimer > 13f || endingCountdownStarted)
		{
			if (flashSaleTimer > 13f && endingCountdownStarted)
			{
				endingCountdownStarted = false;
				ObjectPool.PoolObject(endCountdown, false);
			}
		}
		else
		{
			elapsedTime = 0f;
			endingCountdownStarted = true;
			if (endCountdown == null || !endCountdown.activeInHierarchy)
			{
				endCountdown = ObjectPool.GetObjectFromResource("Prefabs/FlashSale/FlashSale_Countdown", Vector3.zero, true);
				endCountdown.transform.position = GUICamera.instance.anchorMiddleCenter.transform.position;
				endCountdownText = endCountdown.transform.Find("Anim_GRP/CountdownText").GetComponent<TextMeshPro>();
				endCountdownAnimator = endCountdown.GetComponentInChildren<Animator>();
				GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_flashsale_getbacktothestore", GFAudioManager.SFX_GROUP, string.Empty);
			}
			if (!headBackMessagePlayed)
			{
				headBackMessagePlayed = true;
				endCountdownAnimator.Play("FlashSale_CountdownHeadBack_Anim", 0, 0f);
			}
		}
		if (flashSaleTimer < 12f)
		{
			elapsedTime += Time.deltaTime;
		}
		if (flashSaleTimer < 11f && flashSaleTimer >= 1f && elapsedTime >= 1f && endCountdownText != null)
		{
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_flashsale_timerunningoutcountdown", GFAudioManager.SFX_GROUP, string.Empty);
			endCountdownAnimator.Play("FlashSale_CountdownNumber_Anim", 0, 0f);
			endCountdownText.text = ((int)flashSaleTimer).ToString();
			elapsedTime = 0f;
		}
		sfxTimer -= Time.deltaTime;
		if (sfxTimer <= 0f)
		{
			AudioSource voSource = GFAudioManager.instance.PlayClipFromResources("Audio/VO/" + flashSaleVONames[UnityEngine.Random.Range(0, flashSaleVONames.Length)], GFAudioManager.VOICEOVER_GROUP, string.Empty);
			CityController.instance.RegisterCityVO(voSource);
			sfxTimer = 5f;
		}
		if (flashSaleTimer <= 0f)
		{
			EndFlashSale(false);
		}
	}

	public void AddTime()
	{
		float timeAddedOnTicketPickup = GameManager.instance.flashSaleSettings.timeAddedOnTicketPickup;
		flashSaleTimer += timeAddedOnTicketPickup;
		CityController.instance.communicator.AddFlashSaleTime(timeAddedOnTicketPickup);
	}

	private void SetUpFlashSaleObjs()
	{
		List<PathNode> reachableNodes = CityController.instance.cityCharacter.GetReachableNodes();
		ticketObjs = new List<GameObject>();
		boostObjs = new List<GameObject>();
		int numTicketsOnMap = GameManager.instance.flashSaleSettings.numTicketsOnMap;
		int numBoostsOnMap = GameManager.instance.flashSaleSettings.numBoostsOnMap;
		for (int i = 0; i < GameManager.instance.flashSaleSettings.ticketsToAddOnMission.Count; i++)
		{
			FlashSaleTicketsToAddOnMission flashSaleTicketsToAddOnMission = GameManager.instance.flashSaleSettings.ticketsToAddOnMission[i];
			if (Player.instance.HasMissionCompleted(flashSaleTicketsToAddOnMission.missionUID))
			{
				numTicketsOnMap += flashSaleTicketsToAddOnMission.ticketsToAdd;
				numBoostsOnMap += flashSaleTicketsToAddOnMission.boostsToAdd;
			}
		}
		UnityEngine.Debug.LogFormat("Creating {0} tickets for Flash Sale", numTicketsOnMap);
		while (numTicketsOnMap > 0 && reachableNodes.Count >= 1)
		{
			int index = UnityEngine.Random.Range(0, reachableNodes.Count);
			PathNode pathNode = reachableNodes[index];
			if (Vector3.Distance(pathNode.transform.position, CityController.instance.cityCharacter.transform.position) > 2f)
			{
				GameObject objectFromResource = ObjectPool.GetObjectFromResource("Prefabs/FlashSale/FlashSaleTicket", pathNode.transform.position, true);
				ticketObjs.Add(objectFromResource);
				numTicketsOnMap--;
			}
			reachableNodes.RemoveAt(index);
		}
		UnityEngine.Debug.LogFormat("Creating {0} boosts for Flash Sale", numBoostsOnMap);
		while (numBoostsOnMap > 0 && reachableNodes.Count >= 1)
		{
			int index2 = UnityEngine.Random.Range(0, reachableNodes.Count);
			PathNode pathNode2 = reachableNodes[index2];
			if (Vector3.Distance(pathNode2.transform.position, CityController.instance.cityCharacter.transform.position) > 2f)
			{
				GameObject objectFromResource2 = ObjectPool.GetObjectFromResource("Prefabs/FlashSale/FlashSale_Boost", pathNode2.transform.position, true);
				objectFromResource2.GetComponent<FlashSaleBoostPickup>().boostType = (FlashSaleBoostPickup.BoostType)((UnityEngine.Random.value >= 0.5f) ? 1 : 0);
				boostObjs.Add(objectFromResource2);
				numBoostsOnMap--;
			}
			reachableNodes.RemoveAt(index2);
		}
	}

	[DebuggerHidden]
	private IEnumerator CascadeLandmarkIcons()
	{
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();
		List<Landmark> ticketLandmarks = new List<Landmark>();
		for (int i = 0; i < ticketObjs.Count; i++)
		{
			ticketLandmarks.Add(ticketObjs[i].GetComponentInChildren<Landmark>());
		}
		for (int j = 0; j < ticketLandmarks.Count; j++)
		{
			Landmark landmark = ticketLandmarks[j];
			if (landmark.IsIconSetup)
			{
				landmark.ResetLandmarkIcon();
			}
			landmark.icon.gameObject.SetActive(false);
		}
		ticketLandmarks.Sort(SortByX);
		yield return new WaitForSeconds(0.65f);
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_flashsale_ticketsappear", GFAudioManager.SFX_GROUP, string.Empty);
		int count = ticketLandmarks.Count;
		for (int k = 0; k < count; k++)
		{
			ticketLandmarks[k].icon.gameObject.SetActive(true);
			yield return new WaitForSeconds(1f / (float)count);
		}
		yield return new WaitForSeconds(2f);
	}

	private int SortByX(Landmark a, Landmark b)
	{
		return a.transform.position.x.CompareTo(b.transform.position.x);
	}

	public void EndFlashSale(bool enteredStore)
	{
		flashSaleActive = false;
		CityController.instance.zoomType = ZoomType.Normal;
		CityController.instance.SetMagnifyingGlassActive(true);
		CityController.instance.SetTitanTowerBtnActive(true);
		CityController.instance.cityCharacter.FlashSaleEnded(originalMoveSpeed);
		CityController.instance.pinchZoomer.allowPinchZoom = true;
		CityController.instance.pinchZoomer.allowDoubleClickZoomIn = true;
		GameUI.instance.mySquad.SetActive(true);
		CityController.instance.StopMusic();
		CityController.instance.StopAllCityVO();
		if (enteredStore)
		{
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_flashsale_end", GFAudioManager.SFX_GROUP, string.Empty);
			CityController.instance.pinchZoomer.ZoomOut(true);
			CityController.instance.pinchZoomer.ZoomIn(true);
			CityController.instance.communicator.EndFlashSale();
			CityController.instance.pauseScreen.SetTitleButtonAllowed(true);
		}
		else
		{
			CityController.instance.walletGUI.AddToWalletTickets(-Player.instance.currencyTickets, false);
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_flashsale_lose", GFAudioManager.SFX_GROUP, string.Empty);
			StartCoroutine(PlayFlashSaleFailedAnim());
			StartCoroutine(ResumeCityMusicAfterDelay(3.192f));
		}
		countdownObj.GetComponent<BattleCountdown>().allowBonusTapping = true;
		ObjectPool.PoolObject(countdownObj, false);
		battleCountdown = null;
		for (int num = ticketObjs.Count - 1; num >= 0; num--)
		{
			ObjectPool.PoolObject(ticketObjs[num], false);
		}
		ticketObjs.Clear();
		ticketObjs = null;
		for (int num2 = boostObjs.Count - 1; num2 >= 0; num2--)
		{
			ObjectPool.PoolObject(boostObjs[num2], false);
		}
		boostObjs.Clear();
		boostObjs = null;
		if (FlashSaleEnded__BackingField != null)
		{
			FlashSaleEnded__BackingField();
		}
	}

	[DebuggerHidden]
	private IEnumerator PlayFlashSaleFailedAnim()
	{
		flashSaleFailedTitle.SetActive(true);
		failureObjActive = true;
		yield return new WaitForEndOfFrame();
		Animator failedAnimator = flashSaleFailedTitle.GetComponentInChildren<Animator>();
		while (failedAnimator.NormalizedTime() < 0.99f)
		{
			yield return null;
		}
		CityController.instance.pinchZoomer.approachFactor = 3f;
		CityController.instance.pinchZoomer.ZoomOut(false);
		CityController.instance.pinchZoomer.ZoomIn(false);
		CityController.instance.pinchZoomer.ZoomedIn += ZoomInOutDuringFailAnim;
		CityController.instance.pinchZoomer.ZoomedOut += ZoomInOutDuringFailAnim;
		CityController.instance.communicator.EndFlashSale();
		CityController.instance.walletGUI.UpdateCurrencySprite();
		CityController.instance.pauseScreen.SetTitleButtonAllowed(true);
		flashSaleFailedTitle.SetActive(false);
		failureObjActive = false;
		yield return new WaitForSeconds(2f);
		CityController.instance.pinchZoomer.approachFactor = originalApproachFactor;
		CityController.instance.pinchZoomer.ZoomedIn -= ZoomInOutDuringFailAnim;
		CityController.instance.pinchZoomer.ZoomedOut -= ZoomInOutDuringFailAnim;
	}

	[DebuggerHidden]
	private IEnumerator ResumeCityMusicAfterDelay(float delay)
	{
		yield return new WaitForSeconds(delay);
		AudioClip theme = CityController.instance.GetThemeForCurrentDistrict();
		CityController.instance.PlayMusic(theme, false);
	}

	private void ZoomInOutDuringFailAnim()
	{
		CityController.instance.pinchZoomer.approachFactor = originalApproachFactor;
		CityController.instance.pinchZoomer.ZoomedIn -= ZoomInOutDuringFailAnim;
		CityController.instance.pinchZoomer.ZoomedOut -= ZoomInOutDuringFailAnim;
	}
}
