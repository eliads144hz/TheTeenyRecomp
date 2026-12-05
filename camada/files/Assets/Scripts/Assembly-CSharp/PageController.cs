using System;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class PageController : MonoBehaviour
{
	private Action<Character> CharacterSelected__BackingField;

	private Action<CharacterSelectPortrait> DragFinished__BackingField;

	private Action<CharacterSelectPortrait> CharacterPortraitCreated__BackingField;

	public tk2dUIItem uiItem;

	public TextMeshPro pageNumberText;

	public PageDots pageDots;

	public tk2dUIToggleButtonGroup pageDotGroup;

	public Transform pageContainer;

	public int rowsPerPage;

	public int columnsPerPage;

	public Vector3 topLeftPosition;

	public Vector2 positionStep;

	public float pageWidth;

	public float startDragDistance;

	public float swipeDistance;

	public float portraitDragDelay;

	public Camera lowerCamera;

	public Camera upperCamera;

	public string upperCameraLayerName;

	public GameObject portraitPrefab;

	public GameObject pagePrefab;

	public bool dragEnabled;

	public bool dragNavigationEnabled;

	public bool dotNavigationEnabled;

	public bool portraitSelectionEnabled;

	private InitPortaitDelegate initPortraitCallback;

	private bool isInitialized;

	private List<CharacterSelectPortrait> portraitPool;

	private List<Page> pagePool = new List<Page>();

	protected bool isDown;

	protected bool isDragging;

	protected Vector3 downPosition;

	protected Vector3 curPosition;

	protected Vector3 prevPosition;

	protected List<Vector3> points = new List<Vector3>();

	protected List<float> timestamps = new List<float>();

	protected CharacterSelectPortrait downPortrait;

	protected float portraitDragCounter;

	protected bool isDraggingPortrait;

	protected Vector3 portraitDragOffset;

	protected CharacterSelectPortrait dragPortrait;

	protected int numItemsPerPage;

	protected float maxScrollPos;

	protected int maxPageIndex;

	protected int firstVisible;

	protected int lastVisible;

	protected int prevFirstVisible;

	protected int prevLastVisible;

	protected List<Page> _pages = new List<Page>();

	private bool forceRepopulate;

	private Tweener moveTween;

	protected float _scrollPos;

	protected int _pageIndex;

	private List<Character> _filteredCharacters = new List<Character>();

	public float scrollPos
	{
		get
		{
			return _scrollPos;
		}
		set
		{
			if (_scrollPos != value)
			{
				_scrollPos = value;
				UpdatePosition();
			}
		}
	}

	public int pageIndex
	{
		get
		{
			return _pageIndex;
		}
		set
		{
			_pageIndex = Mathf.Max(0, value);
			if (pageNumberText != null)
			{
				pageNumberText.text = string.Format("{0}/{1}", _pageIndex + 1, maxPageIndex + 1);
			}
			if (moveTween != null)
			{
				moveTween.Kill();
			}
			moveTween = DOTween.To(() => scrollPos, delegate(float x)
			{
				scrollPos = x;
			}, (float)_pageIndex * pageWidth, 0.25f).SetEase(Ease.OutSine).OnComplete(OnMoveComplete);
			pageDotGroup.SelectedIndex = _pageIndex;
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_tower_scrollcharpages", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
	}

	public List<Character> filteredCharacters
	{
		get
		{
			return _filteredCharacters;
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

	public event Action<CharacterSelectPortrait> DragFinished
	{
		add
		{
			DragFinished__BackingField = (Action<CharacterSelectPortrait>)Delegate.Combine(DragFinished__BackingField, value);
		}
		remove
		{
			DragFinished__BackingField = (Action<CharacterSelectPortrait>)Delegate.Remove(DragFinished__BackingField, value);
		}
	}

	public event Action<CharacterSelectPortrait> CharacterPortraitCreated
	{
		add
		{
			CharacterPortraitCreated__BackingField = (Action<CharacterSelectPortrait>)Delegate.Combine(CharacterPortraitCreated__BackingField, value);
		}
		remove
		{
			CharacterPortraitCreated__BackingField = (Action<CharacterSelectPortrait>)Delegate.Remove(CharacterPortraitCreated__BackingField, value);
		}
	}

	private void Awake()
	{
		if (uiItem == null)
		{
			uiItem = GetComponent<tk2dUIItem>();
		}
		pageDotGroup.OnChange += HandleOnPageDotChange;
		if (pageNumberText != null)
		{
			pageNumberText.text = string.Format("{0}/{1}", "-", "-");
		}
		numItemsPerPage = columnsPerPage * rowsPerPage;
		maxScrollPos = pageWidth * (float)Mathf.Max(0, maxPageIndex);
		pagePool = new List<Page>();
		for (int i = 0; i != 2; i++)
		{
			Page page = UnityEngine.Object.Instantiate(pagePrefab).GetComponent<Page>();
			page.gameObject.SetLayerRecursively(base.gameObject.layer);
			page.items = new List<CharacterSelectPortrait>();
			page.transform.parent = pageContainer;
			page.transform.localPosition = Vector3.zero;
			for (int j = 0; j < numItemsPerPage; j++)
			{
				page.items.Add(CreatePortrait(page));
			}
			page.gameObject.SetActive(false);
			pagePool.Add(page);
		}
		isInitialized = true;
	}

	// Port-only helper: the binary inlines this block in Awake and GetPage.
	private CharacterSelectPortrait CreatePortrait(Page page)
	{
		CharacterSelectPortrait portrait = UnityEngine.Object.Instantiate(portraitPrefab).GetComponent<CharacterSelectPortrait>();
		portrait.gameObject.SetLayerRecursively(base.gameObject.layer);
		portrait.transform.parent = page.transform;
		portrait.uiItem.UpdateParent();
		portrait.uiItem.OnDownUIItem += HandleOnDownPortrait;
		portrait.gameObject.SetActive(false);
		return portrait;
	}

	private void HandleOnDownPortrait(tk2dUIItem obj)
	{
		downPortrait = obj.GetComponent<CharacterSelectPortrait>();
		if (downPortrait.mode == CharacterSelectPortraitMode.Normal)
		{
			portraitDragCounter = 0f;
		}
		else
		{
			downPortrait.uiItem.Release(true);
		}
	}

	private void OnEnable()
	{
		uiItem.OnDown += HandleOnDown;
		uiItem.OnRelease += HandleOnRelease;
		ForceUpdate();
	}

	private void OnDisable()
	{
		uiItem.OnDown -= HandleOnDown;
		uiItem.OnRelease -= HandleOnRelease;
	}

	private void Update()
	{
		if (!isDown)
		{
			if (!isDraggingPortrait)
			{
				return;
			}
			curPosition = PortPointer.MousePos(); // Port-only: PortPointer (mouse + -portdebug test input)
			Vector3 world = lowerCamera.ScreenToWorldPoint(curPosition);
			Vector3 position = dragPortrait.transform.position;
			position.x = world.x + portraitDragOffset.x;
			position.y = world.y + portraitDragOffset.y;
			dragPortrait.transform.position = position;
		}
		else
		{
			curPosition = PortPointer.MousePos(); // Port-only: PortPointer (mouse + -portdebug test input)
			if (!isDragging)
			{
				Vector2 delta = curPosition - downPosition;
				if (startDragDistance <= Mathf.Abs(delta.x) / Screen.dpi && Mathf.Abs(delta.x / delta.y) > 1.6f)
				{
					isDragging = true;
					if (downPortrait != null)
					{
						downPortrait.uiItem.Release(true);
					}
					downPortrait = null;
				}
				if (downPortrait != null && downPortrait.mode == CharacterSelectPortraitMode.Normal)
				{
					portraitDragCounter += Time.unscaledDeltaTime;
					if (dragEnabled && (portraitDragCounter >= portraitDragDelay || Mathf.Abs(delta.y) / Screen.dpi >= startDragDistance))
					{
						downPortrait.uiItem.Release(true);
						isDown = false;
						isDraggingPortrait = true;
						dragPortrait = UnityEngine.Object.Instantiate(downPortrait);
						dragPortrait.Init(downPortrait.character);
						dragPortrait.transform.position = downPortrait.transform.position;
						dragPortrait.transform.localScale = Vector3.one;
						dragPortrait.gameObject.SetLayerRecursively(LayerMask.NameToLayer(upperCameraLayerName));
						Vector3 world2 = lowerCamera.ScreenToWorldPoint(curPosition);
						Vector3 position2 = dragPortrait.transform.position;
						portraitDragOffset = new Vector3(position2.x - world2.x, position2.y - world2.y, 0f);
						OnCharacterPortaitCreated(dragPortrait);
					}
				}
			}
			else
			{
				points.Add(curPosition - prevPosition);
				timestamps.Add(Time.time);
				if (dragNavigationEnabled)
				{
					float dx = (lowerCamera.ScreenToWorldPoint(prevPosition) - lowerCamera.ScreenToWorldPoint(curPosition)).x;
					if (_scrollPos + dx < 0f || maxScrollPos < _scrollPos + dx)
					{
						dx *= 0.5f;
					}
					scrollPos = _scrollPos + dx;
				}
			}
		}
		prevPosition = curPosition;
	}

	public void Init(InitPortaitDelegate callback)
	{
		initPortraitCallback = callback;
	}

	public void SetList(List<Character> characters)
	{
		if (!isInitialized)
		{
			return;
		}
		if (_filteredCharacters == characters)
		{
			UpdatePages();
			return;
		}
		_filteredCharacters.Clear();
		_filteredCharacters.AddRange(characters);
		maxPageIndex = Mathf.Max(0, Mathf.CeilToInt((float)_filteredCharacters.Count / (float)numItemsPerPage) - 1);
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
		if (pageNumberText != null)
		{
			pageNumberText.text = string.Format("{0}/{1}", _pageIndex + 1, maxPageIndex + 1);
		}
		UpdatePosition();
	}

	public void GoToPageWithCharacter(Character character)
	{
		int num = _filteredCharacters.IndexOf(character);
		if (num >= 0)
		{
			pageIndex = ((numItemsPerPage != 0) ? (num / numItemsPerPage) : 0);
			Debug.Log(string.Format("Page index is {0}", _pageIndex));
		}
	}

	public Page GetPageWithCharacter(Character character)
	{
		return _pages.Find((Page x) => x.items.Exists((CharacterSelectPortrait p) => p.character == character));
	}

	public void ForceUpdate()
	{
		forceRepopulate = true;
		UpdatePosition();
	}

	private void HandleOnDown()
	{
		isDown = true;
		if (moveTween != null)
		{
			moveTween.Kill();
			moveTween = null;
		}
		prevPosition = (curPosition = (downPosition = PortPointer.MousePos())); // Port-only: PortPointer (mouse + -portdebug test input)
	}

	protected virtual void HandleOnRelease()
	{
		isDown = false;
		if (!isDragging)
		{
			if (!isDraggingPortrait)
			{
				if (portraitSelectionEnabled && downPortrait != null && Vector3.Distance(downPosition, PortPointer.MousePos()) / Screen.dpi < 0.2f) // Port-only: PortPointer (mouse + -portdebug test input)
				{
					OnCharacterSelected(downPortrait.character);
					downPortrait = null;
				}
			}
			else
			{
				Debug.Log("Stop Dragging Portrait");
				OnDragFinished(dragPortrait);
				CharacterSelectPortrait characterSelectPortrait = dragPortrait;
				isDraggingPortrait = false;
				downPortrait = null;
				UnityEngine.Object.Destroy(characterSelectPortrait.gameObject);
				dragPortrait = null;
			}
		}
		isDragging = false;
		points.Add(curPosition - prevPosition);
		timestamps.Add(Time.time);
		float num = Time.time - 0.2f;
		float num2 = 0f;
		for (int num3 = points.Count - 1; num3 >= 0 && !(timestamps[num3] < num); num3--)
		{
			num2 += points[num3].x;
		}
		if (dragNavigationEnabled)
		{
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

	private void HandleOnPageDotChange(tk2dUIToggleButtonGroup obj)
	{
		if (dotNavigationEnabled && !isDown)
		{
			pageIndex = obj.SelectedIndex;
		}
	}

	private void OnMoveComplete()
	{
		moveTween = null;
	}

	protected void UpdatePosition()
	{
		if (!isInitialized)
		{
			return;
		}
		firstVisible = Mathf.FloorToInt(_scrollPos / pageWidth);
		if (firstVisible < 0)
		{
			firstVisible = 0;
		}
		else if (maxPageIndex < firstVisible)
		{
			firstVisible = maxPageIndex;
		}
		int num = firstVisible;
		lastVisible = num;
		float num2 = (float)num * pageWidth - _scrollPos;
		while (true)
		{
			num2 += pageWidth;
			if (num2 < 0f)
			{
				break;
			}
			num++;
			if (pageWidth <= num2)
			{
				break;
			}
			lastVisible = num;
			if (num > maxPageIndex)
			{
				lastVisible = maxPageIndex;
				break;
			}
		}
		while (_pages.Count > lastVisible + 1 - firstVisible)
		{
			ReturnPage(_pages.Pop());
		}
		bool flag = firstVisible == prevFirstVisible && lastVisible == prevLastVisible && !forceRepopulate;
		float num3 = pageWidth * (float)firstVisible - _scrollPos;
		for (int i = 0; i < lastVisible + 1 - firstVisible; i++)
		{
			if (i == _pages.Count)
			{
				_pages.Add(GetPage());
			}
			Page page = _pages[i];
			if (!flag)
			{
				PopulatePage(page, numItemsPerPage * (firstVisible + i));
			}
			Vector3 localPosition = page.transform.localPosition;
			localPosition.x = num3;
			page.transform.localPosition = localPosition;
			num3 += pageWidth;
		}
		prevFirstVisible = firstVisible;
		prevLastVisible = lastVisible;
		forceRepopulate = false;
	}

	public void UpdatePages()
	{
		if (isInitialized)
		{
			int num = firstVisible;
			for (int i = 0; i < _pages.Count; i++)
			{
				PopulatePage(_pages[i], numItemsPerPage * (num + i));
			}
		}
	}

	protected virtual void PopulatePage(Page page, int startIndex)
	{
		for (int num = startIndex; num < numItemsPerPage + startIndex; num++)
		{
			int num2 = num % numItemsPerPage;
			CharacterSelectPortrait characterSelectPortrait = page.items[num2];
			if (num < _filteredCharacters.Count)
			{
				if (!characterSelectPortrait.gameObject.activeSelf)
				{
					characterSelectPortrait.gameObject.SetActive(true);
				}
				if (initPortraitCallback != null)
				{
					initPortraitCallback(characterSelectPortrait, _filteredCharacters[num]);
				}
				characterSelectPortrait.transform.localPosition = new Vector3(topLeftPosition.x + positionStep.x * (float)(num % columnsPerPage), topLeftPosition.y + positionStep.y * (float)Mathf.FloorToInt(num2 / columnsPerPage), topLeftPosition.z);
			}
			else
			{
				characterSelectPortrait.gameObject.SetActive(false);
			}
		}
	}

	protected void OnCharacterPortaitCreated(CharacterSelectPortrait portrait)
	{
		if (CharacterPortraitCreated__BackingField != null)
		{
			CharacterPortraitCreated__BackingField(portrait);
		}
	}

	protected void OnCharacterSelected(Character character)
	{
		if (CharacterSelected__BackingField != null)
		{
			CharacterSelected__BackingField(character);
		}
	}

	protected void OnDragFinished(CharacterSelectPortrait portrait)
	{
		if (DragFinished__BackingField != null)
		{
			DragFinished__BackingField(portrait);
		}
	}

	protected Page GetPage()
	{
		Page page;
		if (pagePool.Count == 0)
		{
			page = UnityEngine.Object.Instantiate(pagePrefab).GetComponent<Page>();
			page.gameObject.SetLayerRecursively(base.gameObject.layer);
			page.transform.parent = pageContainer;
			page.items = new List<CharacterSelectPortrait>();
			for (int i = 0; i < numItemsPerPage; i++)
			{
				page.items.Add(CreatePortrait(page));
			}
		}
		else
		{
			page = pagePool.Pop();
		}
		page.gameObject.SetActive(true);
		return page;
	}

	protected void ReturnPage(Page page)
	{
		page.gameObject.SetActive(false);
		pagePool.Add(page);
	}
}
