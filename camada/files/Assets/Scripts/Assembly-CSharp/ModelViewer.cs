using System;
using TouchScript.Gestures;
using TouchScript.Gestures.Simple;
using UnityEngine;

public class ModelViewer : MonoBehaviour
{
	public float xSpeed;

	public float ySpeed;

	public float rotationDampening;

	public bool autoRotate;

	public float autoRotateSpeedX;

	public float autoRotateSpeedY;

	public bool useHitArea;

	public tk2dUIItem hitArea;

	public Vector3[] snappingRotations;

	public ModelViewerCamera viewerCamera;

	public TapGesture tapGesture;

	public SimpleRotateGesture rotateGesture;

	public bool rotateGestureEnabled;

	public bool doubleTapToReset;

	private Quaternion initialRotation;

	private bool isDown;

	private Vector2 prevScreenPosition;

	private Vector2 curScreenPosition;

	private Quaternion desiredRotation;

	private Quaternion rotateBy;

	private bool resetRotation;

	private Quaternion curRotate;

	private Quaternion prevRotate;

	private float rotateDelta;

	public ModelViewer()
	{
		xSpeed = 200f;
		ySpeed = 200f;
		rotateGestureEnabled = true;
		doubleTapToReset = true;
		rotationDampening = 5f;
		autoRotateSpeedX = 10f;
		rotateBy = Quaternion.identity;
	}

	private void Awake()
	{
		if (snappingRotations == null)
		{
			snappingRotations = new Vector3[0];
		}
		if (viewerCamera == null)
		{
			viewerCamera = UnityEngine.Object.FindObjectOfType<ModelViewerCamera>();
		}
		initialRotation = base.transform.rotation;
		if (hitArea != null)
		{
			hitArea.OnDown += HandleOnDown;
		}
		tapGesture.Tapped += HandleTapped;
		rotateGesture.RotateStarted += HandleRotateStarted;
		rotateGesture.Rotated += HandleRotated;
		rotateGesture.RotateCompleted += HandleRotateCompleted;
	}

	private void HandleOnDown()
	{
		if (useHitArea)
		{
			resetRotation = false;
			isDown = true;
			curScreenPosition = Input.mousePosition;
			prevScreenPosition = curScreenPosition;
		}
	}

	private void HandleTapped(object sender, EventArgs e)
	{
		if (doubleTapToReset)
		{
			desiredRotation = initialRotation;
			rotateBy = Quaternion.identity;
			resetRotation = true;
			viewerCamera.Reset();
		}
	}

	private void HandleRotateStarted(object sender, EventArgs e)
	{
		if (rotateGestureEnabled)
		{
			rotateDelta = 0f;
		}
	}

	private void HandleRotated(object sender, EventArgs e)
	{
		if (rotateGestureEnabled)
		{
			TouchScript.ITouch touch = rotateGesture.ActiveTouches[0];
			TouchScript.ITouch touch2 = rotateGesture.ActiveTouches[1];
			float num = (touch.PreviousPosition.y - touch2.PreviousPosition.y) / (touch.PreviousPosition.x - touch2.PreviousPosition.x);
			float num2 = (touch.Position.y - touch2.Position.y) / (touch.Position.x - touch2.Position.x);
			float f = Mathf.Atan((num - num2) / (num * num2 + 1f));
			rotateDelta = (float.IsNaN(f) ? 0f : (f * 57.29578f));
		}
	}

	private void HandleRotateCompleted(object sender, EventArgs e)
	{
		if (rotateGestureEnabled)
		{
			rotateDelta = 0f;
		}
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.R))
		{
			desiredRotation = initialRotation;
			rotateBy = Quaternion.identity;
			resetRotation = true;
			viewerCamera.Reset();
		}
		if ((Application.isEditor && Input.GetKey(KeyCode.LeftAlt)) || (Input.touchSupported && Input.touchCount > 1))
		{
			Vector3 axis = base.transform.InverseTransformDirection(viewerCamera.transform.TransformDirection(Vector3.forward));
			rotateBy = Quaternion.AngleAxis(0f - rotateDelta, axis);
			base.transform.rotation = base.transform.rotation * rotateBy;
			rotateDelta = 0f;
			rotateBy = Quaternion.identity;
			isDown = false;
			return;
		}
		if ((!Input.touchSupported || Input.touchCount == 1) && !useHitArea && Input.GetMouseButtonDown(0))
		{
			isDown = true;
			resetRotation = false;
			curScreenPosition = Input.mousePosition;
			prevScreenPosition = curScreenPosition;
		}
		if (isDown && Input.GetMouseButton(0) && (!Input.touchSupported || Input.touchCount == 1))
		{
			curScreenPosition = Input.mousePosition;
			Vector2 vector = prevScreenPosition - curScreenPosition;
			float dpi = Screen.dpi;
			float dpi2 = Screen.dpi;
			Vector3 axis2 = base.transform.InverseTransformDirection(viewerCamera.transform.TransformDirection(Vector3.up));
			Vector3 axis3 = base.transform.InverseTransformDirection(viewerCamera.transform.TransformDirection(Vector3.right));
			rotateBy = Quaternion.AngleAxis(vector.x / dpi * xSpeed, axis2) * Quaternion.AngleAxis(0f - vector.y / dpi2 * ySpeed, axis3);
			prevScreenPosition = curScreenPosition;
		}
		if (Input.GetMouseButtonUp(0))
		{
			isDown = false;
			if (snappingRotations.Length > 0)
			{
				resetRotation = true;
				rotateBy = Quaternion.identity;
				desiredRotation = Quaternion.Euler(snappingRotations[0]);
				float num = Quaternion.Angle(base.transform.rotation, Quaternion.Euler(snappingRotations[0]));
				for (int i = 1; i < snappingRotations.Length; i++)
				{
					float num2 = Quaternion.Angle(base.transform.rotation, Quaternion.Euler(snappingRotations[i]));
					if (num2 < num)
					{
						desiredRotation = Quaternion.Euler(snappingRotations[i]);
						num = num2;
					}
				}
			}
		}
		if (!resetRotation)
		{
			if (rotateBy != Quaternion.identity)
			{
				base.transform.rotation = base.transform.rotation * rotateBy;
				rotateBy = Quaternion.Lerp(rotateBy, Quaternion.identity, Time.deltaTime * rotationDampening);
			}
			else if (autoRotate && !isDown)
			{
				Vector3 eulerAngles = base.transform.localRotation.eulerAngles;
				base.transform.localRotation = Quaternion.Euler(eulerAngles.x + autoRotateSpeedX * Time.deltaTime, eulerAngles.y + autoRotateSpeedY * Time.deltaTime, eulerAngles.z);
			}
		}
		else
		{
			base.transform.rotation = Quaternion.Lerp(base.transform.rotation, desiredRotation, Time.deltaTime * rotationDampening);
			if (base.transform.rotation == desiredRotation)
			{
				base.transform.rotation = desiredRotation;
				resetRotation = false;
			}
		}
	}

	public void ResetRotation()
	{
		base.transform.rotation = initialRotation;
		rotateBy = Quaternion.identity;
	}
}
