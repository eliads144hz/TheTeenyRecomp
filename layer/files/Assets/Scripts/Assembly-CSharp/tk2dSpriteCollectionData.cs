using System;
using System.Collections.Generic;
using UnityEngine;

public class tk2dSpriteCollectionData : MonoBehaviour
{
	public const int CURRENT_VERSION = 3;

	public int version;

	public bool materialIdsValid;

	public bool needMaterialInstance;

	public tk2dSpriteDefinition[] spriteDefinitions;

	private Dictionary<string, int> spriteNameLookupDict;

	public bool premultipliedAlpha;

	public Material material;

	public Material[] materials;

	[NonSerialized]
	public Material[] materialInsts;

	[NonSerialized]
	public Texture2D[] textureInsts = new Texture2D[0];

	public Texture[] textures;

	public TextAsset[] pngTextures = new TextAsset[0];

	public int[] materialPngTextureId = new int[0];

	public FilterMode textureFilterMode = FilterMode.Bilinear;

	public bool textureMipMaps;

	public bool allowMultipleAtlases;

	public string spriteCollectionGUID;

	public string spriteCollectionName;

	public string assetName = "";

	public bool loadable;

	public float invOrthoSize = 1f;

	public float halfTargetHeight = 1f;

	public int buildKey;

	public string dataGuid = "";

	public bool managedSpriteCollection;

	public bool hasPlatformData;

	public string[] spriteCollectionPlatforms;

	public string[] spriteCollectionPlatformGUIDs;

	private tk2dSpriteCollectionData platformSpecificData;

	public static readonly string internalResourcePrefix = "tk2dInternal$.";

	[NonSerialized]
	public bool unloadDirty;

	public bool Transient { get; set; }

	public int Count
	{
		get
		{
			return inst.spriteDefinitions.Length;
		}
	}

	public tk2dSpriteDefinition FirstValidDefinition
	{
		get
		{
			tk2dSpriteDefinition[] array = inst.spriteDefinitions;
			foreach (tk2dSpriteDefinition tk2dSpriteDefinition2 in array)
			{
				if (tk2dSpriteDefinition2.Valid)
				{
					return tk2dSpriteDefinition2;
				}
			}
			return null;
		}
	}

	public int FirstValidDefinitionIndex
	{
		get
		{
			tk2dSpriteCollectionData tk2dSpriteCollectionData2 = inst;
			for (int i = 0; i < tk2dSpriteCollectionData2.spriteDefinitions.Length; i++)
			{
				if (tk2dSpriteCollectionData2.spriteDefinitions[i].Valid)
				{
					return i;
				}
			}
			return -1;
		}
	}

	public tk2dSpriteCollectionData inst
	{
		get
		{
			if (platformSpecificData == null)
			{
				if (hasPlatformData)
				{
					string currentPlatform = tk2dSystem.CurrentPlatform;
					string text = "";
					for (int i = 0; i < spriteCollectionPlatforms.Length; i++)
					{
						if (spriteCollectionPlatforms[i] == currentPlatform)
						{
							text = spriteCollectionPlatformGUIDs[i];
							break;
						}
					}
					if (text.Length == 0)
					{
						text = spriteCollectionPlatformGUIDs[0];
					}
					platformSpecificData = tk2dSystem.LoadResourceByGUID<tk2dSpriteCollectionData>(text);
				}
				else
				{
					platformSpecificData = this;
				}
			}
			if (platformSpecificData != null)
			{
				platformSpecificData.Init();
			}
			else
			{
				Debug.LogError("tk2d Platform Specific Data Not Found Current PlatForm: " + tk2dSystem.CurrentPlatform + ", Name: " + spriteCollectionName);
			}
			return platformSpecificData;
		}
	}

	public int GetSpriteIdByName(string name)
	{
		return GetSpriteIdByName(name, 0);
	}

	public int GetSpriteIdByName(string name, int defaultValue)
	{
		inst.InitDictionary();
		int value = defaultValue;
		if (!inst.spriteNameLookupDict.TryGetValue(name, out value))
		{
			return defaultValue;
		}
		return value;
	}

	public void ClearDictionary()
	{
		spriteNameLookupDict = null;
	}

