using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using System.Diagnostics;
using TMPro;
using UnityEngine;

public class CommunicatorMission : MonoBehaviour
{
	public Animator animator;

	public bool storyMission;

	public TextMeshPro description;

	public TextMeshPro rewardMoneyAmnt;

	public TextMeshPro rewardMoneyPlusAmnt;

	public tk2dSprite icon;

	public tk2dSprite pinbox;

	public tk2dSprite portrait;

	public tk2dSprite rewardSprite;

	public GameObject completeCheckMark;

	public GameObject newBanner;

	public GameObject rewardMoney;

	public GameObject rewardMoneyPlus;

	public GameObject rewardModChip;

	public GameObject collectButton;

	public GameObject hintButton;

	public GameObject collect1;

	public GameObject collect2;

	public GameObject collect3;

	public GameObject collect4;

	public GameObject collect5;

	public GameObject versus;

	public TextMeshPro numberNeeded;

	public TextMeshPro numberCompleted;

	public TextMeshPro versusText;

	public TextMeshPro versusText2;

	private int uid = -1;

	private bool preventClick;

	public int GetUID
	{
		get
		{
			return uid;
		}
	}

	private void OnEnable()
	{
		Player.instance.MissionPinned += HandleMissionPinned;
		Player.instance.MissionCompleted += HandleMissionCompleted;
		hintButton.GetComponent<tk2dUIItem>().OnClick += ClickedMissionHint;
		if (storyMission)
		{
			bool flag = false;
			for (int i = 0; i < Player.instance.activeMissions.Count; i++)
			{
				flag |= GameManager.instance.communicatorDatabase.GetMission(Player.instance.activeMissions[i].uid).type == MissionType.Story;
			}
			if (!flag)
			{
				animator.transform.localPosition = new Vector3(0f, animator.transform.localPosition.y, animator.transform.localPosition.z);
				animator.enabled = false;
				animator.Play("empty", 0, 0f);
			}
		}
		if (uid == -1)
		{
			hintButton.SetActive(false);
		}
	}

	private void OnDisable()
	{
		Player.instance.MissionPinned -= HandleMissionPinned;
		Player.instance.MissionCompleted -= HandleMissionCompleted;
		hintButton.GetComponent<tk2dUIItem>().OnClick -= ClickedMissionHint;
	}

	public void CheckVisibility()
	{
		if (animator != null)
		{
			animator.gameObject.SetActive(base.transform.position.y <= 300f);
		}
	}

	public void ScollerScrolled(tk2dUIScrollableArea scrollableArea)
	{
		if (GetComponent<tk2dUIItem>() != null)
		{
			GetComponent<tk2dUIItem>().Exit();
		}
		CheckVisibility();
	}

	private void HandleMissionPinned(int missionUID)
	{
		MissionData missionData = Player.instance.GetMissionData(missionUID);
		bool flag = missionData == null || !missionData.pinned;
		pinbox.SetSprite((flag || uid != missionUID) ? "gui_communicator_missions_pinbox" : "gui_communicator_missions_pin");
	}

	private void HandleMissionCompleted(int missionUID)
	{
		if (uid == missionUID)
		{
			collectButton.SetActive(true);
			rewardMoney.SetActive(false);
			rewardMoneyPlus.SetActive(false);
			completeCheckMark.SetActive(true);
		}
	}

	public void UpdateWithEndGameDescription()
	{
		description.text = Language.Get("ENDGAMEMISSIONLABEL", "MENUS,GUI");
		pinbox.gameObject.SetActive(false);
		preventClick = true;
		if (hintButton != null)
		{
			hintButton.SetActive(false);
		}
		if (rewardMoney != null)
		{
			rewardMoney.SetActive(false);
		}
		if (rewardMoneyPlus != null)
		{
			rewardMoneyPlus.SetActive(false);
		}
		if (newBanner != null)
		{
			newBanner.SetActive(false);
		}
		if (icon != null)
		{
			icon.SetSprite("gui_communicator_missions_icon_mainmission");
		}
	}

