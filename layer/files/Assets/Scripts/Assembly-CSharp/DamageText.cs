using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DamageText : MonoBehaviour
{
	private static Dictionary<CharacterClass, string> damageMaterialPaths;

	private static Dictionary<CharacterClass, string> wordMaterialPaths;

	private static string healMaterialPath;

	private static Material damageMaterial;

	private static Dictionary<string, Material> loadedMaterials;

	public GameObject damage;

	public GameObject luckyDuck;

	public GameObject classBonus;

	public ParticleSystem particleSystem;

	public Animator damageAnimator;

	public Animator luckyDuckAnimator;

	public Animator classBonusAnimator;

	public TextMeshPro damageText;

	public TextMeshPro luckyDuckDamageText;

	public TextMeshPro classDamageText;

	public TextMeshPro classWord;

	public LocalizedText localizedDamageText;

	public LocalizedText localizedClassWord;

	public float lifetime = 3f;

	private float deathCounter;

	static DamageText()
	{
		damageMaterialPaths = new Dictionary<CharacterClass, string>();
		damageMaterialPaths.Add((CharacterClass)5, "GrilledCheese_Damagetext_ClassBonus_beast");
		damageMaterialPaths.Add((CharacterClass)0, "GrilledCheese_Damagetext_ClassBonus_cute");
		damageMaterialPaths.Add((CharacterClass)1, "GrilledCheese_Damagetext_ClassBonus_dark");
		damageMaterialPaths.Add((CharacterClass)4, "GrilledCheese_Damagetext_ClassBonus_martialarts");
		damageMaterialPaths.Add((CharacterClass)2, "GrilledCheese_Damagetext_ClassBonus_super");
		damageMaterialPaths.Add((CharacterClass)3, "GrilledCheese_Damagetext_ClassBonus_tech");
		damageMaterialPaths.Add((CharacterClass)6, "GrilledCheese_Damagetext_ClassBonus_tech");
		wordMaterialPaths = new Dictionary<CharacterClass, string>();
		wordMaterialPaths.Add((CharacterClass)5, "baveuse_damagetext_classbonus_beast");
		wordMaterialPaths.Add((CharacterClass)0, "baveuse_damagetext_classbonus_cute");
		wordMaterialPaths.Add((CharacterClass)1, "baveuse_damagetext_classbonus_dark");
		wordMaterialPaths.Add((CharacterClass)4, "baveuse_damagetext_classbonus_martialarts");
		wordMaterialPaths.Add((CharacterClass)2, "baveuse_damagetext_classbonus_super");
		wordMaterialPaths.Add((CharacterClass)3, "baveuse_damagetext_classbonus_tech");
		wordMaterialPaths.Add((CharacterClass)6, "baveuse_damagetext_classbonus_tech");
		healMaterialPath = "Materials/Fonts/GrilledCheese_Healtext";
		damageMaterial = null;
		loadedMaterials = new Dictionary<string, Material>();
	}

	private void Awake()
	{
		if (damageMaterial == null)
		{
			damageMaterial = damageText.fontSharedMaterial;
		}
	}

	private void OnEnable()
	{
		deathCounter = lifetime;
		UpdateFonts();
	}

	private void OnDisable()
	{
	}

	private void OnDestroy()
	{
		List<Material> materials = new List<Material>(loadedMaterials.Values);
		for (int i = 0; i < materials.Count; i++)
		{
			Resources.UnloadAsset(materials[i]);
		}
		loadedMaterials.Clear();
	}

	private void Update()
	{
		if (!(deathCounter > 0f))
		{
			return;
		}
		deathCounter -= Time.deltaTime;
		if (deathCounter <= 0f)
		{
			if (damage.activeSelf)
			{
				damageAnimator.Play("Default", 0, 0f);
			}
			if (luckyDuck.activeSelf)
			{
				luckyDuckAnimator.Play("Default", 0, 0f);
			}
			if (classBonus.activeSelf)
			{
				classBonusAnimator.Play("Default", 0, 0f);
			}
			ObjectPool.PoolObject(base.gameObject, false);
		}
	}

	private void UpdateFonts()
	{
		localizedDamageText.ForceInitFontProperties();
		localizedDamageText.UpdateFont();
		localizedClassWord.ForceInitFontProperties();
		localizedClassWord.UpdateFont();
	}

	public void Init(string text)
	{
		damageText.fontSharedMaterial = damageMaterial;
		damageText.text = text;
		damage.SetActive(true);
		luckyDuck.SetActive(false);
		classBonus.SetActive(false);
		particleSystem.gameObject.SetActive(false);
		UpdateFonts();
	}

	public void Init(HealResult healResult)
	{
		damageText.fontSharedMaterial = GetHealMaterial();
		damageText.text = (!healResult.full) ? healResult.amount.ToString() : Language.Get("FULL", "MENUS,GUI");
		damage.SetActive(true);
		luckyDuck.SetActive(false);
		classBonus.SetActive(false);
		particleSystem.gameObject.SetActive(false);
		UpdateFonts();
	}

	public void Init(DamageResult damageResult)
	{
		if (damageResult.luckBonusDamage < 1)
		{
			luckyDuck.SetActive(false);
			damage.SetActive(true);
			damageText.fontSharedMaterial = damageMaterial;
			damageText.text = damageResult.damage.ToString();
		}
		else
		{
			damage.SetActive(false);
			luckyDuck.SetActive(true);
			luckyDuckDamageText.text = (damageResult.luckBonusDamage + damageResult.damage).ToString();
		}
		if (damageResult.classBonusDamage < 1)
		{
			classBonus.SetActive(false);
			particleSystem.gameObject.SetActive(false);
		}
		else
		{
			classDamageText.fontSharedMaterial = GetDamageMaterial(damageResult.bonusClass);
			classWord.fontSharedMaterial = GetWordMaterial(damageResult.bonusClass);
			classDamageText.text = "+" + damageResult.classBonusDamage;
			classWord.text = GameManager.instance.gameSettings.GetRandomClassPhrase(damageResult.bonusClass);
			GFAudioManager.instance.PlayClipFromResources(GameManager.instance.gameSettings.GetRandomClassSound(damageResult.bonusClass), GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
			classBonus.SetActive(true);
			particleSystem.gameObject.SetActive(true);
		}
		UpdateFonts();
	}

	private Material GetHealMaterial()
	{
		if (!loadedMaterials.ContainsKey(healMaterialPath))
		{
			loadedMaterials.Add(healMaterialPath, Resources.Load<Material>(healMaterialPath));
		}
		return loadedMaterials[healMaterialPath];
	}

	private Material GetDamageMaterial(CharacterClass characterClass)
	{
		string key = damageMaterialPaths[characterClass];
		if (!loadedMaterials.ContainsKey(key))
		{
			loadedMaterials.Add(key, Resources.Load<Material>("Materials/Fonts/" + key));
		}
		return loadedMaterials[key];
	}

	private Material GetWordMaterial(CharacterClass characterClass)
	{
		string key = wordMaterialPaths[characterClass];
		if (!loadedMaterials.ContainsKey(key))
		{
			loadedMaterials.Add(key, Resources.Load<Material>("Materials/Fonts/" + key));
		}
		return loadedMaterials[key];
	}
}