	public tk2dSpriteDefinition GetSpriteDefinition(string name)
	{
		int spriteIdByName = GetSpriteIdByName(name, -1);
		if (spriteIdByName == -1)
		{
			return null;
		}
		if (spriteDefinitions.Length == 0)
		{
			return null;
		}
		return spriteDefinitions[spriteIdByName];
	}

	public void InitDictionary()
	{
		if (spriteNameLookupDict == null)
		{
			spriteNameLookupDict = new Dictionary<string, int>(spriteDefinitions.Length);
			for (int i = 0; i < spriteDefinitions.Length; i++)
			{
				spriteNameLookupDict[spriteDefinitions[i].name] = i;
			}
		}
	}

	public bool IsValidSpriteId(int id)
	{
		if (id < 0 || id >= inst.spriteDefinitions.Length)
		{
			return false;
		}
		return inst.spriteDefinitions[id].Valid;
	}

	public void InitMaterialIds()
	{
		if (inst.materialIdsValid)
		{
			return;
		}
		int num = -1;
		Dictionary<Material, int> dictionary = new Dictionary<Material, int>();
		for (int i = 0; i < inst.materials.Length; i++)
		{
			if (num == -1 && inst.materials[i] != null)
			{
				num = i;
			}
			dictionary[materials[i]] = i;
		}
		if (num == -1)
		{
			Debug.LogError("Init material ids failed.");
			return;
		}
		tk2dSpriteDefinition[] array = inst.spriteDefinitions;
		foreach (tk2dSpriteDefinition tk2dSpriteDefinition2 in array)
		{
			if (!dictionary.TryGetValue(tk2dSpriteDefinition2.material, out tk2dSpriteDefinition2.materialId))
			{
				tk2dSpriteDefinition2.materialId = num;
			}
		}
		inst.materialIdsValid = true;
	}

	// Port-only: perf (O3 o9, user's choice): character art atlases (dialogue portraits, shop keepers, quest items) are packed
	// to DXT5 after the decode: a quarter of their RAM/VRAM. Backdrops, plates, overlays, loading/splash and GUI atlases
	// (gradients, text) stay RGBA32 so they never band or blur. shortcut: chosen by collection name; add a name if one shows blocks.
	private static readonly System.Text.RegularExpressions.Regex PortCompressNames = new System.Text.RegularExpressions.Regex("^(Dialogue|Portraits|QuestItem|Jailbird|LOSNinja)|Shop_SpriteCollection");
	private static readonly bool portDebug = Array.IndexOf(Environment.GetCommandLineArgs(), "-portdebug") >= 0;
	private static long portSaved;

	private void PortCompress(Texture2D t)
	{
		if (!PortCompressNames.IsMatch(spriteCollectionName ?? "") || t.width % 4 != 0 || t.height % 4 != 0)
		{
			return;
		}
		t.Compress(true);
		if (t.format != TextureFormat.DXT5 && t.format != TextureFormat.DXT1)
		{
			return;
		}
		long saved = (long)t.width * t.height * (t.format == TextureFormat.DXT5 ? 6 : 7) / 2; // ARGB32 4 B/px -> DXT5 1, DXT1 0.5
		portSaved += saved;
		if (portDebug)
		{
			Debug.Log("[Port] tk2d compressed " + spriteCollectionName + " " + t.width + "x" + t.height + " to " + t.format + ": saved " + (saved >> 20) + " MB (total " + (portSaved >> 20) + " MB)");
		}
	}

