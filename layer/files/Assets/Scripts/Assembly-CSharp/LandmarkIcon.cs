using System.Collections;
using System.Diagnostics;
using DG.Tweening;
using UnityEngine;

[SelectionBase]
public class LandmarkIcon : MonoBehaviour
{
	public tk2dSprite sprite;

	public tk2dSprite tailSprite;

	public Renderer[] arrows;

	public Camera mainCamera;

	public Camera guiCamera;

	public Transform landmark;

	public Vector3 landmarkOffset = Vector3.zero;

	public float scaleFactor = 0.003f;

	public float minScale = 0.2f;

	public float maxScale = 0.5f;

	public bool snapToEdge = true;

	public bool useDirectPath = true;

	public bool hideWhenInView;

	public bool hideAtMinScale;

	public bool showTail;

	public bool visible = true;

	private Renderer tailSpriteRenderer;

	private bool isHidden = true;

	private Sequence fadeInSequence;

	private Sequence fadeOutSequence;

	private float tailLength;

	private bool isDestroyed;

	public tk2dSprite waypointArrow;

	public tk2dUIItem uiItem;

	public BoxCollider2D boxCollider;

	private float colliderSelectedSize = 60f;

	private float colliderUnSelectedSize = 35f;

	private bool isCorrectParent = true;

	private bool checkedForCorrectParent;

	private float _screenWidth = -1f;

	private float _screenHeight = -1f;

	private TitleScreenController _titleScreenController;

	public bool IsManualWayPoint;

	public bool isSelectedLandmarkWayPoint;

	private Animator _animator;

	private float screenWidth
	{
		get
		{
			if (_screenWidth <= 0f || _screenWidth != (float)Screen.width) // Port-only: the window can be resized (window/fullscreen, orientation, resolution); the original cached the first size forever
			{
				_screenWidth = Screen.width;
			}
			return _screenWidth;
		}
	}

	private float screenHeight
	{
		get
		{
			if (_screenHeight <= 0f || _screenHeight != (float)Screen.height) // Port-only: the window can be resized (window/fullscreen, orientation, resolution); the original cached the first size forever
			{
				_screenHeight = Screen.height;
			}
			return _screenHeight;
		}
	}

	private TitleScreenController titleScreenController
	{
		get
		{
			if (_titleScreenController == null)
			{
				_titleScreenController = TitleScreenController.instance;
			}
			return _titleScreenController;
		}
	}

	public Animator animator
	{
		get
		{
			if (_animator == null)
			{
				_animator = GetComponent<Animator>();
			}
			return _animator;
		}
	}

	private void Awake()
	{
		if (sprite == null)
		{
			sprite = GetComponentInChildren<tk2dSprite>();
		}
		if (mainCamera == null)
		{
			mainCamera = tk2dCamera.CameraForLayer(LayerMask.NameToLayer("Default")).ScreenCamera;
		}
		if (guiCamera == null)
		{
			guiCamera = GUICamera.instance.camera;
		}
		Color color = sprite.color;
		color.a = 0f;
		sprite.color = color;
		Color color2 = tailSprite.color;
		color2.a = 0f;
		tailSprite.color = color2;
		sprite.gameObject.SetActive(false);
		tailSprite.gameObject.SetActive(false);
	}

	private void Start()
	{
		useDirectPath = PlayerPrefs.GetInt("UseDirectPath", 1) == 1;
		tailLength = tailSprite.GetBounds().size.y;
		tailSpriteRenderer = tailSprite.GetComponent<Renderer>();
		tailSpriteRenderer.enabled = showTail;
	}

	private void OnEnable()
	{
		CityController.instance.OnLandmarkWayPointClicked += SelectLandmarkWayPoint;
		uiItem.OnDown += HandleOnDown;
		uiItem.OnClick += HandleOnClick;
		uiItem.OnRelease += HandleOnRelease;
		isCorrectParent = true;
		checkedForCorrectParent = false;
	}

	private void OnDisable()
	{
		if (CityController.instance != null)
		{
			CityController.instance.OnLandmarkWayPointClicked -= SelectLandmarkWayPoint;
		}
		uiItem.OnDown -= HandleOnDown;
		uiItem.OnClick -= HandleOnClick;
		uiItem.OnRelease -= HandleOnRelease;
	}

	private void Reset()
	{
		sprite = GetComponentInChildren<tk2dSprite>();
	}

