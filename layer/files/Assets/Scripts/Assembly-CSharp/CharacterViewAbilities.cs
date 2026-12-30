using System.Collections.Generic;
using UnityEngine;

public class CharacterViewAbilities : MonoBehaviour
{
	public List<CharacterViewAbilityButton> buttons;

	public bool trackCharacterUpdates;

	private AbilityInfoBox infoBox;

	private Camera buttonCamera;

	private Character _character;

	public Character character
	{
		get
		{
			return _character;
		}
		set
		{
			Init(value);
		}
	}

	private void Start()
	{
		buttonCamera = tk2dCamera.CameraForLayer(buttons[0].uiItem.gameObject.layer).ScreenCamera;
	}

	private void OnEnable()
	{
		for (int i = 0; i < buttons.Count; i++)
		{
			buttons[i].uiItem.OnClickUIItem += HandleAbilityClick;
		}
	}

	private void OnDisable()
	{
		for (int i = 0; i < buttons.Count; i++)
		{
			buttons[i].uiItem.OnClickUIItem -= HandleAbilityClick;
		}
	}

	private void OnDestroy()
	{
		if (_character != null)
		{
			_character.Updated -= HandleCharacterUpdated;
			_character = null;
		}
	}

	private void Update()
	{
		if (infoBox == null || !PortPointer.MouseUp()) // Port-only: PortPointer (mouse + key/pad taps) instead of raw Input
		{
			return;
		}
		Collider2D collider2D = Physics2D.OverlapPoint(buttonCamera.ScreenToWorldPoint(PortPointer.MousePos()));
		if (collider2D != null)
		{
			tk2dUIItem item = collider2D.GetComponent<tk2dUIItem>();
			if (item != null && buttons.Find((CharacterViewAbilityButton x) => x.uiItem == item) != null)
			{
				return;
			}
		}
		HideInfoBox();
	}

	public void Init(Character character)
	{
		if (_character == character)
		{
			return;
		}
		if (_character != null)
		{
			_character.Updated -= HandleCharacterUpdated;
		}
		_character = character;
		if (character != null)
		{
			if (trackCharacterUpdates)
			{
				character.Updated += HandleCharacterUpdated;
			}
			ForceRefresh();
		}
	}

	public void ForceRefresh()
	{
		if (_character == null)
		{
			return;
		}
		List<AbilitySlot> orderedSlots = _character.characterDefinition.orderedSlots;
		for (int i = 0; i < buttons.Count; i++)
		{
			AbilityData ability = ((i < orderedSlots.Count) ? GameManager.instance.abilityDatabase.GetAbility(orderedSlots[i].abilityId) : null);
			bool isShiny = _character.IsAbilityShiny(ability);
			if (!_character.abilities.Contains(ability))
			{
				ability = null;
			}
			buttons[i].Init(ability, isShiny);
		}
	}

	public void EnableButtons(bool enable = true)
	{
		for (int i = 0; i < buttons.Count; i++)
		{
			buttons[i].uiItem.enabled = enable;
		}
	}

	public void HideInfoBox()
	{
		if (infoBox != null)
		{
			infoBox.Init(null, null);
			ObjectPool.PoolObject(infoBox.gameObject, false);
			infoBox = null;
		}
	}

	private void HandleCharacterUpdated()
	{
		ForceRefresh();
	}

	private void HandleAbilityClick(tk2dUIItem uiItem)
	{
		CharacterViewAbilityButton component = uiItem.GetComponent<CharacterViewAbilityButton>();
		if (component != null)
		{
			ShowInfoBox(component);
		}
	}

	private void ShowInfoBox(CharacterViewAbilityButton button)
	{
		if (infoBox == null)
		{
			infoBox = ObjectPool.GetObjectFromResource<AbilityInfoBox>("Prefabs/GUI/AbilityInfoBox_CharacterView", Vector3.zero, true);
		}
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_tooltips", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		if (infoBox.abilityData != button.ability && button.ability != null)
		{
			infoBox.Init(button.ability, _character);
			infoBox.transform.parent = button.transform;
			infoBox.transform.localPosition = new Vector3(0f, 0f, 6f);
			infoBox.transform.localRotation = Quaternion.identity;
			infoBox.transform.localScale = Vector3.one;
		}
		else
		{
			HideInfoBox();
		}
	}
}
