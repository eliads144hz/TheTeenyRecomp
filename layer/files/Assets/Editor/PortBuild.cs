using System.Linq;
using UnityEditor;
using UnityEngine;

// Port-only: command-line builds. Dev adds line numbers to exception stack traces.
public static class PortBuild
{
	public static void Dev()
	{
		Brand();
		Build("../../build-dev/TeenyTitans.exe", BuildOptions.Development | BuildOptions.AllowDebugging);
	}

	public static void Release()
	{
		Brand();
		Build("../../build/TeenyTitans.exe", BuildOptions.None);
	}

	static void Build(string exe, BuildOptions options)
	{
		string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
		BuildPipeline.BuildPlayer(scenes, exe, BuildTarget.StandaloneWindows64, options);
	}

	// The game's icon (port-assets/game-icon.png) on the exe, taskbar and window instead of Unity's.
	// The "Made with Unity" splash is mandatory with a Personal license: keep it short, on black, with the
	// game's icon on top and Unity's logo small below it.
	static void Brand()
	{
		const string path = "Assets/PortAssets/game-icon.png";
		TextureImporter imp = (TextureImporter)AssetImporter.GetAtPath(path);
		if (imp != null && imp.textureType != TextureImporterType.Sprite)
		{
			imp.textureType = TextureImporterType.Sprite;
			imp.SaveAndReimport();
		}
		Texture2D icon = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
		Sprite logo = AssetDatabase.LoadAssetAtPath<Sprite>(path);
		if (icon != null)
		{
			PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Unknown, new[] { icon });
		}
		if (logo != null)
		{
			PlayerSettings.SplashScreen.logos = new[] { PlayerSettings.SplashScreenLogo.Create(2f, logo) };
		}
		PlayerSettings.SplashScreen.drawMode = PlayerSettings.SplashScreen.DrawMode.UnityLogoBelow;
		PlayerSettings.SplashScreen.backgroundColor = Color.black;
		PlayerSettings.SplashScreen.unityLogoStyle = PlayerSettings.SplashScreen.UnityLogoStyle.LightOnDark;
		PlayerSettings.SplashScreen.show = false; // ignored by Personal; takes effect on a Plus/Pro build
		PlayerSettings.displayResolutionDialog = ResolutionDialogSetting.Disabled;
	}
}
