using System;
using System.Collections.Generic;
using DG.Tweening;
using TouchScript.Gestures;
using UnityEngine;

[DisallowMultipleComponent]
public class CameraPinchZoomer : MonoBehaviour
{
	private Action ZoomStarted__BackingField;

	private Action ZoomFinished__BackingField;

	private Action ZoomedOut__BackingField;

	private Action ZoomedIn__BackingField;

	private Action ZoomedOutMoveFinished__BackingField;

	private Action ZoomedInMoveFinished__BackingField;

	private Action CamReachedTargetPos__BackingField;

	private Action<Vector2> SingleTap__BackingField;

	public Camera thisCamera;

	public Transform cameraTransform;

	public ScaleGesture scaleGesture;

	public PanGesture panGesture;

	public TapGesture doubleTapGesture;

	public TapGesture singleTapGesture;

	public float zoomFactor = 1f;

	public float approachFactor = 9f;

	public float maxZDistance = -12f;

	public float dampening = 0.15f;

	public float swipeTimeRange = 0.2f;

	public float swipeDistance = 0.3f;

	public float defaultZoomedOutDistance = 50f;

	public float zoomedInMinDistance = -10f;

	public float zoomedInMaxDistance = -14f;

	public float zoomedOutMinDistance = -30f;

	public float zoomedOutMaxDistance = -70f;

	public float panMinX = -13f;

	public float panMaxX = 22.5f;

	public float panMinZ = -28f;

	public float panMaxZ = 16f;

	public Vector3 zoomedOutRotation = new Vector3(75f, 0f, 0f);

	private CameraFollow _cameraFollow;

	private Vector3 homePosition;

	private Vector3 homeRotation;

	private Vector3 defaultZoomOutPosition;

	private float zoomDelta;

	private Vector3 panDelta;

	private List<float> deltas;

	private List<float> timestamps;

	private Tweener zoomRotateTween;

	private bool zoomStarted;

	private float tolerance = 0.02f;

	public Vector3 targetOffset = Vector3.zero;

	private bool underInteria;

	private float smoothTime;

	private float smoothDuration = 1f;

	private float smoothDampTime;

	private float lastPanTime;

	private bool _isZoomedOut;

	private bool _allowPinchZoom = true;

	private bool _allowPan = true;

	private bool _allowDoubleClickZoomIn = true;

	private Vector3 _targetPosition;

	public CameraFollow cameraFollow
	{
		get
		{
			return _cameraFollow;
		}
	}

	public Vector3 HomeRotation
	{
		get
		{
			return homeRotation;
		}
		set
		{
			homeRotation = value;
			if (!_isZoomedOut)
			{
				base.transform.DOLocalRotate(homeRotation, 0.4f).SetEase(Ease.OutSine);
			}
		}
	}

	public bool isZoomedOut
	{
		get
		{
			return _isZoomedOut;
		}
	}

	public bool allowPinchZoom
	{
		get
		{
			return _allowPinchZoom;
		}
		set
		{
			_allowPinchZoom = value;
		}
	}

	public bool allowPan
	{
		get
		{
			return _allowPan;
		}
		set
		{
			_allowPan = value;
		}
	}

	public bool allowDoubleClickZoomIn
	{
		get
		{
			return _allowDoubleClickZoomIn;
		}
		set
		{
			_allowDoubleClickZoomIn = value;
		}
	}

	public Vector3 targetPosition
	{
		get
		{
			return _targetPosition;
		}
		set
		{
			_targetPosition = value;
		}
	}

	public event Action ZoomStarted
	{
		add
		{
			ZoomStarted__BackingField = (Action)Delegate.Combine(ZoomStarted__BackingField, value);
		}
		remove
		{
			ZoomStarted__BackingField = (Action)Delegate.Remove(ZoomStarted__BackingField, value);
		}
	}

