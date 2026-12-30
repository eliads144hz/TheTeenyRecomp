using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;
using ArabicSupport;
using UnityEngine;

public static class Language
{
	public static string settingsAssetPath;

	private static LocalizationSettings _settings;

	private static List<string> availableLanguages;

	private static LanguageCode currentLanguage;

	private static Dictionary<string, Dictionary<string, string>> currentEntrySheets;

	public static LocalizationSettings settings
	{
		get
		{
			if (_settings == null)
			{
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(settingsAssetPath);
				_settings = (LocalizationSettings)Resources.Load("Languages/" + fileNameWithoutExtension, typeof(LocalizationSettings));
			}
			return _settings;
		}
	}

	static Language()
	{
		settingsAssetPath = "Assets/Localization/Resources/Languages/LocalizationSettings.asset";
		if (settings == null)
		{
			_settings = FirstInitController.instance.localizationSettings;
		}
		Setup();
	}

	public static void Setup()
	{
		LoadAvailableLanguages();
		bool useSystemLanguagePerDefault = settings.useSystemLanguagePerDefault;
		LanguageCode languageEnum = LocalizationSettings.GetLanguageEnum(settings.defaultLangCode);
		string @string = PlayerPrefs.GetString("M2H_lastLanguage", string.Empty);
		if (@string != string.Empty && availableLanguages.Contains(@string))
		{
			SwitchLanguage(@string);
			return;
		}
		// Port-only: the setup's "game starting language" (TeenyTitans_Data/lang.txt) takes the place of the system language.
		string chosen = Path.Combine(Application.dataPath, "lang.txt");
		if (File.Exists(chosen) && availableLanguages.Contains(File.ReadAllText(chosen).Trim()))
		{
			SwitchLanguage(File.ReadAllText(chosen).Trim());
			return;
		}
		LanguageCode code = languageEnum;
		if (useSystemLanguagePerDefault)
		{
			LanguageCode languageCode = LanguageNameToCode(Application.systemLanguage);
			if (languageCode == LanguageCode.N)
			{
				string twoLetterISOLanguageName = CultureInfo.CurrentCulture.TwoLetterISOLanguageName;
				languageCode = ((!(twoLetterISOLanguageName != "iv")) ? LanguageCode.N : LocalizationSettings.GetLanguageEnum(twoLetterISOLanguageName));
			}
			if (availableLanguages.Contains(languageCode + string.Empty))
			{
				code = languageCode;
			}
			else if (languageCode == LanguageCode.EN)
			{
				code = ((!availableLanguages.Contains(LanguageCode.EN_GB + string.Empty)) ? languageEnum : LanguageCode.EN_GB);
			}
			else if (languageCode == LanguageCode.PT)
			{
				code = ((!availableLanguages.Contains(LanguageCode.PT_BR + string.Empty)) ? languageEnum : LanguageCode.PT_BR);
			}
		}
		SwitchLanguage(code);
	}

	public static LanguageCode GetSystemLanguageCode()
	{
		LocalizationSettings.GetLanguageEnum(settings.defaultLangCode);
		LanguageCode languageCode = LanguageNameToCode(Application.systemLanguage);
		if (languageCode == LanguageCode.N)
		{
			string twoLetterISOLanguageName = CultureInfo.CurrentCulture.TwoLetterISOLanguageName;
			if (twoLetterISOLanguageName != "iv")
			{
				return LocalizationSettings.GetLanguageEnum(twoLetterISOLanguageName);
			}
			return LanguageCode.N;
		}
		return languageCode;
	}

	private static void LoadAvailableLanguages()
	{
		availableLanguages = new List<string>();
		if (settings.sheetTitles == null || settings.sheetTitles.Length <= 0)
		{
			Debug.Log("None available");
			return;
		}
		foreach (LanguageCode value in System.Enum.GetValues(typeof(LanguageCode)))
		{
			if (HasLanguageFile(value + string.Empty, settings.sheetTitles[0]))
			{
				availableLanguages.Add(value + string.Empty);
			}
		}
		Resources.UnloadUnusedAssets();
	}

	public static string[] GetLanguages()
	{
		return availableLanguages.ToArray();
	}

	public static bool SwitchLanguage(string langCode)
	{
		return SwitchLanguage(LocalizationSettings.GetLanguageEnum(langCode));
	}

	public static bool SwitchLanguage(LanguageCode code)
	{
		if (availableLanguages.Contains(code + string.Empty))
		{
			DoSwitch(code);
			return true;
		}
		Debug.LogError(string.Concat("Could not switch from language ", currentLanguage, " to ", code));
		if (currentLanguage == LanguageCode.N)
		{
			if (availableLanguages.Count > 0)
			{
				DoSwitch(LocalizationSettings.GetLanguageEnum(availableLanguages[0]));
				Debug.LogError(string.Concat("Switched to ", currentLanguage, " instead"));
			}
			else
			{
				Debug.LogError("Please verify that you have the file: Resources/Languages/" + code + string.Empty);
				Debug.Break();
			}
		}
		return false;
	}

