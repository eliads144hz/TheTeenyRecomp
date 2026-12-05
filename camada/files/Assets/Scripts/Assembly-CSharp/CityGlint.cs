using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

[RequireComponent(typeof(tk2dUIItem))]
[RequireComponent(typeof(UnityEngine.BoxCollider))]
[RequireComponent(typeof(TransformLink))]
[ExecuteInEditMode]
public class CityGlint : MonoBehaviour
{
	public string guid;

	public int instanceID;

	public GlintType type;

	public bool onlyOnce;

	public bool activatedByMission;

	public int activatedByMissionUID;

	public bool activatedByMail;

	public int activatedByMailUID;

	public int activatedByCharacterUID;

	public TimeOfDay spawnDayNight;

	public float spawnChance;

	public int spawnMinDays;

	private tk2dUIItem uiItem;

	private BoxCollider collider;

	public int coinReward;

	public Conversation conversation;

	public List<CharacterRewardData> figureReward;

	public int modchipUID;

	public int missionUID;

	public int invalidAfterCompletedMissionUID;

	public int activeAfterCompletedMissionUID;

	public GameObject glintObject;

	public string eventName;

	public bool eventNameRequiredToEnable;

	public string eventNameToEnable;

	public int eventNameRequiredMinDays;

	public int amount;

	public Animator animator;

	private bool isDayTime;

	private bool isSetup;

	private int currencyIncrement;

	private int leftover;

	private bool handlingGlint;

	private void Awake()
	{
		uiItem = GetComponent<tk2dUIItem>();
		collider = GetComponent<BoxCollider>();
	}

	private void OnEnable()
	{
		uiItem.OnClick += HandleOnClick;
		SetupGlint();
	}

	private void OnDisable()
	{
		uiItem.OnClick -= HandleOnClick;
		BreakdownGlint();
	}

	private void OnDestroy()
	{
		BreakdownGlint();
	}

	[DebuggerHidden]
	private IEnumerator Start()
	{
		if (Application.isPlaying)
		{
			DisableGlint(false);
			yield return new WaitForEndOfFrame();
			SetupGlint();
		}
	}

