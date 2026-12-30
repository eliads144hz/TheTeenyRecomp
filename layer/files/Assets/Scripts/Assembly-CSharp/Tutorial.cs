using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using DG.Tweening;
using UnityEngine;

public class Tutorial : MonoBehaviour
{
	public enum Step
	{
		None = 0,
		FirstSwipe = 1,
		FindFirstShop = 2,
		ShopTutorialPart1 = 3,
		ShopTutorialPart2 = 4,
		ShopTutorialPart3 = 5,
		ShopTutorialPart4 = 6,
		ShopTutorialPart5 = 7,
		ShopTutorialPart6 = 8,
		ShopTutorialPart7 = 9,
		ShopTutorialPart8 = 10,
		CityBattleRaven = 11,
		CityBattleRavenPart2 = 12,
		ShopTutorial2Start = 13,
		ShopTutorial2ChooseNextFigure = 14,
		ShopTutorial2SwipeToFront = 15,
		ShopTutorial2SwipeToBack = 16,
		ShopTutorial2PlaceInCart = 17,
		ShopTutorial2CheckOut = 18,
		ShopTutorial2Finished = 19,
		CityTutorialViewMapStart = 20,
		CityTutorialAfterJerkKidConvo = 21,
		CityTutorialFindBeastBoy = 22
	}

	public static Tutorial instance;

	public Step currentStep;

	public Transform cityNpcHolder;

	public GameObject tutorialRavenBattle1;

	public GameObject tutorialMissionNPC;

	public GameObject tutorialBeastBoy;

	public GameObject tutorialGlintObject;

	public bool cityScene;

	public bool shopScene;

	public bool battleScene;

	public List<PathNode> disablePathNodes1 = new List<PathNode>();

	public List<PathNode> enterParkPathNodes = new List<PathNode>();

	public PathNode tutorialGlintMoveToNode;

	private TutorialHand _tutorialHand;

	private TutorialPopUp _tutorialPopUp;

	private TutorialPopUp _tutorialPopUpShop;

	public bool _isActive;

	private float lastWrongWayPlayed;

	public static bool IgnoreNotifyReachedNode;

	private bool playedGlintTutorial;

	public GameObject findShopTapHand;

	private GameObject tutorialRavenNPC1;

	private GameObject tutorialRavenNPC;

	private bool hasTossedRaven;

	private TutorialHand tutorialHand
	{
		get
		{
			if (_tutorialHand == null)
			{
				_tutorialHand = UnityEngine.Object.Instantiate(Resources.Load("Prefabs/GUI/Tutorial/Tutorial_Hands") as GameObject).GetComponent<TutorialHand>();
			}
			return _tutorialHand;
		}
	}

	private TutorialPopUp tutorialPopUp
	{
		get
		{
			if (_tutorialPopUp == null)
			{
				_tutorialPopUp = UnityEngine.Object.Instantiate(Resources.Load("Prefabs/GUI/Tutorial/Tutorial_PopUp") as GameObject).GetComponent<TutorialPopUp>();
			}
			return _tutorialPopUp;
		}
	}

	private TutorialPopUp tutorialPopUpShop
	{
		get
		{
			if (_tutorialPopUpShop == null)
			{
				_tutorialPopUpShop = UnityEngine.Object.Instantiate(Resources.Load("Prefabs/GUI/Tutorial/Tutorial_PopUp_Shop") as GameObject).GetComponent<TutorialPopUp>();
			}
			return _tutorialPopUpShop;
		}
	}

	public bool isActive
	{
		get
		{
			return _isActive;
		}
	}

	private void Awake()
	{
		instance = this;
		currentStep = Step.None;
	}

	private void OnDestroy()
	{
		instance = null;
	}

	[DebuggerHidden]
	private IEnumerator Start()
	{
		yield return new WaitForEndOfFrame();
		if (shopScene)
		{
			CompleteStep(Step.FindFirstShop);
		}
		if (TitleScreenController.instance == null || !TitleScreenController.instance.titleScreenActive)
		{
			ContinueFromPreviousTutorial();
		}
	}

	public Step GetPreviousTutorialStep()
	{
		string[] names = Enum.GetNames(typeof(Step));
		for (int i = 1; i < names.Length; i++)
		{
			if (SaveUtility.GetInt(names[i] + "_Complete") == 0)
			{
				return (Step)i;
			}
		}
		return Step.None;
	}

	public void ContinueFromPreviousTutorial()
	{
		CheckCompletedShopTutorials();
		SetTutorial(GetPreviousTutorialStep());
		if (Player.instance.GetMissionCompletedData(5) != null || !cityScene)
		{
			return;
		}
		foreach (PathNode item in disablePathNodes1)
		{
			item.gameObject.SetActive(false);
		}
	}

	private void CheckCompletedShopTutorials()
	{
		if (Player.instance.GetMissionCompletedData(5) != null)
		{
			CompleteStep(Step.ShopTutorial2Start);
			CompleteStep(Step.ShopTutorial2ChooseNextFigure);
			CompleteStep(Step.ShopTutorial2SwipeToFront);
			CompleteStep(Step.ShopTutorial2SwipeToBack);
			CompleteStep(Step.ShopTutorial2PlaceInCart);
			CompleteStep(Step.ShopTutorial2CheckOut);
			CompleteStep(Step.ShopTutorial2Finished);
		}
	}

	public void SetTutorial(Step step)
	{
		currentStep = step;
		switch (step)
		{
		case Step.FirstSwipe:
			if (cityScene)
			{
				StopCoroutine("SwipeMoveTutorial");
				StartCoroutine("SwipeMoveTutorial");
			}
			break;
		case Step.FindFirstShop:
			if (cityScene)
			{
				StopCoroutine("FindShopTutorial");
				StartCoroutine("FindShopTutorial");
			}
			break;
		case Step.ShopTutorialPart1:
			if (cityScene)
			{
				StopCoroutine("FindShopTutorial");
				StartCoroutine("FindShopTutorial");
			}
			if (shopScene)
			{
				StopCoroutine("ShopSwipeTutorial");
				StartCoroutine("ShopSwipeTutorial");
			}
			break;
		case Step.CityBattleRaven:
			if (cityScene)
			{
				StopCoroutine("CityBattleRavenTutorial");
				StartCoroutine("CityBattleRavenTutorial");
			}
			break;
		case Step.CityBattleRavenPart2:
			if (cityScene)
			{
				StopCoroutine("CityBattleRavenTutorialPart2");
				StartCoroutine("CityBattleRavenTutorialPart2");
			}
			break;
		case Step.ShopTutorial2Start:
			if (shopScene)
			{
				StopCoroutine("SecondShopTutorial");
				StartCoroutine("SecondShopTutorial");
			}
			if (cityScene)
			{
				StopCoroutine("SecondShopTutorialCity");
				StartCoroutine("SecondShopTutorialCity");
			}
			break;
		case Step.CityTutorialViewMapStart:
			if (cityScene)
			{
				StopCoroutine("CityTutorialViewMap");
				StartCoroutine("CityTutorialViewMap");
			}
			break;
		case Step.CityTutorialAfterJerkKidConvo:
			if (cityScene)
			{
				StopCoroutine("CityTutorialAfterJerkKidConvo");
				StartCoroutine("CityTutorialAfterJerkKidConvo");
			}
			break;
		case Step.CityTutorialFindBeastBoy:
			if (cityScene)
			{
				StopCoroutine("CityTutorialFindBeastBoy");
				StartCoroutine("CityTutorialFindBeastBoy");
			}
			break;
		}
	}

	private void CompleteStep(Step step)
	{
		SaveUtility.SetInt(step.ToString() + "_Complete", 1, false);
	}

	public void NotifyReachedDeactivatedNode()
	{
		if ((DialogueTree.instance != null && DialogueTree.instance.gameObject.activeSelf) || Player.instance.GetMissionCompletedData(5) != null)
		{
			return;
		}
		CityController.instance.cityCharacter.StopMove(true, true);
		if (Time.time - lastWrongWayPlayed > 1f)
		{
			lastWrongWayPlayed = Time.time;
			StartCoroutine(CityController.instance.PlayDialogue("CONVO_GameStartRobin_WrongWay"));
		}
	}

	public void NotifyReachedNode(PathNode node)
	{
		if (DialogueTree.instance != null && DialogueTree.instance.gameObject.activeSelf)
		{
			return;
		}
		if (SaveUtility.GetInt("GAME_PLAYED_GLINT_TUTORIAL") == 1)
		{
			IgnoreNotifyReachedNode = true;
		}
		else if (!playedGlintTutorial)
		{
			MissionData missionData = Player.instance.GetMissionData(7);
			if (missionData != null && missionData.active && !missionData.completed && enterParkPathNodes.Contains(node))
			{
				StartCoroutine("GlintTutorial");
			}
		}
	}

