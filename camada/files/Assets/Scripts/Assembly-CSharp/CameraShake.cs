using UnityEngine;

[RequireComponent(typeof(UnityEngine.Camera))]
public class CameraShake : MonoBehaviour
{
	public float shakeDelay = 0.02f;

	public float shakeDecay = 0.823f;

	[HideInInspector]
	[SerializeField]
	private Camera thisCamera;

	private float shakeCounter;

	private Vector3 positionIntensity = Vector3.zero;

	private float rotationIntensity;

	private Vector3 shakeOffset = Vector3.zero;

	private static CameraShake _instance;

	public bool isShaking { get; set; }

	public bool UseUnscaledTime { get; set; }

	public static CameraShake instance
	{
		get
		{
			return _instance;
		}
	}

	private void Awake()
	{
		_instance = this;
		if (thisCamera == null)
		{
			thisCamera = GetComponent<Camera>();
		}
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	private void Reset()
	{
		thisCamera = GetComponent<Camera>();
	}

	private void LateUpdate()
	{
		if (positionIntensity.Equals(Vector3.zero) && rotationIntensity.Equals(0f))
		{
			return;
		}
		shakeCounter -= UseUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
		if (shakeCounter > 0f)
		{
			return;
		}
		isShaking = true;
		Transform transform = thisCamera.transform;
		float num = Random.Range(positionIntensity.x * 0.5f, positionIntensity.x);
		float num2 = (Random.value <= 0.5f) ? (-1f) : 1f;
		float num3 = Random.Range(positionIntensity.y * 0.5f, positionIntensity.y);
		float num4 = (Random.value <= 0.5f) ? (-1f) : 1f;
		float num5 = Random.Range(positionIntensity.z * 0.5f, positionIntensity.z);
		float num6 = (Random.value <= 0.5f) ? (-1f) : 1f;
		transform.localPosition = new Vector3(shakeOffset.x + num * num2, shakeOffset.y + num3 * num4, shakeOffset.z + num5 * num6);
		positionIntensity *= shakeDecay;
		rotationIntensity *= shakeDecay;
		shakeOffset *= shakeDecay;
		if (positionIntensity.magnitude >= 0.001f || rotationIntensity > 0f)
		{
			shakeCounter += shakeDelay;
			return;
		}
		shakeCounter = shakeDelay;
		positionIntensity = Vector3.zero;
		isShaking = false;
		thisCamera.transform.localPosition = Vector3.zero;
	}

	public void SetPositionIntensity(Vector3 newIntensity)
	{
		float num = Mathf.Abs(newIntensity.x);
		float num2 = Mathf.Abs(newIntensity.y);
		float num3 = Mathf.Abs(newIntensity.z);
		isShaking = true;
		if (positionIntensity.x < num)
		{
			positionIntensity.x = num;
		}
		if (positionIntensity.y < num2)
		{
			positionIntensity.y = num2;
		}
		if (positionIntensity.z < num3)
		{
			positionIntensity.z = num3;
		}
		shakeDecay = 0.823f;
		shakeOffset = Vector3.zero;
		Debug.unityLogger.Log(LogType.Log, (object)"Position Intensity Set");
	}

	public void SetPositionIntensity(float x, float y, float z)
	{
		SetPositionIntensity(new Vector3(x, y, z));
	}

	public void SetPositionIntensity(Vector3 newIntensity, float decay, Vector3 offset)
	{
		float num = Mathf.Abs(newIntensity.x);
		float num2 = Mathf.Abs(newIntensity.y);
		float num3 = Mathf.Abs(newIntensity.z);
		isShaking = true;
		if (positionIntensity.x < num)
		{
			positionIntensity.x = num;
		}
		if (positionIntensity.y < num2)
		{
			positionIntensity.y = num2;
		}
		if (positionIntensity.z < num3)
		{
			positionIntensity.z = num3;
		}
		shakeDecay = decay;
		shakeOffset = offset;
	}

	public void SetPositionIntensity(float x, float y, float z, float decay, Vector3 offset)
	{
		SetPositionIntensity(new Vector3(x, y, z), decay, offset);
	}

	public void SetRotationIntensity(float newIntensity)
	{
		isShaking = true;
		if (rotationIntensity < newIntensity)
		{
			rotationIntensity = newIntensity;
		}
	}
}