	public event Action ZoomFinished
	{
		add
		{
			ZoomFinished__BackingField = (Action)Delegate.Combine(ZoomFinished__BackingField, value);
		}
		remove
		{
			ZoomFinished__BackingField = (Action)Delegate.Remove(ZoomFinished__BackingField, value);
		}
	}

	public event Action ZoomedOut
	{
		add
		{
			ZoomedOut__BackingField = (Action)Delegate.Combine(ZoomedOut__BackingField, value);
		}
		remove
		{
			ZoomedOut__BackingField = (Action)Delegate.Remove(ZoomedOut__BackingField, value);
		}
	}

	public event Action ZoomedIn
	{
		add
		{
			ZoomedIn__BackingField = (Action)Delegate.Combine(ZoomedIn__BackingField, value);
		}
		remove
		{
			ZoomedIn__BackingField = (Action)Delegate.Remove(ZoomedIn__BackingField, value);
		}
	}

	public event Action ZoomedOutMoveFinished
	{
		add
		{
			ZoomedOutMoveFinished__BackingField = (Action)Delegate.Combine(ZoomedOutMoveFinished__BackingField, value);
		}
		remove
		{
			ZoomedOutMoveFinished__BackingField = (Action)Delegate.Remove(ZoomedOutMoveFinished__BackingField, value);
		}
	}

	public event Action ZoomedInMoveFinished
	{
		add
		{
			ZoomedInMoveFinished__BackingField = (Action)Delegate.Combine(ZoomedInMoveFinished__BackingField, value);
		}
		remove
		{
			ZoomedInMoveFinished__BackingField = (Action)Delegate.Remove(ZoomedInMoveFinished__BackingField, value);
		}
	}

	public event Action CamReachedTargetPos
	{
		add
		{
			CamReachedTargetPos__BackingField = (Action)Delegate.Combine(CamReachedTargetPos__BackingField, value);
		}
		remove
		{
			CamReachedTargetPos__BackingField = (Action)Delegate.Remove(CamReachedTargetPos__BackingField, value);
		}
	}

	public event Action<Vector2> SingleTap
	{
		add
		{
			SingleTap__BackingField = (Action<Vector2>)Delegate.Combine(SingleTap__BackingField, value);
		}
		remove
		{
			SingleTap__BackingField = (Action<Vector2>)Delegate.Remove(SingleTap__BackingField, value);
		}
	}

	private void Awake()
	{
		_targetPosition = cameraTransform.localPosition;
		homePosition = _targetPosition;
		homeRotation = base.transform.localRotation.eulerAngles;
		if (defaultZoomedOutDistance < 0f)
		{
			defaultZoomedOutDistance = -defaultZoomedOutDistance;
		}
		defaultZoomOutPosition = new Vector3(homePosition.x, homePosition.y, -defaultZoomedOutDistance);
		deltas = new List<float>();
		timestamps = new List<float>();
		_cameraFollow = GetComponent<CameraFollow>();
		TapGesture[] taps = GetComponentsInChildren<TapGesture>();
		for (int i = 0; i < taps.Length; i++)
		{
			if (taps[i].NumberOfTapsRequired == 2)
			{
				doubleTapGesture = taps[i];
			}
			else if (taps[i].NumberOfTapsRequired == 1)
			{
				singleTapGesture = taps[i];
			}
		}
	}

	private void OnEnable()
	{
		scaleGesture.ScaleStarted += HandleScaleStarted;
		scaleGesture.Scaled += HandleScaled;
		scaleGesture.ScaleCompleted += HandleScaleCompleted;
	}

	private void OnDisable()
	{
		scaleGesture.ScaleStarted -= HandleScaleStarted;
		scaleGesture.Scaled -= HandleScaled;
		scaleGesture.ScaleCompleted -= HandleScaleCompleted;
	}

	private void OnDestroy()
	{
		ClearEvents();
	}

