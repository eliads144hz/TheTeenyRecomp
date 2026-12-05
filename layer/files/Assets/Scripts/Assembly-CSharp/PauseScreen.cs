using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class PauseScreen : MonoBehaviour
{
	private Action HomeClicked__BackingField;

	private Action PlayClicked__BackingField;

	private Action ClassChartClicked__BackingField;

	private Action TitleClicked__BackingField;

	public tk2dSprite blackFade;

	public tk2dUIItem homeButton;

	public tk2dUIItem playButton;

	public tk2dUIItem classChartButton;

	public tk2dUIItem titleButton;

	public SimpleTextButton killPlayerButton;

	public SimpleTextButton killEnemyButton;

	public SimpleTextButton playerVictoryButton;

	public SimpleTextButton enemyVictoryButton;

	public SimpleTextButton playerAIToggleButton;

	public SimpleTextButton enemyAIToggleButton;

	public SimpleTextButton debugToggleButton;

	public GameObject increaseTimeOfDayButton;

	public bool showDebugButtonsAtStart;

	public List<GameObject> debugButtons;

	public float buttonSpacing = 102f;

	public MenuScreen extraMenuItems;

	private bool usedButton;

	private tk2dSprite[] titleButtonSprites;

	[SerializeField]
	private bool _showHomeButton = true;

	[SerializeField]
	private bool _showPlayButton = true;

	[SerializeField]
	private bool _showClassChartButton = true;

	[SerializeField]
	private bool _showTitleButton;

	private bool _allowTitleButtonUse = true;

	public bool showHomeButton
	{
		get
		{
			return _showHomeButton;
		}
		set
		{
			if (_showHomeButton != value)
			{
				_showHomeButton = value;
				RefreshButtons();
			}
		}
	}

	public bool showPlayButton
	{
		get
		{
			return _showPlayButton;
		}
		set
		{
			if (_showPlayButton != value)
			{
				_showPlayButton = value;
				RefreshButtons();
			}
		}
	}

	public bool showClassChartButton
	{
		get
		{
			return _showClassChartButton;
		}
		set
		{
			if (_showClassChartButton != value)
			{
				_showClassChartButton = value;
				RefreshButtons();
			}
		}
	}

	public bool showTitleButton
	{
		get
		{
			return _showTitleButton;
		}
		set
		{
			if (_showTitleButton != value)
			{
				_showTitleButton = value;
				RefreshButtons();
			}
		}
	}

	public bool allowTitleButtonUse
	{
		get
		{
			return _allowTitleButtonUse;
		}
	}

	public event Action HomeClicked
	{
		add
		{
			HomeClicked__BackingField = (Action)Delegate.Combine(HomeClicked__BackingField, value);
		}
		remove
		{
			HomeClicked__BackingField = (Action)Delegate.Remove(HomeClicked__BackingField, value);
		}
	}

	public event Action PlayClicked
	{
		add
		{
			PlayClicked__BackingField = (Action)Delegate.Combine(PlayClicked__BackingField, value);
		}
		remove
		{
			PlayClicked__BackingField = (Action)Delegate.Remove(PlayClicked__BackingField, value);
		}
	}

	public event Action ClassChartClicked
	{
		add
		{
			ClassChartClicked__BackingField = (Action)Delegate.Combine(ClassChartClicked__BackingField, value);
		}
		remove
		{
			ClassChartClicked__BackingField = (Action)Delegate.Remove(ClassChartClicked__BackingField, value);
		}
	}

	public event Action TitleClicked
	{
		add
		{
			TitleClicked__BackingField = (Action)Delegate.Combine(TitleClicked__BackingField, value);
		}
		remove
		{
			TitleClicked__BackingField = (Action)Delegate.Remove(TitleClicked__BackingField, value);
		}
	}

	private void Awake()
	{
		if (!_showHomeButton)
		{
			homeButton.gameObject.SetActive(false);
		}
		if (!_showPlayButton)
		{
			playButton.gameObject.SetActive(false);
		}
		if (!_showClassChartButton)
		{
			classChartButton.gameObject.SetActive(false);
		}
		if (!_showTitleButton && titleButton != null)
		{
			titleButton.gameObject.SetActive(false);
		}
		int count = debugButtons.Count;
		for (int i = 0; i < count; i++)
		{
			debugButtons[i].SetActive(showDebugButtonsAtStart);
		}
	}

	// Port-only: PC quit button left of play: a copy of HomeButton (same purple backing, scale and color) with the game's own X icon. Saves, then quits.
	private tk2dUIItem portQuitButton;

	private void PortCreateQuitButton()
	{
		// the house icon is the child sprite showing menu_battlepause_back (child names differ between the city and battle scenes)
		tk2dBaseSprite iconSprite = null;
		int iconIndex = -1;
		tk2dBaseSprite[] sprites = homeButton.GetComponentsInChildren<tk2dBaseSprite>(true);
		for (int i = 0; i < sprites.Length; i++)
		{
			if (sprites[i].CurrentSprite != null && sprites[i].CurrentSprite.name == "menu_battlepause_back")
			{
				iconSprite = sprites[i];
				iconIndex = i;
			}
		}
		if (iconSprite == null && sprites.Length == 1)
		{
			// the city's HomeButton is a single sprite; swap that one
			iconSprite = sprites[0];
			iconIndex = 0;
		}
		int xId = (iconSprite != null && iconSprite.Collection != null) ? iconSprite.Collection.GetSpriteIdByName("menu_button_cancel", -1) : -2;
		if (xId < 0)
		{
			return;
		}
		GameObject go = UnityEngine.Object.Instantiate(homeButton.gameObject, homeButton.transform.parent);
		go.name = "PortQuitButton";
		portQuitButton = go.GetComponent<tk2dUIItem>();
		portQuitButton.sendMessageTarget = null;
		tk2dBaseSprite x = go.GetComponentsInChildren<tk2dBaseSprite>(true)[iconIndex];
		float oldH = x.GetBounds().size.y;
		x.SetSprite(xId);
		float newH = x.GetBounds().size.y;
		if (sprites.Length == 1 && newH > 0f)
		{
			x.scale *= oldH / newH; // the city button is one sprite: make the X as tall as the home button
		}
	}

	// Port-only: gear button opening the Display screen; a purple HomeButton copy (the battle one in the city too), icon = the title's mainmenu_gears.
	private tk2dUIItem portDisplayButton;

	private PortDisplaySettings portDisplay;

	private readonly List<GameObject> portHiddenForDisplay = new List<GameObject>();

	private void PortCreateDisplayButton()
	{
		GameObject src = homeButton.gameObject;
		tk2dBaseSprite[] sprites = src.GetComponentsInChildren<tk2dBaseSprite>(true);
		int iconIndex = Array.FindIndex(sprites, sp => sp.CurrentSprite != null && sp.CurrentSprite.name == "menu_battlepause_back");
		if (iconIndex < 0)
		{
			// the city's HomeButton is one flat sprite: copy the battle pause's HomeButton (backing + separate icon) instead
			GameObject battlePause = Resources.Load<GameObject>("prefabs/gui/PauseScreen");
			PauseScreen ps = battlePause != null ? battlePause.GetComponent<PauseScreen>() : null;
			if (ps == null || ps.homeButton == null)
			{
				return;
			}
			src = ps.homeButton.gameObject;
			sprites = src.GetComponentsInChildren<tk2dBaseSprite>(true);
			iconIndex = Array.FindIndex(sprites, sp => sp.CurrentSprite != null && sp.CurrentSprite.name == "menu_battlepause_back");
		}
		GameObject landmark = Resources.Load<GameObject>("Prefabs/GUI/LandmarkIcon"); // its sprites use IndicatorSpriteCollection, which holds the gears
		tk2dSpriteCollectionData indicator = landmark != null ? landmark.GetComponentInChildren<tk2dBaseSprite>(true).Collection : null;
		int gearsId = indicator != null ? indicator.GetSpriteIdByName("mainmenu_gears", -1) : -1;
		if (iconIndex < 0 || gearsId < 0)
		{
			return;
		}
		GameObject go = UnityEngine.Object.Instantiate(src, homeButton.transform.parent, false);
		go.name = "PortDisplayButton";
		if (src != homeButton.gameObject)
		{
			float h = PortHeight(go);
			if (h > 0f)
			{
				go.transform.localScale *= PortHeight(homeButton.gameObject) / h; // as tall as the city's own buttons
			}
		}
		portDisplayButton = go.GetComponent<tk2dUIItem>();
		portDisplayButton.sendMessageTarget = null;
		tk2dBaseSprite icon = go.GetComponentsInChildren<tk2dBaseSprite>(true)[iconIndex];
		float oldH = icon.GetBounds().size.y;
		icon.SetSprite(indicator, gearsId);
		float newH = icon.GetBounds().size.y;
		if (newH > 0f)
		{
			icon.scale *= oldH / newH;
		}
	}

	private static float PortHeight(GameObject go)
	{
		float h = 0f;
		foreach (tk2dBaseSprite s in go.GetComponentsInChildren<tk2dBaseSprite>(true)) // works while inactive, unlike Renderer.bounds
		{
			h = Mathf.Max(h, s.GetBounds().size.y * s.transform.lossyScale.y);
		}
		return h;
	}

	private void HandleOnPortDisplayClick()
	{
		if (portDisplay == null)
		{
			GameObject menu = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("prefabs/gui/MoreGameSettingsMenu"), transform);
			menu.transform.localPosition = new Vector3(0f, 0f, -10f); // the pause root already sits near the GUI camera's near plane; much nearer is clipped
			portDisplay = PortDisplaySettings.Build(menu, true);
			portDisplay.onBack = () =>
			{
				portDisplay.gameObject.SetActive(false);
				foreach (GameObject g in portHiddenForDisplay)
				{
					g.SetActive(true);
				}
				portHiddenForDisplay.Clear();
				RefreshButtons();
			};
		}
		// hide the pause's band, title, buttons and its dim (it darkens this screen too, whatever the z) while it is open
		foreach (Transform child in transform)
		{
			if (child.gameObject.activeSelf && child != portDisplay.transform)
			{
				portHiddenForDisplay.Add(child.gameObject);
				child.gameObject.SetActive(false);
			}
		}
		if (blackFade.gameObject.activeSelf)
		{
			portHiddenForDisplay.Add(blackFade.gameObject);
			blackFade.gameObject.SetActive(false);
		}
		portDisplay.gameObject.SetActive(true);
		portDisplay.Refresh();
	}

	private void HandleOnPortQuitClick()
	{
		if (usedButton)
		{
			return;
		}
		usedButton = true;
		SaveUtility.Save();
		Application.Quit();
	}

	private void OnDestroy()
	{
		ClassChartClicked__BackingField = null;
		TitleClicked__BackingField = null;
		HomeClicked__BackingField = null;
		PlayClicked__BackingField = null;
	}

	[DebuggerHidden]
	private IEnumerator Start()
	{
		if (titleButton != null)
		{
			titleButtonSprites = titleButton.GetComponentsInChildren<tk2dSprite>(true);
		}
		yield break;
	}

	private void OnEnable()
	{
		if (portQuitButton == null)
		{
			PortCreateQuitButton(); // Port-only: after Awake, so the tk2d sprites have their collections
			PortCreateDisplayButton();
		}
		if (portDisplay != null && portDisplay.gameObject.activeSelf)
		{
			portDisplay.onBack(); // reopening the pause starts on its buttons
		}
		if (portDisplayButton != null)
		{
			portDisplayButton.OnClick += HandleOnPortDisplayClick;
		}
		homeButton.OnClick += HandleOnHomeClick;
		if (portQuitButton != null)
		{
			portQuitButton.OnClick += HandleOnPortQuitClick;
		}
		playButton.OnClick += HandleOnPlayClick;
		classChartButton.OnClick += HandleOnClassChartClick;
		if (TitleScreenController.instance != null)
		{
			titleButton.OnClick += HandleOnTitleClick;
		}
		extraMenuItems.SetScreenActive(true);
		RefreshButtons();
	}

	private void OnDisable()
	{
		homeButton.OnClick -= HandleOnHomeClick;
		if (portQuitButton != null)
		{
			portQuitButton.OnClick -= HandleOnPortQuitClick;
		}
		if (portDisplayButton != null)
		{
			portDisplayButton.OnClick -= HandleOnPortDisplayClick;
		}
		playButton.OnClick -= HandleOnPlayClick;
		classChartButton.OnClick -= HandleOnClassChartClick;
		if (TitleScreenController.instance != null)
		{
			titleButton.OnClick -= HandleOnTitleClick;
		}
		extraMenuItems.SetScreenActive(false);
	}

	// Port-only layout. Landscape: the green play button stays centred, the gear on its left and the quit X at the left end,
	// the original buttons (home, class chart, title) to its right. Portrait (384 units wide, 5 buttons don't fit):
	// the original row centred as on the phone, with gear and X on a second row below.
	private void RefreshButtons()
	{
		PortPlaceHeader();
		if (Screen.width < Screen.height)
		{
			List<tk2dUIItem> row = new List<tk2dUIItem>();
			foreach (tk2dUIItem b in new[] { playButton, homeButton, classChartButton, titleButton })
			{
				bool show = b == playButton ? _showPlayButton : b == homeButton ? _showHomeButton : b == classChartButton ? _showClassChartButton : _showTitleButton;
				if (b != null)
				{
					b.gameObject.SetActive(show);
					if (show)
					{
						row.Add(b);
					}
				}
			}
			PlaceRow(row, buttonSpacing * 0.5f); // both rows centred on the band
			row.Clear();
			foreach (tk2dUIItem b in new[] { portDisplayButton, portQuitButton })
			{
				if (b != null)
				{
					b.gameObject.SetActive(true);
					row.Add(b);
				}
			}
			PlaceRow(row, -buttonSpacing * 0.5f);
			return;
		}
		playButton.gameObject.SetActive(_showPlayButton);
		playButton.transform.localPosition = new Vector3(0f, 0f, -6f);
		float x = 0f;
		foreach (tk2dUIItem b in new[] { portDisplayButton, portQuitButton })
		{
			if (b != null)
			{
				x -= buttonSpacing;
				b.gameObject.SetActive(true); // the copies inherit HomeButton's inactive state from Awake
				b.transform.localPosition = new Vector3(x, 0f, -6f);
			}
		}
		x = 0f;
		PlaceRight(homeButton, _showHomeButton, ref x);
		PlaceRight(classChartButton, _showClassChartButton, ref x);
		if (titleButton != null)
		{
			PlaceRight(titleButton, _showTitleButton, ref x);
		}
	}

	// Port-only: the "PAUSED" header (child of this root like the buttons) goes up half a row in portrait, above the
	// top row; in Japanese also by 30% of its height: the square glyphs are taller than the Latin caps and touched the band.
	private Transform portHeader;

	private float portHeaderY;

	private void PortPlaceHeader()
	{
		if (portHeader == null)
		{
			LocalizedText h = Array.Find(GetComponentsInChildren<LocalizedText>(true), t => t.key == "PAUSED");
			if (h == null)
			{
				return;
			}
			portHeader = h.transform;
			portHeaderY = portHeader.localPosition.y;
		}
		float y = portHeaderY + (Screen.width < Screen.height ? buttonSpacing * 0.5f : 0f);
		if (Language.CurrentLanguage() == LanguageCode.JA)
		{
			TMPro.TMP_Text text = portHeader.GetComponent<TMPro.TMP_Text>();
			text.ForceMeshUpdate();
			y += text.textBounds.size.y * 0.3f;
		}
		Vector3 p = portHeader.localPosition;
		p.y = y;
		portHeader.localPosition = p;
	}

	private void PlaceRow(List<tk2dUIItem> row, float y)
	{
		for (int i = 0; i < row.Count; i++)
		{
			row[i].transform.localPosition = new Vector3(buttonSpacing * (i - (row.Count - 1) * 0.5f), y, -6f);
		}
	}

	private void PlaceRight(tk2dUIItem b, bool show, ref float x)
	{
		b.gameObject.SetActive(show);
		if (show)
		{
			x += buttonSpacing;
			b.transform.localPosition = new Vector3(x, 0f, -6f);
		}
	}

	public void SetTitleButtonAllowed(bool allowed)
	{
		if (titleButton != null)
		{
			titleButtonSprites = titleButton.GetComponentsInChildren<tk2dSprite>(true);
		}
		if (titleButtonSprites == null)
		{
			return;
		}
		_allowTitleButtonUse = allowed;
		for (int i = 0; i < titleButtonSprites.Length; i++)
		{
			titleButtonSprites[i].color = allowed ? Color.white : Color.gray;
		}
	}

	private void HandleOnHomeClick()
	{
		if (usedButton)
		{
			return;
		}
		if (BattleController.instance != null && BattleController.battleDefinition.type == BattleType.Tournament)
		{
			StartCoroutine(ShowTournamentExitWarningDialog());
			return;
		}
		string sceneName;
		if (BattleController.instance != null && BattleController.battleDefinition.type == BattleType.Challenge)
		{
			usedButton = true;
			OnHomeClicked();
			PauseManager.instance.Resume();
			SaveUtility.SetInt("GAME_CHALLENGE_CONSECUTIVE_WINS", 0, true);
			sceneName = "Challenge";
		}
		else
		{
			usedButton = true;
			OnHomeClicked();
			SaveUtility.SetString("AFTER_BATTLE_CONVO", string.Empty, false);
			PauseManager.instance.Resume();
			sceneName = GameManager.instance.gameSettings.citySceneName;
		}
		LoadingScreenCover.LoadScene(sceneName, true, null);
	}

	[DebuggerHidden]
	private IEnumerator ShowTournamentExitWarningDialog()
	{
		PopupDialog dialog = ObjectPool.GetObjectFromResource<PopupDialog>("Prefabs/GUI/PopUP_Window", Vector3.zero, false);
		dialog.transform.parent = base.transform.parent;
		dialog.transform.localPosition = new Vector3(0f, 0f, -980f);
		dialog.descriptionText.text = Language.Get("TOURNYEXITWARNING", "MENUS,GUI");
		dialog.gameObject.SetActive(true);
		yield return new WaitForInactive(dialog.gameObject);
		if (!dialog.isConfirmed)
		{
			ObjectPool.PoolObject(dialog.gameObject, false);
			yield break;
		}
		usedButton = true;
		OnHomeClicked();
		TournamentTracker.FinishTournament();
		SaveUtility.SetString("AFTER_BATTLE_CONVO", string.Empty, false);
		PauseManager.instance.Resume();
		LoadingScreenCover.LoadScene(GameManager.instance.gameSettings.citySceneName, true, null);
	}

	private void HandleOnPlayClick()
	{
		OnPlayClicked();
		PauseManager.instance.Resume();
		base.gameObject.SetActive(false);
	}

	private void HandleOnClassChartClick()
	{
		OnClassChartClicked();
		GameObject classChart = ObjectPool.GetObjectFromResource("Prefabs/GUI/Battle/ClassChart");
		classChart.transform.parent = base.transform.parent;
		classChart.transform.localPosition = new Vector3(0f, 0f, -600f);
	}

	private void HandleOnTitleClick()
	{
		if (!_allowTitleButtonUse)
		{
			return;
		}
		OnTitleClicked();
		PauseManager.instance.Resume();
		base.gameObject.SetActive(false);
		if (TitleScreenController.instance != null)
		{
			TitleScreenController.instance.ShowTitleScreen(false, false);
		}
	}

	protected void OnHomeClicked()
	{
		if (HomeClicked__BackingField != null)
		{
			HomeClicked__BackingField();
		}
	}

	protected void OnPlayClicked()
	{
		if (PlayClicked__BackingField != null)
		{
			PlayClicked__BackingField();
		}
	}

	protected void OnClassChartClicked()
	{
		if (ClassChartClicked__BackingField != null)
		{
			ClassChartClicked__BackingField();
		}
	}

	protected void OnTitleClicked()
	{
		if (TitleClicked__BackingField != null)
		{
			TitleClicked__BackingField();
		}
	}
}
