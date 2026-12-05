using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using TMPro;
using UnityEngine;

public class ShopToyBox : MonoBehaviour
{
	public bool isModChip;

	public Vector3 shelfPosition;

	public ShopFigure figureData;

	public bool inCart;

	public bool moving;

	public bool viewing;

	public bool isRevealBox;

	public int hangerRack;

	public int hangerNumber;

	public int hangerSpot;

	public bool underGlass;

	public bool hanging;

	public GameObject boxGroup;

	public GameObject glassObject;

	public Renderer[] figureRenderer;

	public int itemCartNumber;

	public Transform figureTrans;

	private Rigidbody rigidbody;

	private HingeJoint hingeJoint;

	private HingeJoint touchHingeJoint;

	private BoxCollider collider;

	public GameObject figure;

	public bool touched;

	public bool toyBoxInfront;

	public CharacterDefinition charDef;

	public bool didOverrideFigure;

	public GameObject backOfBoxGroup;

	public tk2dSprite figureIconSprite;

	public tk2dSprite figureClassSprite;

	public TextMeshPro figureNameText;

	public TextMeshPro figureLvlText;

	public CharacterViewStat healthStat;

	public CharacterViewStat attackStat;

	public CharacterViewStat dodgeStat;

	public CharacterViewStat luckStat;

	public tk2dSprite abilityBGSprite1;

	public tk2dSprite abilityBGSprite2;

	public tk2dSprite abilityBGSprite3;

	public tk2dSprite abilitySprite1;

	public tk2dSprite abilitySprite2;

	public tk2dSprite abilitySprite3;

	public tk2dUIItem abilityButton1;

	public tk2dUIItem abilityButton2;

	public tk2dUIItem abilityButton3;

	public GameObject frontOfBoxGroup;

	public TextMeshPro figureNameTextFront;

	public TextMeshPro figureLvlTextFront;

	public TextMeshPro figureLvlNumTextFront;

	public Transform boxBacking;

	public Transform boxCase;

	public Transform boxClass;

	public Transform boxColorFront;

	public Transform boxColorBack;

	public GameObject figureBase;

	public ModChipSelectPortrait modchipSelectPortrait;

	public GameObject modchipBronzeBox;

	public GameObject modchipSilverBox;

	public GameObject modchipGoldBox;

	public TextMeshPro modchipNameText;

	public TextMeshPro modchipDescText;

	public TextMeshPro modChipClassText;

	public GameObject[] nonBlindBoxObjects;

	public GameObject[] blindBoxObjects;

	public bool blindBox;

	public bool previouslyBlindBox;

	public bool alreadyRevealed;

	private AbilityInfoBox infoBox;

	private CharacterStatInfoBox statInfoBox;

	private Camera statButtonCamera;

	private Character _rolledCharacter;

	public MeshRenderer[] blindBoxRenderers;

	public bool isGoldBox;

	public int blindBoxCost;

	public bool forceIsNewFigure;

	public Character rolledCharacter
	{
		get
		{
			return _rolledCharacter;
		}
	}

	private void Awake()
	{
		shelfPosition = base.transform.position;
		hingeJoint = GetComponent<HingeJoint>();
		rigidbody = GetComponent<Rigidbody>();
		if (!isModChip)
		{
			figureLvlTextFront.enableCulling = true;
			figureLvlNumTextFront.enableCulling = true;
			if (healthStat != null && healthStat.uiItem != null)
			{
				statButtonCamera = CameraUtility.GetCameraForLayer(1 << healthStat.uiItem.gameObject.layer);
			}
		}
	}