	private void Init()
	{
		if (materialInsts != null && !unloadDirty)
		{
			return;
		}
		unloadDirty = false;
		if (spriteDefinitions == null)
		{
			spriteDefinitions = new tk2dSpriteDefinition[0];
		}
		if (materials == null)
		{
			materials = new Material[0];
		}
		materialInsts = new Material[materials.Length];
		if (needMaterialInstance)
		{
			bool flag = false;
			if (pngTextures.Length > 0)
			{
				flag = true;
				textureInsts = new Texture2D[pngTextures.Length];
				for (int i = 0; i < pngTextures.Length; i++)
				{
					Texture2D texture2D = new Texture2D(4, 4, TextureFormat.ARGB32, textureMipMaps);
					TextAsset png = pngTextures[i]; // kept loaded: DayNightCard.PortExtendCard decodes these bytes again (o8 unload reverted, A3 2912f NRE)
					if (png == null)
					{
						Debug.LogError("[Port] tk2d " + name + ": png atlas " + i + " missing"); // Port-only (O3): missing art, never a throw
						continue;
					}
					texture2D.LoadImage(png.bytes);
					textureInsts[i] = texture2D;
					texture2D.filterMode = textureFilterMode;
					PortCompress(texture2D); // Port-only: perf (O3 o9)
					texture2D.Apply(textureMipMaps, true);
				}
			}
			for (int j = 0; j < materials.Length; j++)
			{
				materialInsts[j] = UnityEngine.Object.Instantiate(materials[j]);
				if (flag)
				{
					int num = ((materialPngTextureId.Length != 0) ? materialPngTextureId[j] : 0);
					materialInsts[j].mainTexture = textureInsts[num];
				}
			}
			for (int k = 0; k < spriteDefinitions.Length; k++)
			{
				tk2dSpriteDefinition tk2dSpriteDefinition2 = spriteDefinitions[k];
				tk2dSpriteDefinition2.materialInst = materialInsts[tk2dSpriteDefinition2.materialId];
			}
		}
		else
		{
			for (int l = 0; l < materials.Length; l++)
			{
				materialInsts[l] = materials[l];
			}
			for (int m = 0; m < spriteDefinitions.Length; m++)
			{
				tk2dSpriteDefinition tk2dSpriteDefinition3 = spriteDefinitions[m];
				tk2dSpriteDefinition3.materialInst = tk2dSpriteDefinition3.material;
			}
		}
	}

	public static tk2dSpriteCollectionData CreateFromTexture(Texture texture, tk2dSpriteCollectionSize size, string[] names, Rect[] regions, Vector2[] anchors)
	{
		return tk2dRuntime.SpriteCollectionGenerator.CreateFromTexture(texture, size, names, regions, anchors);
	}

	public static tk2dSpriteCollectionData CreateFromTexturePacker(tk2dSpriteCollectionSize size, string texturePackerData, Texture texture)
	{
		return tk2dRuntime.SpriteCollectionGenerator.CreateFromTexturePacker(size, texturePackerData, texture);
	}

	public void ResetPlatformData()
	{
		tk2dEditorSpriteDataUnloader.Unregister(this);
		if (platformSpecificData != null)
		{
			platformSpecificData.DestroyTextureInsts();
		}
		DestroyTextureInsts();
		if ((bool)platformSpecificData)
		{
			platformSpecificData = null;
		}
		materialInsts = null;
	}

	private void DestroyTextureInsts()
	{
		Texture2D[] array = textureInsts;
		foreach (Texture2D obj in array)
		{
			UnityEngine.Object.DestroyImmediate(obj);
		}
		textureInsts = new Texture2D[0];
	}

	public void UnloadTextures()
	{
		if (platformSpecificData == null)
		{
			return;
		}
		tk2dSpriteCollectionData tk2dSpriteCollectionData2 = inst;
		Texture[] array = tk2dSpriteCollectionData2.textures;
		for (int i = 0; i < array.Length; i++)
		{
			Resources.UnloadAsset((Texture2D)array[i]);
		}
		tk2dSpriteCollectionData2.DestroyTextureInsts();
		tk2dSpriteCollectionData2.unloadDirty = true;
	}

	private void OnDestroy()
	{
		if (Transient)
		{
			Material[] array = materials;
			foreach (Material obj in array)
			{
				UnityEngine.Object.DestroyImmediate(obj);
			}
		}
		else if (needMaterialInstance)
		{
			Material[] array2 = materialInsts;
			foreach (Material obj2 in array2)
			{
				UnityEngine.Object.DestroyImmediate(obj2);
			}
			materialInsts = new Material[0];
			Texture2D[] array3 = textureInsts;
			foreach (Texture2D obj3 in array3)
			{
				UnityEngine.Object.DestroyImmediate(obj3);
			}
			textureInsts = new Texture2D[0];
		}
		ResetPlatformData();
	}
}
