using System;
using System.Collections;
using System.Diagnostics;
using DG.Tweening;
using UnityEngine;

public class GameUI : MonoBehaviour
{
	public static GameUI instance;

	private Action CommunicatorEntered__BackingField;

	public GameObject magnifyingGlass;

	public GameObject titanTowerButton;

	public GameObject wallet;

	public GameObject mySquad;

	public GameObject communicator;

	public GameObject pauseButton;

	public GameObject missionObject;

	public Animator missionObjectAnimator;

	public tk2dSprite missionObjectSprite;

	public Transform missionFlagIcon;

	public Camera missionRevealCamera;

	public Camera guiCamera2;

	public CinemaBars cinemaBarTop;

	public CinemaBars cinemaBarBottom;

	public tk2dSprite blackness;

	public bool showingCinemaBars;

	public tk2dSprite teenyLogo;

	public tk2dSprite titansLogo;

	public event Action CommunicatorEntered
	{
		add
		{
			CommunicatorEntered__BackingField = (Action)Delegate.Combine(CommunicatorEntered__BackingField, value);
		}
		remove
		{
			CommunicatorEntered__BackingField = (Action)Delegate.Remove(CommunicatorEntered__BackingField, value);
		}
	}

	private void Awake()
	{
		instance = this;
	}

	private void OnDestroy()
	{
		instance = null;
		if (TitleScreenController.instance != null)
		{
			TitleScreenController.instance.LanguageChanged -= HandleLanguageChanged;
		}
	}

	[DebuggerHidden]
	private IEnumerator Start()
	{
		yield return new WaitForEndOfFrame();
		if (TitleScreenController.instance != null)
		{
			TitleScreenController.instance.LanguageChanged += HandleLanguageChanged;
		}
		HandleLanguageChanged();
	}

	private void HandleLanguageChanged()
	{
		if (Language.CurrentLanguage() == LanguageCode.ES)
		{
			teenyLogo.SetSprite("title_logo_teeny_es");
			titansLogo.SetSprite("title_logo_titans_es");
		}
		else if (Language.CurrentLanguage() == LanguageCode.FR)
		{
			teenyLogo.SetSprite("title_logo_teeny_fr");
			titansLogo.SetSprite("title_logo_titans");
		}
		else if (Language.CurrentLanguage() == LanguageCode.JA)
		{
			teenyLogo.SetSprite("title_logo_teeny_ja");
			titansLogo.SetSprite("title_logo_titans_ja");
		}
		else if (Language.CurrentLanguage() == LanguageCode.KO)
		{
			teenyLogo.SetSprite("title_logo_teeny_ko");
			titansLogo.SetSprite("title_logo_titans_ko");
		}
		else if (Language.CurrentLanguage() == LanguageCode.PT)
		{
			teenyLogo.SetSprite("title_logo_teeny_pt");
			titansLogo.SetSprite("title_logo_titans_pt");
		}
		else if (Language.CurrentLanguage() == LanguageCode.RU)
		{
			teenyLogo.SetSprite("title_logo_teeny_ru");
			titansLogo.SetSprite("title_logo_titans_ru");
		}
		else
		{
			teenyLogo.SetSprite("title_logo_teeny");
			titansLogo.SetSprite("title_logo_titans");
		}
	}

	public void ShowCinemaBars(float t)
	{
		cinemaBarTop.ShowCinemaBars(t);
		cinemaBarBottom.ShowCinemaBars(t);
		showingCinemaBars = true;
	}

	public void HideCinemaBars(float t)
	{
		cinemaBarTop.HideCinemaBars(t, 0f);
		cinemaBarBottom.HideCinemaBars(t, 0f);
		showingCinemaBars = false;
	}

	public void FadeInBlackness()
	{
		blackness.gameObject.GetComponent<MeshRenderer>().enabled = true;
		DOTween.ToAlpha(() => blackness.color, delegate(Color x)
		{
			blackness.color = x;
		}, 1f, 0.3f).SetEase(Ease.InCubic);
	}

	public void FadeOutBlackness()
	{
		blackness.gameObject.GetComponent<MeshRenderer>().enabled = true;
		DOTween.ToAlpha(() => blackness.color, delegate(Color x)
		{
			blackness.color = x;
		}, 0f, 0.3f).SetEase(Ease.InCubic).OnComplete(delegate
		{
			blackness.gameObject.GetComponent<MeshRenderer>().enabled = false;
		});
	}

	public void HideAll()
	{
		magnifyingGlass.SetActive(false);
		titanTowerButton.SetActive(false);
		wallet.SetActive(false);
		HideMySquad();
		HideCommunicator();
	}

