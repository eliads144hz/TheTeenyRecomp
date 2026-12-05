using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TheLibrary : MonoBehaviour
{
	public PageController2 pageController;

	public TextMeshPro countText;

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
		List<CharacterDefinition> list = GameManager.instance.characterDatabase.characters.FindAll((CharacterDefinition obj) => obj.isActive);
		list.Sort((CharacterDefinition x, CharacterDefinition y) => x.libraryNumber.CompareTo(y.libraryNumber));
		pageController.SetList(list);
		UpdateCountText();
	}

	private void OnDestroy()
	{
		if (_player != null)
		{
			_player.CharacterAdded -= HandleCharacterAdded;
		}
		_player = null;
	}

	public void Init(Player player)
	{
		if (_player == player)
		{
			return;
		}
		if (_player != null)
		{
			_player.CharacterAdded -= HandleCharacterAdded;
		}
		_player = player;
		if (player != null)
		{
			player.CharacterAdded += HandleCharacterAdded;
			pageController.ForceUpdate();
			UpdateCountText();
		}
	}

	private void HandleCharacterAdded(Character obj)
	{
		pageController.ForceUpdate();
		UpdateCountText();
	}

	// Port-only helper: the binary inlines this "{0}/{1}" block in Start, Init and HandleCharacterAdded.
	private void UpdateCountText()
	{
		countText.text = string.Format("{0}/{1}", _player.charactersAcquired.Count, pageController.filteredCharacterDefinitions.Count);
	}

	private void InitPortrait(CharacterSelectPortrait portrait, CharacterDefinition character)
	{
		portrait.Init(character);
		portrait.mode = (!_player.charactersAcquired.Contains(character.uid)) ? CharacterSelectPortraitMode.Unknown : CharacterSelectPortraitMode.Normal;
		if (Time.unscaledTime - timeEnabled > 0.25f)
		{
			portrait.animator.Play(Animator.StringToHash("Intro"), 0, 1f);
		}
	}
}
