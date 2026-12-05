using System;
using System.Collections.Generic;
using UnityEngine;

public class PageController2 : PageController
{
	private Action<CharacterDefinition> CharacterDefinitionSelected__BackingField;

	private InitPortaitDelegate2 initPortraitCallback;

	private List<CharacterDefinition> _filteredCharacterDefinitions = new List<CharacterDefinition>();

	public List<CharacterDefinition> filteredCharacterDefinitions
	{
		get
		{
			return _filteredCharacterDefinitions;
		}
	}

	public event Action<CharacterDefinition> CharacterDefinitionSelected
	{
		add
		{
			CharacterDefinitionSelected__BackingField = (Action<CharacterDefinition>)Delegate.Combine(CharacterDefinitionSelected__BackingField, value);
		}
		remove
		{
			CharacterDefinitionSelected__BackingField = (Action<CharacterDefinition>)Delegate.Remove(CharacterDefinitionSelected__BackingField, value);
		}
	}

	public void Init(InitPortaitDelegate2 callback)
	{
		initPortraitCallback = callback;
	}

	public void SetList(List<CharacterDefinition> characters)
	{
		if (_filteredCharacterDefinitions == characters)
		{
			// The binary repopulates every visible page here when initialized; UpdatePages does exactly that.
			UpdatePages();
			return;
		}
		_filteredCharacterDefinitions.Clear();
		_filteredCharacterDefinitions.AddRange(characters);
		maxPageIndex = Mathf.Max(0, Mathf.CeilToInt((float)_filteredCharacterDefinitions.Count / (float)numItemsPerPage) - 1);
		_scrollPos = 0f;
		_pageIndex = 0;
		maxScrollPos = (float)maxPageIndex * pageWidth;
		prevFirstVisible = -1;
		prevLastVisible = -1;
		firstVisible = -1;
		lastVisible = -1;
		while (_pages.Count > 0)
		{
			ReturnPage(_pages.Pop());
		}
		pageDots.numDots = maxPageIndex + 1;
		pageDotGroup.SelectedIndex = 0;
		pageNumberText.text = string.Format("{0}/{1}", _pageIndex + 1, maxPageIndex + 1);
		UpdatePosition();
	}

	protected override void HandleOnRelease()
	{
		isDown = false;
		if (!isDragging)
		{
			if (!isDraggingPortrait)
			{
				if (downPortrait != null && Vector3.Distance(downPosition, PortPointer.MousePos()) / Screen.dpi < 0.2f) // Port-only: PortPointer (mouse + -portdebug test input)
				{
					OnCharacterDefinitionSelected(downPortrait.characterDefinition);
					downPortrait = null;
				}
			}
			else
			{
				OnDragFinished(dragPortrait);
				CharacterSelectPortrait characterSelectPortrait = dragPortrait;
				isDraggingPortrait = false;
				downPortrait = null;
				UnityEngine.Object.Destroy(characterSelectPortrait.gameObject);
				dragPortrait = null;
			}
		}
		else
		{
			isDragging = false;
			points.Add(curPosition - prevPosition);
			timestamps.Add(Time.time);
			float num = Time.time - 0.2f;
			float num2 = 0f;
			for (int num3 = points.Count - 1; num3 >= 0 && !(timestamps[num3] < num); num3--)
			{
				num2 += points[num3].x;
			}
			int value;
			if (Mathf.Abs(num2) / Screen.dpi >= swipeDistance && num2 > 0f && _pageIndex >= 1)
			{
				value = _pageIndex - 1;
			}
			else if (Mathf.Abs(num2) / Screen.dpi >= swipeDistance && num2 < 0f && _pageIndex < maxPageIndex)
			{
				value = _pageIndex + 1;
			}
			else
			{
				value = Mathf.Clamp(Mathf.RoundToInt(_scrollPos / pageWidth), 0, maxPageIndex);
			}
			pageIndex = value;
		}
		points.Clear();
		timestamps.Clear();
	}

	protected override void PopulatePage(Page page, int startIndex)
	{
		for (int num = startIndex; num < numItemsPerPage + startIndex; num++)
		{
			int num2 = num % numItemsPerPage;
			CharacterSelectPortrait characterSelectPortrait = page.items[num2];
			if (num < _filteredCharacterDefinitions.Count)
			{
				if (!characterSelectPortrait.gameObject.activeSelf)
				{
					characterSelectPortrait.gameObject.SetActive(true);
				}
				if (initPortraitCallback != null)
				{
					initPortraitCallback(characterSelectPortrait, _filteredCharacterDefinitions[num]);
				}
				characterSelectPortrait.transform.localPosition = new Vector3(topLeftPosition.x + positionStep.x * (float)(num % columnsPerPage), topLeftPosition.y + positionStep.y * (float)Mathf.FloorToInt(num2 / columnsPerPage), topLeftPosition.z);
			}
			else
			{
				characterSelectPortrait.gameObject.SetActive(false);
			}
		}
	}

	protected void OnCharacterDefinitionSelected(CharacterDefinition character)
	{
		if (CharacterDefinitionSelected__BackingField != null)
		{
			CharacterDefinitionSelected__BackingField(character);
		}
	}
}
