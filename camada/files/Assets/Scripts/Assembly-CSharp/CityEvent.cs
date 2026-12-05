using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

[RequireComponent(typeof(tk2dUIItem))]
[RequireComponent(typeof(UnityEngine.BoxCollider))]
public class CityEvent : MonoBehaviour, IInteractiveBuilding
{
	public string guid;

	public int instanceID;

	public List<CityEventData> eventData = new List<CityEventData>();

	private Action<bool, CityEventData> EventEnabled__BackingField;

	private tk2dUIItem uiItem;

	private CityEventData activeEventData;

	private Conversation conversation;

	private PathNode closestNode;

	private CityShopSign shopSign;

	public TournamentDefinition tournamentDef;

	private bool tournamentClosed;

	private bool isSetup;

	private Animator _animator;

	private AnimatorDisabler _animatorDisabler;

	private bool _shouldEnable;

	private Action<bool> OpenStatusUpdated__BackingField;

	public Animator animator
	{
		get
		{
			if (_animator == null)
			{
				_animator = base.transform.GetComponent<Animator>();
			}
			return _animator;
		}
		set
		{
			if (value != null)
			{
				_animator = value;
			}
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

	private bool shouldEnable
	{
		get
		{
			return _shouldEnable;
		}
		set
		{
			_shouldEnable = value;
		}
	}

	public Action interactionFunction
	{
		get
		{
			return HandleOnClick;
		}
	}

	public event Action<bool, CityEventData> EventEnabled
	{
		add
		{
			EventEnabled__BackingField = (Action<bool, CityEventData>)Delegate.Combine(EventEnabled__BackingField, value);
		}
		remove
		{
			EventEnabled__BackingField = (Action<bool, CityEventData>)Delegate.Remove(EventEnabled__BackingField, value);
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

	private void Awake()
	{
		uiItem = GetComponent<tk2dUIItem>();
	}

	private void OnEnable()
	{
		Player.instance.MissionAdded += HandleMissionAdded;
		Player.instance.MissionCompleted += HandleMissionCompleted;
		StartCoroutine("DelayStart");
	}

	private void OnDisable()
	{
		Player.instance.MissionAdded -= HandleMissionAdded;
		Player.instance.MissionCompleted -= HandleMissionCompleted;
		if (isSetup)
		{
			isSetup = false;
			if (CityController.instance != null)
			{
				CityController.instance.communicator.StartDayTime -= CheckShouldEnable;
				CityController.instance.communicator.StartNightTime -= CheckShouldEnable;
			}
		}
	}

	[DebuggerHidden]
	private IEnumerator Start()
	{
		yield return new WaitForEndOfFrame();
		uiItem.OnClick += HandleOnClick;
		SetupCityEvent();
	}

	[DebuggerHidden]
	private IEnumerator DelayStart()
	{
		yield return new WaitForEndOfFrame();
		SetupCityEvent();
	}

	private void PlayShopAnimation()
	{
		if (animator != null)
		{
			if (animatorDisabler != null)
			{
				animatorDisabler.enabled = true;
			}
			animator.Play("ShopBuilding_AnimLoop", 0, 0f);
			animator.enabled = true;
		}
	}

	private void PlayShopTappedAnimation()
	{
		if (animator != null)
		{
			animator.Play("ShopBuilding_AnimTap");
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_wes_boing", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
		else
		{
			UnityEngine.Debug.Log("animator null");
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

	private void SetupCityEvent()
	{
		if (isSetup)
		{
			return;
		}
		if (GetComponent<Landmark>() != null && GetComponent<Landmark>().icon == null)
		{
			GetComponent<Landmark>().ResetLandmarkIcon();
		}
		shopSign = GetComponentInChildren<CityShopSign>(true);
		if (shopSign != null)
		{
			shopSign.gameObject.SetActive(false);
		}
		isSetup = true;
		uiItem.enabled = false;
		CityController.instance.communicator.StartDayTime += CheckShouldEnable;
		CityController.instance.communicator.StartNightTime += CheckShouldEnable;
		CheckShouldEnable();
	}

	private void HandleMissionAdded(int missionUID, bool dialogueMission)
	{
		CheckShouldEnable();
	}

	private void HandleMissionCompleted(int missionUID)
	{
		CheckShouldEnable();
	}

	public void ForceCheckShouldEnable()
	{
		CheckShouldEnable();
	}

	private void CheckShouldEnable()
	{
		_shouldEnable = false;
		if (activeEventData != null && activeEventData.disablesGameObject && activeEventData.disabledGameObject != null)
		{
			activeEventData.disabledGameObject.SetActive(true);
		}
		activeEventData = null;
		bool hasTournament = false;
		for (int i = 0; i < eventData.Count; i++)
		{
			CityEventData d = eventData[i];
			if (d.activatesTournament != null)
			{
				hasTournament = true;
				tournamentDef = d.activatesTournament;
			}
			if (activeEventData != null)
			{
				break;
			}
			if (d.activeOnCompletedMissionUID > -1 && Player.instance.GetMissionCompletedData(d.activeOnCompletedMissionUID) != null)
			{
				_shouldEnable = true;
			}
			if (d.hidesOnCompletedMissionUID > -1 && Player.instance.HasMissionCompleted(d.hidesOnCompletedMissionUID))
			{
				_shouldEnable = false;
				if (d.hidesChildrenWhenInvalid)
				{
					foreach (Transform t in base.transform)
					{
						t.gameObject.SetActive(false);
					}
				}
			}
			if (d.activeOnCompletedMissionUID == -1 && d.hidesOnCompletedMissionUID == -1)
			{
				_shouldEnable = true;
			}
			else if (!_shouldEnable)
			{
				continue;
			}
			activeEventData = d;
			if (d.initialConversation != null)
			{
				Conversation conv;
				if (d.initialConversation.missionUID < 0)
				{
					conv = d.initialConversation;
				}
				else
				{
					MissionData md = Player.instance.GetMissionData(d.initialConversation.missionUID);
					if (md == null)
					{
						conv = d.initialConversation;
					}
					else if (md.active && !md.completed)
					{
						conv = d.activeConversation;
					}
					else
					{
						continue;
					}
				}
				activeEventData = d;
				conversation = conv;
			}
		}
		if (activeEventData == null)
		{
			DisableEvent();
			HideTournamentLandmark();
		}
		else
		{
			EnableEvent();
			if (activeEventData.disablesGameObject && activeEventData.disabledGameObject != null)
			{
				activeEventData.disabledGameObject.SetActive(false);
			}
		}
		bool showLandmark = false;
		if (hasTournament)
		{
			if (!CityController.instance.tournamentBuildings.Contains(base.gameObject))
			{
				CityController.instance.tournamentBuildings.Add(base.gameObject);
			}
			if (tournamentDef != null)
			{
				bool unlocked = tournamentDef.district == CityDistrictType.Downtown;
				int uid;
				switch (tournamentDef.district)
				{
				case CityDistrictType.None:
					uid = 36;
					break;
				case CityDistrictType.Prison:
					uid = 20;
					break;
				case CityDistrictType.Uptown:
					uid = 18;
					break;
				case CityDistrictType.Beach:
					uid = 13;
					break;
				case CityDistrictType.Shady:
					uid = 8;
					break;
				default:
					uid = -1;
					break;
				}
				if (uid > -1)
				{
					unlocked |= Player.instance.GetMissionCompletedData(uid) != null;
				}
				bool closedDay = tournamentDef.timeOfDay == TimeOfDay.Day && !CityController.instance.communicator.isDayTime;
				bool closedNight = tournamentDef.timeOfDay == TimeOfDay.Night && CityController.instance.communicator.isDayTime;
				if (closedDay || closedNight)
				{
					tournamentClosed = true;
					if (shopSign != null)
					{
						StopShopAnimation();
						shopSign.gameObject.SetActive(true);
						if (closedDay)
						{
							shopSign.ShowClosedUntilDaySign();
						}
						else if (closedNight)
						{
							shopSign.ShowClosedUntilNightSign();
						}
					}
				}
				else
				{
					tournamentClosed = false;
					if (shopSign != null)
					{
						PlayShopAnimation();
						shopSign.gameObject.SetActive(false);
					}
				}
				if (unlocked)
				{
					ShowTournamentLandmark();
					showLandmark = true;
				}
			}
			else
			{
				StopShopAnimation();
			}
		}
		if (!showLandmark)
		{
			HideTournamentLandmark();
		}
		CheckBuildingPad();
		if (activeEventData != null && activeEventData.activatesTournament == null)
		{
			if (shopSign != null)
			{
				shopSign.gameObject.SetActive(false);
			}
			PlayShopAnimation();
		}
		if (EventEnabled__BackingField != null)
		{
			EventEnabled__BackingField(_shouldEnable, activeEventData);
		}
	}

	public void CheckBuildingPad()
	{
		bool open;
		if (shopSign != null)
		{
			if (!shopSign.gameObject.activeSelf)
			{
				open = true;
			}
			else
			{
				open = !shopSign.closedComingSoonText.gameObject.activeSelf;
			}
		}
		else
		{
			open = _shouldEnable;
		}
		if (OpenStatusUpdated__BackingField != null)
		{
			OpenStatusUpdated__BackingField(open);
		}
	}

	private void ShowTournamentLandmark()
	{
		if (GetComponent<Landmark>() == null)
		{
			StartCoroutine("SetupLandmarkIcon");
		}
	}

	[DebuggerHidden]
	private IEnumerator SetupLandmarkIcon()
	{
		if (GetComponent<Landmark>() == null)
		{
			Landmark landmark = base.gameObject.AddComponent<Landmark>();
			landmark.spriteName = "gui_citynotifiers_tournament";
			yield return new WaitForEndOfFrame();
			yield return new WaitForEndOfFrame();
			landmark.ResetSpriteIcon();
			landmark.zoomedInSettings.showTail = true;
			landmark.zoomedInSettings.hideWhenInView = true;
			landmark.zoomedInSettings.hideWhenInView = true;
			landmark.zoomedOutSettings.snapToEdge = false;
			landmark.zoomedOutSettings.hideAtMinScale = false;
			landmark.zoomedOutSettings.minScale = 0.6f;
			landmark.zoomedOutSettings.maxScale = 0.6f;
			landmark.UpdateZoomSettings();
		}
		yield return new WaitForEndOfFrame();
	}

	private void HideTournamentLandmark()
	{
		if (GetComponent<Landmark>() != null)
		{
			UnityEngine.Object.Destroy(GetComponent<Landmark>());
		}
	}

	private void EnableEvent()
	{
		uiItem.enabled = true;
	}

	private void DisableEvent()
	{
		uiItem.enabled = false;
		if (activeEventData != null && activeEventData.disablesGameObject && activeEventData.disabledGameObject != null)
		{
			activeEventData.disabledGameObject.SetActive(true);
		}
	}

	private void HandleOnClick()
	{
		UnityEngine.Debug.Log("Handle on click");
		if (activeEventData == null || Tutorial.instance.currentStep == Tutorial.Step.CityTutorialViewMapStart || !CityController.instance.cityCharacter.AllowInput)
		{
			return;
		}
		if ((FlashSaleController.instance != null && FlashSaleController.instance.FlashSaleActive) || CityController.instance.pinchZoomer.isZoomedOut || CityReward.instance.showingRewards)
		{
			return;
		}
		if (closestNode == null)
		{
			closestNode = CityController.instance.GetNearestPathNodeToPosition(base.transform.position, false);
		}
		PlayShopTappedAnimation();
		if (CityController.instance.cityCharacter.CurrentNode != closestNode)
		{
			CityController.instance.cityCharacter.MoveToInteractiveNode(closestNode, InteractWithEvent);
			CityController.instance.pinchZoomer.ZoomIn(true);
		}
		else
		{
			InteractWithEvent();
		}
	}

	private void InteractWithEvent()
	{
		CityController.instance.cityCharacter.StopMove(true, true);
		if (activeEventData.completesMissionUID > -1)
		{
			MissionData md = Player.instance.GetMissionData(activeEventData.completesMissionUID);
			if (md != null)
			{
				Player.instance.CollectMission(md.uid, true);
				Player.instance.CompleteMission(md.uid, false);
				Player.instance.Save();
			}
			if (activeEventData.hidesChildrenWhenInvalid)
			{
				foreach (Transform t in base.transform)
				{
					t.gameObject.SetActive(false);
				}
			}
		}
		if (activeEventData == null)
		{
			return;
		}
		Conversation conv;
		if (activeEventData.activatesTournament == null || tournamentClosed)
		{
			if (!string.IsNullOrEmpty(activeEventData.activatesScene))
			{
				if (CityController.instance.exitingCityScene)
				{
					return;
				}
				SaveUtility.SetString("PlayerPosition", CityController.instance.cityCharacter.gameObject.transform.position.ToString(), false);
				CityController.instance.communicator.SaveDayAndTime(true);
				Player.instance.IncreaseCurrentTime(20);
				CityController.instance.ExitCityScene();
				LoadingScreenCover.LoadScene(activeEventData.activatesScene, true, null);
				return;
			}
			if (activeEventData.initialConversation == null)
			{
				return;
			}
			conv = activeEventData.initialConversation;
		}
		else if (Player.instance.activeParty.Count > 5)
		{
			SaveUtility.SetString("PlayerPosition", CityController.instance.cityCharacter.gameObject.transform.position.ToString(), false);
			CityController.instance.communicator.SaveDayAndTime(true);
			Player.instance.IncreaseCurrentTime(20);
			CityController.instance.ExitCityScene();
			TournamentController.initDefinition = activeEventData.activatesTournament;
			LoadingScreenCover.LoadScene("Tournament", true, null);
			return;
		}
		else
		{
			conv = Resources.Load("Data/Conversations/CONVO_MRCHIBI_TOURNYREQ_SIXFIGS") as Conversation;
		}
		CityController.instance.StartCoroutine(CityController.instance.ShowDialogue(conv, true, null, false, 0f));
	}
}