	private void OnApplicationPause(bool pauseStatus)
	{
		if (!pauseStatus && PlayerPrefs.HasKey("UseDirectPath"))
		{
			useDirectPath = PlayerPrefs.GetInt("UseDirectPath", 1) == 1;
		}
	}

	private void OnDestroy()
	{
		isDestroyed = true;
	}

	private void LateUpdate()
	{
		if (isDestroyed || landmark == null)
		{
			return;
		}
		if (!visible || (titleScreenController != null && titleScreenController.titleScreenActive))
		{
			if (!isHidden)
			{
				FadeOut();
				isHidden = true;
			}
			return;
		}
		Transform spriteTransform = sprite.transform;
		Vector3 screenPos = mainCamera.WorldToScreenPoint(landmark.position + landmarkOffset);
		Vector3 viewportPos = mainCamera.WorldToViewportPoint(landmark.position + landmarkOffset);
		Vector3 screenCenter = new Vector3(screenWidth * 0.5f, screenHeight * 0.5f, screenPos.z);
		Vector3 iconScreenPos = guiCamera.WorldToScreenPoint(spriteTransform.position);
		Transform tailTransform = null;
		if (showTail)
		{
			tailTransform = tailSprite.transform;
			float angle = Mathf.Atan2(screenPos.y - screenCenter.y, screenPos.x - screenCenter.x) * 57.29578f;
			Vector3 eulerAngles = tailTransform.localRotation.eulerAngles;
			tailTransform.localRotation = Quaternion.Euler(eulerAngles.x, eulerAngles.y, angle + 90f);
		}
		float distance = Vector3.Distance(mainCamera.ScreenToWorldPoint(screenPos), mainCamera.ScreenToWorldPoint(screenCenter));
		Vector3 scale = sprite.scale;
		scale.x = Mathf.Clamp(maxScale - distance * scaleFactor, minScale, maxScale);
		scale.y = scale.x;
		sprite.scale = scale;
		tailSprite.scale = scale;
		if (hideAtMinScale && scale.x == minScale && !isHidden)
		{
			FadeOut();
			isHidden = true;
		}
		else if ((!hideAtMinScale || minScale < scale.x) && isHidden && (viewportPos.y > 1f || viewportPos.y < 0f || viewportPos.x < 0f || viewportPos.x > 1f || !hideWhenInView))
		{
			FadeIn();
			isHidden = false;
		}
		Bounds bounds = sprite.GetBounds();
		Vector3 maxScreen = guiCamera.WorldToScreenPoint(new Vector3(spriteTransform.position.x + bounds.center.x + bounds.extents.x, spriteTransform.position.y + bounds.center.y + bounds.extents.y, spriteTransform.position.z));
		Vector3 minScreen = guiCamera.WorldToScreenPoint(new Vector3(spriteTransform.position.x + bounds.center.x - bounds.extents.x, spriteTransform.position.y + bounds.center.y - bounds.extents.y, spriteTransform.position.z));
		float maxX = maxScreen.x;
		float maxY = maxScreen.y;
		float minX = minScreen.x;
		float minY = minScreen.y;
		if (showTail)
		{
			Vector3 tailEnd = guiCamera.WorldToScreenPoint(tailTransform.TransformPoint(new Vector3(0f, scale.x * tailLength, 0f)));
			maxX = Mathf.Max(tailEnd.x, maxX);
			maxY = Mathf.Max(tailEnd.y, maxY);
			minX = Mathf.Min(minX, tailEnd.x);
			minY = Mathf.Min(minY, tailEnd.y);
		}
		float right = maxX - iconScreenPos.x;
		float top = maxY - iconScreenPos.y;
		float bottom = iconScreenPos.y - minY;
		float left = iconScreenPos.x - minX;
		Vector3 newPosition;
		if (!snapToEdge || (left <= screenPos.x && bottom <= screenPos.y && screenPos.x <= screenWidth - right && screenPos.y <= screenHeight - top))
		{
			if (!hideWhenInView)
			{
				if (isHidden)
				{
					FadeIn();
					isHidden = false;
				}
			}
			else if (!isHidden)
			{
				FadeOut();
				isHidden = true;
			}
			tailSpriteRenderer.enabled = false;
			if (animator != null && !animator.enabled)
			{
				return;
			}
			Vector3 worldPos = guiCamera.ScreenToWorldPoint(screenPos);
			newPosition = new Vector3(worldPos.x, worldPos.y, IsManualWayPoint ? 10f : 0f);
		}
		else
		{
			if ((!hideAtMinScale || (hideWhenInView && minScale < scale.x)) && isHidden)
			{
				FadeIn();
				isHidden = false;
			}
			tailSpriteRenderer.enabled = showTail;
			if (animator != null && !animator.enabled)
			{
				return;
			}
			if (!useDirectPath)
			{
				float x = left;
				if (left <= screenPos.x)
				{
					x = screenPos.x;
					if (screenWidth - right < screenPos.x)
					{
						x = screenWidth - right;
					}
				}
				float y = bottom;
				if (bottom <= screenPos.y)
				{
					y = screenPos.y;
					if (screenHeight - top < screenPos.y)
					{
						y = screenHeight - top;
					}
				}
				screenPos.x = x;
				screenPos.y = y;
				Vector3 worldPos2 = guiCamera.ScreenToWorldPoint(screenPos);
				newPosition = new Vector3(worldPos2.x, worldPos2.y, isSelectedLandmarkWayPoint ? 10f : (0f - scale.x));
			}
			else
			{
				Vector3 direction = screenPos - screenCenter;
				Vector3 intersection;
				bool found = Math3d.LineLineIntersection(out intersection, screenCenter, direction, new Vector3(screenWidth - right, 0f, screenPos.z), new Vector3(0f, 1f, 0f) * screenHeight) && intersection.y >= bottom && intersection.y <= screenHeight - top;
				if (!found)
				{
					found = Math3d.LineLineIntersection(out intersection, screenCenter, direction, new Vector3(left, 0f, screenPos.z), new Vector3(0f, 1f, 0f) * screenHeight) && intersection.y >= bottom && intersection.y <= screenHeight - top;
				}
				if (!found)
				{
					found = Math3d.LineLineIntersection(out intersection, screenCenter, direction, new Vector3(0f, screenHeight - top, screenPos.z), new Vector3(1f, 0f, 0f) * screenWidth) && intersection.x >= left && intersection.x <= screenWidth - right;
				}
				if (!found)
				{
					Math3d.LineLineIntersection(out intersection, screenCenter, direction, new Vector3(0f, bottom, screenPos.z), new Vector3(1f, 0f, 0f) * screenWidth);
				}
				if (intersection.x < left)
				{
					intersection.x = left;
				}
				else if (screenWidth - right < intersection.x)
				{
					intersection.x = screenWidth - right;
				}
				if (intersection.y < bottom)
				{
					intersection.y = bottom;
				}
				else if (screenHeight - top < intersection.y)
				{
					intersection.y = screenHeight - top;
				}
				Vector3 worldPos3 = guiCamera.ScreenToWorldPoint(intersection);
				newPosition = new Vector3(worldPos3.x, worldPos3.y, 0f - scale.x);
			}
		}
		if (!checkedForCorrectParent)
		{
			checkedForCorrectParent = true;
			isCorrectParent = !(base.transform.parent.GetComponent<tk2dCameraAnchor>() != null);
		}
		if (isCorrectParent)
		{
			base.transform.parent.position = newPosition;
		}
		else
		{
			base.transform.position = newPosition;
		}
	}

