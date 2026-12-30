using TMPro;
using UnityEngine;

public class ShopFigureReveal : MonoBehaviour
{
	public ShopToyBox figureRevealToyBox;

	public TextMeshPro figuresDiscoveredAmt;

	public TextMeshPro figuredRevealName;

	public Animator figureRevealAnimator;

	public Animator figureRevealScreenAnimator;

	public Animator figureRevealBoxGroupAnimator;

	public GameObject newFigureBacking;

	public GameObject[] nonBlindBoxObjects;

	public GameObject[] blindBoxObjects;

	[HideInInspector]
	public bool waitToOpenBox;

	public MeshRenderer[] blindBoxRenderers;

	public bool isGoldBox;

	private void Awake()
	{
		PortWiden.CoverAll(transform, false, "BG"); // Port-only: the purple backdrop was phone-width
		PortWiden.CoverAll(transform, true, "shop_rays"); // Port-only: rays grow evenly, never stretched
	}

	private void Update()
	{
		bool portKey = waitToOpenBox && PortKeys.ConfirmDown();
		if (waitToOpenBox && (PortPointer.MouseDown() || portKey)) // Port-only: Enter/Space/pad A too (PortKeys.Confirm)
		{
			figureRevealBoxGroupAnimator.Play("NewFigureReveal_SelectBox");
		}
		if (PortPointer.MouseUp() || portKey) // Port-only: a key press is down and up at once; before, only a mouse release ended the wait (pad/keyboard stuck at the box)
		{
			waitToOpenBox = false;
		}
	}

	public void MakeBlindBox()
	{
		for (int i = 0; i < blindBoxRenderers.Length; i++)
		{
			MeshRenderer meshRenderer = blindBoxRenderers[i];
			bool flag = meshRenderer.material.mainTexture.name.Contains("Gold");
			string text = null;
			if (!isGoldBox)
			{
				if (flag)
				{
					text = "Textures/BlindBox_Texture-" + tk2dSystem.CurrentPlatform;
				}
			}
			else if (!flag)
			{
				text = "Textures/BlindBox_GoldTexture-" + tk2dSystem.CurrentPlatform;
			}
			if (text != null)
			{
				Texture texture = Resources.Load<Texture>(text);
				if (texture != null)
				{
					meshRenderer.material.mainTexture = texture;
				}
			}
		}
		for (int j = 0; j < blindBoxObjects.Length; j++)
		{
			blindBoxObjects[j].SetActive(true);
		}
		for (int k = 0; k < nonBlindBoxObjects.Length; k++)
		{
			nonBlindBoxObjects[k].SetActive(false);
		}
	}

	public void RemoveBlindBox()
	{
		for (int i = 0; i < blindBoxObjects.Length; i++)
		{
			blindBoxObjects[i].SetActive(false);
		}
		for (int j = 0; j < nonBlindBoxObjects.Length; j++)
		{
			nonBlindBoxObjects[j].SetActive(true);
		}
	}
}