	private void OnEnable()
	{
		if (healthStat != null && healthStat.uiItem != null)
		{
			healthStat.uiItem.OnClickUIItem += HandleStatClick;
			healthStat.uiItem.OnDown += HandleButtonDown;
			healthStat.uiItem.OnRelease += HandleButtonRelease;
		}
		if (attackStat != null && attackStat.uiItem != null)
		{
			attackStat.uiItem.OnClickUIItem += HandleStatClick;
			attackStat.uiItem.OnDown += HandleButtonDown;
			attackStat.uiItem.OnRelease += HandleButtonRelease;
		}
		if (dodgeStat != null && dodgeStat.uiItem != null)
		{
			dodgeStat.uiItem.OnClickUIItem += HandleStatClick;
			dodgeStat.uiItem.OnDown += HandleButtonDown;
			dodgeStat.uiItem.OnRelease += HandleButtonRelease;
		}
		if (luckStat != null && luckStat.uiItem != null)
		{
			luckStat.uiItem.OnClickUIItem += HandleStatClick;
			luckStat.uiItem.OnDown += HandleButtonDown;
			luckStat.uiItem.OnRelease += HandleButtonRelease;
		}
		if (abilityButton1 != null)
		{
			abilityButton1.OnClickUIItem += HandleAbilityButtonClick;
			abilityButton1.OnDown += HandleButtonDown;
			abilityButton1.OnRelease += HandleButtonRelease;
		}
		if (abilityButton2 != null)
		{
			abilityButton2.OnClickUIItem += HandleAbilityButtonClick;
			abilityButton2.OnDown += HandleButtonDown;
			abilityButton2.OnRelease += HandleButtonRelease;
		}
		if (abilityButton3 != null)
		{
			abilityButton3.OnClickUIItem += HandleAbilityButtonClick;
			abilityButton3.OnDown += HandleButtonDown;
			abilityButton3.OnRelease += HandleButtonRelease;
		}
	}

	private void OnDisable()
	{
		if (healthStat != null && healthStat.uiItem != null)
		{
			healthStat.uiItem.OnClickUIItem -= HandleStatClick;
			healthStat.uiItem.OnDown -= HandleButtonDown;
			healthStat.uiItem.OnRelease -= HandleButtonRelease;
		}
		if (attackStat != null && attackStat.uiItem != null)
		{
			attackStat.uiItem.OnClickUIItem -= HandleStatClick;
			attackStat.uiItem.OnDown -= HandleButtonDown;
			attackStat.uiItem.OnRelease -= HandleButtonRelease;
		}
		if (dodgeStat != null && dodgeStat.uiItem != null)
		{
			dodgeStat.uiItem.OnClickUIItem -= HandleStatClick;
			dodgeStat.uiItem.OnDown -= HandleButtonDown;
			dodgeStat.uiItem.OnRelease -= HandleButtonRelease;
		}
		if (luckStat != null && luckStat.uiItem != null)
		{
			luckStat.uiItem.OnClickUIItem -= HandleStatClick;
			luckStat.uiItem.OnDown -= HandleButtonDown;
			luckStat.uiItem.OnRelease -= HandleButtonRelease;
		}
		if (abilityButton1 != null)
		{
			abilityButton1.OnClickUIItem -= HandleAbilityButtonClick;
			abilityButton1.OnDown -= HandleButtonDown;
			abilityButton1.OnRelease -= HandleButtonRelease;
		}
		if (abilityButton2 != null)
		{
			abilityButton2.OnClickUIItem -= HandleAbilityButtonClick;
			abilityButton2.OnDown -= HandleButtonDown;
			abilityButton2.OnRelease -= HandleButtonRelease;
		}
		if (abilityButton3 != null)
		{
			abilityButton3.OnClickUIItem -= HandleAbilityButtonClick;
			abilityButton3.OnDown -= HandleButtonDown;
			abilityButton3.OnRelease -= HandleButtonRelease;
		}
	}

	private void HandleButtonDown()
	{
		if (ShopController.instance != null)
		{
			ShopController.instance.initialTouchOnButton = true;
		}
	}

	private void HandleButtonRelease()
	{
		if (ShopController.instance != null)
		{
			ShopController.instance.initialTouchOnButton = false;
		}
	}

	private void HandleStatClick(tk2dUIItem button)
	{
		CharacterViewStat component = button.GetComponent<CharacterViewStat>();
		if (component != null)
		{
			ShowStatInfoBox(component);
		}
	}

