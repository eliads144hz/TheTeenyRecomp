using UnityEngine;

public class GlowColorAnimation : MonoBehaviour
{
	public Color colorA;

	public Color colorB;

	public float speed;

	public Material glowMaterial;

	private void Update()
	{
		glowMaterial.SetColor("_GlowColorMult", Color.Lerp(colorA, colorB, Mathf.PingPong(Time.time * speed, 1f)));
	}
}
