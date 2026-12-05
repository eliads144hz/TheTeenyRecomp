using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MySquad : MonoBehaviour
{
	private Action<Character> CharacterSelected__BackingField;

	public Animator animator;

	public tk2dSlicedSprite backingSprite;

	public TextMeshPro titleText;

	public CharacterInfoBox characterInfoBox;

	public List<MySquadSlot> slots;

	private bool cityMySquad = true;

	private bool tournamentMySquad;

	private MySquadSlot selectedSlot;

	private MySquadSlot prevSlotClick;

	private Action OnHide__BackingField;

	private Action OnShow__BackingField;

	private Player _player;

	public Player player
	{
		get
		{
			return _player;
		}
		set
		{
			if (_player != value)
			{
				cityMySquad = false;
				tournamentMySquad = false;
				if (_player != null)
				{
					_player.PartyChanged -= HandlePartyChanged;
				}
				_player = value;
				if (value != null)
				{
					value.PartyChanged += HandlePartyChanged;
					HandlePartyChanged();
				}
			}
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

	public event Action OnHide
	{
		add
		{
			OnHide__BackingField = (Action)Delegate.Combine(OnHide__BackingField, value);
		}
		remove
		{
			OnHide__BackingField = (Action)Delegate.Remove(OnHide__BackingField, value);
		}
	}

	public event Action OnShow
	{
		add
		{
			OnShow__BackingField = (Action)Delegate.Combine(OnShow__BackingField, value);
		}
		remove
		{
			OnShow__BackingField = (Action)Delegate.Remove(OnShow__BackingField, value);
		}
	}

	private void Awake()
	{
		if (animator == null)
		{
			animator = GetComponent<Animator>();
		}
		int count = slots.Count;
		for (int i = 0; i < count; i++)
		{
			slots[i].uiItem.OnClickUIItem += HandleOnClickUIItem;
		}
		if (characterInfoBox != null && characterInfoBox.gameObject.activeSelf)
		{
			characterInfoBox.gameObject.SetActive(false);
		}
	}

	private void OnDestroy()
	{
		if (_player != null)
		{
			_player.PartyChanged -= HandlePartyChanged;
		}
		int count = slots.Count;
		for (int i = 0; i < count; i++)
		{
			slots[i].uiItem.OnClickUIItem -= HandleOnClickUIItem;
		}
		if (cityMySquad && CityButtonEventHelper.instance != null)
		{
			CityButtonEventHelper.instance.tk2dUIItemOnDown -= Handletk2dUIItemOnDown;
		}
		CharacterSelected__BackingField = null;
		OnShow__BackingField = null;
		_player = null;
		OnHide__BackingField = null;
	}

	private void HandleOnClickUIItem(tk2dUIItem obj)
	{
		MySquadSlot component = obj.GetComponent<MySquadSlot>();
		if (component.character != null && cityMySquad)
		{
			selectedSlot = component;
			if (characterInfoBox.gameObject.activeSelf && selectedSlot == prevSlotClick)
			{
				characterInfoBox.gameObject.SetActive(false);
				selectedSlot = null;
			}
			else
			{
				Vector3 position = GUICamera.instance.camera.WorldToScreenPoint(component.transform.position + (Vector3)new Vector2(0f, 32f));
				position = GUICamera.instance.camera.ScreenToWorldPoint(position);
				characterInfoBox.transform.position = new Vector3(position.x, position.y, characterInfoBox.transform.position.z);
				characterInfoBox.Init(component.character);
				characterInfoBox.gameObject.SetActive(true);
			}
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_tooltips", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
			prevSlotClick = selectedSlot;
		}
		if (component.character != null)
		{
			OnCharacterSelected(component.character);
		}
	}

	public void Init(Player player, bool isCity = false, bool isTournament = false)
	{
		if (_player != player)
		{
			cityMySquad = isCity;
			tournamentMySquad = isTournament;
			if (isCity)
			{
				CityButtonEventHelper.instance.tk2dUIItemOnDown += Handletk2dUIItemOnDown;
			}
			if (_player != null)
			{
				_player.PartyChanged -= HandlePartyChanged;
			}
			_player = player;
			if (player != null)
			{
				player.PartyChanged += HandlePartyChanged;
				HandlePartyChanged();
			}
		}
	}

	public void EnableSlotButtons(bool enable = true)
	{
		int count = slots.Count;
		for (int i = 0; i < count; i++)
		{
			slots[i].uiItem.enabled = enable;
		}
	}

	private void Handletk2dUIItemOnDown(tk2dUIItem uiItem)
	{
		if (!uiItem.gameObject.name.Contains("MySquadSlot") && !uiItem.gameObject.name.Contains("Tab_Button") && !uiItem.gameObject.name.Contains("AbilityButton") && !uiItem.gameObject.name.Contains("ClassIcon"))
		{
			HideNow();
		}
	}

	private void HandlePartyChanged()
	{
		int count = slots.Count;
		for (int i = 0; i < count; i++)
		{
			slots[i].Init((i < _player.activeParty.Count) ? _player.activeParty[i] : null);
			slots[i].showHealth = tournamentMySquad;
		}
	}

	private void ShowPortraits()
	{
		int count = slots.Count;
		for (int i = 0; i < count; i++)
		{
			slots[i].portraitRenderer.enabled = true;
		}
	}

	private void HidePortraits()
	{
		int count = slots.Count;
		for (int i = 0; i < count; i++)
		{
			slots[i].portraitRenderer.enabled = false;
		}
	}

	public void ToggleShowHide()
	{
		if (characterInfoBox.gameObject.activeSelf)
		{
			characterInfoBox.gameObject.SetActive(false);
			selectedSlot = null;
		}
		if (animator.GetCurrentAnimatorStateInfo(0).IsName("MySquad_Intro") && animator.GetCurrentAnimatorStateInfo(0).normalizedTime > 0.8f)
		{
			HideNow();
		}
		else
		{
			ShowNow();
		}
	}

	public void HideNow()
	{
		if (characterInfoBox.gameObject.activeSelf)
		{
			characterInfoBox.gameObject.SetActive(false);
			selectedSlot = null;
		}
		if (animator.GetCurrentAnimatorStateInfo(0).IsName((!tournamentMySquad) ? "MySquad_Intro" : "MySquad_Intro_big"))
		{
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_gui_partybar_close", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
			animator.Play((!tournamentMySquad) ? "MySquad_outro" : "MySquad_outro_big");
			if (OnHide__BackingField != null)
			{
				OnHide__BackingField();
			}
		}
	}

	public void ShowNow()
	{
		if (animator.GetCurrentAnimatorStateInfo(0).IsName((!tournamentMySquad) ? "MySquad_outro" : "MySquad_outro_big"))
		{
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_gui_partybar_open", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
			ShowPortraits();
			animator.Play((!tournamentMySquad) ? "MySquad_Intro" : "MySquad_Intro_big");
			if (OnShow__BackingField != null)
			{
				OnShow__BackingField();
			}
		}
	}

	protected void OnCharacterSelected(Character character)
	{
		if (CharacterSelected__BackingField != null)
		{
			CharacterSelected__BackingField(character);
		}
	}
}
