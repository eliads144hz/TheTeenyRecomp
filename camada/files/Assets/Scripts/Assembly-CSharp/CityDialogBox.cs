using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using TMPro;
using UnityEngine;

public class CityDialogBox : MonoBehaviour
{
	public static List<CityDialogBox> activeDialogBoxes = new List<CityDialogBox>();

	private Action Cancelled__BackingField;

	public GameObject mainPage;

	public Animator animator;

	public TextMeshPro mainMessageText;

	public TextMeshPro confirmBtnMessageText;

	public TextMeshPro confirmBtnMessageTextSecondary;

	public TextMeshPro cancelBtnMessageText;

	public tk2dUIItem confirmBtn;

	public tk2dUIItem cancelBtn;

	public AudioClip sfxOnConfirm;

	public AudioClip sfxOnConfirmDenied;

	public DialogBoxPage[] extraPages;

	private bool confirmCanBeClicked;

	private int currentPage = -1;

	private Action Confirmed;

	private Action FirstPageConfirmed;

	private Action ConfirmedDenied;

	private bool hidingDialogBox;

	public static bool IsDialogBoxActive
	{
		get
		{
			return activeDialogBoxes.Count > 0;
		}
	}

	public event Action Cancelled
	{
		add
		{
			Cancelled__BackingField = (Action)Delegate.Combine(Cancelled__BackingField, value);
		}
		remove
		{
			Cancelled__BackingField = (Action)Delegate.Remove(Cancelled__BackingField, value);
		}
	}

	private void Start()
	{
		confirmBtn.OnClick += HandleConfirmClicked;
		cancelBtn.OnClick += HandleCancelClicked;
		base.gameObject.SetActive(false);
	}

	private void OnDisable()
	{
		hidingDialogBox = false;
	}

	public virtual void ShowDialogBox(Action confirmBtnCallback = null, Action firstPageConfirmBtnCallback = null, bool allowedToConfirm = true, Action confirmDeniedCallback = null)
	{
		activeDialogBoxes.Add(this);
		currentPage = -1;
		base.gameObject.SetActive(true);
		mainPage.SetActive(true);
		SwipeManager.instance.enabled = false;
		CityController.instance.magnifyingGlassObj.SetActive(false);
		CityController.instance.titanTowerBtnObj.SetActive(false);
		GameUI.instance.HideCommunicator();
		GameUI.instance.HideMySquad();
		confirmCanBeClicked = allowedToConfirm;
		for (int i = 0; i < extraPages.Length; i++)
		{
			extraPages[i].pageObj.SetActive(false);
		}
		Confirmed = confirmBtnCallback;
		FirstPageConfirmed = firstPageConfirmBtnCallback;
		ConfirmedDenied = confirmDeniedCallback;
	}

	public virtual void ShowDialogBox(string mainMessage, Action confirmBtnCallback = null, Action firstPageConfirmBtnCallback = null, bool allowedToConfirm = true, Action confirmDeniedCallback = null)
	{
		if (mainMessageText != null)
		{
			mainMessageText.text = mainMessage;
		}
		ShowDialogBox(confirmBtnCallback, firstPageConfirmBtnCallback, allowedToConfirm, confirmDeniedCallback);
	}

	public void HideDialogBox(bool useConfirmCallback)
	{
		hidingDialogBox = true;
		activeDialogBoxes.Remove(this);
		SwipeManager.instance.enabled = true;
		CityController.instance.magnifyingGlassObj.SetActive(true);
		CityController.instance.titanTowerBtnObj.SetActive(true);
		GameUI.instance.ShowCommunicator();
		GameUI.instance.ShowMySquad();
		Cancelled__BackingField = null;
		animator.Play("FlashSaleMenu_outro", 0, 0f);
		StartCoroutine(HideBoxFinished(useConfirmCallback));
	}

	[DebuggerHidden]
	private IEnumerator HideBoxFinished(bool useConfirmCallback)
	{
		yield return new WaitForEndOfFrame();
		while (animator.NormalizedTime() < 0.99f)
		{
			yield return null;
		}
		base.gameObject.SetActive(false);
	}

	private void HandleConfirmClicked()
	{
		if (!confirmCanBeClicked)
		{
			if (!hidingDialogBox)
			{
				if (ConfirmedDenied != null)
				{
					ConfirmedDenied();
				}
				HideDialogBox(false);
				if (sfxOnConfirmDenied != null)
				{
					GFAudioManager.instance.PlayClip(sfxOnConfirmDenied, 1f, false, 0f, 128, GFAudioManager.SFX_GROUP);
				}
			}
			return;
		}
		if (sfxOnConfirm != null)
		{
			GFAudioManager.instance.PlayClip(sfxOnConfirm, 1f, false, 0f, 128, GFAudioManager.SFX_GROUP);
		}
		currentPage++;
		if (currentPage == 0 && FirstPageConfirmed != null)
		{
			FirstPageConfirmed();
		}
		int num = extraPages.Length;
		if (num < 1 || num <= currentPage)
		{
			if (!hidingDialogBox)
			{
				if (Confirmed != null)
				{
					Confirmed();
				}
				HideDialogBox(false);
			}
			return;
		}
		mainPage.SetActive(false);
		for (int i = 0; i < num; i++)
		{
			DialogBoxPage dialogBoxPage = extraPages[i];
			dialogBoxPage.pageObj.SetActive(i == currentPage);
			if (i == currentPage)
			{
				dialogBoxPage.continueBtn.OnClick -= HandleConfirmClicked;
				dialogBoxPage.continueBtn.OnClick += HandleConfirmClicked;
			}
		}
	}

	private void HandleCancelClicked()
	{
		if (hidingDialogBox)
		{
			return;
		}
		if (Cancelled__BackingField != null)
		{
			Cancelled__BackingField();
		}
		HideDialogBox(false);
	}
}
