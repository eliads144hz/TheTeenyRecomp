using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class Landmark : MonoBehaviour
{
	public string spriteName = string.Empty;

	public bool disableIconCollider;

	public Vector3 landmarkOffset = Vector3.zero;

	public List<ZoomType> supportedViewTypes = new List<ZoomType>();

	public LandmarkSettings zoomedInSettings = new LandmarkSettings();

	public LandmarkSettings zoomedOutSettings = new LandmarkSettings();

	private CameraPinchZoomer _pinchZoomer;

	private bool _didApplicationQuit;

	private bool isSetup;

	public LandmarkIcon icon { get; private set; }

	public bool IsIconSetup
	{
		get
		{
			return isSetup;
		}
	}

	private void OnEnable()
	{
		StartCoroutine("DelayStart");
	}

	private void OnDisable()
	{
		if (CityController.instance != null)
		{
			CityController.instance.OnExitCityScene -= HandleOnCitySceneExit;
		}
	}

	private void Start()
	{
	}

	[DebuggerHidden]
	private IEnumerator DelayStart()
	{
		yield return new WaitForEndOfFrame();
		CityController.instance.OnExitCityScene += HandleOnCitySceneExit;
		CreateLandmarkIcon();
	}

	private void OnDestroy()
	{
		if (_pinchZoomer != null)
		{
			_pinchZoomer.ZoomedIn -= HandleZoomedIn;
			_pinchZoomer.ZoomedOut -= HandleZoomedOut;
		}
		if (isSetup)
		{
			_pinchZoomer = null;
			isSetup = false;
			if (icon != null)
			{
				if (CityController.instance != null)
				{
					CityController.instance.landmarkIcons.Remove(icon);
				}
				Object.Destroy(icon.transform.parent.gameObject);
			}
		}
	}

	private void HandleOnCitySceneExit()
	{
		if (icon != null)
		{
			if (CityController.instance != null)
			{
				CityController.instance.landmarkIcons.Remove(icon);
			}
			Object.Destroy(icon.transform.parent.gameObject);
		}
	}

	public void ResetLandmarkIcon()
	{
		isSetup = false;
		if (icon != null)
		{
			if (CityController.instance != null)
			{
				CityController.instance.landmarkIcons.Remove(icon);
			}
			Object.Destroy(icon.transform.parent.gameObject);
		}
		CreateLandmarkIcon();
	}

	// Port-only: robinhead has no _tail sprite; the original kept the current tail and logged an error each time
	private void SetTail(string name)
	{
		int id = icon.tailSprite.Collection.GetSpriteIdByName(name, -1);
		if (id >= 0)
		{
			icon.tailSprite.SetSprite(id);
		}
	}

	public void CreateLandmarkIcon()
	{
		if (isSetup)
		{
			return;
		}
		isSetup = true;
		_pinchZoomer = CityController.instance.pinchZoomer;
		_pinchZoomer.ZoomedIn += HandleZoomedIn;
		_pinchZoomer.ZoomedOut += HandleZoomedOut;
		GameObject objectFromResource = ObjectPool.GetObjectFromResource("Prefabs/GUI/LandmarkIcon", Vector3.zero, true);
		icon = objectFromResource.GetComponentInChildren<LandmarkIcon>();
		icon.landmark = base.transform;
		objectFromResource.transform.parent = GUICamera.instance.GetAnchor(tk2dBaseSprite.Anchor.MiddleCenter);
		icon.sprite.SetSprite(spriteName);
		SetTail(spriteName + "_tail");
		icon.landmarkOffset = landmarkOffset;
		if (!CityController.instance.landmarkIcons.Contains(icon))
		{
			CityController.instance.landmarkIcons.Add(icon);
		}
		if (disableIconCollider)
		{
			icon.boxCollider.enabled = false;
		}
		UpdateZoomSettings();
	}

	public void UpdateSpriteIcon(string spriteIconName)
	{
		if (icon != null)
		{
			icon.sprite.SetSprite(spriteIconName);
			SetTail(spriteIconName + "_tail");
		}
	}

	public void ResetSpriteIcon()
	{
		if (icon != null)
		{
			icon.sprite.SetSprite(spriteName);
			SetTail(spriteName + "_tail");
		}
	}

	public void UpdateZoomSettings()
	{
		if (_pinchZoomer != null && _pinchZoomer.isZoomedOut)
		{
			HandleZoomedOut();
		}
		else
		{
			HandleZoomedIn();
		}
	}

	private void OnApplicationQuit()
	{
		_didApplicationQuit = true;
	}

	private void HandleZoomedIn()
	{
		if (icon == null)
		{
			return;
		}
		if (CityController.instance.zoomType != ZoomType.Normal && !supportedViewTypes.Contains(CityController.instance.zoomType) && CityController.instance.zoomType != ZoomType.Tunnel)
		{
			icon.visible = false;
			return;
		}
		icon.visible = zoomedInSettings.visible;
		icon.snapToEdge = zoomedInSettings.snapToEdge;
		icon.showTail = zoomedInSettings.showTail;
		icon.hideWhenInView = zoomedInSettings.hideWhenInView;
		icon.hideAtMinScale = zoomedInSettings.hideAtMinScale;
		icon.scaleFactor = zoomedInSettings.scaleFactor;
		icon.minScale = zoomedInSettings.minScale;
		icon.maxScale = zoomedInSettings.maxScale;
		if (icon.isSelectedLandmarkWayPoint)
		{
			icon.minScale = zoomedInSettings.minScale * 2f;
			icon.hideAtMinScale = false;
		}
		icon.boxCollider.enabled = false;
		if (icon.IsManualWayPoint)
		{
			icon.waypointArrow.scale = new Vector3(1f, 1f, 1f);
		}
		if (icon.animator.IsNamed("Landmarkicon_intro_waypoint", "Landmarkicon_select_loop", "Landmarkicon_select"))
		{
			icon.animator.Play("Landmarkicon_select_outro");
		}
		if (icon.isSelectedLandmarkWayPoint)
		{
			icon.animator.enabled = true;
			icon.animator.Play("Landmarkicon_selected_loop");
		}
	}

	private void HandleZoomedOut()
	{
		if (icon == null || icon.sprite.CurrentSprite.name.Equals("gui_citynotifiers_newsflash"))
		{
			return;
		}
		if (CityController.instance.zoomType != ZoomType.Normal && !supportedViewTypes.Contains(CityController.instance.zoomType) && CityController.instance.zoomType != ZoomType.Tunnel)
		{
			icon.visible = false;
			return;
		}
		icon.visible = zoomedOutSettings.visible;
		icon.snapToEdge = zoomedOutSettings.snapToEdge;
		icon.showTail = zoomedOutSettings.showTail;
		icon.hideWhenInView = zoomedOutSettings.hideWhenInView;
		icon.hideAtMinScale = zoomedOutSettings.hideAtMinScale;
		icon.scaleFactor = zoomedOutSettings.scaleFactor;
		icon.minScale = zoomedOutSettings.minScale;
		icon.maxScale = zoomedOutSettings.maxScale;
		if (icon.IsManualWayPoint)
		{
			if (!disableIconCollider)
			{
				icon.boxCollider.enabled = true;
			}
			icon.waypointArrow.scale = new Vector3(0.7f, 0.7f, 1f);
			icon.tailSprite.gameObject.transform.localEulerAngles = Vector3.zero;
		}
		else if (!disableIconCollider)
		{
			icon.boxCollider.enabled = true;
		}
		if (icon.isSelectedLandmarkWayPoint)
		{
			icon.animator.Play("Landmarkicon_select");
		}
	}
}
