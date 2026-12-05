using System;
using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;

[Serializable]
[StructLayout((LayoutKind)0, Size = 80)]
public struct OverrideTextMeshSettings
{
	public LanguageCode language;

	public bool enableAutoSizing;

	public float minSize;

	public float maxSize;

	public FontStyles fontStyle;

	public Color fontColor;

	public bool overrideDilate;

	public float faceDilate;

	public bool overrideLineSpace;

	public float lineSpace;

	public bool overrideFaceColor;

	public Color faceColor;

	public bool overrideCharacterSpace;

	public float characterSpace;

	public OverrideTextMeshSettings(LanguageCode newLang, bool shouldEnableAutoSizing, float newMinSize, float newMaxSize, FontStyles newFontStyle, Color newColor, float newTextDilation, float newLineSpacing, float newOutlineThickness, Color newFaceColor, float newCharacterSpace)
	{
		language = LanguageCode.N;
		enableAutoSizing = false;
		minSize = 0f;
		maxSize = 0f;
		fontStyle = FontStyles.Normal;
		fontColor = default(Color);
		overrideDilate = false;
		faceDilate = 0f;
		overrideLineSpace = false;
		lineSpace = 0f;
		overrideFaceColor = false;
		faceColor = default(Color);
		overrideCharacterSpace = false;
		characterSpace = 0f;
	}
}