	private void ShowStatInfoBox(CharacterViewStat stat)
	{
		if (Mathf.Abs(180f - base.transform.rotation.eulerAngles.y) <= 5f)
		{
			stat.uiItem.enabled = false;
			if (statInfoBox == null)
			{
				statInfoBox = ObjectPool.GetObjectFromResource<CharacterStatInfoBox>("Prefabs/GUI/CharacterStatInfoBox_FigureBox", default(Vector3), true);
			}
			statInfoBox.Init(stat);
			statInfoBox.transform.parent = stat.transform;
			statInfoBox.transform.localPosition = Vector3.zero;
			statInfoBox.transform.localRotation = Quaternion.identity;
			statInfoBox.transform.localScale = Vector3.one;
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_tooltips", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
	}

	public void HideStatInfoBox()
	{
		if (statInfoBox != null)
		{
			statInfoBox.characterViewStat.uiItem.enabled = true;
			statInfoBox.Init(null);
			ObjectPool.PoolObject(statInfoBox.gameObject, false);
			statInfoBox = null;
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_tooltips", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
	}

	public void MakeBlindBox()
	{
		if (blindBoxRenderers.Length > 0)
		{
			for (int i = 0; i < blindBoxRenderers.Length; i++)
			{
				MeshRenderer meshRenderer = blindBoxRenderers[i];
				bool flag = meshRenderer.material.mainTexture.name.Contains("Gold");
				string text = null;
				if (!isGoldBox)
				{
					if (flag)
					{
						text = "Textures/BlindBox_Texture-" + tk2dSystem.CurrentPlatform;
					}
				}
				else if (!flag)
				{
					text = "Textures/BlindBox_GoldTexture-" + tk2dSystem.CurrentPlatform;
				}
				if (text != null)
				{
					Texture texture = Resources.Load<Texture>(text);
					if (texture != null)
					{
						meshRenderer.material.mainTexture = texture;
					}
				}
			}
		}
		for (int j = 0; j < blindBoxObjects.Length; j++)
		{
			blindBoxObjects[j].SetActive(true);
		}
		for (int k = 0; k < nonBlindBoxObjects.Length; k++)
		{
			nonBlindBoxObjects[k].SetActive(false);
		}
	}

	public void RemoveBlindBox()
	{
		for (int i = 0; i < blindBoxObjects.Length; i++)
		{
			blindBoxObjects[i].SetActive(false);
		}
		for (int j = 0; j < nonBlindBoxObjects.Length; j++)
		{
			nonBlindBoxObjects[j].SetActive(true);
		}
	}

	public void UpdateBoxForCharacter(CharacterDefinition charDef, bool newFigureReveal = false)
	{
		if (isModChip)
		{
			return;
		}
		if (ShopController.instance != null)
		{
			ShopController.instance.AddSharedSpriteMaterial(boxColorFront.GetComponent<Renderer>(), charDef.shopStripeColor);
			ShopController.instance.AddSharedSpriteMaterial(boxColorBack.GetComponent<Renderer>(), charDef.shopStripeColor);
		}
		else
		{
			boxColorFront.GetComponent<Renderer>().material.SetColor("_Color", charDef.shopStripeColor);
			boxColorBack.GetComponent<Renderer>().material.SetColor("_Color", charDef.shopStripeColor);
		}
		_rolledCharacter = new Character(-1);
		CharacterData data = CharacterRoller.RollCharacterData(charDef, _rolledCharacter.uid, figureData.characterUID, figureData.level);
		_rolledCharacter.Init(data);
		GameObject gameObject = Object.Instantiate(Resources.Load("Boxes/tb_class_" + charDef.characterClass.ToString().ToLower() + "_mesh")) as GameObject;
		boxClass.GetComponent<MeshFilter>().mesh = gameObject.GetComponent<MeshFilter>().mesh;
		GameObject gameObject2 = Object.Instantiate(Resources.Load("Boxes/tb_" + charDef.characterRarity.ToString().ToLower() + "_case_mesh")) as GameObject;
		boxCase.GetComponent<MeshFilter>().mesh = gameObject2.GetComponent<MeshFilter>().mesh;
		GameObject gameObject3 = Object.Instantiate(Resources.Load("Boxes/tb_" + charDef.characterRarity.ToString().ToLower() + "_backing_mesh")) as GameObject;
		boxBacking.GetComponent<MeshFilter>().mesh = gameObject3.GetComponent<MeshFilter>().mesh;
		Object.Destroy(gameObject);
		Object.Destroy(gameObject2);
		Object.Destroy(gameObject3);
		string text = charDef.shopFigurePath;
		if (string.IsNullOrEmpty(text))
		{
			text = GameManager.instance.characterDatabase.GetCharacter(0).shopFigurePath;
		}
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		figureTrans.gameObject.SetActive(false);
		if (figure != null)
		{
			Object.Destroy(figure);
		}
		figure = Object.Instantiate(Resources.Load(text)) as GameObject;
		figure.transform.parent = figureTrans.parent;
		figure.transform.localPosition = charDef.shopFigureOffset;
		figure.transform.localRotation = Quaternion.Euler(figureTrans.localRotation.eulerAngles + charDef.shopFigureRotationOffset);
		figure.transform.localScale = charDef.shopFigureScale;
		if (figure.GetComponent<ShopFigureModel>() != null)
		{
			figureBase = figure.GetComponent<ShopFigureModel>().figureBase;
			if (!newFigureReveal && figureBase != null)
			{
				figureBase.SetActive(false);
			}
		}
		figureNameTextFront.text = Language.Get(charDef.characterNameKey, "NPCS,FIGS");
		figureLvlTextFront.text = string.Concat(new object[4]
		{
			Language.Get("LVL", "MENUS,GUI"),
			" \n <size=18>",
			figureData.level,
			"</size>"
		});
		if (ShopController.instance != null)
		{
			ShopController.instance.AddSharedFontMaterial(figureNameTextFront, charDef.shopTextFaceColor, charDef.shopTextOutlineColor);
			if (!isRevealBox)
			{
				StartCoroutine("DelayRecheckFontMaterial");
			}
		}
		if (!isRevealBox)
		{
			base.gameObject.name = base.gameObject.name.Replace("(Clone)", string.Empty);
			base.gameObject.name = base.gameObject.name + "( " + figureData.characterAssetName + " )";
			figureRenderer = figure.GetComponentsInChildren<Renderer>();
		}
		figureIconSprite.SetSprite(charDef.portraitSprite);
		figureNameText.text = Language.Get(charDef.characterNameKey, "NPCS,FIGS");
		figureLvlText.text = figureData.level.ToString();
		figureData.cost = charDef.shopFigureCosts[Mathf.Max(0, figureData.level - 1)];
		figureData.ticketCost = charDef.shopFigureTicketCosts[Mathf.Max(0, figureData.level - 1)];
		healthStat.Init(_rolledCharacter);
		attackStat.Init(_rolledCharacter);
		dodgeStat.Init(_rolledCharacter);
		luckStat.Init(_rolledCharacter);
		List<AbilitySlot> orderedSlots = charDef.orderedSlots;
		AbilityDatabase abilityDatabase = GameManager.instance.abilityDatabase;
		if (orderedSlots.Count > 0)
		{
			AbilityData ability = abilityDatabase.GetAbility(orderedSlots[0].abilityId);
			SetAbilityButton(_rolledCharacter.abilities.Contains(ability) ? ability : null, 1);
		}
		if (orderedSlots.Count > 1)
		{
			AbilityData ability2 = abilityDatabase.GetAbility(orderedSlots[1].abilityId);
			SetAbilityButton(_rolledCharacter.abilities.Contains(ability2) ? ability2 : null, 2);
		}
		if (orderedSlots.Count > 2)
		{
			AbilityData ability3 = abilityDatabase.GetAbility(orderedSlots[2].abilityId);
			SetAbilityButton(_rolledCharacter.abilities.Contains(ability3) ? ability3 : null, 3);
		}
		figureNameText.faceColor = charDef.shopTextFaceColor;
		figureNameText.outlineColor = charDef.shopTextOutlineColor;
	}

	private void SetAbilityButton(AbilityData ability, int slot)
	{
		tk2dSprite tk2dSprite;
		tk2dSprite tk2dSprite2;
		switch (slot)
		{
		case 2:
			tk2dSprite = abilityBGSprite2;
			tk2dSprite2 = abilitySprite2;
			break;
		case 1:
			tk2dSprite = abilityBGSprite1;
			tk2dSprite2 = abilitySprite1;
			break;
		default:
			tk2dSprite = abilityBGSprite3;
			tk2dSprite2 = abilitySprite3;
			break;
		}
		if (ability == null)
		{
			tk2dSprite.SetSprite("TTG_battlebar_abilityicon_backing");
			tk2dSprite2.SetSprite("TTG_battlebar_abilityicon_lock");
			tk2dSprite2.scale = new Vector3(0.8f, 0.8f, 0.8f);
			return;
		}
		if (ability.castTime > 0f)
		{
			tk2dSprite.SetSprite("TTG_battlebar_abilityicon_backing_cast");
		}
		else if (ability.numChargesRequired > 0)
		{
			tk2dSprite.SetSprite("TTG_battlebar_abilityicon_backing_tripple");
		}
		else
		{
			tk2dSprite.SetSprite("TTG_battlebar_abilityicon_backing");
		}
		tk2dSprite2.SetSprite(ability.iconSprite);
		tk2dSprite2.scale = Vector3.one;
	}

	private void HandleAbilityButtonClick(tk2dUIItem button)
	{
		if (Mathf.Abs(180f - base.transform.rotation.eulerAngles.y) > 5f)
		{
			return;
		}
		if (infoBox == null)
		{
			infoBox = ObjectPool.GetObjectFromResource<AbilityInfoBox>("Prefabs/GUI/AbilityInfoBox_FigureBox", default(Vector3), true);
		}
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_tooltips", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		AbilityData abilityData = null;
		if (button == abilityButton1)
		{
			abilityData = GameManager.instance.abilityDatabase.GetAbility(charDef.orderedSlots[0].abilityId);
		}
		else if (button == abilityButton2)
		{
			abilityData = GameManager.instance.abilityDatabase.GetAbility(charDef.orderedSlots[1].abilityId);
		}
		else if (button == abilityButton3)
		{
			abilityData = GameManager.instance.abilityDatabase.GetAbility(charDef.orderedSlots[2].abilityId);
		}
		if (infoBox.abilityData != abilityData && _rolledCharacter.abilities.Contains(abilityData))
		{
			infoBox.Init(abilityData, _rolledCharacter);
			infoBox.transform.parent = button.transform;
			infoBox.transform.localPosition = Vector3.zero;
			infoBox.transform.localRotation = Quaternion.identity;
			infoBox.transform.localScale = Vector3.one;
		}
		else
		{
			HideAbilityInfoBox();
		}
	}

	[DebuggerHidden]
	private IEnumerator DelayRecheckFontMaterial()
	{
		yield return new WaitForEndOfFrame();
		if (figureNameTextFront != null && charDef != null)
		{
			ShopController.instance.AddSharedFontMaterial(figureNameTextFront, charDef.shopTextFaceColor, charDef.shopTextOutlineColor);
			ShopController.instance.AddSharedFontMaterial(figureLvlTextFront, new Color(1f, 1f, 1f, 1f), new Color(0f, 0f, 0f, 1f));
		}
	}

	public void HideAbilityInfoBox()
	{
		if (infoBox != null)
		{
			infoBox.Init(null, null);
			ObjectPool.PoolObject(infoBox.gameObject, false);
			infoBox = null;
		}
	}

	public int Cost()
	{
		if (!isModChip)
		{
			if (ShopController.isFlashSaleShop)
			{
				return figureData.ticketCost;
			}
			int num = figureData.cost;
			if (figureData.overrideFigure && didOverrideFigure)
			{
				num = figureData.overrideNewCost;
			}
			if (blindBox || previouslyBlindBox)
			{
				num = blindBoxCost;
			}
			if (ShopController.instance != null && ShopController.instance.discount > 0 && ShopController.instance.discount < 100)
			{
				num = (int)Mathf.Max(0f, (float)num * (float)(100 - ShopController.instance.discount) / 100f);
			}
			return num;
		}
		if (ShopController.isFlashSaleShop)
		{
			return modchipSelectPortrait.modChip.ticketCost;
		}
		return modchipSelectPortrait.modChip.cost;
	}

	private void Start()
	{
		if (!isModChip)
		{
			charDef = GameManager.instance.characterDatabase.GetCharacter(figureData.characterUID);
			if (isRevealBox)
			{
				return;
			}
			UpdateBoxForCharacter(charDef);
			if (blindBox)
			{
				MakeBlindBox();
			}
			else
			{
				RemoveBlindBox();
			}
		}
		if (hanging)
		{
			CreateHingeJoint();
		}
	}

	private void Update()
	{
		if (statInfoBox != null && PortPointer.MouseUp())
		{
			Collider2D collider2D = Physics2D.OverlapPoint(statButtonCamera.ScreenToWorldPoint(PortPointer.MousePos()));
			bool flag = true;
			if (collider2D != null)
			{
				tk2dUIItem component = collider2D.GetComponent<tk2dUIItem>();
				flag = component != null && component != healthStat.uiItem && component != attackStat.uiItem && component != dodgeStat.uiItem && component != luckStat.uiItem;
			}
			if (flag)
			{
				HideStatInfoBox();
			}
		}
		if (isRevealBox)
		{
			return;
		}
		if (!inCart && !moving && rigidbody.angularVelocity.x < 1f && rigidbody.angularVelocity.x > -1f)
		{
			if (!hanging || touched || base.transform.localEulerAngles.z <= 90f || base.transform.localEulerAngles.z >= 270f)
			{
				if (collider != null)
				{
					collider.enabled = true;
				}
			}
			else if (collider != null && base.transform.position.Equals(shelfPosition))
			{
				collider.enabled = false;
			}
			float y = (!isModChip) ? (-1.7f) : (-1f);
			Ray ray = new Ray(base.transform.position + base.transform.rotation * new Vector3(-0.4f, y, -0.1f), new Vector3(0f, 0f, -1f));
			Ray ray2 = new Ray(base.transform.position + base.transform.rotation * new Vector3(0.4f, y, -0.1f), new Vector3(0f, 0f, -1f));
			RaycastHit hitInfo;
			bool flag2 = Physics.Raycast(ray, out hitInfo, 1.2f, LayerMask.GetMask("Character"));
			RaycastHit hitInfo2;
			bool flag3 = Physics.Raycast(ray2, out hitInfo2, 1.2f, LayerMask.GetMask("Character"));
			bool flag4 = false;
			if (touched || !flag2 || !flag3)
			{
				toyBoxInfront = false;
			}
			else
			{
				bool flag5 = false;
				if (flag2)
				{
					Transform transform = hitInfo.collider.transform;
					if (transform != null && transform != base.transform && transform.gameObject.name.Contains("Box"))
					{
						flag5 = true;
						toyBoxInfront = true;
					}
				}
				if (flag3)
				{
					Transform transform2 = hitInfo2.collider.transform;
					if (transform2 != null && transform2 != base.transform && transform2.gameObject.name.Contains("Box"))
					{
						toyBoxInfront = true;
						flag5 = true;
					}
				}
				flag4 = flag5;
			}
			if (flag4)
			{
				HideRenderers();
				if (backOfBoxGroup != null && backOfBoxGroup.activeSelf)
				{
					backOfBoxGroup.SetActive(false);
				}
				if (frontOfBoxGroup != null && frontOfBoxGroup.activeSelf)
				{
					frontOfBoxGroup.SetActive(false);
				}
			}
			else
			{
				ShowRenderers();
				if (frontOfBoxGroup != null && !blindBox && !frontOfBoxGroup.activeSelf)
				{
					frontOfBoxGroup.SetActive(true);
				}
			}
		}
		else
		{
			ShowRenderers();
		}
		if (!isModChip && backOfBoxGroup != null)
		{
			if (base.transform.localEulerAngles.z <= 15f || base.transform.localEulerAngles.z >= 345f)
			{
				backOfBoxGroup.transform.parent.localPosition = Vector3.zero;
			}
			else
			{
				backOfBoxGroup.transform.parent.localPosition = new Vector3(0f, 0f, (!touched) ? (-0.01f) : (-0.011f));
			}
		}
		if (base.transform.position.y < -20f)
		{
			if (ShopController.instance != null)
			{
				ShopController.instance.allFigures.Remove(base.gameObject);
			}
			if (Tutorial.instance != null)
			{
				Tutorial.instance.NotifyHideToyBox(charDef);
			}
			base.gameObject.SetActive(false);
		}
	}

	public bool CanSelectBox()
	{
		if (!blindBox && !frontOfBoxGroup.activeSelf)
		{
			return false;
		}
		return true;
	}

	private void FixedUpdate()
	{
		if (isRevealBox)
		{
			return;
		}
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			UnityEngine.Debug.Break();
		}
		if (DialogueTree.instance != null && DialogueTree.instance.gameObject.activeInHierarchy)
		{
			return;
		}
		bool flag = Tutorial.instance != null && Tutorial.instance.PreventShopToyBoxMovement();
		if (ShopController.instance != null)
		{
			flag = ShopController.shopType == ShopType.Zinthos;
		}
		if (!touched || flag || underGlass)
		{
			return;
		}
		if (touchHingeJoint != null && hingeJoint != null)
		{
			Vector3 mousePosition = PortPointer.MousePos();
			Vector3 vector = Camera.main.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y, 0f - (Camera.main.transform.position.z - base.transform.position.z)));
			Vector3 connectedAnchor = hingeJoint.connectedAnchor;
			Vector3 normalized = (hingeJoint.connectedAnchor - new Vector3(vector.x, vector.y, connectedAnchor.z)).normalized;
			touchHingeJoint.connectedAnchor = hingeJoint.connectedAnchor + new Vector3(normalized.x * -1.4f, normalized.y * -1.4f, 0f);
		}
		else if (touchHingeJoint != null && !hanging)
		{
			Vector3 mousePosition2 = PortPointer.MousePos();
			Vector3 vector2 = Camera.main.ScreenToWorldPoint(new Vector3(mousePosition2.x, mousePosition2.y, 0f - (Camera.main.transform.position.z - base.transform.position.z)));
			touchHingeJoint.connectedAnchor = new Vector3(vector2.x, vector2.y, touchHingeJoint.connectedAnchor.z);
		}
		if (rigidbody.IsSleeping())
		{
			rigidbody.WakeUp();
		}
	}

	private void HideRenderers()
	{
		if (!isModChip)
		{
			if (figureRenderer != null)
			{
				for (int i = 0; i < figureRenderer.Length; i++)
				{
					figureRenderer[i].enabled = false;
				}
			}
		}
		else if (modchipSelectPortrait.gameObject.activeSelf)
		{
			modchipSelectPortrait.gameObject.SetActive(false);
		}
	}

	private void ShowRenderers()
	{
		if (isModChip)
		{
			modchipSelectPortrait.gameObject.SetActive(true);
		}
		else if (figureRenderer != null)
		{
			for (int i = 0; i < figureRenderer.Length; i++)
			{
				figureRenderer[i].enabled = true;
			}
		}
	}

	public bool isNewFigure()
	{
		if (forceIsNewFigure)
		{
			return true;
		}
		if (!isModChip || alreadyRevealed)
		{
			return !Player.instance.HasAcquiredCharacter(figureData.characterUID);
		}
		return !Player.instance.HasAcquiredItem(modchipSelectPortrait.modChip);
	}

	public bool OnlyGiveFigureToMission()
	{
		if (charDef != null && charDef.characterName.Contains("Harley"))
		{
			return true;
		}
		return false;
	}

	public bool isMissionFigure()
	{
		if (!blindBox && base.gameObject.activeInHierarchy && !(charDef == null))
		{
			return CheckIsMissionFigure(charDef.uid);
		}
		return false;
	}

	public static bool CheckIsMissionFigure(int charUID)
	{
		for (int i = 0; i < Player.instance.activeMissions.Count; i++)
		{
			MissionData missionData = Player.instance.activeMissions[i];
			Mission mission = GameManager.instance.communicatorDatabase.GetMission(missionData.uid);
			if (mission.sideType == MissionSideType.Collect)
			{
				Dictionary<int, int> dictionary = new Dictionary<int, int>();
				for (int j = 0; j < mission.collectUIDS.Count; j++)
				{
					int key = mission.collectUIDS[j];
					if (dictionary.ContainsKey(key))
					{
						int value = 1;
						dictionary.TryGetValue(key, out value);
						dictionary.Remove(key);
						dictionary.Add(key, value + 1);
					}
					else
					{
						dictionary.Add(key, 1);
					}
				}
				if (dictionary.ContainsKey(charUID))
				{
					int num = 0;
					for (int k = 0; k < missionData.collectedUIDs.Count; k++)
					{
						if (missionData.collectedUIDs[k] == charUID)
						{
							num++;
						}
					}
					int value2 = 0;
					dictionary.TryGetValue(charUID, out value2);
					if (num < value2)
					{
						return true;
					}
				}
			}
			if (mission.sideType == MissionSideType.Buy && mission.uid != 4)
			{
				if (mission.buyCharacterClass == CharacterClass.None)
				{
					return true;
				}
				CharacterDefinition character = GameManager.instance.characterDatabase.GetCharacter(charUID);
				if (mission.buyCharacterClass == character.characterClass && missionData.currentAmount < mission.amountNeeded)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void TouchedBox()
	{
		touched = true;
		Vector3 mousePosition = PortPointer.MousePos();
		CreateTouchJoint(Camera.main.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y, 0f - (Camera.main.transform.position.z - base.transform.position.z))));
	}

	public void UnTouchedBox()
	{
		touched = false;
		if (touchHingeJoint != null)
		{
			Object.Destroy(touchHingeJoint);
		}
	}

	public void CreateTouchJoint(Vector3 position)
	{
		if (inCart || (hingeJoint == null && hanging))
		{
			return;
		}
		if (touchHingeJoint == null)
		{
			touchHingeJoint = base.gameObject.AddComponent<HingeJoint>();
		}
		if (collider == null)
		{
			collider = base.gameObject.GetComponent<BoxCollider>();
		}
		touchHingeJoint.autoConfigureConnectedAnchor = false;
		position.z = ((!hanging) ? base.transform.localPosition : hingeJoint.connectedAnchor).z;
		touchHingeJoint.useMotor = hanging;
		touchHingeJoint.useSpring = hanging;
		Vector3 vector = base.transform.InverseTransformPoint(position);
		touchHingeJoint.anchor = new Vector3(vector.x, vector.y, 0f);
		touchHingeJoint.connectedAnchor = position;
		touchHingeJoint.axis = new Vector3(0f, 0f, 1f);
		touchHingeJoint.enableCollision = false;
		if (!hanging)
		{
			touchHingeJoint.breakForce = 6000f;
			touchHingeJoint.breakTorque = 6000f;
			touchHingeJoint.useLimits = true;
		}
		JointLimits limits = default(JointLimits);
		limits.min = 0f;
		limits.max = 180f;
		limits.bounceMinVelocity = 10000f;
		limits.contactDistance = 0.0001f;
		limits.bounciness = 0f;
		touchHingeJoint.limits = limits;
	}

	public void CreateHingeJoint()
	{
		if (hanging)
		{
			if (hingeJoint == null)
			{
				hingeJoint = base.gameObject.AddComponent<HingeJoint>();
			}
			rigidbody.velocity = Vector3.zero;
			rigidbody.angularVelocity = Vector3.zero;
			rigidbody.isKinematic = false;
			hingeJoint.connectedAnchor = shelfPosition;
			hingeJoint.axis = new Vector3(0f, 0f, 1f);
			JointLimits limits = default(JointLimits);
			limits.min = 0f;
			limits.max = 180f;
			limits.bounceMinVelocity = 10000f;
			limits.contactDistance = 0.0001f;
			limits.bounciness = 0f;
			hingeJoint.limits = limits;
			hingeJoint.useMotor = true;
		}
	}

	public void DestroyHingeJoint(bool makeKinematic = true, bool destroyJoint = true)
	{
		if (hingeJoint != null && destroyJoint)
		{
			Object.Destroy(hingeJoint);
		}
		UnTouchedBox();
		rigidbody.isKinematic = makeKinematic;
	}

	public void RandomShakeForce()
	{
		rigidbody.AddForceAtPosition(new Vector3(Random.Range(-8f, 8f), Random.Range(-8f, 8f), 0f), base.transform.position - new Vector3(0f, -1.5f, 0f));
	}
}
