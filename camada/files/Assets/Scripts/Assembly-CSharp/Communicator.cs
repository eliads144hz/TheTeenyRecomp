using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using TMPro;
using UnityEngine;

public class Communicator : MonoBehaviour
{
	public enum ViewType
	{
		DayNight = 0,
		Mail = 1,
		Missions = 2,
		FlashSale = 3
	}

	public Animator animator;

	public Transform dayNightCycle;

	public float fullCycleRealSeconds;

	public bool isDayTime;

	public bool debugDayTime;

	public int debugDay;

	public int debugTime;

	public int[] debugCompleteMissions;

	private Action StartDayTime__BackingField;

	private Action StartNightTime__BackingField;

	private Action<NewsFlash> NewsFlashStarted__BackingField;

	private Action<NewsFlash> NewsFlashEnded__BackingField;

	public GameObject dayNight;

	public GameObject mail;

	public GameObject mailPopUp;

	public GameObject mailBadge;

	public GameObject missions;

	public GameObject missionsPopUp;

	public GameObject missionTicker;

	public GameObject newsTicker;

	public GameObject sideMissionHeader;

	public BoxCollider2D newsFlashBtnCollider;

	public BoxCollider2D missionsBtnCollider;

	public BoxCollider2D mailBtnCollider;

	public BoxCollider2D antennaBtnCollider;

	public tk2dSprite leftBtnSprite;

	public tk2dSprite rightBtnSprite;

	public tk2dSprite antennaLight;

	public tk2dSprite antennaTail;

	public TextMeshPro missionsText;

	public TextMeshPro missionsNumber;

	public TextMeshPro mailNumber;

	public Animator missionsPopUpAnimator;

	public Animator mailPopUpAnimator;

	public Animator missionTickerAnimator;

	public Animator newsTickerAnimator;

	public tk2dUIScrollableArea missionsScroller;

	public tk2dUIScrollableArea mailScroller;

	public TextMeshPro mailPopUpTitle;

	public TextMeshPro mailPopUpDescr;

	public TextMeshPro mailPopUpSignature;

	public TextMeshPro mailPopUpNewMsgs;

	public CommunicatorMission storyMission;

	public GameObject sideMissionPrototype;

	private List<CommunicatorMission> sideMissions = new List<CommunicatorMission>();

	public TextMeshPro missionTickerHeader;

	public TextMeshPro missionTickerType;

	public TextMeshPro missionTickerType2;

	public TextMeshPro missionTickerNumber;

	public TextMeshPro missionTickerDescText;

	public tk2dSprite missionTickerPin;

	public tk2dSprite missionTickerVersusIcon;

	public GameObject missionTickerVersus;

	public GameObject missionTickerCollect1;

	public GameObject missionTickerCollect2;

	public GameObject missionTickerCollect3;

	public GameObject missionTickerCollect4;

	public GameObject missionTickerCollect5;

	public TextMeshPro newsTickerHeader;

	public TextMeshPro newsTickerDescription;

	public Marquee newsTickerMarquee;

	public GameObject lowerRightAnchor;

	public TextMeshPro flashSaleTimerText;

	public Animator flashSaleTimerAnimator;

	private bool inFlashSaleMode;

	private float flashSaleTimer;

	private int flashSaleTimerPrevSeconds;

	private bool addedMailMission;

	public float deltaRotation;

	public float elapsedTime;

	public int currentDay;

	public int currentTime;

	public int previousTime;

	public int previousDay;

	private List<int> currentMail = new List<int>();

	private List<GameObject> currentNewsFlashes = new List<GameObject>();

	private List<MailMessage> mailMessagesForDay = new List<MailMessage>();

	public List<NewsFlash> newsFlashForDay = new List<NewsFlash>();

	public NewsFlash activeNewsFlash;

	public List<NewsFlash> activeNewsFlashes = new List<NewsFlash>();

	private ViewType activeViewType;

	private ViewType prevViewType;

	private bool _pauseTime;

	private CityController _cityController;

	private int currentMailIndex;

	public List<string> convosPlayed = new List<string>();

	private float newsFlashMinSeparation;

	private List<NewsFlash> newsFlashesShownToday = new List<NewsFlash>();

	private bool waitingForNewsFlash;

	public bool pauseTime
	{
		get
		{
			return _pauseTime;
		}
		set
		{
			_pauseTime = value;
		}
	}

	private CityController cityController
	{
		get
		{
			if (_cityController == null && CityController.instance != null)
			{
				_cityController = CityController.instance;
			}
			return _cityController;
		}
	}

	public bool PopUpActive
	{
		get
		{
			return MissionScrollerActive() || MailScrollerActive();
		}
	}

	public event Action StartDayTime
	{
		add
		{
			StartDayTime__BackingField = (Action)Delegate.Combine(StartDayTime__BackingField, value);
		}
		remove
		{
			StartDayTime__BackingField = (Action)Delegate.Remove(StartDayTime__BackingField, value);
		}
	}

	public event Action StartNightTime
	{
		add
		{
			StartNightTime__BackingField = (Action)Delegate.Combine(StartNightTime__BackingField, value);
		}
		remove
		{
			StartNightTime__BackingField = (Action)Delegate.Remove(StartNightTime__BackingField, value);
		}
	}

	public event Action<NewsFlash> NewsFlashStarted
	{
		add
		{
			NewsFlashStarted__BackingField = (Action<NewsFlash>)Delegate.Combine(NewsFlashStarted__BackingField, value);
		}
		remove
		{
			NewsFlashStarted__BackingField = (Action<NewsFlash>)Delegate.Remove(NewsFlashStarted__BackingField, value);
		}
	}

	public event Action<NewsFlash> NewsFlashEnded
	{
		add
		{
			NewsFlashEnded__BackingField = (Action<NewsFlash>)Delegate.Combine(NewsFlashEnded__BackingField, value);
		}
		remove
		{
			NewsFlashEnded__BackingField = (Action<NewsFlash>)Delegate.Remove(NewsFlashEnded__BackingField, value);
		}
	}

	private void OnEnable()
	{
		Player.instance.MissionAdded += HandleMissionAdded;
		Player.instance.MissionCompleted += HandleMissionCompleted;
		Player.instance.MissionUpdated += HandleMissionUpdated;
		Player.instance.MissionPinned += HandleMissionPinned;
		Player.instance.MailAdded += HandleMailAdded;
		Player.instance.MailViewed += HandleMailViewed;
		PauseManager.instance.Paused += HandlePaused;
		sideMissionPrototype.SetActive(false);
		missionTickerAnimator.Play("Communicator_MissionTicker_Outro", 0, 1f);
		missionTicker.SetActive(false);
		newsTicker.SetActive(false);
	}

	private void OnDisable()
	{
		Player.instance.MissionAdded -= HandleMissionAdded;
		Player.instance.MissionCompleted -= HandleMissionCompleted;
		Player.instance.MissionUpdated -= HandleMissionUpdated;
		Player.instance.MissionPinned -= HandleMissionPinned;
		Player.instance.MailAdded -= HandleMailAdded;
		Player.instance.MailViewed -= HandleMailViewed;
		PauseManager.instance.Paused -= HandlePaused;
		if (Player.instance.currentDay != 0 && Player.instance.currentTime != 0)
		{
			Player.instance.SetCurrentDay(currentDay);
			Player.instance.SetCurrentTime(currentTime);
		}
		waitingForNewsFlash = false;
	}

	private void OnDestroy()
	{
		NewsFlashStarted__BackingField = null;
		NewsFlashEnded__BackingField = null;
		StartDayTime__BackingField = null;
		StartNightTime__BackingField = null;
		if (TitleScreenController.instance != null)
		{
			TitleScreenController.instance.LanguageChanged -= HandleLanguageChanged;
		}
	}

	public int GetCurrentDay()
	{
		return currentDay;
	}

	public int GetCurrentTime()
	{
		return currentTime;
	}

	public void SaveDayAndTime(bool save = true)
	{
		Player.instance.SetCurrentDay(currentDay);
		Player.instance.SetCurrentTime(currentTime);
		if (save)
		{
			Player.instance.Save();
		}
	}

	public void SetCurrentTime(int newTime)
	{
		currentTime = newTime;
		dayNightCycle.transform.localEulerAngles = new Vector3(0f, 0f, 0f - 360f / (fullCycleRealSeconds / (float)newTime));
	}

