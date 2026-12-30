using System.Collections;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingScreenCover : MonoBehaviour
{
	private static bool showCover = true;

	public static bool isLoading;

	public static bool allowInit = true;

	public Animator animator;

	public AnimatorEventListener animatorEventListener;

	public Transform ttIcon;

	public AudioListener audioListener;

	public tk2dSpriteCollectionData spriteCollectionData;

	public static string prevScene { get; private set; }

	public static string nextScene { get; private set; }

	private void Reset()
	{
		animator = GetComponent<Animator>();
	}

	private void Awake()
	{
		if (animator == null)
		{
			animator = GetComponent<Animator>();
		}
		animator.gameObject.SetActive(showCover);
		Object.DontDestroyOnLoad(base.gameObject);
		portMyLoad = portLoads; // Port-only
		portMyScene = nextScene;

	}

	// Port-only (16:9): the cover art was drawn for a narrower screen. Once the centre has closed, put a still copy of the
	// whole closed screen (both plates, circles and TT) on each side; both vanish together when the centre opens.
	// The copies sit under Anim_GRP (its camera moves with it) under names the animator does not drive, so they stay still.
	private GameObject portSides;

	private void PortShowSides()
	{
		Transform plate = FindDeep(base.transform, "backplate_left");
		if (plate == null) return;
		Transform grp = plate.parent;
		float w = 2f * plate.GetComponent<tk2dSprite>().GetUntrimmedBounds().size.x; // each plate covers one half, from the centre out
		portSides = new GameObject("port_sides");
		portSides.layer = plate.gameObject.layer;
		portSides.transform.SetParent(grp, false);
		foreach (string n in new[] { "backplate_left", "backplate_right", "circle_left", "circle_right", "TT_sprite" })
		{
			Transform part = grp.Find(n);
			if (part == null) continue;
			foreach (float dir in new[] { -2f, -1f, 1f, 2f }) // Port-only (from TT2): two copies a side; one closed screen (~640 wide) stops short of the 21:9 and 32:9 edges
			{
				GameObject copy = Object.Instantiate(part.gameObject, portSides.transform, false);
				copy.name = n + "_port";
				copy.transform.localPosition = part.localPosition + new Vector3(dir * w, 0f, 0f);
				copy.transform.localRotation = part.localRotation;
				copy.transform.localScale = part.localScale;
			}
		}
	}

	private static Transform FindDeep(Transform t, string name)
	{
		if (t.name == name) return t;
		foreach (Transform c in t)
		{
			Transform r = FindDeep(c, name);
			if (r != null) return r;
		}
		return null;
	}

	[DebuggerHidden]
	private IEnumerator Start()
	{
		isLoading = true;
		allowInit = false;
		if (showCover)
		{
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_loadingscreen_intro", GFAudioManager.SFX_GROUP, string.Empty);
			while (animator.GetCurrentAnimatorStateInfo(0).IsName("intro") && animator.NormalizedTime() < 1f)
			{
				yield return null;
			}
			PortShowSides();
		}
		// not translated: Handheld activity indicator (start, Large style) is mobile-only
		TransitionScene.isDone = false;
		AsyncOperation loader = SceneManager.LoadSceneAsync("Transition");
		while (!loader.isDone)
		{
			yield return null;
		}
		while (!TransitionScene.isDone)
		{
			yield return null;
		}
		if (!TitleScreenController.shouldShowTitleScreen)
		{
			GFAudioManager.instance.UnloadAllPreloadedClips();
			if (CityModel.instance != null)
			{
				CityModel.instance.gameObject.SetActive(false);
			}
			Player.instance.Save();
		}
		loader = SceneManager.LoadSceneAsync(nextScene);
		loader.allowSceneActivation = false;
		while (loader.progress < 0.9f)
		{
			yield return null;
		}
		loader.allowSceneActivation = true;
		while (!loader.isDone)
		{
			yield return null;
		}
		isLoading = false;
		if (!showCover)
		{
			allowInit = true;
			PortFinish(); // Port-only: was prevScene = nextScene; nextScene = string.Empty;
			Object.Destroy(base.gameObject);
			yield break;
		}
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();
		// not translated: Handheld.StopActivityIndicator is mobile-only
		animator.Play("loop", 0, 0f);
		animatorEventListener.EventTriggered += HandleEventTriggered;
	}

	private void HandleEventTriggered(AnimationEvent evt)
	{
		string stringParameter = evt.stringParameter;
		if (stringParameter == null)
		{
			return;
		}
		if (stringParameter == "loopComplete")
		{
			StartCoroutine(DelayedOutro());
		}
		else if (stringParameter == "outroComplete")
		{
			animatorEventListener.EventTriggered -= HandleEventTriggered;
			// Port-only (1.5.5): when the next load started during this outro (shop exit, then straight into the Titan Tower),
			// clearing nextScene made the new cover load "" and stop with its TT sides up, and unloading the shared cover
			// textures blanked it. Leave both to the newer cover.
			bool newer = portMyLoad != portLoads;
			PortFinish(); // was prevScene = nextScene; nextScene = string.Empty;
			if (spriteCollectionData != null && !newer)
			{
				spriteCollectionData.UnloadTextures();
				spriteCollectionData.ResetPlatformData();
			}
			Object.Destroy(base.gameObject);
		}
	}

	[DebuggerHidden]
	private IEnumerator DelayedOutro()
	{
		animator.enabled = false;
		yield return Resources.UnloadUnusedAssets();
		allowInit = true;
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_loadingscreen_outro", GFAudioManager.SFX_GROUP, string.Empty);
		animator.enabled = true;
		if (portSides != null)
		{
			portSides.SetActive(false);
			PortMeasureOutro();
		}
		animator.Play("outro", 0, 0f);
	}

	// Port-only: the outro slides each plate 225 units, the phone's half width; on a wider screen they stopped
	// in plain view at the sides. Stretch the slide (not the art) so they leave the screen.
	private Transform[] portPlates;

	private float portOutroScale = 1f;

	private void PortMeasureOutro()
	{
		Transform left = FindDeep(base.transform, "backplate_left");
		Transform right = FindDeep(base.transform, "backplate_right");
		Camera cam = GetComponentInChildren<Camera>();
		if (left == null || right == null || cam == null) return;
		float centrePx = Mathf.Abs(cam.WorldToScreenPoint(left.parent.TransformPoint(225f, 0f, 0f)).x - cam.WorldToScreenPoint(left.parent.TransformPoint(-225f, 0f, 0f)).x);
		if (centrePx > 0f)
		{
			portPlates = new[] { left, right };
			portOutroScale = Mathf.Max(1f, 1.1f * Screen.width / centrePx);
		}
	}

	private void LateUpdate()
	{
		if (portPlates == null || portOutroScale <= 1f) return;
		foreach (Transform p in portPlates)
		{
			Vector3 lp = p.localPosition; // the animator rewrites it every frame, so this scales the current slide
			p.localPosition = new Vector3(lp.x * portOutroScale, lp.y, lp.z);
		}
	}

	// Port-only: counts LoadScene calls, so an older cover still finishing its outro knows a newer load took over.
	private static int portLoads;

	private int portMyLoad;

	private string portMyScene;

	private static bool portPrevGiven; // the newest LoadScene set prevScene itself

	// The original's prevScene = nextScene; nextScene = "", but with this cover's own target, and nextScene left alone
	// once a newer load set it (as if this outro had ended before that call).
	private void PortFinish()
	{
		if (portMyLoad == portLoads)
		{
			prevScene = portMyScene;
			nextScene = string.Empty;
		}
		else if (!portPrevGiven && !string.IsNullOrEmpty(nextScene)) // newer load already finished: keep its prevScene
		{
			prevScene = portMyScene;
		}
	}

	public static void LoadScene(string sceneName, bool showLoadingScreen = true, string previousScene = null)
	{
		portLoads++; // Port-only
		portPrevGiven = !string.IsNullOrEmpty(previousScene);
		showCover = showLoadingScreen;
		nextScene = sceneName;
		if (!string.IsNullOrEmpty(previousScene))
		{
			prevScene = previousScene;
		}
		ObjectPool.GetObjectFromResource("Prefabs/GUI/LoadingScreenCover");
	}

	public static void ReloadActiveScene(bool showLoadingScreen = true)
	{
		LoadScene(SceneManager.GetActiveScene().name, showLoadingScreen);
	}
}
