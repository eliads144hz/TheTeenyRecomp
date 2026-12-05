using System.Collections;
using System.Diagnostics;
using DG.Tweening;
using UnityEngine;

[RequireComponent(typeof(tk2dUIItem))]
[RequireComponent(typeof(UnityEngine.BoxCollider))]
[ExecuteInEditMode]
public class QuestItem : MonoBehaviour
{
	private tk2dUIItem uiItem;

	private BoxCollider collider;

	public string guid;

	public int activatedByMissionUID;

	public int activatedBySecondMissionUID;

	public int activatedByCompletedMissionUID;

	public bool alwaysDisplay;

	public bool activatedByMultipleMissions;

	public QuestItemType type;

	public GameObject groupObject;

	public GameObject glintObject;

	public Animator animator;

	private void Awake()
	{
		uiItem = GetComponent<tk2dUIItem>();
		collider = GetComponent<BoxCollider>();
	}

	private void OnEnable()
	{
		uiItem.OnClick += HandleOnClick;
	}

	private void OnDisable()
	{
		uiItem.OnClick -= HandleOnClick;
	}

	[DebuggerHidden]
	private IEnumerator Start()
	{
		if (Application.isPlaying)
		{
			groupObject = base.transform.GetChild(0).gameObject;
			DisableQuestItem(true);
			yield return new WaitForEndOfFrame();
			Player.instance.MissionAdded += HandleMissionAdded;
			Player.instance.MissionCompleted += HandleMissionCompleted;
			Player.instance.MissionUpdated += HandleMissionUpdated;
			yield return new WaitForEndOfFrame();
			CheckShouldEnable();
		}
		yield return new WaitForEndOfFrame();
	}

	private void OnDestroy()
	{
		if (Player.instance != null)
		{
			Player.instance.MissionAdded -= HandleMissionAdded;
			Player.instance.MissionCompleted -= HandleMissionCompleted;
			Player.instance.MissionUpdated -= HandleMissionUpdated;
		}
	}

	private void DisableQuestItem(bool forceOff = false)
	{
		if (collider != null)
		{
			collider.enabled = false;
		}
		if (!(groupObject != null))
		{
			return;
		}
		if (forceOff || !alwaysDisplay)
		{
			groupObject.SetActive(false);
			return;
		}
		if (glintObject != null)
		{
			glintObject.SetActive(false);
		}
		groupObject.SetActive(true);
	}

	private void EnableQuestItem()
	{
		if (collider != null)
		{
			collider.enabled = true;
		}
		if (groupObject != null)
		{
			groupObject.SetActive(true);
		}
		if (glintObject != null)
		{
			glintObject.SetActive(true);
		}
	}

	private void HandleMissionUpdated(int missionUID)
	{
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

	private void CheckShouldEnable()
	{
		bool flag = false;
		if (Player.instance.HasCollectedGlintGUID(guid))
		{
			flag = true;
		}
		else
		{
			for (int i = 0; i < Player.instance.activeMissions.Count; i++)
			{
				MissionData missionData = Player.instance.activeMissions[i];
				if (missionData.uid == activatedByMissionUID)
				{
					flag |= !missionData.completed;
				}
				if (activatedByMultipleMissions && missionData.uid == activatedBySecondMissionUID)
				{
					flag |= !missionData.completed;
				}
			}
			if (activatedByCompletedMissionUID > -1)
			{
				flag |= Player.instance.GetMissionCompletedData(activatedByCompletedMissionUID) != null;
			}
			if (flag)
			{
				EnableQuestItem();
				return;
			}
		}
		DisableQuestItem(flag);
	}

	private void HandleQuestItemClicked()
	{
		if (FlashSaleController.instance != null && FlashSaleController.instance.FlashSaleActive)
		{
			return;
		}
		CityController.instance.cityCharacter.StopMove(true, true);
		uiItem.enabled = false;
		CommunicatorManager.instance.UpdateMissionWithTargetMessage(type.ToString(), 1);
		Vector3 position = CityController.instance.cameraHolder.GetComponent<CameraPinchZoomer>().thisCamera.WorldToScreenPoint(groupObject.transform.position);
		position = GameUI.instance.missionRevealCamera.ScreenToWorldPoint(position);
		groupObject.transform.parent = null;
		groupObject.transform.position = position;
		groupObject.transform.localScale = new Vector3(125f, 125f, 125f);
		groupObject.layer = LayerMask.NameToLayer("UI");
		groupObject.transform.DOMove(GameUI.instance.missionFlagIcon.position, 0.8f).SetEase(Ease.OutSine).OnComplete(delegate
		{
			groupObject.transform.DOScale(new Vector3(175f, 175f, 175f), 0.1f).OnComplete(delegate
			{
				groupObject.transform.DOScale(Vector3.zero, 0.1f).SetDelay(0.1f).OnComplete(delegate
				{
					groupObject.SetActive(false);
				});
			});
		});
		if (animator != null)
		{
			animator.Play("City_dumpster_tap");
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_wes_boing", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_bean_collect", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		Player.instance.CollectGlint(guid, CityController.instance.communicator.GetCurrentDay());
	}

	private void HandleOnClick()
	{
		if (!CityController.instance.pinchZoomer.isZoomedOut)
		{
			HandleQuestItemClicked();
		}
	}
}
