using UnityEngine;

[ExecuteInEditMode]
public class AnimatedUVMaterial : MonoBehaviour
{
	public float offsetX;

	public float offsetY;

	private MeshRenderer renderer;

	private void Awake()
	{
		renderer = GetComponent<MeshRenderer>();
	}

	private void LateUpdate()
	{
		if (renderer != null)
		{
			Material material = Application.isPlaying ? renderer.material : renderer.sharedMaterial;
			material.SetTextureOffset("_MainTex", new Vector2(offsetX, offsetY));
		}
	}
}