	private static void DoSwitch(LanguageCode newLang)
	{
		PlayerPrefs.SetString("M2H_lastLanguage", newLang + string.Empty);
		currentLanguage = newLang;
		currentEntrySheets = new Dictionary<string, Dictionary<string, string>>();
		string[] sheetTitles = settings.sheetTitles;
		foreach (string text in sheetTitles)
		{
			currentEntrySheets[text] = new Dictionary<string, string>();
			string languageFileContents = GetLanguageFileContents(text);
			if (languageFileContents != string.Empty)
			{
				XmlReader xmlReader = XmlReader.Create(new StringReader(languageFileContents));
				while (xmlReader.ReadToFollowing("entry"))
				{
					xmlReader.MoveToFirstAttribute();
					string value = xmlReader.Value;
					xmlReader.MoveToElement();
					string s = xmlReader.ReadElementContentAsString().Trim();
					s = s.UnescapeXML();
					currentEntrySheets[text][value] = s;
				}
				((System.IDisposable)xmlReader).Dispose();
			}
		}
		LocalizedAsset[] array = (LocalizedAsset[])Object.FindObjectsOfType(typeof(LocalizedAsset));
		for (int j = 0; j < array.Length; j++)
		{
			LocalizedAsset.LocalizeAsset(array[j].localizeTarget);
		}
		SendMonoMessage("ChangedLanguage", currentLanguage);
	}

	public static Object GetAsset(string name)
	{
		return Resources.Load(string.Concat("Languages/Assets/", CurrentLanguage(), "/", name));
	}

	private static bool HasLanguageFile(string lang, string sheetTitle)
	{
		return (TextAsset)Resources.Load("Languages/" + lang + "_" + sheetTitle, typeof(TextAsset)) != null;
	}

	private static string GetLanguageFileContents(string sheetTitle)
	{
		TextAsset textAsset = (TextAsset)Resources.Load(string.Concat("Languages/", currentLanguage, "_", sheetTitle), typeof(TextAsset));
		if (textAsset != null)
		{
			return textAsset.text;
		}
		return string.Empty;
	}

	public static LanguageCode CurrentLanguage()
	{
		return currentLanguage;
	}

	public static string Get(string key)
	{
		return Get(key, settings.sheetTitles[0]);
	}

	public static string ReverseText(string input)
	{
		char[] array = input.ToCharArray();
		System.Array.Reverse(array);
		return new string(array);
	}

	public static void GetAllArabic()
	{
		string text = " ";
		SwitchLanguage(LanguageCode.AR);
		foreach (string key in currentEntrySheets["MENUS,GUI"].Keys)
		{
			text += ArabicFixer.Fix(ReverseText(currentEntrySheets["MENUS,GUI"][key]), false, false);
		}
		foreach (string key2 in currentEntrySheets["TUTORIALS"].Keys)
		{
			text += ArabicFixer.Fix(ReverseText(currentEntrySheets["TUTORIALS"][key2]), false, false);
		}
		foreach (string key3 in currentEntrySheets["ITEMS,ABILITIES,ACHIEVEMENTS"].Keys)
		{
			text += ArabicFixer.Fix(ReverseText(currentEntrySheets["ITEMS,ABILITIES,ACHIEVEMENTS"][key3]), false, false);
		}
		foreach (string key4 in currentEntrySheets["DIALOGUE TEXT"].Keys)
		{
			text += ArabicFixer.Fix(ReverseText(currentEntrySheets["DIALOGUE TEXT"][key4]), false, false);
		}
		Debug.Log(text);
	}

	public static string Get(string key, string sheetTitle)
	{
		if (currentEntrySheets == null || !currentEntrySheets.ContainsKey(sheetTitle))
		{
			Debug.LogError("The sheet with title \"" + sheetTitle + "\" does not exist!");
			return string.Empty;
		}
		if (currentEntrySheets[sheetTitle].ContainsKey(key))
		{
			if (currentEntrySheets[sheetTitle][key].Length == 0 && key.StartsWith("GAMELINK") && currentEntrySheets[sheetTitle].ContainsKey("PORT_" + key)) // Port-only: the game shipped the Game Link texts in English only
			{
				key = "PORT_" + key;
			}
			if (CurrentLanguage() == LanguageCode.AR)
			{
				return ArabicFixer.Fix(ReverseText(currentEntrySheets[sheetTitle][key]), false, false).ToUpper();
			}
			return currentEntrySheets[sheetTitle][key];
		}
		return "#!#" + key + "#!#";
	}

