using System;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class PageControllerModChip : MonoBehaviour
{
	private Action<ModChipDefinition> ModChipSelected__BackingField;

	private Action<ModChipSelectPortrait> PortraitSelected__BackingField;

	private Action PageDragStarted__BackingField;

	private Action PageDragFinished__BackingField;

	private Action<ModChipSelectPortrait> DragStarted__BackingField;

	private Action<ModChipSelectPortrait> DragFinished__BackingField;

	private Action<ModChipSelectPortrait> ModChipPortraitCreated__BackingField;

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

	public bool hideWhileDragging;

	public Camera lowerCamera;

	public Camera upperCamera;

	public GameObject pagePrefab;

	private InitModChipPortaitDelegate initModChipPortraitCallback;

	private bool isInitialized;

	private List<PageModChips> pagePool = new List<PageModChips>();

	protected bool isDown;

	protected bool isDragging;

	protected Vector3 downPosition;

	protected Vector3 curPosition;

	protected Vector3 prevPosition;

	protected List<Vector3> points = new List<Vector3>();

	protected List<float> timestamps = new List<float>();

	protected ModChipSelectPortrait downPortrait;

	protected float portraitDragCounter;

	protected bool isDraggingPortrait;

	protected Vector3 portraitDragOffset;

	protected ModChipSelectPortrait dragPortrait;

	protected int numItemsPerPage;

	protected float maxScrollPos;

	protected int maxPageIndex;

	protected int firstVisible;

	protected int lastVisible;

	protected int prevFirstVisible;

	protected int prevLastVisible;

	protected List<PageModChips> _pages = new List<PageModChips>();

	private bool forceRepopulate;

	private Tweener moveTween;

	protected float _scrollPos;

	protected int _pageIndex;

	private List<ModChipDefinition> _filteredModChips = new List<ModChipDefinition>();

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
		}
	}

	public List<ModChipDefinition> filteredModChips
	{
		get
		{
			return _filteredModChips;
		}
	}

	public event Action<ModChipDefinition> ModChipSelected
	{
		add
		{
			ModChipSelected__BackingField = (Action<ModChipDefinition>)Delegate.Combine(ModChipSelected__BackingField, value);
		}
		remove
		{
			ModChipSelected__BackingField = (Action<ModChipDefinition>)Delegate.Remove(ModChipSelected__BackingField, value);
		}
	}

	public event Action<ModChipSelectPortrait> PortraitSelected
	{
		add
		{
			PortraitSelected__BackingField = (Action<ModChipSelectPortrait>)Delegate.Combine(PortraitSelected__BackingField, value);
		}
		remove
		{
			PortraitSelected__BackingField = (Action<ModChipSelectPortrait>)Delegate.Remove(PortraitSelected__BackingField, value);
		}
	}

	public event Action PageDragStarted
	{
		add
		{
			PageDragStarted__BackingField = (Action)Delegate.Combine(PageDragStarted__BackingField, value);
		}
		remove
		{
			PageDragStarted__BackingField = (Action)Delegate.Remove(PageDragStarted__BackingField, value);
		}
	}

	public event Action PageDragFinished
	{
		add
		{
			PageDragFinished__BackingField = (Action)Delegate.Combine(PageDragFinished__BackingField, value);
		}
		remove
		{
			PageDragFinished__BackingField = (Action)Delegate.Remove(PageDragFinished__BackingField, value);
		}
	}

	public event Action<ModChipSelectPortrait> DragStarted
	{
		add
		{
			DragStarted__BackingField = (Action<ModChipSelectPortrait>)Delegate.Combine(DragStarted__BackingField, value);
		}
		remove
		{
			DragStarted__BackingField = (Action<ModChipSelectPortrait>)Delegate.Remove(DragStarted__BackingField, value);
		}
	}

	public event Action<ModChipSelectPortrait> DragFinished
	{
		add
		{
			DragFinished__BackingField = (Action<ModChipSelectPortrait>)Delegate.Combine(DragFinished__BackingField, value);
		}
		remove
		{
			DragFinished__BackingField = (Action<ModChipSelectPortrait>)Delegate.Remove(DragFinished__BackingField, value);
		}
	}

	public event Action<ModChipSelectPortrait> ModChipPortraitCreated
	{
		add
		{
			ModChipPortraitCreated__BackingField = (Action<ModChipSelectPortrait>)Delegate.Combine(ModChipPortraitCreated__BackingField, value);
		}
		remove
		{
			ModChipPortraitCreated__BackingField = (Action<ModChipSelectPortrait>)Delegate.Remove(ModChipPortraitCreated__BackingField, value);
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
		pagePool = new List<PageModChips>();
		for (int i = 0; i != 2; i++)
		{
			PageModChips page = UnityEngine.Object.Instantiate(pagePrefab).GetComponent<PageModChips>();
			page.items = new List<ModChipSelectPortrait>();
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
	private ModChipSelectPortrait CreatePortrait(PageModChips page)
	{
		ModChipSelectPortrait portrait = ObjectPool.GetObjectFromResource<ModChipSelectPortrait>("Prefabs/GUI/ModChipGUI", Vector3.zero, true);
		portrait.transform.parent = page.transform;
		portrait.uiItem.UpdateParent();
		portrait.uiItem.OnDownUIItem += HandleOnDownPortrait;
		portrait.gameObject.SetActive(false);
		return portrait;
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

	private void HandleOnDownPortrait(tk2dUIItem obj)
	{
		downPortrait = obj.GetComponent<ModChipSelectPortrait>();
		portraitDragCounter = 0f;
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
					OnPageDragStarted();
				}
				if (downPortrait != null)
				{
					portraitDragCounter += Time.unscaledDeltaTime;
					if (portraitDragCounter >= portraitDragDelay || Mathf.Abs(delta.y) / Screen.dpi >= startDragDistance)
					{
						downPortrait.uiItem.Release(true);
						isDown = false;
						isDraggingPortrait = true;
						dragPortrait = UnityEngine.Object.Instantiate(downPortrait);
						dragPortrait.modChip = downPortrait.modChip;
						dragPortrait.transform.position = downPortrait.transform.position;
						dragPortrait.transform.localScale = Vector3.one;
						dragPortrait.gameObject.SetLayerRecursively(LayerMask.NameToLayer("UI4"));
						Vector3 world2 = lowerCamera.ScreenToWorldPoint(curPosition);
						Vector3 position2 = dragPortrait.transform.position;
						portraitDragOffset = new Vector3(position2.x - world2.x, position2.y - world2.y, position2.z);
						if (hideWhileDragging)
						{
							downPortrait.gameObject.SetActive(false);
						}
						OnModChipPortaitCreated(dragPortrait);
						OnDragStarted(dragPortrait);
					}
				}
			}
			else
			{
				points.Add(curPosition - prevPosition);
				timestamps.Add(Time.time);
				float dx = (lowerCamera.ScreenToWorldPoint(prevPosition) - lowerCamera.ScreenToWorldPoint(curPosition)).x;
				if (_scrollPos + dx < 0f || maxScrollPos < _scrollPos + dx)
				{
					dx *= 0.5f;
				}
				scrollPos = _scrollPos + dx;
			}
		}
		prevPosition = curPosition;
	}

	public void Init(InitModChipPortaitDelegate callback)
	{
		initModChipPortraitCallback = callback;
	}

	public void SetList(List<ModChipDefinition> modChips)
	{
		if (!isInitialized)
		{
			return;
		}
		if (_filteredModChips == modChips)
		{
			UpdatePages();
			return;
		}
		_filteredModChips.Clear();
		_filteredModChips.AddRange(modChips);
		maxPageIndex = Mathf.Max(0, Mathf.CeilToInt((float)_filteredModChips.Count / (float)numItemsPerPage) - 1);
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
				if (downPortrait != null && Vector3.Distance(downPosition, PortPointer.MousePos()) / Screen.dpi < 0.2f) // Port-only: PortPointer (mouse + -portdebug test input)
				{
					OnModChipSelected(downPortrait.modChip);
					OnPortraitSelected(downPortrait);
					downPortrait = null;
				}
			}
			else
			{
				Debug.Log("Stop Dragging Portrait");
				if (hideWhileDragging)
				{
					downPortrait.gameObject.SetActive(true);
				}
				OnDragFinished(dragPortrait);
				ModChipSelectPortrait modChipSelectPortrait = dragPortrait;
				isDraggingPortrait = false;
				downPortrait = null;
				UnityEngine.Object.Destroy(modChipSelectPortrait.gameObject);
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
		OnPageDragFinished();
		points.Clear();
		timestamps.Clear();
	}

	private void HandleOnPageDotChange(tk2dUIToggleButtonGroup obj)
	{
		if (!isDown)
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
			PageModChips page = _pages[i];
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

	protected virtual void PopulatePage(PageModChips page, int startIndex)
	{
		for (int num = startIndex; num < numItemsPerPage + startIndex; num++)
		{
			int num2 = num % numItemsPerPage;
			ModChipSelectPortrait modChipSelectPortrait = page.items[num2];
			if (num < _filteredModChips.Count)
			{
				if (!modChipSelectPortrait.gameObject.activeSelf)
				{
					modChipSelectPortrait.gameObject.SetActive(true);
				}
				if (initModChipPortraitCallback != null)
				{
					initModChipPortraitCallback(modChipSelectPortrait, _filteredModChips[num]);
				}
				modChipSelectPortrait.transform.localPosition = new Vector3(topLeftPosition.x + positionStep.x * (float)(num % columnsPerPage), topLeftPosition.y + positionStep.y * (float)Mathf.FloorToInt(num2 / columnsPerPage), topLeftPosition.z);
			}
			else
			{
				modChipSelectPortrait.gameObject.SetActive(false);
			}
		}
	}

	protected void OnPageDragStarted()
	{
		if (PageDragStarted__BackingField != null)
		{
			PageDragStarted__BackingField();
		}
	}

	protected void OnPageDragFinished()
	{
		if (PageDragFinished__BackingField != null)
		{
			PageDragFinished__BackingField();
		}
	}

	protected void OnModChipPortaitCreated(ModChipSelectPortrait portrait)
	{
		if (ModChipPortraitCreated__BackingField != null)
		{
			ModChipPortraitCreated__BackingField(portrait);
		}
	}

	protected void OnModChipSelected(ModChipDefinition modChip)
	{
		if (ModChipSelected__BackingField != null)
		{
			ModChipSelected__BackingField(modChip);
		}
	}

	protected void OnPortraitSelected(ModChipSelectPortrait portrait)
	{
		if (PortraitSelected__BackingField != null)
		{
			PortraitSelected__BackingField(portrait);
		}
	}

	protected void OnDragStarted(ModChipSelectPortrait portrait)
	{
		if (DragStarted__BackingField != null)
		{
			DragStarted__BackingField(portrait);
		}
	}

	protected void OnDragFinished(ModChipSelectPortrait portrait)
	{
		if (DragFinished__BackingField != null)
		{
			DragFinished__BackingField(portrait);
		}
	}

	protected PageModChips GetPage()
	{
		PageModChips page;
		if (pagePool.Count == 0)
		{
			page = UnityEngine.Object.Instantiate(pagePrefab).GetComponent<PageModChips>();
			page.transform.parent = pageContainer;
			page.items = new List<ModChipSelectPortrait>();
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

	protected void ReturnPage(PageModChips page)
	{
		page.gameObject.SetActive(false);
		pagePool.Add(page);
	}
}
