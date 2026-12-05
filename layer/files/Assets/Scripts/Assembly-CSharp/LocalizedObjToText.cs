using TMPro;
using UnityEngine;

// Port-only: method bodies translated from decompiled-clean (export left them empty).
public class LocalizedObjToText : LocalizedText
{
	public GameObject baseGameObject;

	public TextMeshPro textMeshNonEN;

	public GameObject activateObjectWithText;

	protected override void Awake()
	{
		base.Awake();
		textMesh = textMeshNonEN;
	}

	protected override void Start()
	{
		base.Start();
		if (TitleScreenController.instance != null)
		{
			TitleScreenController.instance.LanguageChanged += UpdateSprite;
		}
		UpdateSprite();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (TitleScreenController.instance != null)
		{
			TitleScreenController.instance.LanguageChanged -= UpdateSprite;
		}
	}

	private void UpdateSprite()
	{
		bool showBase = Language.CurrentLanguage() == LanguageCode.EN || (Language.CurrentLanguage() == LanguageCode.JA && key == "GO");
		baseGameObject.SetActive(showBase);
		textMesh.gameObject.SetActive(!showBase);
		activateObjectWithText.SetActive(!showBase);
	}
}