	private void FadeIn()
	{
		if (animator != null)
		{
			animator.enabled = true;
		}
		if (isDestroyed || !(sprite.color.a < 0.99f) || LoadingScreenCover.isLoading || fadeInSequence != null)
		{
			return;
		}
		if (fadeOutSequence != null)
		{
			fadeOutSequence.Kill();
			fadeOutSequence = null;
		}
		if (sprite != null)
		{
			sprite.gameObject.SetActive(true);
		}
		if (tailSprite != null)
		{
			tailSprite.gameObject.SetActive(true);
		}
		fadeInSequence = DOTween.Sequence().OnComplete(OnFadeInComplete);
		fadeInSequence.Append(DOTween.ToAlpha(() => sprite.color, delegate(Color x)
		{
			sprite.color = x;
		}, 1f, 0.25f));
		fadeInSequence.Insert(0f, DOTween.ToAlpha(() => tailSprite.color, delegate(Color x)
		{
			tailSprite.color = x;
		}, 1f, 0.25f));
		fadeInSequence.Play();
		for (int i = 0; i < arrows.Length; i++)
		{
			arrows[i].enabled = true;
		}
	}

	private void FadeOut()
	{
		if (isDestroyed || !(sprite.color.a > 0.01f) || LoadingScreenCover.isLoading || fadeOutSequence != null)
		{
			return;
		}
		if (fadeInSequence != null)
		{
			fadeInSequence.Kill();
			fadeInSequence = null;
		}
		fadeOutSequence = DOTween.Sequence().OnComplete(OnFadeOutComplete);
		fadeOutSequence.Append(DOTween.ToAlpha(() => sprite.color, delegate(Color x)
		{
			sprite.color = x;
		}, 0f, 0.25f));
		fadeOutSequence.Insert(0f, DOTween.ToAlpha(() => tailSprite.color, delegate(Color x)
		{
			tailSprite.color = x;
		}, 0f, 0.25f));
		fadeOutSequence.Play();
		for (int i = 0; i < arrows.Length; i++)
		{
			arrows[i].enabled = false;
		}
	}

