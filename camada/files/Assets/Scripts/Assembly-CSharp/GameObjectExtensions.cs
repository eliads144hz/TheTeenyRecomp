using UnityEngine;

public static class GameObjectExtensions
{
	public static void SetLayerRecursively(this GameObject go, int layer)
	{
		go.layer = layer;
		int count = go.transform.childCount;
		for (int i = 0; i < count; i++)
		{
			go.transform.GetChild(i).gameObject.SetLayerRecursively(layer);
		}
	}
}
