using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Translated from decompiled/CityController*.c.
public class CityController : MonoBehaviour
{
	public static bool usePrevPosition;

	public static Vector3 prevPosition;

	public static int prevCameraAngleIndex;

	public static bool fromInitScene;

	public static bool fromChallengeScene;

	private Action<CityDistrictType> OnDistrictChanged__BackingField;

	private Action<LandmarkIcon, bool, bool> OnLandmarkWayPointClicked__BackingField;

	private Action OnExitCityScene__BackingField;

	private Action FinishedDialogue__BackingField;

	public Transform cameraHolder;

	public List<Vector3> cameraAngles;

	public int initialAngleIndex;

	public AudioSource cityTheme;

	public AudioSource cityTheme2;

	public CityCharacter cityCharacter;

	public SwipeManager swipeManager;

	public List<tk2dUIItem> shopUIItems;

	public PauseScreen pauseScreen;

	public PauseButton pauseButton;

	public CameraPinchZoomer pinchZoomer;

	public MySquad mySquad;

	public Camera guiCamera2;

	public Transform dialogueSystemParent;

	public Communicator communicator;

	public ViewDeobstructor viewDeobstructer;

	public TextMeshPro newFiguresAmount;

	public WalletGUI walletGUI;

	public WalletGUI dialogueWalletGUI;

	public GameObject magnifyingGlassObj;

	public GameObject titanTowerBtnObj;

	public GameObject titanTowerTeleporterObj;

	public GameObject titanTowerTeleporterReturnObj;

	public CityDialogBox flashSaleDialogBox;

	public CityDialogBox hotelDialogBox;

	public PathNode titanTowerPathNode;

	public PathNode cityStartPathNode;

	public GameObject wayPoint;

	public LandmarkIcon wayPointIcon;

	public HoodedHoodEncounters hoodedHoodEncounters;

	public GameObject looseChangeWarning;

	public GameObject titanTowerObj;

	public CloudsHelper cloudsHelper;

	public SpawnGroupMaster spawnGroupMaster;

	public DistrictBounds[] allDistrictBounds;

	public List<CityShop> cityShops = new List<CityShop>();

	public List<CityNPC> activeNpcs = new List<CityNPC>();

	public List<GameObject> tournamentBuildings = new List<GameObject>();

	public List<LandmarkIcon> landmarkIcons = new List<LandmarkIcon>();

	public List<Conversation> conversationsToCheck = new List<Conversation>();

	public List<QuestItem> hotDogs = new List<QuestItem>();

	[HideInInspector]
	public int curCameraAngleIndex;

	private GameObject _jailArea;

	public Transform jailOutsideStartPosition;

	public Transform jailInsideStartPosition;

	public Transform cityBeachDockPosition;

	private float targetCityThemeVolume;

	[HideInInspector]
	public bool exitingCityScene;

	private static bool hasCheckedPatches;

	private static int checkPatchesCount;

	private bool landmarkPressed;

	private float lastDistrictCheck;

	private AudioClip previousPlayed;

	private bool isTraveling;

	[HideInInspector]
	public GameObject hoodedHoodCity;

	private AudioClip hoodedHoodAudioClip;

	[HideInInspector]
	public bool preventShowingGUIAfterDialogue;

	private string afterBattleConvoName;

	private bool startingBattle;

	private bool touchStartedOnButton;

	private bool preventManualWayPoint;

	private bool allowWayPointMovement;

	private Coroutine tapRoutine;

	public bool showDebugButtonsAtStart;

	public List<GameObject> debugButtons;

	private Coroutine noLooseChangeCoroutine;

	private Dictionary<AudioSource, AudioClip> cityVOSources;

	private ZoomType _zoomType;

	private CityDistrictType _currentDistrict;

	private List<PathNode> _allNodes;

	private static CityController _instance;

	public CityController()
	{
		cityShops = new List<CityShop>();
		activeNpcs = new List<CityNPC>();
		tournamentBuildings = new List<GameObject>();
		landmarkIcons = new List<LandmarkIcon>();
		conversationsToCheck = new List<Conversation>();
		hotDogs = new List<QuestItem>();
		targetCityThemeVolume = 1f;
		allowWayPointMovement = true;
		afterBattleConvoName = string.Empty;
	}

	public GameObject jailArea
	{
		get
		{
			if (_jailArea == null)
			{
				_jailArea = UnityEngine.Object.Instantiate(Resources.Load("Prefabs/City/JailArea") as GameObject);
				_jailArea.transform.localPosition = new Vector3(17.9f, 0f, 44.5f);
				_jailArea.transform.localScale = Vector3.one;
				_jailArea.transform.localEulerAngles = Vector3.zero;
			}
			return _jailArea;
		}
	}

	public ZoomType zoomType
	{
		get
		{
			return _zoomType;
		}
		set
		{
			_zoomType = value;
		}
	}

	public CityDistrictType currentDistrict
	{
		get
		{
			return _currentDistrict;
		}
	}

	public DistrictBounds currentDistrictBounds
	{
		get
		{
			for (int i = 0; i < allDistrictBounds.Length; i++)
			{
				if (allDistrictBounds[i].district == _currentDistrict)
				{
					return allDistrictBounds[i];
				}
			}
			return allDistrictBounds[0];
		}
	}

	public List<PathNode> allNodes
	{
		get
		{
			if (_allNodes == null)
			{
				_allNodes = new List<PathNode>(UnityEngine.Object.FindObjectsOfType<PathNode>());
			}
			return _allNodes;
		}
	}

	public static CityController instance
	{
		get
		{
			return _instance;
		}
	}

	public event Action<CityDistrictType> OnDistrictChanged
	{
		add
		{
			OnDistrictChanged__BackingField = (Action<CityDistrictType>)Delegate.Combine(OnDistrictChanged__BackingField, value);
		}
		remove
		{
			OnDistrictChanged__BackingField = (Action<CityDistrictType>)Delegate.Remove(OnDistrictChanged__BackingField, value);
		}
	}

	public event Action<LandmarkIcon, bool, bool> OnLandmarkWayPointClicked
	{
		add
		{
			OnLandmarkWayPointClicked__BackingField = (Action<LandmarkIcon, bool, bool>)Delegate.Combine(OnLandmarkWayPointClicked__BackingField, value);
		}
		remove
		{
			OnLandmarkWayPointClicked__BackingField = (Action<LandmarkIcon, bool, bool>)Delegate.Remove(OnLandmarkWayPointClicked__BackingField, value);
		}
	}

	public event Action OnExitCityScene
	{
		add
		{
			OnExitCityScene__BackingField = (Action)Delegate.Combine(OnExitCityScene__BackingField, value);
		}
		remove
		{
			OnExitCityScene__BackingField = (Action)Delegate.Remove(OnExitCityScene__BackingField, value);
		}
	}

	public event Action FinishedDialogue
	{
		add
		{
			FinishedDialogue__BackingField = (Action)Delegate.Combine(FinishedDialogue__BackingField, value);
		}
		remove
		{
			FinishedDialogue__BackingField = (Action)Delegate.Remove(FinishedDialogue__BackingField, value);
		}
	}

