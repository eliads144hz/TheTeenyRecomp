using DG.Tweening;
using UnityEngine;

public class SplitCameras : MonoBehaviour
{
	public Camera mainCamera;

	public Camera secondaryCamera;

	public BattleCamera player1Camera;

	public BattleCamera player2Camera;

	public Transform mainCameraMaskHolder;

	public Transform secondaryCameraMaskHolder;

	public Transform dividerHolder;

	public GameObject mainCameraMask;

	public GameObject secondaryCameraMask;

	public MeshRenderer dividerMesh;

	public float dividerFadeTime = 0.15f;

	public float splitDistanceThreshold = 1f;

	public float splitAngleThreshold = 1f;

	private bool mainIsMain = true;

	[SerializeField]
	[HideInInspector]
	private float _angle;

	[SerializeField]
	[HideInInspector]
	private Vector3 _offset;

	[SerializeField]
	[HideInInspector]
	private float _splitScale = 1f;

	public bool isSplit { get; private set; }

	public bool isLocked { get; set; }

	public Camera activeMainCamera
	{
		get
		{
			return mainIsMain ? mainCamera : secondaryCamera;
		}
	}

	public float angle
	{
		get
		{
			return _angle;
		}
		set
		{
			if (_angle != value)
			{
				_angle = value;
				UpdateRotation();
			}
		}
	}

	public Vector3 offset
	{
		get
		{
			return _offset;
		}
		set
		{
			if (!(value == _offset))
			{
				_offset = value;
				UpdatePosition();
			}
		}
	}

	public float splitScale
	{
		get
		{
			return _splitScale;
		}
		set
		{
			if (_splitScale != value)
			{
				_splitScale = value;
				UpdateScale();
			}
		}
	}

	private void Awake()
	{
		if (splitDistanceThreshold < 0f)
		{
			splitDistanceThreshold = 0f;
		}
		UpdateRotation();
	}

	private void Update()
	{
		if (isLocked)
		{
			return;
		}
		if (isSplit)
		{
			if (mainCamera.transform.position == secondaryCamera.transform.position && mainCamera.transform.localRotation == secondaryCamera.transform.localRotation)
			{
				player2Camera.EnableCameras(false);
				mainCameraMask.SetActive(false);
				dividerMesh.material.DOFade(0f, dividerFadeTime);
				isSplit = false;
				return;
			}
			if (isSplit)
			{
				return;
			}
		}
		if (mainCamera.transform.position != secondaryCamera.transform.position || mainCamera.transform.localRotation != secondaryCamera.transform.localRotation)
		{
			mainCameraMask.SetActive(true);
			player2Camera.EnableCameras(true);
			dividerMesh.material.DOFade(1f, dividerFadeTime);
			isSplit = true;
		}
	}

	public void SetMainCamera(Camera camera)
	{
		if ((camera == mainCamera && mainIsMain) || (camera == secondaryCamera && !mainIsMain))
		{
			return;
		}
		if (camera != mainCamera && camera != secondaryCamera)
		{
			return;
		}
		mainIsMain = !mainIsMain;
	}

	public void InstantMerge(bool doLock)
	{
		if (!isSplit)
		{
			return;
		}
		if (mainIsMain)
		{
			player2Camera.EnableCameras(false);
			mainCameraMask.SetActive(false);
		}
		else
		{
			player1Camera.EnableCameras(false);
			secondaryCameraMask.SetActive(false);
		}
		dividerMesh.material.DOFade(0f, dividerFadeTime);
		isSplit = false;
		if (doLock)
		{
			isLocked = true;
		}
	}

	public void InstantSplit()
	{
		if (isSplit)
		{
			return;
		}
		if (mainIsMain)
		{
			mainCameraMask.SetActive(true);
			player2Camera.EnableCameras(true);
		}
		else
		{
			secondaryCameraMask.SetActive(true);
			player1Camera.EnableCameras(true);
		}
		dividerMesh.material.DOFade(1f, dividerFadeTime);
		isSplit = true;
	}

	private void UpdateRotation()
	{
		Vector3 eulerAngles = mainCameraMaskHolder.localRotation.eulerAngles;
		mainCameraMaskHolder.localRotation = Quaternion.Euler(eulerAngles.x, eulerAngles.y, _angle);
		eulerAngles = secondaryCameraMaskHolder.localRotation.eulerAngles;
		secondaryCameraMaskHolder.localRotation = Quaternion.Euler(eulerAngles.x, eulerAngles.y, _angle + -180f);
		eulerAngles = dividerHolder.localRotation.eulerAngles;
		dividerHolder.localRotation = Quaternion.Euler(eulerAngles.x, eulerAngles.y, _angle);
	}

	private void UpdatePosition()
	{
		mainCameraMaskHolder.localPosition = new Vector3(_offset.x, _offset.y, mainCameraMaskHolder.localPosition.z);
		secondaryCameraMaskHolder.localPosition = new Vector3(_offset.x, _offset.y, secondaryCameraMaskHolder.localPosition.z);
		dividerHolder.localPosition = new Vector3(_offset.x, _offset.y, dividerHolder.localPosition.z);
	}

	private void UpdateScale()
	{
		Vector3 localScale = mainCameraMaskHolder.localScale;
		localScale.x = _splitScale;
		localScale.y = _splitScale;
		mainCameraMaskHolder.localScale = localScale;
		secondaryCameraMaskHolder.localScale = localScale;
		dividerHolder.localScale = localScale;
	}
}
