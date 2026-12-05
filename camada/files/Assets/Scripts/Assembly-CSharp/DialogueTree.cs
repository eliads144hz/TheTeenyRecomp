using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class DialogueTree : MonoBehaviour
{
	private static Dictionary<int, List<Vector3>> choiceButtonOffsets = new Dictionary<int, List<Vector3>>
	{
		{
			1,
			new List<Vector3>
			{
				new Vector3(0f, -110f, 0f)
			}
		},
		{
			2,
			new List<Vector3>
			{
				new Vector3(-60f, -110f, 0f),
				new Vector3(60f, -110f, 0f)
			}
		},
		{
			3,
			new List<Vector3>
			{
				new Vector3(-88f, -115f, 0f),
				new Vector3(0f, -80f, 0f),
				new Vector3(88f, -115f, 0f)
			}
		}
	};

	private static Vector3 selectedChoicePosition = new Vector3(0f, -80f, 0f);

	public Animator animator;

	public Transform holder;

	public int maxBubbles = 2;

	public DialogueCharacter leftCharacter;

	public DialogueCharacter rightCharacter;

	public Vector3 leftBubbleStart = Vector3.zero;

	public Vector3 rightBubbleStart = Vector3.zero;

	public GameObject bubblePrefab;

	public AudioClip bubbleAppearSound;

	public AudioClip nextButtonSound;

	private List<DialogueBubble> _bubblePool;

	private List<DialogueChoiceButton> _choiceButtonPool;

	private Conversation _conversation;

	private int curIndex;

	private ConversationItem nextItem;

	private List<DialogueBubble> activeBubbles;

	private List<DialogueChoiceButton> buttonList;

	private DialogueChoiceButton curChoice;

	private List<ConversationItem> conversationHistory;

	private Action<CityNPC> BeginBattle__BackingField;

	public tk2dSprite missionStar;

	public tk2dSprite blackFade;

	public Transform backing;

	public TempDialogueButton chatButton;

	public TempDialogueButton battleButton;

	public TempDialogueButton tradeButton;

	public TempDialogueButton buyButton;

	public TempDialogueButton travelButton;

	public TempDialogueButton shopButton;

	public tk2dUIItem exitButton;

	public GameObject highLevelIcon;

	public TextMeshPro highLevelTxt;

	public string[] beastBoyChatEndVO;

	public string[] ravenChatEndVO;

	public string[] starfireChatEndVO;

	public string[] cyborgChatEndVO;

	private List<tk2dCameraAnchor> cameraAnchors;

	private Vector3 backingHomePosition;

	private Vector3 leftCharacterHomePosition;

	private Vector3 rightCharacterHomePosition;

	private Vector3 chatButtonHomePosition;

	private Vector3 battleButtonHomePosition;

	private Vector3 tradeButtonHomePosition;

	private Vector3 exitButtonHomePosition;

	private CityNPC _cityNPC;

	private bool conversationPlaying;

	private bool conversationExiting;

	private Dictionary<CharacterName, tk2dSpriteCollectionData> characterSpriteCollections = new Dictionary<CharacterName, tk2dSpriteCollectionData>();

	private int completesMissionUID = -1;

	private bool exitButtonDown;

	private bool didSignRavenCard;

	private static DialogueTree _treeInstance;

	public Conversation conversation
	{
		get
		{
			return _conversation;
		}
	}

	public static DialogueTree instance
	{
		get
		{
			return _treeInstance;
		}
	}

	// Port-only: true while a city dialogue is on screen, so a second NPC/glint tap cannot open another one on top.
	public static bool IsOpen
	{
		get
		{
			return _treeInstance != null && _treeInstance.gameObject.activeInHierarchy;
		}
	}

	public bool isConverstationPlaying
	{
		get
		{
			return conversationPlaying;
		}
	}

	public event Action<CityNPC> BeginBattle
	{
		add
		{
			BeginBattle__BackingField = (Action<CityNPC>)Delegate.Combine(BeginBattle__BackingField, value);
		}
		remove
		{
			BeginBattle__BackingField = (Action<CityNPC>)Delegate.Remove(BeginBattle__BackingField, value);
		}
	}

	private void Awake()
	{
		_bubblePool = new List<DialogueBubble>();
		_choiceButtonPool = new List<DialogueChoiceButton>();
		bubblePrefab.SetActive(false);
		// Port-only: the "BlackFade" dim was sized for phone screens; LateUpdate widens it for 16:9+.
		portFade = FindDeep(base.transform, "BlackFade");

		leftCharacter.gameObject.SetActive(false);
		rightCharacter.gameObject.SetActive(false);
		activeBubbles = new List<DialogueBubble>();
		conversationHistory = new List<ConversationItem>();
		cameraAnchors = new List<tk2dCameraAnchor>();
		GetComponentsInChildren(cameraAnchors);
		backingHomePosition = backing.localPosition;
		PortExtendBacking(); // Port-only
		leftCharacterHomePosition = leftCharacter.transform.localPosition;
		rightCharacterHomePosition = rightCharacter.transform.localPosition;
		chatButtonHomePosition = chatButton.transform.localPosition;
		battleButtonHomePosition = battleButton.transform.localPosition;
		tradeButtonHomePosition = tradeButton.transform.localPosition;
		exitButtonHomePosition = exitButton.transform.localPosition;
	}

	private void Start()
	{
		tradeButton.Disable();
	}

	// Port-only: the green backing is 5 tiles 100 apart (Sprite1 on even steps, Sprite2 on odd ones), phone width; on a
	// landscape screen continue the same tiles outward, copying each side's own (possibly flipped) tiles.
	private void PortExtendBacking()
	{
		if (Screen.width <= Screen.height)
		{
			return;
		}
		Transform[] right = { backing.Find("Sprite1 (1)"), backing.Find("Sprite2") };
		Transform[] left = { backing.Find("Sprite1 (2)"), backing.Find("Sprite2 (1)") };
		for (int i = 3; i <= 6; i++)
		{
			foreach (Transform src in new Transform[] { right[i % 2], left[i % 2] })
			{
				if (src == null)
				{
					continue;
				}
				Transform copy = UnityEngine.Object.Instantiate(src, backing);
				copy.localPosition = new Vector3(Mathf.Sign(src.localPosition.x) * i * 100f, src.localPosition.y, src.localPosition.z);
			}
		}
	}

	private Transform portFade;

	private float portFadeLastX = float.NaN;

	private Vector3 portFadePos;

	private void LateUpdate()
	{
		// Triple the width whenever something else (the animator, or the first frame) has set it; a scale we
		// set ourselves is left alone, so a non-animated fade is not multiplied again every frame.
		if (portFade != null && portFade.localScale.x != portFadeLastX && Screen.width > Screen.height)
		{
			// The fade's pivot is its left edge, so keep its center where it was after widening.
			if (float.IsNaN(portFadeLastX)) portFadePos = portFade.localPosition;
			portFade.localPosition = portFadePos;
			Renderer r = portFade.GetComponent<Renderer>();
			float oldCenter = r.bounds.center.x;
			portFadeLastX = portFade.localScale.x * 3f;
			portFade.localScale = new Vector3(portFadeLastX, portFade.localScale.y, portFade.localScale.z);
			portFade.position += new Vector3(oldCenter - r.bounds.center.x, 0f, 0f);
		}
	}

	private static Transform FindDeep(Transform t, string name)
	{
		if (t.name == name)
		{
			return t;
		}
		foreach (Transform child in t)
		{
			Transform found = FindDeep(child, name);
			if (found != null)
			{
				return found;
			}
		}
		return null;
	}

	private void OnEnable()
	{
		chatButton.uiItem.OnClick += HandleOnChatClick;
		battleButton.uiItem.OnClick += HandleOnBattleClick;
		tradeButton.uiItem.OnClick += HandleOnTradeClick;
		exitButton.OnClick += HandleOnExitClick;
		exitButton.OnDown += HandleOnExitDown;
		exitButton.OnRelease += HandleOnExitRelease;
		buyButton.uiItem.OnClick += HandleOnBuyClick;
		travelButton.uiItem.OnClick += HandleOnTravelClick;
		shopButton.uiItem.OnClick += HandleOnShopClick;
	}

	private void OnDisable()
	{
		chatButton.uiItem.OnClick -= HandleOnChatClick;
		battleButton.uiItem.OnClick -= HandleOnBattleClick;
		tradeButton.uiItem.OnClick -= HandleOnTradeClick;
		buyButton.uiItem.OnClick -= HandleOnBuyClick;
		travelButton.uiItem.OnClick -= HandleOnTravelClick;
		exitButton.OnClick -= HandleOnExitClick;
		exitButton.OnDown -= HandleOnExitDown;
		exitButton.OnRelease -= HandleOnExitRelease;
		shopButton.uiItem.OnClick -= HandleOnShopClick;
		backing.localPosition = backingHomePosition;
		leftCharacter.transform.localPosition = leftCharacterHomePosition;
		rightCharacter.transform.localPosition = rightCharacterHomePosition;
		chatButton.transform.localPosition = chatButtonHomePosition;
		battleButton.transform.localPosition = battleButtonHomePosition;
		tradeButton.transform.localPosition = tradeButtonHomePosition;
		exitButton.transform.localPosition = exitButtonHomePosition;
	}

	private void OnDestroy()
	{
		_conversation = null;
		foreach (KeyValuePair<CharacterName, tk2dSpriteCollectionData> characterSpriteCollection in characterSpriteCollections)
		{
			if (characterSpriteCollection.Key != CharacterName.Robin && characterSpriteCollection.Key != CharacterName.DogRobin && characterSpriteCollection.Key != CharacterName.MrChibiTournament)
			{
				if (CityController.instance != null)
				{
					CityController.instance.HandleUnloadSpriteCollection(characterSpriteCollection.Value);
				}
				else
				{
					characterSpriteCollection.Value.UnloadTextures();
					characterSpriteCollection.Value.ResetPlatformData();
				}
			}
		}
		BeginBattle__BackingField = null;
		_treeInstance = null;
		if (GFAudioManager.instance.GetAudioSourceById("printText") != null)
		{
			GFAudioManager.instance.StopById("printText");
		}
	}

	[DebuggerHidden]
	private IEnumerator ExtraWaitTimeForConvo(Conversation conversation)
	{
		if (conversation != null)
		{
			if (conversation.name.Equals("CONVO_CLAM_AQUAMANREVEAL"))
			{
				yield return new WaitForSeconds(1.2f);
			}
			if (conversation.name.Equals("CONVO_HoodedHood_afterpetstore"))
			{
				yield return StartCoroutine(CityController.instance.StartCreateHoodedHoodRoutine(conversation.name));
			}
			if (conversation.name.Equals("CONVO_HOOD_AFTER2NDTOURNY1"))
			{
				yield return StartCoroutine(CityController.instance.StartCreateHoodedHoodRoutine(conversation.name));
			}
			if (conversation.name.Equals("CONVO_HOOD_AFTER3RDTOURNY"))
			{
				yield return StartCoroutine(CityController.instance.StartCreateHoodedHoodRoutine(conversation.name));
			}
			if (conversation.name.Equals("CONVO_HOOD_AFTERJAIL"))
			{
				yield return StartCoroutine(CityController.instance.StartCreateHoodedHoodRoutine(conversation.name));
			}
		}
		yield return new WaitForEndOfFrame();
	}

	[DebuggerHidden]
	private IEnumerator EntranceSequence(float forceWaitTime = -1f, bool immediateChat = false, Conversation conversation = null)
	{
		exitButton.enabled = false;
		battleButton.uiItem.enabled = false;
		CheckActiveMissions();
		if (didSignRavenCard)
		{
			exitButton.gameObject.SetActive(false);
			battleButton.gameObject.SetActive(false);
			chatButton.gameObject.SetActive(false);
			travelButton.gameObject.SetActive(false);
			shopButton.gameObject.SetActive(false);
		}
		if (conversation != null)
		{
			CheckLeftRightCharacters(conversation);
		}
		else
		{
			leftCharacter.gameObject.SetActive(true);
			rightCharacter.gameObject.SetActive(true);
		}
		animator.Play("Outro", 0, 1f);
		while (LoadingScreenCover.isLoading || !LoadingScreenCover.allowInit)
		{
			yield return new WaitForEndOfFrame();
		}
		yield return StartCoroutine(ExtraWaitTimeForConvo(conversation));
		animator.Play("Intro", 0, 0f);
		yield return new WaitForEndOfFrame();
		bool hasFirstMessage = false;
		if (!immediateChat && _cityNPC != null && _cityNPC.npcData.Count > 0 && _cityNPC.npcData[0].firstMessage.Count > 0)
		{
			hasFirstMessage = true;
			forceWaitTime = 1f;
		}
		if (forceWaitTime >= 0f)
		{
			yield return new WaitForSeconds(forceWaitTime);
		}
		else
		{
			while (animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
			{
				yield return null;
			}
		}
		if (!didSignRavenCard)
		{
			bool showLevel = true;
			if (_cityNPC != null && _cityNPC.npcData != null && _cityNPC.npcData.Count > 0 && (_cityNPC.npcData[0].figures.Count == 0 || Player.instance.HasDefeatedNPC(_cityNPC.Guid)))
			{
				battleButton.uiItem.enabled = false;
				showLevel = false;
			}
			if (showLevel)
			{
				battleButton.uiItem.enabled = true;
				if (_cityNPC != null && _cityNPC.npcData != null)
				{
					List<TournamentRoundFigureData> figures = _cityNPC.npcData[0].figures;
					int num = 1;
					for (int i = 0; i < Player.instance.activeParty.Count; i++)
					{
						if (Player.instance.activeParty[i].level > num)
						{
							num = Player.instance.activeParty[i].level;
						}
					}
					int num2 = 1;
					for (int j = 0; j < figures.Count; j++)
					{
						if (figures[j].level > num2)
						{
							num2 = figures[j].level;
						}
					}
					if (num2 >= num + 3 || _cityNPC.character == CharacterName.SantaClaus || _cityNPC.character == CharacterName.Speedy || _cityNPC.character == CharacterName.BwanaBeast || _cityNPC.character == CharacterName.Trigon)
					{
						highLevelIcon.SetActive(true);
						highLevelTxt.text = "LVL <size=15>" + num2 + "</size>";
					}
				}
			}
			if (hasFirstMessage)
			{
				int index = UnityEngine.Random.Range(0, _cityNPC.npcData[0].firstMessage.Count);
				CheckLeftRightCharacters(_cityNPC.npcData[0].firstMessage[index]);
				StartCoroutine(PlayConversation(_cityNPC.npcData[0].firstMessage[index], false));
			}
			exitButton.enabled = true;
			yield break;
		}
		string[] interventionMsgs = new string[3] { "CONVO_INTERVENTIONMSG1", "CONVO_INTERVENTIONMSG2", "CONVO_INTERVENTIONMSG3" };
		int randomMsg = UnityEngine.Random.Range(0, interventionMsgs.Length);
		Conversation interventionConvo = (Conversation)Resources.Load("Data/Conversations/" + interventionMsgs[randomMsg]);
		yield return StartCoroutine(PlayConversation(interventionConvo, false));
		conversationPlaying = false;
		yield return StartCoroutine(ExitSequence());
	}

	private tk2dSpriteCollectionData GetSpriteCollectionDataForCharacter(CharacterName character)
	{
		tk2dSpriteCollectionData value = null;
		characterSpriteCollections.TryGetValue(character, out value);
		if (!(value != null))
		{
			value = GameManager.instance.npcDatabase.GetNPCDefByType(character).dialogueSpriteCollection;
			if (!characterSpriteCollections.ContainsKey(character))
			{
				characterSpriteCollections.Add(character, value);
			}
		}
		return value;
	}

	public void Init(Camera camera, CityNPC cityNPC)
	{
		_treeInstance = this;
		int count = cameraAnchors.Count;
		for (int i = 0; i < count; i++)
		{
			cameraAnchors[i].AnchorCamera = camera;
		}
		_cityNPC = cityNPC;
		if (CityController.instance != null)
		{
			CityController.instance.StopAllCityVO();
		}
		if (CityCharacter.RobinType == CharacterName.DogRobin)
		{
			leftCharacter.bodySprite.SetSprite(GetSpriteCollectionDataForCharacter(CharacterName.DogRobin), "TTG_gui_robin_dog");
		}
		else
		{
			leftCharacter.bodySprite.SetSprite(GetSpriteCollectionDataForCharacter(CharacterName.Robin), "TTG_gui_robin");
		}
		if (cityNPC.conversation != null && cityNPC.conversation.assignInitialFaces)
		{
			leftCharacter.character = cityNPC.conversation.initialLeftCharacter;
			string initialLeftBodySpriteName = cityNPC.conversation.initialLeftBodySpriteName;
			if (leftCharacter.character == CharacterName.Robin)
			{
				leftCharacter.character = CityCharacter.RobinType;
			}
			string text = (leftCharacter.character == CharacterName.Robin) ? "TTG_gui_robin" : ((leftCharacter.character == CharacterName.DogRobin) ? "TTG_gui_robin_dog" : initialLeftBodySpriteName);
			rightCharacter.character = cityNPC.conversation.initialRightCharacter;
			if (leftCharacter.character != CharacterName.None && !string.IsNullOrEmpty(text))
			{
				leftCharacter.bodySprite.SetSprite(GetSpriteCollectionDataForCharacter(leftCharacter.character), text);
				leftCharacter.faceSprite.SetSprite(GetSpriteCollectionDataForCharacter(leftCharacter.character), cityNPC.conversation.initialLeftFaceSpriteName);
			}
			if (rightCharacter.character != CharacterName.None && !string.IsNullOrEmpty(cityNPC.conversation.initialRightBodySpriteName))
			{
				rightCharacter.bodySprite.SetSprite(GetSpriteCollectionDataForCharacter(cityNPC.conversation.initialRightCharacter), cityNPC.conversation.initialRightBodySpriteName);
			}
			if (string.IsNullOrEmpty(cityNPC.conversation.initialRightFaceSpriteName) || cityNPC.conversation.initialRightCharacter == CharacterName.None)
			{
				rightCharacter.faceSprite.gameObject.SetActive(false);
			}
			else
			{
				rightCharacter.faceSprite.SetSprite(GetSpriteCollectionDataForCharacter(cityNPC.conversation.initialRightCharacter), cityNPC.conversation.initialRightFaceSpriteName);
			}
		}
		else
		{
			NPCDefinition nPCDefByType = GameManager.instance.npcDatabase.GetNPCDefByType(cityNPC.character);
			rightCharacter.bodySprite.SetSprite(GetSpriteCollectionDataForCharacter(cityNPC.character), nPCDefByType.conversationBodySprite);
			if (nPCDefByType.conversationFaces.Count != 0)
			{
				rightCharacter.faceSprite.SetSprite(GetSpriteCollectionDataForCharacter(cityNPC.character), nPCDefByType.conversationFaces[0].spriteName);
			}
			else
			{
				rightCharacter.faceSprite.gameObject.SetActive(false);
			}
		}
		StartCoroutine(EntranceSequence(-1f, false, null));
		if (cityNPC.conversation != null)
		{
			chatButton.Enable();
			if (cityNPC.conversation.missionUID > -1)
			{
				MissionData missionData = Player.instance.GetMissionData(cityNPC.conversation.missionUID);
				MissionType type = GameManager.instance.communicatorDatabase.GetMission(cityNPC.conversation.missionUID).type;
				missionStar.gameObject.SetActive(missionData == null && type == MissionType.Side);
			}
			if (cityNPC.character == CharacterName.IceCreamStand)
			{
				chatButton.gameObject.SetActive(false);
				buyButton.gameObject.SetActive(true);
				CityController.instance.dialogueWalletGUI.gameObject.SetActive(true);
				int num = SaveUtility.GetInt("Game_IceCreamCones");
				if (num >= 2)
				{
					SaveUtility.SetInt("Game_IceCreamCones", 1, true);
					buyButton.Disable();
				}
				else if (num < 0)
				{
					SaveUtility.SetInt("Game_IceCreamCones", 0, true);
				}
				else if (num == 1)
				{
					buyButton.Disable();
				}
			}
			if (cityNPC.character == CharacterName.Aquaman)
			{
				chatButton.gameObject.SetActive(false);
				travelButton.gameObject.SetActive(true);
			}
			if (cityNPC.character == CharacterName.StickyJoe)
			{
				battleButton.gameObject.SetActive(false);
				shopButton.gameObject.SetActive(true);
			}
		}
		else
		{
			missionStar.gameObject.SetActive(false);
			chatButton.Disable();
		}
		if (cityNPC.conversation == null)
		{
			chatButton.Disable();
		}
		if (cityNPC.npcData != null && cityNPC.npcData.Count > 0 && cityNPC.npcData[0].figures.Count == 0)
		{
			battleButton.Disable();
		}
		if (Player.instance.HasDefeatedNPC(cityNPC.Guid))
		{
			battleButton.Disable();
		}
	}

	public void Init(Camera camera, Conversation conversation, bool showExitButton = true, CityNPC npc = null, bool skipEntrance = false)
	{
		_treeInstance = this;
		int count = cameraAnchors.Count;
		for (int i = 0; i < count; i++)
		{
			cameraAnchors[i].AnchorCamera = camera;
		}
		if (conversation != null && (conversation.completesMissionUID > -1 || conversation.missionUID > -1))
		{
			showExitButton = false;
		}
		exitButton.gameObject.SetActive(showExitButton);
		battleButton.gameObject.SetActive(false);
		chatButton.gameObject.SetActive(false);
		tradeButton.gameObject.SetActive(false);
		if (CityController.instance != null)
		{
			CityController.instance.StopAllCityVO();
		}
		if (CityCharacter.RobinType == CharacterName.DogRobin)
		{
			leftCharacter.bodySprite.SetSprite(GetSpriteCollectionDataForCharacter(CharacterName.DogRobin), "TTG_gui_robin_dog");
		}
		else
		{
			leftCharacter.bodySprite.SetSprite(GetSpriteCollectionDataForCharacter(CharacterName.Robin), "TTG_gui_robin");
		}
		if (!conversation.assignInitialFaces)
		{
			rightCharacter.bodySprite.SetSprite(GetSpriteCollectionDataForCharacter(rightCharacter.character), conversation.items[0].bodySpriteName);
			if (string.IsNullOrEmpty(conversation.items[0].faceSpriteName))
			{
				rightCharacter.faceSprite.gameObject.SetActive(false);
			}
			else
			{
				rightCharacter.faceSprite.SetSprite(GetSpriteCollectionDataForCharacter(rightCharacter.character), conversation.items[0].faceSpriteName);
			}
		}
		else
		{
			leftCharacter.character = conversation.initialLeftCharacter;
			rightCharacter.character = conversation.initialRightCharacter;
			string initialLeftBodySpriteName = conversation.initialLeftBodySpriteName;
			if (leftCharacter.character == CharacterName.Robin)
			{
				leftCharacter.character = CityCharacter.RobinType;
			}
			string text = (leftCharacter.character == CharacterName.Robin) ? "TTG_gui_robin" : ((leftCharacter.character == CharacterName.DogRobin) ? "TTG_gui_robin_dog" : initialLeftBodySpriteName);
			if (leftCharacter.character != CharacterName.None && !string.IsNullOrEmpty(text))
			{
				leftCharacter.bodySprite.SetSprite(GetSpriteCollectionDataForCharacter(leftCharacter.character), text);
				leftCharacter.faceSprite.SetSprite(GetSpriteCollectionDataForCharacter(leftCharacter.character), conversation.initialLeftFaceSpriteName);
			}
			if (rightCharacter.character != CharacterName.None)
			{
				rightCharacter.bodySprite.SetSprite(GetSpriteCollectionDataForCharacter(rightCharacter.character), conversation.initialRightBodySpriteName);
				rightCharacter.faceSprite.SetSprite(GetSpriteCollectionDataForCharacter(rightCharacter.character), conversation.initialRightFaceSpriteName);
			}
		}
		StartCoroutine(ImmediateChat(conversation, npc, skipEntrance));
	}

	[DebuggerHidden]
	private IEnumerator ImmediateChat(Conversation conversation, CityNPC npc = null, bool skipEntrance = false)
	{
		_cityNPC = npc;
		CheckLeftRightCharacters(conversation);
		if (!skipEntrance)
		{
			Coroutine entrance = StartCoroutine(EntranceSequence(1f, true, conversation));
			yield return entrance;
		}
		yield return StartCoroutine(PlayConversation(conversation, false));
		conversationPlaying = false;
		if (!conversationExiting)
		{
			yield return StartCoroutine(ExitSequence());
		}
	}

	[DebuggerHidden]
	public IEnumerator BringInCharacters(Conversation conversation)
	{
		_cityNPC = null;
		exitButton.gameObject.SetActive(false);
		battleButton.gameObject.SetActive(false);
		chatButton.gameObject.SetActive(false);
		tradeButton.gameObject.SetActive(false);
		Coroutine entrance = StartCoroutine(EntranceSequence(1f, true, conversation));
		CheckLeftRightCharacters(conversation);
		yield return entrance;
		conversationPlaying = false;
	}

	private void CheckLeftRightCharacters(Conversation conversation)
	{
		bool flag = false;
		for (int i = 0; i < conversation.items.Count; i++)
		{
			ConversationItem conversationItem = conversation.items[i];
			if (!flag && conversation.items[i].position == AvatarPosition.Right)
			{
				rightCharacter.character = conversation.items[i].character;
				rightCharacter.bodySprite.SetSprite(GetSpriteCollectionDataForCharacter(conversation.items[i].character), conversation.items[i].bodySpriteName);
				if (string.IsNullOrEmpty(conversation.items[i].faceSpriteName))
				{
					rightCharacter.faceSprite.gameObject.SetActive(false);
				}
				else
				{
					rightCharacter.faceSprite.SetSprite(GetSpriteCollectionDataForCharacter(conversation.items[i].character), conversation.items[i].faceSpriteName);
				}
				flag = true;
			}
		}
		leftCharacter.gameObject.SetActive(true);
		if (CityCharacter.RobinType == CharacterName.DogRobin)
		{
			leftCharacter.bodySprite.SetSprite(GetSpriteCollectionDataForCharacter(CharacterName.DogRobin), "TTG_gui_robin_dog");
		}
		else
		{
			leftCharacter.bodySprite.SetSprite(GetSpriteCollectionDataForCharacter(CharacterName.Robin), "TTG_gui_robin");
		}
		if (conversation.assignInitialFaces && conversation.initialLeftCharacter == CharacterName.None)
		{
			leftCharacter.gameObject.SetActive(false);
		}
		rightCharacter.gameObject.SetActive(flag);
	}

	private void HandleOnChatClick()
	{
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_gui_button_press", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		if (_cityNPC != null && _cityNPC.conversation != null && !conversationPlaying)
		{
			StartCoroutine(PlayConversation(_cityNPC.conversation, false));
		}
	}

	private void HandleOnBattleClick()
	{
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_gui_button_press", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		if (Player.instance.HasDefeatedNPC(_cityNPC.Guid) && _cityNPC.conversationDefeated != null)
		{
			StartCoroutine(PlayConversation(_cityNPC.conversationDefeated, false));
			return;
		}
		if (_cityNPC != null && _cityNPC.activeNPCData != null && _cityNPC.activeNPCData.requiresBattleCondition && !conversationPlaying)
		{
			List<Character> activeParty = Player.instance.activeParty;
			List<int> list = new List<int>();
			int num = 0;
			for (int i = 0; i < _cityNPC.activeNPCData.battleConditions.Count; i++)
			{
				NPCBattleCondition nPCBattleCondition = _cityNPC.activeNPCData.battleConditions[i];
				for (int j = 0; j < activeParty.Count; j++)
				{
					if (list.Contains(j))
					{
						continue;
					}
					Character character = activeParty[j];
					if (nPCBattleCondition.type == NPCBattleConditionType.MinLevel && character.level >= nPCBattleCondition.amount)
					{
						num++;
						list.Add(j);
					}
					if (nPCBattleCondition.type == NPCBattleConditionType.GoldAbility && character.shinyRank >= nPCBattleCondition.amount)
					{
						num++;
						list.Add(j);
					}
					if (nPCBattleCondition.type == NPCBattleConditionType.Character)
					{
						CharacterDefinition characterDefinition = GameManager.instance.characterDatabase.GetCharacter(nPCBattleCondition.uid);
						GameManager.instance.characterDatabase.GetCharacter(nPCBattleCondition.uid);
						if (character.characterDefinition.characterName.ToLower().Contains(characterDefinition.characterName.ToLower()))
						{
							num++;
							list.Add(j);
						}
					}
					if (nPCBattleCondition.type == NPCBattleConditionType.IsVillainFigure && character.characterDefinition.isVillainFigure)
					{
						num++;
						list.Add(j);
					}
					if (nPCBattleCondition.type == NPCBattleConditionType.Is80sFigure && character.characterDefinition.is80sFigure)
					{
						num++;
						list.Add(j);
					}
				}
			}
			if (num < _cityNPC.activeNPCData.battleConditions.Count)
			{
				if (_cityNPC.activeNPCData.alternateConversation != null)
				{
					StartCoroutine(PlayConversation(_cityNPC.activeNPCData.alternateConversation, false));
				}
				else
				{
					UnityEngine.Debug.LogError("Assign an alternate conversation!");
				}
				return;
			}
		}
		if (_cityNPC != null && _cityNPC.activeNPCData != null && _cityNPC.activeNPCData.preBattleConversations.Count > 0)
		{
			foreach (DialogueBubble activeBubble in activeBubbles)
			{
				if (activeBubble != null)
				{
					UnityEngine.Object.Destroy(activeBubble.gameObject);
				}
			}
			activeBubbles.Clear();
			int index = UnityEngine.Random.Range(0, _cityNPC.activeNPCData.preBattleConversations.Count);
			Conversation conversation = _cityNPC.activeNPCData.preBattleConversations[index];
			if (conversation.triggersBattle)
			{
				StartCoroutine(PlayConversation(conversation, false));
			}
			else
			{
				StartCoroutine(PlayConvoAndTriggerBattle(conversation));
			}
		}
		else if (BeginBattle__BackingField != null)
		{
			BeginBattle__BackingField(_cityNPC);
		}
	}

	[DebuggerHidden]
	private IEnumerator PlayConvoAndTriggerBattle(Conversation conversation)
	{
		yield return StartCoroutine(PlayConversation(conversation, false));
		HandleOnExitClick();
		if (!animator.IsName("Outro"))
		{
			animator.Play("Outro", 0, 0f);
			yield return new WaitForEndOfFrame();
			while (animator.NormalizedTime() < 0.98f)
			{
				yield return new WaitForEndOfFrame();
			}
		}
		if (BeginBattle__BackingField != null)
		{
			BeginBattle__BackingField(_cityNPC);
		}
	}

	private void HandleOnBuyClick()
	{
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_gui_button_press", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		if (Player.instance.currency >= 200)
		{
			CityController.instance.dialogueWalletGUI.BumpAmount(-200);
			Player.instance.RemoveCurrency(200);
			Player.instance.AddToKeyTotal("Game_IceCreamCones");
			buyButton.Disable();
			if (_cityNPC != null && _cityNPC.conversation != null && !conversationPlaying)
			{
				StartCoroutine(PlayConversation(_cityNPC.conversation, false));
			}
		}
	}

	private void HandleOnTravelClick()
	{
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_gui_button_press", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		if (_cityNPC != null && _cityNPC.conversation != null && !conversationPlaying)
		{
			StartCoroutine(PlayConversation(_cityNPC.conversation, false));
		}
	}

	private void HandleOnShopClick()
	{
		ShopDefinition shopDefByType = GameManager.instance.shopDatabase.GetShopDefByType(ShopType.StickyJoe);
		ShopController.shopDef = shopDefByType;
		int newsFlashUID = -1;
		for (int i = 0; i < shopDefByType.newsFlashes.Count; i++)
		{
			if (CityController.instance.communicator.IsActiveNewsFlash(shopDefByType.newsFlashes[i]))
			{
				newsFlashUID = shopDefByType.newsFlashes[i];
			}
		}
		ShopController.inventory = shopDefByType.defaultInventory;
		ShopController.newsFlashUID = newsFlashUID;
		ShopController.isFlashSaleShop = false;
		LoadingScreenCover.LoadScene("ShopTest", true, null);
		conversationPlaying = false;
		if (_cityNPC != null && _cityNPC.character == CharacterName.IceCreamStand)
		{
			CityController.instance.dialogueWalletGUI.gameObject.SetActive(false);
		}
		foreach (DialogueBubble activeBubble in activeBubbles)
		{
			if (activeBubble != null)
			{
				UnityEngine.Object.Destroy(activeBubble.gameObject);
			}
		}
		if (GFAudioManager.instance.GetAudioSourceById("printText") != null)
		{
			GFAudioManager.instance.StopById("printText");
		}
		StartCoroutine("PlayOutroAndDestroy");
	}

	private void HandleOnTradeClick()
	{
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_gui_button_press", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
	}

	private void HandleOnExitClick()
	{
		conversationPlaying = false;
		if (_cityNPC != null && _cityNPC.character == CharacterName.IceCreamStand)
		{
			CityController.instance.dialogueWalletGUI.gameObject.SetActive(false);
		}
		foreach (DialogueBubble activeBubble in activeBubbles)
		{
			if (activeBubble != null)
			{
				UnityEngine.Object.Destroy(activeBubble.gameObject);
			}
		}
		if (GFAudioManager.instance.GetAudioSourceById("printText") != null)
		{
			GFAudioManager.instance.StopById("printText");
		}
		StartCoroutine("PlayOutroAndDestroy");
	}

	private void HandleOnExitDown()
	{
		exitButtonDown = true;
	}

	private void HandleOnExitRelease()
	{
		exitButtonDown = false;
	}

	private void HandleOnExitClickWithMission()
	{
		conversationPlaying = false;
		foreach (DialogueBubble activeBubble in activeBubbles)
		{
			UnityEngine.Object.Destroy(activeBubble.gameObject);
		}
		if (GFAudioManager.instance.GetAudioSourceById("printText") != null)
		{
			GFAudioManager.instance.StopById("printText");
		}
		StopCoroutine("PlayOutroAndDestroy");
		StartCoroutine("PlayOutroAndDestroyWithMission");
	}

	[DebuggerHidden]
	private IEnumerator PlayOutroAndDestroyWithMission()
	{
		conversationExiting = true;
		int missionUID = _conversation.missionUID;
		chatButton.isEnabled = false;
		battleButton.isEnabled = false;
		if (!animator.IsName("Outro"))
		{
			animator.Play("Outro", 0, 0f);
			yield return new WaitForEndOfFrame();
			while (animator.NormalizedTime() < 0.98f)
			{
				yield return new WaitForEndOfFrame();
			}
		}
		if (_conversation.triggersBattle && _cityNPC != null)
		{
			CityController.instance.DialogueBattleTriggered(_cityNPC);
		}
		yield return null;
		Player.instance.AddDialogueMission(missionUID);
		UnityEngine.Object.Destroy(base.gameObject, 0.01f);
	}

	[DebuggerHidden]
	private IEnumerator PlayOutroAndDestroy()
	{
		conversationExiting = true;
		if (animator.IsName("Outro"))
		{
			yield return new WaitForEndOfFrame();
		}
		else
		{
			animator.Play("Outro", 0, 0f);
			yield return new WaitForSeconds(1f);
		}
		if (_cityNPC != null)
		{
			string text = string.Empty;
			switch (_cityNPC.character)
			{
			case CharacterName.Cyborg:
				if (cyborgChatEndVO.Length > 0)
				{
					text = cyborgChatEndVO[UnityEngine.Random.Range(0, cyborgChatEndVO.Length)];
				}
				break;
			case CharacterName.BeastBoy:
				if (beastBoyChatEndVO.Length > 0)
				{
					text = beastBoyChatEndVO[UnityEngine.Random.Range(0, beastBoyChatEndVO.Length)];
				}
				break;
			case CharacterName.Raven:
				if (ravenChatEndVO.Length > 0)
				{
					text = ravenChatEndVO[UnityEngine.Random.Range(0, ravenChatEndVO.Length)];
				}
				break;
			case CharacterName.Starfire:
				if (starfireChatEndVO.Length > 0)
				{
					text = starfireChatEndVO[UnityEngine.Random.Range(0, starfireChatEndVO.Length)];
				}
				break;
			}
			if (!string.IsNullOrEmpty(text) && !GFAudioManager.instance.IsGroupPlaying(GFAudioManager.VOICEOVER_GROUP))
			{
				AudioSource voSource = GFAudioManager.instance.PlayClipFromResources("Audio/VO/" + text, GFAudioManager.VOICEOVER_GROUP, string.Empty, 1f, 0f, false, false);
				CityController.instance.RegisterCityVO(voSource);
			}
		}
		UnityEngine.Object.Destroy(base.gameObject, 0.01f);
	}

	[DebuggerHidden]
	public IEnumerator ExitSequenceDoNotDestroy()
	{
		conversationExiting = true;
		if (!animator.IsName("Outro"))
		{
			animator.Play("Outro", 0, 0f);
			yield return new WaitForEndOfFrame();
			while (animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
			{
				yield return null;
			}
		}
		yield return new WaitForEndOfFrame();
		conversationExiting = false;
		base.gameObject.SetActive(false);
	}

	[DebuggerHidden]
	private IEnumerator ExitSequence()
	{
		conversationExiting = true;
		if (!animator.IsName("Outro"))
		{
			animator.Play("Outro", 0, 0f);
			yield return new WaitForEndOfFrame();
			while (animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
			{
				yield return null;
			}
		}
		yield return new WaitForEndOfFrame();
		if (didSignRavenCard)
		{
			didSignRavenCard = false;
			CommunicatorManager.instance.UpdateMissionWithTargetMessage("SignRavenCard", 1);
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	public void ResetObject()
	{
		leftCharacter.gameObject.SetActive(true);
		rightCharacter.gameObject.SetActive(true);
		backing.gameObject.SetActive(true);
		leftCharacter.faceSprite.gameObject.SetActive(true);
		rightCharacter.faceSprite.gameObject.SetActive(true);
	}

	private void TrackPlayedConversation(string conversationName)
	{
		if (conversationName.Equals("CONVO_PetStoreSign_part1"))
		{
			SaveUtility.SetInt(conversationName, 1, false);
		}
		if (conversationName.Equals("CONVO_SHADYTOURNYLOCKED"))
		{
			SaveUtility.SetInt(conversationName, 1, false);
		}
		if (conversationName.Equals("CONVO_STICKYJOE_AFTERTOURNAMENT"))
		{
			SaveUtility.SetInt(conversationName, 1, false);
		}
	}

	[DebuggerHidden]
	public IEnumerator PlayConversation(Conversation conversation, bool isFirstMessage = false)
	{
		TrackPlayedConversation(conversation.name);
		_conversation = conversation;
		conversationPlaying = true;
		conversationExiting = false;
		battleButton.Disable();
		chatButton.isEnabled = false;
		curIndex = 0;
		nextItem = (_conversation.items.Count < 1) ? null : _conversation.items[curIndex];
		while (nextItem != null)
		{
			yield return StartCoroutine(ProcessConversationItem(nextItem));
		}
		while (activeBubbles.Count >= 1)
		{
			StartCoroutine(RemoveBubble(activeBubbles[activeBubbles.Count - 1]));
			activeBubbles.RemoveAt(activeBubbles.Count - 1);
		}
		float waitLength = 0f;
		curChoice = null;
		activeBubbles.Clear();
		conversationHistory.Clear();
		conversationPlaying = false;
		if (_cityNPC != null && _cityNPC.npcData != null && _cityNPC.npcData.Count > 0 && (_cityNPC.npcData[0].figures.Count == 0 || Player.instance.HasDefeatedNPC(_cityNPC.Guid)))
		{
			battleButton.Disable();
		}
		else
		{
			battleButton.Enable();
		}
		if (!conversationExiting)
		{
			chatButton.isEnabled = true;
		}
	}

	[DebuggerHidden]
	private IEnumerator ProcessConversationItem(ConversationItem item)
	{
		ConversationItemType type = item.type;
		if (type == ConversationItemType.Dialogue)
		{
			yield return StartCoroutine(ProcessDialogue(item));
		}
	}

	[DebuggerHidden]
	private IEnumerator ProcessDialogue(ConversationItem dialogue)
	{
		if (!conversationPlaying)
		{
			yield break;
		}
		DialogueCharacter dialogueCharacter;
		string characterIntroAnim;
		Vector3 bubbleStartPosition;
		bool isFlipped;
		if (dialogue.position == AvatarPosition.Left)
		{
			dialogueCharacter = leftCharacter;
			characterIntroAnim = DialogueCharacterAnim.DialogueTree_CharacterLeft_Intro.ToString();
			bubbleStartPosition = leftBubbleStart;
			isFlipped = true;
			if (!string.IsNullOrEmpty(dialogue.otherFaceSpriteName) && rightCharacter.character != CharacterName.None)
			{
				rightCharacter.faceSprite.SetSprite(GetSpriteCollectionDataForCharacter(rightCharacter.character), dialogue.otherFaceSpriteName);
			}
		}
		else
		{
			dialogueCharacter = rightCharacter;
			characterIntroAnim = DialogueCharacterAnim.DialogueTree_CharacterRight_Intro.ToString();
			bubbleStartPosition = rightBubbleStart;
			isFlipped = false;
			if (!string.IsNullOrEmpty(dialogue.otherFaceSpriteName))
			{
				leftCharacter.faceSprite.SetSprite(GetSpriteCollectionDataForCharacter(leftCharacter.character), dialogue.otherFaceSpriteName);
			}
		}
		bool isSwitching = false;
		if (dialogueCharacter.character != dialogue.character && (dialogue.position != AvatarPosition.Right || dialogueCharacter.character != CharacterName.Robin))
		{
			isSwitching = true;
		}
		if (CityCharacter.RobinType == CharacterName.DogRobin && dialogue.character == CharacterName.Robin)
		{
			isSwitching = false;
		}
		CharacterName previousCharacter = dialogueCharacter.character;
		dialogueCharacter.character = dialogue.character;
		DialogueBubble bubble = null;
		if (!string.IsNullOrEmpty(dialogue.message))
		{
			bubble = GetDialogueBubble();
			bubble.transform.localPosition = bubbleStartPosition;
			bubble.character = dialogue.character;
			if (!string.IsNullOrEmpty(dialogue.key))
			{
				dialogue.message = Language.Get(dialogue.key, "DIALOGUE");
			}
			if (dialogue.position == AvatarPosition.Right)
			{
				bubble.tailSprite.transform.localEulerAngles = new Vector3(0f, 180f, 0f);
			}
			bubble.SetText(dialogue.message);
			ShiftActiveBubbles(bubble.background.dimensions.y + 5f);
			bubble.gameObject.SetActive(false);
		}
		if (dialogueCharacter.gameObject.activeSelf)
		{
			if (isSwitching)
			{
				yield return StartCoroutine(SwitchCharacters(dialogueCharacter, dialogue, previousCharacter));
			}
			else
			{
				string bodySpriteName = dialogue.bodySpriteName;
				if (dialogueCharacter.character == CharacterName.Robin)
				{
					dialogueCharacter.character = CityCharacter.RobinType;
				}
				string spriteName = (dialogueCharacter.character == CharacterName.Robin) ? "TTG_gui_robin" : ((dialogueCharacter.character == CharacterName.DogRobin) ? "TTG_gui_robin_dog" : bodySpriteName);
				dialogueCharacter.bodySprite.SetSprite(GetSpriteCollectionDataForCharacter(dialogueCharacter.character), spriteName);
				dialogueCharacter.faceSprite.gameObject.SetActive(!string.IsNullOrEmpty(dialogue.faceSpriteName) && dialogueCharacter.faceSprite.SetSprite(GetSpriteCollectionDataForCharacter(dialogueCharacter.character), dialogue.faceSpriteName));
				Vector3 scale = dialogueCharacter.bodySprite.scale;
				Vector3 vector = (!dialogue.isPrismCreature) ? new Vector3(Mathf.Sign(scale.x), 1f, 1f) : new Vector3(Mathf.Sign(scale.x) * 2f, 2f, 1f);
				dialogueCharacter.faceSprite.scale = vector;
				dialogueCharacter.bodySprite.scale = vector;
			}
		}
		else
		{
			string bodySpriteName2 = dialogue.bodySpriteName;
			if (dialogueCharacter.character == CharacterName.Robin)
			{
				dialogueCharacter.character = CityCharacter.RobinType;
			}
			string spriteName2 = (dialogueCharacter.character == CharacterName.Robin) ? "TTG_gui_robin" : ((dialogueCharacter.character == CharacterName.DogRobin) ? "TTG_gui_robin_dog" : bodySpriteName2);
			dialogueCharacter.bodySprite.SetSprite(GetSpriteCollectionDataForCharacter(dialogueCharacter.character), spriteName2);
			dialogueCharacter.faceSprite.gameObject.SetActive(!string.IsNullOrEmpty(dialogue.faceSpriteName) && dialogueCharacter.faceSprite.SetSprite(GetSpriteCollectionDataForCharacter(dialogueCharacter.character), dialogue.faceSpriteName));
			Vector3 vector2 = new Vector3(Mathf.Sign(dialogueCharacter.bodySprite.scale.x), 1f, 1f);
			dialogueCharacter.faceSprite.scale = vector2;
			dialogueCharacter.bodySprite.scale = vector2;
			dialogueCharacter.gameObject.SetActive(true);
		}
		yield return StartCoroutine(CheckBeforeConversationItem(dialogue));
		if (!string.IsNullOrEmpty(dialogue.message))
		{
			if (!isSwitching)
			{
				yield return new WaitForSeconds(0.3f);
			}
			bubble.gameObject.SetActive(true);
			bubble.isFlipped = isFlipped;
			yield return new WaitForEndOfFrame();
			while (bubble.animator.IsPlaying())
			{
				yield return null;
			}
			bubble.animator.enabled = false;
			if (dialogue.clip != null)
			{
				GFAudioManager.instance.PlayClip(dialogue.clip, 1f, false, 0f, 128, GFAudioManager.VOICEOVER_GROUP, false);
			}
			yield return StartCoroutine(bubble.Print());
			activeBubbles.Insert(0, bubble);
			while (!PortPointer.MouseDown() || exitButtonDown)
			{
				yield return null;
			}
			if (dialogue.position == AvatarPosition.Left)
			{
				GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_dialogue_nextbubble1", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
			}
			else
			{
				GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_dialogue_nextbubble2", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
			}
		}
		yield return StartCoroutine(CheckForMissionItem(dialogue, dialogue.isEnd));
		if (!dialogue.isEnd)
		{
			curIndex++;
			nextItem = (curIndex < _conversation.items.Count) ? _conversation.items[curIndex] : null;
			yield break;
		}
		nextItem = null;
		if (_conversation.name.Equals("CONVO_ROBINRETURNSTODOUG") || _conversation.name.Equals("CONVO_CLAM_AQUAMANTRAVEL") || _conversation.name.Equals("CONVO_CLAM_AQUAMANREVEAL"))
		{
			bool isTravel = _conversation.name.Equals("CONVO_CLAM_AQUAMANTRAVEL") || _conversation.name.Equals("CONVO_CLAM_AQUAMANREVEAL");
			animator.Play("Outro", 0, 0f);
			foreach (DialogueBubble activeBubble in activeBubbles)
			{
				UnityEngine.Object.Destroy(activeBubble.gameObject);
			}
			activeBubbles.Clear();
			yield return new WaitForSeconds(0.8f);
			yield return StartCoroutine(CityController.instance.TravelToJailRoutine(!isTravel));
			if (isTravel && !_conversation.name.Equals("CONVO_CLAM_AQUAMANREVEAL"))
			{
				UnityEngine.Object.Destroy(base.gameObject, 0.01f);
			}
		}
		if (_conversation.name.Equals("CONVO_Cop_letsyoupass") || _conversation.name.Equals("CONVO_KINGOFTHEBEACH_CHATAFTERCROWN"))
		{
			animator.Play("Outro", 0, 0f);
			if (_cityNPC != null)
			{
				_cityNPC.CheckForMoveAfterConvo(_conversation.name, false);
			}
		}
		CheckCompletesMission();
		bool addsMission = CheckAddsMission();
		if (!addsMission && _conversation.triggersBattle && _cityNPC != null)
		{
			CityController.instance.DialogueBattleTriggered(_cityNPC);
		}
	}

	private void CheckCompletesMission()
	{
		if (_conversation.completesMissionUID > -1)
		{
			MissionData missionData = Player.instance.GetMissionData(_conversation.completesMissionUID);
			if (missionData != null)
			{
				int uid = missionData.uid;
				MissionType type = GameManager.instance.communicatorDatabase.GetMission(uid).type;
				Player.instance.CompleteMission(uid, type == MissionType.Story);
				if (type != MissionType.Story)
				{
					CityReward.instance.ShowRewardForMission(_conversation.completesMissionUID);
					HandleOnExitClick();
				}
			}
		}
		else
		{
			if (!(_cityNPC != null) || _cityNPC.activeNPCData == null)
			{
				return;
			}
			if (_cityNPC.activeNPCData.missionCompleteConversation == _conversation && _cityNPC.activeNPCData.initialConversation.missionUID > -1)
			{
				int missionUID = _cityNPC.activeNPCData.initialConversation.missionUID;
				if (Player.instance.GetMissionData(missionUID) != null)
				{
					CityReward.instance.ShowRewardForMission(missionUID);
					Player.instance.CollectMission(missionUID, true);
					HandleOnExitClick();
				}
			}
			else
			{
				if (!(_cityNPC.activeNPCData.missionCompleteConversation == _conversation))
				{
					return;
				}
				for (int i = 0; i < _cityNPC.activeNPCData.preBattleConversations.Count; i++)
				{
					if (_cityNPC.activeNPCData.preBattleConversations[i].missionUID > -1)
					{
						int missionUID2 = _cityNPC.activeNPCData.preBattleConversations[i].missionUID;
						if (Player.instance.GetMissionData(missionUID2) != null)
						{
							CityReward.instance.ShowRewardForMission(missionUID2);
							Player.instance.CollectMission(missionUID2, true);
							HandleOnExitClick();
							break;
						}
					}
				}
			}
		}
	}

	private bool CheckAddsMission()
	{
		if (_conversation.missionUID > -1)
		{
			MissionData missionData = Player.instance.GetMissionData(_conversation.missionUID);
			MissionCompletedData missionCompletedData = Player.instance.GetMissionCompletedData(_conversation.missionUID);
			if (missionData == null && missionCompletedData == null)
			{
				HandleOnExitClickWithMission();
				return true;
			}
			return false;
		}
		return false;
	}

	private void CheckActiveMissions()
	{
		if (CityController.instance == null || !(_cityNPC != null) || _cityNPC.character == CharacterName.Raven)
		{
			return;
		}
		MissionData missionData = Player.instance.GetMissionData(58);
		if (missionData != null && missionData.active && !missionData.completed)
		{
			if (SaveUtility.GetInt("INTERVENTION_" + _cityNPC.character.ToString()) == 0)
			{
				SaveUtility.SetInt("INTERVENTION_" + _cityNPC.character.ToString(), 1, false);
				didSignRavenCard = true;
			}
		}
	}

	[DebuggerHidden]
	private IEnumerator CheckBeforeConversationItem(ConversationItem dialogue)
	{
		if (_conversation.name.Equals("CONVO_HoodedHood_afterpetstore") && dialogue.id.Equals("item_12"))
		{
			StartCoroutine(CityController.instance.RemoveHoodedHoodCity(true));
		}
		if (_conversation.name.Equals("CONVO_HOOD_AFTER2NDTOURNY1") && dialogue.id.Equals("item_14"))
		{
			StartCoroutine(CityController.instance.RemoveHoodedHoodCity(true));
		}
		if (_conversation.name.Equals("CONVO_HOOD_AFTER3RDTOURNY") && dialogue.id.Equals("item_32"))
		{
			StartCoroutine(CityController.instance.RemoveHoodedHoodCity(true));
		}
		if (_conversation.name.Equals("CONVO_HOOD_AFTERJAIL_WALLBREAK") && dialogue.id.Equals("item_4"))
		{
			StartCoroutine(CityController.instance.RemoveHoodedHoodCity(true));
		}
		if (_conversation.name.Equals("CONVO_DogGuyIntro_part2") && dialogue.id.Equals("item_3"))
		{
			SaveUtility.SetInt("ROBIN_IS_DOGBIN", 1, true);
		}
		if (_conversation.name.Equals("CONVO_HoodedHood_afterpetstore") && dialogue.id.Equals("item_4"))
		{
			SaveUtility.SetInt("ROBIN_IS_DOGBIN", 0, true);
		}
		yield return null;
	}

	[DebuggerHidden]
	private IEnumerator CheckForMissionItem(ConversationItem dialogue, bool isEnd)
	{
		if (GameUI.instance == null)
		{
			yield break;
		}
		bool foundDialogueWithMissionItem = false;
		if (_conversation.name.Equals("CONVO_STICKYJOE_FIRSTMISSIONCOMPLETE") && dialogue.id.Equals("item_3"))
		{
			GameUI.instance.missionObject.SetActive(true);
			GameUI.instance.missionObjectAnimator.Play("MissionObjectItem_intro", 0, 0f);
			GameUI.instance.missionObjectSprite.SetSprite("icon_quest_hotdogkey");
			foundDialogueWithMissionItem = true;
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_questitem_appear", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
		if (_conversation.name.Equals("CONVO_STICKYJOE_AFTERTOURNAMENT") && dialogue.id.Equals("item_5"))
		{
			GameUI.instance.missionObject.SetActive(true);
			GameUI.instance.missionObjectAnimator.Play("MissionObjectItem_intro", 0, 0f);
			GameUI.instance.missionObjectSprite.SetSprite("icon_quest_beachcrown");
			foundDialogueWithMissionItem = true;
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_questitem_appear", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
		if (_conversation.name.Equals("CONVO_ROBIN_BOUGHTICECREAM") && dialogue.id.Equals("item_1"))
		{
			GameUI.instance.missionObject.SetActive(true);
			GameUI.instance.missionObjectAnimator.Play("MissionObjectItem_intro", 0, 0f);
			GameUI.instance.missionObjectSprite.SetSprite("icon_quest_icecreamcone");
			foundDialogueWithMissionItem = true;
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_questitem_appear", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
		if (_conversation.name.Equals("CONVO_DogGuyIntro_part2") && dialogue.id.Equals("item_2"))
		{
			GameUI.instance.missionObject.SetActive(true);
			GameUI.instance.missionObjectAnimator.Play("MissionObjectItem_intro", 0, 0f);
			GameUI.instance.missionObjectSprite.SetSprite("icon_quest_dogcostume");
			foundDialogueWithMissionItem = true;
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_questitem_appear", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
		if (_conversation.name.Equals("CONVO_ROBIN_EXITUPTOWNTOURNY") && dialogue.id.Equals("item_1"))
		{
			GameUI.instance.missionObject.SetActive(true);
			GameUI.instance.missionObjectAnimator.Play("MissionObjectItem_intro", 0, 0f);
			GameUI.instance.missionObjectSprite.SetSprite("icon_quest_pearl");
			foundDialogueWithMissionItem = true;
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_questitem_appear", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
		if (_conversation.name.Equals("CONVO_ROBINFINDSPILLOW") && dialogue.id.Equals("item_1"))
		{
			GameUI.instance.missionObject.SetActive(true);
			GameUI.instance.missionObjectAnimator.Play("MissionObjectItem_intro", 0, 0f);
			GameUI.instance.missionObjectSprite.SetSprite("icon_quest_pillow");
			foundDialogueWithMissionItem = true;
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_questitem_appear", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
		if (_conversation.name.Equals("CONVO_ROBIN_UPTOWNGATECODE"))
		{
			CommunicatorManager.instance.FireAnimationEvent("OpenUptownGateAnimation");
		}
		if (_conversation.name.Equals("CONVO_HOOD_AFTERJAIL") && isEnd)
		{
			CommunicatorManager.instance.FireAnimationEvent("JailWallExplodeAnimation");
		}
		if (_conversation.name.Equals("CONVO_CLAM_GIVEICECREAM") && isEnd)
		{
			Player.instance.RemoveFromKeyTotal("Game_IceCreamCones");
		}
		if ((_conversation.name.Equals("CONVO_GUYINLINE_MISSIONCOMPLETE") || _conversation.name.Equals("CONVO_GUYINLINE_PART2_COMPLETE")) && isEnd)
		{
			Player.instance.RemoveFromKeyTotal("Game_IceCreamCones");
		}
		if (_conversation.name.Equals("CONVO_HoodedHood_afterpetstore") && isEnd)
		{
			CommunicatorManager.instance.FireAnimationEvent("UnlockShadyDistrict");
		}
		if (_conversation.name.Equals("CONVO_STICKYJOE_AFTERTOURNAMENT") && isEnd)
		{
			CommunicatorManager.instance.FireAnimationEvent("UnlockBeachDistrict");
		}
		if (_conversation.name.Equals("CONVO_AQUALAD_ROBINAFTERTOURNY") && isEnd)
		{
			CommunicatorManager.instance.FireAnimationEvent("UnlockUptownDistrict");
		}
		if (_conversation.name.Equals("CONVO_GAMEEND") && dialogue.id.Equals("item_5"))
		{
			yield return StartCoroutine(CityController.instance.StartCreateHoodedHoodRoutine(_conversation.name));
		}
		if (_conversation.name.Equals("CONVO_GAMEEND") && isEnd)
		{
			CommunicatorManager.instance.FireAnimationEvent("RevealHoodedHood");
			CityController.instance.preventShowingGUIAfterDialogue = true;
		}
		if (foundDialogueWithMissionItem)
		{
			bool previouslyEnabled = exitButton.enabled;
			exitButton.enabled = false;
			while (activeBubbles.Count >= 1)
			{
				StartCoroutine(RemoveBubble(activeBubbles[activeBubbles.Count - 1]));
				activeBubbles.RemoveAt(activeBubbles.Count - 1);
			}
			while (GameUI.instance.missionObjectAnimator.NormalizedTime() < 0.8f)
			{
				yield return null;
			}
			while (!PortPointer.MouseDown())
			{
				yield return null;
			}
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_questitem_touch", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
			GameUI.instance.missionObjectAnimator.Play("MissionObjectItem_Outro", 0, 0f);
			yield return new WaitForEndOfFrame();
			while (GameUI.instance.missionObjectAnimator.NormalizedTime() < 0.9f)
			{
				yield return null;
			}
			GameUI.instance.missionObject.SetActive(false);
			yield return new WaitForEndOfFrame();
			exitButton.enabled = previouslyEnabled;
		}
		yield return new WaitForEndOfFrame();
	}

	private void ShiftActiveBubbles(float shiftAmount)
	{
		for (int num = activeBubbles.Count - 1; num > -1; num--)
		{
			DialogueBubble dialogueBubble = activeBubbles[num];
			if (num + 1 == maxBubbles)
			{
				StartCoroutine(RemoveBubble(dialogueBubble));
				activeBubbles.RemoveAt(num);
				continue;
			}
			Vector3 localPosition = dialogueBubble.transform.localPosition;
			float num2 = localPosition.x;
			if (num == 0)
			{
				StartCoroutine(activeBubbles[0].StartMoveUp());
				num2 += ((num2 >= 0f) ? 2f : (-2f));
			}
			activeBubbles[num].transform.DOLocalMove(new Vector3(num2, localPosition.y + shiftAmount, localPosition.z), 0.4f, false).SetEase(Ease.InOutBack);
			activeBubbles[num].transform.DOScale(new Vector3(0.92f, 0.92f, 1f), 0.4f).SetEase(Ease.InOutBack);
		}
	}

	[DebuggerHidden]
	private IEnumerator SwitchCharacters(DialogueCharacter dialogueCharacter, ConversationItem newCharacter, CharacterName previousCharacter)
	{
		animator.enabled = false;
		bool sameCharacter = previousCharacter == newCharacter.character;
		float directionX = (dialogueCharacter == leftCharacter) ? (-1f) : 1f;
		if (!sameCharacter)
		{
			dialogueCharacter.transform.DOLocalMove(new Vector3(directionX * 400f, dialogueCharacter.transform.localPosition.y, dialogueCharacter.transform.localPosition.z), 0.3f, false).SetEase(Ease.OutSine);
			yield return new WaitForSeconds(0.3f);
		}
		UnityEngine.Debug.Log(string.Format("Face Sprite Name: {0}", newCharacter.faceSpriteName));
		if (newCharacter.character == CharacterName.None)
		{
			dialogueCharacter.bodySprite.gameObject.SetActive(false);
			dialogueCharacter.faceSprite.gameObject.SetActive(false);
		}
		else
		{
			dialogueCharacter.bodySprite.gameObject.SetActive(true);
			dialogueCharacter.faceSprite.gameObject.SetActive(true);
			dialogueCharacter.bodySprite.SetSprite(GetSpriteCollectionDataForCharacter(dialogueCharacter.character), newCharacter.bodySpriteName);
			dialogueCharacter.faceSprite.gameObject.SetActive(!string.IsNullOrEmpty(newCharacter.faceSpriteName) && dialogueCharacter.faceSprite.SetSprite(GetSpriteCollectionDataForCharacter(dialogueCharacter.character), newCharacter.faceSpriteName));
		}
		Vector3 characterScale = new Vector3(Mathf.Sign(dialogueCharacter.bodySprite.scale.x), 1f, 1f);
		dialogueCharacter.faceSprite.scale = characterScale;
		dialogueCharacter.bodySprite.scale = characterScale;
		if (!sameCharacter)
		{
			dialogueCharacter.transform.DOLocalMove(new Vector3(directionX * 138f, dialogueCharacter.transform.localPosition.y, dialogueCharacter.transform.localPosition.z), 0.3f, false).SetEase(Ease.OutSine);
			yield return new WaitForSeconds(0.3f);
		}
		yield return new WaitForEndOfFrame();
		animator.enabled = true;
	}

	[DebuggerHidden]
	private IEnumerator RemoveBubble(DialogueBubble bubble)
	{
		if (bubble != null)
		{
			ReturnDialogueBubble(bubble);
		}
		yield break;
	}

	private void ReturnDialogueBubble(DialogueBubble bubble)
	{
		if (bubble.gameObject != null)
		{
			bubble.gameObject.SetActive(false);
			UnityEngine.Object.Destroy(bubble.gameObject);
		}
	}

	private DialogueBubble GetDialogueBubble()
	{
		DialogueBubble dialogueBubble;
		if (_bubblePool.Count < 1)
		{
			bubblePrefab.SetActive(true);
			dialogueBubble = UnityEngine.Object.Instantiate(bubblePrefab).GetComponent<DialogueBubble>();
			dialogueBubble.transform.parent = holder;
			bubblePrefab.SetActive(false);
		}
		else
		{
			dialogueBubble = _bubblePool[_bubblePool.Count - 1];
			_bubblePool.RemoveAt(_bubblePool.Count - 1);
		}
		return dialogueBubble;
	}
}
