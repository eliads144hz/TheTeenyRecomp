using System.Collections.Generic;
using UnityEngine;

public class TutorialManager : MonoBehaviour
{
	public tk2dCamera cameraFitHeight;

	public tk2dCamera cameraFitVisible;

	public SimpleFaderTk2d blackFade;

	private PauseManager pauseManager;

	private Dictionary<GameObject, int> highlightedObjects = new Dictionary<GameObject, int>();

	private Dictionary<GameObject, Vector3> objectPositions = new Dictionary<GameObject, Vector3>();

	private List<TutorialPopup> activePopups = new List<TutorialPopup>();

	private TutorialPopUp activeHeader;

	private TutorialHands activeTutorialHands;

	private TutorialHands activeArrow;

	private static TutorialManager _instance;

	public static TutorialManager instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = ObjectPool.GetObjectFromResource<TutorialManager>("Prefabs/GUI/Tutorial/TutorialManager", Vector3.zero, true);
			}
			return _instance;
		}
	}

	private void Awake()
	{
		if (_instance != null && _instance != this)
		{
			Object.Destroy(base.gameObject);
		}
		else
		{
			_instance = this;
		}
	}

	private void Start()
	{
		PortWiden.Cover(blackFade != null ? blackFade.transform : null); // Port-only: the tips' dim was phone-width in landscape
		pauseManager = PauseManager.instance;
		if (pauseManager != null)
		{
			pauseManager.Paused += HandlePaused;
		}
	}

	private void OnDestroy()
	{
		if (pauseManager != null)
		{
			pauseManager.Paused -= HandlePaused;
		}
		_instance = null;
	}

	public static void Highlight(GameObject go)
	{
		instance._Highlight(go);
	}

	private void _Highlight(GameObject go)
	{
		if (!highlightedObjects.ContainsKey(go))
		{
			highlightedObjects.Add(go, go.layer);
			objectPositions.Add(go, go.transform.position);
			tk2dCamera component = CameraUtility.GetCameraRenderingObject(go).GetComponent<tk2dCamera>();
			tk2dCamera target = (((component).CurrentResolutionOverride.autoScaleMode != tk2dCameraResolutionOverride.AutoScaleMode.FitHeight) ? cameraFitVisible : cameraFitHeight);
			go.SetLayerRecursively(LayerMask.NameToLayer((!(target == cameraFitHeight)) ? "Tutorial_FitVisible" : "Tutorial_FitHeight"));
			go.transform.position = target.ScreenCamera.ScreenToWorldPoint(component.ScreenCamera.WorldToScreenPoint(go.transform.position));
			if (highlightedObjects.Count == 1)
			{
				_ShowBlackFade(0.6f);
			}
		}
	}

	public static void UnHighlight(GameObject go)
	{
		instance._UnHighlight(go);
	}

	private void _UnHighlight(GameObject go)
	{
		if (highlightedObjects.ContainsKey(go))
		{
			go.SetLayerRecursively(highlightedObjects[go]);
			go.transform.position = objectPositions[go];
			highlightedObjects.Remove(go);
			objectPositions.Remove(go);
			if (highlightedObjects.Count == 0)
			{
				_RemoveBlackFade();
			}
		}
	}

	public static void ShowArrow(Transform target, TutorialArrowDirection direction = TutorialArrowDirection.Down, Vector3 offset = default(Vector3))
	{
		instance._ShowArrow(target, direction, offset);
	}

	private void _ShowArrow(Transform target, TutorialArrowDirection direction, Vector3 offset)
	{
		_RemoveArrow();
		activeArrow = ObjectPool.GetObjectFromResource<TutorialHands>("Prefabs/GUI/Tutorial/Tutorial_Hands_Battle", Vector3.zero, true);
		tk2dCamera component = CameraUtility.GetCameraRenderingObject(target.gameObject).GetComponent<tk2dCamera>();
		tk2dCamera tk2dCamera2 = (((component).CurrentResolutionOverride.autoScaleMode != tk2dCameraResolutionOverride.AutoScaleMode.FitHeight) ? cameraFitVisible : cameraFitHeight);
		activeArrow.gameObject.SetLayerRecursively(LayerMask.NameToLayer((!(tk2dCamera2 == cameraFitHeight)) ? "Tutorial_FitVisible" : "Tutorial_FitHeight"));
		Vector3 vector = tk2dCamera2.ScreenCamera.ScreenToWorldPoint(component.ScreenCamera.WorldToScreenPoint(target.position)) + offset;
		activeArrow.ShowArrow(new Vector3(vector.x, vector.y, tk2dCamera2.transform.position.z + 200f), direction);
	}

	public static void RemoveArrow()
	{
		instance._RemoveArrow();
	}

	private void _RemoveArrow()
	{
		if (activeArrow != null)
		{
			ObjectPool.PoolObject(activeArrow.gameObject, false);
			activeArrow = null;
		}
	}

	public static void ShowTap(Transform target, Vector3 offset = default(Vector3))
	{
		instance._ShowTap(target, offset);
	}

	private void _ShowTap(Transform target, Vector3 offset)
	{
		_RemoveTutorialHands();
		activeTutorialHands = ObjectPool.GetObjectFromResource<TutorialHands>("Prefabs/GUI/Tutorial/Tutorial_Hands_Battle", Vector3.zero, true);
		tk2dCamera component = CameraUtility.GetCameraRenderingObject(target.gameObject).GetComponent<tk2dCamera>();
		tk2dCamera tk2dCamera2 = (((component).CurrentResolutionOverride.autoScaleMode != tk2dCameraResolutionOverride.AutoScaleMode.FitHeight) ? cameraFitVisible : cameraFitHeight);
		activeTutorialHands.gameObject.SetLayerRecursively(LayerMask.NameToLayer((!(tk2dCamera2 == cameraFitHeight)) ? "Tutorial_FitVisible" : "Tutorial_FitHeight"));
		Vector3 vector = tk2dCamera2.ScreenCamera.ScreenToWorldPoint(component.ScreenCamera.WorldToScreenPoint(target.position)) + offset;
		activeTutorialHands.ShowTap(new Vector3(vector.x, vector.y, tk2dCamera2.transform.position.z + 200f));
	}

	public static void ShowDrag(Transform fromTarget, Transform toTarget)
	{
		instance._ShowDrag(fromTarget, toTarget);
	}

	private void _ShowDrag(Transform fromTarget, Transform toTarget)
	{
		_RemoveTutorialHands();
		activeTutorialHands = ObjectPool.GetObjectFromResource<TutorialHands>("Prefabs/GUI/Tutorial/Tutorial_Hands_Battle", Vector3.zero, true);
		Camera fromCamera = CameraUtility.GetCameraRenderingObject(fromTarget.gameObject);
		Camera toCamera = CameraUtility.GetCameraRenderingObject(toTarget.gameObject);
		tk2dCamera component = fromCamera.GetComponent<tk2dCamera>();
		tk2dCamera component2 = toCamera.GetComponent<tk2dCamera>();
		tk2dCamera tk2dCamera2 = cameraFitVisible;
		if (component != null || component2 != null)
		{
			tk2dCamera tk2dCamera3 = (!(component != null)) ? component2 : component;
			tk2dCamera2 = (((tk2dCamera3).CurrentResolutionOverride.autoScaleMode != tk2dCameraResolutionOverride.AutoScaleMode.FitHeight) ? cameraFitVisible : cameraFitHeight);
		}
		activeTutorialHands.gameObject.SetLayerRecursively(LayerMask.NameToLayer((!(tk2dCamera2 == cameraFitHeight)) ? "Tutorial_FitVisible" : "Tutorial_FitHeight"));
		Vector3 vector = tk2dCamera2.ScreenCamera.ScreenToWorldPoint(fromCamera.WorldToScreenPoint(fromTarget.position));
		Vector3 vector2 = tk2dCamera2.ScreenCamera.ScreenToWorldPoint(toCamera.WorldToScreenPoint(toTarget.position));
		activeTutorialHands.ShowDrag(new Vector3(vector.x, vector.y, tk2dCamera2.transform.position.z + 200f), new Vector3(vector2.x, vector2.y, tk2dCamera2.transform.position.z + 200f), 300f, 0.25f);
	}

	public static void RemoveTutorialHands()
	{
		instance._RemoveTutorialHands();
	}

	private void _RemoveTutorialHands()
	{
		if (activeTutorialHands != null)
		{
			ObjectPool.PoolObject(activeTutorialHands.gameObject, false);
			activeTutorialHands = null;
		}
	}

	public static void ShowPopup(string message, Transform target, TutorialPopup.TailPosition tailPosition = TutorialPopup.TailPosition.Bottom, Vector3 offset = default(Vector3))
	{
		instance._ShowPopup(message, target, tailPosition, offset);
	}

	private void _ShowPopup(string message, Transform target, TutorialPopup.TailPosition tailPosition = TutorialPopup.TailPosition.Bottom, Vector3 offset = default(Vector3))
	{
		TutorialPopup popup = ObjectPool.GetObjectFromResource<TutorialPopup>("Prefabs/GUI/Tutorial/Tutorial_PopUp_Battle", Vector3.zero, true);
		popup.messageText.text = message;
		popup.SetTailPosition(tailPosition);
		Camera targetCamera = CameraUtility.GetCameraRenderingObject(target.gameObject);
		tk2dCamera component = targetCamera.GetComponent<tk2dCamera>();
		tk2dCamera tk2dCamera2 = (!(component == null)) ? (((component).CurrentResolutionOverride.autoScaleMode != tk2dCameraResolutionOverride.AutoScaleMode.FitHeight) ? cameraFitVisible : cameraFitHeight) : cameraFitVisible;
		popup.gameObject.SetLayerRecursively(LayerMask.NameToLayer((!(tk2dCamera2 == cameraFitHeight)) ? "Tutorial_FitVisible" : "Tutorial_FitHeight"));
		popup.box.ResetCameras();
		Vector3 vector = tk2dCamera2.ScreenCamera.ScreenToWorldPoint(targetCamera.WorldToScreenPoint(target.position)) + offset;
		popup.transform.position = new Vector3(vector.x, vector.y, tk2dCamera2.transform.position.z + 200f);
		activePopups.Add(popup);
	}

	public static void RemoveAllPopups()
	{
		instance._RemoveAllPopups();
	}

	private void _RemoveAllPopups()
	{
		int num = activePopups.Count;
		while (--num >= 0)
		{
			ObjectPool.PoolObject(activePopups.Pop().gameObject, false);
		}
	}

	public static void ShowHeader(string message, float offset = 0f)
	{
		instance._ShowHeader(message, offset);
	}

	private void _ShowHeader(string message, float offset)
	{
		_RemoveHeader(); // Port-only: the tips call ShowHeader twice in a row; the first header stayed on screen after RemoveHeader
		TutorialPopUp header = ObjectPool.GetObjectFromResource<TutorialPopUp>("Prefabs/GUI/Tutorial/Tutorial_Header", Vector3.zero, true);
		header.text.text = message;
		header.gameObject.SetLayerRecursively(LayerMask.NameToLayer("Tutorial_FitVisible"));
		Vector3 vector = cameraFitVisible.transform.position + new Vector3(0f, offset, 0f);
		header.transform.position = new Vector3(vector.x, vector.y, 0f);
		activeHeader = header;
	}

	public static void RemoveHeader()
	{
		instance._RemoveHeader();
	}

	private void _RemoveHeader()
	{
		if (activeHeader != null)
		{
			ObjectPool.PoolObject(activeHeader.gameObject, false);
			activeHeader = null;
		}
	}

	public static void ShowBlackFade(float alpha)
	{
		instance._ShowBlackFade(alpha);
	}

	private void _ShowBlackFade(float alpha)
	{
		blackFade.FadeTo(alpha, 0.2f);
	}

	public static void RemoveBlackFade()
	{
		instance._RemoveBlackFade();
	}

	private void _RemoveBlackFade()
	{
		blackFade.FadeTo(0f, 0.2f);
	}

	private void HandlePaused(bool pauseStatus)
	{
		if (TitanTowerController.instance == null)
		{
			cameraFitHeight.ScreenCamera.enabled = !pauseStatus;
			cameraFitVisible.ScreenCamera.enabled = !pauseStatus;
		}
	}
}