	private void Start()
	{
		if (cityController != null && cityController.mySquad != null)
		{
			cityController.mySquad.OnHide += HandleMySquadOnHide;
			cityController.mySquad.OnShow += HandleMySquadOnShow;
		}
		if (CommunicatorManager.instance != null)
		{
			UnityEngine.Debug.Log("Communicator Manager Initialized");
		}
		TitleScreenController.instance.LanguageChanged += HandleLanguageChanged;
		currentDay = Player.instance.currentDay;
		currentTime = (previousTime = Player.instance.currentTime);
		previousDay = currentDay;
		UnityEngine.Debug.Log(string.Concat(new object[4] { "Start day ", currentDay, " StartTime ", currentTime }));
		dayNightCycle.transform.localEulerAngles = new Vector3(0f, 0f, 0f - 360f / (fullCycleRealSeconds / (float)currentTime));
		if ((int)(float)currentTime < (int)(fullCycleRealSeconds * 0.5f))
		{
			isDayTime = true;
			if (StartDayTime__BackingField != null)
			{
				StartDayTime__BackingField();
			}
		}
		else
		{
			isDayTime = false;
			if (StartNightTime__BackingField != null)
			{
				StartNightTime__BackingField();
			}
		}
		DayNightCard.instance.UpdateForTimeOfDay(isDayTime);
		flashSaleTimerText.transform.parent.gameObject.SetActive(false);
		activeViewType = ViewType.DayNight;
		prevViewType = ViewType.DayNight;
		if (TitleScreenController.instance != null && TitleScreenController.instance.titleScreenActive)
		{
			TitleScreenController.instance.TitleScreenClosed += DelayedStartAfterTitleScreen;
			return;
		}
		UpdateMail();
		UpdateMissions();
		UpdateNews();
		StartCoroutine("CheckForUnCollectedMission");
	}

	private void DelayedStartAfterTitleScreen()
	{
		TitleScreenController.instance.TitleScreenClosed -= DelayedStartAfterTitleScreen;
		UpdateMail();
		UpdateMissions();
		UpdateNews();
		if (base.gameObject.activeInHierarchy)
		{
			StartCoroutine("CheckForUnCollectedMission");
		}
	}

	[DebuggerHidden]
	private IEnumerator CheckForUnCollectedMission()
	{
		yield return new WaitForEndOfFrame();
		while (DialogueTree.instance != null && DialogueTree.instance.gameObject.activeInHierarchy)
		{
			yield return new WaitForEndOfFrame();
		}
		for (int i = 0; i < sideMissions.Count; i++)
		{
			if (!(sideMissions[i] != null))
			{
				continue;
			}
			CommunicatorMission sideMission = sideMissions[i].GetComponent<CommunicatorMission>();
			if (sideMission != null)
			{
				MissionData missionData = Player.instance.GetMissionData(sideMission.GetUID);
				Mission mission = GameManager.instance.communicatorDatabase.GetMission(sideMission.GetUID);
				if (mission != null && missionData != null && missionData.completed && missionData.active && !missionData.collected)
				{
					yield return new WaitForSeconds(1f);
					ActivateMissions();
					OnClickMissions();
					float scrollBarPercent = Mathf.Abs(sideMission.transform.localPosition.y) / (missionsScroller.ContentLength - missionsScroller.VisibleAreaLength);
					missionsScroller.SetScrollPercentWithoutEvent(scrollBarPercent);
					yield break;
				}
			}
		}
	}

	public void StartFlashSale()
	{
		inFlashSaleMode = true;
	}

	public void ShowFlashSaleTimer(float duration)
	{
		ActivateFlashSale(duration);
	}

	public void AddFlashSaleTime(float timeAdded)
	{
		flashSaleTimer += timeAdded;
	}

	public void EndFlashSale()
	{
		inFlashSaleMode = false;
		activeViewType = prevViewType;
		switch (activeViewType)
		{
		case ViewType.Missions:
			ActivateMissions();
			break;
		case ViewType.Mail:
			ActivateMail();
			break;
		case ViewType.DayNight:
			ActivateDayNight();
			break;
		}
	}

	private void Update()
	{
		if ((DialogueTree.instance != null && DialogueTree.instance.gameObject.activeInHierarchy) || cityController.pauseScreen.gameObject.activeInHierarchy || CityDialogBox.IsDialogBoxActive || _pauseTime || MissionScrollerActive() || MailScrollerActive())
		{
			return;
		}
		if (!inFlashSaleMode)
		{
			if (!FlashSaleController.instance.FlashSaleActive && !FlashSaleController.instance.IntroSequenceActive)
			{
				deltaRotation = 360f / (fullCycleRealSeconds / Time.deltaTime);
				dayNightCycle.transform.localEulerAngles = new Vector3(0f, 0f, dayNightCycle.transform.localEulerAngles.z - deltaRotation);
				CheckTimeInitiatedEvents();
				if (missionsPopUp.activeSelf && missionsPopUpAnimator.IsName("communicator_missionpopup_Outro") && missionsPopUpAnimator.NormalizedTime() > 0.96f)
				{
					missionsPopUp.SetActive(false);
				}
				if (mailPopUp.activeSelf && mailPopUpAnimator.IsName("communicator_emailpopup_Outro") && mailPopUpAnimator.NormalizedTime() > 0.96f)
				{
					mailPopUp.SetActive(false);
				}
			}
			return;
		}
		flashSaleTimer -= Time.deltaTime;
		flashSaleTimer = Mathf.Max(flashSaleTimer, 0f);
		int num = (int)flashSaleTimer / 60;
		int num2 = (int)(flashSaleTimer % 60f);
		string text = ((num >= 10) ? num.ToString() : ("0" + num));
		string text2 = ((num2 >= 10) ? num2.ToString() : ("0" + num2));
		flashSaleTimerText.text = text + ":" + text2;
		if (flashSaleTimer <= 10f && flashSaleTimerPrevSeconds != num2)
		{
			flashSaleTimerPrevSeconds = num2;
			flashSaleTimerAnimator.Play("Countdown_Clock_Bump", 0, 0f);
		}
	}

	public void DebugIncreaseTimeOfDay()
	{
		currentTime += 25;
		dayNightCycle.transform.localEulerAngles = new Vector3(0f, 0f, 0f - 360f / (fullCycleRealSeconds / (float)currentTime));
	}

	private void CheckTimeInitiatedEvents()
	{
		elapsedTime += Time.deltaTime;
		previousTime = currentTime;
		if (elapsedTime > 1f)
		{
			elapsedTime = 0f;
			currentTime++;
			if ((float)currentTime >= fullCycleRealSeconds)
			{
				currentTime = 0;
				deltaRotation = 0f;
				currentDay++;
			}
		}
		if (previousTime != currentTime)
		{
			for (int i = 0; i < mailMessagesForDay.Count; i++)
			{
				MailMessage mailMessage = mailMessagesForDay[i];
				MissionCompletedData missionCompletedData = Player.instance.GetMissionCompletedData(mailMessage.missionUIDRequired);
				if (missionCompletedData != null && currentDay >= missionCompletedData.dayCompleted + mailMessage.daysAfter && currentTime >= mailMessage.timeOfDay)
				{
					Player.instance.AddMail(mailMessage.uid);
					mailMessagesForDay.RemoveAt(i);
				}
			}
			for (int j = 0; j < newsFlashForDay.Count; j++)
			{
				NewsFlash newsFlash = newsFlashForDay[j];
				NewsFlashData newsFlashData = Player.instance.GetNewsFlashData(newsFlash.uid);
				MissionCompletedData missionCompletedData2 = Player.instance.GetMissionCompletedData(newsFlash.missionUIDRequired);
				if ((newsFlashData == null || currentDay <= newsFlashData.dayActive + newsFlash.durationDays || currentTime <= newsFlash.timeOfDay + newsFlash.durationTime) && missionCompletedData2 != null && currentDay >= missionCompletedData2.dayCompleted + newsFlash.daysAfter && currentTime >= newsFlash.timeOfDay && currentTime <= newsFlash.timeOfDay + newsFlash.durationTime)
				{
					ActivateBreakingNews(newsFlash);
				}
				if (newsFlashData != null && currentDay >= newsFlashData.dayActive + newsFlash.durationDays && currentTime > newsFlashData.timeActive + newsFlash.durationTime)
				{
					EndBreakingNews(newsFlash);
				}
			}
			if ((int)(float)currentTime >= (int)(fullCycleRealSeconds * 0.5f) && isDayTime)
			{
				isDayTime = false;
				DayNightCard.instance.ShowNightCard();
				StartCoroutine("DelayNotifyStartNight");
			}
		}
		if (previousDay != currentDay)
		{
			isDayTime = true;
			newsFlashesShownToday.Clear();
			DayNightCard.instance.ShowDayCard();
			StartCoroutine("DelayNotifyStartDay");
			Player.instance.ClearDefeatedNPCs();
			Player.instance.ClearShopPurchaseData();
			SaveDayAndTime();
		}
		previousDay = currentDay;
	}

