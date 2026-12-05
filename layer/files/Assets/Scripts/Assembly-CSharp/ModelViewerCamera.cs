using System;
using TouchScript.Gestures;
using UnityEngine;

[RequireComponent(typeof(UnityEngine.Camera))]
public class ModelViewerCamera : MonoBehaviour
{
	public Transform target;

	public Vector3 targetOffset;

	public float defaultDistance;

	public float defaultFOV;

	public float maxDistance;

	public float minDistance;

	public float maxFOV;

	public float minFOV;

	public int zoomRate;

	public float zoomDampening;

	public bool zoomEnabled;

	public ScaleGesture scaleGesture;

	public bool showDebugGUI;

	private Camera _camera;

	private float currentDistance;

	private float desiredDistance;

	private float currentFOV;

	private float desiredFOV;

	private float zoomDelta;

	private bool isInitialized;

	public float DesiredDistance
	{
		get
		{
			return desiredDistance;
		}
		set
		{
			desiredDistance = value;
		}
	}

	public float DesiredFOV
	{
		get
		{
			return desiredFOV;
		}
		set
		{
			desiredFOV = value;
		}
	}

	public Camera camera
	{
		get
		{
			return _camera;
		}
	}

	public ModelViewerCamera()
	{
		maxFOV = 80f;
		minFOV = 30f;
		zoomRate = 10;
		zoomDampening = 10f;
		maxDistance = 5f;
		minDistance = 1.5f;
		defaultDistance = 3f;
		defaultFOV = 60f;
		zoomEnabled = true;
	}

	private void Awake()
	{
		if (scaleGesture == null)
		{
			scaleGesture = GetComponent<ScaleGesture>();
		}
		if (_camera == null)
		{
			_camera = GetComponent<Camera>();
		}
	}

	private void Start()
	{
		Init();
	}

	private void OnEnable()
	{
		Init();
	}

	public void Init()
	{
		if (!isInitialized)
		{
			if (_camera == null)
			{
				_camera = GetComponent<Camera>();
			}
			if (target == null)
			{
				target = UnityEngine.Object.FindObjectOfType<ModelViewer>().transform;
			}
			currentDistance = defaultDistance;
			desiredDistance = defaultDistance;
			currentFOV = defaultFOV;
			desiredFOV = defaultFOV;
			target.position = base.transform.position + base.transform.forward * currentDistance;
			_camera.fieldOfView = currentFOV;
			scaleGesture.ScaleStarted += HandleScaleStarted;
			scaleGesture.Scaled += HandleScaled;
			scaleGesture.ScaleCompleted += HandleScaleCompleted;
			isInitialized = true;
		}
	}

	public void Reset()
	{
		targetOffset = Vector3.zero;
		desiredFOV = defaultFOV;
		desiredDistance = defaultDistance;
	}

	private void HandleScaleStarted(object sender, EventArgs e)
	{
		zoomDelta = 0f;
	}

	private void HandleScaled(object sender, EventArgs e)
	{
		if (zoomEnabled)
		{
			TouchScript.ITouch touch = scaleGesture.ActiveTouches[0];
			TouchScript.ITouch touch2 = scaleGesture.ActiveTouches[1];
			float num = Vector2.Distance(touch.Position, touch2.Position);
			float num2 = Vector2.Distance(touch.PreviousPosition, touch2.PreviousPosition);
			zoomDelta = (num - num2) / Screen.dpi;
		}
	}

	private void HandleScaleCompleted(object sender, EventArgs e)
	{
		zoomDelta = 0f;
	}

	private void OnGUI()
	{
		if (showDebugGUI)
		{
			GUI.Label(new Rect(5f, 0f, 100f, 20f), "Distance: " + (float)(int)(currentDistance * 100f) / 100f);
			GUI.Label(new Rect(5f, 20f, 100f, 20f), "FOV: " + (float)(int)(currentFOV * 100f) / 100f);
		}
	}

	private void LateUpdate()
	{
		desiredDistance -= zoomDelta * Time.deltaTime * (float)zoomRate * Mathf.Abs(desiredDistance);
		desiredFOV -= zoomDelta * Time.deltaTime * (float)zoomRate * Mathf.Abs(desiredFOV);
		desiredFOV = Mathf.Clamp(desiredFOV, minFOV, maxFOV);
		currentFOV = Mathf.Lerp(_camera.fieldOfView, desiredFOV, Time.deltaTime * zoomDampening);
		desiredDistance = Mathf.Clamp(desiredDistance, minDistance, maxDistance);
		currentDistance = Mathf.Lerp(currentDistance, desiredDistance, Time.deltaTime * zoomDampening);
		base.transform.position = target.position - (base.transform.rotation * Vector3.forward * currentDistance + targetOffset);
		_camera.fieldOfView = currentFOV;
		zoomDelta = 0f;
	}
}