	private void Awake()
	{
		_instance = this;
		PortDisplaySettings.ApplyFps(); // port: the player's FPS choice (Display screen) instead of a fixed 60
		Physics.IgnoreLayerCollision(LayerMask.NameToLayer("Default"), LayerMask.NameToLayer("Default"), false);
		PauseManager.instance.isEnabled = true;
		PauseManager.instance.Resume();
		cityTheme.Stop();
		cityTheme2.Stop();
		cityTheme2.gameObject.SetActive(false);
		if (!string.IsNullOrEmpty(SaveUtility.GetString("PlayerPosition")))
		{
			cityCharacter.transform.position = Vector3FromString(SaveUtility.GetString("PlayerPosition"));
			cameraHolder.position = cityCharacter.transform.position;
			if (cityCharacter.transform.position.z > 23f)
			{
				jailArea.SetActive(true);
			}
		}
		curCameraAngleIndex = Mathf.Clamp(initialAngleIndex, 0, cameraAngles.Count - 1);
		UpdateCameraAngle(true);
		if (mySquad != null)
		{
			mySquad.Init(Player.instance, true, false);
			mySquad.HideNow();
		}
		ShowDebugButtons(showDebugButtonsAtStart);
		TournamentController.initDefinition = null;
		if (!portTournamentStarted && System.Environment.GetEnvironmentVariable("PORT_TOURNAMENT") != null) { portTournamentStarted = true; StartCoroutine(PortStartTournament()); } // PORTDEBUG-TEMP
		if (!portTowerStarted && System.Environment.GetEnvironmentVariable("PORT_TOWER") != null) { portTowerStarted = true; LoadingScreenCover.LoadScene("TitanTower", true, null); } // PORTDEBUG-TEMP: env PORT_TOWER=1 enters the Titans Tower once per run
		if (!portChallengeStarted && System.Environment.GetEnvironmentVariable("PORT_CHALLENGE") != null) { portChallengeStarted = true; StartCoroutine(PortStartChallenge()); } // PORTDEBUG-TEMP (J2)
		portCityLoads++; // PORTDEBUG-TEMP
		if (System.Environment.GetEnvironmentVariable("PORT_REVEAL") != null) { StartCoroutine(PortReveal()); } // PORTDEBUG-TEMP
		if (System.Environment.GetEnvironmentVariable("PORT_NIGHTCARD") != null) { StartCoroutine(PortNightCard()); } // PORTDEBUG-TEMP
		if ((portCityLoads > 1 || System.Environment.GetEnvironmentVariable("PORT_TOURNAMENT") == null) && System.Environment.GetEnvironmentVariable("PORT_PLAY_CONVO") != null && !portConvoPlayed) { portConvoPlayed = true; StartCoroutine(PortPlayConvo()); } // PORTDEBUG-TEMP
	}

	private IEnumerator PortNightCard() // PORTDEBUG-TEMP: env PORT_NIGHTCARD=1 shows the night card once the title is gone
	{
		while (TitleScreenController.instance.titleScreenActive) yield return null;
		yield return new WaitForSeconds(3f);
		DayNightCard.instance.animator.speed = 0.25f; // PORTDEBUG-TEMP: slow card so the test screenshots catch it
		if (System.Environment.GetEnvironmentVariable("PORT_NIGHTCARD") == "day") DayNightCard.instance.ShowDayCard(); else DayNightCard.instance.ShowNightCard(); // PORTDEBUG-TEMP: PORT_NIGHTCARD=day shows the day card
	}

	// PORTDEBUG-TEMP: env PORT_REVEAL=<character uid> shows the new-figure reveal for it 6 s after the city loads.
	private IEnumerator PortReveal() // PORTDEBUG-TEMP
	{
		while (TitleScreenController.instance.titleScreenActive || !CityReward.instance.gameObject.activeInHierarchy) yield return null;
		yield return new WaitForSeconds(3f);
		CharacterRewardData r = new CharacterRewardData();
		r.characterUID = int.Parse(System.Environment.GetEnvironmentVariable("PORT_REVEAL"));
		r.characterLvl = 1;
		CityReward.instance.ShowFigureReward(new List<CharacterRewardData> { r });
	}

	// PORTDEBUG-TEMP: env PORT_PLAY_CONVO=<conversation> plays it on the city load after the PORT_TOURNAMENT one (if any), with
	// the jail area loaded, to test story events such as CONVO_HOOD_AFTERJAIL (jail wall explosion + final tournament unlock).
	private static bool portConvoPlayed; // PORTDEBUG-TEMP
	private static int portCityLoads; // PORTDEBUG-TEMP
	private IEnumerator PortPlayConvo() // PORTDEBUG-TEMP
	{
		jailArea.SetActive(true);
		yield return new WaitForSeconds(8f);
		UnityEngine.Debug.Log("[PortConvo] " + System.Environment.GetEnvironmentVariable("PORT_PLAY_CONVO"));
		yield return PlayDialogue(System.Environment.GetEnvironmentVariable("PORT_PLAY_CONVO"));
	}

	// PORTDEBUG-TEMP (J2): env PORT_CHALLENGE=<ChallengeModeType|any>[,hard] starts a JLA challenge battle the way
	// ChallengeController.StartEasyMode/StartHardMode do (randomized enemies, PreBattle roulette), once per run.
	private static bool portChallengeStarted; // PORTDEBUG-TEMP
	private IEnumerator PortStartChallenge() // PORTDEBUG-TEMP
	{
		yield return new WaitForSeconds(4f);
		string[] args = System.Environment.GetEnvironmentVariable("PORT_CHALLENGE").Split(',');
		UnityEngine.Debug.Log("[PortChallenge] save justice=" + SaveUtility.GetInt("PLAYER_JUSTICE_POINTS") + " wins=" + SaveUtility.GetInt("GAME_CHALLENGE_CONSECUTIVE_WINS") + " coins=" + Player.instance.currency + " inProgress=" + SaveUtility.GetInt("GAME_CHALLENGE_IN_PROGRESS"));
		if (args[0] == "none") yield break;
		bool hard = args.Length > 1 && args[1] == "hard";
		SaveUtility.SetInt("GAME_CHALLENGE_IN_PROGRESS", 1, true);
		PreBattleController.battleDefinition = hard ? ChallengeModeBattleRandomizor.GetBattleDefinitionForHardMode() : ChallengeModeBattleRandomizor.GetBattleDefinitionForEasyMode();
		ChallengeModeManager.challengeModeDirty = true;
		ChallengeModeManager.challengeModeHard = hard;
		ChallengeModeManager.isChallengeModeActive = true;
		ChallengeModeManager.useTestMode = args[0] != "any";
		if (ChallengeModeManager.useTestMode)
		{
			ChallengeModeManager.testMode = (ChallengeModeType)System.Enum.Parse(typeof(ChallengeModeType), args[0]);
		}
		UnityEngine.Debug.Log("[PortChallenge] start " + args[0] + " hard=" + hard + " enemies=" + PreBattleController.battleDefinition.enemyTeam.Count);
		LoadingScreenCover.LoadScene("PreBattle", false, null);
	}

	// PORTDEBUG-TEMP: env PORT_TOURNAMENT=<asset name in Data/Tournaments> enters that tournament (non-debug path) once per run.
	private static bool portTournamentStarted; // PORTDEBUG-TEMP
	private static bool portTowerStarted; // PORTDEBUG-TEMP

	private IEnumerator PortStartTournament() // PORTDEBUG-TEMP
	{
		yield return new WaitForSeconds(4f);
		TournamentController.initDefinition = Resources.Load<TournamentDefinition>("Data/Tournaments/" + System.Environment.GetEnvironmentVariable("PORT_TOURNAMENT"));
		UnityEngine.Debug.Log("[PortTourny] start " + TournamentController.initDefinition);
		// PORTDEBUG-TEMP: env PORT_COMPLETE_MISSIONS=36,... marks story missions completed (as winning that tournament with the
		// mission active would), so the next city load sees e.g. mission 36 done (FinalTournament.Awake loads the ship).
		if (System.Environment.GetEnvironmentVariable("PORT_COMPLETE_MISSIONS") != null)
		{
			foreach (string m in System.Environment.GetEnvironmentVariable("PORT_COMPLETE_MISSIONS").Split(','))
			{
				if (Player.instance.GetMissionCompletedData(int.Parse(m)) == null)
				{
					MissionCompletedData done = new MissionCompletedData();
					done.uid = int.Parse(m);
					done.dayCompleted = Player.instance.currentDay;
					Player.instance.completedMissions.Add(done);
				}
			}
		}
		if (System.Environment.GetEnvironmentVariable("PORT_TOURNAMENT") == "JailTournament") SaveUtility.SetString("PlayerPosition", jailInsideStartPosition.position.ToString(), false); // PORTDEBUG-TEMP: come back inside the jail, as a real run does
		LoadingScreenCover.LoadScene("Tournament", true, null);
	}

	public static Vector3 Vector3FromString(string s)
	{
		string[] parts = s.Substring(1, s.Length - 2).Split(new string[1] { "," }, StringSplitOptions.None);
		return new Vector3(float.Parse(parts[0]), float.Parse(parts[1]), float.Parse(parts[2]));
	}

