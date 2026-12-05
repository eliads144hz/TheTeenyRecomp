using UnityEngine;

// Port-only: method bodies translated from decompiled-clean (export left them empty).
public class BaseHider : MonoBehaviour
{
	public Camera checkCamera;

	public Transform checkTransform;

	public float fadeTime = 0.5f;

	private Renderer _renderer;

	private Vector3 screenPosition;

	private Ray ray;

	private RaycastHit[] hits;

	private float fromAlpha;

	private float targetAlpha = 1f;

	private float fadeTimeline;

	private void Awake()
	{
		_renderer = GetComponent<Renderer>();
		fadeTimeline = fadeTime;
	}

	private void Start()
	{
		if (checkCamera == null)
		{
			checkCamera = Camera.main;
		}
	}

	private void LateUpdate()
	{
		if (checkTransform == null)
		{
			screenPosition = new Vector3(checkCamera.pixelWidth * 0.5f, checkCamera.pixelHeight * 0.5f, 0f);
		}
		else
		{
			screenPosition = checkCamera.WorldToScreenPoint(checkTransform.position);
		}
		ray = checkCamera.ScreenPointToRay(screenPosition);
		hits = Physics.RaycastAll(ray);
		// Decompile compares a Vector3 read from hits[0] with -transform.up; read as the hit normal.
		if (hits.Length > 0 && hits[0].normal == -transform.up)
		{
			if (targetAlpha != 0f)
			{
				fromAlpha = 1f;
				targetAlpha = 0f;
				fadeTimeline = fadeTime - fadeTimeline;
			}
		}
		else if (targetAlpha != 1f)
		{
			fromAlpha = 0f;
			targetAlpha = 1f;
			fadeTimeline = fadeTime - fadeTimeline;
		}
		if (fadeTimeline < fadeTime)
		{
			fadeTimeline += Time.deltaTime;
			if (fadeTimeline >= fadeTime)
			{
				fadeTimeline = fadeTime;
			}
			Color color = _renderer.material.color;
			color.a = Mathf.Lerp(fromAlpha, targetAlpha, fadeTimeline / fadeTime);
			_renderer.material.color = color;
		}
	}
}