	private void ClearEvents()
	{
		CamReachedTargetPos__BackingField = null;
		SingleTap__BackingField = null;
		ZoomedOutMoveFinished__BackingField = null;
		ZoomedInMoveFinished__BackingField = null;
		ZoomedOut__BackingField = null;
		ZoomedIn__BackingField = null;
		ZoomStarted__BackingField = null;
		ZoomFinished__BackingField = null;
	}

	private void LateUpdate()
	{
		if (cameraTransform.localPosition != _targetPosition + targetOffset)
		{
			zoomStarted = Vector3.Distance(cameraTransform.localPosition, _targetPosition + targetOffset) > tolerance;
			cameraTransform.localPosition = Vector3.Lerp(cameraTransform.localPosition, _targetPosition + targetOffset, Time.deltaTime * approachFactor);
		}
		if (zoomStarted && Vector3.Distance(cameraTransform.localPosition, _targetPosition + targetOffset) <= tolerance)
		{
			zoomStarted = false;
			if (CamReachedTargetPos__BackingField != null)
			{
				CamReachedTargetPos__BackingField();
			}
		}
		if (!underInteria || smoothTime > smoothDuration)
		{
			underInteria = false;
			smoothTime = 0f;
			smoothDampTime = 0f;
			return;
		}
		smoothTime += Time.smoothDeltaTime;
		smoothDampTime += Time.smoothDeltaTime / smoothDuration;
		Vector3 position = base.transform.position;
		base.transform.position = new Vector3(Mathf.Clamp(position.x - panDelta.x, panMinX, panMaxX), position.y, Mathf.Clamp(position.z - panDelta.z, panMinZ, panMaxZ));
		panDelta = Vector3.Lerp(panDelta, Vector3.zero, Mathf.SmoothStep(0f, 1f, smoothDampTime));
	}

	// Port-only: the mouse wheel does what a pinch does (wheel down zooms out to the map, wheel up back to Robin).
	private void Update()
	{
		float wheel = Input.mouseScrollDelta.y;
		if (!_allowPinchZoom || wheel == 0f || (wheel < 0f) == _isZoomedOut)
		{
			return;
		}
		OnZoomStarted();
		if (wheel < 0f)
		{
			ZoomOut(-defaultZoomOutPosition.z);
		}
		else
		{
			ZoomIn(-homePosition.z);
		}
		OnZoomFinished();
	}

	private void ToggleZoom()
	{
		if (_isZoomedOut)
		{
			ZoomIn();
		}
		else
		{
			ZoomOut();
		}
	}

	public void ZoomIn(bool playSFX = true)
	{
		ZoomIn(-homePosition.z, playSFX);
	}