	private void OnEnable()
	{
		PauseManager.instance.Paused += HandlePaused;
		pinchZoomer.ZoomedIn += HandleZoomedIn;
		pinchZoomer.SingleTap += HandleSingleTap;
	}

	private void OnDisable()
	{
		PauseManager.instance.Paused -= HandlePaused;
		pinchZoomer.ZoomedIn -= HandleZoomedIn;
		pinchZoomer.SingleTap -= HandleSingleTap;
		_zoomType = ZoomType.Normal;
	}

	private void OnDestroy()
	{
		if (CityButtonEventHelper.instance != null)
		{
			CityButtonEventHelper.instance.tk2dUIItemOnDown -= Handletk2dUIItemOnDown;
			CityButtonEventHelper.instance.tk2dUIItemOnRelease -= Handletk2dUIItemOnRelease;
		}
		communicator.StartDayTime -= HandleTimeChange;
		communicator.StartNightTime -= HandleTimeChange;
		OnLandmarkWayPointClicked__BackingField = null;
		OnExitCityScene__BackingField = null;
		OnDistrictChanged__BackingField = null;
		if (CityModel.instance != null)
		{
			CityModel.instance.gameObject.SetActive(false);
		}
		_instance = null;
	}

	[DebuggerHidden]
	private IEnumerator Start()
	{
		while (!LoadingScreenCover.allowInit)
		{
			yield return null;
		}
		Input.multiTouchEnabled = true;
		CityModel.instance.gameObject.SetActive(true);
		yield return new WaitForEndOfFrame();
		communicator.StartDayTime += HandleTimeChange;
		communicator.StartNightTime += HandleTimeChange;
		CityButtonEventHelper.instance.tk2dUIItemOnDown += Handletk2dUIItemOnDown;
		CityButtonEventHelper.instance.tk2dUIItemOnRelease += Handletk2dUIItemOnRelease;
		checkPatchesCount++;
		if (checkPatchesCount > 3)
		{
			checkPatchesCount = 0;
			hasCheckedPatches = false;
		}
		if (!hasCheckedPatches)
		{
			hasCheckedPatches = true;
			bool saveNeeded = false;
			Func<int, string, bool> completeTournamentMission = delegate(int missionUID, string tournamentPath)
			{
				if (Player.instance.GetMissionCompletedData(missionUID) != null)
				{
					return false;
				}
				TournamentDefinition tournament = Resources.Load(tournamentPath) as TournamentDefinition;
				if (tournament == null || Player.instance.GetTournamentCompletedData(tournament) == null)
				{
					return false;
				}
				MissionCompletedData completedTournament = new MissionCompletedData();
				completedTournament.uid = missionUID;
				completedTournament.dayCompleted = Player.instance.currentDay;
				Player.instance.completedMissions.Add(completedTournament);
				return true;
			};
			Func<int, bool> addMissionIfNew = delegate(int missionUID)
			{
				if (Player.instance.GetMissionData(missionUID) == null && Player.instance.GetMissionCompletedData(missionUID) == null)
				{
					Player.instance.AddMission(missionUID);
					return true;
				}
				return false;
			};
			Action<int> acquireCharacterIfNew = delegate(int characterUID)
			{
				if (!Player.instance.HasAcquiredCharacter(characterUID))
				{
					CharacterDefinition definition = GameManager.instance.characterDatabase.GetCharacter(characterUID);
					if (definition != null)
					{
						Player.instance.AddCharacter(definition);
						Player.instance.AcquireCharacter(definition.uid);
					}
				}
			};
			for (int i = 0; i < conversationsToCheck.Count; i++)
			{
				conversationsToCheck[i].name.Equals("CONVO_DogGuyCollar");
				int missionUID = conversationsToCheck[i].missionUID;
				int completesMissionUID = conversationsToCheck[i].completesMissionUID;
				if (Player.instance.GetMissionCompletedData(completesMissionUID) != null && Player.instance.GetMissionData(missionUID) == null && Player.instance.GetMissionCompletedData(missionUID) == null)
				{
					Player.instance.AddMission(missionUID);
					saveNeeded = true;
				}
				if ((Player.instance.GetMissionData(missionUID) != null || Player.instance.GetMissionCompletedData(missionUID) != null) && Player.instance.GetMissionCompletedData(completesMissionUID) == null)
				{
					Player.instance.CollectMission(completesMissionUID, false);
					saveNeeded = true;
				}
			}
			if (Player.instance.GetMissionData(19) != null && Player.instance.GetMissionCompletedData(19) != null)
			{
				Player.instance.CollectMission(19, false);
				saveNeeded = true;
			}
			bool patchedHotDogsBefore = true;
			if (fromInitScene)
			{
				fromInitScene = false;
				MissionData mission34 = Player.instance.GetMissionData(34);
				if (mission34 != null && Player.instance.GetMissionData(34).active && !Player.instance.GetMissionData(34).collected && Player.instance.GetMissionCompletedData(33) == null)
				{
					MissionCompletedData completed = new MissionCompletedData();
					completed.uid = 33;
					completed.dayCompleted = Player.instance.currentDay;
					Player.instance.completedMissions.Add(completed);
					saveNeeded = true;
				}
				if (!completeTournamentMission(8, "Data/Tournaments/PetShopTournament") && !completeTournamentMission(13, "Data/Tournaments/BackAlleyTournament") && !completeTournamentMission(18, "Data/Tournaments/BeachTournament") && !completeTournamentMission(20, "Data/Tournaments/UpTownTournament") && !completeTournamentMission(36, "Data/Tournaments/JailTournament"))
				{
					completeTournamentMission(37, "Data/Tournaments/FinalTournament");
				}
				if (Player.instance.GetMissionCompletedData(8) != null)
				{
					SaveUtility.SetInt("ROBIN_IS_DOGBIN", 0, false);
					saveNeeded |= addMissionIfNew(9);
				}
				if (Player.instance.GetMissionCompletedData(13) != null)
				{
					saveNeeded |= addMissionIfNew(14);
				}
				if (Player.instance.GetMissionCompletedData(18) != null)
				{
					saveNeeded |= addMissionIfNew(19);
				}
				if (Player.instance.GetMissionCompletedData(20) != null)
				{
					saveNeeded |= addMissionIfNew(32);
				}
				if (Player.instance.GetMissionCompletedData(36) != null)
				{
					saveNeeded |= addMissionIfNew(37);
				}
				for (int j = 0; j < Player.instance.completedMissions.Count; j++)
				{
					int uid = Player.instance.completedMissions[j].uid;
					if (uid >= 80)
					{
						continue;
					}
					Mission mission = GameManager.instance.communicatorDatabase.GetMission(uid);
					if (mission.completionConvo != null && SaveUtility.GetInt("GAME_PLAYED_" + mission.completionConvo.name) == 0)
					{
						saveNeeded = true;
						SaveUtility.SetInt("GAME_PLAYED_" + mission.completionConvo.name, 1, false);
					}
				}
				int justiceLevel = SaveUtility.GetInt("PLAYER_JUSTICE_LEVEL");
				if (justiceLevel > 4)
				{
					acquireCharacterIfNew(85);
					if (justiceLevel > 19)
					{
						acquireCharacterIfNew(86);
						if (justiceLevel > 49)
						{
							acquireCharacterIfNew(87);
						}
					}
				}
				if (SaveUtility.GetInt("GAME_PATCHED_HOTDOGS") == 0)
				{
					patchedHotDogsBefore = false;
					SaveUtility.SetInt("GAME_PATCHED_HOTDOGS", 1, false);
					MissionData hotDogMission = Player.instance.GetMissionData(77);
					if (hotDogMission != null && hotDogMission.active && !hotDogMission.completed && !hotDogMission.collected)
					{
						List<QuestItem> collectedHotDogs = new List<QuestItem>();
						int notCollected = 0;
						for (int k = 0; k < hotDogs.Count; k++)
						{
							QuestItem hotDog = hotDogs[k];
							if (Player.instance.HasCollectedGlintGUID(hotDog.guid))
							{
								if (!collectedHotDogs.Contains(hotDog))
								{
									collectedHotDogs.Add(hotDog);
								}
							}
							else
							{
								notCollected++;
							}
						}
						int remaining = GameManager.instance.communicatorDatabase.GetMission(77).amountNeeded - hotDogMission.currentAmount;
						if (notCollected < remaining)
						{
							int cleared = 0;
							for (int l = 0; l < collectedHotDogs.Count; l++)
							{
								if (cleared < remaining - notCollected)
								{
									Player.instance.ClearCollectedGlintGUID(collectedHotDogs[l].guid);
									cleared++;
								}
							}
						}
					}
				}
			}
			if (!patchedHotDogsBefore || saveNeeded)
			{
				Player.instance.Save();
			}
		}
		UpdateCurrentDistrict();
		if (TitleScreenController.instance == null || !TitleScreenController.instance.titleScreenActive)
		{
			PlayMusic(GetThemeForCurrentDistrict(), false);
		}
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();
		wayPointIcon = wayPoint.GetComponent<Landmark>().icon;
		wayPointIcon.IsManualWayPoint = true;
		wayPointIcon.gameObject.SetActive(false);
		if (fromChallengeScene)
		{
			fromChallengeScene = false;
			CommunicatorManager.instance.UpdateMissionWithTargetMessage("VISITED_JLRO", 1);
		}
	}