	[DebuggerHidden]
	private IEnumerator GlintTutorial()
	{
		playedGlintTutorial = true;
		_isActive = true;
		GameUI.instance.pauseButton.SetActive(!_isActive);
		tutorialGlintObject.GetComponent<BoxCollider>().enabled = false;
		CityController.instance.cityCharacter.AllowInput = false;
		CityController.instance.communicator.pauseTime = true;
		CityController.instance.cityCharacter.StopMove(true, true);
		CityController.instance.pinchZoomer.allowPinchZoom = false;
		CityController.instance.pinchZoomer.allowPan = false;
		CityController.instance.pinchZoomer.allowDoubleClickZoomIn = false;
		while (!CityController.instance.cityCharacter.animator.currentClip.name.Contains("idle"))
		{
			yield return new WaitForEndOfFrame();
		}
		GameUI.instance.HideAll();
		GameUI.instance.HideAllLandmarksBut(null);
		GameUI.instance.ShowCinemaBars(1f);
		tutorialGlintMoveToNode.forceStop = true;
		yield return new WaitForSeconds(1f);
		CameraFollow cameraFollow = CityController.instance.cameraHolder.GetComponent<CameraFollow>();
		CameraPinchZoomer pinchZoomer = CityController.instance.cameraHolder.GetComponent<CameraPinchZoomer>();
		CityCharacter cityCharacter = CityController.instance.cityCharacter;
		float previousApproachFactor = cameraFollow.approachFactor;
		cameraFollow.approachFactor = 2f;
		cameraFollow.follow = tutorialGlintObject.transform;
		cityCharacter.MoveToNode(tutorialGlintMoveToNode);
		yield return new WaitForSeconds(2f);
		tutorialGlintObject.GetComponent<BoxCollider>().enabled = true;
		GameObject tapGlintHand = UnityEngine.Object.Instantiate(Resources.Load("Prefabs/GUI/Tutorial/Tutorial_Hands") as GameObject);
		tapGlintHand.transform.parent = tutorialGlintObject.transform;
		tapGlintHand.transform.localPosition = new Vector3(0.01f, 0.3f, 0f);
		tapGlintHand.transform.parent = null;
		tapGlintHand.transform.localEulerAngles = CityController.instance.cityCharacter.transform.localEulerAngles;
		tapGlintHand.transform.localScale = new Vector3(0.004f, 0.004f, 0.004f);
		tapGlintHand.GetComponent<TutorialHand>().TapShopSetup();
		tapGlintHand.SetLayerRecursively(LayerMask.NameToLayer("Default"));
		tutorialPopUp.text.text = Language.Get("TUTORIAL_GLINT_1", "TUTORIALS");
		Vector3 popUpPos = GameUI.instance.guiCamera2.ScreenToWorldPoint(pinchZoomer.thisCamera.WorldToScreenPoint(tapGlintHand.transform.position));
		popUpPos = new Vector3(popUpPos.x + -95f, popUpPos.y + -240f, -1200f);
		tutorialPopUp.transform.position = popUpPos;
		tutorialPopUp.transform.localScale = new Vector3(0.6f, 0.6f, 1f);
		tutorialPopUp.ShowTopRightTail();
		tutorialPopUp.PlayIntro();
		bool stayInLoop = true;
		CityController.instance.preventShowingGUIAfterDialogue = true;
		while (stayInLoop)
		{
			tapGlintHand.transform.localEulerAngles = CityController.instance.cityCharacter.transform.localEulerAngles;
			if (DialogueTree.instance != null && DialogueTree.instance.gameObject.activeInHierarchy)
			{
				stayInLoop = false;
			}
			yield return new WaitForEndOfFrame();
		}
		UnityEngine.Object.Destroy(tapGlintHand);
		tutorialPopUp.PlayOutro();
		CityController.instance.preventShowingGUIAfterDialogue = false;
		GameUI.instance.HideCinemaBars(0.6f);
		yield return new WaitForSeconds(0.6f);
		stayInLoop = true;
		while (stayInLoop)
		{
			if (DialogueTree.instance == null)
			{
				stayInLoop = false;
			}
			else if (DialogueTree.instance != null && !DialogueTree.instance.gameObject.activeInHierarchy)
			{
				stayInLoop = false;
			}
			yield return new WaitForEndOfFrame();
		}
		cameraFollow.approachFactor = previousApproachFactor;
		cameraFollow.follow = CityController.instance.cityCharacter.transform;
		tutorialGlintMoveToNode.forceStop = false;
		yield return new WaitForSeconds(0.1f);
		Player.instance.PinMission(43);
		GameUI.instance.ShowCommunicator();
		GameUI.instance.ShowMySquad();
		Communicator communicator = CityController.instance.communicator;
		while (communicator.MissionScrollerActive())
		{
			yield return new WaitForEndOfFrame();
		}
		yield return new WaitForSeconds(0.02f);
		bool isDayTime = communicator.isDayTime;
		if (isDayTime)
		{
			tutorialPopUp.text.text = Language.Get("TUTORIAL_COMM_5", "TUTORIALS");
			Vector3 position = communicator.leftBtnSprite.transform.position;
			popUpPos = new Vector3(position.x + -120f, position.y + 15f, position.z);
			tutorialPopUp.transform.position = popUpPos;
			tutorialPopUp.transform.localScale = new Vector3(0.6f, 0.6f, 1f);
			tutorialPopUp.ShowBottomRightTail();
			tutorialPopUp.PlayIntro();
			while (!communicator.dayNight.activeSelf)
			{
				yield return new WaitForEndOfFrame();
			}
			tutorialPopUp.PlayOutro();
			communicator.leftBtnSprite.GetComponent<BoxCollider2D>().enabled = false;
			communicator.rightBtnSprite.GetComponent<BoxCollider2D>().enabled = false;
			yield return new WaitForSeconds(0.6f);
			tutorialPopUp.text.text = Language.Get("TUTORIAL_COMM_6", "TUTORIALS");
			Vector3 position2 = communicator.leftBtnSprite.transform.position;
			popUpPos = new Vector3(position2.x + -120f, position2.y + -15f, position2.z);
			tutorialPopUp.transform.position = popUpPos;
			tutorialPopUp.transform.localScale = new Vector3(0.6f, 0.6f, 1f);
			tutorialPopUp.ShowBottomRightTail();
			tutorialPopUp.PlayIntro();
			CityController.instance.communicator.pauseTime = false;
			stayInLoop = true;
			while (stayInLoop)
			{
				if (PortPointer.MouseDown() || PortPointer.MouseUp() || PortKeys.ConfirmDown()) // Port-only: Enter/Space/pad A too (PortKeys.Confirm)
				{
					stayInLoop = false;
				}
				yield return null;
			}
			tutorialPopUp.PlayOutro();
			GameUI.instance.ShowAll();
		}
		else
		{
			GameUI.instance.ShowCinemaBars(0.8f);
			yield return new WaitForSeconds(0.8f);
			for (int i = 0; i < CityController.instance.activeNpcs.Count; i++)
			{
				CityNPC npc = CityController.instance.activeNpcs[i];
				if (npc.character == CharacterName.DogMan)
				{
					yield return StartCoroutine(CityController.instance.ShowNPCDialogueSystem(npc, false));
					break;
				}
			}
			GameUI.instance.HideCinemaBars(0.8f);
		}
		CityController.instance.pinchZoomer.allowPinchZoom = true;
		CityController.instance.pinchZoomer.allowPan = true;
		CityController.instance.pinchZoomer.allowDoubleClickZoomIn = true;
		CityController.instance.cityCharacter.AllowInput = true;
		communicator.leftBtnSprite.GetComponent<BoxCollider2D>().enabled = true;
		communicator.rightBtnSprite.GetComponent<BoxCollider2D>().enabled = true;
		GameUI.instance.ShowAllLandmarks();
		GameUI.instance.ShowAll();
		SaveUtility.SetInt("GAME_PLAYED_GLINT_TUTORIAL", 1, false);
		_isActive = false;
		GameUI.instance.pauseButton.SetActive(!_isActive);
		CityController.instance.communicator.pauseTime = false;
		yield return new WaitForEndOfFrame();
	}

	public void StartCommunicatorTutorial()
	{
		StartCoroutine("CommunicatorTutorial");
	}

