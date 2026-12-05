using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class DayNightCard : MonoBehaviour
{
	public static DayNightCard instance;

	public Animator animator;

	public tk2dSprite card;

	public Color dayWaterColor;

	public Color nightWaterColor;

	public Color nightCharacterColor;

	public Renderer waterRenderer;

	public Material[] materials;

	public List<AEControllerTk2d> charactersToTint = new List<AEControllerTk2d>();

	public tk2dSpriteCollectionData dayPlateSpriteCollectionData;

	public tk2dSpriteCollectionData nightPlateSpriteCollectionData;

	private bool isDayTime;

	private bool _isActive;

	public bool isActive
	{
		get
		{
			return _isActive;
		}
	}

	private void Awake()
	{
		instance = this;
	}

	private void OnDestroy()
	{
		instance = null;
		charactersToTint.Clear();
		PortClear(); // Port-only: textures/materials of the 16:9 sides
		for (int i = 0; i < materials.Length; i++)
		{
			Material material = materials[i];
			if (material != null && material.mainTexture != null)
			{
				Resources.UnloadAsset(material.mainTexture);
			}
		}
	}

	public void ShowNightCard()
	{
		_isActive = true;
		CityController.instance.viewDeobstructer.paused = true;
		card.SetSprite(nightPlateSpriteCollectionData, "bg_night_1");
		PortExtendCard(true);
		isDayTime = false;
		StartCoroutine("PlayAnimation");
	}

	public void ShowDayCard()
	{
		_isActive = true;
		card.SetSprite(dayPlateSpriteCollectionData, "bg_day_1");
		PortExtendCard(false);
		isDayTime = true;
		StartCoroutine("PlayAnimation");
	}

	// Port-only (16:9): the 384x512 plate was drawn for a phone. Each side gets a continuous band in the plate's own edge
	// colors (no repeated art, no seams) and the night card adds a few loose stars cut from one of the plate's own stars. Children of the card, so
	// they follow its slide; one card width per side (aspect up to ~2.25).
	private static readonly Rect PortStarRect = new Rect(60f / 768f, 19f / 1024f, 80f / 768f, 100f / 1024f); // plate fractions, bottom-up

	// x: distance from the plate edge in card widths (<0 left side; |x| < 0.6 stays on screen at 16:9), y: plate height fraction, z: scale, w: angle
	private static readonly Vector4[] PortStars =
	{
		new Vector4(-0.16f, 0.86f, 1.2f, 20f), new Vector4(-0.42f, 0.64f, 0.9f, -35f), new Vector4(-0.24f, 0.36f, 1.3f, 50f),
		new Vector4(-0.48f, 0.1f, 0.8f, 10f), new Vector4(-0.5f, 0.95f, 0.75f, -15f),
		new Vector4(0.2f, 0.76f, 1.05f, -25f), new Vector4(0.45f, 0.48f, 1.25f, 30f), new Vector4(0.18f, 0.18f, 0.9f, -60f),
		new Vector4(0.48f, 0.9f, 0.75f, 5f)
	};

	private readonly List<Object> portOwned = new List<Object>();

	private void PortExtendCard(bool night)
	{
		PortClear();
		tk2dSpriteCollectionData coll = card.Collection.inst;
		tk2dSpriteDefinition def = card.CurrentSprite;
		if (coll.pngTextures.Length == 0)
		{
			return;
		}
		// the atlas in use is not readable (tk2d marks it so); decode the same png bytes once to sample it
		Texture2D src = new Texture2D(2, 2);
		src.LoadImage(coll.pngTextures[coll.materialPngTextureId.Length > 0 ? coll.materialPngTextureId[def.materialId] : 0].bytes);
		int x0 = Mathf.RoundToInt(def.uvs[0].x * src.width);
		int y0 = Mathf.RoundToInt(def.uvs[0].y * src.height);
		int x1 = Mathf.RoundToInt(def.uvs[3].x * src.width);
		int y1 = Mathf.RoundToInt(def.uvs[3].y * src.height);
		Bounds b = card.GetUntrimmedBounds(); // card-local mesh units, the same units as the children's localPosition
		float w = b.size.x;
		Renderer cardRenderer = card.GetComponent<Renderer>();
		// each band also fades over the plate's outer 6%, so stars/clouds the art cuts at its edge melt into it
		float f = 0.06f * w;
		Color clear = new Color(card.color.r, card.color.g, card.color.b, 0f);
		Texture2D left = PortFill(src, x0, 1, y0, y1);
		Texture2D right = PortFill(src, x1 - 1, -1, y0, y1);
		PortQuad(cardRenderer, left, new Vector3(b.min.x - w * 0.5f, b.center.y, -0.05f), w, b.size.y, card.color, card.color, 0f);
		PortQuad(cardRenderer, left, new Vector3(b.min.x + f * 0.5f, b.center.y, -0.05f), f, b.size.y, card.color, clear, 0f);
		PortQuad(cardRenderer, right, new Vector3(b.max.x + w * 0.5f, b.center.y, -0.05f), w, b.size.y, card.color, card.color, 0f);
		PortQuad(cardRenderer, right, new Vector3(b.max.x - f * 0.5f, b.center.y, -0.05f), f, b.size.y, clear, card.color, 0f);
		if (night)
		{
			int sx = x0 + Mathf.RoundToInt(PortStarRect.x * (x1 - x0));
			int sy = y0 + Mathf.RoundToInt(PortStarRect.y * (y1 - y0));
			int sw = Mathf.RoundToInt(PortStarRect.width * (x1 - x0));
			int sh = Mathf.RoundToInt(PortStarRect.height * (y1 - y0));
			Texture2D star = PortStarTexture(src.GetPixels(sx, sy, sw, sh), sw, sh);
			float unitsPerPixel = w / (x1 - x0);
			Color dim = new Color(card.color.r, card.color.g, card.color.b, card.color.a * 0.7f); // like the plate's stars under its edge vignette
			for (int i = 0; i < PortStars.Length; i++)
			{
				Vector4 s = PortStars[i];
				float x = s.x < 0f ? b.min.x + s.x * w : b.max.x + s.x * w;
				PortQuad(cardRenderer, star, new Vector3(x, b.min.y + s.y * b.size.y, -0.1f), sw * unitsPerPixel * s.z, sh * unitsPerPixel * s.z, dim, dim, s.w);
			}
		}
		Destroy(src);
	}

	private void PortClear()
	{
		for (int i = 0; i < portOwned.Count; i++)
		{
			Destroy(portOwned[i]);
		}
		portOwned.Clear();
	}

	// 1 x rows band: per row the darkest of the outer columns (drops stars and clouds that cross the edge; the plate's
	// vignette is darkest at the edge), then a straight-line fit. Column 0 is skipped: the atlas bleeds a dark line into it.
	private Texture2D PortFill(Texture2D src, int edgeX, int inward, int y0, int y1)
	{
		int rows = y1 - y0;
		Color[] raw = new Color[rows];
		for (int y = 0; y < rows; y++)
		{
			raw[y] = Color.white;
			for (int k = 1; k <= 16; k++)
			{
				Color c = src.GetPixel(edgeX + k * inward, y0 + y);
				if (c.grayscale < raw[y].grayscale)
				{
					raw[y] = c;
				}
			}
		}
		// straight-line fit of the edge colors, top to bottom: a smooth gradient in the plate's own colors (a blur still
		// left horizontal bands where clouds cross the day plate's edge)
		Color mean = Color.clear, slope = Color.clear;
		float my = (rows - 1) * 0.5f, vy = 0f;
		for (int y = 0; y < rows; y++)
		{
			mean += raw[y] / rows;
		}
		for (int y = 0; y < rows; y++)
		{
			slope += (raw[y] - mean) * (y - my);
			vy += (y - my) * (y - my);
		}
		slope /= Mathf.Max(vy, 1f);
		Texture2D tex = new Texture2D(1, rows, TextureFormat.RGBA32, false);
		tex.wrapMode = TextureWrapMode.Clamp;
		for (int y = 0; y < rows; y++)
		{
			Color c = mean + slope * (y - my);
			c.a = 1f;
			tex.SetPixel(0, y, c);
		}
		tex.Apply();
		portOwned.Add(tex);
		return tex;
	}

	// One of the plate's stars, keyed out of its purple sky by the green channel (the stars are cream, the sky has little green).
	private Texture2D PortStarTexture(Color[] px, int width, int height)
	{
		List<float> border = new List<float>();
		Color brightest = Color.black;
		for (int y = 0; y < height; y++)
		{
			for (int x = 0; x < width; x++)
			{
				Color c = px[y * width + x];
				if (x == 0 || y == 0 || x == width - 1 || y == height - 1)
				{
					border.Add(c.g);
				}
				if (c.g > brightest.g)
				{
					brightest = c;
				}
			}
		}
		border.Sort();
		float bg = border[border.Count / 2];
		for (int i = 0; i < px.Length; i++)
		{
			px[i] = new Color(brightest.r, brightest.g, brightest.b, Mathf.Clamp01((px[i].g - bg - 0.1f) / (brightest.g - bg - 0.1f)));
		}
		Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
		tex.wrapMode = TextureWrapMode.Clamp;
		tex.SetPixels(px);
		tex.Apply();
		portOwned.Add(tex);
		return tex;
	}

	// A card-local quad drawn like the card (copy of its material, same layer and sorting), vertex colors from left to right.
	private void PortQuad(Renderer cardRenderer, Texture2D tex, Vector3 center, float width, float height, Color left, Color right, float angle)
	{
		GameObject go = new GameObject("port_card_side");
		go.layer = card.gameObject.layer;
		go.transform.SetParent(card.transform, false);
		go.transform.localPosition = center;
		go.transform.localRotation = Quaternion.Euler(0f, 0f, angle);
		Mesh mesh = new Mesh();
		float hw = width * 0.5f;
		float hh = height * 0.5f;
		mesh.vertices = new Vector3[] { new Vector3(-hw, -hh, 0f), new Vector3(hw, -hh, 0f), new Vector3(-hw, hh, 0f), new Vector3(hw, hh, 0f) };
		mesh.uv = new Vector2[] { new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 1f), new Vector2(1f, 1f) };
		mesh.colors = new Color[] { left, right, left, right };
		mesh.triangles = new int[] { 0, 3, 1, 0, 2, 3 };
		go.AddComponent<MeshFilter>().sharedMesh = mesh;
		MeshRenderer mr = go.AddComponent<MeshRenderer>();
		Material mat = new Material(cardRenderer.sharedMaterial);
		mat.mainTexture = tex;
		mr.sharedMaterial = mat;
		mr.sortingLayerID = cardRenderer.sortingLayerID;
		mr.sortingOrder = cardRenderer.sortingOrder;
		portOwned.Add(go);
		portOwned.Add(mesh);
		portOwned.Add(mat);
	}

	public void UpdateForTimeOfDay(bool dayTime)
	{
		isDayTime = dayTime;
		if (dayTime)
		{
			for (int i = 0; i < charactersToTint.Count; i++)
			{
				charactersToTint[i].animatorTk2d.SetColor(new Color(1f, 1f, 1f));
			}
			if (waterRenderer != null)
			{
				waterRenderer.material.color = dayWaterColor;
			}
		}
		else
		{
			for (int j = 0; j < charactersToTint.Count; j++)
			{
				charactersToTint[j].animatorTk2d.SetColor(nightCharacterColor);
			}
			if (waterRenderer != null)
			{
				waterRenderer.material.color = nightWaterColor;
			}
		}
		CityController.instance.viewDeobstructer.ResetAllObstructionsNow();
		for (int k = 0; k < materials.Length; k++)
		{
			Material material = materials[k];
			if (material != null)
			{
				string text = material.mainTexture.name.Replace("night_", string.Empty);
				Resources.UnloadAsset(material.mainTexture);
				if (!dayTime)
				{
					text = "night_" + text;
				}
				material.mainTexture = Resources.Load("Textures/" + text) as Texture;
			}
		}
		CityController.instance.viewDeobstructer.paused = false;
	}

	public void AddAnimationControllerToTint(AEControllerTk2d animationController)
	{
		if (!charactersToTint.Contains(animationController))
		{
			charactersToTint.Add(animationController);
		}
		if (isDayTime)
		{
			animationController.animatorTk2d.SetColor(new Color(1f, 1f, 1f));
		}
		else
		{
			animationController.animatorTk2d.SetColor(nightCharacterColor);
		}
	}

	public void RemoveAnimationControllerToTint(AEControllerTk2d animationController)
	{
		charactersToTint.Remove(animationController);
		charactersToTint.TrimExcess();
	}

	[DebuggerHidden]
	private IEnumerator PlayAnimation()
	{
		CityController.instance.cityCharacter.StopMove(true, true);
		animator.Play("DayNight_Titlecard_AnimTemp", 0, 0f);
		card.gameObject.SetActive(true);
		yield return new WaitForSeconds(0.5f);
		UpdateForTimeOfDay(isDayTime);
		while (animator.NormalizedTime() < 0.99f)
		{
			yield return new WaitForEndOfFrame();
		}
		_isActive = false;
		card.gameObject.SetActive(false);
		dayPlateSpriteCollectionData.UnloadTextures();
		dayPlateSpriteCollectionData.ResetPlatformData();
		nightPlateSpriteCollectionData.UnloadTextures();
		nightPlateSpriteCollectionData.ResetPlatformData();
		yield return new WaitForEndOfFrame();
		yield return Resources.UnloadUnusedAssets();
	}
}
