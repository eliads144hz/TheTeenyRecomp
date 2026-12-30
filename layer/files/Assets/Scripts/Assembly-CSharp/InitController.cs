using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

// Partly translated from decompiled/InitController*.c. Methods still empty are marked "not translated".
public class InitController : MonoBehaviour
{
	public int targetFrameRate = 60;

	public bool multiTouchEnabled = true;

	public float durationLogos;

	public float durationLogoFadeIn;

	public float durationLogoFadeOut;

	public float durationBetweenLogos;

	public VideoPlayer videoPlayer;

	public CaptionsManager captionsManager;

	private bool isVideoDone;

	public GameObject splashImagesObj;

	public GameObject adsText;

	public bool displayAdsWarning;

	private bool videoError;

	private bool didTimeOut;

	private float timeStart;

	private void Awake()
	{
		timeStart = Time.time;
		adsText.SetActive(false);
		videoPlayer.loopPointReached += OnVideoEnd;
	}

	private void OnDestroy()
	{
		videoPlayer.loopPointReached -= OnVideoEnd;
	}

	private void OnVideoEnd(VideoPlayer vp)
	{
		isVideoDone = true;
	}

	private IEnumerator Start()
	{
		Language.Setup();
		// not translated yet: the tk2dSystem platform/scale setup.
		PortDisplaySettings.ApplyFps(); // port: the player's FPS choice (Display screen) instead of a fixed 60
		Screen.sleepTimeout = SleepTimeout.NeverSleep;
		Input.multiTouchEnabled = multiTouchEnabled;
		// Port-only: the binary set tk2dSystem.CurrentPlatform = GetScale() + "x" here; the port has always stayed on the 1x set (the shipped PC look).
		// Gráficos → Texturas → Alta loads the game's own 4x set instead (applies on the next start); Automático keeps 1x.
		if (PortGraphics.HighTextures) tk2dSystem.CurrentPlatform = PortGraphics.Scale(GetScale()) + "x";
		DOTween.Init();
		GameManager.instance.Init();
		yield return new WaitForEndOfFrame();

		if (PortFlags.SkipIntro)
		{
			// Port-only: development shortcut straight to the city, without the loader and intro videos.
			VideoHelper.justIntro = true;
			EnterCity();
			yield break;
		}
		if (VideoHelper.justIntro)
		{
			// Second pass, after the CNBanner scene: play the game intro and go to the city.
			StartCoroutine(PlayIntroVideo());
			yield break;
		}
		{
			// Publisher loader video; the player may skip it with a click after 3 s, and it gives up after 10 s.
			videoPlayer.url = Application.streamingAssetsPath + "/Videos/loader_cartoonnetwork.mp4";
			videoPlayer.Play();
			videoPlayer.gameObject.SetActive(true);
			while (!isVideoDone && !didTimeOut)
			{
				yield return null;
				float elapsed = Time.time - timeStart;
				if (videoPlayer.isPlaying && elapsed > 3f && (PortPointer.MouseDown() || PortKeys.ConfirmDown())) // Port-only: Enter/Space/pad A too (PortKeys.Confirm)
				{
					break;
				}
				if (elapsed > 10f && !videoPlayer.isPlaying)
				{
					didTimeOut = true;
				}
			}
			videoPlayer.Stop();
			isVideoDone = false;
			videoPlayer.gameObject.SetActive(false);
			yield return new WaitForSeconds(durationBetweenLogos);
		}
		// shortcut: the studio logo fades (tk2d sprites) and the TTG_cinematic_intro video are skipped
		// until tk2d is restored; translate the rest of InitController._Start_c__Iterator0.c then.

		if (displayAdsWarning)
		{
			adsText.SetActive(true);
			yield return new WaitForSeconds(2f);
		}
		adsText.SetActive(false);
		SceneManager.LoadScene("CNBanner");
		VideoHelper.justIntro = true;
	}

	// Translated from decompiled/InitController._PlayIntroVideo_c__Iterator1.c, with the parts below left out.
	private IEnumerator PlayIntroVideo()
	{
		videoPlayer.url = Application.streamingAssetsPath + "/Videos/TTG_cinematic_intro.mp4";
		videoPlayer.aspectRatio = VideoAspectRatio.FitOutside;
		videoPlayer.Play();
		yield return new WaitForEndOfFrame();
		videoPlayer.gameObject.SetActive(true);
		if (Language.CurrentLanguage() != LanguageCode.EN)
		{
			captionsManager.gameObject.SetActive(true);
			captionsManager.StartVideoCaption("IntroVideoCaptions");
		}
		while (!isVideoDone && !didTimeOut)
		{
			yield return null;
			float elapsed = Time.time - timeStart;
			if (!videoPlayer.isPlaying)
			{
				if (elapsed > 105f)
				{
					didTimeOut = true;
					break;
				}
				if (elapsed <= 5f)
				{
					continue;
				}
			}
			if ((PortPointer.MouseDown() || PortKeys.ConfirmDown())) // Port-only: Enter/Space/pad A too (PortKeys.Confirm)
			{
				break;
			}
		}
		videoPlayer.Stop();
		isVideoDone = false;
		// not translated yet: the portrait screen-orientation lock between the video and the city.
		EnterCity();
	}

	// The end of the original PlayIntroVideo, after the intro video and the orientation lock.
	private static void EnterCity()
	{
		TitleScreenController.shouldShowTitleScreen = true;
		CityController.fromInitScene = true;
		Player.instance.Init();
		SaveUtility.SetString("AFTER_BATTLE_CONVO", string.Empty, false);
		if (SaveUtility.GetInt("GAME_V104_PATCH_SPAWNNAMES") == 0)
		{
			SaveUtility.GameSaveData.DeleteIntKeyContaining("SPAWNER_");
			SaveUtility.SetInt("GAME_V104_PATCH_SPAWNNAMES", 1, true);
		}
		if (SaveUtility.GetInt("GAME_CHALLENGE_IN_PROGRESS") == 1)
		{
			SaveUtility.SetInt("GAME_CHALLENGE_CONSECUTIVE_WINS", 0, true);
		}
		LoadingScreenCover.LoadScene(GameManager.instance.gameSettings.citySceneName, true, "Init");
	}

	public static int GetScale(bool calculateScaleInEditor = false)
	{
		int pixels = Screen.width * Screen.height;
		if (pixels < 0x91000)
		{
			return 1;
		}
		return pixels < 0x232800 ? 2 : 4;
	}
}