	public void UpdateWithMissionUID(int missionUID)
	{
		Mission mission = GameManager.instance.communicatorDatabase.GetMission(missionUID);
		if (mission == null)
		{
			return;
		}
		hintButton.SetActive(!mission.hideLocationButton);
		if (description != null)
		{
			description.text = Language.Get(mission.descriptionKey, "MISSIONS");
		}
		rewardMoneyAmnt.text = mission.coinReward.ToString();
		rewardMoneyPlusAmnt.text = mission.coinReward.ToString();
		uid = missionUID;
		MissionData missionData = Player.instance.GetMissionData(uid);
		pinbox.SetSprite((!missionData.pinned) ? "gui_communicator_missions_pinbox" : "gui_communicator_missions_pin");
		CommunicatorManager.instance.CheckAllCollectMissions();
		if (!missionData.completed || missionData.collected)
		{
			newBanner.SetActive(false);
			collectButton.SetActive(false);
			rewardMoney.SetActive(false);
			rewardMoneyPlus.SetActive(false);
			completeCheckMark.SetActive(false);
			if (mission.characterRewards.Count >= 1 || mission.modChipReward >= 0)
			{
				rewardMoney.SetActive(false);
				rewardMoneyPlus.SetActive(true);
				rewardSprite.gameObject.SetActive(true);
				if (mission.characterRewards.Count >= 1)
				{
					rewardSprite.SetSprite("gui_communicator_missions_rewards_figure");
				}
				else if (mission.modChipReward >= 0)
				{
					rewardSprite.SetSprite("gui_communicator_missions_rewards_modchip");
				}
			}
			else
			{
				rewardMoney.SetActive(true);
				rewardMoneyPlus.SetActive(false);
			}
			if (mission.modChipReward == -1 && mission.characterRewards.Count == 0)
			{
				rewardModChip.SetActive(false);
			}
			if (!missionData.viewed)
			{
				GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_communicator_missions_newmission", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
				newBanner.SetActive(true);
			}
			else
			{
				newBanner.SetActive(false);
			}
		}
		else
		{
			newBanner.SetActive(false);
			collectButton.SetActive(true);
			rewardMoney.SetActive(false);
			rewardMoneyPlus.SetActive(false);
			completeCheckMark.SetActive(true);
		}
		if (mission.sideType == MissionSideType.Tournament)
		{
			numberCompleted.gameObject.SetActive(false);
		}
		if (mission.sideType == MissionSideType.Investigate || mission.sideType == MissionSideType.TellCharacter)
		{
			if (string.IsNullOrEmpty(mission.iconSpriteName))
			{
				icon.gameObject.SetActive(false);
			}
			else
			{
				icon.SetSprite(mission.iconSpriteName);
			}
			description.text = Language.Get(mission.descriptionKey, "MISSIONS");
			description.gameObject.SetActive(true);
			versus.SetActive(false);
			numberCompleted.gameObject.SetActive(false);
		}
		if (mission.sideType == MissionSideType.Find || mission.sideType == MissionSideType.Deliver)
		{
			if (string.IsNullOrEmpty(mission.iconSpriteName))
			{
				icon.gameObject.SetActive(false);
			}
			else
			{
				icon.SetSprite(mission.iconSpriteName);
			}
			description.gameObject.SetActive(true);
			versus.SetActive(false);
			numberCompleted.gameObject.SetActive(true);
			numberCompleted.text = missionData.currentAmount.ToString() + "/" + mission.amountNeeded.ToString();
			description.text = Language.Get(mission.descriptionKey, "MISSIONS").Replace("{0}", Mathf.Max(0, mission.amountNeeded - missionData.currentAmount).ToString());
		}
		if (mission.sideType == MissionSideType.Battle)
		{
			icon.SetSprite("gui_communicator_missions_icon_battle");
			numberCompleted.text = missionData.currentAmount.ToString() + "/" + mission.amountNeeded.ToString();
			if (mission.amountNeeded < 2)
			{
				numberCompleted.gameObject.SetActive(false);
			}
			if (mission.descriptionOverrides)
			{
				description.text = Language.Get(mission.descriptionKey, "MISSIONS");
				description.gameObject.SetActive(true);
				versus.SetActive(false);
			}
			else
			{
				versus.SetActive(true);
				if (!string.IsNullOrEmpty(mission.shortTypeNameKey))
				{
					versusText.text = Language.Get(mission.shortTypeNameKey, "MENUS,GUI");
				}
				if (mission.iconSpriteCollection != null)
				{
					portrait.SetSprite(mission.iconSpriteCollection, mission.iconSpriteName);
				}
				else
				{
					portrait.SetSprite(mission.iconSpriteName);
				}
				portrait.transform.localScale = mission.iconScale;
				numberNeeded.text = Mathf.Max(0, mission.amountNeeded - missionData.currentAmount).ToString();
			}
		}
		if (mission.sideType == MissionSideType.Buy)
		{
			icon.SetSprite("gui_communicator_missions_icon_shop");
			numberCompleted.text = Mathf.Min(mission.amountNeeded, missionData.currentAmount).ToString() + "/" + mission.amountNeeded.ToString();
			if (mission.descriptionOverrides)
			{
				description.text = Language.Get(mission.descriptionKey, "MISSIONS");
				description.gameObject.SetActive(true);
				versus.SetActive(false);
			}
			else
			{
				versus.SetActive(true);
				versusText.text = "BUY";
				numberNeeded.text = Mathf.Max(0, mission.amountNeeded - missionData.currentAmount).ToString();
				if (mission.buyCharacterClass != CharacterClass.None)
				{
					versusText2.gameObject.SetActive(false);
					portrait.gameObject.SetActive(true);
					if (mission.iconSpriteCollection != null)
					{
						portrait.SetSprite(mission.iconSpriteCollection, mission.iconSpriteName);
					}
					else
					{
						portrait.SetSprite(mission.iconSpriteName);
					}
					portrait.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
				}
				else
				{
					versusText2.text = "FIGS";
					versusText2.gameObject.SetActive(true);
				}
			}
		}
		if (mission.sideType != MissionSideType.Collect)
		{
			return;
		}
		versus.SetActive(false);
		int count = mission.collectUIDS.Count;
		CharacterDatabase characterDatabase = GameManager.instance.characterDatabase;
		GameObject gameObject;
		switch (count)
		{
		case 2:
			gameObject = collect2;
			break;
		case 3:
			gameObject = collect3;
			break;
		case 4:
			gameObject = collect4;
			break;
		case 5:
			gameObject = collect5;
			break;
		default:
			gameObject = collect1;
			break;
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
		for (int j = 0; j < missionData.collectedUIDs.Count; j++)
		{
			bool flag = false;
			for (int k = 0; k < componentsInChildren.Length; k++)
			{
				if (flag)
				{
					continue;
				}
				if (missionData.collectedUIDs[j] == mission.collectUIDS[k] && !list.Contains(k))
				{
					list.Add(k);
					componentsInChildren[k].checkmark.SetActive(true);
					flag = true;
				}
			}
		}
		gameObject.SetActive(true);
		numberCompleted.text = list.Count.ToString() + "/" + mission.amountNeeded.ToString();
		versusText.text = "Collect";
	}

	public void PlayIntroAnimation()
	{
		MissionData missionData = Player.instance.GetMissionData(uid);
		Mission mission = GameManager.instance.communicatorDatabase.GetMission(uid);
		if (missionData == null)
		{
			return;
		}
		if (!missionData.viewed)
		{
			missionData.viewed = true;
			if (animator != null)
			{
				if (mission.type == MissionType.Story)
				{
					StartCoroutine("PlayNewStoryMissionAnimation");
				}
				if (mission.type == MissionType.Side)
				{
					animator.Play("MissionPopup_New_SideMission", 0, 0f);
				}
			}
			return;
		}
		if (animator != null && mission.type == MissionType.Story)
		{
			animator.transform.localPosition = new Vector3(0f, animator.transform.localPosition.y, animator.transform.localPosition.z);
			animator.enabled = false;
		}
		if (animator != null)
		{
			animator.Play("empty", 0, 0f);
		}
	}

	[DebuggerHidden]
	private IEnumerator PlayNewStoryMissionAnimation()
	{
		animator.enabled = false;
		animator.transform.localPosition = new Vector3(400f, animator.transform.localPosition.y, animator.transform.localPosition.z);
		yield return new WaitForEndOfFrame();
		Communicator communicator = CityController.instance.communicator;
		while (communicator.missionsPopUpAnimator.IsName("communicator_missionpopup_intro") && communicator.missionsPopUpAnimator.NormalizedTime() < 0.7f)
		{
			yield return new WaitForEndOfFrame();
		}
		animator.enabled = true;
		animator.Play("MissionPopup_New_StoryMission", 0, 0f);
	}

	private void ClickedMission()
	{
		if (preventClick)
		{
			return;
		}
		pinbox.SetSprite("gui_communicator_missions_pin");
		MissionData pinnedMission = Player.instance.GetPinnedMission();
		if (pinnedMission == null || pinnedMission.uid != uid)
		{
			Player.instance.PinMission(uid);
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_communicator_pinbutton", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
			CityController.instance.communicator.CheckForPinnedMission();
		}
		CityController.instance.communicator.OnClickMissions();
	}

	[DebuggerHidden]
	private IEnumerator CollectReward()
	{
		Mission mission = GameManager.instance.communicatorDatabase.GetMission(uid);
		if (mission.completionConvo != null)
		{
			yield return CityController.instance.PlayConvo((Conversation)mission.completionConvo);
		}
		CityReward.instance.ShowRewardForMission(uid);
		Player.instance.CollectMission(uid, true);
	}

	private void ClickedCollect()
	{
		if (Player.instance.GetMissionData(uid) != null)
		{
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_communicator_missions_collect", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
			StartCoroutine("CollectReward");
		}
	}

	private void ClickedDebugComplete()
	{
		MissionData missionData = Player.instance.GetMissionData(uid);
		if (missionData != null)
		{
			missionData.completed = true;
			Player.instance.UpdateMission(uid);
		}
	}

	private void ClickedMissionHint()
	{
		if (uid == -1)
		{
			return;
		}
		MissionData pinnedMission = Player.instance.GetPinnedMission();
		if (pinnedMission != null && pinnedMission.uid != uid && uid >= 0)
		{
			ClickedMission();
		}
		CityController.instance.communicator.OnClickMissions();
		if (!CityController.instance.pinchZoomer.isZoomedOut)
		{
			CityController.instance.pinchZoomer.ZoomOut(true);
		}
		if (uid < 0)
		{
			return;
		}
		Mission mission = GameManager.instance.communicatorDatabase.GetMission(uid);
		if (mission.missionLocationShop >= 0)
		{
			for (int i = 0; i < CityController.instance.cityShops.Count; i++)
			{
				CityShop cityShop = CityController.instance.cityShops[i];
				if (cityShop.shopUID == mission.missionLocationShop)
				{
					Landmark landmark = cityShop.gameObject.GetComponent<Landmark>();
					if (landmark != null && landmark.icon != null)
					{
						CityController.instance.LandmarkWayPointClicked(landmark.icon, false, false);
					}
					else
					{
						Vector3 position = cityShop.gameObject.transform.position;
						CityController.instance.cameraHolder.transform.DOMove(position, 0.6f, false);
						CityController.instance.MoveWayPointToPosition(position);
					}
					break;
				}
			}
		}
		if (mission.missionTournamentLocation != null)
		{
			for (int j = 0; j < CityController.instance.tournamentBuildings.Count; j++)
			{
				CityEvent component = CityController.instance.tournamentBuildings[j].GetComponent<CityEvent>();
				if (component.tournamentDef.Equals(mission.missionTournamentLocation))
				{
					Landmark landmark2 = component.gameObject.GetComponent<Landmark>();
					if (landmark2 != null && landmark2.icon != null)
					{
						CityController.instance.LandmarkWayPointClicked(landmark2.icon, false, false);
					}
					else
					{
						Vector3 position2 = component.gameObject.transform.position;
						CityController.instance.cameraHolder.transform.DOMove(position2, 0.6f, false);
						CityController.instance.MoveWayPointToPosition(position2);
					}
					break;
				}
			}
		}
		if (mission.missionLocationNPC != CharacterName.None)
		{
			for (int k = 0; k < CityController.instance.activeNpcs.Count; k++)
			{
				CityNPC cityNPC = CityController.instance.activeNpcs[k];
				if (cityNPC != null && cityNPC.character == mission.missionLocationNPC)
				{
					Landmark landmark = cityNPC.GetLandmark();
					if (landmark != null && landmark.icon != null)
					{
						CityController.instance.LandmarkWayPointClicked(cityNPC.GetLandmark().icon, false, false);
					}
					else
					{
						Vector3 position = cityNPC.gameObject.transform.position;
						CityController.instance.cameraHolder.transform.DOMove(position, 0.6f, false);
						CityController.instance.MoveWayPointToPosition(position);
					}
					break;
				}
			}
		}
		if (!string.IsNullOrEmpty(mission.missionLocation))
		{
			Vector3 vector = CityController.Vector3FromString(mission.missionLocation);
			CityController.instance.cameraHolder.transform.DOMove(vector, 0.6f, false);
			CityController.instance.MoveWayPointToPosition(vector);
		}
	}
}
