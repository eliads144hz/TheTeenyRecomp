using UnityEngine;

public static class CameraUtility
{
	public static Camera GetCameraForLayer(int layerMask)
	{
		int num = Camera.allCameras.Length;
		for (int i = 0; i < num; i++)
		{
			if ((Camera.allCameras[i].cullingMask & layerMask) > 0)
			{
				return Camera.allCameras[i];
			}
		}
		return null;
	}

	public static Camera GetCameraRenderingObject(GameObject go)
	{
		Camera[] allCameras = Camera.allCameras;
		Renderer componentInChildren = go.GetComponentInChildren<Renderer>();
		Camera camera = null;
		if (componentInChildren != null)
		{
			for (int i = 0; i < allCameras.Length; i++)
			{
				if ((allCameras[i].cullingMask & (1 << go.layer)) > 0 && componentInChildren.IsVisibleFrom(allCameras[i]))
				{
					camera = allCameras[i];
					break;
				}
			}
		}
		if (camera == null)
		{
			Bounds bounds = new Bounds(go.transform.position, Vector3.one);
			for (int j = 0; j < allCameras.Length; j++)
			{
				if ((allCameras[j].cullingMask & (1 << go.layer)) > 0 && GeometryUtility.TestPlanesAABB(GeometryUtility.CalculateFrustumPlanes(allCameras[j]), bounds))
				{
					camera = allCameras[j];
					break;
				}
			}
			if (camera == null)
			{
				float num = 0f;
				for (int k = 0; k < allCameras.Length; k++)
				{
					if ((allCameras[k].cullingMask & (1 << go.layer)) > 0)
					{
						if (camera == null)
						{
							camera = allCameras[k];
							num = Vector3.Distance(camera.transform.position, go.transform.position);
						}
						else
						{
							float num2 = Vector3.Distance(allCameras[k].transform.position, go.transform.position);
							if (num2 < num)
							{
								camera = allCameras[k];
								num = num2;
							}
						}
					}
				}
			}
		}
		return camera;
	}

	public static Vector3 GetWorldPositionInCamera(Vector3 position, Camera sourceCamera, Camera targetCamera)
	{
		return targetCamera.ScreenToWorldPoint(sourceCamera.WorldToScreenPoint(position));
	}
}