	public void HandleUnloadSpriteCollection(tk2dSpriteCollectionData spriteCollectionData)
	{
		StartCoroutine(UnloadSpriteCollectionRoutine(spriteCollectionData));
	}

	[DebuggerHidden]
	private IEnumerator UnloadSpriteCollectionRoutine(tk2dSpriteCollectionData spriteCollectionData)
	{
		spriteCollectionData.UnloadTextures();
		spriteCollectionData.ResetPlatformData();
		yield return new WaitForEndOfFrame();
		yield return Resources.UnloadUnusedAssets();
	}

	private void HandleTimeChange()
	{
		if (TitleScreenController.instance != null && TitleScreenController.instance.titleScreenActive)
		{
			return;
		}
		AudioClip theme = GetThemeForCurrentDistrict();
		if (previousPlayed != theme && theme != null)
		{
			StopCoroutine("FadeToNewAudioClip");
			StartCoroutine("FadeToNewAudioClip", theme);
			previousPlayed = theme;
		}
	}

	public void LandmarkWayPointDown(LandmarkIcon icon)
	{
		if (icon == null || !icon.IsManualWayPoint)
		{
			landmarkPressed = true;
		}
	}

	public void LandmarkWayPointReleased(LandmarkIcon icon)
	{
		landmarkPressed = false;
	}

	public void LandmarkWayPointClicked(LandmarkIcon icon, bool unselectSelected = true, bool manualWayPointClick = false)
	{
		if (OnLandmarkWayPointClicked__BackingField != null && icon != null)
		{
			OnLandmarkWayPointClicked__BackingField(icon, unselectSelected, manualWayPointClick);
		}
		if (icon != null && icon.landmark != null)
		{
			cameraHolder.transform.DOMove(icon.landmark.position, 0.6f, false);
		}
	}

	private void Update()
	{
		if (Time.time - lastDistrictCheck > 0.03f)
		{
			lastDistrictCheck = Time.time;
			UpdateCurrentDistrict();
			if (DialogueTree.instance == null || (DialogueTree.instance != null && !DialogueTree.instance.gameObject.activeInHierarchy))
			{
				dialogueWalletGUI.gameObject.SetActive(false);
			}
		}
	}

	public void UpdateCurrentDistrict()
	{
		if (allDistrictBounds == null)
		{
			return;
		}
		for (int i = 0; i < allDistrictBounds.Length; i++)
		{
			DistrictBounds districtBounds = allDistrictBounds[i];
			if (districtBounds.district == CityDistrictType.None || districtBounds.district == _currentDistrict || !districtBounds.bounds.Contains(cityCharacter.transform.position))
			{
				continue;
			}
			_currentDistrict = districtBounds.district;
			if (OnDistrictChanged__BackingField != null)
			{
				OnDistrictChanged__BackingField(_currentDistrict);
			}
			if (_currentDistrict == CityDistrictType.Prison)
			{
				pinchZoomer.panMinX = 13f;
				pinchZoomer.panMinZ = 32f;
				pinchZoomer.panMaxZ = 45f;
			}
			else
			{
				pinchZoomer.panMinX = -13f;
				pinchZoomer.panMinZ = -28f;
				pinchZoomer.panMaxZ = 16f;
			}
		}
	}

	private void OnDrawGizmosSelected()
	{
		if (allDistrictBounds == null)
		{
			return;
		}
		for (int i = 0; i < allDistrictBounds.Length; i++)
		{
			Gizmos.color = allDistrictBounds[i].boundsColor;
			Gizmos.DrawWireCube(allDistrictBounds[i].bounds.center, allDistrictBounds[i].bounds.size);
		}
	}

	[DebuggerHidden]
	public IEnumerator PlayInitialTutorial()
	{
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();
		if (SaveUtility.GetInt("GAME_PLAYED_INITIAL_DIALOGUE") == 0)
		{
			GameUI.instance.HideAll();
			GameUI.instance.HideAllLandmarksBut(null);
		}
		yield return new WaitForSeconds(0.5f);
		if (SaveUtility.GetInt("GAME_PLAYED_INITIAL_DIALOGUE") != 0)
		{
			yield break;
		}
		SaveUtility.SetInt("GAME_PLAYED_INITIAL_DIALOGUE", 1, false);
		yield return StartCoroutine(ShowDialogue(Resources.Load("Data/Conversations/CONVO_GameStartRobin") as Conversation, false, null, false, 0f));
		if (Tutorial.instance != null)
		{
			Tutorial.instance.SetTutorial(Tutorial.Step.FirstSwipe);
		}
	}

	public void PlayMusic(AudioClip clip, bool crossFade = false)
	{
		if (!(previousPlayed != clip) || !(clip != null))
		{
			return;
		}
		StopCoroutine("FadeToNewAudioClip");
		if (crossFade)
		{
			StartCoroutine("FadeToNewAudioClip", clip);
		}
		else
		{
			AudioSource curSource = cityTheme.gameObject.activeInHierarchy ? cityTheme : cityTheme2;
			AudioSource targetSource = cityTheme.gameObject.activeInHierarchy ? cityTheme2 : cityTheme;
			curSource.Stop();
			curSource.gameObject.SetActive(false);
			targetSource.gameObject.SetActive(true);
			targetSource.clip = clip;
			targetSource.volume = targetCityThemeVolume;
			targetSource.Play();
		}
		previousPlayed = clip;
	}

	[DebuggerHidden]
	private IEnumerator FadeToNewAudioClip(AudioClip newClip)
	{
		float curLerp = 0f;
		float lerpTime = 1.5f;
		float t = 0f;
		AudioSource curSource = cityTheme.gameObject.activeInHierarchy ? cityTheme : cityTheme2;
		AudioSource targetSource = cityTheme.gameObject.activeInHierarchy ? cityTheme2 : cityTheme;
		float curSrcStartVolume = curSource.volume;
		if (!curSource.isPlaying)
		{
			curSource.Play();
		}
		targetSource.gameObject.SetActive(true);
		targetSource.clip = newClip;
		targetSource.volume = 0f;
		targetSource.Play();
		while (t < 1f)
		{
			curLerp += Time.unscaledDeltaTime;
			if (curLerp > lerpTime)
			{
				curLerp = lerpTime;
			}
			t = curLerp / lerpTime;
			curSource.volume = Mathf.Lerp(curSrcStartVolume, 0f, t);
			targetSource.volume = Mathf.Lerp(0f, targetCityThemeVolume, t);
			yield return null;
		}
		curSource.gameObject.SetActive(false);
	}

	public void StopMusic()
	{
		cityTheme.Stop();
		cityTheme2.Stop();
	}

	public AudioClip GetThemeForCurrentDistrict()
	{
		string clipName = string.Empty;
		switch (_currentDistrict)
		{
		case CityDistrictType.None:
		case CityDistrictType.Downtown:
			clipName = communicator.isDayTime ? "music_cityloop1" : "music_night1";
			break;
		case CityDistrictType.Uptown:
			clipName = "music_uptown1";
			break;
		case CityDistrictType.Beach:
			clipName = "music_beach1";
			break;
		case CityDistrictType.Shady:
			clipName = "music_cityloop_shadydistrict";
			break;
		case CityDistrictType.Prison:
			clipName = "music_jail1";
			break;
		}
		return Resources.Load("Audio/Music/" + clipName) as AudioClip;
	}