	public void ZoomIn(float zoomInDistance, bool playSFX = true)
	{
		if (!_isZoomedOut)
		{
			return;
		}
		if (playSFX)
		{
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_map_zoom-in", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
		base.transform.DOKill();
		_targetPosition.z = -zoomInDistance;
		_isZoomedOut = false;
		zoomFactor *= 0.5f;
		if (zoomRotateTween != null)
		{
			zoomRotateTween.Kill();
		}
		zoomRotateTween = base.transform.DOLocalRotate(homeRotation, 0.4f).SetEase(Ease.OutSine).OnComplete(OnZoomedInMoveFinished);
		panGesture.PanStarted -= HandlePanStarted;
		panGesture.Panned -= HandlePanned;
		panGesture.PanCompleted -= HandlePanCompleted;
		doubleTapGesture.Tapped -= HandleDoubleTapped;
		singleTapGesture.Tapped -= HandleSingleTapped;
		_cameraFollow.enabled = true;
		OnZoomedIn();
	}

	public void ZoomOut(bool playSFX = true)
	{
		ZoomOut(-defaultZoomOutPosition.z, playSFX);
	}

	public void ZoomOut(float zoomOutDistance, bool playSFX = true)
	{
		if (_isZoomedOut)
		{
			return;
		}
		if (playSFX)
		{
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_map_zoom-out", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
		_targetPosition.z = -zoomOutDistance;
		_isZoomedOut = true;
		zoomFactor += zoomFactor;
		if (zoomRotateTween != null)
		{
			zoomRotateTween.Kill();
		}
		zoomRotateTween = base.transform.DOLocalRotate(zoomedOutRotation, 0.4f).SetEase(Ease.OutSine).OnComplete(OnZoomedOutMoveFinished);
		panGesture.PanStarted += HandlePanStarted;
		panGesture.Panned += HandlePanned;
		panGesture.PanCompleted += HandlePanCompleted;
		doubleTapGesture.Tapped += HandleDoubleTapped;
		singleTapGesture.Tapped += HandleSingleTapped;
		_cameraFollow.enabled = false;
		OnZoomedOut();
	}

	private void HandleDoubleTapped(object sender, EventArgs e)
	{
		if (_allowDoubleClickZoomIn)
		{
			ZoomIn();
		}
	}

	private void HandleSingleTapped(object sender, EventArgs e)
	{
		OnSingleTap(singleTapGesture.ScreenPosition);
	}

	private void HandleScaleStarted(object sender, EventArgs e)
	{
		if (_allowPinchZoom)
		{
			zoomDelta = 0f;
			SwipeManager.instance.enabled = false;
			deltas.Clear();
			timestamps.Clear();
			OnZoomStarted();
		}
	}

	private void HandleScaled(object sender, EventArgs e)
	{
		if (_allowPinchZoom)
		{
			TouchScript.ITouch touch = scaleGesture.ActiveTouches[0];
			TouchScript.ITouch touch2 = scaleGesture.ActiveTouches[1];
			float current = Vector2.Distance(touch.Position, touch2.Position);
			float previous = Vector2.Distance(touch.PreviousPosition, touch2.PreviousPosition);
			zoomDelta = (current - previous) / (Screen.dpi > 0f ? Screen.dpi : 96f); // Port-only: desktop may report dpi 0
			deltas.Add(zoomDelta);
			timestamps.Add(Time.unscaledTime);
			if (zoomDelta > 0f && _targetPosition.z > maxZDistance)
			{
				zoomDelta *= dampening;
			}
			_targetPosition.z += zoomDelta * zoomFactor;
			if (!_isZoomedOut)
			{
				_targetPosition.z = Mathf.Clamp(_targetPosition.z, zoomedInMaxDistance, zoomedInMinDistance);
			}
			else
			{
				_targetPosition.z = Mathf.Clamp(_targetPosition.z, zoomedOutMaxDistance, zoomedOutMinDistance);
			}
		}
	}

	private void TestPinchZoomIn()
	{
		zoomDelta = 0.1f;
		if (_targetPosition.z > maxZDistance)
		{
			zoomDelta = dampening * 0.1f;
		}
		_targetPosition.z += zoomDelta * zoomFactor;
		if (!_isZoomedOut)
		{
			_targetPosition.z = Mathf.Clamp(_targetPosition.z, zoomedInMaxDistance, zoomedInMinDistance);
		}
		else
		{
			_targetPosition.z = Mathf.Clamp(_targetPosition.z, zoomedOutMaxDistance, zoomedOutMinDistance);
		}
	}

	private void TestPinchZoomOut()
	{
		zoomDelta = -0.1f;
		_targetPosition.z += zoomDelta * zoomFactor;
		if (!_isZoomedOut)
		{
			_targetPosition.z = Mathf.Clamp(_targetPosition.z, zoomedInMaxDistance, zoomedInMinDistance);
		}
		else
		{
			_targetPosition.z = Mathf.Clamp(_targetPosition.z, zoomedOutMaxDistance, zoomedOutMinDistance);
		}
	}

	private void HandleScaleCompleted(object sender, EventArgs e)
	{
		if (!_allowPinchZoom)
		{
			return;
		}
		zoomDelta = 0f;
		float unscaledTime = Time.unscaledTime;
		float sign = Mathf.Sign(deltas[deltas.Count - 1]);
		float total = 0f;
		for (int num = deltas.Count - 1; num >= 0; num--)
		{
			if (timestamps[num] < unscaledTime - swipeTimeRange || Mathf.Sign(deltas[num]) != sign)
			{
				break;
			}
			total += deltas[num];
		}
		if (total > 0f && Mathf.Abs(total) > swipeDistance && _isZoomedOut)
		{
			ZoomIn(-homePosition.z);
		}
		else if (total < 0f && Mathf.Abs(total) > swipeDistance && !_isZoomedOut)
		{
			ZoomOut(-defaultZoomOutPosition.z);
		}
		else if (_isZoomedOut)
		{
			_targetPosition = defaultZoomOutPosition;
		}
		else
		{
			_targetPosition = homePosition;
		}
		SwipeManager.instance.enabled = true;
		OnZoomFinished();
	}

	private void HandlePanStarted(object sender, EventArgs e)
	{
		underInteria = false;
	}

	private void HandlePanned(object sender, EventArgs e)
	{
		PortPanBy(panGesture.ScreenPosition, panGesture.PreviousScreenPosition);
	}

	// Port-only split of HandlePanned (as TT2's PanBy) so the pad/arrow map pan in PortKeyMove shares it.
	public void PortPanBy(Vector2 screenPosition, Vector2 previousScreenPosition)
	{
		if (_allowPan)
		{
			Plane plane = new Plane(Vector3.up, Vector3.zero);
			Ray ray = thisCamera.ScreenPointToRay(screenPosition);
			float enter;
			plane.Raycast(ray, out enter);
			Vector3 point = ray.GetPoint(enter);
			Ray ray2 = thisCamera.ScreenPointToRay(previousScreenPosition);
			plane.Raycast(ray2, out enter);
			Vector3 point2 = ray2.GetPoint(enter);
			panDelta = point - point2;
			Vector3 position = base.transform.position;
			base.transform.position = new Vector3(Mathf.Clamp(position.x - panDelta.x, panMinX, panMaxX), position.y, Mathf.Clamp(position.z - panDelta.z, panMinZ, panMaxZ));
			lastPanTime = Time.time;
		}
	}

	private void HandlePanCompleted(object sender, EventArgs e)
	{
		if (_allowPan)
		{
			float time = Time.time;
			if ((panDelta.x <= 0.01f && panDelta.x >= -0.01f && panDelta.z <= 0.01f && panDelta.z >= -0.01f) || (double)(time - lastPanTime) > 0.1)
			{
				underInteria = false;
				panDelta = Vector3.zero;
			}
			else
			{
				underInteria = true;
			}
		}
	}

	private void OnSingleTap(Vector2 screenPosition)
	{
		if (SingleTap__BackingField != null)
		{
			SingleTap__BackingField(screenPosition);
		}
	}

	protected void OnZoomStarted()
	{
		if (ZoomStarted__BackingField != null)
		{
			ZoomStarted__BackingField();
		}
	}

	protected void OnZoomFinished()
	{
		if (ZoomFinished__BackingField != null)
		{
			ZoomFinished__BackingField();
		}
	}

	protected void OnZoomedOut()
	{
		if (ZoomedOut__BackingField != null)
		{
			ZoomedOut__BackingField();
		}
	}

	protected void OnZoomedIn()
	{
		if (ZoomedIn__BackingField != null)
		{
			ZoomedIn__BackingField();
		}
	}

	private void OnZoomedOutMoveFinished()
	{
		if (ZoomedOutMoveFinished__BackingField != null)
		{
			ZoomedOutMoveFinished__BackingField();
		}
	}

	private void OnZoomedInMoveFinished()
	{
		if (ZoomedInMoveFinished__BackingField != null)
		{
			ZoomedInMoveFinished__BackingField();
		}
	}
}
