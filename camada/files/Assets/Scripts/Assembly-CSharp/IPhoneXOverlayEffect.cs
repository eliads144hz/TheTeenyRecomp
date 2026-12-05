using UnityEngine;

// Translated from decompiled/IPhoneXOverlayEffect.c.
[ExecuteInEditMode]
public class IPhoneXOverlayEffect : MonoBehaviour
{
	public Color color = new Color(1f, 1f, 1f, 0.25f);

	private int colorID = -1;

	private bool doRender;

	[SerializeField]
	[DisableField]
	private Shader _overlayShader;

	[SerializeField]
	[DisableField]
	private Material _overlayMat;

	private Shader overlayShader
	{
		get
		{
			if (_overlayShader == null)
			{
				_overlayShader = Shader.Find("Shader Forge/IPhoneXOverlay");
			}
			return _overlayShader;
		}
	}

	private Material overlayMat
	{
		get
		{
			if (_overlayMat == null)
			{
				_overlayMat = new Material(overlayShader);
			}
			return _overlayMat;
		}
	}

	private void Awake()
	{
		// The shipped game removes this overlay camera as soon as it loads.
		Destroy(gameObject);
	}

	private void Update()
	{
		int w = Screen.width;
		int h = Screen.height;
		doRender = (w == 281 && h == 609) || (w == 1125 && h == 2436) || (w == 828 && h == 1792);
	}

	private void OnRenderImage(RenderTexture src, RenderTexture dest)
	{
		if (!doRender)
		{
			Graphics.Blit(src, dest);
			return;
		}
		if (colorID == -1)
		{
			colorID = Shader.PropertyToID("_Color");
		}
		overlayMat.SetColor(colorID, color);
		Graphics.Blit(src, dest, overlayMat);
	}
}