	private void HandlePaused(bool pauseStatus)
	{
		if (pauseStatus)
		{
			communicator.SaveDayAndTime(true);
			Time.timeScale = 0f;
			pauseScreen.gameObject.SetActive(true);
			PortWiden.CoverAll(pauseScreen.transform, false, "BlackFade", "Backing", "Tiled Sprite", "Tiled Sprite (1)", "Tiled Sprite (2)", "Tiled Sprite (3)", "Tiled Sprite (4)"); // Port-only: pause dim and band were phone-width
			targetCityThemeVolume = 0.25f;
			cityTheme.volume = 0.25f;
			cityTheme2.volume = targetCityThemeVolume;
			mySquad.HideNow();
		}
		else
		{
			Time.timeScale = 1f;
			targetCityThemeVolume = 1f;
			cityTheme.volume = 1f;
			cityTheme2.volume = targetCityThemeVolume;
			mySquad.ShowNow();
		}
	}

	public void TravelToJail(bool insideJail)
	{
		if (!isTraveling)
		{
			StartCoroutine(TravelToJailRoutine(insideJail));
		}
	}

	[DebuggerHidden]
	public IEnumerator TravelToJailRoutine(bool insideJail = false)
	{
		isTraveling = true;
		cityCharacter.StopMove(true, true);
		cityCharacter.AllowInput = false;
		yield return new WaitForEndOfFrame();
		string loadingScreen = insideJail ? "Prefabs/GUI/LoadingScreenDummy" : "Prefabs/GUI/LoadingScreenWhale";
		GameObject loadingScreenWhale = ObjectPool.GetObjectFromResource(loadingScreen, Vector3.zero, true);
		Animator animator = loadingScreenWhale.GetComponent<Animator>();
		yield return new WaitForEndOfFrame();
		while (animator.GetCurrentAnimatorStateInfo(0).IsName("intro"))
		{
			yield return null;
		}
		if (insideJail)
		{
			cityCharacter.SetPosition(jailInsideStartPosition.GetComponent<PathNode>());
		}
		else
		{
			cityCharacter.SetPosition(jailOutsideStartPosition.GetComponent<PathNode>());
		}
		SaveUtility.SetString("PlayerPosition", cityCharacter.gameObject.transform.position.ToString(), false);
		jailArea.SetActive(true);
		yield return new WaitForSeconds(2f);
		instance.PlayMusic(instance.GetThemeForCurrentDistrict(), true);
		animator.Play("outro");
		yield return new WaitForEndOfFrame();
		while (animator.GetCurrentAnimatorStateInfo(0).IsName("outro") && animator.NormalizedTime() < 0.9f)
		{
			yield return null;
		}
		UnityEngine.Object.Destroy(loadingScreenWhale);
		isTraveling = false;
		cityCharacter.AllowInput = true;
	}

	public void TravelToCity()
	{
		if (!isTraveling && !pinchZoomer.isZoomedOut)
		{
			StartCoroutine("TravelToCityRoutine");
		}
	}

	[DebuggerHidden]
	private IEnumerator TravelToCityRoutine()
	{
		isTraveling = true;
		cityCharacter.StopMove(true, true);
		cityCharacter.AllowInput = false;
		yield return new WaitForEndOfFrame();
		GameObject loadingScreenWhale = ObjectPool.GetObjectFromResource("Prefabs/GUI/LoadingScreenWhale", Vector3.zero, true);
		Animator animator = loadingScreenWhale.GetComponent<Animator>();
		yield return new WaitForEndOfFrame();
		while (animator.GetCurrentAnimatorStateInfo(0).IsName("intro"))
		{
			yield return null;
		}
		cityCharacter.StopMove(true, true);
		cityCharacter.SetPosition(cityBeachDockPosition.GetComponent<PathNode>());
		yield return new WaitForSeconds(2f);
		PlayMusic(GetThemeForCurrentDistrict(), true);
		animator.Play("outro");
		yield return new WaitForEndOfFrame();
		while (animator.GetCurrentAnimatorStateInfo(0).IsName("outro") && animator.NormalizedTime() < 0.9f)
		{
			yield return null;
		}
		UnityEngine.Object.Destroy(loadingScreenWhale);
		isTraveling = false;
		cityCharacter.AllowInput = true;
	}

	[DebuggerHidden]
	public IEnumerator StartCreateHoodedHoodRoutine(string convoName)
	{
		yield return new WaitForEndOfFrame();
		while (LoadingScreenCover.isLoading || !LoadingScreenCover.allowInit)
		{
			yield return new WaitForEndOfFrame();
		}
		yield return new WaitForEndOfFrame();
		GameUI.instance.ShowCinemaBars(0.8f);
		yield return new WaitForSeconds(0.9f);
		hoodedHoodAudioClip = Resources.Load("Audio/Music/music_hoodedhood_loop") as AudioClip;
		PlayMusic(hoodedHoodAudioClip, true);
		hoodedHoodCity = new GameObject("Hooded Hood");
		hoodedHoodCity.transform.position = hoodedHoodEncounters.GetHoodPositionForName(convoName);
		CityNPC cityNPC = hoodedHoodCity.AddComponent<CityNPC>();
		cityNPC.activeNPCData = GameManager.instance.npcDatabase.GetNPCDefByType(CharacterName.HoodedHood).spawnSetups[0].npcData;
		cityNPC.npcData.Add(cityNPC.activeNPCData);
		cityNPC.character = CharacterName.HoodedHood;
		cityNPC.EnableNPC();
	}

	[DebuggerHidden]
	public IEnumerator RemoveHoodedHoodCity(bool hideCinemaBars = true)
	{
		yield return new WaitForEndOfFrame();
		EndHoodedHoodAudio();
		if (hideCinemaBars)
		{
			GameUI.instance.HideCinemaBars(0.8f);
		}
		if (hoodedHoodCity != null)
		{
			hoodedHoodCity.GetComponent<CityNPC>().DisableNPC();
			UnityEngine.Object.Destroy(hoodedHoodCity, 0.03f);
		}
	}

	public void EndHoodedHoodAudio()
	{
		StartCoroutine("StartEndHoodedHoodAudioRoutine");
	}

	[DebuggerHidden]
	private IEnumerator StartEndHoodedHoodAudioRoutine()
	{
		PlayMusic(GetThemeForCurrentDistrict(), true);
		yield return new WaitForSeconds(2f);
		if (hoodedHoodAudioClip != null)
		{
			if (cityTheme.clip == hoodedHoodAudioClip)
			{
				cityTheme.clip = null;
			}
			if (cityTheme2.clip == hoodedHoodAudioClip)
			{
				cityTheme2.clip = null;
			}
			Resources.UnloadAsset(hoodedHoodAudioClip);
		}
	}

	private void HandleOnCameraAngleClick()
	{
		CycleCameraAngle();
	}

	public void HandleOnNPCDown(tk2dUIItem uiItem)
	{
		if (uiItem == null)
		{
			return;
		}
		CityNPC cityNPC = uiItem.GetComponent<CityNPC>();
		if (cityNPC != null)
		{
			StartCoroutine(ShowNPCDialogueSystem(cityNPC, true));
		}
	}

	private void HandleOnTitanTowerDown()
	{
		if (!exitingCityScene)
		{
			exitingCityScene = true;
			prevPosition = cityCharacter.transform.position;
			prevCameraAngleIndex = curCameraAngleIndex;
			usePrevPosition = true;
			SaveUtility.SetString("PlayerPosition", cityCharacter.gameObject.transform.position.ToString(), false);
			communicator.SaveDayAndTime(true);
			ExitCityScene();
			LoadingScreenCover.LoadScene("TitanTower", true, null);
		}
	}

	private void HandleOnTitanTowerDownPathToTower()
	{
		if (!pinchZoomer.isZoomedOut)
		{
			titanTowerObj.GetComponent<Animator>().Play("ShopBuilding_AnimTap");
			cityCharacter.MoveToInteractiveNode(GetNearestPathNodeToPosition(titanTowerObj.transform.position, false), HandleOnTitanTowerDown);
		}
	}

