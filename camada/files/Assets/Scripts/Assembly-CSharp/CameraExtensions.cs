using UnityEngine;

public static class CameraExtensions
{
	public static void LayerCullingShow(this Camera cam, int layerMask)
	{
	}

	public static void LayerCullingShow(this Camera cam, string layer)
	{
	}

	public static void LayerCullingHide(this Camera cam, int layerMask)
	{
	}

	public static void LayerCullingHide(this Camera cam, string layer)
	{
	}

	public static void LayerCullingToggle(this Camera cam, int layerMask)
	{
	}

	public static void LayerCullingToggle(this Camera cam, string layer)
	{
	}

	public static bool LayerCullingIncludes(this Camera cam, int layerMask)
	{
		return false;
	}

	public static bool LayerCullingIncludes(this Camera cam, string layer)
	{
		return false;
	}

	public static void LayerCullingToggle(this Camera cam, int layerMask, bool isOn)
	{
	}

	public static void LayerCullingToggle(this Camera cam, string layer, bool isOn)
	{
	}
}
