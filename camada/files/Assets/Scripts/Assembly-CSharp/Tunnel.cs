using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class Tunnel : MonoBehaviour
{
	public Animator animator;

	public PathNode entranceNode;

	public tk2dUIItem uiItem;

	public Landmark landmark;

	public bool startUnlocked;

	public string regularLandmarkIcon;

	public string zoomedOutLandmarkIcon;

	public int missionUIDToStartUnlocked = -1;

	private tk2dUIItem landmarkUIItem;

	private bool originTunnel;

	private GameObject warpText;

	private static bool warpTutorialShown;

	private TutorialPopUp tutorialPopUp;

	[SerializeField]
	private string guid;

	[SerializeField]
	private int instanceID = -1;

	private bool unlocked;

	private static bool inTunnelViewMode;

	public string GUID
	{
		get
		{
			return guid;
		}
		set
		{
			guid = value;
		}
	}

	public int InstanceID
	{
		get
		{
			return instanceID;
		}
		set
		{
			instanceID = value;
		}
	}

	public bool Unlocked
	{
		get
		{
			return unlocked;
		}
	}

	public static bool InTunnelViewMode
	{
		get
		{
			return inTunnelViewMode;
		}
	}

	private void OnEnable()
	{
		uiItem.OnClick += HandleTunnelClicked;
		if (landmarkUIItem != null)
		{
			landmarkUIItem.OnClick += HandleTunnelLandmarkClicked;
		}
	}

	private void OnDisable()
	{
		uiItem.OnClick -= HandleTunnelClicked;
		if (landmarkUIItem != null)
		{
			landmarkUIItem.OnClick -= HandleTunnelLandmarkClicked;
		}
	}

	private void OnDestroy()
	{
		if (CityController.instance != null)
		{
			CityController.instance.pinchZoomer.ZoomedOut -= OnZoomedOut;
			CityController.instance.pinchZoomer.ZoomedIn -= OnZoomedIn;
		}
		inTunnelViewMode = false;
	}

	[DebuggerHidden]
	private IEnumerator Start()
	{
		originTunnel = false;
		unlocked = Player.instance.HasUnlockedTunnel(guid);
		if (startUnlocked && Player.instance.GetMissionCompletedData(missionUIDToStartUnlocked) != null)
		{
			unlocked = true;
			Player.instance.AddUnlockedTunnel(guid);
		}
		if (unlocked)
		{
			animator.Play("open idle");
		}
		if (entranceNode == null)
		{
			List<PathNode> nodes = new List<PathNode>(Object.FindObjectsOfType<PathNode>());
			PathNode closest = null;
			float closestDist = float.PositiveInfinity;
			for (int i = 0; i < nodes.Count; i++)
			{
				PathNode node = nodes[i];
				float dist = Vector3.Distance(node.transform.position, base.transform.position);
				if (dist < closestDist)
				{
					closest = node;
					closestDist = dist;
				}
			}
			if (closest != null)
			{
				entranceNode = closest;
			}
		}
		yield return null;
		landmark.icon.sprite.SortingOrder = 1;
		landmark.icon.tailSprite.SortingOrder = 1;
		landmarkUIItem = landmark.icon.uiItem;
		landmarkUIItem.OnClick += HandleTunnelLandmarkClicked;
		warpText = ObjectPool.GetObjectFromResource("Prefabs/GUI/WarpText", Vector3.zero, true);
		warpText.transform.parent = landmark.icon.transform;
		warpText.transform.localPosition = new Vector2(-0.2f, -18.8f);
		warpText.transform.localScale = Vector3.one;
		warpText.SetActive(false);
		CityController.instance.pinchZoomer.ZoomedOut += OnZoomedOut;
		CityController.instance.pinchZoomer.ZoomedIn += OnZoomedIn;
	}

	public void ForceUnlock()
	{
		if (!unlocked)
		{
			animator.Play("open idle");
		}
		if (!Player.instance.HasUnlockedTunnel(guid))
		{
			Player.instance.AddUnlockedTunnel(guid);
			Player.instance.Save();
		}
		unlocked = true;
	}

	private void HandleTunnelClicked()
	{
		if (FlashSaleController.instance.FlashSaleActive || FlashSaleController.instance.IntroSequenceActive || Tutorial.instance.currentStep == Tutorial.Step.CityTutorialViewMapStart || CityController.instance.pinchZoomer.isZoomedOut || !CityController.instance.cityCharacter.AllowInput)
		{
			return;
		}
		if (CityController.instance.cityCharacter.CurrentNode == entranceNode)
		{
			InteractWithTunnel();
			return;
		}
		CityController.instance.cityCharacter.MoveToInteractiveNode(entranceNode, InteractWithTunnel);
		CityController.instance.pinchZoomer.ZoomIn();
	}

	private void HandleTunnelLandmarkClicked()
	{
		if (CityController.instance.pinchZoomer.isZoomedOut && unlocked && CityController.instance.zoomType == ZoomType.Tunnel)
		{
			if (!originTunnel)
			{
				StartCoroutine("MoveCharacterToTunnel");
			}
			else
			{
				StartCoroutine(DelayedZoomIn());
			}
		}
	}

	private void InteractWithTunnel()
	{
		if (!unlocked)
		{
			StartCoroutine(UnlockAndEnterTunnel());
		}
		else
		{
			EnterTunnel();
		}
	}

	[DebuggerHidden]
	private IEnumerator MoveCharacterToTunnel()
	{
		StartCoroutine(DelayedZoomIn());
		CityController.instance.pinchZoomer.ZoomedInMoveFinished += OnZoomInFinished;
		CityController.instance.cityCharacter.SetPosition(entranceNode);
		CityController.instance.cameraHolder.transform.position = entranceNode.transform.position;
		CityController.instance.cityCharacter.gameObject.SetActive(false);
		CityController.instance.UpdateCurrentDistrict();
		CityController.instance.PlayMusic(CityController.instance.GetThemeForCurrentDistrict(), true);
		yield return StartCoroutine("CheckSewerMissions");
		CityController.instance.cityCharacter.gameObject.SetActive(true);
		animator.Play("slide open", 0, 0.9f);
		yield return null;
	}

	[DebuggerHidden]
	private IEnumerator CheckSewerMissions()
	{
		if (Player.instance.GetMissionData(88) != null && CityController.instance != null)
		{
			if (CityController.instance != null && SaveUtility.GetInt("GAME_TUNNEL_COUNT") == 0)
			{
				SaveUtility.SetInt("GAME_TUNNEL_COUNT", 1, true);
				CityController.instance.cityCharacter.gameObject.SetActive(true);
				yield return CityController.instance.PlayConvo((Conversation)Resources.Load("Data/Conversations/CONVO_KILLERCROC_SECOND"));
			}
			else
			{
				NPCDefinition npcDef = GameManager.instance.npcDatabase.GetNPCDefByType(CharacterName.KillerCroc);
				for (int i = 0; i < npcDef.spawnSetups.Count; i++)
				{
					NPCSpawnPointSetup setup = npcDef.spawnSetups[i];
					if (setup.name.Equals("First Battle"))
					{
						GameObject killerCroc = new GameObject(npcDef.name);
						CityNPC cityNPC = killerCroc.AddComponent<CityNPC>();
						cityNPC.character = CharacterName.KillerCroc;
						cityNPC.npcData.Clear();
						cityNPC.npcData.Add(setup.npcData);
						yield return CityController.instance.ShowDialogue((Conversation)Resources.Load("Data/Conversations/CONVO_KILLERCROC_THIRD"), false, cityNPC, false, 0.1f);
					}
				}
			}
		}
		if (Player.instance.GetMissionData(87) != null && CityController.instance != null)
		{
			yield return CityController.instance.PlayConvo((Conversation)Resources.Load("Data/Conversations/CONVO_KILLERCROC_FIRST"));
		}
		yield return null;
	}

	[DebuggerHidden]
	private IEnumerator DelayedZoomIn()
	{
		yield return new WaitForEndOfFrame();
		CityController.instance.pinchZoomer.ZoomIn(true);
	}

	private void EnterTunnel(bool playOpenSFX = true)
	{
		unlocked = true;
		if (!Player.instance.HasUnlockedTunnel(guid))
		{
			Player.instance.AddUnlockedTunnel(guid);
			Player.instance.Save();
		}
		if (Player.instance.GetUnlockedTunnelCount() > 1)
		{
			StartCoroutine(EnterTunnelSequence(playOpenSFX));
			return;
		}
		if (tutorialPopUp == null)
		{
			tutorialPopUp = Object.Instantiate(Resources.Load("Prefabs/GUI/Tutorial/Tutorial_PopUp") as GameObject).GetComponent<TutorialPopUp>();
		}
		if (!tutorialPopUp.IsActive)
		{
			tutorialPopUp.transform.localScale = Vector3.one;
			tutorialPopUp.SetUpPopUp(Language.Get("UNLOCKANOTHERMANHOLE", "MENUS,GUI"), TutorialPopUp.TailType.BottomRight, base.transform, CityController.instance.pinchZoomer.thisCamera, true, 3f, Vector3.zero);
		}
	}

	[DebuggerHidden]
	private IEnumerator EnterTunnelSequence(bool playOpenSFX = true)
	{
		animator.Play("slide open");
		CityController.instance.cityCharacter.StopMove(true, true);
		if (playOpenSFX)
		{
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_manhole_opennormal", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
		yield return new WaitForEndOfFrame();
		while (animator.NormalizedTime() < 0.99f)
		{
			yield return null;
		}
		originTunnel = true;
		inTunnelViewMode = true;
		CityController.instance.zoomType = ZoomType.Tunnel;
		CityController.instance.pinchZoomer.ZoomOut(true);
		CityController.instance.pinchZoomer.ZoomedOutMoveFinished += OnZoomOutFinished;
		CityController.instance.cityCharacter.StopMove(true, true);
	}

	[DebuggerHidden]
	private IEnumerator UnlockAndEnterTunnel()
	{
		CityController.instance.cityCharacter.StopMove(true, true);
		animator.Play("open");
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_manhole_open", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		yield return new WaitForEndOfFrame();
		while (animator.NormalizedTime() < 0.99f)
		{
			yield return null;
		}
		EnterTunnel();
	}

	private void OnZoomOutFinished()
	{
		CityController.instance.pinchZoomer.ZoomedOutMoveFinished -= OnZoomOutFinished;
		if (warpTutorialShown)
		{
			return;
		}
		if (tutorialPopUp == null)
		{
			tutorialPopUp = Object.Instantiate(Resources.Load("Prefabs/GUI/Tutorial/Tutorial_PopUp") as GameObject).GetComponent<TutorialPopUp>();
		}
		if (!tutorialPopUp.IsActive)
		{
			tutorialPopUp.transform.localScale = Vector3.one * 0.8f;
			tutorialPopUp.SetUpPopUp(Language.Get("ANYMANHOLE", "MENUS,GUI"), TutorialPopUp.TailType.BottomRight, base.transform, CityController.instance.pinchZoomer.thisCamera, true, 2f, new Vector3(-0.3f, 0f, 0.45f));
		}
	}

	private void OnZoomInFinished()
	{
		CityController.instance.pinchZoomer.ZoomedInMoveFinished -= OnZoomInFinished;
		animator.Play("slide close");
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_manhole_opennormal", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		CityController.instance.zoomType = ZoomType.Normal;
	}

	private void OnZoomedOut()
	{
		if (!(landmark.icon != null))
		{
			return;
		}
		if (!unlocked || !inTunnelViewMode)
		{
			landmark.icon.gameObject.SetActive(false);
			warpText.gameObject.SetActive(false);
			uiItem.enabled = false;
		}
		else
		{
			landmark.icon.gameObject.SetActive(true);
			landmark.icon.sprite.SetSprite(zoomedOutLandmarkIcon);
			warpText.gameObject.SetActive(true);
			uiItem.enabled = true;
		}
	}

	private void OnZoomedIn()
	{
		if (!CityController.instance.exitingCityScene)
		{
			if (originTunnel)
			{
				animator.Play("slide close");
			}
			if (CityController.instance.zoomType == ZoomType.Tunnel)
			{
				CityController.instance.zoomType = ZoomType.Normal;
			}
			warpText.gameObject.SetActive(false);
			landmark.icon.sprite.SetSprite(regularLandmarkIcon);
			originTunnel = false;
			uiItem.enabled = true;
			inTunnelViewMode = false;
		}
	}
}