	private void OnFadeInComplete()
	{
		fadeInSequence = null;
	}

	private void OnFadeOutComplete()
	{
		fadeOutSequence = null;
		if (sprite != null)
		{
			sprite.gameObject.SetActive(false);
		}
		if (tailSprite != null)
		{
			tailSprite.gameObject.SetActive(false);
		}
		if (animator != null)
		{
			animator.enabled = false;
		}
	}

	[DebuggerHidden]
	private IEnumerator DelayRenableCollider()
	{
		yield return new WaitForSeconds(0.02f);
		boxCollider.enabled = true;
	}

	[DebuggerHidden]
	private IEnumerator DelayDisableGameObject()
	{
		yield return new WaitForSeconds(0.3f);
		base.gameObject.SetActive(false);
		boxCollider.enabled = false;
	}

	private void HandleOnDown()
	{
		if (CityController.instance.zoomType == ZoomType.Normal)
		{
			CityController.instance.LandmarkWayPointDown(this);
		}
		CityController.instance.PreventManualWayPoint(true);
	}

	private void HandleOnClick()
	{
		if (!CityController.instance.pinchZoomer.isZoomedOut)
		{
			return;
		}
		if (CityController.instance.zoomType == ZoomType.Normal)
		{
			CityController.instance.LandmarkWayPointClicked(this, true, false);
		}
		boxCollider.enabled = false;
		if (CityController.instance.zoomType != ZoomType.Tunnel)
		{
			StartCoroutine("DelayRenableCollider");
		}
	}

	private void HandleOnRelease()
	{
		if (CityController.instance.zoomType == ZoomType.Normal)
		{
			CityController.instance.LandmarkWayPointReleased(this);
		}
		StartCoroutine(DelayRenableManualWayPoint());
	}

	[DebuggerHidden]
	private IEnumerator DelayRenableManualWayPoint()
	{
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();
		CityController.instance.PreventManualWayPoint(false);
	}

	private void SelectLandmarkWayPoint(LandmarkIcon icon, bool unselectSelected = true, bool manualWayPointClick = false)
	{
		if (icon != this)
		{
			isSelectedLandmarkWayPoint = false;
			if (!animator.IsName("Landmarkicon_hold"))
			{
				animator.Play("Landmarkicon_hold");
			}
			if (IsManualWayPoint && !manualWayPointClick)
			{
				boxCollider.enabled = false;
				base.gameObject.SetActive(false);
			}
			boxCollider.size = new Vector2(colliderUnSelectedSize, colliderUnSelectedSize);
			return;
		}
		if (isSelectedLandmarkWayPoint && unselectSelected && (!IsManualWayPoint || (!manualWayPointClick && base.gameObject.activeInHierarchy)))
		{
			isSelectedLandmarkWayPoint = false;
			if (!animator.IsName("Landmarkicon_select_outro"))
			{
				animator.Play("Landmarkicon_select_outro");
			}
			if (IsManualWayPoint)
			{
				StopCoroutine("DelayDisableGameObject");
				StartCoroutine("DelayDisableGameObject");
			}
			boxCollider.size = new Vector2(colliderUnSelectedSize, colliderUnSelectedSize);
		}
		else
		{
			isSelectedLandmarkWayPoint = true;
			if (IsManualWayPoint)
			{
				boxCollider.enabled = true;
				StopCoroutine("DelayDisableGameObject");
				base.gameObject.SetActive(true);
			}
			if (!animator.IsNamed("Landmarkicon_select", "Landmarkicon_select_loop"))
			{
				animator.Play("Landmarkicon_select");
			}
			boxCollider.size = new Vector2(colliderSelectedSize, colliderSelectedSize);
		}
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_gui_markerplace", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
	}
}