	private static bool ForceUppercase()
	{
		return CurrentLanguage() == LanguageCode.FR || CurrentLanguage() == LanguageCode.IT || CurrentLanguage() == LanguageCode.ES || CurrentLanguage() == LanguageCode.PT || CurrentLanguage() == LanguageCode.RU;
	}

	public static bool Has(string key)
	{
		return Has(key, settings.sheetTitles[0]);
	}

	public static bool Has(string key, string sheetTitle)
	{
		if (currentEntrySheets == null || !currentEntrySheets.ContainsKey(sheetTitle))
		{
			return false;
		}
		return currentEntrySheets[sheetTitle].ContainsKey(key);
	}

	private static void SendMonoMessage(string methodString, params object[] parameters)
	{
		if (parameters != null && parameters.Length > 1)
		{
			Debug.LogError("We cannot pass more than one argument currently!");
		}
		GameObject[] array = (GameObject[])Object.FindObjectsOfType(typeof(GameObject));
		foreach (GameObject gameObject in array)
		{
			if ((bool)gameObject && gameObject.transform.parent == null)
			{
				if (parameters != null && parameters.Length == 1)
				{
					gameObject.gameObject.BroadcastMessage(methodString, parameters[0], SendMessageOptions.DontRequireReceiver);
				}
				else
				{
					gameObject.gameObject.BroadcastMessage(methodString, SendMessageOptions.DontRequireReceiver);
				}
			}
		}
	}

	public static LanguageCode LanguageNameToCode(SystemLanguage name)
	{
		if (name == SystemLanguage.Afrikaans) return LanguageCode.AF;
		if (name == SystemLanguage.Arabic) return LanguageCode.AR;
		if (name == SystemLanguage.Basque) return LanguageCode.BA;
		if (name == SystemLanguage.Belarusian) return LanguageCode.BE;
		if (name == SystemLanguage.Bulgarian) return LanguageCode.BG;
		if (name == SystemLanguage.Catalan) return LanguageCode.CA;
		if (name == SystemLanguage.Chinese) return LanguageCode.ZH;
		if (name == SystemLanguage.Czech) return LanguageCode.CS;
		if (name == SystemLanguage.Danish) return LanguageCode.DA;
		if (name == SystemLanguage.Dutch) return LanguageCode.NL;
		if (name == SystemLanguage.English) return LanguageCode.EN;
		if (name == SystemLanguage.Estonian) return LanguageCode.ET;
		if (name == SystemLanguage.Faroese) return LanguageCode.FA;
		if (name == SystemLanguage.Finnish) return LanguageCode.FI;
		if (name == SystemLanguage.French) return LanguageCode.FR;
		if (name == SystemLanguage.German) return LanguageCode.DE;
		if (name == SystemLanguage.Greek) return LanguageCode.EL;
		if (name == SystemLanguage.Hebrew) return LanguageCode.HE;
		if (name == SystemLanguage.Hungarian) return LanguageCode.HU;
		if (name == SystemLanguage.Icelandic) return LanguageCode.IS;
		if (name == SystemLanguage.Indonesian) return LanguageCode.ID;
		if (name == SystemLanguage.Italian) return LanguageCode.IT;
		if (name == SystemLanguage.Japanese) return LanguageCode.JA;
		if (name == SystemLanguage.Korean) return LanguageCode.KO;
		if (name == SystemLanguage.Latvian) return LanguageCode.LA;
		if (name == SystemLanguage.Lithuanian) return LanguageCode.LT;
		if (name == SystemLanguage.Norwegian) return LanguageCode.NO;
		if (name == SystemLanguage.Polish) return LanguageCode.PL;
		if (name == SystemLanguage.Portuguese) return LanguageCode.PT;
		if (name == SystemLanguage.Romanian) return LanguageCode.RO;
		if (name == SystemLanguage.Russian) return LanguageCode.RU;
		if (name == SystemLanguage.SerboCroatian) return LanguageCode.SH;
		if (name == SystemLanguage.Slovak) return LanguageCode.SK;
		if (name == SystemLanguage.Slovenian) return LanguageCode.SL;
		if (name == SystemLanguage.Spanish) return LanguageCode.ES;
		if (name == SystemLanguage.Swedish) return LanguageCode.SW;
		if (name == SystemLanguage.Thai) return LanguageCode.TH;
		if (name == SystemLanguage.Turkish) return LanguageCode.TR;
		if (name == SystemLanguage.Ukrainian) return LanguageCode.UK;
		if (name == SystemLanguage.Vietnamese) return LanguageCode.VI;
		return LanguageCode.N;
	}
}