	public void HideAllButCommunicator()
	{
		magnifyingGlass.SetActive(false);
		titanTowerButton.SetActive(false);
		wallet.SetActive(false);
		HideMySquad();
		ShowCommunicator();
	}

	public void HideCommunicator()
	{
		communicator.transform.DOKill();
		Vector3 localPosition = communicator.transform.localPosition;
		communicator.transform.DOLocalMove(new Vector3(localPosition.x, -1000f, communicator.transform.localPosition.z), 0.3f);
	}

	public void ShowCommunicator()
	{
		communicator.transform.DOKill();
		Vector3 localPosition = communicator.transform.localPosition;
		communicator.transform.DOLocalMove(new Vector3(localPosition.x, 0f, communicator.transform.localPosition.z), 0.3f).SetEase(Ease.OutSine).OnComplete(OnCommunicatorEntered);
	}

	private void OnCommunicatorEntered()
	{
		if (CommunicatorEntered__BackingField != null)
		{
			CommunicatorEntered__BackingField();
		}
	}

	public void HideMySquad()
	{
		mySquad.transform.DOKill();
		mySquad.transform.localPosition = new Vector3(mySquad.transform.localPosition.x, -500f, 0f);
	}

	public void ShowMySquad()
	{
		mySquad.transform.DOKill();
		mySquad.transform.localPosition = new Vector3(mySquad.transform.localPosition.x, -1f, 0f);
	}

	public void ShowAll()
	{
		magnifyingGlass.SetActive(true);
		titanTowerButton.SetActive(true);
		wallet.SetActive(true);
		ShowMySquad();
		ShowCommunicator();
	}

	public void ShowOnlyMapButton()
	{
		magnifyingGlass.SetActive(true);
		magnifyingGlass.transform.position = titanTowerButton.transform.position;
		titanTowerButton.SetActive(false);
		wallet.SetActive(true);
		ShowMySquad();
		ShowCommunicator();
	}

	public void HideAllLandmarksButShops()
	{
		for (int i = 0; i < CityController.instance.landmarkIcons.Count; i++)
		{
			LandmarkIcon landmarkIcon = CityController.instance.landmarkIcons[i];
			if (landmarkIcon != null && landmarkIcon.landmark != null && landmarkIcon.landmark.gameObject.GetComponent<CityShop>() == null)
			{
				landmarkIcon.transform.parent.gameObject.SetActive(false);
			}
		}
	}

	public void HideAllLandmarksBut(GameObject objectToIgnore)
	{
		for (int i = 0; i < CityController.instance.landmarkIcons.Count; i++)
		{
			LandmarkIcon landmarkIcon = CityController.instance.landmarkIcons[i];
			if (landmarkIcon != null && landmarkIcon.landmark != null)
			{
				bool flag = landmarkIcon.landmark.gameObject != objectToIgnore;
				landmarkIcon.transform.parent.gameObject.SetActive(!flag);
			}
		}
	}

	public void DisableAllLandmarks()
	{
		for (int i = 0; i < CityController.instance.landmarkIcons.Count; i++)
		{
			LandmarkIcon landmarkIcon = CityController.instance.landmarkIcons[i];
			if (landmarkIcon != null)
			{
				landmarkIcon.boxCollider.enabled = false;
			}
		}
	}

	public void DisableAllLandmarkCollidersExcept(LandmarkIcon objectToIgnore)
	{
		for (int i = 0; i < CityController.instance.landmarkIcons.Count; i++)
		{
			LandmarkIcon landmarkIcon = CityController.instance.landmarkIcons[i];
			if (landmarkIcon != null)
			{
				landmarkIcon.boxCollider.enabled = !(objectToIgnore != landmarkIcon);
			}
		}
	}

	public void EnableAllLandmarkColliders()
	{
		for (int i = 0; i < CityController.instance.landmarkIcons.Count; i++)
		{
			LandmarkIcon landmarkIcon = CityController.instance.landmarkIcons[i];
			if (landmarkIcon != null)
			{
				landmarkIcon.boxCollider.enabled = true;
			}
		}
	}

	public void ShowAllLandmarks()
	{
		for (int i = 0; i < CityController.instance.landmarkIcons.Count; i++)
		{
			LandmarkIcon landmarkIcon = CityController.instance.landmarkIcons[i];
			if (landmarkIcon != null && landmarkIcon.landmark != null && (!landmarkIcon.IsManualWayPoint || landmarkIcon.isSelectedLandmarkWayPoint))
			{
				landmarkIcon.transform.parent.gameObject.SetActive(true);
			}
		}
	}
}