	[DebuggerHidden]
	private IEnumerator CommunicatorTutorial()
	{
		bool continueSequence = false;
		Communicator communicator = CityController.instance.communicator;
		_isActive = true;
		GameUI.instance.pauseButton.SetActive(!_isActive);
		while (communicator.PopUpActive)
		{
			yield return new WaitForEndOfFrame();
		}
		while (CityReward.instance.showingRewards)
		{
			yield return new WaitForEndOfFrame();
		}
		GameUI.instance.HideAllButCommunicator();
		GameUI.instance.HideAllLandmarksBut(null);
		CityController.instance.cityCharacter.AllowInput = false;
		continueSequence = false;
		Action HandleCommunicatorEntered = delegate
		{
			continueSequence = true;
		};
		GameUI.instance.CommunicatorEntered += HandleCommunicatorEntered;
		while (!continueSequence)
		{
			yield return null;
		}
		GameUI.instance.CommunicatorEntered -= HandleCommunicatorEntered;
		Vector3 popUpPos = communicator.leftBtnSprite.transform.position;
		communicator.mailBtnCollider.enabled = false;
		communicator.newsFlashBtnCollider.enabled = false;
		communicator.antennaBtnCollider.enabled = false;
		communicator.pauseTime = true;
		if (communicator.missions.activeSelf)
		{
			Vector3 position = communicator.dayNightCycle.position;
			popUpPos = new Vector3(position.x + -70f, position.y + 15f, position.z);
			tutorialPopUp.transform.position = popUpPos;
			tutorialPopUp.transform.localScale = new Vector3(0.6f, 0.6f, 1f);
			tutorialPopUp.text.text = Language.Get("TUTORIAL_COMM_3", "TUTORIALS");
			tutorialPopUp.ShowBottomRightTail();
			tutorialPopUp.PlayIntro();
		}
		else
		{
			tutorialPopUp.text.text = Language.Get("TUTORIAL_COMM_1", "TUTORIALS");
			popUpPos.x += -70f;
			popUpPos.y += 15f;
			tutorialPopUp.transform.position = popUpPos;
			tutorialPopUp.transform.localScale = new Vector3(0.6f, 0.6f, 1f);
			tutorialPopUp.ShowBottomRightTail();
			tutorialPopUp.PlayIntro();
			while (!communicator.missions.activeSelf)
			{
				yield return new WaitForEndOfFrame();
			}
			communicator.leftBtnSprite.GetComponent<BoxCollider2D>().enabled = false;
			communicator.rightBtnSprite.GetComponent<BoxCollider2D>().enabled = false;
			tutorialPopUp.PlayOutro();
			yield return new WaitForSeconds(0.6f);
			tutorialPopUp.text.text = Language.Get("TUTORIAL_COMM_2", "TUTORIALS");
		}
		communicator.leftBtnSprite.GetComponent<BoxCollider2D>().enabled = false;
		communicator.rightBtnSprite.GetComponent<BoxCollider2D>().enabled = false;
		communicator.ActivateMissions();
		Vector3 position2 = communicator.leftBtnSprite.transform.position;
		popUpPos = new Vector3(position2.x + -100f, position2.y + -25f, position2.z);
		tutorialPopUp.transform.position = popUpPos;
		tutorialPopUp.transform.localScale = new Vector3(0.6f, 0.6f, 1f);
		tutorialPopUp.ShowBottomRightTail();
		tutorialPopUp.PlayIntro();
		yield return new WaitForEndOfFrame();
		while (!communicator.missionsPopUpAnimator.IsName("communicator_missionpopup_intro") || !communicator.missionsPopUp.activeSelf)
		{
			yield return new WaitForEndOfFrame();
		}
		communicator.missionsBtnCollider.enabled = false;
		yield return new WaitForSeconds(0.1f);
		tutorialPopUp.text.text = Language.Get("TUTORIAL_COMM_4", "TUTORIALS");
		popUpPos = new Vector3(0f, 0f, -1200f);
		Vector3 position3 = communicator.missionsScroller.transform.position;
		popUpPos.y = 0f;
		popUpPos.x = position3.x + -100f;
		tutorialPopUp.transform.position = popUpPos;
		tutorialPopUp.transform.localScale = new Vector3(0.6f, 0.6f, 1f);
		tutorialPopUp.ShowBottomRightTail();
		tutorialPopUp.PlayIntro();
		while (communicator.MissionScrollerActive())
		{
			yield return new WaitForEndOfFrame();
		}
		tutorialPopUp.PlayOutro();
		GameUI.instance.ShowAllLandmarks();
		GameUI.instance.ShowAll();
		communicator.missionsBtnCollider.enabled = true;
		communicator.mailBtnCollider.enabled = true;
		communicator.newsFlashBtnCollider.enabled = true;
		communicator.antennaBtnCollider.enabled = true;
		communicator.leftBtnSprite.GetComponent<BoxCollider2D>().enabled = true;
		communicator.rightBtnSprite.GetComponent<BoxCollider2D>().enabled = true;
		communicator.pauseTime = false;
		CityController.instance.cityCharacter.AllowInput = true;
		_isActive = false;
		GameUI.instance.pauseButton.SetActive(!_isActive);
		SaveUtility.SetInt("GAME_PLAYED_COMM_TUTORIAL", 1, false);
	}

	[DebuggerHidden]
	private IEnumerator SwipeMoveTutorial()
	{
		yield return new WaitForEndOfFrame();
		CityController.instance.communicator.pauseTime = true;
		GameUI.instance.HideAll();
		GameUI.instance.HideAllLandmarksBut(CityModel.instance.tutorialShopBuilding);
		CityModel.instance.tutorialShopBuilding.GetComponent<Landmark>().icon.hideAtMinScale = false;
		if (SaveUtility.GetInt("GAME_PLAYED_INITIAL_DIALOGUE") == 0)
		{
			yield break;
		}
		foreach (PathNode item in disablePathNodes1)
		{
			item.gameObject.SetActive(false);
		}
		yield return new WaitForSeconds(0.1f);
		tutorialHand.PlaySwipeHandDown();
		tutorialHand.gameObject.AddComponent<DestroyOnTitleScreenActive>();
		yield return new WaitForSeconds(1.5f);
		while (CityController.instance.cityCharacter.animator.currentClip.name.Contains("idle"))
		{
			yield return new WaitForEndOfFrame();
		}
		tutorialHand.HideAllAnimators();
		CompleteStep(Step.FirstSwipe);
		SetTutorial(Step.FindFirstShop);
	}

	[DebuggerHidden]
	private IEnumerator FindShopTutorial()
	{
		yield return new WaitForEndOfFrame();
		CityController.instance.communicator.pauseTime = true;
		GameUI.instance.HideAll();
		yield return new WaitForEndOfFrame();
		GameUI.instance.HideAllLandmarksBut(CityModel.instance.tutorialShopBuilding);
		CityModel.instance.tutorialShopBuilding.GetComponent<Landmark>().icon.hideAtMinScale = false;
		CityModel.instance.tutorialShopBuilding.GetComponent<CityShop>().ForceOpen();
		CityModel.instance.tutorialShopBuilding2.GetComponent<CityShop>().ForceClosed();
		foreach (PathNode item in disablePathNodes1)
		{
			item.gameObject.SetActive(false);
		}
		yield return new WaitForEndOfFrame();
		findShopTapHand = UnityEngine.Object.Instantiate(Resources.Load("Prefabs/GUI/Tutorial/Tutorial_Hands") as GameObject);
		findShopTapHand.name = "FIRST SHOP HAND";
		findShopTapHand.gameObject.AddComponent<DestroyOnTitleScreenActive>();
		findShopTapHand.transform.parent = CityModel.instance.tutorialShopBuilding.transform;
		findShopTapHand.transform.localPosition = new Vector3(0f, 0.09f, 0f);
		findShopTapHand.transform.localScale = new Vector3(0.0003f, 0.0003f, 0.0003f);
		findShopTapHand.transform.parent = null;
		findShopTapHand.transform.localEulerAngles = CityController.instance.cityCharacter.transform.localEulerAngles;
		findShopTapHand.GetComponent<TutorialHand>().TapShopSetup();
		findShopTapHand.SetLayerRecursively(LayerMask.NameToLayer("Default"));
		findShopTapHand.SetActive(true);
	}

