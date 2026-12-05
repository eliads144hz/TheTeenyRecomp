using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class ViewDeobstructor : MonoBehaviour
{
	public Camera thisCamera;

	public List<Transform> trackObjects;

	public Vector3 trackOffset;

	public bool paused;

	public float fadeTo = 0.1f;

	public float fadeOutDuration = 0.4f;

	public Ease fadeOutEase = Ease.OutSine;

	public float fadeInDuration = 0.4f;

	public Ease fadeInEase = Ease.InSine;

	private Vector3 screenPosition;

	private Vector3 centerPosition;

	private List<Collider> curCollidersList = new List<Collider>();

	private List<Collider> previousCollidersList = new List<Collider>();

	public Shader transparentShader;

	private float lastCheck;

	private float checkDelay = 0.06f;

	private void Awake()
	{
		if (thisCamera == null)
		{
			thisCamera = GetComponent<Camera>();
		}
		centerPosition = new Vector2((float)Screen.width * 0.5f, (float)Screen.height * 0.5f);
	}

	private void Reset()
	{
		thisCamera = GetComponent<Camera>();
	}

	private void LateUpdate()
	{
		if (paused || Time.time - lastCheck < checkDelay)
		{
			return;
		}
		lastCheck = Time.time;
		for (int i = 0; i < trackObjects.Count; i++)
		{
			Transform target = trackObjects[i];
			if (target != null)
			{
				screenPosition = thisCamera.WorldToScreenPoint(target.position + trackOffset);
			}
			else
			{
				screenPosition = centerPosition;
			}
			Ray ray = thisCamera.ScreenPointToRay(screenPosition);
			RaycastHit[] results = new RaycastHit[3];
			Physics.RaycastNonAlloc(ray, results, 100f, 1 << LayerMask.NameToLayer("Buildings"));
			curCollidersList.Clear();
			for (int j = 0; j < results.Length; j++)
			{
				if (results[j].collider != null)
				{
					curCollidersList.Add(results[j].collider);
				}
			}
			for (int k = 0; k < curCollidersList.Count; k++)
			{
				Collider collider = curCollidersList[k];
				if (!previousCollidersList.Contains(collider))
				{
					previousCollidersList.Add(collider);
					Renderer renderer = collider.GetComponent<Renderer>();
					DOTween.Kill(renderer.material);
					renderer.material.DOFade(fadeTo, fadeOutDuration).SetEase(fadeOutEase).SetRecyclable(true);
					renderer.material.shader = transparentShader;
				}
			}
			for (int num = previousCollidersList.Count - 1; num >= 0; num--)
			{
				Collider collider2 = previousCollidersList[num];
				if (!curCollidersList.Contains(collider2))
				{
					Renderer renderer2 = collider2.GetComponent<Renderer>();
					DOTween.Kill(renderer2.material);
					renderer2.material.DOFade(1f, fadeInDuration).SetEase(fadeInEase).SetRecyclable(true).OnComplete(delegate
					{
						renderer2.GetComponent<RendererHelper>().RevertToSharedMaterial();
					});
					renderer2.material.shader = transparentShader;
					previousCollidersList.Remove(collider2);
				}
			}
		}
	}

	public void ResetAllObstructionsNow()
	{
		for (int num = previousCollidersList.Count - 1; num >= 0; num--)
		{
			Collider item = previousCollidersList[num];
			Renderer renderer = previousCollidersList[num].GetComponent<Renderer>();
			DOTween.Kill(renderer.material);
			renderer.GetComponent<RendererHelper>().RevertToSharedMaterial();
			previousCollidersList.Remove(item);
		}
	}

	public void AddTarget(Transform newTarget)
	{
		if (!trackObjects.Contains(newTarget))
		{
			trackObjects.Add(newTarget);
		}
	}

	public void RemoveTarget(Transform newTarget)
	{
		if (trackObjects.Contains(newTarget))
		{
			trackObjects.Remove(newTarget);
		}
	}
}