	[DebuggerHidden]
	private IEnumerator DelayNotifyStartDay()
	{
		yield return new WaitForSeconds(0.5f);
		UpdateNews();
		if (StartDayTime__BackingField != null)
		{
			StartDayTime__BackingField();
		}
	}

	[DebuggerHidden]
	private IEnumerator DelayNotifyStartNight()
	{
		yield return new WaitForSeconds(0.5f);
		ClearDayEvents();
		if (StartNightTime__BackingField != null)
		{
			StartNightTime__BackingField();
		}
	}

	private void CreateDayNightEvents()
	{
		foreach (GameObject currentNewsFlash in currentNewsFlashes)
		{
			UnityEngine.Object.Destroy(currentNewsFlash);
		}
		currentNewsFlashes.Clear();
		for (int i = 0; i < newsFlashForDay.Count; i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("Prefabs/GUI/Communicator/DayNightEvent") as GameObject);
			gameObject.transform.parent = dayNightCycle;
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localEulerAngles = new Vector3(0f, 0f, 360f / (fullCycleRealSeconds / (float)newsFlashForDay[i].timeOfDay));
			currentNewsFlashes.Add(gameObject);
		}
	}

	private void ClearDayEvents()
	{
		foreach (GameObject currentNewsFlash in currentNewsFlashes)
		{
			UnityEngine.Object.Destroy(currentNewsFlash);
		}
		currentNewsFlashes.Clear();
		for (int i = 0; i < newsFlashForDay.Count; i++)
		{
			if ((float)newsFlashForDay[i].timeOfDay > fullCycleRealSeconds * 0.5f)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("Prefabs/GUI/Communicator/DayNightEvent") as GameObject);
				gameObject.transform.parent = dayNightCycle;
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localEulerAngles = new Vector3(0f, 0f, 360f / (fullCycleRealSeconds / (float)newsFlashForDay[i].timeOfDay));
				currentNewsFlashes.Add(gameObject);
			}
		}
	}

	private void CheckMailUID(int mailUID)
	{
		MailData mailData = Player.instance.GetMailData(mailUID);
		if (mailData != null && !mailData.viewed)
		{
			animator.Play("communicator_vibrate");
			antennaLight.gameObject.SetActive(true);
			antennaLight.gameObject.GetComponent<Animator>().Play("Communicator_Antenna_Light_Blink");
			antennaTail.gameObject.SetActive(false);
			antennaLight.SetSprite("gui_communicator_antenna_green");
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_communicator_ringtone_newemail", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
			if (!currentMail.Contains(mailUID))
			{
				currentMail.Add(mailUID);
			}
		}
	}

	private void HandlePaused(bool pauseStatus)
	{
		if (pauseStatus)
		{
			HidePopUps();
		}
	}

	private void HandleMySquadOnShow()
	{
		if (animator.IsNamed("communicator_hide_outro", "communicator_vibrate"))
		{
			animator.Play("communicator_hide_intro");
			antennaTail.gameObject.SetActive(false);
			antennaLight.gameObject.SetActive(false);
			HidePopUps();
		}
	}

	private void HandleMySquadOnHide()
	{
		if (animator.IsNamed("communicator_hide_intro", "communicator_vibrate"))
		{
			animator.Play("communicator_hide_outro");
			CheckForUnreadMail();
			CheckForCompletedMissions();
			if (missions.activeSelf)
			{
				StartCoroutine("ShowMissionTicker");
			}
		}
	}

	private void HandleMissionAdded(int missionUID, bool dialogueMission)
	{
		animator.Play("communicator_vibrate");
		antennaLight.gameObject.SetActive(true);
		antennaTail.gameObject.SetActive(false);
		antennaLight.SetSprite("gui_communicator_antenna_purple");
		Mission mission = GameManager.instance.communicatorDatabase.GetMission(missionUID);
		if (dialogueMission)
		{
			if ((SaveUtility.GetInt("GAME_PLAYED_COMM_TUTORIAL") == 1 && mission.type == MissionType.Side) || mission.type == MissionType.Story)
			{
				ActivateMissions();
				if (!missionsPopUp.activeSelf || missionsPopUpAnimator.IsName("communicator_missionpopup_Outro"))
				{
					OnClickMissions();
				}
			}
			else if (Tutorial.instance != null)
			{
				Tutorial.instance.StartCommunicatorTutorial();
			}
		}
		else
		{
			UpdateMissions();
			if (SaveUtility.GetInt("GAME_PLAYED_COMM_TUTORIAL") == 0 && mission.type == MissionType.Side && Tutorial.instance != null)
			{
				Tutorial.instance.StartCommunicatorTutorial();
			}
		}
		if (mission.type == MissionType.Story)
		{
			missionsScroller.SetScrollPercentWithoutEvent(0f);
		}
		if (mission.type == MissionType.Side)
		{
			missionsScroller.SetScrollPercentWithoutEvent(1f);
		}
		CheckNewsFlashActivatedByMission(missionUID);
	}

	private void HandleMissionCompleted(int missionUID)
	{
		UpdateMissions();
		UpdateMail();
		UpdateNews();
	}

	private void HandleMissionUpdated(int missionUID)
	{
		UpdateMissions();
	}

	private void HandleMissionPinned(int missionUID)
	{
		if (missions.activeSelf)
		{
			if (Player.instance.activeMissions.Count != 0)
			{
				StopCoroutine("ShowMissionTicker");
				StartCoroutine("ShowMissionTicker");
			}
			else
			{
				HideMissionTicker();
			}
		}
	}

	private void HandleMailAdded(int mailUID)
	{
		CheckMailUID(mailUID);
		UpdateMail(false);
		Player.instance.Save();
		CheckForCompletedMissions();
	}

	private void HandleMailViewed(int mailUID)
	{
		UpdateMail(false);
		MailMessage mailMessage = GameManager.instance.communicatorDatabase.GetMailMessage(mailUID);
		if (mailMessage.missionUID >= 0)
		{
			Player.instance.AddMission(mailMessage.missionUID);
			addedMailMission = true;
		}
	}

	private void UpdateMail(bool updateDaily = true)
	{
		if (Player.instance.totalUnreadMail < 1)
		{
			mailBadge.SetActive(false);
		}
		else
		{
			mailBadge.SetActive(true);
			mailNumber.text = Player.instance.totalUnreadMail.ToString();
		}
		if (Language.CurrentLanguage() == LanguageCode.RU || Language.CurrentLanguage() == LanguageCode.KO || Language.CurrentLanguage() == LanguageCode.JA)
		{
			LocalizedText component = mailPopUpNewMsgs.GetComponent<LocalizedText>();
			component.ignoreFontUpdate = false;
			component.ForceInitFontProperties();
			component.UpdateFont();
		}
		mailPopUpNewMsgs.text = string.Format(Language.Get("NEWMESSAGES", "MENUS,GUI"), Player.instance.totalUnreadMail.ToString());
		if (!updateDaily)
		{
			return;
		}
		List<MailMessage> mail = GameManager.instance.communicatorDatabase.mail;
		for (int i = 0; i < mail.Count; i++)
		{
			MailMessage mailMessage = mail[i];
			if (Player.instance.GetMailData(mailMessage.uid) == null)
			{
				MissionCompletedData missionCompletedData = Player.instance.GetMissionCompletedData(mailMessage.missionUIDRequired);
				if (missionCompletedData != null && currentDay >= missionCompletedData.dayCompleted + mailMessage.daysAfter && !mailMessagesForDay.Contains(mailMessage))
				{
					mailMessagesForDay.Add(mailMessage);
				}
			}
			else if (!Player.instance.GetMailData(mailMessage.uid).viewed)
			{
				CheckMailUID(mailMessage.uid);
			}
		}
	}

	private void UpdateMailPopUpWithUID(int mailUID)
	{
		MailMessage mailMessage = GameManager.instance.communicatorDatabase.GetMailMessage(mailUID);
		if (mailMessage != null)
		{
			if (Language.CurrentLanguage() == LanguageCode.RU || Language.CurrentLanguage() == LanguageCode.TR || Language.CurrentLanguage() == LanguageCode.KO || Language.CurrentLanguage() == LanguageCode.JA)
			{
				LocalizedText component = mailPopUpTitle.GetComponent<LocalizedText>();
				LocalizedText component2 = mailPopUpDescr.GetComponent<LocalizedText>();
				LocalizedText component3 = mailPopUpSignature.GetComponent<LocalizedText>();
				component.ignoreFontUpdate = false;
				component.ForceInitFontProperties();
				component.UpdateFont();
				component2.ignoreFontUpdate = false;
				component2.ForceInitFontProperties();
				component2.UpdateFont();
				mailPopUpDescr.enableAutoSizing = true;
				if (Language.CurrentLanguage() == LanguageCode.JA)
				{
					mailPopUpDescr.enableAutoSizing = false;
					mailPopUpDescr.fontSize = 15f;
				}
				component3.ignoreFontUpdate = false;
				component3.ForceInitFontProperties();
				component3.UpdateFont();
			}
			mailPopUpTitle.text = Language.Get(mailMessage.titleKey, "DIALOGUE");
			mailPopUpDescr.text = Language.Get(mailMessage.messageKey, "DIALOGUE");
			mailPopUpDescr.ForceMeshUpdate();
			Vector3 localPosition = mailPopUpDescr.transform.localPosition;
			float num = localPosition.y - mailPopUpDescr.bounds.size.y + -50f;
			mailPopUpSignature.text = Language.Get(mailMessage.signatureKey, "DIALOGUE");
			mailPopUpSignature.transform.localPosition = new Vector3(mailPopUpSignature.transform.localPosition.x, num, mailPopUpSignature.transform.localPosition.z);
			currentMailIndex = Player.instance.GetMailIndex(mailUID);
			Player.instance.GetMailData(mailUID).viewed = true;
			mailScroller.ContentLength = Mathf.Max(0f, Mathf.Abs(num + -20f));
			mailScroller.SetScrollPercentWithoutEvent(0f);
		}
		if (Language.CurrentLanguage() == LanguageCode.RU || Language.CurrentLanguage() == LanguageCode.KO || Language.CurrentLanguage() == LanguageCode.JA)
		{
			LocalizedText component4 = mailPopUpNewMsgs.GetComponent<LocalizedText>();
			component4.ignoreFontUpdate = false;
			component4.ForceInitFontProperties();
			component4.UpdateFont();
		}
		mailPopUpNewMsgs.text = string.Format(Language.Get("NEWMESSAGES", "MENUS,GUI"), Player.instance.totalUnreadMail.ToString());
	}

	public void UpdateMissions(bool playMissionSideIntro = false)
	{
		CheckForCompletedMissions();
		for (int i = 0; i < sideMissions.Count; i++)
		{
			missionsScroller.OnScroll -= sideMissions[i].gameObject.GetComponent<CommunicatorMission>().ScollerScrolled;
			UnityEngine.Object.Destroy(sideMissions[i].gameObject);
		}
		sideMissions.Clear();
		int count = Player.instance.activeMissions.Count;
		bool flag = false;
		bool flag2 = false;
		float num = 0f;
		for (int j = 0; j < count; j++)
		{
			MissionData missionData = Player.instance.activeMissions[j];
			Mission mission = GameManager.instance.communicatorDatabase.GetMission(missionData.uid);
			if (mission.type == MissionType.Story && missionData.active && !missionData.collected)
			{
				storyMission.UpdateWithMissionUID(mission.uid);
				StartCoroutine(PlayMissionIntro(storyMission.GetComponent<CommunicatorMission>()));
				flag = true;
			}
			if (mission.type == MissionType.Side && missionData.active && !missionData.collected)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(sideMissionPrototype);
				gameObject.SetActive(true);
				gameObject.transform.parent = sideMissionPrototype.transform.parent;
				gameObject.transform.localPosition = new Vector3(sideMissionPrototype.transform.localPosition.x, num, sideMissionPrototype.transform.localPosition.z);
				gameObject.transform.localScale = sideMissionPrototype.transform.localScale;
				gameObject.GetComponent<CommunicatorMission>().UpdateWithMissionUID(mission.uid);
				missionsScroller.OnScroll += gameObject.GetComponent<CommunicatorMission>().ScollerScrolled;
				sideMissions.Add(gameObject.GetComponent<CommunicatorMission>());
				cityController.StartCoroutine(PlayMissionIntro(gameObject.GetComponent<CommunicatorMission>()));
				num += -100f;
				flag2 = true;
			}
		}
		sideMissionHeader.SetActive(flag2);
		missionsScroller.ContentLength = Mathf.Max(0f, (float)(count - ((!flag) ? 1 : 2)) * 100f);
		for (int k = 0; k < Player.instance.activeMissions.Count; k++)
		{
			if (Player.instance.activeMissions[k].completed)
			{
				CheckMissionForConvo(Player.instance.activeMissions[k].uid);
			}
		}
		for (int l = 0; l < Player.instance.completedMissions.Count; l++)
		{
			CheckMissionForConvo(Player.instance.completedMissions[l].uid);
		}
		if (!string.IsNullOrEmpty(SaveUtility.GetString("AFTER_BATTLE_CONVO")))
		{
			Conversation conversation = Resources.Load<Conversation>("Data/Conversations/" + SaveUtility.GetString("AFTER_BATTLE_CONVO"));
			if (conversation != null)
			{
				cityController.HandleShowDialogue(conversation, false, null, true, 0f);
			}
			SaveUtility.SetString("AFTER_BATTLE_CONVO", string.Empty, false);
		}
		if (Player.instance.GetMissionCompletedData(37) == null)
		{
			return;
		}
		for (int m = 0; m < Player.instance.activeMissions.Count; m++)
		{
			MissionData missionData2 = Player.instance.activeMissions[m];
			if (missionData2 != null)
			{
				Mission mission2 = GameManager.instance.communicatorDatabase.GetMission(missionData2.uid);
				if (mission2 != null && mission2.type == MissionType.Story && missionData2.active && !missionData2.collected)
				{
					Player.instance.CollectMission(mission2.uid, false);
				}
			}
		}
		storyMission.UpdateWithEndGameDescription();
	}

	public void CheckForNewMissions()
	{
		for (int i = 0; i < Player.instance.activeMissions.Count; i++)
		{
			MissionData missionData = Player.instance.activeMissions[i];
			Mission mission = GameManager.instance.communicatorDatabase.GetMission(missionData.uid);
			if (missionData.uid >= 0 && mission != null && mission.type == MissionType.Side && !missionData.viewed)
			{
				if (activeViewType != ViewType.Missions)
				{
					ActivateMissions();
				}
				if (!MissionScrollerActive())
				{
					OnClickMissions();
				}
				missionsScroller.SetScrollPercentWithoutEvent(1f);
				break;
			}
		}
	}

	[DebuggerHidden]
	private IEnumerator PlayMissionIntro(CommunicatorMission communicatorMission)
	{
		yield return new WaitForEndOfFrame();
		if (communicatorMission == null)
		{
			yield break;
		}
		while (!base.gameObject.activeInHierarchy)
		{
			yield return new WaitForEndOfFrame();
		}
		while (communicatorMission != null && !communicatorMission.gameObject.activeInHierarchy)
		{
			yield return new WaitForEndOfFrame();
		}
		if (communicatorMission != null)
		{
			communicatorMission.PlayIntroAnimation();
		}
	}

	private void CheckMissionForConvo(int missionUID)
	{
		Mission mission = GameManager.instance.communicatorDatabase.GetMission(missionUID);
		if (mission != null && mission.type == MissionType.Story && mission.completionConvo != null && SaveUtility.GetInt("GAME_PLAYED_" + mission.completionConvo.name) == 0 && !convosPlayed.Contains(mission.completionConvo.name) && cityController != null)
		{
			convosPlayed.Add(mission.completionConvo.name);
			float delay = ((!mission.completionConvo.name.Equals("CONVO_CLAM_AQUAMANREVEAL")) ? 0f : 1f);
			cityController.HandleShowDialogue((Conversation)mission.completionConvo, false, null, true, delay);
			SaveUtility.SetString("AFTER_BATTLE_CONVO", string.Empty, false);
		}
		if (mission != null && mission.type == MissionType.Side && mission.completionConvo != null && mission.playCompletionConvoEnteringCity && mission.autoCollect && mission.uid >= 80 && SaveUtility.GetInt("GAME_PLAYED_" + mission.completionConvo.name) == 0 && !convosPlayed.Contains(mission.completionConvo.name) && cityController != null)
		{
			convosPlayed.Add(mission.completionConvo.name);
			cityController.HandleShowDialogue((Conversation)mission.completionConvo, false, null, true, 0.1f);
			SaveUtility.SetString("AFTER_BATTLE_CONVO", string.Empty, false);
		}
	}

	private void CheckNewsFlashActivatedByMission(int missionUID)
	{
		List<NewsFlash> newsFlashes = GameManager.instance.communicatorDatabase.newsFlashes;
		for (int i = 0; i < newsFlashes.Count; i++)
		{
			NewsFlash newsFlash = newsFlashes[i];
			Player.instance.GetNewsFlashData(newsFlash.uid);
			if (newsFlash.missionUIDRequired == missionUID && newsFlash.activateWithMission)
			{
				Player.instance.AddNewsFlash(newsFlash.uid);
				Player.instance.MarkNewsFlashShown(newsFlash.uid);
			}
		}
	}

	private void UpdateNews(bool updateDaily = true)
	{
		if (!updateDaily)
		{
			return;
		}
		newsFlashForDay.Clear();
		List<NewsFlash> newsFlashes = GameManager.instance.communicatorDatabase.newsFlashes;
		for (int i = 0; i < newsFlashes.Count; i++)
		{
			NewsFlash newsFlash = newsFlashes[i];
			NewsFlashData newsFlashData = Player.instance.GetNewsFlashData(newsFlash.uid);
			MissionCompletedData missionCompletedData = Player.instance.GetMissionCompletedData(newsFlash.missionUIDRequired);
			if ((newsFlashData == null || currentDay <= newsFlashData.dayActive + newsFlash.durationDays) && missionCompletedData != null && currentDay >= missionCompletedData.dayCompleted + newsFlash.daysAfter && (newsFlash.timeOfDay >= currentTime || (currentTime >= newsFlash.timeOfDay && currentTime <= newsFlash.timeOfDay + newsFlash.durationTime)) && !newsFlashForDay.Contains(newsFlash) && (newsFlashData == null || !newsFlashData.completed))
			{
				if (newsFlash.newsFlashUIDRequired >= 0)
				{
					Player.instance.GetNewsFlashData(newsFlash.newsFlashUIDRequired);
				}
				if (!IsOverlapNewsFlashForDay(newsFlash))
				{
					newsFlashForDay.Add(newsFlash);
				}
			}
		}
		CreateDayNightEvents();
	}

	private bool IsOverlapNewsFlashForDay(NewsFlash newsFlash)
	{
		for (int i = 0; i < newsFlashForDay.Count; i++)
		{
			NewsFlash newsFlash2 = newsFlashForDay[i];
			if ((float)newsFlash.timeOfDay >= (float)newsFlash2.timeOfDay - newsFlashMinSeparation && newsFlash.timeOfDay <= newsFlash2.timeOfDay + newsFlash2.durationTime)
			{
				return true;
			}
		}
		return false;
	}

	private void ActivateFlashSale(float duration)
	{
		prevViewType = activeViewType;
		activeViewType = ViewType.FlashSale;
		dayNight.SetActive(false);
		mail.SetActive(false);
		missions.SetActive(false);
		flashSaleTimerText.transform.parent.gameObject.SetActive(true);
		HidePopUps();
		flashSaleTimer = duration;
		int num = (int)duration / 60;
		int num2 = (int)(duration % 60f);
		string text = ((num >= 10) ? num.ToString() : ("0" + num));
		string text2 = ((num2 >= 10) ? num2.ToString() : ("0" + num2));
		flashSaleTimerText.text = text + ":" + text2;
		if (mailPopUpAnimator.IsNamed("communicator_emailpopup_intro", "communicator_emailpopup_loop"))
		{
			antennaTail.gameObject.SetActive(false);
			antennaLight.gameObject.SetActive(false);
		}
		if (missionsPopUpAnimator.IsNamed("communicator_missionpopup_intro", "communicator_missionpopup_loop"))
		{
			antennaTail.gameObject.SetActive(false);
			antennaLight.gameObject.SetActive(false);
		}
	}

	private void ActivateDayNight()
	{
		prevViewType = activeViewType;
		activeViewType = ViewType.DayNight;
		dayNight.SetActive(true);
		mail.SetActive(false);
		missions.SetActive(false);
		flashSaleTimerText.transform.parent.gameObject.SetActive(false);
		HidePopUps();
		if (mailPopUpAnimator.IsNamed("communicator_emailpopup_intro", "communicator_emailpopup_loop"))
		{
			antennaTail.gameObject.SetActive(false);
			antennaLight.gameObject.SetActive(false);
		}
		if (missionsPopUpAnimator.IsNamed("communicator_missionpopup_intro", "communicator_missionpopup_loop"))
		{
			antennaTail.gameObject.SetActive(false);
			antennaLight.gameObject.SetActive(false);
		}
		if (activeNewsFlash != null)
		{
			antennaLight.gameObject.SetActive(true);
			antennaLight.SetSprite("gui_communicator_antenna_blue");
			antennaLight.gameObject.GetComponent<Animator>().Play("Communicator_Antenna_Light_On");
			newsTicker.SetActive(true);
			if (newsTickerAnimator.IsName("Communicator_NewsTicker_Outro") && missionTickerAnimator.NormalizedTime() > 0.7f)
			{
				newsTickerAnimator.Play("Communicator_NewsTicker_Intro");
			}
		}
		else
		{
			CheckForUnreadMail();
			CheckForCompletedMissions();
		}
	}

	public void ActivateMissions()
	{
		prevViewType = activeViewType;
		activeViewType = ViewType.Missions;
		dayNight.SetActive(false);
		mail.SetActive(false);
		missions.SetActive(true);
		flashSaleTimerText.transform.parent.gameObject.SetActive(false);
		HidePopUps();
		if (mailPopUpAnimator.IsNamed("communicator_emailpopup_intro", "communicator_emailpopup_loop"))
		{
			antennaTail.gameObject.SetActive(false);
			antennaLight.gameObject.SetActive(false);
		}
		StartCoroutine("ShowMissionTicker");
		CheckForUnreadMail();
		CheckForCompletedMissions();
	}

	private void ActivateMail()
	{
		prevViewType = activeViewType;
		activeViewType = ViewType.Mail;
		dayNight.SetActive(false);
		mail.SetActive(true);
		missions.SetActive(false);
		flashSaleTimerText.transform.parent.gameObject.SetActive(false);
		HidePopUps();
		if (mailPopUpAnimator.IsNamed("communicator_emailpopup_intro", "communicator_emailpopup_loop"))
		{
			antennaTail.gameObject.SetActive(false);
			antennaLight.gameObject.SetActive(false);
		}
		if (missionsPopUpAnimator.IsNamed("communicator_missionpopup_intro", "communicator_missionpopup_loop"))
		{
			antennaTail.gameObject.SetActive(false);
			antennaLight.gameObject.SetActive(false);
		}
		CheckForUnreadMail();
		CheckForCompletedMissions();
		if (currentMail.Count >= 1)
		{
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_communicator_emailscreen_newmessage", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
	}

	private void ActivateBreakingNews(NewsFlash newsFlash)
	{
		if (newsFlashesShownToday.Contains(newsFlash))
		{
			return;
		}
		if (Player.instance.GetNewsFlashData(newsFlash.uid) == null)
		{
			SaveDayAndTime(false);
			Player.instance.AddNewsFlash(newsFlash.uid);
		}
		NewsFlashData newsFlashData = Player.instance.GetNewsFlashData(newsFlash.uid);
		if (newsFlashData.completed || activeNewsFlash == newsFlash || (currentDay > newsFlashData.dayActive + newsFlash.durationDays && currentTime > newsFlash.timeOfDay + newsFlash.durationTime))
		{
			return;
		}
		newsFlashesShownToday.Add(newsFlash);
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_communicator_ringtone_newsflash", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		animator.Play("communicator_vibrate", 0, 0f);
		antennaLight.gameObject.SetActive(true);
		antennaLight.gameObject.GetComponent<Animator>().Play("Communicator_Antenna_Light_Blink");
		antennaTail.gameObject.SetActive(false);
		antennaLight.SetSprite("gui_communicator_antenna_blue");
		activeNewsFlash = newsFlash;
		if (!activeNewsFlashes.Contains(newsFlash))
		{
			activeNewsFlashes.Add(activeNewsFlash);
		}
		StartCoroutine(DelayBannerForNewsFlash(newsFlash));
		if (NewsFlashStarted__BackingField != null)
		{
			NewsFlashStarted__BackingField(newsFlash);
		}
	}

	private void EndBreakingNews(NewsFlash newsFlash)
	{
		if (NewsFlashEnded__BackingField != null)
		{
			NewsFlashEnded__BackingField(newsFlash);
		}
		newsFlashForDay.Remove(newsFlash);
		activeNewsFlashes.Remove(newsFlash);
		if (!(activeNewsFlash != newsFlash))
		{
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_communicator_newsflash_closeorend", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
			activeNewsFlash = null;
			if (newsTickerAnimator.IsNamed("Communicator_NewsTicker_Intro", "Communicator_NewsTicker_Breakingnews"))
			{
				newsTickerAnimator.Play("Communicator_NewsTicker_Outro");
			}
			if (dayNight.activeSelf)
			{
				antennaTail.gameObject.SetActive(false);
				antennaLight.gameObject.SetActive(false);
			}
			CheckForUnreadMail();
			CheckForCompletedMissions();
		}
	}

	public bool IsActiveNewsFlash(int newsFlashUID)
	{
		for (int i = 0; i < activeNewsFlashes.Count; i++)
		{
			if (activeNewsFlashes[i].uid == newsFlashUID)
			{
				return true;
			}
		}
		return false;
	}

	[DebuggerHidden]
	private IEnumerator DelayBannerForNewsFlash(NewsFlash newsFlash)
	{
		waitingForNewsFlash = true;
		yield return new WaitForSeconds(1f);
		Player.instance.MarkNewsFlashShown(newsFlash.uid);
		while (MissionScrollerActive() || MailScrollerActive())
		{
			yield return null;
		}
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_communicator_newsflash_appear", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		if (activeViewType != ViewType.DayNight)
		{
			ActivateDayNight();
		}
		antennaLight.gameObject.GetComponent<Animator>().Play("Communicator_Antenna_Light_On");
		if (missionTickerAnimator.IsName("Communicator_MissionTicker_Intro"))
		{
			missionTickerAnimator.Play("Communicator_MissionTicker_Outro");
		}
		if (newsTickerAnimator.IsNamed("Communicator_NewsTicker_Intro", "Communicator_NewsTicker_Breakingnews"))
		{
			newsTickerAnimator.Play("Communicator_NewsTicker_Outro");
			yield return new WaitForEndOfFrame();
			while (newsTickerAnimator.IsName("Communicator_NewsTicker_Outro") && newsTickerAnimator.NormalizedTime() < 0.9f)
			{
				yield return new WaitForEndOfFrame();
			}
		}
		newsTickerHeader.text = Language.Get(newsFlash.titleKey, "MENUS,GUI");
		for (int i = 0; i < GameManager.instance.shopDatabase.shops.Count; i++)
		{
			ShopDefinition shopDefinition = GameManager.instance.shopDatabase.shops[i];
			for (int j = 0; j < shopDefinition.newsFlashes.Count; j++)
			{
				if (shopDefinition.newsFlashes[j] == newsFlash.uid)
				{
					newsTickerDescription.text = Language.Get(newsFlash.messageKey, "MENUS,GUI").Replace("{0}", Language.Get(shopDefinition.nameKey, "MENUS,GUI"));
				}
			}
		}
		waitingForNewsFlash = false;
		newsTicker.SetActive(true);
		newsTickerAnimator.Play("Communicator_NewsTicker_Breakingnews");
		if (newsTickerMarquee != null)
		{
			newsTickerMarquee.ResetPosition();
		}
	}

	public void HidePopUps()
	{
		cityController.pinchZoomer.allowPan = true;
		if (missionsPopUpAnimator.IsNamed("communicator_missionpopup_intro", "communicator_missionpopup_loop"))
		{
			missionsPopUpAnimator.Play("communicator_missionpopup_Outro");
		}
		if (missionTickerAnimator.IsName("Communicator_MissionTicker_Intro"))
		{
			missionTickerAnimator.Play("Communicator_MissionTicker_Outro");
		}
		if (newsTickerAnimator.IsNamed("Communicator_NewsTicker_Intro", "Communicator_NewsTicker_Breakingnews"))
		{
			newsTickerAnimator.Play("Communicator_NewsTicker_Outro");
		}
		if (mailPopUpAnimator.IsNamed("communicator_emailpopup_intro", "communicator_emailpopup_loop"))
		{
			mailPopUpAnimator.Play("communicator_emailpopup_Outro");
		}
	}

	public void CheckForPinnedMission()
	{
		if (missions.activeSelf)
		{
			StartCoroutine("ShowMissionTicker");
		}
	}

	private void CheckForCompletedMissions()
	{
		int count = Player.instance.activeMissions.Count;
		if (count < 1)
		{
			missionsNumber.faceColor = Color.white;
			missionsText.text = Language.Get("MISSION_PLURAL", "MENUS,GUI");
			missionsNumber.text = "0";
			return;
		}
		int num = 0;
		for (int i = 0; i < count; i++)
		{
			MissionData missionData = Player.instance.activeMissions[i];
			if (missionData.completed && !missionData.collected)
			{
				num++;
			}
		}
		if (num < 1)
		{
			missionsNumber.faceColor = Color.white;
			missionsText.text = Language.Get((count >= 2) ? "MISSION_PLURAL" : "MISSION", "MENUS,GUI");
			missionsNumber.text = count.ToString();
			return;
		}
		missionsNumber.faceColor = Color.yellow;
		antennaLight.gameObject.SetActive(true);
		antennaLight.gameObject.GetComponent<Animator>().Play("Communicator_Antenna_Light_Blink");
		antennaLight.SetSprite("gui_communicator_antenna_purple");
		missionsText.text = Language.Get((num >= 2) ? "REWARD_PLURAL" : "REWARD", "MENUS,GUI");
		missionsNumber.text = num.ToString();
	}

	private void CheckForUnreadMail()
	{
		if (currentMail.Count < 1)
		{
			antennaLight.gameObject.SetActive(false);
			antennaTail.gameObject.SetActive(false);
			return;
		}
		antennaLight.gameObject.SetActive(true);
		antennaLight.gameObject.GetComponent<Animator>().Play("Communicator_Antenna_Light_Blink");
		antennaTail.gameObject.SetActive(false);
		antennaLight.SetSprite("gui_communicator_antenna_green");
	}

	private void OnClickClock()
	{
		cityController.cityCharacter.StopMove();
		newsTicker.SetActive(true);
		if (activeNewsFlash == null && !waitingForNewsFlash)
		{
			newsTickerHeader.text = string.Empty;
			newsTickerDescription.text = Language.Get("NEWS_NOTHING", "MENUS,GUI");
		}
		if (newsTickerAnimator.IsName("Communicator_NewsTicker_Outro") && newsTickerAnimator.NormalizedTime() > 0.7f)
		{
			newsTickerAnimator.Play("Communicator_NewsTicker_Intro");
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_communicator_newsflash_closeorend", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
		if (newsTickerAnimator.IsNamed("Communicator_NewsTicker_Intro", "Communicator_NewsTicker_Breakingnews") && newsTickerAnimator.NormalizedTime() > 0.7f)
		{
			newsTickerAnimator.Play("Communicator_NewsTicker_Outro");
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_communicator_newsflash_closeorend", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
	}

	public void ShowCurrentTicker()
	{
		if (activeViewType == ViewType.Missions && missions.activeSelf)
		{
			missionTickerAnimator.Play("Communicator_MissionTicker_Outro", 0, 1f);
			StopCoroutine("ShowMissionTicker");
			StartCoroutine("ShowMissionTicker");
		}
		if (activeViewType == ViewType.DayNight && dayNight.activeSelf)
		{
			OnClickClock();
		}
	}

	public void HideMissionTicker()
	{
		missionTickerAnimator.Play("Communicator_MissionTicker_Outro", 0, 1f);
	}

	[DebuggerHidden]
	private IEnumerator ShowMissionTicker()
	{
		yield return new WaitForEndOfFrame();
		if (Player.instance.activeMissions.Count == 0)
		{
			missionTicker.SetActive(false);
			yield break;
		}
		missionTicker.SetActive(true);
		while (missionsPopUp.activeSelf && missionsPopUpAnimator.IsName("communicator_missionpopup_intro") && missionsPopUpAnimator.NormalizedTime() < 0.95f && missionTickerAnimator.IsName("Communicator_MissionTicker_Intro") && missionTickerAnimator.NormalizedTime() < 0.95f)
		{
			yield return new WaitForEndOfFrame();
		}
		if (missionTickerAnimator.IsName("Communicator_MissionTicker_Intro") && missionTickerAnimator.NormalizedTime() > 0.95f)
		{
			missionTickerAnimator.Play("Communicator_MissionTicker_Outro");
			yield return new WaitForEndOfFrame();
			while (missionTickerAnimator.NormalizedTime() < 0.98f)
			{
				yield return new WaitForEndOfFrame();
			}
		}
		else if (missionTickerAnimator.IsName("Communicator_MissionTicker_Intro") && missionTickerAnimator.NormalizedTime() <= 0.95f)
		{
			missionTickerAnimator.Play("Communicator_MissionTicker_Outro", 0, 0.91f);
			yield return new WaitForEndOfFrame();
		}
		if ((!missionTickerAnimator.IsName("Communicator_MissionTicker_Outro") || !(missionTickerAnimator.NormalizedTime() > 0.9f)) && !missionTickerAnimator.IsName("empty"))
		{
			yield break;
		}
		MissionData pinnedMission = Player.instance.GetPinnedMission();
		if (pinnedMission == null)
		{
			yield break;
		}
		Mission mission = GameManager.instance.communicatorDatabase.GetMission(pinnedMission.uid);
		missionTickerHeader.text = Language.Get(mission.titleKey, "MISSIONS");
		missionTickerAnimator.Play("Communicator_MissionTicker_Intro");
		missionTickerPin.SetSprite("gui_communicator_missions_pin");
		missionTickerVersus.SetActive(false);
		missionTickerCollect1.SetActive(false);
		missionTickerCollect2.SetActive(false);
		missionTickerCollect3.SetActive(false);
		missionTickerCollect4.SetActive(false);
		missionTickerCollect5.SetActive(false);
		if (mission.sideType == MissionSideType.Battle)
		{
			missionTickerVersus.SetActive(true);
			missionTickerVersusIcon.gameObject.SetActive(true);
			if (mission.iconSpriteCollection != null)
			{
				missionTickerVersusIcon.SetSprite(mission.iconSpriteCollection, mission.iconSpriteName);
			}
			else
			{
				missionTickerVersusIcon.SetSprite(mission.iconSpriteName);
			}
			missionTickerVersusIcon.transform.localScale = mission.iconScale;
			missionTickerNumber.text = Mathf.Max(0, mission.amountNeeded - pinnedMission.currentAmount).ToString();
			missionTickerType.text = Language.Get(mission.shortTypeNameKey, "MENUS,GUI");
			missionTickerType2.gameObject.SetActive(false);
		}
		if (mission.sideType == MissionSideType.Investigate)
		{
			missionTickerVersusIcon.gameObject.SetActive(false);
		}
		if (mission.sideType == MissionSideType.Buy)
		{
			missionTickerVersus.SetActive(true);
			missionTickerNumber.text = Mathf.Max(0, mission.amountNeeded - pinnedMission.currentAmount).ToString();
			missionTickerType.text = Language.Get("BUY", "MENUS,GUI");
			if (mission.buyCharacterClass == CharacterClass.None)
			{
				missionTickerVersusIcon.gameObject.SetActive(false);
				missionTickerType2.gameObject.SetActive(true);
				missionTickerType2.text = "figs";
			}
			else
			{
				missionTickerType2.gameObject.SetActive(false);
				missionTickerVersusIcon.gameObject.SetActive(true);
				if (mission.iconSpriteCollection != null)
				{
					missionTickerVersusIcon.SetSprite(mission.iconSpriteCollection, mission.iconSpriteName);
				}
				else
				{
					missionTickerVersusIcon.SetSprite(mission.iconSpriteName);
				}
				missionTickerVersusIcon.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
			}
		}
		if (mission.sideType == MissionSideType.Collect)
		{
			int count = mission.collectUIDS.Count;
			CharacterDatabase characterDatabase = GameManager.instance.characterDatabase;
			GameObject gameObject = missionTickerCollect1;
			if (count == 1)
			{
				gameObject = missionTickerCollect1;
			}
			else
			{
				if (count == 2)
				{
					gameObject = missionTickerCollect2;
				}
				if (count == 3)
				{
					gameObject = missionTickerCollect3;
				}
				if (count == 4)
				{
					gameObject = missionTickerCollect4;
				}
				if (count == 5)
				{
					gameObject = missionTickerCollect5;
				}
			}
			gameObject.SetActive(true);
			MissionCollect[] componentsInChildren = gameObject.GetComponentsInChildren<MissionCollect>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				MissionCollect missionCollect = componentsInChildren[i];
				CharacterDefinition character = characterDatabase.GetCharacter(mission.collectUIDS[i]);
				missionCollect.iconSprite.SetSprite(character.portraitSprite);
				missionCollect.nameText.text = Language.Get(character.characterNameKey, "NPCS,FIGS");
				missionCollect.checkmark.SetActive(false);
				missionCollect.nameText.transform.localPosition = new Vector3(missionCollect.nameText.transform.localPosition.x, -22.4f, missionCollect.nameText.transform.localPosition.z);
				missionCollect.nameText.enableWordWrapping = true;
				missionCollect.nameText.fontSizeMin = 4f;
			}
			List<int> list = new List<int>();
			for (int j = 0; j < pinnedMission.collectedUIDs.Count; j++)
			{
				bool flag = false;
				for (int k = 0; k < componentsInChildren.Length; k++)
				{
					if (flag)
					{
						flag = true;
						continue;
					}
					MissionCollect missionCollect2 = componentsInChildren[k];
					if (pinnedMission.collectedUIDs[j] == mission.collectUIDS[k] && !list.Contains(k))
					{
						list.Add(k);
						missionCollect2.checkmark.SetActive(true);
						flag = true;
					}
					else
					{
						flag = false;
					}
				}
			}
		}
		if (mission.descriptionOverrides)
		{
			missionTickerDescText.gameObject.SetActive(true);
			if (mission.sideType == MissionSideType.Find)
			{
				missionTickerDescText.text = Language.Get(mission.descriptionKey, "MISSIONS").Replace("{0}", Mathf.Max(0, mission.amountNeeded - pinnedMission.currentAmount).ToString());
			}
			else
			{
				missionTickerDescText.text = Language.Get(mission.descriptionKey, "MISSIONS");
			}
			missionTickerVersus.SetActive(false);
			missionTickerCollect1.SetActive(false);
			missionTickerCollect2.SetActive(false);
			missionTickerCollect3.SetActive(false);
			missionTickerCollect4.SetActive(false);
			missionTickerCollect5.SetActive(false);
		}
		else
		{
			missionTickerDescText.gameObject.SetActive(false);
		}
	}

	public void OnClickMissions()
	{
		cityController.cityCharacter.StopMove();
		if (missionsPopUp.activeSelf && !missionsPopUpAnimator.IsName("communicator_missionpopup_Outro"))
		{
			OnClickCloseMissions();
			return;
		}
		UpdateMissions();
		missionsPopUp.SetActive(true);
		antennaLight.gameObject.SetActive(true);
		antennaTail.gameObject.SetActive(true);
		antennaLight.SetSprite("gui_communicator_antenna_purple");
		antennaTail.SetSprite("gui_communicator_missions_tail");
		missionsPopUpAnimator.Play("communicator_missionpopup_intro");
		antennaLight.gameObject.GetComponent<Animator>().Play("Communicator_Antenna_Light_On");
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_communicator_windowopen", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		cityController.pinchZoomer.allowPan = false;
		for (int i = 0; i < sideMissions.Count; i++)
		{
			if (!(sideMissions[i] != null))
			{
				continue;
			}
			CommunicatorMission component = sideMissions[i].GetComponent<CommunicatorMission>();
			if (component != null)
			{
				MissionData missionData = Player.instance.GetMissionData(component.GetUID);
				Mission mission = GameManager.instance.communicatorDatabase.GetMission(component.GetUID);
				if (missionData != null && mission != null && missionData.completed && missionData.active && !missionData.collected)
				{
					float y = component.transform.localPosition.y;
					missionsScroller.SetScrollPercentWithoutEvent(Mathf.Abs(y) / (missionsScroller.ContentLength - missionsScroller.VisibleAreaLength));
					break;
				}
			}
		}
	}

	private void OnClickCloseMissions()
	{
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_communicator_windowclose", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		cityController.pinchZoomer.allowPan = true;
		if (currentMail.Count < 1)
		{
			antennaLight.gameObject.SetActive(false);
			antennaTail.gameObject.SetActive(false);
		}
		else
		{
			animator.Play("communicator_vibrate");
			antennaLight.gameObject.SetActive(true);
			antennaLight.gameObject.GetComponent<Animator>().Play("Communicator_Antenna_Light_Blink");
			antennaTail.gameObject.SetActive(false);
			antennaLight.SetSprite("gui_communicator_antenna_green");
		}
		missionsPopUpAnimator.Play("communicator_missionpopup_Outro");
	}

	private void OnClickMail()
	{
		cityController.cityCharacter.StopMove();
		if (mailPopUp.activeSelf && !mailPopUpAnimator.IsName("communicator_emailpopup_Outro"))
		{
			OnClickCloseMail();
			return;
		}
		mailPopUp.SetActive(true);
		if (currentMail.Count < 1)
		{
			if (currentMailIndex > Player.instance.activeMail.Count - 1)
			{
				mailPopUpTitle.text = string.Empty;
				mailPopUpDescr.text = Language.Get("NOEMAILS", "MENUS,GUI");
				mailPopUpSignature.text = string.Empty;
			}
			else
			{
				UpdateMailPopUpWithUID(Player.instance.activeMail[currentMailIndex].uid);
			}
		}
		else
		{
			Player.instance.ViewMail(currentMail[0]);
			UpdateMailPopUpWithUID(currentMail[0]);
			currentMail.RemoveAt(0);
		}
		antennaLight.gameObject.SetActive(true);
		antennaTail.gameObject.SetActive(true);
		antennaLight.SetSprite("gui_communicator_antenna_green");
		antennaTail.SetSprite("gui_communicator_mail_tail");
		mailPopUpAnimator.Play("communicator_emailpopup_intro");
		antennaLight.gameObject.GetComponent<Animator>().Play("Communicator_Antenna_Light_On");
		UpdateMail();
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_communicator_windowopen", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		cityController.pinchZoomer.allowPan = false;
	}

	private void OnClickMailLeft()
	{
		currentMailIndex--;
		if (currentMailIndex < 0)
		{
			currentMailIndex = Mathf.Max(0, Player.instance.activeMail.Count - 1);
		}
		if (currentMailIndex <= Player.instance.activeMail.Count - 1)
		{
			int uid = Player.instance.activeMail[currentMailIndex].uid;
			if (!Player.instance.GetMailData(uid).viewed)
			{
				Player.instance.ViewMail(uid);
			}
			UpdateMailPopUpWithUID(uid);
		}
		UpdateMail();
	}

	private void OnClickMailRight()
	{
		currentMailIndex++;
		if (currentMailIndex > Player.instance.activeMail.Count - 1)
		{
			currentMailIndex = 0;
		}
		if (currentMailIndex < Player.instance.activeMail.Count)
		{
			int uid = Player.instance.activeMail[currentMailIndex].uid;
			if (!Player.instance.GetMailData(uid).viewed)
			{
				Player.instance.ViewMail(uid);
			}
			UpdateMailPopUpWithUID(uid);
		}
		UpdateMail();
	}

	private void OnClickCloseMail()
	{
		mailPopUpAnimator.Play("communicator_emailpopup_Outro");
		antennaLight.gameObject.SetActive(false);
		antennaTail.gameObject.SetActive(false);
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_communicator_windowclose", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		cityController.pinchZoomer.allowPan = true;
		if (addedMailMission)
		{
			addedMailMission = false;
			ActivateMissions();
			OnClickMissions();
			if (missionsScroller != null)
			{
				missionsScroller.SetScrollPercentWithoutEvent(1f);
			}
		}
	}

	private void OnClickUnPin()
	{
	}

	private void OnDownLeft()
	{
		if (!inFlashSaleMode)
		{
			leftBtnSprite.SetSprite("gui_communicator_button_left_press");
		}
	}

	private void OnUpLeft()
	{
		if (!inFlashSaleMode)
		{
			leftBtnSprite.SetSprite("gui_communicator_button_left");
		}
	}

	private void OnDownRight()
	{
		if (!inFlashSaleMode)
		{
			rightBtnSprite.SetSprite("gui_communicator_button_right_press");
		}
	}

	private void OnUpRight()
	{
		if (!inFlashSaleMode)
		{
			rightBtnSprite.SetSprite("gui_communicator_button_right");
		}
	}

	private void OnClickLight()
	{
		if (antennaLight.CurrentSprite.name.Equals("gui_communicator_antenna_purple") && antennaLight.gameObject.GetComponent<Animator>().IsName("Communicator_Antenna_Light_Blink"))
		{
			ActivateMissions();
			OnClickMissions();
		}
		if (antennaLight.CurrentSprite.name.Equals("gui_communicator_antenna_green") && antennaLight.gameObject.GetComponent<Animator>().IsName("Communicator_Antenna_Light_Blink"))
		{
			ActivateMail();
			OnClickMail();
		}
	}

	private void OnClickLeft()
	{
		cityController.cityCharacter.StopMove();
		if (inFlashSaleMode)
		{
			return;
		}
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_communicator_screenswitchbutton", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		if (dayNight.activeSelf)
		{
			ActivateMail();
		}
		else if (mail.activeSelf)
		{
			ActivateMissions();
		}
		else if (missions.activeSelf)
		{
			ActivateDayNight();
		}
	}

	private void OnClickRight()
	{
		cityController.cityCharacter.StopMove();
		if (inFlashSaleMode)
		{
			return;
		}
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_communicator_screenswitchbutton", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		if (dayNight.activeSelf)
		{
			ActivateMissions();
		}
		else if (missions.activeSelf)
		{
			ActivateMail();
		}
		else if (mail.activeSelf)
		{
			ActivateDayNight();
		}
	}

	public bool MissionScrollerActive()
	{
		if (!missionsPopUp.activeInHierarchy || (missionsPopUpAnimator.IsName("communicator_missionpopup_Outro") && (!missionsPopUpAnimator.IsName("communicator_missionpopup_Outro") || missionsPopUpAnimator.NormalizedTime() >= 0.9f)))
		{
			return false;
		}
		return true;
	}

	public bool MailScrollerActive()
	{
		if (!mailPopUp.activeInHierarchy || (mailPopUpAnimator.IsName("communicator_emailpopup_Outro") && (!mailPopUpAnimator.IsName("communicator_emailpopup_Outro") || mailPopUpAnimator.NormalizedTime() >= 0.9f)))
		{
			return false;
		}
		return true;
	}

	private void HandleLanguageChanged()
	{
		UpdateMail();
		CheckForCompletedMissions();
	}
}
