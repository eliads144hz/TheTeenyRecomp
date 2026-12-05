using UnityEngine;

public class CharacterSelect : MonoBehaviour
{
	public PageController pageController;

	public tk2dUIToggleButtonGroup filterButtons;

	public tk2dUIToggleButtonGroup sortButtons;

	public ClassFilter classFilter;

	public float timeEnabled;

	private Player _player;

	public Player player
	{
		get
		{
			return _player;
		}
		set
		{
			Init(value);
		}
	}

	private void Start()
	{
		pageController.Init(InitPortrait);
		HandleOnFilterChange(filterButtons);
	}

	private void OnEnable()
	{
		pageController.DragFinished += HandleDragFinished;
		pageController.CharacterPortraitCreated += HandleCharacterPortraitCreated;
		filterButtons.OnChange += HandleOnFilterChange;
		sortButtons.OnChange += HandleOnSortChange;
		classFilter.ClassChanged += HandleOnClassChanged;
	}

	private void OnDisable()
	{
		pageController.DragFinished -= HandleDragFinished;
		pageController.CharacterPortraitCreated -= HandleCharacterPortraitCreated;
		filterButtons.OnChange -= HandleOnFilterChange;
		sortButtons.OnChange -= HandleOnSortChange;
		classFilter.ClassChanged -= HandleOnClassChanged;
	}

	private void OnDestroy()
	{
		if (_player != null)
		{
			_player.PartyChanged -= HandlePartyChanged;
		}
		_player = null;
	}

	public void Init(Player player)
	{
		if (_player != player)
		{
			if (_player != null)
			{
				_player.PartyChanged -= HandlePartyChanged;
			}
			_player = player;
			if (player != null)
			{
				player.PartyChanged += HandlePartyChanged;
				pageController.ForceUpdate();
			}
		}
	}

	public void EnableFilterButtons(bool enable = true)
	{
		for (int i = 0; i < filterButtons.ToggleBtns.Length; i++)
		{
			filterButtons.ToggleBtns[i].uiItem.enabled = enable;
		}
	}

	public void EnableSortButtons(bool enable = true)
	{
		for (int i = 0; i < sortButtons.ToggleBtns.Length; i++)
		{
			sortButtons.ToggleBtns[i].uiItem.enabled = enable;
		}
	}

	private void InitPortrait(CharacterSelectPortrait portrait, Character character)
	{
		portrait.Init(character);
		portrait.mode = (_player.IsCharacterInParty(character) ? CharacterSelectPortraitMode.Equipped : CharacterSelectPortraitMode.Normal);
		if (Time.unscaledTime - timeEnabled > 0.25f)
		{
			portrait.animator.Play(Animator.StringToHash("Intro"), 0, 1f);
		}
	}

	private void HandleDragFinished(CharacterSelectPortrait portrait)
	{
		if (!portrait.character.characterDefinition.canUseInBattle)
		{
			return;
		}
		Vector2 point = pageController.upperCamera.ScreenToWorldPoint(pageController.lowerCamera.WorldToScreenPoint(portrait.transform.position));
		Collider2D[] array = Physics2D.OverlapPointAll(point, 1 << LayerMask.NameToLayer("UI"));
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].GetComponent<MySquad>() != null && _player.activeParty.Count < 6)
			{
				_player.AddToParty(portrait.character);
				GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_tower_equipcharacter", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
				break;
			}
		}
	}

	private void HandleCharacterPortraitCreated(CharacterSelectPortrait obj)
	{
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_tower_generalbuttons", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0.2f, false, false);
	}

	private void HandleOnFilterChange(tk2dUIToggleButtonGroup group)
	{
		if (_player == null)
		{
			return;
		}
		classFilter.gameObject.SetActive(false);
		switch (group.SelectedIndex)
		{
		case 2:
			pageController.SetList(_player.characters.FindAll((Character obj) => obj.isFavorite));
			break;
		case 1:
			classFilter.gameObject.SetActive(true);
			pageController.SetList(_player.characters.FindAll((Character obj) => obj.characterDefinition.characterClass == classFilter.characterClass));
			break;
		case 0:
			pageController.SetList(_player.characters);
			break;
		}
		HandleOnSortChange(sortButtons);
	}

	private void HandleOnSortChange(tk2dUIToggleButtonGroup group)
	{
		switch (group.SelectedIndex)
		{
		case 0:
			pageController.filteredCharacters.Sort((Character x, Character y) => y.uid.CompareTo(x.uid));
			break;
		case 1:
			pageController.filteredCharacters.Sort((Character x, Character y) => y.level.CompareTo(x.level));
			break;
		}
		pageController.UpdatePages();
	}

	private void HandleOnClassChanged(CharacterClass characterClass)
	{
		if (_player != null)
		{
			pageController.SetList(_player.characters.FindAll((Character obj) => obj.characterDefinition.characterClass == characterClass));
		}
	}

	private void HandlePartyChanged()
	{
		pageController.ForceUpdate();
	}

	public void ForceUpdatePageControllerList()
	{
		HandleOnFilterChange(filterButtons);
	}
}