	[DebuggerHidden]
	private IEnumerator ShopSwipeTutorial()
	{
		UnityEngine.Object.Destroy(findShopTapHand);
		ShopUI.instance.homeButton.SetActive(false);
		ShopUI.instance.retryButton.SetActive(false);
		yield return StartCoroutine(ShopController.instance.PlayDialogue("CONVO_TUTORIALSHOP_1"));
		currentStep = Step.ShopTutorialPart2;
		tutorialHand.PlaySwipeHandFigureShop();
		tutorialHand.transform.position = Vector3.zero;
		tutorialHand.transform.localScale = new Vector3(-1f, 1f, 1f);
		bool playedFirstSwipeFX = false;
		bool stayInLoop = true;
		while (stayInLoop)
		{
			if (ShopController.instance.CurrentRack == 1 && !playedFirstSwipeFX)
			{
				playedFirstSwipeFX = true;
				GFAudioManager.instance.PlayClipFromResources("Audio/VO/sfx_vo_robin_store_tutorial1_kpr", GFAudioManager.VOICEOVER_GROUP, string.Empty, 1f, 0f, false, false);
			}
			if (ShopController.instance.CurrentRack == 2 && !PortPointer.MouseHeld())
			{
				stayInLoop = false;
			}
			yield return new WaitForEndOfFrame();
		}
		tutorialHand.HideAllAnimators();
		currentStep = Step.ShopTutorialPart3;
		yield return StartCoroutine(ShopController.instance.PlayDialogue("CONVO_TUTORIALSHOP_2"));
		currentStep = Step.ShopTutorialPart4;
		tutorialHand.PlaySwipeHandFigureShop();
		tutorialHand.transform.position = new Vector3(45f, -20f, 0f);
		tutorialHand.transform.localScale = new Vector3(1f, 1f, 1f);
		tutorialPopUpShop.text.text = Language.Get("FIND_A_ROBIN_FIGURE", "TUTORIALS");
		tutorialPopUpShop.transform.parent = ShopUI.instance.AnchorUpperCenter;
		tutorialPopUpShop.transform.localPosition = new Vector3(0f, -100f, 10f);
		tutorialPopUpShop.transform.localScale = new Vector3(0.7f, 0.7f, 1f);
		stayInLoop = true;
		int lastDirection = 1;
		while (stayInLoop)
		{
			if (lastDirection == -1 && tutorialHand.swipeHandAnimator.NormalizedTime() > 0.98f)
			{
				lastDirection = 1;
				tutorialHand.PlaySwipeHandFigureShop();
				tutorialHand.transform.position = new Vector3(45f, -20f, 0f);
				tutorialHand.transform.localScale = new Vector3(lastDirection, 1f, 1f);
			}
			else if (tutorialHand.swipeHandAnimator.NormalizedTime() > 0.98f)
			{
				lastDirection = -1;
				tutorialHand.PlaySwipeHandFigureShop();
				tutorialHand.transform.position = new Vector3(-45f, 75f, 0f);
				tutorialHand.transform.localScale = new Vector3(lastDirection, 1f, 1f);
			}
			if (currentStep != Step.ShopTutorialPart4)
			{
				stayInLoop = false;
			}
			yield return new WaitForEndOfFrame();
		}
		tutorialHand.HideAllAnimators();
		stayInLoop = true;
		while (stayInLoop)
		{
			if (currentStep != Step.ShopTutorialPart5)
			{
				stayInLoop = false;
			}
			yield return new WaitForEndOfFrame();
		}
		tutorialPopUpShop.PlayOutro();
		ShopUI.instance.ShowCinemaBars(1f);
		Vector3 previousPosition = ShopCart.instance.camera.gameObject.transform.localPosition;
		ShopCart.instance.camera.gameObject.transform.DOLocalMove(new Vector3(ShopCart.instance.camera.gameObject.transform.localPosition.x, ShopCart.instance.camera.gameObject.transform.localPosition.y, -10f), 1f, false);
		ShopCart.instance.gameObject.transform.DOMove(new Vector3(0f, ShopCart.instance.gameObject.transform.position.y, ShopCart.instance.gameObject.transform.position.z), 0.5f, false);
		yield return new WaitForSeconds(1f);
		tutorialHand.transform.position = new Vector3(51f, 95f, 0f);
		tutorialHand.transform.localScale = new Vector3(-1f, 1f, 1f);
		tutorialHand.PlayTapHand();
		while (currentStep == Step.ShopTutorialPart6)
		{
			yield return new WaitForEndOfFrame();
		}
		tutorialHand.HideAllAnimators();
		ShopUI.instance.HideCinemaBars(1f);
		ShopCart.instance.camera.gameObject.transform.DOLocalMove(previousPosition, 1f, false);
		while (currentStep == Step.ShopTutorialPart7)
		{
			yield return new WaitForEndOfFrame();
		}
		yield return StartCoroutine(ShopController.instance.PlayDialogue("CONVO_TUTORIALSHOP_3"));
		CompleteStep(Step.ShopTutorialPart1);
		CompleteStep(Step.ShopTutorialPart2);
		CompleteStep(Step.ShopTutorialPart3);
		CompleteStep(Step.ShopTutorialPart4);
		CompleteStep(Step.ShopTutorialPart5);
		CompleteStep(Step.ShopTutorialPart6);
		CompleteStep(Step.ShopTutorialPart7);
		CompleteStep(Step.ShopTutorialPart8);
		LoadingScreenCover.LoadScene(GameManager.instance.gameSettings.citySceneName, true, null);
	}

	[DebuggerHidden]
	private IEnumerator CityBattleRavenTutorial()
	{
		if (findShopTapHand != null)
		{
			findShopTapHand.SetActive(false);
		}
		if (tutorialRavenBattle1 == null)
		{
			yield break;
		}
		GameUI.instance.HideAll();
		GameUI.instance.HideAllLandmarksBut(null);
		CityController.instance.communicator.pauseTime = true;
		foreach (PathNode item in disablePathNodes1)
		{
			item.gameObject.SetActive(false);
		}
		CityModel.instance.tutorialShopBuilding.GetComponent<CityShop>().ForceClosed();
		CityModel.instance.tutorialShopBuilding2.GetComponent<CityShop>().ForceClosed();
		NPCDefinition npcDef = GameManager.instance.npcDatabase.GetNPCDefByType(CharacterName.Raven);
		for (int i = 0; i < npcDef.spawnSetups.Count; i++)
		{
			NPCSpawnPointSetup setup = npcDef.spawnSetups[i];
			if (!setup.name.Equals("First Battle"))
			{
				continue;
			}
			SpawnPointNPCSetup spawnPointNPCSetup = new SpawnPointNPCSetup();
			spawnPointNPCSetup.npc = npcDef;
			spawnPointNPCSetup.position = tutorialRavenBattle1.transform.position;
			spawnPointNPCSetup.spawnPointNPC = tutorialRavenBattle1.GetComponent<SpawnPoint>().npcs[0];
			spawnPointNPCSetup.npcSpawnPointSetup = setup;
			if (Player.instance.HasDefeatedNPC(npcDef.guid))
			{
				CompleteStep(Step.CityBattleRaven);
				SetTutorial(Step.CityBattleRavenPart2);
			}
			else if (tutorialRavenNPC1 == null)
			{
				tutorialRavenNPC1 = new GameObject(npcDef.name);
				tutorialRavenNPC1.transform.position = tutorialRavenBattle1.transform.position;
				tutorialRavenNPC1.transform.parent = cityNpcHolder;
				CityNPC cityNPC = tutorialRavenNPC1.AddComponent<CityNPC>();
				cityNPC.character = npcDef.characterType;
				cityNPC.npcData.Add(setup.npcData);
				cityNPC.flipCharacter = tutorialRavenBattle1.GetComponent<SpawnPoint>().flipCharacter;
				yield return new WaitForEndOfFrame();
				yield return new WaitForEndOfFrame();
				cityNPC.GetLandmark().icon.hideAtMinScale = false;
				Player.instance.SetTrigger("runBattleTutorials");
			}
		}
		yield return new WaitForEndOfFrame();
	}

	[DebuggerHidden]
	private IEnumerator CityBattleRavenTutorialPart2()
	{
		CityController.instance.communicator.pauseTime = false;
		GameUI.instance.HideAllButCommunicator();
		GameUI.instance.HideAllLandmarksBut(CityModel.instance.tutorialShopBuilding2);
		foreach (PathNode item in disablePathNodes1)
		{
			item.gameObject.SetActive(false);
		}
		CityModel.instance.tutorialShopBuilding.GetComponent<CityShop>().ForceClosed();
		CityModel.instance.tutorialShopBuilding2.GetComponent<Landmark>().icon.hideAtMinScale = false;
		NPCDefinition npcDef = GameManager.instance.npcDatabase.GetNPCDefByType(CharacterName.Raven);
		for (int i = 0; i < npcDef.spawnSetups.Count; i++)
		{
			NPCSpawnPointSetup setup = npcDef.spawnSetups[i];
			if (setup.name.Equals("After First Battle") && tutorialRavenNPC == null)
			{
				tutorialRavenNPC = new GameObject(npcDef.name);
				tutorialRavenNPC.transform.position = tutorialRavenBattle1.transform.position;
				tutorialRavenNPC.transform.parent = cityNpcHolder;
				CityNPC cityNPC = tutorialRavenNPC.AddComponent<CityNPC>();
				cityNPC.character = npcDef.characterType;
				cityNPC.npcData.Add(setup.npcData);
				cityNPC.flipCharacter = tutorialRavenBattle1.GetComponent<SpawnPoint>().flipCharacter;
			}
		}
		yield return StartCoroutine(CityController.instance.PlayDialogue("CONVO_TUTORIALRAVEN_2"));
		CompleteStep(Step.CityBattleRavenPart2);
		GameUI.instance.ShowAll();
		yield return new WaitForEndOfFrame();
		SetTutorial(Step.ShopTutorial2Start);
	}