	private void HandleOnTitanTowerTeleport()
	{
		titanTowerTeleporterObj.GetComponent<Animator>().Play("City_waypoint_tap");
		StartTeleporter(titanTowerTeleporterObj.transform, titanTowerPathNode);
	}

	private void HandleOnTitanTowerTeleportToCity()
	{
		titanTowerTeleporterReturnObj.GetComponent<Animator>().Play("City_waypoint_tap");
		StartTeleporter(titanTowerTeleporterReturnObj.transform, cityStartPathNode);
	}

	private void StartTeleporter(Transform teleporter, PathNode targetNode)
	{
		if (pinchZoomer.isZoomedOut)
		{
			return;
		}
		PathNode nearestNode = GetNearestPathNodeToPosition(teleporter.position, false);
		float volume;
		if (cityCharacter.CurrentNode == nearestNode && Vector3.Distance(nearestNode.transform.position, cityCharacter.transform.position) < 0.3f)
		{
			InteractWithTowerTeleport(targetNode);
			volume = 0.5f;
		}
		else
		{
			cityCharacter.MoveToInteractiveNode(nearestNode, delegate
			{
				InteractWithTowerTeleport(targetNode);
			});
			volume = 1f;
		}
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_wes_boing", GFAudioManager.SFX_GROUP, string.Empty, volume, 0f, false, false);
	}

	private void InteractWithTowerTeleport(PathNode targetNode)
	{
		prevPosition = cityCharacter.transform.position;
		prevCameraAngleIndex = curCameraAngleIndex;
		usePrevPosition = true;
		communicator.SaveDayAndTime(true);
		pinchZoomer.cameraFollow.approach = false;
		cityCharacter.StopMove(true, true);
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_city_teleporter", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		StartCoroutine("TeleportSequence", targetNode);
	}

	[DebuggerHidden]
	private IEnumerator TeleportSequence(PathNode targetNode)
	{
		GameUI.instance.FadeInBlackness();
		cityCharacter.AllowInput = false;
		yield return new WaitForSeconds(0.4f);
		cityCharacter.SetPosition(targetNode);
		GameUI.instance.FadeOutBlackness();
		yield return new WaitForEndOfFrame();
		cityCharacter.AllowInput = true;
		pinchZoomer.cameraFollow.approach = true;
	}

	private void CycleCameraAngle()
	{
		curCameraAngleIndex++;
		if (curCameraAngleIndex >= cameraAngles.Count)
		{
			curCameraAngleIndex = 0;
		}
		pinchZoomer.HomeRotation = cameraAngles[curCameraAngleIndex];
	}

	private void UpdateCameraAngle(bool instant = false)
	{
		pinchZoomer.HomeRotation = cameraAngles[curCameraAngleIndex];
		if (instant)
		{
			DOTween.Complete(pinchZoomer.transform);
		}
	}

	public void DialogueBattleTriggered(CityNPC cityNPC)
	{
		HandleBeginBattle(cityNPC);
	}

	[DebuggerHidden]
	public IEnumerator ShowNPCDialogueSystem(CityNPC cityNPC, bool showExitButton = true)
	{
		mySquad.HideNow();
		swipeManager.enabled = false;
		pauseButton.gameObject.SetActive(false);
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_dialogue_charcloseupsintro", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		DialogueTree dialogueSystem = ObjectPool.GetObjectFromResource<DialogueTree>("Prefabs/GUI/DialogueSystem", Vector3.zero, false);
		dialogueSystem.transform.parent = dialogueSystemParent;
		dialogueSystem.transform.localPosition = new Vector3(0f, 0f, -400f);
		dialogueSystem.gameObject.SetActive(true);
		if (cityNPC.conversation != null && cityNPC.conversation.triggersImmediately)
		{
			dialogueSystem.Init(guiCamera2, cityNPC.conversation, showExitButton, cityNPC, false);
		}
		else
		{
			dialogueSystem.Init(guiCamera2, cityNPC);
		}
		dialogueSystem.BeginBattle += HandleBeginBattle;
		GUICamera.instance.gameObject.SetActive(false);
		GameUI.instance.HideCommunicator();
		pinchZoomer.allowPinchZoom = false;
		while (dialogueSystem != null && dialogueSystem.gameObject.activeSelf)
		{
			yield return null;
		}
		dialogueSystem.BeginBattle -= HandleBeginBattle;
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_dialogue_charcloseupsoutro", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		yield return new WaitForEndOfFrame();
		if (!preventShowingGUIAfterDialogue)
		{
			GameUI.instance.ShowCommunicator();
			if (!CityReward.instance.showingRewards && !startingBattle)
			{
				GUICamera.instance.gameObject.SetActive(true);
			}
		}
		pinchZoomer.allowPinchZoom = true;
		preventShowingGUIAfterDialogue = false;
		swipeManager.enabled = true;
		pauseButton.gameObject.SetActive(true);
	}

	private void HandleBeginBattle(CityNPC npc)
	{
		if (startingBattle)
		{
			return;
		}
		startingBattle = true;
		SaveUtility.SetString("PlayerPosition", cityCharacter.gameObject.transform.position.ToString(), false);
		prevPosition = cityCharacter.transform.position;
		prevCameraAngleIndex = curCameraAngleIndex;
		usePrevPosition = true;
		BattleDefinition battleDefinition = new BattleDefinition(BattleType.Normal);
		battleDefinition.enemyName = npc.characterName;
		battleDefinition.enemyDefeatedMsg = npc.npcDef.name;
		battleDefinition.enemyCharacterName = npc.character;
		battleDefinition.enemyGUID = npc.Guid;
		battleDefinition.districtLocation = CityDistrictType.None;
		if (allDistrictBounds != null)
		{
			for (int i = 0; i < allDistrictBounds.Length; i++)
			{
				if (allDistrictBounds[i].bounds.Contains(npc.transform.position))
				{
					battleDefinition.districtLocation = allDistrictBounds[i].district;
					break;
				}
			}
		}
		afterBattleConvoName = string.Empty;
		if (npc.activeNPCData != null)
		{
			battleDefinition.xpReward = npc.activeNPCData.xpReward;
			battleDefinition.coinReward = npc.activeNPCData.coinReward;
			battleDefinition.useDefaultPreBattleSound = npc.npcDef.useDefaultPreBattleSounds;
			battleDefinition.soundData = npc.npcDef.preBattleSoundData;
			battleDefinition.countdownCharacterUID = npc.npcDef.countdownCharacterUID;
			if (!npc.activeNPCData.requiresBattleCondition)
			{
				battleDefinition.battleConditions = null;
			}
			else if (npc.activeNPCData.battleConditionsExtendIntoBattle)
			{
				battleDefinition.battleConditions = npc.activeNPCData.battleConditions;
			}
			Conversation battleComplete = null;
			if (npc.activeNPCData.battleComplete.Count > 0)
			{
				battleComplete = npc.activeNPCData.battleComplete[UnityEngine.Random.Range(0, npc.activeNPCData.battleComplete.Count)];
			}
			afterBattleConvoName = (battleComplete != null) ? battleComplete.name : string.Empty;
		}
		List<TournamentRoundFigureData> figures = new List<TournamentRoundFigureData>();
		if (npc.activeNPCData != null && npc.activeNPCData.figures.Count > 3)
		{
			int[] weights = new int[3]
			{
				npc.activeNPCData.teamSizeWeight1,
				npc.activeNPCData.teamSizeWeight2,
				npc.activeNPCData.teamSizeWeight3
			};
			int roll = UnityEngine.Random.Range(0, npc.activeNPCData.teamSizeWeight1 + npc.activeNPCData.teamSizeWeight2 + npc.activeNPCData.teamSizeWeight3);
			int teamSize = 0;
			int weightSum = 0;
			do
			{
				if (teamSize >= weights.Length)
				{
					teamSize = 3;
					break;
				}
				weightSum += weights[teamSize];
				teamSize++;
			}
			while (weightSum <= roll);
			while (figures.Count < teamSize)
			{
				TournamentRoundFigureData figure = npc.activeNPCData.figures[UnityEngine.Random.Range(0, npc.activeNPCData.figures.Count)];
				if (!figures.Contains(figure))
				{
					figures.Add(figure);
				}
			}
		}
		else
		{
			figures.AddRange(npc.figures);
		}
		for (int j = 0; j < figures.Count; j++)
		{
			battleDefinition.enemyTeam.Add(new Character(j, figures[j]));
		}
		PreBattleController.battleDefinition = battleDefinition;
		communicator.SaveDayAndTime(true);
		StartCoroutine("BeginPreBattle");
	}

