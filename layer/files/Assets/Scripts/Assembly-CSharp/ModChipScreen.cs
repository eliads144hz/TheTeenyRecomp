using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class ModChipScreen : MonoBehaviour
{
	private static Dictionary<CharacterClass, string> classRestrictionKeys;

	private static Dictionary<AbilityType, string> abilityRestrictionKeys;

	public TextMeshPro headerText;

	public PageControllerModChip modChipSelector;

	public ModChipDescriptionBox leftDescriptionBox;

	public ModChipDescriptionBox rightDescriptionBox;

	public Collider2D dropTarget;

	public tk2dUIItem equippedModChipButton;

	public Transform leftDescriptionBoxAnchor;

	public Transform rightDescriptionBoxAnchor;

	public ModelViewer modelViewer;

	public ModelViewerCamera modelViewerCamera;

	public float shakeDuration;

	public Vector3 shakeStrength;

	public int shakeVibrato;

	public float shakeRandomness;

	public tk2dCameraAnchor lowerLeftAnchor;

	public tk2dCameraAnchor lowerCenterAnchor;

	public tk2dCameraAnchor lowerRightAnchor;

	private ModChipSelectPortrait selectedPortrait;

	private Player _player;

	private Character _character;

	public Player player
	{
		get
		{
			return _player;
		}
		set
		{
			Init(value, null);
		}
	}

	public Character character
	{
		get
		{
			return _character;
		}
		set
		{
			Init(_player, value);
		}
	}

	static ModChipScreen()
	{
		classRestrictionKeys = new Dictionary<CharacterClass, string>();
		classRestrictionKeys.Add((CharacterClass)5, "RESTRICT_BEAST");
		classRestrictionKeys.Add((CharacterClass)0, "RESTRICT_CUTE");
		classRestrictionKeys.Add((CharacterClass)1, "RESTRICT_DARK_ARTS");
		classRestrictionKeys.Add((CharacterClass)4, "RESTRICT_MARTIAL_ARTS");
		classRestrictionKeys.Add((CharacterClass)6, "RESTRICT_NONE");
		classRestrictionKeys.Add((CharacterClass)2, "RESTRICT_SUPER");
		classRestrictionKeys.Add((CharacterClass)3, "RESTRICT_TECH");
		abilityRestrictionKeys = new Dictionary<AbilityType, string>();
		abilityRestrictionKeys.Add((AbilityType)4, "RESTRICT_HEALING");
	}

	public ModChipScreen()
	{
		shakeDuration = 0.5f;
		shakeStrength = new Vector3(0.075f, 0.075f, 0f);
		shakeVibrato = 20;
		shakeRandomness = 90f;
	}

	private void Awake()
	{
		leftDescriptionBox.gameObject.SetActive(false);
		rightDescriptionBox.gameObject.SetActive(false);
		modChipSelector.Init(InitPortrait);
	}

	private void Start()
	{
		modChipSelector.ForceUpdate();
		HandleInventoryChanged();
	}

	private void OnEnable()
	{
		modChipSelector.PageDragStarted += HandlePageDragStarted;
		modChipSelector.DragStarted += HandleDragStarted;
		modChipSelector.DragFinished += HandleDragFinished;
		modChipSelector.PortraitSelected += HandlePortraitSelected;
		equippedModChipButton.OnClick += HandleEquippedModChipClick;
		Vector3 position = tk2dCamera.CameraForLayer(leftDescriptionBoxAnchor.gameObject.layer).ScreenCamera.WorldToScreenPoint(leftDescriptionBoxAnchor.position);
		position = tk2dCamera.CameraForLayer(leftDescriptionBox.gameObject.layer).ScreenCamera.ScreenToWorldPoint(position);
		Vector3 position2 = leftDescriptionBox.transform.position;
		position2.x = position.x + 26f;
		position2.y = position.y + -15f;
		leftDescriptionBox.transform.position = position2;
		position = tk2dCamera.CameraForLayer(rightDescriptionBoxAnchor.gameObject.layer).ScreenCamera.WorldToScreenPoint(rightDescriptionBoxAnchor.position);
		position = tk2dCamera.CameraForLayer(rightDescriptionBox.gameObject.layer).ScreenCamera.ScreenToWorldPoint(position);
		Vector3 position3 = rightDescriptionBox.transform.position;
		position3.x = position.x + -130f;
		position3.y = position.y + 126f;
		rightDescriptionBox.transform.position = position3;
		if (_character != null && _character.modChip != null)
		{
			rightDescriptionBox.Init(_character.modChip);
			rightDescriptionBox.gameObject.SetActive(true);
		}
	}

	private void OnDisable()
	{
		modChipSelector.PageDragStarted -= HandlePageDragStarted;
		modChipSelector.DragStarted -= HandleDragStarted;
		modChipSelector.DragFinished -= HandleDragFinished;
		modChipSelector.PortraitSelected -= HandlePortraitSelected;
		equippedModChipButton.OnClick -= HandleEquippedModChipClick;
		selectedPortrait = null;
		leftDescriptionBox.gameObject.SetActive(false);
		rightDescriptionBox.gameObject.SetActive(false);
		TutorialManager.RemoveTutorialHands();
	}

	private void OnDestroy()
	{
		if (_player != null)
		{
			_player.InventoryChanged -= HandleInventoryChanged;
		}
	}

	public void Init(Player player, Character character = null)
	{
		if (_player != player)
		{
			if (_player != null)
			{
				_player.InventoryChanged -= HandleInventoryChanged;
			}
			_player = player;
			if (player != null)
			{
				player.InventoryChanged += HandleInventoryChanged;
			}
			HandleInventoryChanged();
		}
		else if (_character == character)
		{
			return;
		}
		if (_character != character)
		{
			_character = character;
		}
	}

	private void InitPortrait(ModChipSelectPortrait portrait, ModChipDefinition modChip)
	{
		portrait.modChip = modChip;
	}

	private bool IsModChipValid(ModChipDefinition modChip)
	{
		if (modChip.classRestrictions.Count > 0 && !modChip.classRestrictions.Contains(_character.characterDefinition.characterClass))
		{
			return false;
		}
		if ((int)modChip.abilityTypeRestriction != 7 && _character.abilities.Find((AbilityData x) => x.type == modChip.abilityTypeRestriction) == null)
		{
			return false;
		}
		if (modChip.castingRestriction && _character.abilities.Find((AbilityData x) => x.castTime > 0f) == null)
		{
			return false;
		}
		return true;
	}

	private void HandlePageDragStarted()
	{
		TutorialManager.RemoveTutorialHands();
		if (selectedPortrait != null)
		{
			selectedPortrait.animator.Play("Idle");
			selectedPortrait = null;
			leftDescriptionBox.gameObject.SetActive(false);
		}
	}

	private void HandleDragStarted(ModChipSelectPortrait portrait)
	{
		HandlePageDragStarted();
	}

	private void HandlePortraitSelected(ModChipSelectPortrait portrait)
	{
		if (selectedPortrait != null)
		{
			selectedPortrait.animator.Play("Idle");
			leftDescriptionBox.gameObject.SetActive(false);
		}
		if (portrait == selectedPortrait)
		{
			selectedPortrait = null;
			TutorialManager.RemoveTutorialHands();
			return;
		}
		selectedPortrait = portrait;
		portrait.animator.Play("Selected");
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_modchipscreen_info", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		leftDescriptionBox.Init(portrait.modChip);
		leftDescriptionBox.gameObject.SetActive(true);
		if (!Player.instance.HasTriggered("firstModChipEquipped"))
		{
			TutorialManager.ShowDrag(selectedPortrait.transform, dropTarget.transform);
		}
	}

	private void HandleEquippedModChipClick()
	{
	}

	private void HandleDragFinished(ModChipSelectPortrait portrait)
	{
		Ray ray = modelViewerCamera.camera.ScreenPointToRay(modChipSelector.upperCamera.WorldToScreenPoint(portrait.transform.position));
		Plane plane = new Plane(Vector3.back, Vector3.zero);
		float enter;
		plane.Raycast(ray, out enter);
		Collider2D[] array = Physics2D.OverlapPointAll(ray.GetPoint(enter), 1 << LayerMask.NameToLayer("Default"));
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == dropTarget)
			{
				StartCoroutine(EquipModChip(portrait.modChip));
				break;
			}
		}
	}

	[DebuggerHidden]
	private IEnumerator ShowInvalidModChipWarning(ModChipDefinition modChip)
	{
		string message = string.Empty;
		if (modChip.classRestrictions.Count > 0 && !modChip.classRestrictions.Contains(_character.characterDefinition.characterClass))
		{
			message = Language.Get(classRestrictionKeys[modChip.classRestrictions[0]], "MENUS,GUI");
		}
		else if ((int)modChip.abilityTypeRestriction != 7 && _character.abilities.Find((AbilityData x) => x.type == modChip.abilityTypeRestriction) == null)
		{
			message = Language.Get(abilityRestrictionKeys[modChip.abilityTypeRestriction], "MENUS,GUI");
		}
		else if (modChip.castingRestriction && _character.abilities.Find((AbilityData x) => x.castTime > 0f) == null)
		{
			message = Language.Get("RESTRICT_CHARGE_UP", "MENUS,GUI");
		}
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_modchipscreen_warning", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		PopupDialog dialog = ObjectPool.GetObjectFromResource<PopupDialog>("Prefabs/GUI/PopUP_Window", Vector3.zero, false);
		dialog.transform.parent = GUICamera.instance.anchorMiddleCenter;
		dialog.gameObject.SetLayerRecursively(LayerMask.NameToLayer("UI4"));
		dialog.transform.localPosition = new Vector3(0f, 0f, -300f);
		dialog.descriptionText.text = message;
		dialog.gameObject.SetActive(true);
		yield return new WaitForInactive(dialog.gameObject);
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_modchipscreen_warning_exit", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
	}

	[DebuggerHidden]
	private IEnumerator EquipModChip(ModChipDefinition modChip)
	{
		bool doEquip = true;
		if (!IsModChipValid(modChip))
		{
			yield return StartCoroutine(ShowInvalidModChipWarning(modChip));
			doEquip = false;
		}
		else if (_character.modChip != null)
		{
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_modchipscreen_warning", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
			PopupDialog dialog = ObjectPool.GetObjectFromResource<PopupDialog>("Prefabs/GUI/PopUP_Window", Vector3.zero, false);
			dialog.transform.parent = GUICamera.instance.anchorMiddleCenter;
			dialog.gameObject.SetLayerRecursively(LayerMask.NameToLayer("UI4"));
			dialog.transform.localPosition = new Vector3(0f, 0f, -300f);
			dialog.descriptionText.text = Language.Get("MODCHIPDESTROYED", "MENUS,GUI");
			dialog.gameObject.SetActive(true);
			yield return new WaitForInactive(dialog.gameObject);
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_modchipscreen_warning_exit", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
			doEquip = dialog.isConfirmed;
		}
		if (!doEquip)
		{
			yield break;
		}
		_player.RemoveItem(modChip);
		_character.EquipModChip(modChip);
		modelViewer.transform.DOShakePosition(shakeDuration, shakeStrength, shakeVibrato, shakeRandomness, false);
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_modchipscreen_install", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		Transform transform = ObjectPool.GetObjectFromResource("Prefabs/FX/ModChip_techlines_fx", Vector3.zero, false).transform;
		transform.parent = modelViewer.transform.GetChild(0);
		transform.localRotation = Quaternion.identity;
		transform.localPosition = new Vector3(0f, -0.01f, 0f);
		transform.gameObject.SetActive(true);
		Vector3 vector = modChipSelector.upperCamera.ScreenToWorldPoint(modelViewerCamera.camera.WorldToScreenPoint(modelViewer.transform.GetChild(0).position));
		Vector3 zero = Vector3.zero;
		float x;
		float y;
		if (Random.value >= 0.5f)
		{
			x = (float)Random.Range(-27, 27);
			if (Random.value >= 0.5f)
			{
				y = 27f;
				zero.x = 5f;
			}
			else
			{
				y = -27f;
				zero.x = 355f;
			}
		}
		else
		{
			if (Random.value >= 0.5f)
			{
				x = 27f;
				zero.y = 355f;
			}
			else
			{
				x = -27f;
				zero.y = 5f;
			}
			y = (float)Random.Range(-27, 27);
		}
		Transform transform2 = ObjectPool.GetObjectFromResource("Prefabs/FX/ModChip_Spark", Vector3.zero, false).transform;
		transform2.position = new Vector3(vector.x + x, vector.y + y, 0f);
		transform2.localRotation = Quaternion.Euler(zero);
		transform2.gameObject.SetActive(true);
		rightDescriptionBox.Init(modChip);
		rightDescriptionBox.gameObject.SetActive(true);
		rightDescriptionBox.animator.Play("Intro", 0, 0f);
		if (!Player.instance.HasTriggered("firstModChipEquipped"))
		{
			Player.instance.SetTrigger("firstModChipEquipped");
		}
	}

	private void HandleInventoryChanged()
	{
		if (_player != null)
		{
			modChipSelector.SetList(_player.inventory.FindAll((InventoryItem obj) => obj.item is ModChipDefinition).ConvertAll((InventoryItem input) => input.item as ModChipDefinition));
		}
	}
}