	[DebuggerHidden]
	private IEnumerator SecondShopTutorialCity()
	{
		_isActive = true;
		GameUI.instance.pauseButton.SetActive(!_isActive);
		yield return new WaitForEndOfFrame();
		GameUI.instance.HideAllButCommunicator();
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();
		CityModel.instance.tutorialShopBuilding.GetComponent<CityShop>().ForceClosed();
		GameUI.instance.HideAllLandmarksBut(CityModel.instance.tutorialShopBuilding2);
		CityModel.instance.tutorialShopBuilding2.GetComponent<Landmark>().icon.hideAtMinScale = false;
		CityModel.instance.tutorialShopBuilding2.GetComponent<CityShop>().ForceOpen();
		foreach (PathNode item in disablePathNodes1)
		{
			item.gameObject.SetActive(false);
		}
		NPCDefinition npcDef = GameManager.instance.npcDatabase.GetNPCDefByType(CharacterName.Raven);
		for (int i = 0; i < npcDef.spawnSetups.Count; i++)
		{
			NPCSpawnPointSetup setup = npcDef.spawnSetups[i];
			if (setup.name.Equals("After First Battle") && tutorialRavenNPC == null)
			{
				tutorialRavenNPC = new GameObject(npcDef.name);
				tutorialRavenNPC.transform.position = tutorialRavenBattle1.transform.position;
				tutorialRavenNPC.transform.parent = cityNpcHolder;
				CityNPC cityNPC = tutorialRavenNPC.AddComponent<CityNPC>();
				cityNPC.character = npcDef.characterType;
				cityNPC.flipCharacter = tutorialRavenBattle1.GetComponent<SpawnPoint>().flipCharacter;
				cityNPC.npcData.Add(setup.npcData);
			}
		}
		if (SaveUtility.GetInt("GAME_PLAYED_FIRSTMAP_TUTORIAL") == 1)
		{
			GameUI.instance.ShowOnlyMapButton();
			_isActive = false;
			GameUI.instance.pauseButton.SetActive(!_isActive);
			CityController.instance.cityCharacter.GetComponent<Landmark>().icon.transform.parent.gameObject.SetActive(true);
			yield break;
		}
		while (DialogueTree.instance != null && DialogueTree.instance.gameObject.activeInHierarchy)
		{
			yield return new WaitForEndOfFrame();
		}
		MissionCompletedData missionCompletedData = Player.instance.GetMissionCompletedData(5);
		if (missionCompletedData != null)
		{
			yield break;
		}
		CityController.instance.cityCharacter.AllowInput = false;
		CityController.instance.communicator.pauseTime = true;
		GameUI.instance.ShowOnlyMapButton();
		while (CityController.instance.communicator.MissionScrollerActive())
		{
			yield return new WaitForEndOfFrame();
		}
		tutorialHand.transform.position = new Vector3(CityController.instance.magnifyingGlassObj.transform.position.x, CityController.instance.magnifyingGlassObj.transform.position.y, -100f);
		tutorialHand.transform.localEulerAngles = new Vector3(0f, 0f, 180f);
		tutorialHand.PlayArrowBounce();
		tutorialPopUp.text.text = Language.Get("CITY_TUTORIAL_1", "TUTORIALS");
		tutorialPopUp.transform.position = new Vector3(tutorialHand.transform.position.x + -120f, tutorialHand.transform.position.y + -330f, -20f);
		tutorialPopUp.transform.localScale = new Vector3(0.8f, 0.8f, 1f);
		tutorialPopUp.ShowTopRightTail();
		tutorialPopUp.PlayIntro();
		GameUI.instance.DisableAllLandmarks();
		CityController.instance.LandmarkWayPointDown(null);
		while (!CityController.instance.pinchZoomer.isZoomedOut)
		{
			yield return new WaitForEndOfFrame();
		}
		GameUI.instance.HideCommunicator();
		GameUI.instance.HideMySquad();
		CityController.instance.magnifyingGlassObj.GetComponent<BoxCollider2D>().enabled = false;
		CityController.instance.pinchZoomer.allowPinchZoom = false;
		CityController.instance.pinchZoomer.allowPan = false;
		CityController.instance.pinchZoomer.allowDoubleClickZoomIn = false;
		GameUI.instance.DisableAllLandmarkCollidersExcept(null);
		CityController.instance.PreventManualWayPoint(true);
		tutorialPopUp.PlayOutro();
		CityController.instance.cameraHolder.transform.DOMove(CityModel.instance.tutorialShopBuilding2.transform.position, 0.6f, false);
		yield return new WaitForSeconds(0.6f);
		tutorialPopUp.text.text = Language.Get("TUTORIAL_FIRSTMAP_1", "TUTORIALS");
		tutorialPopUp.transform.position = new Vector3(GUICamera.instance.transform.position.x, 10f, -20f);
		tutorialPopUp.transform.localScale = new Vector3(0.8f, 0.8f, 1f);
		tutorialPopUp.ShowBottomLeftTail();
		tutorialPopUp.PlayIntro();
		tutorialHand.transform.position = new Vector3(GUICamera.instance.transform.position.x, 0f, -30f);
		tutorialHand.transform.localEulerAngles = new Vector3(0f, 0f, 180f);
		tutorialHand.PlayArrowBounce();
		yield return new WaitForSeconds(0.8f);
		bool stayInLoop = true;
		while (stayInLoop)
		{
			if (PortPointer.MouseDown() || PortPointer.MouseUp() || PortKeys.ConfirmDown()) // Port-only: Enter/Space/pad A too (PortKeys.Confirm)
			{
				stayInLoop = false;
			}
			yield return null;
		}
		tutorialPopUp.PlayOutro();
		tutorialHand.HideAllAnimators();
		Landmark shopLandMark = CityModel.instance.tutorialShopBuilding2.GetComponent<Landmark>();
		GameUI.instance.DisableAllLandmarkCollidersExcept(shopLandMark.icon);
		yield return new WaitForSeconds(0.1f);
		tutorialPopUp.text.text = Language.Get("TUTORIAL_FIRSTMAP_2", "TUTORIALS");
		tutorialPopUp.transform.position = new Vector3(GUICamera.instance.transform.position.x + -120f, -240f, -20f);
		tutorialPopUp.transform.localScale = new Vector3(0.8f, 0.8f, 1f);
		tutorialPopUp.ShowTopRightTail();
		tutorialPopUp.PlayIntro();
		tutorialHand.transform.position = new Vector3(GUICamera.instance.transform.position.x, 75f, -30f);
		tutorialHand.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
		tutorialHand.PlayTapHand();
		yield return new WaitForSeconds(0.8f);
		stayInLoop = true;
		while (stayInLoop)
		{
			if (shopLandMark.icon.animator.IsName("Landmarkicon_select"))
			{
				stayInLoop = false;
			}
			yield return null;
		}
		tutorialPopUp.PlayOutro();
		tutorialHand.HideAllAnimators();
		GameUI.instance.DisableAllLandmarkCollidersExcept(null);
		yield return new WaitForEndOfFrame();
		CityController.instance.PreventManualWayPoint(true);
		shopLandMark.icon.boxCollider.enabled = false;
		yield return new WaitForSeconds(0.6f);
		shopLandMark.icon.boxCollider.enabled = false;
		tutorialHand.transform.position = new Vector3(CityController.instance.magnifyingGlassObj.transform.position.x, CityController.instance.magnifyingGlassObj.transform.position.y, -100f);
		tutorialHand.transform.localEulerAngles = new Vector3(0f, 0f, 180f);
		tutorialHand.PlayArrowBounce();
		tutorialPopUp.text.text = Language.Get("TUTORIAL_FIRSTMAP_3", "TUTORIALS");
		tutorialPopUp.transform.position = new Vector3(tutorialHand.transform.position.x + -120f, tutorialHand.transform.position.y + -330f, -20f);
		tutorialPopUp.transform.localScale = new Vector3(0.8f, 0.8f, 1f);
		tutorialPopUp.ShowTopRightTail();
		tutorialPopUp.PlayIntro();
		CityController.instance.magnifyingGlassObj.GetComponent<BoxCollider2D>().enabled = true;
		while (CityController.instance.pinchZoomer.isZoomedOut)
		{
			yield return new WaitForEndOfFrame();
		}
		GameUI.instance.HideAllLandmarksBut(CityModel.instance.tutorialShopBuilding2);
		tutorialPopUp.PlayOutro();
		tutorialHand.HideAllAnimators();
		yield return new WaitForSeconds(0.6f);
		GameUI.instance.ShowCommunicator();
		GameUI.instance.ShowMySquad();
		while (CityController.instance.communicator.MissionScrollerActive())
		{
			yield return new WaitForEndOfFrame();
		}
		tutorialPopUp.text.text = Language.Get("TUTORIAL_FIRSTMAP_4", "TUTORIALS");
		tutorialPopUp.transform.position = new Vector3(shopLandMark.icon.transform.position.x + -120f, shopLandMark.icon.transform.position.y + 10f, -20f);
		tutorialPopUp.transform.localScale = new Vector3(0.8f, 0.8f, 1f);
		tutorialPopUp.ShowBottomRightTail();
		tutorialPopUp.PlayIntro();
		yield return new WaitForSeconds(0.6f);
		CityController.instance.pinchZoomer.allowPinchZoom = true;
		CityController.instance.pinchZoomer.allowPan = true;
		CityController.instance.pinchZoomer.allowDoubleClickZoomIn = true;
		CityController.instance.cityCharacter.GetComponent<Landmark>().icon.transform.parent.gameObject.SetActive(true);
		stayInLoop = true;
		while (stayInLoop)
		{
			if (PortPointer.MouseDown() || PortPointer.MouseUp() || PortKeys.ConfirmDown()) // Port-only: Enter/Space/pad A too (PortKeys.Confirm)
			{
				stayInLoop = false;
			}
			yield return null;
		}
		tutorialPopUp.PlayOutro();
		CityController.instance.communicator.pauseTime = false;
		CityController.instance.PreventManualWayPoint(false);
		shopLandMark.icon.boxCollider.enabled = true;
		CityModel.instance.tutorialShopBuilding.GetComponent<CityShop>().ForceClosed();
		CityModel.instance.tutorialShopBuilding2.GetComponent<CityShop>().ForceOpen();
		CityController.instance.cityCharacter.AllowInput = true;
		_isActive = false;
		GameUI.instance.pauseButton.SetActive(!_isActive);
		SaveUtility.SetInt("GAME_PLAYED_FIRSTMAP_TUTORIAL", 1, false);
	}