	[DebuggerHidden]
	private IEnumerator BeginPreBattle()
	{
		yield return new WaitForSeconds(0.16f);
		while (communicator.MissionScrollerActive())
		{
			yield return new WaitForEndOfFrame();
		}
		GameUI.instance.FadeInBlackness();
		yield return new WaitForSeconds(0.3f);
		if (DialogueTree.instance != null)
		{
			UnityEngine.Object.Destroy(DialogueTree.instance.gameObject);
		}
		yield return new WaitForEndOfFrame();
		SaveUtility.SetString("AFTER_BATTLE_CONVO", afterBattleConvoName, false);
		ExitCityScene();
		LoadingScreenCover.LoadScene("PreBattle", false, null);
	}

	public void HandleShowDialogue(Conversation conversation, bool showExitButton = true, CityNPC cityNPC = null, bool trackCompletion = false, float delay = 0f)
	{
		StartCoroutine(ShowDialogue(conversation, showExitButton, cityNPC, trackCompletion, delay));
	}

	[DebuggerHidden]
	public IEnumerator PlayConvo(Conversation convo)
	{
		yield return StartCoroutine(ShowDialogue(convo, false, null, false, 0f));
	}

	[DebuggerHidden]
	public IEnumerator PlayDialogue(string convoName)
	{
		yield return StartCoroutine(ShowDialogue(Resources.Load("Data/Conversations/" + convoName) as Conversation, false, null, false, 0f));
	}

	[DebuggerHidden]
	public IEnumerator ShowDialogue(Conversation conversation, bool showExitButton = true, CityNPC cityNPC = null, bool trackCompletion = false, float delay = 0f)
	{
		yield return new WaitForSeconds(delay);
		while (TitleScreenController.instance != null && TitleScreenController.instance.titleScreenActive)
		{
			yield return new WaitForEndOfFrame();
		}
		mySquad.HideNow();
		swipeManager.enabled = false;
		pauseButton.gameObject.SetActive(false);
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_dialogue_charcloseupsintro", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		DialogueTree dialogueSystem = ObjectPool.GetObjectFromResource<DialogueTree>("Prefabs/GUI/DialogueSystem", Vector3.zero, false);
		dialogueSystem.transform.parent = dialogueSystemParent;
		dialogueSystem.transform.localPosition = new Vector3(0f, 0f, -400f);
		dialogueSystem.gameObject.SetActive(true);
		dialogueSystem.Init(guiCamera2, conversation, showExitButton, cityNPC, false);
		dialogueSystem.BeginBattle += HandleBeginBattle;
		GUICamera.instance.gameObject.SetActive(false);
		GameUI.instance.HideCommunicator();
		pinchZoomer.allowPinchZoom = false;
		while (dialogueSystem != null && dialogueSystem.gameObject.activeSelf)
		{
			yield return null;
		}
		dialogueSystem.BeginBattle -= HandleBeginBattle;
		if (trackCompletion)
		{
			SaveUtility.SetInt("GAME_PLAYED_" + conversation.name, 1, false);
		}
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_dialogue_charcloseupsoutro", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		if (FinishedDialogue__BackingField != null)
		{
			FinishedDialogue__BackingField();
		}
		if (!preventShowingGUIAfterDialogue)
		{
			GameUI.instance.ShowCommunicator();
			if (!CityReward.instance.showingRewards && !startingBattle)
			{
				GUICamera.instance.gameObject.SetActive(true);
			}
		}
		pinchZoomer.allowPinchZoom = true;
		preventShowingGUIAfterDialogue = false;
		swipeManager.enabled = true;
		pauseButton.gameObject.SetActive(true);
	}

	public void SetMagnifyingGlassActive(bool isActive)
	{
		magnifyingGlassObj.SetActive(isActive);
	}

	public void SetTitanTowerBtnActive(bool isActive)
	{
		titanTowerBtnObj.SetActive(isActive);
	}

	public void AcquireAllCharacters()
	{
		if (GameManager.instance == null || Player.instance == null)
		{
			return;
		}
		if (GameManager.instance.characterDatabase != null)
		{
			List<CharacterDefinition> characters = GameManager.instance.characterDatabase.characters;
			if (characters != null)
			{
				for (int i = 0; i < characters.Count; i++)
				{
					CharacterDefinition definition = characters[i];
					if (definition.isActive)
					{
						Player.instance.AddCharacter(definition);
						Player.instance.AcquireCharacter(definition.uid);
						Player.instance.AddToParty(Player.instance.characters.GetLastItem());
					}
				}
			}
			else
			{
				UnityEngine.Debug.LogError("charactersReference is NULL! Which means characterDatabase.characters is NULL! Report this error!");
			}
		}
		else
		{
			UnityEngine.Debug.LogError("Game Manager Charcater Database is NULL! Report this error!");
		}
	}

	public PathNode GetNearestPathNodeToPosition(Vector3 position, bool ignoreDisabledNodes = false)
	{
		PathNode nearest = null;
		float nearestDistance = float.PositiveInfinity;
		for (int i = 0; i < allNodes.Count; i++)
		{
			PathNode node = allNodes[i];
			if (!node.isTemporary && (node.gameObject.activeInHierarchy || !ignoreDisabledNodes))
			{
				float distance = Vector3.Distance(node.transform.position, position);
				if (distance < nearestDistance)
				{
					nearest = node;
					nearestDistance = distance;
				}
			}
		}
		return nearest;
	}

	private void HandleZoomedIn()
	{
		if (wayPoint != null && wayPointIcon != null && wayPointIcon.gameObject.activeSelf && wayPointIcon.animator.IsNamed("Landmarkicon_intro_waypoint", "Landmarkicon_select_loop"))
		{
			wayPointIcon.animator.Play("Landmarkicon_select_outro");
		}
	}

	public void PreventManualWayPoint(bool prevent)
	{
		if (prevent)
		{
			preventManualWayPoint = true;
		}
		else if (!(Tutorial.instance != null) || Tutorial.instance.currentStep != Tutorial.Step.ShopTutorial2Start)
		{
			StopCoroutine("ResetPreventManualWayPoint");
			StartCoroutine("ResetPreventManualWayPoint");
		}
	}

	private void Handletk2dUIItemOnDown(tk2dUIItem uiItem)
	{
		touchStartedOnButton = true;
	}

	private void Handletk2dUIItemOnRelease(tk2dUIItem uiItem)
	{
		StopCoroutine("ResetTouchStartedOnButton");
		StartCoroutine("ResetTouchStartedOnButton");
	}

	[DebuggerHidden]
	private IEnumerator ResetPreventManualWayPoint()
	{
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();
		preventManualWayPoint = false;
	}

	[DebuggerHidden]
	private IEnumerator ResetTouchStartedOnButton()
	{
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();
		touchStartedOnButton = false;
	}

	private void HandleSingleTap(Vector2 screenPosition)
	{
		if (!exitingCityScene)
		{
			if (tapRoutine != null)
			{
				StopCoroutine(tapRoutine);
			}
			tapRoutine = StartCoroutine(HandleSingleTapRoutine(screenPosition));
		}
	}

