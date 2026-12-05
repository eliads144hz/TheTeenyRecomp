using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class PreBattleParty : MonoBehaviour
{
	private Action<Character> CharacterSelected__BackingField;

	private Action DragStarted__BackingField;

	public tk2dSlicedSprite backingSprite;

	public List<MySquadSlot> slots;

	public CharacterInfoBox characterInfoBox;

	public Camera lowerCamera;

	public Camera upperCamera;

	public Camera upperPerspectiveCamera;

	public HandheldConsole handheldConsole;

	public AudioClip sfxOnDrag;

	public AudioClip sfxOnPlace;

	public AudioClip sfxOnRemove;

	public AudioClip sfxInfoPane;

	private MySquadSlot selectedSlot;

	private MySquadSlot prevSlotClick;

	private ShopFigureModel dragFigure;

	private Character dragCharacter;

	private Vector3 planePosition = Vector3.zero;

	private bool _isDragEnabled = true;

	private Player _player;

	private BattleDefinition _definition;

	public bool isDragEnabled
	{
		get
		{
			return _isDragEnabled;
		}
		set
		{
			_isDragEnabled = value;
		}
	}

	public Player player
	{
		get
		{
			return _player;
		}
		set
		{
			Init(value, _definition);
		}
	}

	public event Action<Character> CharacterSelected
	{
		add
		{
			CharacterSelected__BackingField = (Action<Character>)Delegate.Combine(CharacterSelected__BackingField, value);
		}
		remove
		{
			CharacterSelected__BackingField = (Action<Character>)Delegate.Remove(CharacterSelected__BackingField, value);
		}
	}

	public event Action DragStarted
	{
		add
		{
			DragStarted__BackingField = (Action)Delegate.Combine(DragStarted__BackingField, value);
		}
		remove
		{
			DragStarted__BackingField = (Action)Delegate.Remove(DragStarted__BackingField, value);
		}
	}

	private void Awake()
	{
		for (int i = 0; i < slots.Count; i++)
		{
			slots[i].uiItem.OnClickUIItem += HandleOnClickUIItem;
			slots[i].uiItem.OnExitUIItem += HandleOnExitUIItem;
		}
		if (characterInfoBox.gameObject.activeSelf)
		{
			characterInfoBox.gameObject.SetActive(false);
		}
	}

	private void OnEnable()
	{
		handheldConsole.leftArrow.uiItem.OnClickUIItem += HandleOnClickArrow;
		handheldConsole.leftArrow.uiItem.OnDownUIItem += HandleOnDownArrow;
		handheldConsole.centerArrow.uiItem.OnClickUIItem += HandleOnClickArrow;
		handheldConsole.centerArrow.uiItem.OnDownUIItem += HandleOnDownArrow;
		handheldConsole.rightArrow.uiItem.OnClickUIItem += HandleOnClickArrow;
		handheldConsole.rightArrow.uiItem.OnDownUIItem += HandleOnDownArrow;
	}

	private void OnDisable()
	{
		handheldConsole.leftArrow.uiItem.OnClickUIItem -= HandleOnClickArrow;
		handheldConsole.leftArrow.uiItem.OnDownUIItem -= HandleOnDownArrow;
		handheldConsole.centerArrow.uiItem.OnClickUIItem -= HandleOnClickArrow;
		handheldConsole.centerArrow.uiItem.OnDownUIItem -= HandleOnDownArrow;
		handheldConsole.rightArrow.uiItem.OnClickUIItem -= HandleOnClickArrow;
		handheldConsole.rightArrow.uiItem.OnDownUIItem -= HandleOnDownArrow;
	}

	private void Update()
	{
		if (dragFigure == null)
		{
			return;
		}
		if (PortPointer.MouseUp())
		{
			PreBattleArrow arrow = null;
			Ray ray = upperPerspectiveCamera.ScreenPointToRay(PortPointer.MousePos());
			RaycastHit[] hits = Physics.RaycastAll(ray, upperPerspectiveCamera.farClipPlane);
			for (int i = 0; i < hits.Length; i++)
			{
				if (hits[i].collider.tag.Equals("PreBattleArrow"))
				{
					arrow = hits[i].collider.GetComponent<PreBattleArrow>();
					break;
				}
			}
			dragFigure.gameObject.SetLayerRecursively(LayerMask.NameToLayer("Default"));
			if (arrow == null)
			{
				ObjectPool.PoolObject(dragFigure.gameObject, false);
				dragFigure.transform.localRotation = Quaternion.identity;
				dragFigure.transform.localScale = Vector3.one;
			}
			else
			{
				RemoveFromArrow(arrow);
				Tweener tween = dragFigure.transform.DOMove(arrow.figurePosition.position, 0.3f).SetEase(Ease.OutBounce);
				tween.OnUpdate(delegate
				{
					DropComplete(tween, arrow);
				});
				GFAudioManager.instance.PlayClip(sfxOnPlace, 1f, false, 0f, 128, GFAudioManager.SFX_GROUP, false);
				arrow.figureModel = dragFigure;
				arrow.character = dragCharacter;
				_player.AddToTeam(dragCharacter);
			}
			dragCharacter = null;
			dragFigure = null;
			handheldConsole.HideArrows();
			handheldConsole.classCircle.SetActive(true);
		}
		else
		{
			Plane plane = new Plane(Vector3.back, planePosition);
			Ray ray2 = upperPerspectiveCamera.ScreenPointToRay(PortPointer.MousePos());
			float enter;
			plane.Raycast(ray2, out enter);
			dragFigure.transform.position = ray2.GetPoint(enter) - new Vector3(0f, dragFigure.renderer.bounds.extents.y, 0f);
		}
	}

	private void OnDestroy()
	{
		if (_player != null)
		{
			_player.TeamChanged -= HandleTeamChanged;
		}
		_player = null;
	}

	public void Init(Player player, BattleDefinition definition)
	{
		if (_player == player)
		{
			return;
		}
		if (_player != null)
		{
			_player.TeamChanged -= HandleTeamChanged;
		}
		_player = player;
		_definition = definition;
		if (player != null)
		{
			player.TeamChanged += HandleTeamChanged;
			HandleTeamChanged();
		}
		if (_definition != null)
		{
			for (int i = 0; i < slots.Count; i++)
			{
				slots[i].showHealth = _definition.type == BattleType.Tournament;
			}
		}
	}

	// PORTDEBUG-TEMP (10.0d): env PORT_PREBATTLE_TEAM=uid,uid,uid puts those squad figures on the center/left/right pads the way a slot tap + pad tap does.
	public bool PortPlaceTeam() // PORTDEBUG-TEMP
	{
		string v = System.Environment.GetEnvironmentVariable("PORT_PREBATTLE_TEAM");
		if (string.IsNullOrEmpty(v)) return false;
		string[] uids = v.Split(',');
		PreBattleArrow[] pads = { handheldConsole.centerArrow, handheldConsole.leftArrow, handheldConsole.rightArrow };
		for (int i = 0; i < uids.Length && i < 3; i++)
		{
			selectedSlot = slots.Find((MySquadSlot s) => s.character != null && s.character.characterDefinition.uid.ToString() == uids[i]);
			if (selectedSlot == null) { UnityEngine.Debug.Log("[PortTeam] no squad slot for " + uids[i]); continue; }
			HandleOnClickArrow(pads[i].uiItem);
		}
		UnityEngine.Debug.Log("[PortTeam] team=" + string.Join(",", _player.activeTeam.ConvertAll((Character c) => c.characterDefinition.uid.ToString()).ToArray()));
		return true;
	}

	public void EnableButtons(bool enable = true)
	{
		for (int i = 0; i < slots.Count; i++)
		{
			slots[i].uiItem.enabled = enable;
		}
	}

	private void DropComplete(Tweener tween, PreBattleArrow arrow)
	{
		if (!arrow.effect.enabled && tween.fullPosition >= 0.15f && arrow.character != null)
		{
			arrow.effect.enabled = true;
		}
	}

	private void RemoveFromArrow(PreBattleArrow arrow)
	{
		if (arrow.character != null)
		{
			_player.RemoveFromTeam(arrow.character);
			ObjectPool.PoolObject(arrow.figureModel.gameObject, false);
			arrow.figureModel.transform.localRotation = Quaternion.identity;
			arrow.figureModel.transform.localScale = Vector3.one;
			arrow.effect.enabled = false;
			GFAudioManager.instance.PlayClip(sfxOnRemove, 1f, false, 0f, 128, GFAudioManager.SFX_GROUP, false);
			arrow.character = null;
			arrow.figureModel = null;
		}
	}

	private void HandleOnClickArrow(tk2dUIItem obj)
	{
		PreBattleArrow arrow = obj.GetComponent<PreBattleArrow>();
		if (arrow.character == null && selectedSlot != null && CanUseCharacterInBattle(selectedSlot.character) && !_player.activeTeam.Contains(selectedSlot.character))
		{
			ShopFigureModel figure = ObjectPool.GetObjectFromResource<ShopFigureModel>(selectedSlot.character.characterDefinition.shopFigurePath, Vector3.zero, true);
			figure.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
			figure.transform.localScale = new Vector3(0.7f, 0.7f, 0.7f);
			figure.transform.position = arrow.figurePosition.position;
			arrow.figureModel = figure;
			arrow.character = selectedSlot.character;
			arrow.effect.enabled = true;
			_player.AddToTeam(selectedSlot.character);
			handheldConsole.HideArrows();
			characterInfoBox.gameObject.SetActive(false);
			selectedSlot = null;
		}
	}

	private void HandleOnDownArrow(tk2dUIItem uiItem)
	{
		PreBattleArrow arrow = uiItem.GetComponent<PreBattleArrow>();
		if (arrow.character == null)
		{
			return;
		}
		dragFigure = arrow.figureModel;
		dragFigure.gameObject.SetLayerRecursively(LayerMask.NameToLayer("Character"));
		dragCharacter = arrow.character;
		_player.RemoveFromTeam(arrow.character);
		GFAudioManager.instance.PlayClip(sfxOnRemove, 1f, false, 0f, 128, GFAudioManager.SFX_GROUP, false);
		planePosition = Vector3.zero;
		planePosition.z = dragFigure.transform.position.z;
		Update();
		arrow.figureModel = null;
		arrow.character = null;
		arrow.effect.enabled = false;
		handheldConsole.ShowArrows();
		handheldConsole.classCircle.SetActive(false);
	}

	private void HandleOnClickUIItem(tk2dUIItem obj)
	{
		selectedSlot = obj.GetComponent<MySquadSlot>();
		if (characterInfoBox.gameObject.activeSelf && selectedSlot == prevSlotClick)
		{
			characterInfoBox.gameObject.SetActive(false);
			selectedSlot = null;
			GFAudioManager.instance.PlayClip(sfxInfoPane, 1f, false, 0f, 128, GFAudioManager.SFX_GROUP, false);
			handheldConsole.HideArrows();
			handheldConsole.classCircle.SetActive(true);
			if (CharacterSelected__BackingField != null)
			{
				CharacterSelected__BackingField(null);
			}
		}
		else
		{
			Vector3 point = upperCamera.ScreenToWorldPoint(lowerCamera.WorldToScreenPoint(selectedSlot.transform.position + (Vector3)new Vector2(0f, 32f)));
			characterInfoBox.transform.position = new Vector3(point.x, point.y, characterInfoBox.transform.position.z);
			characterInfoBox.Init(selectedSlot.character);
			characterInfoBox.gameObject.SetActive(true);
			GFAudioManager.instance.PlayClip(sfxInfoPane, 1f, false, 0f, 128, GFAudioManager.SFX_GROUP, false);
			handheldConsole.ShowArrows();
			handheldConsole.classCircle.SetActive(false);
			if (CharacterSelected__BackingField != null)
			{
				CharacterSelected__BackingField(selectedSlot.character);
			}
		}
		prevSlotClick = selectedSlot;
	}

	private void HandleOnExitUIItem(tk2dUIItem obj)
	{
		MySquadSlot slot = obj.GetComponent<MySquadSlot>();
		if (!_isDragEnabled || slot.character == null || _player.IsCharacterInTeam(slot.character) || !CanUseCharacterInBattle(slot.character))
		{
			return;
		}
		if (characterInfoBox.gameObject.activeSelf)
		{
			characterInfoBox.gameObject.SetActive(false);
			selectedSlot = null;
		}
		handheldConsole.ShowArrows();
		handheldConsole.classCircle.SetActive(false);
		planePosition = Vector3.zero;
		dragCharacter = slot.character;
		dragFigure = ObjectPool.GetObjectFromResource<ShopFigureModel>(slot.character.characterDefinition.shopFigurePath, Vector3.zero, true);
		dragFigure.gameObject.SetLayerRecursively(LayerMask.NameToLayer("Character"));
		dragFigure.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
		dragFigure.transform.localScale = new Vector3(0.7f, 0.7f, 0.7f);
		Update();
		GFAudioManager.instance.PlayClip(sfxOnDrag, 1f, false, 0f, 128, GFAudioManager.SFX_GROUP, false);
		if (DragStarted__BackingField != null)
		{
			DragStarted__BackingField();
		}
	}

	private bool CanUseCharacterInBattle(Character character)
	{
		bool result = character.characterDefinition.canUseInBattle && !character.isDead;
		if (_definition != null && _definition.battleConditions != null && _definition.battleConditions.Count > 0)
		{
			bool met = false;
			for (int i = 0; i < _definition.battleConditions.Count; i++)
			{
				NPCBattleCondition condition = _definition.battleConditions[i];
				if (condition.type == NPCBattleConditionType.Character)
				{
					CharacterDefinition required = GameManager.instance.characterDatabase.GetCharacter(condition.uid);
					met |= character.characterDefinition.characterName.ToLower().Contains(required.characterName.ToLower());
				}
				if (condition.type == NPCBattleConditionType.MinLevel)
				{
					met |= condition.amount <= character.level;
				}
				if (condition.type == NPCBattleConditionType.GoldAbility)
				{
					met |= condition.amount <= character.shinyRank;
				}
				if (condition.type == NPCBattleConditionType.Is80sFigure)
				{
					met |= character.characterDefinition.is80sFigure;
				}
				if (condition.type == NPCBattleConditionType.IsVillainFigure)
				{
					met |= character.characterDefinition.isVillainFigure;
				}
			}
			result = met && !character.isDead;
		}
		return result;
	}

	private void HandleTeamChanged()
	{
		for (int i = 0; i < slots.Count; i++)
		{
			MySquadSlot slot = slots[i];
			Color color;
			if (i < _player.activeParty.Count)
			{
				slot.Init(_player.activeParty[i]);
				if (CanUseCharacterInBattle(_player.activeParty[i]))
				{
					color = _player.IsCharacterInTeam(_player.activeParty[i]) ? new Color(0.5f, 0.5f, 0.5f) : Color.white;
				}
				else
				{
					color = new Color(0.5f, 0.5f, 0.5f);
				}
			}
			else
			{
				slot.Init(null);
				color = Color.white;
			}
			slots[i].portraitSprite.color = color;
		}
		handheldConsole.classCircle.SetActive(true);
	}
}