	[DebuggerHidden]
	private IEnumerator SecondShopTutorial()
	{
		ShopUI.instance.homeButton.SetActive(false);
		ShopUI.instance.retryButton.SetActive(false);
		yield return new WaitForSeconds(0.5f);
		yield return StartCoroutine(ShopController.instance.PlayDialogue("CONVO_TUTORIALSHOPRETURN_1"));
		Player.instance.SetTrigger("runBattleTutorials");
		currentStep = Step.ShopTutorial2ChooseNextFigure;
		tutorialPopUp.text.text = Language.Get("CHOOSE_NEXT_FIG", "TUTORIALS");
		tutorialPopUp.transform.parent = ShopUI.instance.AnchorUpperCenter;
		tutorialPopUp.transform.localPosition = new Vector3(0f, -215f, 10f);
		tutorialPopUp.transform.localScale = new Vector3(0.8f, 0.8f, 1f);
		while (currentStep == Step.ShopTutorial2ChooseNextFigure)
		{
			yield return new WaitForEndOfFrame();
		}
		tutorialPopUp.PlayOutro();
		ShopUI.instance.HideBuyButton();
		ShopUI.instance.HideCheckOutButton();
		yield return new WaitForSeconds(0.3f);
		ShopUI.instance.HideBuyButton();
		yield return new WaitForSeconds(0.5f);
		tutorialHand.transform.position = new Vector3(51f, -80f, -20f);
		tutorialHand.transform.localScale = new Vector3(-1f, 1f, 1f);
		tutorialHand.PlaySwipeHandFigureShop();
		tutorialPopUpShop.transform.parent = ShopUI.instance.AnchorUpperCenter;
		tutorialPopUpShop.transform.localPosition = new Vector3(0f, -100f, 10f);
		tutorialPopUpShop.transform.localScale = new Vector3(0.7f, 0.7f, 1f);
		tutorialPopUpShop.text.text = Language.Get("COMPARE_FIGS", "TUTORIALS");
		tutorialPopUpShop.PlayIntro();
		bool stayInLoop = true;
		while (stayInLoop)
		{
			if (ShopController.instance.currentFigureObject != null && ShopController.instance.currentFigureObject.transform.parent.localEulerAngles.y > 170f && ShopController.instance.currentFigureObject.transform.parent.localEulerAngles.y < 190f)
			{
				stayInLoop = false;
			}
			yield return new WaitForEndOfFrame();
		}
		currentStep = Step.ShopTutorial2SwipeToFront;
		tutorialHand.HideAllAnimators();
		yield return new WaitForSeconds(1f);
		tutorialHand.PlaySwipeHandFigureShop();
		stayInLoop = true;
		while (stayInLoop)
		{
			if (ShopController.instance.currentFigureObject != null && ShopController.instance.currentFigureObject.transform.parent.localEulerAngles.y > -10f && ShopController.instance.currentFigureObject.transform.parent.localEulerAngles.y < 10f)
			{
				stayInLoop = false;
			}
			yield return new WaitForEndOfFrame();
		}
		currentStep = Step.ShopTutorial2PlaceInCart;
		tutorialHand.HideAllAnimators();
		ShopUI.instance.DisplayBuyButton();
		stayInLoop = true;
		while (stayInLoop)
		{
			if (ShopController.instance.currentFigureObject != null && ShopController.instance.currentFigureObject.GetComponent<ShopToyBox>().inCart)
			{
				stayInLoop = false;
			}
			yield return new WaitForEndOfFrame();
		}
		currentStep = Step.ShopTutorial2CheckOut;
		tutorialHand.HideAllAnimators();
		tutorialPopUpShop.PlayOutro();
		yield return new WaitForSeconds(0.2f);
		ShopUI.instance.DisplayCheckOutButton();
		tutorialHand.transform.position = new Vector3(ShopUI.instance.checkoutButton.transform.position.x, ShopUI.instance.checkoutButton.transform.position.y + 84f, -20f);
		while (currentStep == Step.ShopTutorial2CheckOut)
		{
			if (!ShopController.instance.viewingFigure && (ShopController.instance.TotalInCart() != 0 || (ShopController.instance.currentFigureObject != null && ShopController.instance.currentFigureObject.GetComponent<ShopToyBox>().inCart)))
			{
				tutorialHand.PlayTapHand();
			}
			else
			{
				tutorialHand.HideAllAnimators();
			}
			yield return new WaitForEndOfFrame();
		}
		tutorialHand.HideAllAnimators();
		CompleteStep(Step.ShopTutorial2Start);
		CompleteStep(Step.ShopTutorial2ChooseNextFigure);
		CompleteStep(Step.ShopTutorial2SwipeToFront);
		CompleteStep(Step.ShopTutorial2SwipeToBack);
		CompleteStep(Step.ShopTutorial2PlaceInCart);
		CompleteStep(Step.ShopTutorial2CheckOut);
		CompleteStep(Step.ShopTutorial2Finished);
		stayInLoop = true;
		bool hasShownReceipt = false;
		ShopUI.instance.receiptContinueButton.GetComponent<BoxCollider>().enabled = false;
		ShopUI.instance.receiptTowerButton.GetComponent<BoxCollider>().enabled = false;
		tk2dBaseSprite[] continueBtnSprites = ShopUI.instance.receiptContinueButton.transform.GetComponentsInChildren<tk2dBaseSprite>();
		tk2dBaseSprite[] towerSprites = ShopUI.instance.receiptTowerButton.transform.GetComponentsInChildren<tk2dBaseSprite>();
		tk2dBaseSprite[] array = continueBtnSprites;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].color = new Color(0.6f, 0.6f, 0.6f, 1f);
		}
		tk2dBaseSprite[] array2 = towerSprites;
		for (int j = 0; j < array2.Length; j++)
		{
			array2[j].color = new Color(0.6f, 0.6f, 0.6f, 1f);
		}
		while (stayInLoop)
		{
			if (ShopUI.instance.receiptGroup.activeSelf && !hasShownReceipt)
			{
				hasShownReceipt = true;
				Vector3 position = ShopUI.instance.homeButton.transform.position;
				tutorialHand.transform.position = new Vector3(position.x + 10f, position.y + -50f, -105f);
				tutorialHand.transform.localEulerAngles = new Vector3(0f, 0f, 180f);
				tutorialHand.PlayArrowBounce();
			}
			else if (hasShownReceipt)
			{
				tutorialHand.gameObject.SetActive(ShopUI.instance.receiptGroup.activeSelf);
			}
			yield return new WaitForEndOfFrame();
		}
	}

	[DebuggerHidden]
	private IEnumerator CityTutorialViewMap()
	{
		yield return new WaitForEndOfFrame();
		CityModel.instance.tutorialShopBuilding.GetComponent<CityShop>().ForceClosed();
		CityModel.instance.tutorialShopBuilding2.GetComponent<CityShop>().ForceClosed();
		while (DialogueTree.instance != null && DialogueTree.instance.gameObject.activeInHierarchy)
		{
			yield return new WaitForEndOfFrame();
		}
		GameUI.instance.titanTowerButton.GetComponent<BoxCollider2D>().enabled = false;
		CityController.instance.magnifyingGlassObj.GetComponent<BoxCollider2D>().enabled = false;
		MissionCompletedData missionCompletedData = Player.instance.GetMissionCompletedData(5);
		if (missionCompletedData == null)
		{
			CityNPC cityNPC = null;
			for (int i = 0; i < CityController.instance.activeNpcs.Count; i++)
			{
				CityNPC cityNPC2 = CityController.instance.activeNpcs[i];
				if (cityNPC2.character == CharacterName.Kid1)
				{
					cityNPC = cityNPC2;
				}
			}
			if (cityNPC != null && cityNPC.activeNPCData != null && cityNPC.activeNPCData.initialConversation != null && cityNPC.activeNPCData.initialConversation.name.Equals("CONVO_JerkKid_part1"))
			{
				CityController.instance.HandleShowDialogue(cityNPC.activeNPCData.initialConversation, false, cityNPC, false, 0f);
			}
			yield break;
		}
		_isActive = true;
		GameUI.instance.pauseButton.SetActive(!_isActive);
		CityController.instance.cityCharacter.AllowInput = false;
		CityController.instance.communicator.pauseTime = true;
		CityController.instance.PreventManualWayPoint(true);
		CityModel.instance.tutorialShopBuilding2.GetComponent<CityShop>().ForceOpen();
		GameUI.instance.titanTowerButton.GetComponent<BoxCollider2D>().enabled = false;
		tk2dBaseSprite[] towerSprites = GameUI.instance.titanTowerButton.transform.GetComponentsInChildren<tk2dBaseSprite>();
		tk2dBaseSprite[] array = towerSprites;
		for (int j = 0; j < array.Length; j++)
		{
			array[j].color = new Color(0.6f, 0.6f, 0.6f, 1f);
		}
		yield return new WaitForSeconds(1f);
		while (CityController.instance.communicator.MissionScrollerActive())
		{
			yield return new WaitForEndOfFrame();
		}
		GameUI.instance.HideCommunicator();
		GameUI.instance.HideMySquad();
		tutorialHand.transform.position = new Vector3(CityController.instance.magnifyingGlassObj.transform.position.x, CityController.instance.magnifyingGlassObj.transform.position.y, -100f);
		tutorialHand.transform.localEulerAngles = new Vector3(0f, 0f, 180f);
		tutorialHand.PlayArrowBounce();
		tutorialPopUp.text.text = Language.Get("CITY_TUTORIAL_1", "TUTORIALS");
		tutorialPopUp.transform.position = new Vector3(tutorialHand.transform.position.x + -120f, tutorialHand.transform.position.y + -330f, -20f);
		tutorialPopUp.transform.localScale = new Vector3(0.8f, 0.8f, 1f);
		tutorialPopUp.ShowTopRightTail();
		tutorialPopUp.PlayIntro();
		CityController.instance.magnifyingGlassObj.GetComponent<BoxCollider2D>().enabled = true;
		while (!CityController.instance.pinchZoomer.isZoomedOut)
		{
			yield return new WaitForEndOfFrame();
		}
		GameUI.instance.DisableAllLandmarkCollidersExcept(null);
		CityController.instance.magnifyingGlassObj.GetComponent<BoxCollider2D>().enabled = false;
		CityController.instance.pinchZoomer.allowPinchZoom = false;
		CityController.instance.pinchZoomer.allowPan = false;
		CityController.instance.pinchZoomer.allowDoubleClickZoomIn = false;
		CityModel.instance.tutorialShopBuilding.GetComponent<CityShop>().ForceOpen();
		tutorialPopUp.PlayOutro();
		CityController.instance.cameraHolder.transform.DOMove(CityModel.instance.tutorialTournamentBuilding.transform.position, 0.6f, false);
		yield return new WaitForSeconds(0.6f);
		tutorialPopUp.text.text = Language.Get("CITY_TUTORIAL_2", "TUTORIALS");
		tutorialPopUp.transform.position = new Vector3(GUICamera.instance.transform.position.x, 10f, -20f);
		tutorialPopUp.transform.localScale = new Vector3(0.8f, 0.8f, 1f);
		tutorialPopUp.ShowBottomLeftTail();
		tutorialPopUp.PlayIntro();
		tutorialHand.transform.position = new Vector3(GUICamera.instance.transform.position.x, 0f, -30f);
		tutorialHand.transform.localEulerAngles = new Vector3(0f, 0f, 180f);
		tutorialHand.PlayArrowBounce();
		yield return new WaitForSeconds(0.8f);
		bool stayInLoop = true;
		while (stayInLoop)
		{
			if (PortPointer.MouseDown() || PortPointer.MouseUp() || PortKeys.ConfirmDown()) // Port-only: Enter/Space/pad A too (PortKeys.Confirm)
			{
				stayInLoop = false;
			}
			yield return null;
		}
		tutorialPopUp.PlayOutro();
		tutorialHand.HideAllAnimators();
		CityController.instance.cameraHolder.transform.DOMove(CityModel.instance.tutorialShopBuilding.transform.position, 0.6f, false);
		yield return new WaitForSeconds(0.6f);
		tutorialPopUp.text.text = Language.Get("CITY_TUTORIAL_3", "TUTORIALS");
		tutorialPopUp.transform.position = new Vector3(GUICamera.instance.transform.position.x, 0f, -20f);
		tutorialPopUp.transform.localScale = new Vector3(0.8f, 0.8f, 1f);
		tutorialPopUp.ShowBottomLeftTail();
		tutorialPopUp.PlayIntro();
		yield return new WaitForSeconds(0.8f);
		stayInLoop = true;
		while (stayInLoop)
		{
			if (PortPointer.MouseDown() || PortPointer.MouseUp() || PortKeys.ConfirmDown()) // Port-only: Enter/Space/pad A too (PortKeys.Confirm)
			{
				stayInLoop = false;
			}
			yield return null;
		}
		tutorialHand.HideAllAnimators();
		tutorialPopUp.PlayOutro();
		if (tutorialMissionNPC != null)
		{
			CityController.instance.cameraHolder.transform.DOMove(tutorialMissionNPC.transform.position, 0.6f, false);
		}
		yield return new WaitForSeconds(0.6f);
		tutorialPopUp.text.text = Language.Get("CITY_TUTORIAL_4", "TUTORIALS");
		tutorialPopUp.transform.position = new Vector3(GUICamera.instance.transform.position.x, 0f, -20f);
		tutorialPopUp.transform.localScale = new Vector3(0.8f, 0.8f, 1f);
		tutorialPopUp.ShowBottomLeftTail();
		tutorialPopUp.PlayIntro();
		yield return new WaitForSeconds(0.8f);
		stayInLoop = true;
		while (stayInLoop)
		{
			if (PortPointer.MouseDown() || PortPointer.MouseUp() || PortKeys.ConfirmDown()) // Port-only: Enter/Space/pad A too (PortKeys.Confirm)
			{
				stayInLoop = false;
			}
			yield return null;
		}
		tutorialPopUp.PlayOutro();
		tutorialHand.HideAllAnimators();
		CityController.instance.PreventManualWayPoint(false);
		GameUI.instance.EnableAllLandmarkColliders();
		GameUI.instance.titanTowerButton.GetComponent<BoxCollider2D>().enabled = true;
		tk2dBaseSprite[] array2 = towerSprites;
		for (int k = 0; k < array2.Length; k++)
		{
			array2[k].color = new Color(1f, 1f, 1f, 1f);
		}
		CityController.instance.pinchZoomer.allowPinchZoom = true;
		CityController.instance.pinchZoomer.allowPan = true;
		CityController.instance.pinchZoomer.allowDoubleClickZoomIn = true;
		CityController.instance.magnifyingGlassObj.GetComponent<BoxCollider2D>().enabled = true;
		CityController.instance.magnifyingGlassObj.GetComponent<tk2dUIItem>().SimulateClick();
		CityController.instance.communicator.pauseTime = false;
		CompleteStep(Step.CityTutorialViewMapStart);
		CityModel.instance.tutorialShopBuilding2.GetComponent<CityShop>().ForceOpen();
		CityController.instance.cityCharacter.AllowInput = true;
		SetTutorial(Step.CityTutorialAfterJerkKidConvo);
		_isActive = false;
		GameUI.instance.pauseButton.SetActive(!_isActive);
	}

	[DebuggerHidden]
	private IEnumerator CityTutorialAfterJerkKidConvo()
	{
		yield return new WaitForEndOfFrame();
		yield return StartCoroutine(CityController.instance.PlayDialogue("CONVO_JERKKID_ROBINTALKAFTER"));
		GameUI.instance.ShowCommunicator();
		GameUI.instance.ShowMySquad();
		CompleteStep(Step.CityTutorialAfterJerkKidConvo);
		SetTutorial(Step.CityTutorialFindBeastBoy);
	}

	[DebuggerHidden]
	private IEnumerator CityTutorialFindBeastBoy()
	{
		yield return new WaitForEndOfFrame();
		MissionData missionData = Player.instance.GetMissionData(6);
		if (missionData != null)
		{
			if (missionData.active && !missionData.completed)
			{
				GameObject tapBeastBoyHand = UnityEngine.Object.Instantiate(Resources.Load("Prefabs/GUI/Tutorial/Tutorial_Hands") as GameObject);
				tapBeastBoyHand.transform.parent = tutorialBeastBoy.transform;
				tapBeastBoyHand.transform.localPosition = new Vector3(0.01f, 0.6f, 0f);
				tapBeastBoyHand.transform.localEulerAngles = CityController.instance.cityCharacter.transform.localEulerAngles;
				tapBeastBoyHand.transform.localScale = new Vector3(0.004f, 0.004f, 0.004f);
				tapBeastBoyHand.GetComponent<TutorialHand>().TapShopSetup();
				tapBeastBoyHand.SetLayerRecursively(LayerMask.NameToLayer("Default"));
				tapBeastBoyHand.AddComponent<DestroyOnTitleScreenActive>();
				tapBeastBoyHand.transform.parent = null;
				bool stayInLoop = true;
				while (stayInLoop)
				{
					if (tapBeastBoyHand != null)
					{
						tapBeastBoyHand.transform.localEulerAngles = CityController.instance.cityCharacter.transform.localEulerAngles;
						if (DialogueTree.instance != null && DialogueTree.instance.gameObject.activeInHierarchy)
						{
							tapBeastBoyHand.SetActive(false);
							if (DialogueTree.instance.conversation != null && DialogueTree.instance.conversation.name.Equals("CONVO_BEASTBOY_PETSTORE"))
							{
								stayInLoop = false;
							}
						}
						else
						{
							tapBeastBoyHand.SetActive(SaveUtility.GetInt("CONVO_PetStoreSign_part1") != 0);
						}
					}
					yield return new WaitForEndOfFrame();
				}
				UnityEngine.Object.Destroy(tapBeastBoyHand);
			}
			CompleteStep(Step.CityTutorialFindBeastBoy);
		}
		else if (Player.instance.GetMissionCompletedData(6) != null)
		{
			CompleteStep(Step.CityTutorialFindBeastBoy);
		}
	}

	public bool CheckToyBoxTouched(string characterName)
	{
		if (characterName.Equals("Robin") && currentStep == Step.ShopTutorialPart6)
		{
			currentStep = Step.ShopTutorialPart7;
			return true;
		}
		if (currentStep == Step.ShopTutorial2ChooseNextFigure)
		{
			currentStep = Step.ShopTutorial2SwipeToBack;
		}
		return false;
	}

	public bool CheckRevealButtonNext()
	{
		if (currentStep == Step.ShopTutorialPart7)
		{
			currentStep = Step.ShopTutorialPart8;
			return true;
		}
		return false;
	}

	public void CheckToyBoxTossed(string characterName)
	{
		if (currentStep == Step.ShopTutorialPart5)
		{
			if (characterName.Equals("Raven"))
			{
				hasTossedRaven = true;
			}
			if (characterName.Equals("Starfire") && hasTossedRaven)
			{
				currentStep = Step.ShopTutorialPart6;
			}
		}
		else if (currentStep == Step.ShopTutorialPart4)
		{
			currentStep = Step.ShopTutorialPart5;
		}
	}

	public bool PreventToyBoxTossed(string characterName)
	{
		if (currentStep == Step.ShopTutorialPart5 && (characterName.Equals("Robin") || (characterName.Equals("Starfire") && !hasTossedRaven)))
		{
			return true;
		}
		return false;
	}

	public void NotifyHideToyBox(CharacterDefinition charDef)
	{
		if (currentStep == Step.ShopTutorialPart5)
		{
			if (charDef.characterName.Equals("Starfire"))
			{
				currentStep = Step.ShopTutorialPart6;
			}
			if (charDef.characterName.Equals("Raven"))
			{
				hasTossedRaven = true;
			}
		}
	}

	public bool PreventShopToyBoxInitialTouch()
	{
		return currentStep == Step.ShopTutorialPart1 || currentStep == Step.ShopTutorialPart2 || currentStep == Step.ShopTutorial2Start;
	}

	public bool PreventShopToyBoxTouchOn(string characterName)
	{
		if (currentStep == Step.ShopTutorialPart5)
		{
			if (characterName.Equals("Robin"))
			{
				return true;
			}
		}
		else if (currentStep == Step.ShopTutorialPart6)
		{
			return !characterName.Equals("Robin");
		}
		return false;
	}

	public bool PreventShopToyBoxTouch()
	{
		return currentStep == Step.ShopTutorialPart1 || currentStep == Step.ShopTutorialPart2 || currentStep == Step.ShopTutorialPart3 || currentStep == Step.ShopTutorialPart4 || currentStep == Step.ShopTutorialPart8 || currentStep == Step.ShopTutorial2Start;
	}

	public bool PreventShopToyBoxMovement()
	{
		return currentStep == Step.ShopTutorialPart1 || currentStep == Step.ShopTutorialPart2 || currentStep == Step.ShopTutorialPart3 || currentStep == Step.ShopTutorialPart6 || currentStep == Step.ShopTutorialPart8 || currentStep == Step.ShopTutorial2Start;
	}

	public bool PreventShopToyBoxToss()
	{
		return currentStep == Step.ShopTutorialPart1 || currentStep == Step.ShopTutorialPart2 || currentStep == Step.ShopTutorialPart3 || currentStep == Step.ShopTutorialPart6 || currentStep == Step.ShopTutorialPart7 || currentStep == Step.ShopTutorialPart8 || currentStep == Step.ShopTutorial2Start || currentStep == Step.ShopTutorial2ChooseNextFigure || currentStep == Step.ShopTutorial2PlaceInCart || currentStep == Step.ShopTutorial2CheckOut;
	}

	public bool PreventShopShelfMovement()
	{
		return currentStep == Step.ShopTutorialPart1 || currentStep == Step.ShopTutorialPart3 || currentStep == Step.ShopTutorialPart6 || currentStep == Step.ShopTutorialPart8 || currentStep == Step.ShopTutorial2Start || currentStep == Step.ShopTutorial2ChooseNextFigure || currentStep == Step.ShopTutorial2SwipeToFront || currentStep == Step.ShopTutorial2SwipeToBack || currentStep == Step.ShopTutorial2PlaceInCart || currentStep == Step.ShopTutorial2CheckOut || currentStep == Step.ShopTutorial2Finished;
	}

	public bool PreventShopToyBoxMoveBackToHanger()
	{
		return currentStep == Step.ShopTutorial2SwipeToFront || currentStep == Step.ShopTutorial2SwipeToBack;
	}

	public bool PreventShopToyBoxMoveToCart()
	{
		return currentStep == Step.ShopTutorialPart5 || currentStep == Step.ShopTutorial2SwipeToFront || currentStep == Step.ShopTutorial2SwipeToBack;
	}

	public bool preventBuyButtonDisplay()
	{
		return currentStep == Step.ShopTutorialPart5 || currentStep == Step.ShopTutorial2ChooseNextFigure || currentStep == Step.ShopTutorial2SwipeToFront || currentStep == Step.ShopTutorial2SwipeToBack;
	}

	public void CheckOutButtonPressed()
	{
		if (currentStep == Step.ShopTutorial2CheckOut)
		{
			currentStep = Step.ShopTutorial2Finished;
		}
	}

	public bool CheckShouldShowMissionIndicators()
	{
		return Player.instance.GetMissionCompletedData(5) != null;
	}

	public bool CheckShouldAllowCoinSpawn()
	{
		return Player.instance.GetMissionCompletedData(5) != null;
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Equals))
		{
			StartCoroutine(SkipToPetTourny());
		}
	}

	public void SkipAllTutorials()
	{
		string[] names = Enum.GetNames(typeof(Step));
		for (int i = 1; i < names.Length; i++)
		{
			SaveUtility.SetInt(names[i] + "_Complete", 1, false);
		}
		SaveUtility.Save();
	}

	[DebuggerHidden]
	private IEnumerator SkipToPetTourny()
	{
		UnityEngine.Debug.Log("*** SKIPPING TUTORIALS ***");
		StopAllCoroutines();
		tutorialHand.HideAllAnimators();
		GameUI.instance.ShowAll();
		if (findShopTapHand != null)
		{
			findShopTapHand.SetActive(false);
		}
		Player.instance.AddDialogueMission(4);
		Player.instance.CompleteMission(4, false);
		CityReward.instance.ShowRewardForMission(4);
		Player.instance.AddDialogueMission(5);
		Player.instance.CompleteMission(5, false);
		CityReward.instance.ShowRewardForMission(5);
		Player.instance.Save();
		foreach (PathNode item in disablePathNodes1)
		{
			item.gameObject.SetActive(true);
		}
		DialogueTree.instance.gameObject.SetActive(false);
		foreach (Step value in Enum.GetValues(typeof(Step)))
		{
			CompleteStep(value);
		}
		SetTutorial(Step.CityTutorialAfterJerkKidConvo);
		yield return new WaitForSeconds(15f);
		Player.instance.AddDialogueMission(7);
		Player.instance.CompleteMission(7, false);
		CityReward.instance.ShowRewardForMission(7);
		Player.instance.Save();
	}
}