	[DebuggerHidden]
	private IEnumerator HandleSingleTapRoutine(Vector2 screenPosition)
	{
		yield return new WaitForEndOfFrame();
		if ((TitleScreenController.instance != null && TitleScreenController.instance.titleScreenActive) || PauseManager.instance.isPaused)
		{
			yield break;
		}
		if (!(wayPoint != null) || preventManualWayPoint || touchStartedOnButton || landmarkPressed || communicator.PopUpActive || !pinchZoomer.isZoomedOut || !allowWayPointMovement || _zoomType != ZoomType.Normal)
		{
			yield break;
		}
		Vector3 cameraPosition = pinchZoomer.transform.position;
		Vector3 worldPoint = pinchZoomer.thisCamera.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, pinchZoomer.thisCamera.nearClipPlane - cameraPosition.y - pinchZoomer.thisCamera.transform.localPosition.z));
		worldPoint.y = 0f;
		if (IsPointInsideAnyDistrictBounds(worldPoint))
		{
			MoveWayPointToPosition(worldPoint);
			yield break;
		}
		PathNode nearestNode = GetNearestPathNodeToPosition(worldPoint, false);
		if (nearestNode != null)
		{
			MoveWayPointToPosition(nearestNode.transform.position);
		}
	}

	public void MoveWayPointToPosition(Vector3 worldPos)
	{
		if (allowWayPointMovement && !exitingCityScene)
		{
			allowWayPointMovement = false;
			StartCoroutine("DelayWayPointMovement");
			wayPoint.transform.position = worldPos;
			wayPointIcon.transform.parent.gameObject.SetActive(true);
			wayPointIcon.gameObject.SetActive(true);
			wayPointIcon.waypointArrow.gameObject.SetActive(true);
			wayPointIcon.animator.Play("Landmarkicon_intro_waypoint");
			LandmarkWayPointClicked(wayPointIcon, true, true);
		}
	}

	private bool IsPointInsideAnyDistrictBounds(Vector3 pointToCheck)
	{
		if (allDistrictBounds == null)
		{
			return false;
		}
		for (int i = 0; i < allDistrictBounds.Length; i++)
		{
			if (allDistrictBounds[i].bounds.Contains(pointToCheck))
			{
				return true;
			}
		}
		return false;
	}

	[DebuggerHidden]
	private IEnumerator DelayWayPointMovement()
	{
		yield return new WaitForSeconds(0.4f);
		allowWayPointMovement = true;
	}

	public void DebugPlayTournament(TournamentDefinition tournament)
	{
		TournamentController.initDefinition = tournament;
		TournamentController.isDebugTournament = true;
		LoadingScreenCover.LoadScene("Tournament", true, null);
	}

	public void UnlockAllTunnels()
	{
		Tunnel[] tunnels = UnityEngine.Object.FindObjectsOfType<Tunnel>();
		for (int i = 0; i < tunnels.Length; i++)
		{
			tunnels[i].ForceUnlock();
		}
	}

	public void UnlockAllModChips()
	{
		List<ModChipDefinition> modChips = GameManager.instance.itemDatabase.modChips;
		for (int i = 0; i < modChips.Count; i++)
		{
			Player.instance.AddItem(modChips[i]);
		}
	}

	public void ToggleDebugButtons()
	{
		if (debugButtons.Count >= 1)
		{
			bool activeSelf = debugButtons[0].activeSelf;
			for (int i = 0; i < debugButtons.Count; i++)
			{
				debugButtons[i].SetActive(!activeSelf);
			}
		}
	}

	public void ShowDebugButtons(bool show)
	{
		for (int i = 0; i < debugButtons.Count; i++)
		{
			debugButtons[i].SetActive(show);
		}
	}

	public void LoadPaxSave()
	{
		SaveUtility.CopySave("TTG_PAX.sav", "TTG.sav");
		SaveUtility.LoadSaveFile();
		Player.instance.Load();
		PauseManager.instance.Resume();
		TitleScreenController.shouldShowTitleScreen = true;
		LoadingScreenCover.LoadScene(SceneManager.GetActiveScene().name, true, null);
	}

	public void ResetTowerTutorials()
	{
		Player.instance.UnsetTrigger("tutorialEnhancement");
		Player.instance.UnsetTrigger("runTutorialEnhancement");
		Player.instance.UnsetTrigger("tutorialEnhancementUnlocked");
		Player.instance.UnsetTrigger("runTutorialEnhancementUnlocked");
		Player.instance.UnsetTrigger("tutorialFirstModChip");
		Player.instance.UnsetTrigger("runTutorialFirstModChip");
		Player.instance.UnsetTrigger("tutorialFirstModChipFound");
		Player.instance.UnsetTrigger("runTutorialFirstModChipFound");
		Player.instance.UnsetTrigger("tutorialSquadFull");
		Player.instance.UnsetTrigger("runTutorialSquadFull");
		if (Player.instance.HasCharacterAtLevel(5))
		{
			Player.instance.SetTrigger("runTutorialEnhancementUnlocked");
		}
		if (Player.instance.HasItemOfType<ModChipDefinition>())
		{
			Player.instance.SetTrigger("tutorialFirstModChipFound");
			Player.instance.SetTrigger("runTutorialFirstModChip");
		}
		if (Player.instance.isActivePartyFull)
		{
			Player.instance.SetTrigger("runTutorialSquadFull");
		}
		Player.instance.Save();
	}

	public void CopySave()
	{
		SaveUtility.CopySave();
	}

	public void UpdateNodeForceStopRemovingNPCs(SpawnGroupManager spawnGroup, List<CreatedNPC> npcsRemoved)
	{
		List<CreatedNPC> removed = new List<CreatedNPC>(npcsRemoved);
		List<CreatedNPC> npcsCreated = spawnGroupMaster.npcsCreated;
		for (int i = npcsCreated.Count - 1; i >= 0; i--)
		{
			CreatedNPC createdNPC = npcsCreated[i];
			for (int j = removed.Count - 1; j >= 0; j--)
			{
				if (createdNPC.nearestNode == removed[j].nearestNode)
				{
					removed.RemoveAt(j);
				}
			}
		}
		for (int k = 0; k < removed.Count; k++)
		{
			if (removed[k].nearestNode != null)
			{
				removed[k].nearestNode.SetForceStop(false);
			}
		}
	}

	public void DisplayNotEnoughLooseChange(float displayDelay = 0f, float duration = 1.5f)
	{
		if (noLooseChangeCoroutine != null)
		{
			StopCoroutine(noLooseChangeCoroutine);
		}
		noLooseChangeCoroutine = StartCoroutine(DisplayNoLooseChangeSequence(displayDelay, duration));
	}

	[DebuggerHidden]
	private IEnumerator DisplayNoLooseChangeSequence(float displayDelay, float duration)
	{
		yield return new WaitForSeconds(displayDelay);
		looseChangeWarning.SetActive(true);
		yield return new WaitForSeconds(duration);
		looseChangeWarning.SetActive(false);
	}

	public void ExitCityScene()
	{
		if (!exitingCityScene)
		{
			exitingCityScene = true;
			if (OnExitCityScene__BackingField != null)
			{
				OnExitCityScene__BackingField();
			}
		}
	}

	public void RegisterCityVO(AudioSource voSource)
	{
		if (cityVOSources == null)
		{
			cityVOSources = new Dictionary<AudioSource, AudioClip>();
		}
		CleanCityVOSources();
		if (!cityVOSources.ContainsKey(voSource))
		{
			cityVOSources.Add(voSource, voSource.clip);
		}
	}

	public void StopAllCityVO()
	{
		if (cityVOSources == null)
		{
			return;
		}
		foreach (AudioSource key in cityVOSources.Keys)
		{
			if (key != null)
			{
				key.Stop();
			}
		}
		CleanCityVOSources();
	}

	private void CleanCityVOSources()
	{
		if (cityVOSources == null || cityVOSources.Count <= 0)
		{
			return;
		}
		List<AudioSource> toRemove = new List<AudioSource>();
		foreach (KeyValuePair<AudioSource, AudioClip> cityVOSource in cityVOSources)
		{
			if (cityVOSource.Key == null || !cityVOSource.Key.isPlaying || cityVOSource.Key.clip != cityVOSource.Value)
			{
				toRemove.Add(cityVOSource.Key);
			}
		}
		foreach (AudioSource item in toRemove)
		{
			cityVOSources.Remove(item);
		}
	}

	public bool IsCityVOPlaying()
	{
		CleanCityVOSources();
		if (cityVOSources == null)
		{
			return false;
		}
		foreach (KeyValuePair<AudioSource, AudioClip> cityVOSource in cityVOSources)
		{
			if (cityVOSource.Key != null && cityVOSource.Key.isPlaying)
			{
				return true;
			}
		}
		return false;
	}
}