	private void SetupGlint()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		if (!isSetup && CityController.instance != null)
		{
			isSetup = true;
			GetComponent<TransformLink>().linkTo = CityController.instance.cameraHolder;
			CityController.instance.communicator.StartDayTime += HandleStartDayTime;
			CityController.instance.communicator.StartNightTime += HandleStartNightTime;
			Player.instance.MissionAdded += HandleMissionAdded;
			Player.instance.MissionCompleted += HandleMissionCompleted;
			if (activatedByMail)
			{
				Player.instance.MailViewed += HandleMailViewed;
			}
			FlashSaleController.instance.FlashSaleStarted += HandleFlashSaleStarted;
			isDayTime = CityController.instance.communicator.isDayTime;
		}
		if (CityController.instance != null)
		{
			CheckShouldEnable();
		}
	}

	private void BreakdownGlint()
	{
		if (!Application.isPlaying || !isSetup)
		{
			return;
		}
		isSetup = false;
		if (CityController.instance != null)
		{
			CityController.instance.communicator.StartDayTime -= HandleStartDayTime;
			CityController.instance.communicator.StartNightTime -= HandleStartNightTime;
		}
		if (Player.instance != null)
		{
			Player.instance.MissionAdded -= HandleMissionAdded;
			Player.instance.MissionCompleted -= HandleMissionCompleted;
			if (activatedByMail)
			{
				Player.instance.MailViewed -= HandleMailViewed;
			}
		}
		if (FlashSaleController.instance != null)
		{
			FlashSaleController.instance.FlashSaleStarted -= HandleFlashSaleStarted;
		}
	}

	private void DisableGlint(bool lateDisable = false)
	{
		if (lateDisable)
		{
			StartCoroutine(DelayedDisableGlint());
			return;
		}
		if (collider != null)
		{
			collider.enabled = false;
		}
		if (glintObject != null)
		{
			glintObject.SetActive(false);
		}
	}

	[DebuggerHidden]
	private IEnumerator DelayedDisableGlint()
	{
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();
		DisableGlint(false);
	}

	private void EnableGlint()
	{
		if (collider != null)
		{
			collider.enabled = true;
		}
		if (glintObject != null)
		{
			glintObject.SetActive(true);
		}
	}

	private void CollectGlint()
	{
		DisableGlint(true);
		Player.instance.CollectGlint(guid, CityController.instance.communicator.GetCurrentDay());
	}

	private void HandleMailViewed(int mailUID)
	{
		CheckShouldEnable();
	}

	private void HandleStartDayTime()
	{
		isDayTime = true;
		CheckShouldEnable();
	}

	private void HandleStartNightTime()
	{
		isDayTime = false;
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

	private void HandleFlashSaleStarted()
	{
		CheckShouldEnable();
	}

	private void CheckShouldEnable()
	{
		if (FlashSaleController.instance.FlashSaleActive || (type == GlintType.ModChip && modchipUID < 0))
		{
			DisableGlint(false);
			return;
		}
		if (!onlyOnce && Player.instance.HasCollectedGlintGUID(guid) && Player.instance.currentDay != Player.instance.GetCollectedGlintGUIDDay(guid))
		{
			Player.instance.ClearCollectedGlintGUID(guid);
		}
		if (Player.instance.HasCollectedGlintGUID(guid) || CityController.instance.communicator.GetCurrentDay() < spawnMinDays)
		{
			DisableGlint(false);
			return;
		}
		if (activatedByMission)
		{
			if (activatedByMissionUID > -1)
			{
				MissionData missionData = Player.instance.GetMissionData(activatedByMissionUID);
				if (missionData == null || missionData.collected)
				{
					DisableGlint(false);
					return;
				}
			}
			if (activeAfterCompletedMissionUID > -1 && Player.instance.GetMissionCompletedData(activeAfterCompletedMissionUID) == null)
			{
				DisableGlint(false);
				return;
			}
			if (invalidAfterCompletedMissionUID > -1 && Player.instance.GetMissionCompletedData(invalidAfterCompletedMissionUID) != null)
			{
				DisableGlint(false);
				return;
			}
		}
		if (activatedByMail)
		{
			MailData mailData = Player.instance.GetMailData(activatedByMailUID);
			if (mailData == null || !mailData.viewed)
			{
				DisableGlint(false);
				return;
			}
		}
		if (type == GlintType.RequiresCharacter && activatedByCharacterUID > -1 && !Player.instance.HasCharacter(activatedByCharacterUID))
		{
			DisableGlint(false);
			return;
		}
		if ((spawnDayNight == TimeOfDay.Night && isDayTime) || (spawnDayNight == TimeOfDay.Day && !isDayTime))
		{
			DisableGlint(false);
			return;
		}
		if (type == GlintType.CommunicatorEvent)
		{
			spawnChance = 1f;
		}
		if (!eventNameRequiredToEnable)
		{
			if (spawnChance < 1f && spawnChance <= Random.value)
			{
				return;
			}
			EnableGlint();
			return;
		}
		int @int = SaveUtility.GetInt(eventNameToEnable, -1);
		if (@int > -1 && eventNameRequiredMinDays + @int <= Player.instance.currentDay)
		{
			EnableGlint();
		}
		else
		{
			DisableGlint(false);
		}
	}

	private void HandleOnClick()
	{
		// Port-only: DialogueTree.IsOpen - a glint tapped while an NPC dialogue is opening/open stacked a second interaction and locked Robin.
		if (CityController.instance.pinchZoomer.isZoomedOut || CityReward.instance.showingRewards || DialogueTree.IsOpen)
		{
			return;
		}
		if (!CityController.instance.cityCharacter.AllowInput && Tutorial.instance != null && !Tutorial.instance.isActive)
		{
			return;
		}
		switch (type)
		{
		case GlintType.Coin:
			HandleCoin();
			break;
		case GlintType.Conversation:
			HandleConversation();
			break;
		case GlintType.Figure:
			HandleFigureReward();
			break;
		case GlintType.ModChip:
			HandleModChip();
			break;
		case GlintType.MissionComplete:
			HandleMissionComplete();
			break;
		case GlintType.CommunicatorEvent:
			HandleCommunicatorEvent();
			break;
		case GlintType.MailBoxScam:
			HandleMailBoxScam();
			break;
		case GlintType.RequiresCharacter:
			HandleRequiresCharacter();
			break;
		}
		if (animator != null)
		{
			animator.Play("City_dumpster_tap");
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_wes_boing", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
	}

	private void HandleCoin()
	{
		CollectGlint();
		StartCoroutine("StartCoinPickupRoutine");
	}

	[DebuggerHidden]
	private IEnumerator StartCoinPickupRoutine()
	{
		WalletGUI walletGUI = CityController.instance.walletGUI;
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_results_coinsadd", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0.1f, false, false);
		GameObject coinParticle = ObjectPool.GetObjectFromResource("Prefabs/GUI/VictoryCoin_Particle System", Vector3.zero, true);
		ParticleSystem coinParticleSystem = coinParticle.GetComponent<ParticleSystem>();
		coinParticleSystem.maxParticles = coinReward;
		Vector3 screenPosition = GUICamera.instance.ScreenToWorldPoint(Camera.main.WorldToScreenPoint(base.transform.position));
		screenPosition.z = 0f;
		coinParticle.transform.position = screenPosition;
		int count = coinReward;
		currencyIncrement = Mathf.Max(1, Mathf.FloorToInt(count / coinParticleSystem.maxParticles));
		leftover = ((count > coinParticleSystem.maxParticles) ? (count % coinParticleSystem.maxParticles) : 0);
		walletGUI.particleAttractor.AttractParticleSystem(coinParticleSystem);
		walletGUI.particleAttractor.ParticleDestroyed += HandleOnParticleDestroyed;
		while (walletGUI.particleAttractor.numParticleSystems > 0)
		{
			yield return null;
		}
		walletGUI.particleAttractor.ParticleDestroyed -= HandleOnParticleDestroyed;
		CityController.instance.walletGUI.particleAttractor.ParticleDestroyed -= HandleOnParticleDestroyed;
	}

	private void HandleOnParticleDestroyed()
	{
		int num = currencyIncrement;
		if (leftover > 0)
		{
			num++;
			leftover--;
		}
		CityController.instance.walletGUI.AddToWallet(num);
	}

	private void HandleConversation()
	{
		CollectGlint();
		if (conversation != null)
		{
			CityController.instance.StartCoroutine(CityController.instance.ShowDialogue(conversation, true, null, false, 0f));
		}
	}

	private void HandleFigureReward()
	{
		CollectGlint();
		if (figureReward.Count >= 1)
		{
			CityReward.instance.ShowFigureReward(figureReward);
		}
	}

	private void HandleModChip()
	{
		CollectGlint();
		if (modchipUID >= 0)
		{
			CityReward.instance.ShowModChipReward(modchipUID);
		}
	}

	private void HandleMissionComplete()
	{
		CollectGlint();
		if (missionUID >= 0)
		{
			Player.instance.CompleteMission(missionUID, false);
		}
	}

	private void HandleCommunicatorEvent()
	{
		CollectGlint();
		if (!string.IsNullOrEmpty(eventName))
		{
			CommunicatorManager.instance.FireAnimationEvent(eventName);
		}
	}

	private void HandleMailBoxScam()
	{
		if (!handlingGlint)
		{
			StartCoroutine("StartMailBoxScam");
		}
	}

	private void HandleRequiresCharacter()
	{
		if (!handlingGlint)
		{
			StartCoroutine("StartRequiresCharacter");
		}
	}

	[DebuggerHidden]
	private IEnumerator StartMailBoxScam()
	{
		handlingGlint = true;
		CityController.instance.cityCharacter.AllowInput = false;
		PopupDialog dialog = ObjectPool.GetObjectFromResource<PopupDialog>("Prefabs/GUI/PopUP_Window_Coins", Vector3.zero, false);
		dialog.transform.parent = GUICamera.instance.anchorMiddleCenter;
		dialog.transform.localPosition = new Vector3(0f, 0f, -200f);
		dialog.headerText.text = Language.Get("WARNING", "MENUS,GUI");
		dialog.descriptionText.text = Language.Get("SCAMPOPUP", "MENUS,GUI");
		dialog.gameObject.SetActive(true);
		dialog.UpdateWithAmount(amount);
		if (Player.instance.currency < amount)
		{
			dialog.DisableConfirmButton();
		}
		else
		{
			dialog.EnableConfirmButton();
		}
		while (dialog.gameObject.activeSelf)
		{
			yield return null;
		}
		if (dialog.isConfirmed)
		{
			Player.instance.RemoveCurrency(amount);
			CollectGlint();
			if (missionUID > -1)
			{
				Player.instance.CompleteMission(missionUID, false);
			}
		}
		ObjectPool.PoolObject(dialog.gameObject, false);
		CityController.instance.cityCharacter.AllowInput = true;
		handlingGlint = false;
	}

	[DebuggerHidden]
	private IEnumerator StartRequiresCharacter()
	{
		handlingGlint = true;
		CityController.instance.cityCharacter.AllowInput = false;
		PopupDialog dialog = ObjectPool.GetObjectFromResource<PopupDialog>("Prefabs/GUI/PopUP_MissionFigureWindow2D", Vector3.zero, false);
		dialog.transform.parent = base.transform;
		dialog.transform.parent = GUICamera.instance.anchorMiddleCenter;
		dialog.transform.localPosition = new Vector3(0f, 0f, -200f);
		dialog.headerText.text = Language.Get("HOLDIT", "MENUS,GUI");
		dialog.descriptionText.text = Language.Get(GameManager.instance.communicatorDatabase.GetMission(missionUID).descriptionKey, "MISSIONS");
		dialog.gameObject.SetActive(true);
		while (dialog.gameObject.activeSelf)
		{
			yield return null;
		}
		if (dialog.isConfirmed)
		{
			Player.instance.RemoveLowestLevelCharacterWithUID(activatedByCharacterUID);
			CollectGlint();
			if (missionUID > -1)
			{
				Player.instance.CompleteMission(missionUID, false);
			}
		}
		ObjectPool.PoolObject(dialog.gameObject, false);
		CityController.instance.cityCharacter.AllowInput = true;
		handlingGlint = false;
	}
}
