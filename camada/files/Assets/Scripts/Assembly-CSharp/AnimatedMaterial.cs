using System.Collections;
using System.Diagnostics;
using UnityEngine;

// Port-only: bodies translated from decompiled-clean/AnimatedMaterial.c (the export left them empty: scrolling city textures stood still).
[ExecuteInEditMode]
public class AnimatedMaterial : MonoBehaviour
{
	public float offsetX;

	public float offsetY;

	private MeshRenderer renderer;

	private static int totalIndex;

	private Vector2 renderRange;

	private int checkIndex;

	private bool disabled;

	private bool forceUpdate;

	private float lastCheck;

	private float distanceFactor;

	public bool ignoreRenderCheck;

	private CityController _cityController;

	private Camera _mainCamera;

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

	public AnimatedMaterial()
	{
		renderRange = new Vector2(-0.5f, 1.5f);
		distanceFactor = 1f;
	}

	private void Awake()
	{
		renderer = GetComponent<MeshRenderer>();
	}

	private void OnEnable()
	{
		if (cityController != null)
		{
			cityController.pinchZoomer.ZoomedIn += HandleZoomedIn;
		}
	}

	private void OnDisable()
	{
		if (cityController != null)
		{
			cityController.pinchZoomer.ZoomedIn -= HandleZoomedIn;
		}
	}

	private void Start()
	{
		checkIndex = totalIndex++;
		if (totalIndex > 18)
		{
			totalIndex = 2;
		}
	}

	private void HandleZoomedIn()
	{
		StopCoroutine("ForceUpdate");
		StartCoroutine("ForceUpdate");
	}

	private IEnumerator ForceUpdate()
	{
		forceUpdate = true;
		yield return new WaitForSeconds(1f);
		forceUpdate = false;
	}

	// Only scrolls the texture while on screen (checked every checkIndex frames, 3x less often when far away).
	private void LateUpdate()
	{
		if (cityController != null && !ignoreRenderCheck)
		{
			if (Time.time - lastCheck > distanceFactor * (float)checkIndex * 0.016f)
			{
				lastCheck = Time.time;
				Vector3 vp = mainCamera.WorldToViewportPoint(base.transform.position);
				distanceFactor = 1f;
				if (vp.x < renderRange.x * 6f || renderRange.y * 6f < vp.x)
				{
					distanceFactor = 3f;
				}
				if (vp.y < renderRange.x * 6f || renderRange.y * 6f < vp.y)
				{
					distanceFactor = 3f;
				}
				disabled = !(renderRange.x <= vp.x && vp.y <= renderRange.y && renderRange.x <= vp.y && vp.x <= renderRange.y);
			}
			if (disabled && !forceUpdate)
			{
				return;
			}
		}
		UpdateMaterial();
	}

	private void UpdateMaterial()
	{
		if (renderer != null)
		{
			renderer.material.SetTextureOffset("_MainTex", new Vector2(offsetX, offsetY));
		}
	}
}
