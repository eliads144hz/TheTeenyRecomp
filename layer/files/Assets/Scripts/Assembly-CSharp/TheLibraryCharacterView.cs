using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class TheLibraryCharacterView : MonoBehaviour
{
	public enum ViewType
	{
		Regular = 0,
		FromCharacterView = 1
	}

	private static Dictionary<CharacterClass, string> classIconSpriteNames = new Dictionary<CharacterClass, string>
	{
		{ (CharacterClass)5, "menu_tabs_classbutton_beast" },
		{ (CharacterClass)0, "menu_tabs_classbutton_cute" },
		{ (CharacterClass)1, "menu_tabs_classbutton_darkarts" },
		{ (CharacterClass)4, "menu_tabs_classbutton_martialarts" },
		{ (CharacterClass)2, "menu_tabs_classbutton_super" },
		{ (CharacterClass)3, "menu_tabs_classbutton_tech" },
		{ (CharacterClass)6, "menu_tabs_classbutton_none" }
	};

	public tk2dSlicedSpriteHelper backingSprite;

	public TextMeshPro nameText;

	public TextMeshPro libraryNumberText;

	public TextMeshPro classText;

	public tk2dSprite classIcon;

	public TextMeshPro descriptionText;

	public ModelViewer modelViewer;

	public ModelViewerCamera modelViewerCamera;

	public tk2dUIItem leftArrow;

	public tk2dUIItem rightArrow;

	private ShopFigureModel shopFigure;

	private Renderer[] shopFigureRenderers;

	private List<CharacterDefinition> allCharacters;

	private CharacterDefinition _character;

	public CharacterDefinition character
	{
		get
		{
			return _character;
		}
		set
		{
			Init(value);
		}
	}

	private void OnEnable()
	{
		modelViewer.xSpeed = 75f;
		modelViewer.ySpeed = 75f;
		modelViewer.useHitArea = false;
		modelViewer.autoRotate = false;
		modelViewerCamera.zoomEnabled = false;
		modelViewerCamera.targetOffset.y = 0.6f;
		modelViewerCamera.targetOffset.z = 0.68f;
		leftArrow.OnClickUIItem += HandleArrowClicked;
		rightArrow.OnClickUIItem += HandleArrowClicked;
		if (_character != null)
		{
			UpdateView();
		}
	}

	private void OnDisable()
	{
		leftArrow.OnClickUIItem -= HandleArrowClicked;
		rightArrow.OnClickUIItem -= HandleArrowClicked;
		character = null;
	}

	private void Start()
	{
	}

	private void InitAllCharactersList()
	{
		allCharacters = GameManager.instance.characterDatabase.characters.FindAll((CharacterDefinition obj) => obj.isActive);
		allCharacters.Sort((CharacterDefinition x, CharacterDefinition y) => x.libraryNumber.CompareTo(y.libraryNumber));
	}

	public void Init(CharacterDefinition character, ViewType viewType = ViewType.Regular)
	{
		if (character == _character)
		{
			return;
		}
		if (allCharacters == null)
		{
			InitAllCharactersList();
		}
		RemoveFigure();
		_character = character;
		if (character != null)
		{
			string key = character.characterName + "Viewed";
			if (!SaveUtility.HasKey(key) && Player.instance.HasAcquiredCharacter(character))
			{
				SaveUtility.SetInt(character.characterName + "Viewed", 1, false);
				AchievementsDatabase.UnlockAchievementId("TTG_WIKITEENYA", 1, 0f);
			}
			leftArrow.gameObject.SetActive(viewType == ViewType.Regular);
			rightArrow.gameObject.SetActive(viewType == ViewType.Regular);
			UpdateView();
			ShowFigure(viewType);
		}
	}

	private void UpdateView()
	{
		if (Player.instance.charactersAcquired.Contains(_character.uid))
		{
			nameText.text = Language.Get(_character.characterNameKey, "NPCS,FIGS");
			libraryNumberText.text = "#" + _character.libraryNumber;
			classText.text = Language.Get("CLASS_" + _character.characterClass.ToString().Replace(" ", string.Empty).ToUpper(), "MENUS,GUI");
			classIcon.gameObject.SetActive(true);
			classIcon.SetSprite(classIconSpriteNames[_character.characterClass]);
			descriptionText.gameObject.SetActive(true);
			descriptionText.text = Language.Get(_character.libraryDescriptionKey, "NPCS,FIGS");
		}
		else
		{
			nameText.text = "??????";
			libraryNumberText.text = "#??";
			classText.text = "??????";
			classIcon.gameObject.SetActive(false);
			descriptionText.gameObject.SetActive(false);
		}
		if (nameText.isActiveAndEnabled)
		{
			nameText.ForceMeshUpdate();
			libraryNumberText.ForceMeshUpdate();
			Bounds bounds = nameText.bounds;
			Bounds bounds2 = libraryNumberText.bounds;
			float num = bounds.extents.x + bounds.extents.x + bounds2.extents.x + bounds2.extents.x + 10f;
			Vector3 localPosition = nameText.transform.localPosition;
			localPosition.x = localPosition.x - (localPosition.x + bounds.center.x - bounds.extents.x) + num * -0.5f;
			nameText.transform.localPosition = localPosition;
			Vector3 localPosition2 = libraryNumberText.transform.localPosition;
			localPosition2.x = nameText.transform.localPosition.x + 145f;
			libraryNumberText.transform.localPosition = localPosition2;
			classText.ForceMeshUpdate();
			Bounds bounds3 = classText.bounds;
			Vector3 localPosition3 = classText.transform.localPosition;
			localPosition3.x = localPosition3.x - (localPosition3.x + bounds3.center.x - bounds3.extents.x) + (bounds3.extents.x + bounds3.extents.x + 35f) * -0.5f;
			classText.transform.localPosition = localPosition3;
			Vector3 localPosition4 = classIcon.transform.localPosition;
			localPosition4.x = classText.transform.localPosition.x + 70f;
			classIcon.transform.localPosition = localPosition4;
		}
	}

	private void ShowFigure(ViewType viewType = ViewType.Regular)
	{
		if (shopFigure != null)
		{
			return;
		}
		shopFigure = ObjectPool.GetObjectFromResource<ShopFigureModel>(_character.shopFigurePath, Vector3.zero, true);
		if (shopFigure == null)
		{
			return;
		}
		shopFigure.transform.parent = modelViewer.transform;
		if (viewType == ViewType.Regular)
		{
			shopFigure.transform.localPosition = new Vector3(0f, -1.075f, 0f);
		}
		else
		{
			shopFigure.transform.localPosition = new Vector3(0f, -0.86f, 0f);
			shopFigure.transform.DOLocalMove(new Vector3(0f, -1.075f, 0f), 0.25f).SetEase(Ease.OutSine);
		}
		shopFigure.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
		shopFigureRenderers = shopFigure.GetComponentsInChildren<Renderer>(true);
		if (Player.instance.charactersAcquired.Contains(_character.uid))
		{
			for (int i = 0; i < shopFigureRenderers.Length; i++)
			{
				shopFigureRenderers[i].material.color = Color.white;
			}
			return;
		}
		if (shopFigure.figureFace != null)
		{
			shopFigure.figureFace.SetActive(false);
		}
		for (int j = 0; j < shopFigureRenderers.Length; j++)
		{
			shopFigureRenderers[j].material.color = Color.black;
		}
	}

	private void RemoveFigure()
	{
		if (shopFigure != null)
		{
			if (shopFigure.figureFace != null)
			{
				shopFigure.figureFace.SetActive(true);
			}
			for (int i = 0; i < shopFigureRenderers.Length; i++)
			{
				shopFigureRenderers[i].material.color = Color.white;
			}
			shopFigureRenderers = null;
			shopFigure.Init(null);
			ObjectPool.PoolObject(shopFigure.gameObject, false);
			shopFigure = null;
		}
	}

	private void HandleArrowClicked(tk2dUIItem uiItem)
	{
		if (_character == null)
		{
			return;
		}
		int num = allCharacters.IndexOf(_character);
		if (uiItem == leftArrow)
		{
			num--;
			if (num < 0)
			{
				num = allCharacters.Count - 1;
			}
		}
		else if (uiItem == rightArrow)
		{
			num = ((num + 1 <= allCharacters.Count - 1) ? (num + 1) : 0);
		}
		character = allCharacters[num];
	}
}
