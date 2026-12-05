using System.Collections;
using System.Diagnostics;
using UnityEngine;

[DisallowMultipleComponent]
public class TransformLink : MonoBehaviour
{
	public Transform linkTo;

	public bool linkPosition;

	public bool linkRotation;

	public bool linkRotationX = true;

	public bool linkRotationY = true;

	public bool linkRotationZ = true;

	public bool linkScale;

	private bool _ignoreDisable;

	private Transform _thisTransform;

	private static int totalIndex;

	private Vector2 renderRange = new Vector2(-0.2f, 1.2f);

	private int checkIndex;

	private bool disabled;

	private bool forceUpdate;

	private float lastCheck;

	private float distanceFactor = 1f;

	private CityController _cityController;

	private Camera _mainCamera;

	public bool ignoreDisable
	{
		get
		{
			return _ignoreDisable;
		}
		set
		{
			_ignoreDisable = value;
		}
	}

	private CityController cityController
	{
		get
		{
			if (_cityController == null && CityController.instance != null)
			{
				_cityController = CityController.instance;
			}
			return _cityController;
		}
	}

	private Camera mainCamera
	{
		get
		{
			if (_mainCamera == null && cityController != null)
			{
				_mainCamera = cityController.pinchZoomer.thisCamera;
			}
			return _mainCamera;
		}
	}

	private void Awake()
	{
		_thisTransform = base.transform;
	}

	private void OnDestroy()
	{
		if (cityController != null)
		{
			cityController.pinchZoomer.ZoomedIn -= HandleZoomedIn;
		}
	}

	[DebuggerHidden]
	private IEnumerator Start()
	{
		yield return new WaitForEndOfFrame();
		checkIndex = totalIndex++;
		if (totalIndex > 18)
		{
			totalIndex = 2;
		}
		if (cityController != null)
		{
			cityController.pinchZoomer.ZoomedIn += HandleZoomedIn;
		}
	}

	private void HandleZoomedIn()
	{
		StopCoroutine("ForceLinkUpdate");
		if (base.gameObject.activeInHierarchy)
		{
			StartCoroutine("ForceLinkUpdate");
		}
	}

	[DebuggerHidden]
	private IEnumerator ForceLinkUpdate()
	{
		forceUpdate = true;
		yield return new WaitForSeconds(3f);
		forceUpdate = false;
	}

	private void LateUpdate()
	{
		if (linkTo == null)
		{
			return;
		}
		if (cityController != null)
		{
			if (Time.time - lastCheck > distanceFactor * (float)checkIndex * 0.016f)
			{
				lastCheck = Time.time;
				Vector3 vector = mainCamera.WorldToViewportPoint(base.transform.position);
				distanceFactor = 1f;
				if (vector.x < renderRange.x * 6f || vector.x > renderRange.y * 6f)
				{
					distanceFactor = 4f;
				}
				if (vector.y < renderRange.x * 6f || vector.y > renderRange.y * 6f)
				{
					distanceFactor = 4f;
				}
				disabled = vector.x < renderRange.x || vector.y > renderRange.y || vector.y < renderRange.x || vector.x > renderRange.y;
			}
			if (linkRotation && (!disabled || forceUpdate || _ignoreDisable))
			{
				LinkRotation();
			}
		}
		else if (linkRotation)
		{
			LinkRotation();
		}
	}

	public void LinkRotation()
	{
		if (_thisTransform == null)
		{
			_thisTransform = base.transform;
		}
		Vector3 eulerAngles = _thisTransform.localRotation.eulerAngles;
		if (linkRotationX)
		{
			eulerAngles.x = linkTo.localRotation.eulerAngles.x;
		}
		if (linkRotationY)
		{
			eulerAngles.y = linkTo.localRotation.eulerAngles.y;
		}
		if (linkRotationZ)
		{
			eulerAngles.z = linkTo.localRotation.eulerAngles.z;
		}
		_thisTransform.localRotation = Quaternion.Euler(eulerAngles);
	}
}
