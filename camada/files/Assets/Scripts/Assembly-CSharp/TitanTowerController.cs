using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using DG.Tweening;
using TouchScript.Debugging;
using UnityEngine;

public class TitanTowerController : MonoBehaviour
{
	public const string TOP_MENU = "topMenu";

	public const string GAME_LINK = "gameLink";

	public const string CHARACTER_SELECT = "characterSelect";

	public const string CHARACTER_VIEW = "characterView";

	public const string THE_LIBRARY = "theLibrary";

	public const string THE_LIBRARY_CHARACTER_VIEW = "theLibraryCharacterView";

	public const string AWARDS_VIEW = "awardsView";

	public const string COMBINE_SCREEN = "combineScreen";

	public const string MOD_CHIP_SCREEN = "modChipScreen";

	public static bool fromChallengeScene;

	public TouchDebugger touchDebugger;

	public tk2dSprite backgroundSprite;

	public GameObject topMenu;

	public Animator topMenuAnimator;

	public tk2dUIItem toyboxButton;

	public tk2dUIItem libraryButton;

	public tk2dUIItem awardsButton;

	public CharacterSelect characterSelect;

	public CharacterView characterView;

	public TheLibrary theLibrary;

	public TheLibraryCharacterView theLibraryCharacterView;

	public AwardsView awardsView;

	public CombineScreen combineScreen;

	public ModChipScreen modChipScreen;

	public MySquad mySquad;

	public tk2dUIItem exitButton;

	public GameObject achievementsButton;

	public ModelViewer modelViewer;

	public ModelViewerCamera modelViewerCamera;

	public tk2dCamera guiCamera2;

	public tk2dCamera guiCamera3;

	public tk2dCamera guiCamera4;

	public AudioSource viewerTheme;

	public float speed;

	public float gravity;

	public float rotationSpeed;

	public float lengthMultiplier;

	private string curPage;

	private string prevPage;

	private List<string> prevPages;

	private Vector3 prevModelRotation;

	public GameObject gameLinkCanvas;

	public GameLinkMenu gameLinkMenu;

	private bool startedExitToCity;

	private static TitanTowerController _instance;

	private static Dictionary<string, int> _showPageSwitch;

	private static Dictionary<string, int> _showPageNameSwitch;

	public static TitanTowerController instance
	{
		get
		{
			return _instance;
		}
	}

	private void Awake()
	{
		_instance = this;
		gameLinkCanvas.SetActive(false);
		if (touchDebugger == null)
		{
			touchDebugger = Object.FindObjectOfType<TouchDebugger>();
		}
		viewerTheme.Stop();
		curPage = "topMenu";
		prevPages = new List<string>();
		if (!mySquad.gameObject.activeSelf)
		{
			mySquad.gameObject.SetActive(true);
		}
		if (Application.platform != RuntimePlatform.IPhonePlayer && !Application.isEditor)
		{
			achievementsButton.SetActive(false);
		}
		PortFitLandscape(); // Port-only
	}

