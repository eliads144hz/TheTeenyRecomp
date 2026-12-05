using UnityEngine;

public class InputHelper : MonoBehaviour
{
	private Vector3 _worldPoint;

	private bool _worldPointCalculated;

	private Plane _plane;

	private Camera _mainCamera;

	private static InputHelper _instance;

	public Vector3 worldPoint
	{
		get
		{
			if (!_worldPointCalculated)
			{
				Update();
			}
			return _worldPoint;
		}
	}

	public Camera mainCamera
	{
		get
		{
			return _mainCamera;
		}
	}

	public static InputHelper instance
	{
		get
		{
			return _instance;
		}
	}

	private void Awake()
	{
		_instance = this;
		_plane = new Plane(Vector3.up, Vector3.zero);
	}

	private void OnDestroy()
	{
		if (_instance == this)
		{
			_instance = null;
		}
	}

	private void Start()
	{
		_mainCamera = Camera.main;
		if (_mainCamera == null)
		{
			_mainCamera = Camera.allCameras[0];
		}
	}

	private void FixedUpdate()
	{
		_worldPointCalculated = false;
	}

	private void Update()
	{
		if (PortPointer.MouseHeld() && !_worldPointCalculated)
		{
			Ray ray = _mainCamera.ScreenPointToRay(PortPointer.MousePos());
			float enter;
			_plane.Raycast(ray, out enter);
			_worldPoint = ray.GetPoint(enter);
			_worldPointCalculated = true;
		}
	}

	public static bool GetButtonDown(int button)
	{
		if (Input.touchCount < button + 1)
		{
			PortPointer.Sample();
			return button == 0 && PortPointer.Down; // Port-only: mouse or test input on PC
		}
		return Input.touches[button].phase == TouchPhase.Began;
	}

	public static bool GetButton(int button)
	{
		if (Input.touchCount < button + 1)
		{
			PortPointer.Sample();
			return button == 0 && PortPointer.Held; // Port-only: mouse or test input on PC
		}
		return Input.touches[button].phase == TouchPhase.Moved || Input.touches[button].phase == TouchPhase.Stationary;
	}

	public static bool GetButtonUp(int button)
	{
		if (Input.touchCount < button + 1)
		{
			PortPointer.Sample();
			return button == 0 && PortPointer.Up; // Port-only: mouse or test input on PC
		}
		return Input.touches[button].phase == TouchPhase.Canceled || Input.touches[button].phase == TouchPhase.Ended;
	}

	public static Vector3 GetPosition(int button)
	{
		if (Input.touchCount < button + 1)
		{
			PortPointer.Sample();
			return button == 0 ? (Vector3)PortPointer.Pos : Vector3.zero; // Port-only: mouse or test input on PC
		}
		return new Vector3(Input.touches[button].position.x, Input.touches[button].position.y);
	}

	public Vector3 ScreenToWorldPoint(Vector3 point)
	{
		Ray ray = _mainCamera.ScreenPointToRay(point);
		float enter;
		_plane.Raycast(ray, out enter);
		return ray.GetPoint(enter);
	}

	public Vector3 ScreenToWorldPoint(Vector2 point)
	{
		return ScreenToWorldPoint((Vector3)point);
	}
}
