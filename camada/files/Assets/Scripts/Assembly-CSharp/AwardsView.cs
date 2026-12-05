using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class AwardsView : MonoBehaviour
{
	public GameObject bannerTemplate;

	public tk2dUIItem[] dragUIItems;

	public tk2dCameraAnchor middleCenterAnchor;

	public ModelViewer modelViewer;

	public ModelViewerCamera modelViewerCamera;

	public Camera dragCamera;

	public PageDots pageDots;

	public tk2dUIToggleButtonGroup pageDotGroup;

	public float startDragDistance = 0.07f;

	public float swipeDistance = 0.16f;

	private GameObject trophyObjHolder;

	private List<TournamentDefinition> tournaments;

	private float pageWidth = 4f;

	private Vector3 trophyHolderOrigin;

	private List<TrophyGroup> trophyInfo = new List<TrophyGroup>();

	private float maxScrollPos;

	private int maxPageIndex = 6;

	private bool isDown;

	private bool isDragging;

	private Vector3 downPosition;

	private Vector3 curPosition;

	private Vector3 prevPosition;

	private List<Vector3> points = new List<Vector3>();

	private List<float> timestamps = new List<float>();

	private Tweener moveTween;

	private bool isInitialized;

	private bool screenIsSetUp;

	private Vector3 defaultModelViewerPos;

	protected float _scrollPos;

	private int prevPageIndex;

	protected int _pageIndex;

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
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_tower_scrollcharpages", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
	}

	private void Awake()
	{
		pageDotGroup.OnChange += HandleOnPageDotChange;
		modelViewer.transform.position = defaultModelViewerPos;
		trophyObjHolder = new GameObject("Trophy Obj Holder");
		trophyObjHolder.transform.parent = modelViewer.transform;
		trophyObjHolder.transform.localPosition = new Vector3(0f, -1.2f, 0f);
		trophyObjHolder.transform.parent = null;
		isInitialized = true;
	}

	private void OnEnable()
	{
		modelViewer.xSpeed = 75f;
		modelViewer.ySpeed = 75f;
		modelViewer.useHitArea = false;
		modelViewer.autoRotate = false;
		modelViewer.transform.position = defaultModelViewerPos;
		modelViewerCamera.zoomEnabled = false;
		modelViewerCamera.targetOffset.y = 0.6f;
		modelViewerCamera.targetOffset.z = 0.68f;
		for (int i = 0; i < dragUIItems.Length; i++)
		{
			dragUIItems[i].OnDown += HandleOnDown;
			dragUIItems[i].OnRelease += HandleOnRelease;
		}
		if (trophyObjHolder != null)
		{
			trophyObjHolder.SetActive(true);
		}
	}

	private void OnDisable()
	{
		ResetTrophyModelTransforms(false);
		if (trophyObjHolder != null)
		{
			trophyObjHolder.SetActive(false);
		}
		for (int i = 0; i < dragUIItems.Length; i++)
		{
			dragUIItems[i].OnDown -= HandleOnDown;
			dragUIItems[i].OnRelease -= HandleOnRelease;
		}
		screenIsSetUp = false;
	}

	private void HandleOnPageDotChange(tk2dUIToggleButtonGroup obj)
	{
		if (!isDown && screenIsSetUp)
		{
			ResetTrophyModelTransforms(false);
			SetPageIndex(obj.SelectedIndex);
		}
	}

	public void SetModelViewerDefaultPos(Vector3 position)
	{
		defaultModelViewerPos = position;
	}

	public void Init(int index = -1)
	{
		modelViewer.transform.position = defaultModelViewerPos;
		if (tournaments == null)
		{
			tournaments = new List<TournamentDefinition>(Resources.LoadAll<TournamentDefinition>("Data/Tournaments"));
			tournaments.Sort((TournamentDefinition x, TournamentDefinition y) => x.tournamentOrder.CompareTo(y.tournamentOrder));
			trophyHolderOrigin = trophyObjHolder.transform.position;
			trophyInfo.Clear();
			for (int i = 0; i < tournaments.Count; i++)
			{
				TournamentDefinition tournamentDefinition = tournaments[i];
				GameObject objectFromResource = ObjectPool.GetObjectFromResource(tournamentDefinition.trophyModel, Vector3.zero, true);
				objectFromResource.transform.parent = trophyObjHolder.transform;
				objectFromResource.transform.localPosition = new Vector3((float)i * pageWidth, 0f, 0f);
				objectFromResource.transform.localRotation = Quaternion.Euler(new Vector3(0f, 180f, 0f));
				objectFromResource.transform.localScale = Vector3.one * 0.095f;
				GameObject gameObject = bannerTemplate;
				if (i > 0)
				{
					gameObject = Object.Instantiate(bannerTemplate, bannerTemplate.transform.position, Quaternion.identity);
					gameObject.transform.parent = bannerTemplate.transform.parent;
					gameObject.transform.position = dragCamera.ScreenToWorldPoint(modelViewerCamera.camera.WorldToScreenPoint(objectFromResource.transform.position));
					gameObject.transform.localPosition = new Vector3(gameObject.transform.localPosition.x, bannerTemplate.transform.localPosition.y, 0f);
				}
				TrophyBanner component = gameObject.GetComponent<TrophyBanner>();
				component.SetBanner(tournamentDefinition);
				trophyInfo.Add(new TrophyGroup(tournamentDefinition, objectFromResource, component, i, objectFromResource.transform.localPosition));
			}
			int count = tournaments.Count;
			_pageIndex = 0;
			maxPageIndex = count - 1;
			maxScrollPos = pageWidth * (float)(count - 1);
			_scrollPos = 0f;
			pageDots.numDots = count;
			pageDotGroup.SelectedIndex = 0;
		}
		pageIndex = index;
		scrollPos = pageWidth;
		trophyObjHolder.transform.localPosition = new Vector3(trophyHolderOrigin.x + _scrollPos, trophyHolderOrigin.y, trophyHolderOrigin.z);
		// As in the binary: the setter above clamps to >= 0, so this "latest completed tournament" branch never runs.
		if (_pageIndex == -1)
		{
			int num = -1;
			foreach (TournamentCompletedData completedTournament in Player.instance.completedTournaments)
			{
				TournamentCompletedData completedData = completedTournament;
				if (num < completedData.dayCompleted)
				{
					num = completedData.dayCompleted;
					pageIndex = tournaments.FindIndex((TournamentDefinition x) => x.tournamentName == completedData.tournamentName);
				}
			}
		}
		pageIndex = Mathf.Max(0, _pageIndex);
		SetPageIndex(_pageIndex);
		UpdateModels();
		screenIsSetUp = true;
	}

	private void SetPageIndex(int index)
	{
		pageIndex = index;
		if (moveTween != null)
		{
			moveTween.Kill();
		}
		moveTween = DOTween.To(() => scrollPos, delegate(float x)
		{
			scrollPos = x;
		}, (float)(-_pageIndex) * pageWidth, 0.25f).SetEase(Ease.OutSine).OnComplete(OnMoveComplete);
		pageDotGroup.SelectedIndex = _pageIndex;
		prevPageIndex = _pageIndex;
	}

	private void OnMoveComplete()
	{
		moveTween = null;
		trophyObjHolder.transform.localPosition = new Vector3(trophyHolderOrigin.x + _scrollPos, trophyHolderOrigin.y, trophyHolderOrigin.z);
		UpdateModelViewerTrophy();
	}

	private void UpdateModelViewerTrophy()
	{
		foreach (TrophyGroup item in trophyInfo)
		{
			if (item.pageIndex == _pageIndex)
			{
				item.trophyObj.transform.DOKill(true);
				item.trophyObj.transform.parent = modelViewer.transform;
				break;
			}
		}
		UpdateBannerPositions();
	}

	private void UpdateModels()
	{
		foreach (TrophyGroup item in trophyInfo)
		{
			TournamentCompletedData tournamentCompletedData = Player.instance.GetTournamentCompletedData(item.definition);
			for (int i = 0; i < item.allRenderers.Length; i++)
			{
				item.allRenderers[i].material.color = ((tournamentCompletedData == null) ? Color.black : Color.white);
			}
			item.banner.SetUnlocked(tournamentCompletedData != null);
		}
	}

	private void Update()
	{
		if (isDown)
		{
			curPosition = PortPointer.MousePos(); // Port-only: PortPointer (mouse + -portdebug test input)
			if (!isDragging)
			{
				Vector2 vector = new Vector2(curPosition.x - downPosition.x, curPosition.y - downPosition.y);
				if (Mathf.Abs(vector.x) / Screen.dpi >= startDragDistance && Mathf.Abs(vector.x / vector.y) > 1.6f)
				{
					isDragging = true;
				}
			}
			else
			{
				points.Add(curPosition - prevPosition);
				timestamps.Add(Time.time);
				float num = ((dragCamera.ScreenToWorldPoint(curPosition) - dragCamera.ScreenToWorldPoint(prevPosition)) * 0.0075f).x;
				if (_scrollPos + num > 0f || _scrollPos + num < 0f - maxScrollPos)
				{
					num *= 0.5f;
				}
				scrollPos = num + _scrollPos;
			}
			prevPosition = curPosition;
		}
		trophyObjHolder.transform.localPosition = new Vector3(trophyHolderOrigin.x + _scrollPos, trophyHolderOrigin.y, trophyHolderOrigin.z);
		PortHideOffPanelTrophies();
	}

	// Port-only: on the phone the neighbouring trophies and banners sat off-screen; at 16:9 they show beside the cyan
	// panel, so hide each trophy group whose centre is outside the middle of the screen.
	private void PortHideOffPanelTrophies()
	{
		Camera cam = modelViewerCamera.camera;
		foreach (TrophyGroup item in trophyInfo)
		{
			bool visible = Mathf.Abs(cam.WorldToViewportPoint(item.trophyObj.transform.position).x - 0.5f) < 0.2f;
			for (int i = 0; i < item.allRenderers.Length; i++)
			{
				item.allRenderers[i].enabled = visible;
			}
			if (item.banner.gameObject.activeSelf != visible)
			{
				item.banner.gameObject.SetActive(visible);
			}
		}
	}

	private void LateUpdate()
	{
		if (isDragging || moveTween != null)
		{
			UpdateBannerPositions();
		}
	}

	private void UpdateBannerPositions()
	{
		foreach (TrophyGroup item in trophyInfo)
		{
			Vector3 position = dragCamera.ScreenToWorldPoint(modelViewerCamera.camera.WorldToScreenPoint(item.trophyObj.transform.position));
			item.banner.transform.position = position;
			item.banner.transform.localPosition = new Vector3(item.banner.transform.localPosition.x, 92f, 0f);
		}
	}

	private void ResetTrophyModelTransforms(bool animate = true)
	{
		foreach (TrophyGroup item in trophyInfo)
		{
			GameObject trophyObj = item.trophyObj;
			if (trophyObj == null || trophyObjHolder == null || !(trophyObj.transform.parent != trophyObjHolder.transform))
			{
				continue;
			}
			trophyObj.transform.DOKill(false);
			trophyObj.transform.parent = trophyObjHolder.transform;
			if (animate)
			{
				trophyObj.transform.DORotate(new Vector3(0f, 180f, 0f), 0.5f, RotateMode.Fast).SetEase(Ease.OutSine);
				trophyObj.transform.DOLocalMove(item.holderLocalPosition, 0.5f).SetEase(Ease.OutSine);
			}
			else
			{
				trophyObj.transform.rotation = Quaternion.Euler(new Vector3(0f, 180f, 0f));
				trophyObj.transform.localPosition = item.holderLocalPosition;
			}
		}
	}

	private void HandleOnDown()
	{
		isDown = true;
		if (moveTween != null)
		{
			moveTween.Kill();
			moveTween = null;
		}
		ResetTrophyModelTransforms(true);
		modelViewer.ResetRotation();
		prevPosition = (curPosition = (downPosition = PortPointer.MousePos())); // Port-only: PortPointer (mouse + -portdebug test input)
	}

	protected virtual void HandleOnRelease()
	{
		isDown = false;
		if (!isDragging)
		{
			UpdateModelViewerTrophy();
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
			float num4 = ((!(_scrollPos >= 0f)) ? Mathf.Abs(_scrollPos) : 0f);
			if (Mathf.Abs(num2) / Screen.dpi >= swipeDistance)
			{
				int value;
				if (num2 > 0f && _pageIndex >= 1)
				{
					value = _pageIndex - 1;
				}
				else if (num2 < 0f && _pageIndex < maxPageIndex)
				{
					value = _pageIndex + 1;
				}
				else
				{
					value = Mathf.Clamp(Mathf.RoundToInt(num4 / pageWidth), 0, maxPageIndex);
				}
				pageIndex = value;
			}
			else
			{
				pageIndex = Mathf.Clamp(Mathf.RoundToInt(num4 / pageWidth), 0, maxPageIndex);
			}
			SetPageIndex(_pageIndex);
		}
		points.Clear();
		timestamps.Clear();
	}
}