	// Port-only: the scene is laid out for a 384x512 portrait phone. On a landscape screen the background camera (Fill)
	// zooms ~5x, so the beam column behind the menus spreads to the screen sides as two cyan bands. Show the background at
	// the GUI scale (FitVisible, like TournamentController) and scale the tower art up to cover the width instead; the page
	// masks beside the portrait/chip panels only covered the phone width, so widen them outward (mesh only, not the collider).
	private void PortFitLandscape()
	{
		if (Screen.width <= Screen.height)
		{
			return;
		}
		tk2dCamera cam = backgroundSprite.GetComponentInParent<tk2dCamera>();
		if (cam != null)
		{
			foreach (tk2dCameraResolutionOverride o in cam.resolutionOverride)
			{
				if (o.autoScaleMode == tk2dCameraResolutionOverride.AutoScaleMode.Fill)
				{
					o.autoScaleMode = tk2dCameraResolutionOverride.AutoScaleMode.FitVisible;
				}
			}
			cam.UpdateCameraMatrix();
			float cover = cam.ScreenExtents.width * 1.02f / backgroundSprite.GetCurrentSpriteDef().GetUntrimmedBounds().size.x;
			if (cover > 1f)
			{
				backgroundSprite.scale = new Vector3(cover, cover, 1f);
			}
		}
		foreach (tk2dUIMask mask in Resources.FindObjectsOfTypeAll<tk2dUIMask>())
		{
			if (!mask.gameObject.scene.IsValid() || (mask.name != "LeftMask" && mask.name != "RightMask"))
			{
				continue;
			}
			const float extra = 600f;
			float side = (mask.name == "LeftMask") ? -1f : 1f;
			GameObject copy = Object.Instantiate(mask.gameObject, mask.transform.parent);
			copy.name = mask.name + "Port";
			Object.DestroyImmediate(copy.GetComponent<BoxCollider>()); // the copy must not block taps beside the panel
			tk2dUIMask wide = copy.GetComponent<tk2dUIMask>();
			wide.createBoxCollider = false;
			wide.size = new Vector2(extra, mask.size.y);
			copy.transform.localPosition = mask.transform.localPosition + new Vector3(side * (mask.size.x + extra) * 0.5f, 0f, 0f);
			copy.transform.localRotation = mask.transform.localRotation;
			copy.transform.localScale = mask.transform.localScale;
			wide.Build();
		}
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	[DebuggerHidden]
	private IEnumerator Start()
	{
		mySquad.gameObject.SetActive(false);
		while (!LoadingScreenCover.allowInit)
		{
			yield return null;
		}
		viewerTheme.Play();
		if (touchDebugger != null)
		{
			touchDebugger.gameObject.SetActive(false);
		}
		characterSelect.Init(Player.instance);
		characterSelect.pageController.CharacterSelected += HandleCharacterSelected;
		theLibrary.Init(Player.instance);
		theLibrary.pageController.CharacterDefinitionSelected += HandleCharacterDefinitionSelected;
		mySquad.Init(Player.instance, false, false);
		mySquad.CharacterSelected += HandleCharacterSelected;
		combineScreen.Init(Player.instance);
		characterView.CharacterChanged += HandleCharacterChanged;
		characterView.viewInLibraryButton.OnClick += HandleOnViewInLibraryClick;
		characterView.modChipButton.uiItem.OnClick += HandleModChipButtonClick;
		characterView.modChipSlot.uiItem.OnClick += HandleModChipButtonClick;
		modChipScreen.Init(Player.instance, null);
		modChipScreen.lowerLeftAnchor.ForceUpdateTransform();
		modChipScreen.lowerCenterAnchor.ForceUpdateTransform();
		modChipScreen.lowerRightAnchor.ForceUpdateTransform();
		awardsView.SetModelViewerDefaultPos(modelViewer.transform.position);
		SwipeManager.instance.SwipeOccurred += HandleSwipeOccurred;
		yield return new WaitForSeconds(1f);
		gameLinkCanvas.SetActive(true);
		if (System.Environment.GetEnvironmentVariable("PORT_SHINY") != null) { yield return new WaitForSeconds(3f); Character pc = Player.instance.activeParty[int.Parse(System.Environment.GetEnvironmentVariable("PORT_SHINY"))]; HandleCharacterSelected(pc); yield return new WaitForSeconds(3f); combineScreen.character = pc; ShowPage("combineScreen"); } // PORTDEBUG-TEMP (Silkie): env PORT_SHINY=<party index> opens that figure's Silkie screen
	}

	private void HandleSwipeOccurred(SwipeResult swipeResult)
	{
		Vector2 end = swipeResult.end;
		Vector2 start = swipeResult.start;
		float angle = Mathf.Atan2(end.y - start.y, end.x - start.x) * 57.29578f;
		if (angle < 60f || angle > 120f)
		{
			return;
		}
		Camera camera = GUICamera.instance.camera;
		Vector2 point = camera.ScreenToWorldPoint((Vector2)swipeResult.start);
		Collider2D[] hits = Physics2D.OverlapPointAll(point, 1 << LayerMask.NameToLayer("UI"));
		if (hits.Length <= 0)
		{
			return;
		}
		MySquadSlot slot = null;
		for (int i = 0; i < hits.Length; i++)
		{
			slot = hits[i].GetComponent<MySquadSlot>();
			if (slot != null)
			{
				break;
			}
		}
		if (slot != null && slot.uiItem.enabled && slot.character != null && Player.instance.activeParty.Count > 1)
		{
			TossPortrait(slot, swipeResult.direction, swipeResult.length);
			Player.instance.RemoveFromParty(slot.character);
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_tower_unequipchar", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
	}

	private void TossPortrait(MySquadSlot slot, Vector2 direction, float length)
	{
		MySquadSlot copy = Object.Instantiate(slot);
		copy.backingSprite.gameObject.SetActive(false);
		copy.transform.position = slot.transform.position;
		copy.gameObject.SetLayerRecursively(LayerMask.NameToLayer("UI4"));
		TossAway tossAway = copy.gameObject.AddComponent<TossAway>();
		tossAway.gravity = gravity;
		tossAway.xSpeed = lengthMultiplier * direction.x * speed * length;
		tossAway.ySpeed = lengthMultiplier * direction.y * speed * length;
		tossAway.rotationRate = direction.x * rotationSpeed;
		tossAway.killZone = -500f;
	}

	private void OnEnable()
	{
		toyboxButton.OnClickUIItem += HandleOnTopMenuClick;
		libraryButton.OnClickUIItem += HandleOnTopMenuClick;
		awardsButton.OnClickUIItem += HandleOnTopMenuClick;
		exitButton.OnClick += HandleOnExitClick;
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_tower_firstbuttonsappear", GFAudioManager.SFX_GROUP, string.Empty);
	}

	private void OnDisable()
	{
		toyboxButton.OnClickUIItem -= HandleOnTopMenuClick;
		libraryButton.OnClickUIItem -= HandleOnTopMenuClick;
		awardsButton.OnClickUIItem -= HandleOnTopMenuClick;
		exitButton.OnClick -= HandleOnExitClick;
	}

	public void ShowPage(string pageName, bool isBack = false)
	{
		if (curPage == pageName)
		{
			return;
		}
		if (!isBack)
		{
			prevPages.Add(curPage);
		}
		string text = curPage;
		if (text != null)
		{
			if (_showPageSwitch == null)
			{
				Dictionary<string, int> dictionary = new Dictionary<string, int>(8);
				dictionary.Add("topMenu", 0);
				dictionary.Add("characterSelect", 1);
				dictionary.Add("characterView", 2);
				dictionary.Add("theLibrary", 3);
				dictionary.Add("theLibraryCharacterView", 4);
				dictionary.Add("awardsView", 5);
				dictionary.Add("combineScreen", 6);
				dictionary.Add("modChipScreen", 7);
				_showPageSwitch = dictionary;
			}
			int num;
			if (_showPageSwitch.TryGetValue(text, out num))
			{
				switch (num)
				{
				case 0:
					topMenu.SetActive(false);
					break;
				case 1:
					characterSelect.gameObject.SetActive(false);
					break;
				case 2:
					characterView.gameObject.SetActive(false);
					if (pageName.Equals("characterSelect"))
					{
						characterView.Init(null, null, null);
					}
					break;
				case 3:
					theLibrary.gameObject.SetActive(false);
					break;
				case 4:
					theLibraryCharacterView.gameObject.SetActive(false);
					break;
				case 5:
					awardsView.gameObject.SetActive(false);
					break;
				case 6:
					combineScreen.gameObject.SetActive(false);
					break;
				case 7:
					modChipScreen.gameObject.SetActive(false);
					break;
				}
			}
		}
		ShowPageName(pageName);
		prevPage = curPage;
		curPage = pageName;
	}

	public void HideAllPages()
	{
		topMenu.SetActive(false);
		characterSelect.gameObject.SetActive(false);
		characterView.gameObject.SetActive(false);
		theLibrary.gameObject.SetActive(false);
		theLibraryCharacterView.gameObject.SetActive(false);
		combineScreen.gameObject.SetActive(false);
		modChipScreen.gameObject.SetActive(false);
		awardsView.gameObject.SetActive(false);
		gameLinkCanvas.SetActive(false);
	}

	// The binary repeats these three tweens inline with one getter/setter lambda pair per case (<ShowPageName>m__0..m__1D).
	private void TweenBackground(Vector3 scale, float y, Color color)
	{
		DOTween.To(() => backgroundSprite.transform.parent.localScale, delegate(Vector3 x)
		{
			backgroundSprite.transform.parent.localScale = x;
		}, scale, 0.25f).SetEase(Ease.OutSine);
		backgroundSprite.transform.parent.DOLocalMoveY(y, 0.25f).SetEase(Ease.OutSine);
		DOTween.To(() => backgroundSprite.color, delegate(Color x)
		{
			backgroundSprite.color = x;
		}, color, 0.35f).SetEase(Ease.InOutSine);
	}

	public void ShowPageName(string pageName, bool animate = true)
	{
		if (pageName == null)
		{
			return;
		}
		if (_showPageNameSwitch == null)
		{
			Dictionary<string, int> dictionary = new Dictionary<string, int>(9);
			dictionary.Add("gameLink", 0);
			dictionary.Add("topMenu", 1);
			dictionary.Add("characterSelect", 2);
			dictionary.Add("characterView", 3);
			dictionary.Add("theLibrary", 4);
			dictionary.Add("theLibraryCharacterView", 5);
			dictionary.Add("awardsView", 6);
			dictionary.Add("combineScreen", 7);
			dictionary.Add("modChipScreen", 8);
			_showPageNameSwitch = dictionary;
		}
		int num;
		if (!_showPageNameSwitch.TryGetValue(pageName, out num))
		{
			return;
		}
		switch (num)
		{
		case 0:
			gameLinkCanvas.SetActive(false);
			topMenu.SetActive(false);
			modelViewer.gameObject.SetActive(false);
			mySquad.gameObject.SetActive(false);
			gameLinkMenu.gameObject.SetActive(true);
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_tower_firstbuttonsappear", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
			if (animate)
			{
				TweenBackground(new Vector3(1f, 1f, 1f), 0f, Color.white);
			}
			break;
		case 1:
			gameLinkMenu.gameObject.SetActive(false);
			gameLinkCanvas.SetActive(true);
			topMenu.SetActive(true);
			modelViewer.gameObject.SetActive(false);
			mySquad.gameObject.SetActive(false);
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_tower_firstbuttonsappear", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
			gameLinkCanvas.SetActive(true);
			if (animate)
			{
				TweenBackground(new Vector3(1f, 1f, 1f), 0f, Color.white);
			}
			break;
		case 2:
			gameLinkCanvas.SetActive(false);
			characterSelect.timeEnabled = Time.unscaledTime;
			characterSelect.gameObject.SetActive(true);
			mySquad.gameObject.SetActive(true);
			modelViewer.gameObject.SetActive(false);
			if (animate)
			{
				TweenBackground(new Vector3(1f, 1f, 1f), 0f, Color.white);
			}
			break;
		case 3:
			gameLinkCanvas.SetActive(false);
			characterView.gameObject.SetActive(true);
			mySquad.gameObject.SetActive(true);
			modelViewer.gameObject.SetActive(true);
			if (animate)
			{
				TweenBackground(new Vector3(1.25f, 1.25f, 1f), -90f, Color.white);
			}
			DOTween.Kill(modelViewer.transform);
			DOTween.Kill(modelViewerCamera.transform);
			if (!curPage.Equals("modChipScreen") && !curPage.Equals("theLibraryCharacterView") && !curPage.Equals("combineScreen") && !curPage.Equals("gameLink"))
			{
				modelViewer.transform.localPosition = new Vector3(-0.9f, 0.135f, 1.15f);
				modelViewer.transform.localRotation = Quaternion.identity;
				modelViewer.autoRotate = true;
				modelViewerCamera.transform.position = new Vector3(0f, 0f, -3.5f);
				break;
			}
			modelViewer.transform.DOLocalMove(new Vector3(-0.9f, 0.135f, 1.15f), 0.25f).SetEase(Ease.OutSine);
			modelViewer.transform.DOLocalRotate(prevModelRotation, 0.25f).SetEase(Ease.OutSine).OnComplete(delegate
			{
				modelViewer.autoRotate = true;
			});
			modelViewerCamera.transform.DOMove(new Vector3(0f, 0f, -3.5f), 0.25f).SetEase(Ease.OutSine);
			characterView.MoveFigureToCharViewPos();
			break;
		case 4:
			gameLinkCanvas.SetActive(false);
			theLibrary.timeEnabled = Time.unscaledTime;
			theLibrary.gameObject.SetActive(true);
			mySquad.gameObject.SetActive(false);
			modelViewer.gameObject.SetActive(false);
			if (animate)
			{
				TweenBackground(new Vector3(1f, 1f, 1f), 0f, new Color(0.5f, 0.5f, 0.5f));
			}
			break;
		case 5:
			gameLinkCanvas.SetActive(false);
			theLibraryCharacterView.gameObject.SetActive(true);
			mySquad.gameObject.SetActive(false);
			modelViewer.gameObject.SetActive(true);
			if (animate)
			{
				TweenBackground(new Vector3(1f, 1f, 1f), 0f, new Color(0.5f, 0.5f, 0.5f));
			}
			DOTween.Kill(modelViewer.transform);
			DOTween.Kill(modelViewerCamera.transform);
			if (curPage.Equals("characterView"))
			{
				prevModelRotation = modelViewer.transform.localRotation.eulerAngles;
				modelViewer.transform.DOMove(Vector3.zero, 0.25f).SetEase(Ease.OutSine);
				modelViewer.transform.DOLocalRotate(new Vector3(352f, 0f, 0f), 0.25f).SetEase(Ease.OutSine);
				modelViewerCamera.transform.DOMove(new Vector3(0f, -0.6f, -4.18f), 0.25f).SetEase(Ease.OutSine).OnComplete(delegate
				{
					modelViewerCamera.enabled = true;
				});
				characterView.MoveFigureToLibraryPos();
			}
			else
			{
				modelViewer.transform.position = Vector3.zero;
				modelViewer.transform.localRotation = Quaternion.Euler(352f, 0f, 0f);
				modelViewerCamera.enabled = true;
			}
			break;
		case 6:
			gameLinkCanvas.SetActive(false);
			awardsView.gameObject.SetActive(true);
			mySquad.gameObject.SetActive(false);
			modelViewer.gameObject.SetActive(true);
			if (animate)
			{
				TweenBackground(new Vector3(1f, 1f, 1f), 0f, new Color(0.5f, 0.5f, 0.5f));
			}
			DOTween.Kill(modelViewer.transform);
			DOTween.Kill(modelViewerCamera.transform);
			modelViewer.transform.position = Vector3.zero;
			modelViewer.transform.localRotation = Quaternion.Euler(352f, 0f, 0f);
			modelViewerCamera.enabled = true;
			awardsView.Init(-1);
			break;
		case 7:
		{
			gameLinkCanvas.SetActive(false);
			combineScreen.timeEnabled = Time.unscaledTime;
			combineScreen.gameObject.SetActive(true);
			mySquad.gameObject.SetActive(false);
			topMenu.SetActive(false);
			modelViewer.gameObject.SetActive(true);
			DOTween.Kill(modelViewer.transform);
			DOTween.Kill(modelViewerCamera.transform);
			Camera cameraForLayer = CameraUtility.GetCameraForLayer(1 << combineScreen.feedButton.gameObject.layer);
			Vector3 screenPoint = cameraForLayer.WorldToScreenPoint(combineScreen.modelTargetPosition.position);
			Plane plane = new Plane(Vector3.back, new Vector3(0f, 0f, 3.93f));
			Ray ray = modelViewerCamera.camera.ScreenPointToRay(screenPoint);
			float enter;
			plane.Raycast(ray, out enter);
			Vector3 point = ray.GetPoint(enter);
			if (curPage.Equals("characterView"))
			{
				prevModelRotation = modelViewer.transform.localRotation.eulerAngles;
				modelViewer.autoRotate = false;
				modelViewer.transform.DOMove(point, 0.25f).SetEase(Ease.OutSine);
				modelViewer.transform.DOLocalRotate(new Vector3(339f, 0f, 0f), 0.25f).SetEase(Ease.OutSine);
			}
			else
			{
				modelViewer.autoRotate = false;
				modelViewer.transform.position = point;
				modelViewer.transform.localRotation = Quaternion.Euler(339f, 0f, 0f);
			}
			break;
		}
		case 8:
			gameLinkCanvas.SetActive(false);
			modChipScreen.gameObject.SetActive(true);
			mySquad.gameObject.SetActive(false);
			modelViewer.gameObject.SetActive(true);
			if (animate)
			{
				DOTween.Kill(modelViewer.transform);
				modelViewer.autoRotate = false;
				modelViewer.transform.DOLocalMove(new Vector3(0f, 0.75f, 1.15f), 0.25f).SetEase(Ease.OutSine);
				modelViewer.transform.DOLocalRotate(new Vector3(90f, 0f, 0f), 0.25f).SetEase(Ease.OutSine);
			}
			prevModelRotation = modelViewer.transform.localRotation.eulerAngles;
			break;
		}
	}

	public void ShowGameLinkMenu()
	{
		gameLinkMenu.Init(Player.instance);
		ShowPage("gameLink");
	}

	private void HandleCharacterSelected(Character character)
	{
		characterView.Init(character, characterSelect.pageController.filteredCharacters, Player.instance);
		ShowPage("characterView");
	}

	private void HandleCharacterChanged(Character character)
	{
		if (character != null)
		{
			character.isViewed = true;
		}
		combineScreen.character = character;
		modChipScreen.Init(modChipScreen.player, character);
	}

	private void HandleCharacterDefinitionSelected(CharacterDefinition character)
	{
		theLibraryCharacterView.Init(character, TheLibraryCharacterView.ViewType.Regular);
		ShowPage("theLibraryCharacterView");
	}

	private void HandleOnTopMenuClick(tk2dUIItem button)
	{
		string pageName;
		if (button == toyboxButton)
		{
			pageName = "characterSelect";
		}
		else if (button == libraryButton)
		{
			pageName = "theLibrary";
		}
		else
		{
			pageName = "awardsView";
		}
		ShowPage(pageName);
	}

	private void HandleOnViewInLibraryClick()
	{
		theLibraryCharacterView.Init(characterView.character.characterDefinition, TheLibraryCharacterView.ViewType.FromCharacterView);
		ShowPage("theLibraryCharacterView");
	}

	private void HandleModChipButtonClick()
	{
		if (characterView.character.modChipUnlocked)
		{
			ShowPage("modChipScreen");
		}
	}

	private void HandleCombineScreenClick()
	{
		ShowPage("combineScreen");
	}

	private void HandleOnExitClick()
	{
		if (prevPages.Count != 0)
		{
			ShowPage(prevPages.Pop(), true);
			return;
		}
		if (startedExitToCity)
		{
			return;
		}
		gameLinkCanvas.SetActive(false);
		startedExitToCity = true;
		Player.instance.Save();
		string sceneName;
		if (!fromChallengeScene)
		{
			sceneName = GameManager.instance.gameSettings.citySceneName;
		}
		else
		{
			fromChallengeScene = false;
			sceneName = "Challenge";
		}
		LoadingScreenCover.LoadScene(sceneName, true, null);
	}

	public void HandleAchievementsClicked()
	{
	}
}
