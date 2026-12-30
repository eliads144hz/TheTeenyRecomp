using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class ShopController : MonoBehaviour
{
	public static ShopController instance;

	public static ShopInventory inventory;

	public static int newsFlashUID = -1;

	public static ShopType shopType;

	public static ShopDefinition shopDef;

	public static bool isFlashSaleShop = false;

	public static bool fromRetry = false;

	private static Dictionary<CharacterClass, string> localizationRestrictionKey = new Dictionary<CharacterClass, string>
	{
		{ CharacterClass.Beast, "BEAST_ONLY" },
		{ CharacterClass.Cute, "CUTE_ONLY" },
		{ CharacterClass.DarkArts, "DARK_ARTS_ONLY" },
		{ CharacterClass.MartialArts, "MARTIAL_ARTS_ONLY" },
		{ CharacterClass.None, "NONE_ONLY" },
		{ CharacterClass.Super, "SUPER_ONLY" },
		{ CharacterClass.Tech, "TECH_ONLY" }
	};

	public bool debugShopInventory;

	public ShopInventory debugInventory;

	public bool debugShopSetup;

	public ShopType debugShopType;

	public ShopFigureReveal figureReveal;

	public Transform dialogueSystemParent;

	public GameObject racksGroup;

	public GameObject figureRackPrefab;

	public GameObject figureBoxPrefab;

	public GameObject modchipBoxPrefab;

	private ShopControllerSetupType shopSetup;

	public ShopSetup traditionalSetup;

	public ShopSetup surfShop;

	public ShopSetup saphiresSetup;

	public ShopSetup modchipShop;

	[HideInInspector]
	public bool initialTouchOnButton;

	[HideInInspector]
	public List<GameObject> allFigures = new List<GameObject>();

	public GameObject currentFigureObject;

	private Vector3 inputStartPosition;

	private const int maxItemsInCart = 5;

	private bool[] cartSpotHasItem = new bool[5];

	public bool viewingFigure;

	private bool initialTouchOnFigure;

	private bool finishedMove = true;

	private bool finishedRotate = true;

	private bool showingDarkness;

	private bool freeFigureToReveal;

	public int discount;

	private int totalRacks;

	private int itemsInCartCount;

	private float rotateStart;

	private float rotateStartX;

	private float rotateDelta;

	private float rotateDeltaX;

	private float inputDownTime;

	private float defaultDPI = 129f;

	private float moveableStart;

	private float startingRotation;

	private int tossCount;

	private string[] addToCartSFXNames = new string[11]
	{
		"sfx_vo_robin_store_addcart1_kpr", "sfx_vo_robin_store_addcart2_kpr", "sfx_vo_robin_store_addcart2_kpr2", "sfx_vo_robin_store_addcart3_kpr", "sfx_vo_robin_store_addcart4_kpr", "sfx_vo_robin_store_addcart5_kpr", "sfx_vo_robin_store_addcart6_kpr", "sfx_vo_robin_store_addcart7_kpr", "sfx_vo_robin_store_addcart8_kpr", "sfx_vo_robin_store_addcart9_kpr",
		"sfx_vo_robin_store_addcart10_kpr"
	};

	private string[] enterStoreSFXNames = new string[9] { "sfx_vo_robin_store_enter1_kpr", "sfx_vo_robin_store_enter2_kpr", "sfx_vo_robin_store_enter3_kpr", "sfx_vo_robin_store_enter4_kpr", "sfx_vo_robin_store_enter5_kpr", "sfx_vo_robin_store_enter6_kpr", "sfx_vo_robin_store_enter7_kpr", "sfx_vo_robin_store_enter8_kpr", "sfx_vo_robin_store_enter9_kpr" };

	private Dictionary<string, int> figTossSFXPlays;

	private string[] figTossSFXNames = new string[8] { "sfx_vo_robin_store_figtoss1_kpr", "sfx_vo_robin_store_figtoss2_kpr", "sfx_vo_robin_store_figtoss3_kpr", "sfx_vo_robin_store_figtoss4_kpr", "sfx_vo_robin_store_figtoss6_kpr", "sfx_vo_robin_store_figtoss7_kpr", "sfx_vo_robin_store_figtoss8_kpr", "sfx_vo_robin_store_figtoss9_kpr" };

	private Dictionary<string, int> figTossTutorialSFXPlays;

	private string[] figTossTutorialSFXNames = new string[4] { "sfx_vo_robin_store_tutorial2_kpr", "sfx_vo_robin_store_tutorial3_kpr2", "sfx_vo_robin_store_tutorial4_kpr", "sfx_vo_robin_store_figtoss5_kpr2" };

	private string firstTutorialSwipe = "sfx_vo_robin_store_tutorial1_kpr";

	private int _currentRack;

	public List<Material> sharedStripeMaterials = new List<Material>();

	public List<TextMeshPro> sharedFontMaterialRef = new List<TextMeshPro>();

	private int totalCurrency
	{
		get
		{
			if (!isFlashSaleShop)
			{
				return Player.instance.currency;
			}
			return Player.instance.currencyTickets;
		}
	}

	public int CurrentRack
	{
		get
		{
			int result = (int)((ShopCart.instance.gameObject.transform.position.x + shopSetup.rackSpacing * 0.5f) / shopSetup.rackSpacing);
			if (shopType == ShopType.JailBird)
			{
				if (ShopCart.instance.gameObject.transform.position.x > 10f && ShopCart.instance.gameObject.transform.position.x < 16.4f)
				{
					result = 2;
				}
				if (ShopCart.instance.gameObject.transform.position.x >= 16.4f && ShopCart.instance.gameObject.transform.position.x < 22.4f)
				{
					result = 3;
				}
				if (ShopCart.instance.gameObject.transform.position.x >= 22.4f)
				{
					result = 4;
				}
			}
			return result;
		}
	}

	private float RackCenter(int rackNumber)
	{
		float result = (float)rackNumber * shopSetup.rackSpacing;
		if (shopType == ShopType.JailBird)
		{
			if (rackNumber == 2)
			{
				result = 12.4f;
			}
			if (rackNumber > 2)
			{
				result = (float)rackNumber * shopSetup.rackSpacing + 6f;
			}
		}
		return result;
	}

	private void Awake()
	{
		instance = this;
		Input.multiTouchEnabled = false;
	}

	private void OnDestroy()
	{
		instance = null;
		Input.multiTouchEnabled = true;
	}

	[DebuggerHidden]
	private IEnumerator Start()
	{
		if (shopDef != null)
		{
			shopType = shopDef.shopType;
		}
		SetupShopInventory();
		ShopUI.instance.changeText.text = totalCurrency.ToString();
		figTossTutorialSFXPlays = new Dictionary<string, int>();
		for (int i = 0; i < figTossTutorialSFXNames.Length; i++)
		{
			figTossTutorialSFXPlays.Add(figTossTutorialSFXNames[i], 0);
		}
		figTossSFXPlays = new Dictionary<string, int>();
		for (int j = 0; j < figTossSFXNames.Length; j++)
		{
			figTossSFXPlays.Add(figTossSFXNames[j], 0);
		}
		yield return new WaitForEndOfFrame();
		discount = 0;
		if (newsFlashUID > -1 && !isFlashSaleShop)
		{
			NewsFlashData newsFlashData = Player.instance.GetNewsFlashData(newsFlashUID);
			NewsFlash newsFlash = GameManager.instance.communicatorDatabase.GetNewsFlash(newsFlashUID);
			if (newsFlashData != null)
			{
				if (!newsFlashData.completed && newsFlash.newsFlashType == NewsFlashType.FreeFigure)
				{
					freeFigureToReveal = true;
					StartCoroutine(StartFreeReveal());
					Player.instance.CompleteNewsFlash(newsFlashUID);
				}
				if (newsFlash.newsFlashType == NewsFlashType.Discount)
				{
					freeFigureToReveal = false;
					discount = newsFlash.shopDiscountAmount;
					Player.instance.CompleteNewsFlash(newsFlashUID);
					StartCoroutine(ShowDiscountPopUp());
				}
			}
		}
		if (!fromRetry)
		{
			Player.instance.IncreaseCurrentTime(20);
		}
		while (!LoadingScreenCover.allowInit)
		{
			yield return null;
		}
		if (isFlashSaleShop)
		{
			int currencyTickets = Player.instance.currencyTickets;
			if (currencyTickets > 9)
			{
				AchievementsDatabase.UnlockAchievementId("TTG_GOGOGO", 0, 3f);
			}
			for (int k = 0; k < Player.instance.activeMissions.Count; k++)
			{
				MissionData missionData = Player.instance.activeMissions[k];
				if (missionData.active && !missionData.completed)
				{
					Mission mission = GameManager.instance.communicatorDatabase.GetMission(missionData.uid);
					if (mission.targetMsg == "FlashSaleTicketPickup" && mission.amountNeeded <= currencyTickets)
					{
						CommunicatorManager.instance.UpdateMissionWithTargetMessage(mission.targetMsg, mission.amountNeeded);
					}
				}
			}
		}
		if (!fromRetry && (Tutorial.instance == null || !Tutorial.instance.currentStep.ToString().Contains("ShopTutorial")))
		{
			GFAudioManager.instance.PlayClipFromResources("Audio/VO/" + enterStoreSFXNames[Random.Range(0, enterStoreSFXNames.Length)], GFAudioManager.VOICEOVER_GROUP, string.Empty, 1f, 0f, false, false);
		}
		fromRetry = false;
	}

	[DebuggerHidden]
	private IEnumerator ShowDiscountPopUp()
	{
		yield return new WaitForSeconds(1f);
		TutorialPopUp discountPopup = Object.Instantiate(Resources.Load("Prefabs/GUI/Discount_PopUp_Shop") as GameObject).GetComponent<TutorialPopUp>();
		discountPopup.text.text = Language.Get("ALL_FIGS_50", "MENUS,GUI");
		discountPopup.transform.parent = ShopUI.instance.AnchorUpperCenter;
		discountPopup.transform.localPosition = new Vector3(0f, -100f, 10f);
		discountPopup.transform.localScale = new Vector3(0.7f, 0.7f, 1f);
		discountPopup.PlayIntro();
		yield return new WaitForEndOfFrame();
		bool stayInLoop = true;
		while (stayInLoop)
		{
			if (PortPointer.MouseDown() || PortPointer.MouseUp() || PortKeys.ConfirmDown()) // Port-only: Enter/Space/pad A too (PortKeys.Confirm)
			{
				stayInLoop = false;
			}
			yield return null;
		}
		discountPopup.PlayOutro();
	}

	[DebuggerHidden]
	private IEnumerator StartFreeReveal()
	{
		yield return new WaitForEndOfFrame();
		while (!LoadingScreenCover.allowInit)
		{
			yield return null;
		}
		ShopUI.instance.RevealFreeFigure();
	}

	[DebuggerHidden]
	public IEnumerator PlayDialogue(string convoName)
	{
		yield return StartCoroutine(ShowDialogue(Resources.Load("Data/Conversations/" + convoName) as Conversation, false));
	}

	private void ChooseShopSetupType()
	{
		if (shopDef == null)
		{
			if (debugShopSetup)
			{
				shopDef = GameManager.instance.shopDatabase.GetShopDefByType(debugShopType);
			}
			else
			{
				shopDef = GameManager.instance.shopDatabase.GetShopDef(0);
			}
			shopType = shopDef.shopType;
		}
		ShopSetup shopSetupObject = null;
		if (shopType == ShopType.AlfredsToyShop || shopType == ShopType.Bizarros || shopType == ShopType.KordsWires || shopType == ShopType.ShadyShop || shopType == ShopType.ToyMasters || shopType == ShopType.FlashSaleShop)
		{
			shopSetupObject = traditionalSetup;
		}
		if (shopType == ShopType.Saphires)
		{
			shopSetupObject = saphiresSetup;
		}
		if (shopType == ShopType.ModchipShop)
		{
			shopSetupObject = modchipShop;
		}
		if (shopType == ShopType.BeachBums)
		{
			shopSetupObject = surfShop;
		}
		if (shopType == ShopType.AlfredsToyShop)
		{
			Object.Instantiate(Resources.Load("Prefabs/Shop/Assets/LilAlfredShop") as GameObject);
		}
		if (shopType == ShopType.ToyMasters)
		{
			Object.Instantiate(Resources.Load("Prefabs/Shop/Assets/ToymansShop") as GameObject);
		}
		if (shopType == ShopType.ShadyShop)
		{
			Object.Instantiate(Resources.Load("Prefabs/Shop/Assets/ShadyShop") as GameObject);
		}
		if (shopType == ShopType.FlashSaleShop)
		{
			Object.Instantiate(Resources.Load("Prefabs/Shop/Assets/FlashSaleShop") as GameObject);
		}
		if (shopType == ShopType.JailBird)
		{
			shopSetupObject = Object.Instantiate(Resources.Load("Prefabs/Shop/Assets/JailBirdShop") as GameObject).GetComponent<ShopSetup>();
		}
		if (shopType == ShopType.LexToys)
		{
			shopSetupObject = Object.Instantiate(Resources.Load("Prefabs/Shop/Assets/LexShop") as GameObject).GetComponent<ShopSetup>();
		}
		if (shopType == ShopType.RiddlerShop)
		{
			shopSetupObject = Object.Instantiate(Resources.Load("Prefabs/Shop/Assets/RiddlerShop") as GameObject).GetComponent<ShopSetup>();
		}
		if (shopType == ShopType.StickyJoe)
		{
			shopSetupObject = Object.Instantiate(Resources.Load("Prefabs/Shop/Assets/StickyJoeShop") as GameObject).GetComponent<ShopSetup>();
		}
		if (shopType == ShopType.Zinthos)
		{
			shopSetupObject = Object.Instantiate(Resources.Load("Prefabs/Shop/Assets/ZinthosShop") as GameObject).GetComponent<ShopSetup>();
		}
		if (shopSetupObject != null)
		{
			shopSetupObject.gameObject.SetActive(true);
			shopSetup = shopSetupObject.shopSetupValues;
		}
	}

	private void SetupShopInventory()
	{
		if (inventory == null)
		{
			inventory = Resources.Load("Data/ShopInventory/NewShopInventory") as ShopInventory;
		}
		if (inventory == null)
		{
			return;
		}
		totalRacks = inventory.racks.Count;
		ChooseShopSetupType();
		if (shopType == ShopType.JailBird)
		{
			totalRacks++;
		}
		if (shopType == ShopType.Zinthos)
		{
			totalRacks = 3;
		}
		if (!string.IsNullOrEmpty(shopDef.shopWallPrefab))
		{
			Object.Instantiate(Resources.Load(shopDef.shopWallPrefab) as GameObject);
		}
		for (int i = 0; i < inventory.racks.Count; i++)
		{
			ShopRack shopRack = inventory.racks[i];
			GameObject glassCaseObject = null;
			if (!shopRack.glassCase)
			{
				if (!string.IsNullOrEmpty(shopDef.shopRackPrefab))
				{
					bool nextIsGlass = i + 1 < inventory.racks.Count && inventory.racks[i + 1].glassCase;
					bool prevIsGlass = i >= 1 && inventory.racks[i - 1].glassCase;
					GameObject rackObject = Object.Instantiate(Resources.Load(shopDef.shopRackPrefab) as GameObject);
					if (i == 0 || prevIsGlass)
					{
						rackObject.transform.Find("left").gameObject.SetActive(true);
					}
					else if (nextIsGlass || i >= inventory.racks.Count - 1)
					{
						if (nextIsGlass || i == inventory.racks.Count - 1)
						{
							rackObject.transform.Find("right").gameObject.SetActive(true);
						}
					}
					else if (i == 2 && shopType == ShopType.ToyMasters && totalRacks == 5)
					{
						rackObject.transform.Find("girly").gameObject.SetActive(true);
						bool allEmpty = true;
						for (int j = 0; j < shopRack.hangers.Count; j++)
						{
							allEmpty &= shopRack.hangers[j].figures.Count < 1;
						}
						if (allEmpty)
						{
							GameObject sign = Object.Instantiate(Resources.Load("Prefabs/Shop/ComingSoonSign") as GameObject);
							sign.transform.parent = rackObject.transform;
							sign.transform.localPosition = new Vector3(0.1f, -3.75f, 0.033f);
							sign.transform.localScale = new Vector3(6f, 6f, 6f);
						}
					}
					else
					{
						rackObject.transform.Find("center").gameObject.SetActive(true);
					}
					float offset = (shopType == ShopType.JailBird && (i == 2 || i == 3)) ? 10.2f : 0f;
					rackObject.transform.position = new Vector3(offset + (float)i * shopSetup.rackSpacing, 0f, shopSetup.rackStartingZ);
					rackObject.transform.parent = racksGroup.transform;
				}
			}
			else
			{
				GameObject rackObject2 = Object.Instantiate(Resources.Load(shopDef.shopRackPrefab) as GameObject);
				foreach (Transform child in rackObject2.transform)
				{
					if (child.gameObject.name.Equals("glassCase"))
					{
						child.gameObject.SetActive(true);
						glassCaseObject = child.gameObject;
					}
					if (child.gameObject.name.Equals("shop_hanger_mesh"))
					{
						child.gameObject.SetActive(false);
					}
				}
				rackObject2.transform.position = new Vector3((float)i * shopSetup.rackSpacing, 0f, shopSetup.rackStartingZ);
			}
			SetupRackWithHangers(i, shopRack, glassCaseObject);
		}
	}

	private void SetupRackWithHangers(int rackNumber, ShopRack shopRack, GameObject glassCaseObject)
	{
		for (int i = 0; i < Mathf.Min(shopSetup.maxPositions, shopRack.hangers.Count); i++)
		{
			SetupHangerWithFigures(rackNumber, i, shopRack, shopRack.hangers[i].figures, glassCaseObject);
		}
	}

	private void SetupHangerWithFigures(int rackNumber, int hangerNumber, ShopRack shopRack, List<ShopFigure> figures, GameObject glassCaseObject)
	{
		int row = hangerNumber / 2;
		float horzSpacing = ((hangerNumber & 1) != 0) ? shopSetup.figureBoxHorzSpacing : (0f - shopSetup.figureBoxHorzSpacing);
		float xOffset = horzSpacing * 0.5f + ((shopType == ShopType.JailBird && (rackNumber == 2 || rackNumber == 3)) ? 10.2f : 0f);
		if (shopRack.glassCase && figures.Count == 0)
		{
			GameObject sign = Object.Instantiate(Resources.Load("Prefabs/Shop/ComingSoonSign") as GameObject);
			sign.transform.parent = glassCaseObject.transform;
			sign.transform.localPosition = new Vector3(-0.053f, (shopType == ShopType.Saphires) ? 0.1148f : 0.109f, -0.045f);
		}
		for (int i = 0; i < figures.Count; i++)
		{
			ShopFigure shopFigure = figures[i].Clone(new ShopFigure());
			if (shopType == ShopType.BeachBums)
			{
				if (i > 0)
				{
					return;
				}
			}
			else if (i > 0 && shopType == ShopType.LexToys)
			{
				return;
			}
			Vector3 position = new Vector3(xOffset + (float)rackNumber * shopSetup.rackSpacing, shopSetup.figureBoxVertTop - (float)row * shopSetup.figureBoxVertSpacing, shopSetup.rackStartingZ + shopSetup.figureBoxZStart + (float)i * shopSetup.figureBoxZOffset);
			Vector3 eulerAngles = Vector3.zero;
			if (!shopRack.glassCase)
			{
				if (shopSetup.customPositions.Length > 0)
				{
					if (hangerNumber < shopSetup.customPositions.Length)
					{
						position = new Vector3((float)rackNumber * shopSetup.rackSpacing, 0f, (float)i * shopSetup.figureBoxZOffset) + shopSetup.customPositions[hangerNumber].position;
						eulerAngles = shopSetup.customPositions[hangerNumber].localEulerAngles;
					}
					else
					{
						UnityEngine.Debug.LogError("Missing custom position setup number " + hangerNumber);
					}
				}
			}
			else
			{
				position = new Vector3((float)rackNumber * shopSetup.rackSpacing, 0f, shopSetup.rackStartingZ + shopSetup.figureBoxZStart + (float)i * shopSetup.figureBoxZOffset);
				GameObject glassCase = new GameObject("GlassCase");
				glassCase.transform.position = position + new Vector3(0f, -2f, 0f);
				glassCase.AddComponent<BoxCollider>();
				glassCase.GetComponent<BoxCollider>().size = new Vector3(1.5f, 0.1f, 1.5f);
			}
			int hangerRack = rackNumber;
			if (rackNumber >= 2 && shopType == ShopType.JailBird)
			{
				hangerRack = rackNumber + 1;
			}
			else if (shopType == ShopType.Zinthos && hangerNumber > 3)
			{
				hangerRack = 2;
			}
			if (Player.instance.HasPurchasedShopFigure(inventory.name, hangerRack + "-" + hangerNumber + "-" + (i + 1)))
			{
				continue;
			}
			GameObject figureObject;
			ShopToyBox toyBox;
			if (!shopFigure.modchip)
			{
				figureObject = Object.Instantiate(figureBoxPrefab);
				toyBox = figureObject.GetComponent<ShopToyBox>();
				toyBox.blindBox = shopFigure.blindBox;
				toyBox.isGoldBox = shopFigure.goldBox;
				toyBox.figureData = shopFigure;
				if (!shopFigure.overrideFigure)
				{
					if (shopFigure.blindBox)
					{
						if (shopFigure.blindBoxShopFigures.Count > 0)
						{
							int tries = 0;
							int index;
							int characterUID;
							do
							{
								index = Random.Range(0, shopFigure.blindBoxShopFigures.Count);
								characterUID = shopFigure.blindBoxShopFigures[index].characterUID;
							}
							while (ShopToyBox.CheckIsMissionFigure(characterUID) && ++tries < 8);
							shopFigure.characterUID = characterUID;
							shopFigure.level = shopFigure.blindBoxShopFigures[index].level;
						}
						toyBox.blindBoxCost = shopFigure.blindBoxCost;
					}
				}
				else if (Player.instance.HasAcquiredCharacter(shopFigure.overrideCollectedUID))
				{
					shopFigure.characterUID = shopFigure.overrideNewUID;
					shopFigure.level = shopFigure.overrideNewLevel;
					toyBox.didOverrideFigure = true;
				}
				toyBox.shelfPosition = position;
				toyBox.hangerSpot = i + 1;
				toyBox.hangerNumber = hangerNumber;
			}
			else
			{
				figureObject = Object.Instantiate(modchipBoxPrefab);
				toyBox = figureObject.GetComponent<ShopToyBox>();
				ModChipDefinition modChip = GameManager.instance.itemDatabase.GetItem(shopFigure.modchipUID) as ModChipDefinition;
				toyBox.modchipNameText.text = Language.Get(modChip.itemNameKey, "ABILS,CHIPS,ACHVS,LDBS");
				toyBox.modchipDescText.text = TTGParseHelper.GetModChipDescription(modChip);
				if (modChip.classRestrictions.Count < 1)
				{
					toyBox.modChipClassText.text = string.Empty;
				}
				else
				{
					toyBox.modChipClassText.text = Language.Get(localizationRestrictionKey[modChip.classRestrictions[0]], "MENUS,GUI");
				}
				if (modChip.quality == ModChipQuality.Common)
				{
					toyBox.modchipBronzeBox.SetActive(true);
					toyBox.modchipSilverBox.SetActive(false);
					toyBox.modchipGoldBox.SetActive(false);
				}
				if (modChip.quality == ModChipQuality.Rare)
				{
					toyBox.modchipBronzeBox.SetActive(false);
					toyBox.modchipSilverBox.SetActive(true);
					toyBox.modchipGoldBox.SetActive(false);
				}
				if (modChip.quality == ModChipQuality.Common || modChip.quality == ModChipQuality.Rare)
				{
					toyBox.modchipNameText.outlineColor = new Color(0.5960785f, 0.1254902f, 0.05882353f);
					toyBox.modchipDescText.outlineColor = new Color(0.5960785f, 0.1254902f, 0.05882353f);
				}
				if (modChip.quality == ModChipQuality.Legendary)
				{
					toyBox.modchipBronzeBox.SetActive(false);
					toyBox.modchipSilverBox.SetActive(false);
					toyBox.modchipGoldBox.SetActive(true);
					toyBox.modchipNameText.outlineColor = new Color(0f, 0f, 0f);
					toyBox.modchipDescText.outlineColor = new Color(0f, 0f, 0f);
				}
				toyBox.modchipSelectPortrait.Init(modChip);
				toyBox.shelfPosition = position;
				toyBox.hangerNumber = hangerNumber;
				toyBox.hangerSpot = i + 1;
			}
			if (shopType == ShopType.Zinthos)
			{
				SimpleBob simpleBob = toyBox.boxGroup.AddComponent<SimpleBob>();
				simpleBob.duration = 1f;
				simpleBob.deltaY = 0.1f;
			}
			toyBox.hangerRack = hangerRack;
			toyBox.underGlass = shopRack.glassCase;
			if (shopRack.glassCase && glassCaseObject != null)
			{
				foreach (Transform child in glassCaseObject.transform)
				{
					if (child.gameObject.name.Contains("glass"))
					{
						toyBox.glassObject = child.gameObject;
					}
				}
			}
			toyBox.hanging = shopSetup.figuresHanging;
			figureObject.transform.position = position;
			figureObject.transform.localEulerAngles = eulerAngles;
			figureObject.transform.parent = racksGroup.transform;
			allFigures.Add(figureObject);
		}
	}

	private void Update()
	{
		if (DialogueTree.instance != null && DialogueTree.instance.gameObject.activeInHierarchy)
		{
			return;
		}
		bool preventShelfMovement = false;
		bool preventToss = false;
		bool preventTouch = false;
		bool preventInitialTouch = false;
		bool preventMoveBack = false;
		bool preventMoveToCart = false;
		if (Tutorial.instance != null)
		{
			Tutorial.instance.PreventShopToyBoxMovement();
			preventShelfMovement = Tutorial.instance.PreventShopShelfMovement();
			preventToss = Tutorial.instance.PreventShopToyBoxToss();
			preventTouch = Tutorial.instance.PreventShopToyBoxTouch();
			preventInitialTouch = Tutorial.instance.PreventShopToyBoxInitialTouch();
			preventMoveBack = Tutorial.instance.PreventShopToyBoxMoveBackToHanger();
			preventMoveToCart = Tutorial.instance.PreventShopToyBoxMoveToCart();
		}
		if (Input.GetKeyDown(KeyCode.B) && PortFlags.Debug) // Port-only: the binary's unguarded +1000 coins (+5 tickets) debug key, test runs only on PC
		{
			if (!isFlashSaleShop)
			{
				Player.instance.AddCurrency(1000);
			}
			else
			{
				Player.instance.AddCurrencyTickets(5);
			}
			ShopUI.instance.changeText.text = (totalCurrency - TotalInCart()).ToString();
		}
		if (ShopCart.instance != null)
		{
			figureReveal.transform.position = ShopCart.instance.gameObject.transform.position;
		}
		if (ShopUI.instance.receiptGroup.activeSelf || figureReveal.gameObject.activeSelf || ShopUI.instance.modchipReveal.gameObject.activeInHierarchy)
		{
			return;
		}
		if (viewingFigure)
		{
			rotateDelta = 0f;
			rotateDeltaX = 0f;
			bool underGlass;
			bool viewing;
			if (currentFigureObject != null)
			{
				underGlass = currentFigureObject.GetComponent<ShopToyBox>().underGlass;
				viewing = currentFigureObject.GetComponent<ShopToyBox>().viewing;
				if (currentFigureObject.GetComponent<ShopToyBox>().backOfBoxGroup != null && !currentFigureObject.GetComponent<ShopToyBox>().blindBox)
				{
					currentFigureObject.GetComponent<ShopToyBox>().backOfBoxGroup.SetActive(true);
				}
			}
			else
			{
				underGlass = false;
				viewing = true;
			}
			RaycastHit hitInfo;
			if (PortPointer.MouseDown())
			{
				inputStartPosition = PortPointer.MousePos();
				inputDownTime = Time.time;
				initialTouchOnFigure = false;
				if (currentFigureObject != null)
				{
					rotateStart = ShopCart.instance.rotatingTransform.localEulerAngles.y;
					rotateStartX = ShopCart.instance.rotatingTransform.localEulerAngles.x;
					Ray ray = Camera.main.ScreenPointToRay(PortPointer.MousePos());
					UnityEngine.Debug.DrawRay(ray.origin, ray.direction * 100f, Color.red);
					if (Physics.Raycast(ray, out hitInfo) && hitInfo.collider.transform == currentFigureObject.transform)
					{
						initialTouchOnFigure = true;
						GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_shop_figuretouched", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
						return;
					}
				}
			}
			if (PortPointer.MouseHeld())
			{
				if (currentFigureObject != null)
				{
					Ray currentRay = Camera.main.ScreenPointToRay(PortPointer.MousePos());
					Ray startRay = Camera.main.ScreenPointToRay(inputStartPosition);
					Vector3 rotatingPosition = ShopCart.instance.rotatingTransform.position;
					Vector3 currentPoint = Camera.main.transform.position + currentRay.direction * ((rotatingPosition - currentRay.origin).magnitude - 0.15f);
					Vector3 startPoint = Camera.main.transform.position + startRay.direction * ((rotatingPosition - startRay.origin).magnitude - 0.15f);
					Vector3 currentDir = currentPoint - rotatingPosition;
					Vector3 startDir = startPoint - rotatingPosition;
					currentDir.Normalize();
					startDir.Normalize();
					rotateDelta = Vector3.Angle(new Vector3(currentDir.x, currentDir.z, 0f), new Vector3(startDir.x, startDir.z, 0f));
					rotateDeltaX = Vector3.Angle(new Vector3(currentDir.y, currentDir.z, 0f), new Vector3(startDir.y, startDir.z, 0f));
					if (startRay.origin.x < currentRay.origin.x)
					{
						rotateDelta = 0f - rotateDelta;
					}
					if (currentRay.origin.y > startRay.origin.y)
					{
						rotateDeltaX = (rotateStart >= 180f) ? rotateDeltaX : (0f - rotateDeltaX);
					}
					else if (currentRay.origin.y < startRay.origin.y)
					{
						rotateDeltaX = (rotateStart >= 180f) ? (0f - rotateDeltaX) : rotateDeltaX;
					}
				}
				if (viewingFigure && finishedMove && finishedRotate && viewing && currentFigureObject != null)
				{
					ShopCart.instance.rotatingTransform.localEulerAngles = new Vector3(rotateStartX + rotateDeltaX, rotateStart + rotateDelta, 0f);
				}
			}
			if (!PortPointer.MouseUp() || currentFigureObject == null)
			{
				return;
			}
			Vector3 delta = PortPointer.MousePos() - inputStartPosition;
			float magnitude = delta.magnitude;
			bool swipeDown = false;
			bool swipeUp = false;
			bool flipped = false;
			if (magnitude > Screen.dpi * 30f / defaultDPI && Time.time - inputDownTime < 0.4f)
			{
				swipeDown = delta.y < Screen.dpi * -70f / defaultDPI;
				swipeUp = Screen.dpi * 90f / defaultDPI < delta.y;
				if (delta.x != 0f && !swipeDown && !swipeUp && finishedMove && viewing)
				{
					GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_shop_figureflipped", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
					float flipTarget = (startingRotation > 270f || startingRotation <= 90f) ? 180f : 0f;
					currentFigureObject.GetComponent<ShopToyBox>().HideAbilityInfoBox();
					finishedRotate = false;
					ShopCart.instance.rotatingTransform.DORotate(new Vector3(0f, flipTarget, 0f), 0.4f).OnComplete(FinishedRotate);
					startingRotation = flipTarget;
					flipped = true;
				}
			}
			else if (magnitude < Screen.dpi * 8f / defaultDPI && Time.time - inputDownTime < 0.13f && !preventMoveBack && initialTouchOnFigure)
			{
				finishedMove = false;
				finishedRotate = true;
				if (!underGlass)
				{
					MoveBackToHanger(currentFigureObject);
					return;
				}
				if (CanMoveToCart(currentFigureObject) && !currentFigureObject.GetComponent<ShopToyBox>().viewing)
				{
					Vector3 currentPos = currentFigureObject.GetComponent<ShopToyBox>().glassObject.transform.localPosition;
					currentFigureObject.GetComponent<ShopToyBox>().glassObject.transform.DOLocalMove(new Vector3(currentPos.x, 0.16f, currentPos.z), 0.2f).SetEase(Ease.OutSine).OnComplete(delegate
					{
						currentFigureObject.GetComponent<ShopToyBox>().glassObject.transform.DOLocalMove(currentPos, 0.2f).SetEase(Ease.OutSine).SetDelay(0.2f);
						currentFigureObject.GetComponent<Rigidbody>().isKinematic = true;
						currentFigureObject.GetComponent<ShopToyBox>().inCart = true;
						itemsInCartCount = Mathf.Min(5, itemsInCartCount + 1);
						currentFigureObject.GetComponent<ShopToyBox>().itemCartNumber = GetAvailableItemCartSpot();
						MoveItemToCart(currentFigureObject);
						viewingFigure = false;
					});
					return;
				}
				if (currentFigureObject.GetComponent<ShopToyBox>().viewing)
				{
					MoveBackToHanger(currentFigureObject);
				}
				return;
			}
			if (!flipped)
			{
				if (viewing)
				{
					float resetTarget = (startingRotation > 270f || startingRotation <= 90f) ? 0f : 180f;
					ShopCart.instance.rotatingTransform.DORotate(new Vector3(0f, resetTarget, 0f), 0.2f);
					startingRotation = resetTarget;
				}
				if (swipeDown && !preventMoveToCart && finishedMove && CanMoveToCart(currentFigureObject) && !currentFigureObject.GetComponent<ShopToyBox>().underGlass)
				{
					currentFigureObject.GetComponent<Rigidbody>().isKinematic = true;
					currentFigureObject.GetComponent<ShopToyBox>().inCart = true;
					itemsInCartCount = Mathf.Min(5, itemsInCartCount + 1);
					currentFigureObject.GetComponent<ShopToyBox>().itemCartNumber = GetAvailableItemCartSpot();
					MoveItemToCart(currentFigureObject);
					viewingFigure = false;
				}
			}
			if (swipeUp && !preventMoveBack && finishedMove && !currentFigureObject.GetComponent<ShopToyBox>().underGlass)
			{
				finishedMove = false;
				finishedRotate = true;
				MoveBackToHanger(currentFigureObject);
			}
			if (currentFigureObject == null || initialTouchOnFigure)
			{
				return;
			}
			if (!Physics.Raycast(Camera.main.ScreenPointToRay(PortPointer.MousePos()), out hitInfo))
			{
				return;
			}
			Transform hitTransform = hitInfo.collider.transform;
			if ((hitTransform.gameObject == ShopCart.instance.cartGroup || hitTransform.gameObject.name == "CartArrow") && !preventMoveToCart && CanMoveToCart(currentFigureObject))
			{
				CartArrowPressed();
			}
			else if (!(hitTransform == currentFigureObject.transform) && !((inputStartPosition - PortPointer.MousePos()).magnitude >= Screen.dpi * 10f / defaultDPI) && !(PortPointer.MousePos().y <= defaultDPI * 150f / Screen.dpi) && !initialTouchOnButton && !preventMoveBack)
			{
				finishedMove = false;
				finishedRotate = true;
				if (!underGlass)
				{
					MoveBackToHanger(currentFigureObject);
					ShakeRacks();
					return;
				}
				ShopToyBox toyBox = currentFigureObject.GetComponent<ShopToyBox>();
				if (toyBox != null && toyBox.viewing)
				{
					MoveBackToHanger(currentFigureObject);
				}
				else if (currentFigureObject != null && toyBox != null && !toyBox.viewing)
				{
					FinishedHangerMove(currentFigureObject);
					ShopCart.instance.camera.transform.DOLocalMove(ShopCart.instance.mainCameraPostion.localPosition, 0.2f);
					ShopCart.instance.camera.transform.DOLocalRotate(ShopCart.instance.mainCameraPostion.localEulerAngles, 0.2f);
					if (itemsInCartCount >= 1)
					{
						ShopUI.instance.DisplayCheckOutButton();
					}
				}
			}

			return;
		}
		else
		{
			if (showingDarkness)
			{
				showingDarkness = false;
				StopCoroutine("ShowDarkness");
				StopCoroutine("HideDarkness");
				StartCoroutine("HideDarkness");
			}
			RaycastHit hitInfo;
			if (PortPointer.MouseDown())
			{
				inputStartPosition = PortPointer.MousePos();
				inputDownTime = Time.time;
				initialTouchOnFigure = false;
				if (Physics.Raycast(Camera.main.ScreenPointToRay(PortPointer.MousePos()), out hitInfo))
				{
					Transform hitTransform = hitInfo.collider.transform;
					if ((bool)hitTransform && hitTransform.gameObject.GetComponent<ShopToyBox>() != null && !preventInitialTouch && !hitTransform.gameObject.GetComponent<ShopToyBox>().moving)
					{
						if (!hitTransform.gameObject.GetComponent<ShopToyBox>().CanSelectBox())
						{
							return;
						}
						initialTouchOnFigure = true;
						currentFigureObject = hitTransform.gameObject;
						startingRotation = ShopCart.instance.rotatingTransform.localEulerAngles.y;
						if (!currentFigureObject.GetComponent<ShopToyBox>().underGlass)
						{
							currentFigureObject.GetComponent<ShopToyBox>().TouchedBox();
						}
						GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_shop_figuretouched", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
						return;
					}
				}
				moveableStart = ShopCart.instance.gameObject.transform.position.x;
				if (!initialTouchOnFigure && DOTween.Kill(ShopCart.instance.gameObject.transform) > 0)
				{
					finishedMove = true;
				}
			}
			if (PortPointer.MouseHeld() && !initialTouchOnFigure && !preventShelfMovement && finishedMove)
			{
				Ray currentRay = Camera.main.ScreenPointToRay(PortPointer.MousePos());
				Ray startRay = Camera.main.ScreenPointToRay(inputStartPosition);
				Vector3 currentPoint = Camera.main.transform.position + currentRay.direction * (shopSetup.rackStartingZ - Camera.main.transform.position.z);
				Vector3 startPoint = Camera.main.transform.position + startRay.direction * (shopSetup.rackStartingZ - Camera.main.transform.position.z);
				Vector3 dragDelta = startPoint - currentPoint;
				float maxX = (float)totalRacks * shopSetup.rackSpacing + shopSetup.rackSpacing * -0.5f;
				if (shopType == ShopType.JailBird)
				{
					maxX += 5f;
				}
				float x = Mathf.Min(maxX, Mathf.Max(shopSetup.rackSpacing * -0.5f, dragDelta.x + moveableStart));
				Vector3 cartPosition = ShopCart.instance.gameObject.transform.position;
				ShopCart.instance.gameObject.transform.position = new Vector3(x, cartPosition.y, cartPosition.z);
			}
			if (!PortPointer.MouseUp())
			{
				return;
			}
			Vector3 delta = PortPointer.MousePos() - inputStartPosition;
			bool isTap = (delta.magnitude < 0.001f && Time.time - inputDownTime < 0.8f) || (delta.magnitude < Screen.dpi * 8f / defaultDPI && Time.time - inputDownTime < 0.13f);
			if (finishedMove && initialTouchOnFigure && !preventTouch && isTap && !initialTouchOnButton && Physics.Raycast(Camera.main.ScreenPointToRay(PortPointer.MousePos()), out hitInfo))
			{
				Transform hitTransform2 = hitInfo.collider.transform;
				if ((bool)hitTransform2 && hitTransform2.gameObject.GetComponent<ShopToyBox>() != null && currentFigureObject == hitTransform2.gameObject)
				{
					ShopToyBox toyBox = currentFigureObject.GetComponent<ShopToyBox>();
					bool preventTouchOn = Tutorial.instance != null && toyBox.charDef != null && Tutorial.instance.PreventShopToyBoxTouchOn(toyBox.charDef.characterName);
					bool skipView = false;
					if (!hitTransform2.gameObject.GetComponent<ShopToyBox>().inCart)
					{
						if (preventTouchOn)
						{
							toyBox.DestroyHingeJoint(false, toyBox.charDef == null || !toyBox.charDef.characterName.Equals("Robin"));
							skipView = true;
						}
						else
						{
							toyBox.DestroyHingeJoint(true, true);
							MoveToViewingPosition();
							ShakeRacks();
						}
					}
					else
					{
						itemsInCartCount = Mathf.Max(0, itemsInCartCount - 1);
						SetItemCartSpot(toyBox.itemCartNumber, false);
						currentFigureObject.transform.parent = racksGroup.transform;
						currentFigureObject.GetComponent<Rigidbody>().isKinematic = true;
						toyBox.inCart = false;
						Vector3 target = ShopCart.instance.viewingTransform.position;
						if (hitTransform2.GetComponent<ShopToyBox>().isModChip)
						{
							target += new Vector3(0f, -0.392f, -0.279f);
						}
						hitTransform2.DOMove(target, 0.2f).SetEase(Ease.Linear).OnComplete(delegate
						{
							FinishedViewingMove();
						});
						if (itemsInCartCount < 1)
						{
							ShopUI.instance.HideCheckOutButton();
						}
						skipView = preventTouchOn;
					}
					if (!skipView)
					{
						viewingFigure = true;
						currentFigureObject.transform.DORotate(Vector3.zero, 0.2f);
						currentFigureObject = hitTransform2.gameObject;
						finishedMove = false;
					}
					if (Tutorial.instance != null && toyBox.charDef != null && Tutorial.instance.CheckToyBoxTouched(toyBox.charDef.characterName))
					{
						currentFigureObject.GetComponent<Rigidbody>().isKinematic = true;
						toyBox.inCart = true;
						itemsInCartCount = Mathf.Min(5, itemsInCartCount + 1);
						toyBox.itemCartNumber = GetAvailableItemCartSpot();
						toyBox.forceIsNewFigure = true;
						currentFigureObject.transform.DOKill();
						MoveItemToCart(currentFigureObject, true);
						ShopUI.instance.HideCheckOutButton();
						viewingFigure = false;
						ShopUI.instance.CheckOutTutorial();
					}
					return;
				}
			}
			if (currentFigureObject != null)
			{
				currentFigureObject.GetComponent<ShopToyBox>().UnTouchedBox();
			}
			bool swipeUp;
			bool swipeRight;
			bool swipeLeft;
			if (delta.magnitude <= Screen.dpi * 50f / defaultDPI || Time.time - inputDownTime >= 0.3f)
			{
				swipeUp = false;
				swipeRight = false;
				swipeLeft = false;
			}
			else
			{
				swipeUp = Screen.dpi * 100f / defaultDPI < delta.y;
				swipeRight = delta.x > 0f;
				swipeLeft = delta.x < 0f;
			}
			if (!finishedMove)
			{
				return;
			}
			if (swipeRight && !preventShelfMovement && !initialTouchOnFigure)
			{
				_currentRack = Mathf.Max(0, _currentRack - 1);
				MoveCartToRack(_currentRack);
			}
			if (swipeLeft && !preventShelfMovement && !initialTouchOnFigure)
			{
				_currentRack = Mathf.Min(totalRacks - 1, _currentRack + 1);
				MoveCartToRack(_currentRack);
			}
			if (!swipeRight && !swipeLeft)
			{
				if (!preventShelfMovement && !initialTouchOnFigure)
				{
					Vector3 cartPosition = ShopCart.instance.gameObject.transform.position;
					ShopCart.instance.gameObject.transform.DOMove(new Vector3(RackCenter(Mathf.Min(totalRacks - 1, CurrentRack)), cartPosition.y, cartPosition.z), 0.5f).OnComplete(FinishedMove);
				}
			}
			else if (initialTouchOnFigure && !preventToss && !initialTouchOnButton && currentFigureObject != null && !currentFigureObject.GetComponent<ShopToyBox>().toyBoxInfront && !currentFigureObject.GetComponent<ShopToyBox>().inCart && !currentFigureObject.GetComponent<ShopToyBox>().underGlass)
			{
				CharacterDefinition charDef = currentFigureObject.GetComponent<ShopToyBox>().charDef;
				if (Tutorial.instance != null && charDef != null)
				{
					Tutorial.instance.CheckToyBoxTossed(charDef.characterName);
				}
				if (!(Tutorial.instance != null && charDef != null && Tutorial.instance.PreventToyBoxTossed(charDef.characterName)))
				{
					if (Random.value <= 0.5f || Tutorial.instance.currentStep == Tutorial.Step.ShopTutorialPart4 || Tutorial.instance.currentStep == Tutorial.Step.ShopTutorialPart5)
					{
						string clip = string.Empty;
						int fewestPlays = int.MaxValue;
						foreach (KeyValuePair<string, int> figTossSFXPlay in figTossSFXPlays)
						{
							if (figTossSFXPlay.Value < fewestPlays)
							{
								fewestPlays = figTossSFXPlay.Value;
								clip = figTossSFXPlay.Key;
							}
							else if (figTossSFXPlay.Value == fewestPlays && Random.value <= 0.5f)
							{
								fewestPlays = figTossSFXPlay.Value;
								clip = figTossSFXPlay.Key;
							}
						}
						if (figTossSFXPlays.ContainsKey(clip))
						{
							figTossSFXPlays[clip]++;
						}
						if ((Tutorial.instance.currentStep == Tutorial.Step.ShopTutorialPart4 || Tutorial.instance.currentStep == Tutorial.Step.ShopTutorialPart5) && ++tossCount > 3)
						{
							tossCount = 0;
							clip = string.Empty;
							fewestPlays = int.MaxValue;
							foreach (KeyValuePair<string, int> figTossTutorialSFXPlay in figTossTutorialSFXPlays)
							{
								if (figTossTutorialSFXPlay.Value < fewestPlays)
								{
									fewestPlays = figTossTutorialSFXPlay.Value;
									clip = figTossTutorialSFXPlay.Key;
								}
							}
							if (figTossTutorialSFXPlays.ContainsKey(clip))
							{
								figTossTutorialSFXPlays[clip]++;
							}
						}
						if (!GFAudioManager.instance.IsPlaying("figTossSFX") && !string.IsNullOrEmpty(clip))
						{
							GFAudioManager.instance.PlayClipFromResources("Audio/VO/" + clip, GFAudioManager.VOICEOVER_GROUP, "figTossSFX", 1f, 0f, false, false);
						}
					}
					GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_shop_figureflungwav", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
					currentFigureObject.GetComponent<ShopToyBox>().DestroyHingeJoint(false, true);
					Rigidbody body = currentFigureObject.GetComponent<Rigidbody>();
					Vector3 direction = delta.normalized;
					body.velocity = new Vector3((swipeLeft ? (0f - Mathf.Abs(direction.x)) : Mathf.Abs(direction.x)) * 15f, direction.y * 15f, -10f);
					body.AddForce(new Vector3(0f, 0f - Physics.gravity.y * body.mass, 0f));
				}
			}
			if (swipeUp && !preventMoveBack && currentFigureObject != null && currentFigureObject.GetComponent<ShopToyBox>().inCart && initialTouchOnFigure && !currentFigureObject.GetComponent<ShopToyBox>().underGlass)
			{
				itemsInCartCount = Mathf.Max(0, itemsInCartCount - 1);
				SetItemCartSpot(currentFigureObject.GetComponent<ShopToyBox>().itemCartNumber, false);
				currentFigureObject.transform.parent = racksGroup.transform;
				currentFigureObject.GetComponent<Rigidbody>().isKinematic = true;
				currentFigureObject.GetComponent<ShopToyBox>().inCart = false;
				MoveBackToHanger(currentFigureObject);
				finishedMove = false;
				ShopUI.instance.changeText.text = (totalCurrency - TotalInCart()).ToString();
				if (itemsInCartCount < 1)
				{
					ShopUI.instance.HideCheckOutButton();
				}
			}

		}
	}




	public void CartArrowPressed()
	{
		if (currentFigureObject == null || !CanMoveToCart(currentFigureObject) || !viewingFigure)
		{
			return;
		}
		currentFigureObject.GetComponent<Rigidbody>().isKinematic = true;
		currentFigureObject.GetComponent<ShopToyBox>().inCart = true;
		itemsInCartCount = Mathf.Min(5, itemsInCartCount + 1);
		currentFigureObject.GetComponent<ShopToyBox>().itemCartNumber = GetAvailableItemCartSpot();
		if (currentFigureObject.GetComponent<ShopToyBox>().underGlass && !currentFigureObject.GetComponent<ShopToyBox>().viewing)
		{
			if (currentFigureObject.GetComponent<ShopToyBox>().glassObject != null)
			{
				Vector3 currentPos = currentFigureObject.GetComponent<ShopToyBox>().glassObject.transform.localPosition;
				currentFigureObject.GetComponent<ShopToyBox>().glassObject.transform.DOLocalMove(new Vector3(currentPos.x, 0.16f, currentPos.z), 0.2f).SetEase(Ease.OutSine).OnComplete(delegate
				{
					currentFigureObject.GetComponent<ShopToyBox>().glassObject.transform.DOLocalMove(currentPos, 0.2f).SetEase(Ease.OutSine).SetDelay(0.2f);
					MoveItemToCart(currentFigureObject);
				});
			}
		}
		else
		{
			MoveItemToCart(currentFigureObject);
		}
		viewingFigure = false;
	}

	private bool CanMoveToCart(GameObject figureObject)
	{
		int cost = figureObject.GetComponent<ShopToyBox>().Cost();
		if (Mathf.Max(0, totalCurrency - TotalInCart()) < cost)
		{
			ShopUI.instance.DisplayMessage(Language.Get(isFlashSaleShop ? "NOTENOUGHTICKETS" : "NOTENOUGHCHANGE", "MENUS,GUI"));
			if (figureObject.GetComponent<ShopToyBox>().underGlass)
			{
				FinishedHangerMove(figureObject);
				ShopCart.instance.camera.transform.DOLocalMove(ShopCart.instance.mainCameraPostion.localPosition, 0.2f);
				ShopCart.instance.camera.transform.DOLocalRotate(ShopCart.instance.mainCameraPostion.localEulerAngles, 0.2f);
				if (itemsInCartCount >= 1)
				{
					ShopUI.instance.DisplayCheckOutButton();
				}
			}
			return false;
		}
		if (itemsInCartCount < 5)
		{
			return true;
		}
		ShopUI.instance.DisplayMessage(Language.Get("FULLCART", "MENUS,GUI"));
		return false;
	}

	private void ShakeRacks()
	{
		if (shopType != ShopType.JailBird && shopType != ShopType.Zinthos && shopType != ShopType.BeachBums && shopType != ShopType.StickyJoe && shopType != ShopType.LexToys)
		{
			racksGroup.transform.DOShakePosition(0.4f, new Vector3(0.01f, 0f, 0.05f), 8, 90f, false).SetEase(Ease.OutBounce).SetDelay(0.2f);
		}
	}

	[DebuggerHidden]
	private IEnumerator ShowDarkness()
	{
		ShopCart.instance.darknessSprite.color = new Color(0f, 0f, 0f, 0f);
		yield return new WaitForEndOfFrame();
		ShopCart.instance.darknessSprite.gameObject.SetActive(true);
		float current = 0f;
		while (ShopCart.instance.darknessSprite.color.a < 0.4f)
		{
			current += 0.09f;
			ShopCart.instance.darknessSprite.color = new Color(0f, 0f, 0f, current);
			yield return new WaitForEndOfFrame();
		}
	}

	[DebuggerHidden]
	private IEnumerator HideDarkness()
	{
		yield return new WaitForEndOfFrame();
		float current = ShopCart.instance.darknessSprite.color.a;
		while (ShopCart.instance.darknessSprite.color.a > 0f)
		{
			current += -0.09f;
			ShopCart.instance.darknessSprite.color = new Color(0f, 0f, 0f, current);
			yield return new WaitForEndOfFrame();
		}
		ShopCart.instance.darknessSprite.gameObject.SetActive(false);
	}

	public List<GameObject> figuresInCart()
	{
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < allFigures.Count; i++)
		{
			if (allFigures[i].GetComponent<ShopToyBox>().inCart)
			{
				list.Add(allFigures[i]);
			}
		}
		return list;
	}

	public int TotalInCart()
	{
		int total = 0;
		for (int i = 0; i < allFigures.Count; i++)
		{
			if (allFigures[i].GetComponent<ShopToyBox>().inCart)
			{
				total += allFigures[i].GetComponent<ShopToyBox>().Cost();
			}
		}
		return total;
	}

	public void ClearItemsPurchased()
	{
		for (int i = 0; i < allFigures.Count; i++)
		{
			if (allFigures[i].GetComponent<ShopToyBox>().inCart)
			{
				allFigures[i].GetComponent<ShopToyBox>().inCart = false;
				allFigures[i].SetActive(false);
			}
		}
		allFigures.TrimExcess();
		itemsInCartCount = 0;
		for (int j = 0; j < cartSpotHasItem.Length; j++)
		{
			cartSpotHasItem[j] = false;
		}
	}

	public bool HasNewFiguresInCart()
	{
		for (int i = 0; i < allFigures.Count; i++)
		{
			ShopToyBox toyBox = allFigures[i].GetComponent<ShopToyBox>();
			if (toyBox.inCart && (toyBox.isNewFigure() || toyBox.blindBox || toyBox.isMissionFigure()))
			{
				return true;
			}
		}
		return false;
	}

	public ShopToyBox NextFigureToReveal()
	{
		for (int i = 0; i < allFigures.Count; i++)
		{
			ShopToyBox toyBox = allFigures[i].GetComponent<ShopToyBox>();
			if (toyBox.inCart && allFigures[i].activeInHierarchy && (toyBox.isNewFigure() || toyBox.blindBox || toyBox.isMissionFigure()))
			{
				return toyBox;
			}
		}
		return null;
	}

	public ShopToyBox GetFreeFigureToReveal()
	{
		freeFigureToReveal = false;
		NewsFlash newsFlash = GameManager.instance.communicatorDatabase.GetNewsFlash(newsFlashUID);
		newsFlashUID = -1;
		GameObject figureObject;
		if (newsFlash != null)
		{
			figureObject = Object.Instantiate(figureBoxPrefab);
			if (newsFlash.shopFigure.blindBox && newsFlash.shopFigure.blindBoxShopFigures.Count > 0)
			{
				int index = Random.Range(0, newsFlash.shopFigure.blindBoxShopFigures.Count);
				newsFlash.shopFigure.characterUID = newsFlash.shopFigure.blindBoxShopFigures[index].characterUID;
				newsFlash.shopFigure.level = newsFlash.shopFigure.blindBoxShopFigures[index].level;
			}
			ShopToyBox toyBox = figureObject.GetComponent<ShopToyBox>();
			toyBox.figureData = newsFlash.shopFigure;
			toyBox.isGoldBox = newsFlash.shopFigure.goldBox;
			toyBox.blindBox = newsFlash.shopFigure.blindBox;
			toyBox.charDef = GameManager.instance.characterDatabase.GetCharacter(newsFlash.shopFigure.characterUID);
			allFigures.Add(figureObject);
		}
		else
		{
			figureObject = allFigures[Random.Range(0, allFigures.Count)];
		}
		figureObject.GetComponent<Rigidbody>().isKinematic = true;
		figureObject.GetComponent<ShopToyBox>().inCart = true;
		return figureObject.GetComponent<ShopToyBox>();
	}

	private void MoveCartToRack(int rack)
	{
		finishedMove = false;
		Vector3 cartPosition = ShopCart.instance.gameObject.transform.position;
		ShopCart.instance.gameObject.transform.DOMove(new Vector3(RackCenter(rack), cartPosition.y, cartPosition.z), 0.3f).OnComplete(FinishedMove);
		string[] cartScrollSFXNames = new string[3] { "sfx_shop_cartscroll1", "sfx_shop_cartscroll2", "sfx_shop_cartscroll3" };
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/" + cartScrollSFXNames[Random.Range(0, cartScrollSFXNames.Length)], GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
	}


	private int GetAvailableItemCartSpot()
	{
		for (int i = 0; i < cartSpotHasItem.Length; i++)
		{
			if (!cartSpotHasItem[i])
			{
				cartSpotHasItem[i] = true;
				return i;
			}
		}
		return 0;
	}

	private void SetItemCartSpot(int spot, bool available)
	{
		if (spot > -1 && spot < cartSpotHasItem.Length)
		{
			cartSpotHasItem[Mathf.Max(0, spot)] = available;
		}
	}

	private void PauseSimpleBob(ShopToyBox figureBox)
	{
		SimpleBob component = figureBox.boxGroup.GetComponent<SimpleBob>();
		if (component != null)
		{
			component.Pause();
		}
	}

	private void ResumeSimpleBob(ShopToyBox figureBox)
	{
		SimpleBob component = figureBox.boxGroup.GetComponent<SimpleBob>();
		if (component != null)
		{
			component.Resume();
		}
	}

	public void MoveItemToCart(GameObject figureObject, bool revealScreen = false)
	{
		ShopToyBox toyBox = figureObject.GetComponent<ShopToyBox>();
		int itemCartNumber = toyBox.itemCartNumber;
		ShopUI.instance.HideBuyButton();
		int index = Mathf.Min(ShopCart.instance.figureCartPositions.Length - 1, Mathf.Max(0, itemCartNumber));
		Vector3 finalPosition = ShopCart.instance.figureCartPositions[index].position;
		Vector3 localEulerAngles = ShopCart.instance.figureCartPositions[index].localEulerAngles;
		finishedMove = false;
		figureObject.transform.parent = ShopCart.instance.cartGroup.transform;
		if (shopType == ShopType.Zinthos)
		{
			PauseSimpleBob(toyBox);
		}
		TweenCallback finishedCartMove = delegate
		{
			finishedMove = true;
			figureObject.GetComponent<ShopToyBox>().backOfBoxGroup.SetActive(false);
			if (figureObject.GetComponent<ShopToyBox>().figureBase != null)
			{
				figureObject.GetComponent<ShopToyBox>().figureBase.SetActive(false);
			}
		};
		if (revealScreen)
		{
			figureObject.transform.DOMove(finalPosition, 0.4f).OnComplete(delegate
			{
				finishedMove = true;
			});
		}
		else
		{
			if (!toyBox.underGlass || toyBox.viewing)
			{
				figureObject.transform.DOMove(finalPosition, 0.8f).SetEase(Ease.OutBounce).OnComplete(finishedCartMove);
			}
			else
			{
				Vector3 position = figureObject.transform.position;
				figureObject.transform.DOMove(new Vector3(position.x, position.y, finalPosition.z), 0.3f).SetEase(Ease.Linear).OnComplete(delegate
				{
					figureObject.transform.DOMove(finalPosition, 0.08f).SetEase(Ease.OutSine).OnComplete(finishedCartMove);
				});
			}
			ShopCart.instance.camera.transform.DOLocalMove(ShopCart.instance.mainCameraPostion.localPosition, 0.2f);
			ShopCart.instance.camera.transform.DOLocalRotate(ShopCart.instance.mainCameraPostion.localEulerAngles, 0.2f);
		}
		figureObject.transform.DORotate(localEulerAngles, 0.3f).SetEase(Ease.OutSine).OnComplete(delegate
		{
			if (!revealScreen)
			{
				ShopCart.instance.cartGroup.transform.DOShakePosition(0.3f, new Vector3(0.1f, 0.1f, 0f), 10, 90f, false);
			}
		});
		toyBox.viewing = false;
		if (!revealScreen)
		{
			ShopUI.instance.changeText.text = (totalCurrency - TotalInCart()).ToString();
			if (Random.value < 0.5f)
			{
				GFAudioManager.instance.PlayClipFromResources("Audio/VO/" + addToCartSFXNames[Random.Range(0, addToCartSFXNames.Length)], GFAudioManager.VOICEOVER_GROUP, string.Empty, 1f, 0f, false, false);
			}
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_shop_figuretocart", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
			ShopUI.instance.DisplayCheckOutButton();
		}
	}

	private void MoveCurrentFigureObjectToViewingPosition()
	{
		if (shopType != ShopType.Zinthos && shopType != ShopType.BeachBums && shopType != ShopType.StickyJoe && shopType != ShopType.LexToys)
		{
			Vector3 position = currentFigureObject.transform.position;
			currentFigureObject.transform.DOMove(new Vector3(position.x, position.y, shopSetup.rackStartingZ - 3.1f), 0.15f / (float)currentFigureObject.GetComponent<ShopToyBox>().hangerSpot).SetEase(Ease.Linear).OnComplete(delegate
			{
				if (!currentFigureObject.GetComponent<ShopToyBox>().blindBox)
				{
					currentFigureObject.GetComponent<ShopToyBox>().backOfBoxGroup.SetActive(true);
				}
				Vector3 position2 = currentFigureObject.transform.position;
				currentFigureObject.transform.DOMove(new Vector3(position2.x, position2.y + 0.26f, shopSetup.rackStartingZ - 3.6f), 0.15f).SetEase(Ease.OutSine).OnComplete(delegate
				{
					Vector3 target2 = ShopCart.instance.viewingTransform.position;
					if (currentFigureObject.GetComponent<ShopToyBox>().isModChip)
					{
						target2 += new Vector3(0f, -0.392f, -0.279f);
					}
					currentFigureObject.transform.DOMove(target2, 0.15f).SetEase(Ease.OutSine).OnComplete(delegate
					{
						FinishedViewingMove();
					});
					currentFigureObject.transform.DORotate(Vector3.zero, 0.15f).SetEase(Ease.OutSine);
				});
			});
			currentFigureObject.transform.DORotate(new Vector3(14f, 0f, 0f), 0.15f).SetEase(Ease.OutSine);
		}
		else
		{
			PauseSimpleBob(currentFigureObject.GetComponent<ShopToyBox>());
			Vector3 target = ShopCart.instance.viewingTransform.position;
			if (currentFigureObject.GetComponent<ShopToyBox>().isModChip)
			{
				target += new Vector3(0f, -0.392f, -0.279f);
			}
			currentFigureObject.transform.DOMove(target, 0.3f).SetEase(Ease.OutSine).OnComplete(delegate
			{
				FinishedViewingMove();
			});
			currentFigureObject.transform.DORotate(Vector3.zero, 0.15f).SetEase(Ease.OutSine);
		}
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_shop_figurezoomup", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
	}

	private void MoveToViewingPosition()
	{
		ShopUI.instance.HideCheckOutButton();
		ShopToyBox toyBox = currentFigureObject.GetComponent<ShopToyBox>();
		if (toyBox.figureBase != null)
		{
			toyBox.figureBase.SetActive(true);
		}
		if (CurrentRack != toyBox.hangerRack)
		{
			Vector3 cartPosition = ShopCart.instance.gameObject.transform.position;
			ShopCart.instance.gameObject.transform.DOMove(new Vector3(RackCenter(toyBox.hangerRack), cartPosition.y, cartPosition.z), 0.15f).OnComplete(delegate
			{
				MoveCurrentFigureObjectToViewingPosition();
			});
			string[] cartScrollSFXNames = new string[3] { "sfx_shop_cartscroll1", "sfx_shop_cartscroll2", "sfx_shop_cartscroll3" };
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/" + cartScrollSFXNames[Random.Range(0, cartScrollSFXNames.Length)], GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
		else if (toyBox.underGlass)
		{
			ShopCart.instance.camera.transform.DOLocalMove(ShopCart.instance.glassViewingTransform.localPosition, 0.2f).OnComplete(delegate
			{
				FinishedViewingMove(false, true);
			});
			ShopCart.instance.camera.transform.DOLocalRotate(ShopCart.instance.glassViewingTransform.localEulerAngles, 0.2f);
		}
		else
		{
			MoveCurrentFigureObjectToViewingPosition();
		}
	}

	private void MoveFigureObjectToHanger(GameObject figureObject, Vector3 hangerPosition)
	{
		if (shopType != ShopType.Zinthos && shopType != ShopType.BeachBums && shopType != ShopType.StickyJoe && shopType != ShopType.LexToys)
		{
			figureObject.transform.DOMove(hangerPosition, 0.25f).SetEase(Ease.OutSine).OnComplete(delegate
			{
				figureObject.transform.DOMove(figureObject.GetComponent<ShopToyBox>().shelfPosition, 0.3f).SetEase(Ease.OutSine).OnComplete(delegate
				{
					FinishedHangerMove(figureObject);
				});
				figureObject.transform.DORotate(Vector3.zero, 0.2f).OnComplete(delegate
				{
					figureObject.GetComponent<ShopToyBox>().backOfBoxGroup.SetActive(false);
				});
			});
			figureObject.transform.DORotate(new Vector3(14f, 0f, 0f), 0.25f).SetEase(Ease.OutSine);
		}
		else
		{
			figureObject.transform.DOMove(figureObject.GetComponent<ShopToyBox>().shelfPosition, 0.3f).SetEase(Ease.OutSine).OnComplete(delegate
			{
				FinishedHangerMove(figureObject);
			});
			figureObject.transform.DORotate(Vector3.zero, 0.2f).OnComplete(delegate
			{
				figureObject.GetComponent<ShopToyBox>().backOfBoxGroup.SetActive(false);
				ResumeSimpleBob(figureObject.GetComponent<ShopToyBox>());
			});
		}
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_shop_figuresentback", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
	}

	private void MoveBackToHanger(GameObject figureObject)
	{
		currentFigureObject = null;
		viewingFigure = false;
		figureObject.transform.DOKill();
		ShopToyBox figureBox = figureObject.GetComponent<ShopToyBox>();
		figureBox.moving = true;
		figureBox.HideAbilityInfoBox();
		ShopUI.instance.HideBuyButton();
		TweenCallback openGlassCase = delegate
		{
			if (figureBox.underGlass && figureBox.glassObject != null)
			{
				Vector3 currentPos = figureBox.glassObject.transform.localPosition;
				figureBox.glassObject.transform.DOLocalMove(new Vector3(currentPos.x, 0.16f, currentPos.z), 0.2f).SetEase(Ease.OutSine).OnComplete(delegate
				{
					figureBox.glassObject.transform.DOLocalMove(currentPos, 0.2f).SetEase(Ease.OutSine).SetDelay(0.2f);
					figureObject.transform.DOMove(figureBox.shelfPosition, 0.3f).SetEase(Ease.OutSine).OnComplete(delegate
					{
						FinishedHangerMove(figureObject);
					});
					figureObject.transform.DORotate(Vector3.zero, 0.2f).OnComplete(delegate
					{
						figureBox.backOfBoxGroup.SetActive(false);
					});
					figureObject.transform.DORotate(new Vector3(14f, 0f, 0f), 0.25f).SetEase(Ease.OutSine);
					GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_shop_figuresentback", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
				});
			}
		};
		if (!figureBox.underGlass)
		{
			Vector3 hangerPosition = new Vector3(figureBox.shelfPosition.x, figureBox.shelfPosition.y + 0.26f, shopSetup.rackStartingZ - 3.6f);
			if (CurrentRack == figureBox.hangerRack)
			{
				MoveFigureObjectToHanger(figureObject, hangerPosition);
			}
			else
			{
				Vector3 cartPosition = ShopCart.instance.gameObject.transform.position;
				ShopCart.instance.gameObject.transform.DOMove(new Vector3(RackCenter(figureBox.hangerRack), cartPosition.y, cartPosition.z), 0.15f).OnComplete(delegate
				{
					MoveFigureObjectToHanger(figureObject, hangerPosition);
				});
				string[] cartScrollSFXNames = new string[3] { "sfx_shop_cartscroll1", "sfx_shop_cartscroll2", "sfx_shop_cartscroll3" };
				GFAudioManager.instance.PlayClipFromResources("Audio/SFX/" + cartScrollSFXNames[Random.Range(0, cartScrollSFXNames.Length)], GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
			}
		}
		else if (CurrentRack == figureBox.hangerRack)
		{
			openGlassCase();
		}
		else
		{
			Vector3 cartPosition2 = ShopCart.instance.gameObject.transform.position;
			ShopCart.instance.gameObject.transform.DOMove(new Vector3(RackCenter(figureBox.hangerRack), cartPosition2.y, cartPosition2.z), 0.15f).OnComplete(openGlassCase);
			string[] cartScrollSFXNames = new string[3] { "sfx_shop_cartscroll1", "sfx_shop_cartscroll2", "sfx_shop_cartscroll3" };
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/" + cartScrollSFXNames[Random.Range(0, cartScrollSFXNames.Length)], GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
		if (itemsInCartCount > 0)
		{
			ShopUI.instance.DisplayCheckOutButton();
		}
	}

	private void FinishedHangerMove(GameObject figureObject)
	{
		if (figureObject != null)
		{
			figureObject.GetComponent<ShopToyBox>().CreateHingeJoint();
		}
		viewingFigure = false;
		ShopUI.instance.HideBuyButton();
		finishedMove = true;
		figureObject.transform.parent = racksGroup.transform;
		figureObject.GetComponent<Rigidbody>().isKinematic = false;
		figureObject.GetComponent<ShopToyBox>().viewing = false;
		figureObject.GetComponent<ShopToyBox>().moving = false;
		if (figureObject.GetComponent<ShopToyBox>().figureBase != null)
		{
			figureObject.GetComponent<ShopToyBox>().figureBase.SetActive(false);
		}
		ShopUI.instance.changeText.text = (totalCurrency - TotalInCart()).ToString();
	}

	private void FinishedViewingMove(bool showDarkness = true, bool glassView = false)
	{
		viewingFigure = true;
		finishedMove = true;
		if (!showingDarkness && showDarkness)
		{
			showingDarkness = true;
			StopCoroutine("ShowDarkness");
			StopCoroutine("HideDarkness");
			StartCoroutine("ShowDarkness");
		}
		if (currentFigureObject != null)
		{
			currentFigureObject.transform.parent = ShopCart.instance.rotatingTransform;
			currentFigureObject.GetComponent<ShopToyBox>().viewing = !glassView;
			if (Tutorial.instance != null && Tutorial.instance.preventBuyButtonDisplay())
			{
				ShopUI.instance.HideBuyButton();
			}
			else
			{
				ShopUI.instance.DisplayBuyButton();
			}
			ShopUI.instance.UpdateCostText(currentFigureObject.GetComponent<ShopToyBox>().Cost().ToString());
		}
		ShopUI.instance.changeText.text = (totalCurrency - TotalInCart()).ToString();
	}

	private void FinishedMove()
	{
		finishedMove = true;
	}

	private void FinishedRotate()
	{
		finishedRotate = true;
	}

	[DebuggerHidden]
	private IEnumerator ShowDialogue(Conversation conversation, bool showExitButton = true, CityNPC cityNPC = null)
	{
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_dialogue_charcloseupsintro", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		DialogueTree dialogueSystem = ObjectPool.GetObjectFromResource<DialogueTree>("Prefabs/GUI/DialogueSystem", Vector3.zero, false);
		dialogueSystem.transform.parent = dialogueSystemParent;
		dialogueSystem.transform.localPosition = new Vector3(0f, 0f, -100f);
		dialogueSystem.gameObject.SetActive(true);
		dialogueSystem.Init(ShopUI.instance.GetComponent<Camera>(), conversation, showExitButton, cityNPC, false);
		while (dialogueSystem != null && dialogueSystem.gameObject.activeSelf)
		{
			yield return null;
		}
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_dialogue_charcloseupsoutro", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
	}

	public void AddSharedSpriteMaterial(Renderer stripeRenderer, Color stripeColor)
	{
		bool found = false;
		for (int i = 0; i < sharedStripeMaterials.Count; i++)
		{
			found |= stripeColor.CompareRGB(sharedStripeMaterials[i].GetColor("_Color"));
		}
		Material material;
		if (!found)
		{
			stripeRenderer.material.SetColor("_Color", stripeColor);
			material = stripeRenderer.material;
			material.name = material.name.Replace("(Instance)", string.Empty);
			sharedStripeMaterials.Add(material);
		}
		else
		{
			material = GetSharedStripeColoredMaterial(stripeColor);
			if (!(material != null))
			{
				return;
			}
		}
		stripeRenderer.sharedMaterial = material;
	}

	public Material GetSharedStripeColoredMaterial(Color stripeColor)
	{
		for (int i = 0; i < sharedStripeMaterials.Count; i++)
		{
			if (sharedStripeMaterials[i].GetColor("_Color").CompareRGB(stripeColor))
			{
				return sharedStripeMaterials[i];
			}
		}
		return null;
	}

	public void AddSharedFontMaterial(TextMeshPro textMesh, Color32 faceColor, Color32 outlineColor)
	{
		bool found = false;
		for (int i = 0; i < sharedFontMaterialRef.Count; i++)
		{
			if (sharedFontMaterialRef[i].faceColor.CompareRGB(faceColor))
			{
				found |= sharedFontMaterialRef[i].outlineColor.CompareRGB(outlineColor);
			}
		}
		if (found)
		{
			TextMeshPro sharedFontRef = GetSharedFontRef(faceColor, outlineColor);
			// Port-only: share only a material built on this text's own font atlas. LocalizedText swaps the box labels to
			// FREDFREDBURGER in FR/IT/ES/PT/TR/RU, so depending on Start order a ref could still carry the baveuse material
			// and the label rendered glyphs from the wrong atlas ("N_E_V" for RAVENA). A mismatch builds its own material below.
			if (sharedFontRef != null && textMesh.font != null && sharedFontRef.fontSharedMaterial.mainTexture == textMesh.font.atlas)
			{
				textMesh.fontSharedMaterial = sharedFontRef.fontSharedMaterial;
				return;
			}
			if (sharedFontRef == null)
			{
				return;
			}
		}
		textMesh.faceColor = faceColor;
		textMesh.outlineColor = outlineColor;
		Material fontSharedMaterial = textMesh.fontSharedMaterial;
		fontSharedMaterial.name = fontSharedMaterial.name.Replace("(Instance)", string.Empty);
		textMesh.fontSharedMaterial = fontSharedMaterial;
		sharedFontMaterialRef.Add(textMesh);
	}

	public TextMeshPro GetSharedFontRef(Color32 faceColor, Color32 outlineColor)
	{
		for (int i = 0; i < sharedFontMaterialRef.Count; i++)
		{
			if (sharedFontMaterialRef[i].faceColor.CompareRGB(faceColor) && sharedFontMaterialRef[i].outlineColor.CompareRGB(outlineColor))
			{
				return sharedFontMaterialRef[i];
			}
		}
		return null;
	}
}
