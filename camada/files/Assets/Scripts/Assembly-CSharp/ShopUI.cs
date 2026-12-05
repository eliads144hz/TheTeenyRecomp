using System.Collections;
using System.Diagnostics;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ShopUI : MonoBehaviour
{
	public static ShopUI instance;

	public TextMeshPro changeText;

	public TextMeshPro costText;

	public TextMeshPro msgText;

	public tk2dSprite darkSprite;

	public GameObject changeGroup;

	public GameObject homeButton;

	public GameObject retryButton;

	public GameObject checkoutButton;

	public GameObject buyButton;

	public BoxCollider buyButtonCollider;

	public GameObject receiptExitButton;

	public GameObject receiptGroup;

	public GameObject receiptContinueButton;

	public GameObject receiptContinueButtonBehind;

	public GameObject receiptTowerButton;

	public GameObject revealFigureNxtBtn;

	public GameObject revealFigureText;

	public TextMeshPro revealNewIndicatorAmtText;

	public tk2dSprite changeCoinSprite;

	public tk2dSprite changeTicketSprite;

	public tk2dSprite costCoinSprite;

	public tk2dSprite costTicketSprite;

	public Transform AnchorUpperCenter;

	public Transform missionFlagTarget;

	private Coroutine displayMessageRoutine;

	public ModChipDescriptionBox modchipReveal;

	private bool freeFigureReveal;

	public CinemaBars cinemaBarTop;

	public CinemaBars cinemaBarBottom;

	public MissionFlag missionFlag;

	private void Awake()
	{
		instance = this;
	}

	private void OnDestroy()
	{
		instance = null;
	}

	private void Start()
	{
		if (!ShopController.isFlashSaleShop)
		{
			changeCoinSprite.gameObject.SetActive(true);
			costCoinSprite.gameObject.SetActive(true);
			changeTicketSprite.gameObject.SetActive(false);
			costTicketSprite.gameObject.SetActive(false);
		}
		else
		{
			changeCoinSprite.gameObject.SetActive(false);
			costCoinSprite.gameObject.SetActive(false);
			changeTicketSprite.gameObject.SetActive(true);
			costTicketSprite.gameObject.SetActive(true);
		}
	}

	public void UpdateCostText(string cost)
	{
		costText.text = cost;
		costText.ForceMeshUpdate();
		float x = costText.bounds.size.x;
		Vector3 localPosition = costText.transform.localPosition;
		costText.transform.localPosition = new Vector3(-15f, localPosition.y, localPosition.z);
		Transform parent = costCoinSprite.transform.parent;
		localPosition = costText.transform.localPosition;
		parent.localPosition = new Vector3(x * 0.5f + localPosition.x + 15f, parent.localPosition.y, parent.localPosition.z);
	}

	public void DisplayMessage(string text)
	{
		if (displayMessageRoutine != null)
		{
			StopCoroutine(displayMessageRoutine);
		}
		displayMessageRoutine = StartCoroutine(DisplayMessageWithText(text));
	}

	[DebuggerHidden]
	private IEnumerator DisplayMessageWithText(string text)
	{
		msgText.gameObject.SetActive(true);
		msgText.text = text;
		yield return new WaitForSeconds(1f);
		msgText.gameObject.SetActive(false);
	}

	public void DisplayCheckOutButton()
	{
		checkoutButton.transform.DOLocalMove(new Vector3(-54f, 30f, 0f), 0.3f).SetEase(Ease.OutSine);
	}

	public void HideCheckOutButton()
	{
		checkoutButton.transform.DOLocalMove(new Vector3(-54f, -100f, 0f), 0.3f).SetEase(Ease.OutSine);
	}

	public void DisplayBuyButton()
	{
		buyButton.SetActive(true);
		UpdateCostText(costText.text);
		StopCoroutine("HideButtonRoutine");
		buyButton.GetComponent<Animator>().Play("ShopBuyButton_Enable", 0, 0f);
		buyButtonCollider.enabled = true;
	}

	public void HideBuyButton()
	{
		buyButtonCollider.enabled = false;
		StopCoroutine("HideButtonRoutine");
		StartCoroutine("HideButtonRoutine");
	}

	[DebuggerHidden]
	private IEnumerator HideButtonRoutine()
	{
		buyButton.GetComponent<Animator>().Play("ShopBuyButton_Disable", 0, 0f);
		yield return new WaitForEndOfFrame();
		while (buyButton.GetComponent<Animator>().NormalizedTime() < 0.9f)
		{
			yield return new WaitForEndOfFrame();
		}
		buyButton.SetActive(false);
	}

	private void CheckOut()
	{
		if (receiptGroup.activeSelf)
		{
			return;
		}
		if (Tutorial.instance != null)
		{
			Tutorial.instance.CheckOutButtonPressed();
		}
		if (ShopController.instance.HasNewFiguresInCart())
		{
			RevealNext();
			return;
		}
		if (!freeFigureReveal)
		{
			if (!ShopController.isFlashSaleShop)
			{
				Player.instance.RemoveCurrency(ShopController.instance.TotalInCart());
			}
			else
			{
				Player.instance.RemoveCurrencyTickets(ShopController.instance.TotalInCart());
			}
		}
		freeFigureReveal = false;
		if (ShopController.instance.figuresInCart().Count < 1)
		{
			ContinueShoping();
			HideCheckOutButton();
			homeButton.SetActive(true);
			retryButton.SetActive(true);
		}
		else
		{
			ShowReceipt();
		}
	}

	public void CheckOutTutorial()
	{
		RevealNext();
		if (Player.instance.characters.Count == 0)
		{
			CharacterDefinition character = GameManager.instance.characterDatabase.GetCharacter(0);
			if (character != null)
			{
				Player.instance.AddCharacter(character);
				Player.instance.AcquireCharacter(character.uid);
				Player.instance.AddToParty(Player.instance.characters.GetLastItem());
			}
		}
		Player.instance.Save();
	}

	private void ShowReceipt()
	{
		HideCheckOutButton();
		homeButton.SetActive(false);
		retryButton.SetActive(false);
		darkSprite.gameObject.SetActive(true);
		darkSprite.color = new Color(0f, 0f, 0f, 0f);
		DOTween.To(() => darkSprite.color, delegate(Color x)
		{
			darkSprite.color = x;
		}, new Color(0f, 0f, 0f, 0.45f), 0.3f).SetEase(Ease.OutBack);
		receiptGroup.transform.localEulerAngles = new Vector3(0f, 0f, 3f);
		receiptGroup.GetComponent<ShopReceipt>().BuildReceiptWithFigures();
		receiptGroup.transform.localPosition = new Vector3(90f, -600f, 10f);
		receiptGroup.transform.DOLocalMove(new Vector3(0f, 0f, 10f), 0.2f).SetEase(Ease.OutSine);
		receiptGroup.SetActive(true);
		receiptExitButton.SetActive(true);
		revealNewIndicatorAmtText.transform.parent.gameObject.SetActive(true);
		revealNewIndicatorAmtText.transform.parent.transform.localScale = new Vector3(0f, 0f, 0f);
		revealNewIndicatorAmtText.transform.parent.transform.DOScale(1f, 0.15f).OnComplete(delegate
		{
			revealNewIndicatorAmtText.transform.parent.DOPunchScale(new Vector3(1f, 1f, 1f), 0.2f, 10, 1f);
		}).SetDelay(0.2f);
		revealNewIndicatorAmtText.text = Player.instance.totalNewCharacters.ToString();
	}

	private void DismissReceiptBehindButton()
	{
		if (Tutorial.instance != null && Tutorial.instance.currentStep == Tutorial.Step.ShopTutorial2Finished)
		{
			return;
		}
		ContinueShoping();
	}

	private void ContinueShoping()
	{
		revealNewIndicatorAmtText.transform.parent.gameObject.SetActive(false);
		ShopController.instance.ClearItemsPurchased();
		receiptGroup.transform.DOLocalMove(new Vector3(90f, -600f, 10f), 0.2f).SetEase(Ease.OutSine).OnComplete(delegate
		{
			receiptGroup.SetActive(false);
		});
		DOTween.To(() => darkSprite.color, delegate(Color x)
		{
			darkSprite.color = x;
		}, new Color(0f, 0f, 0f, 0f), 0.3f).SetEase(Ease.OutBack).OnComplete(delegate
		{
			darkSprite.gameObject.SetActive(false);
		});
		receiptExitButton.SetActive(false);
		homeButton.SetActive(true);
		retryButton.SetActive(true);
	}

	private void RevealNextButton()
	{
		if (Tutorial.instance != null && Tutorial.instance.CheckRevealButtonNext())
		{
			revealFigureNxtBtn.SetActive(false);
			changeGroup.SetActive(true);
			if (ShopController.instance.figureReveal.gameObject.activeSelf)
			{
				ShopController.instance.figureReveal.figureRevealAnimator.Play("NewFigureReveal_Fig_outro");
				ShopController.instance.figureReveal.figureRevealScreenAnimator.Play("NewFigureReveal_Outro");
			}
			StartCoroutine(DeactivateRevealScreen(false));
		}
		else
		{
			RevealNext();
		}
	}

	private void RevealNext()
	{
		bool flag = ShopController.instance.NextFigureToReveal() != null;
		revealFigureNxtBtn.SetActive(false);
		if (flag)
		{
			homeButton.SetActive(false);
			retryButton.SetActive(false);
			changeGroup.SetActive(false);
			HideCheckOutButton();
			StartCoroutine(RevealNextFigure(false));
			return;
		}
		changeGroup.SetActive(true);
		if (ShopController.instance.figureReveal.gameObject.activeSelf)
		{
			ShopController.instance.figureReveal.figureRevealAnimator.Play("NewFigureReveal_Fig_outro");
			ShopController.instance.figureReveal.figureRevealScreenAnimator.Play("NewFigureReveal_Outro");
		}
		StartCoroutine(DeactivateRevealScreen(true));
	}

	[DebuggerHidden]
	private IEnumerator DeactivateRevealScreen(bool checkOut = true)
	{
		yield return new WaitForSeconds(1f);
		if (checkOut)
		{
			CheckOut();
		}
		ShopController.instance.figureReveal.gameObject.SetActive(false);
	}

	[DebuggerHidden]
	private IEnumerator RevealNextFigure(bool forceNewFigure = false)
	{
		ShopToyBox nextToReveal = ShopController.instance.NextFigureToReveal();
		ShopFigureReveal figureReveal = ShopController.instance.figureReveal;
		bool firstReveal = !figureReveal.gameObject.activeSelf;
		figureReveal.transform.position = ShopCart.instance.gameObject.transform.position;
		if (nextToReveal.isModChip)
		{
			if (!firstReveal)
			{
				figureReveal.figureRevealAnimator.Play("NewFigureReveal_Fig_outro");
				yield return new WaitForEndOfFrame();
				while (figureReveal.figureRevealAnimator.IsName("NewFigureReveal_Fig_outro") && figureReveal.figureRevealAnimator.NormalizedTime() < 0.9f)
				{
					yield return new WaitForEndOfFrame();
				}
			}
			nextToReveal.alreadyRevealed = true;
			nextToReveal.gameObject.SetActive(false);
			modchipReveal.gameObject.SetActive(true);
			modchipReveal.Init(nextToReveal.modchipSelectPortrait.modChip);
			modchipReveal.animator.Play("ModChip_Reveal_Intro", 0, 0f);
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_modchip_reveal", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
			yield return new WaitForEndOfFrame();
			yield return new WaitForTap();
			modchipReveal.animator.Play("ModChip_Reveal_Outro", 0, 0f);
			yield return new WaitForEndOfFrame();
			while (modchipReveal.animator.NormalizedTime() < 0.7f)
			{
				yield return new WaitForEndOfFrame();
			}
			modchipReveal.gameObject.SetActive(false);
			RevealNext();
			yield break;
		}
		yield return new WaitForEndOfFrame();
		figureReveal.transform.position = ShopCart.instance.gameObject.transform.position;
		if (!firstReveal)
		{
			figureReveal.figureRevealAnimator.Play("NewFigureReveal_Fig_outro");
			yield return new WaitForEndOfFrame();
			while (figureReveal.figureRevealAnimator.IsName("NewFigureReveal_Fig_outro") && figureReveal.figureRevealAnimator.NormalizedTime() < 0.9f)
			{
				yield return new WaitForEndOfFrame();
			}
		}
		figureReveal.figureRevealBoxGroupAnimator.Play("empty");
		bool isNewFigure = nextToReveal.isNewFigure();
		bool isMissionFigure = nextToReveal.isMissionFigure();
		bool showNewTag = ((!nextToReveal.blindBox || !isNewFigure) && isMissionFigure && !isNewFigure) ? false : (!nextToReveal.blindBox);
		figureReveal.newFigureBacking.SetActive(showNewTag);
		figureReveal.isGoldBox = nextToReveal.isGoldBox;
		if (!nextToReveal.blindBox)
		{
			figureReveal.RemoveBlindBox();
		}
		else
		{
			figureReveal.MakeBlindBox();
		}
		figureReveal.figureRevealToyBox.figureData = nextToReveal.figureData;
		figureReveal.figureRevealToyBox.UpdateBoxForCharacter(nextToReveal.charDef, true);
		nextToReveal.previouslyBlindBox = nextToReveal.blindBox;
		nextToReveal.blindBox = false;
		Player.instance.AcquireCharacter(nextToReveal.figureData.characterUID);
		if (figureReveal.figureRevealToyBox.figure != null)
		{
			figureReveal.figureRevealToyBox.figure.SetActive(false);
		}
		yield return new WaitForSeconds(0.2f);
		if (!firstReveal)
		{
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_newfigreveal_subsequentfigappear", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
		else
		{
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_newfigreveal_firstfigappear", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
		nextToReveal.gameObject.SetActive(false);
		figureReveal.gameObject.SetActive(true);
		figureReveal.figuresDiscoveredAmt.gameObject.transform.parent.gameObject.SetActive(isNewFigure);
		figureReveal.figuresDiscoveredAmt.text = Mathf.Max(0, Player.instance.charactersAcquired.Count - 1).ToString() + " /" + (GameManager.instance.characterDatabase.totalCharacters - 1).ToString();
		figureReveal.figuredRevealName.text = Language.Get(nextToReveal.charDef.characterNameKey, "NPCS,FIGS");
		Vector3 amountPosition = figureReveal.figuresDiscoveredAmt.gameObject.transform.position;
		amountPosition.x = GetComponent<Camera>().ViewportToWorldPoint(new Vector3(0.5f, 0f, 0f)).x;
		figureReveal.figuresDiscoveredAmt.gameObject.transform.parent.position = amountPosition;
		if (figureReveal.figureRevealToyBox.figure != null)
		{
			figureReveal.figureRevealToyBox.figure.transform.DOKill(false);
			figureReveal.figureRevealToyBox.figure.transform.localEulerAngles = new Vector3(nextToReveal.charDef.shopFigureRotationOffset.x, nextToReveal.charDef.shopFigureRotationOffset.y + 180f, nextToReveal.charDef.shopFigureRotationOffset.z);
		}
		if (firstReveal)
		{
			figureReveal.figureRevealAnimator.Play("NewFigureReveal_Fig_Intro");
			figureReveal.figureRevealScreenAnimator.Play("NewFigureReveal_Intro");
		}
		else
		{
			while (figureReveal.figureRevealAnimator.IsName("NewFigureReveal_Fig_Outro") && figureReveal.figureRevealAnimator.NormalizedTime() < 0.9f)
			{
				yield return new WaitForEndOfFrame();
			}
			figureReveal.figureRevealAnimator.Play("NewFigureReveal_Fig_Intro");
		}
		yield return new WaitForSeconds(0.1f);
		if (figureReveal.figureRevealToyBox.figure != null)
		{
			figureReveal.figureRevealToyBox.figure.SetActive(true);
		}
		float lastTimeWigglePlayed = Time.time;
		bool openBox = true;
		if (isMissionFigure)
		{
			yield return new WaitForSeconds(1f);
			PopupDialog dialog = ObjectPool.GetObjectFromResource<PopupDialog>("Prefabs/GUI/PopUP_MissionFigureWindow", Vector3.zero, false);
			dialog.transform.parent = base.transform;
			dialog.gameObject.SetLayerRecursively(LayerMask.NameToLayer("UI"));
			dialog.transform.localPosition = new Vector3(0f, 0f, -300f);
			dialog.headerText.text = Language.Get("HOLDIT", "MENUS,GUI");
			dialog.descriptionText.text = Language.Get("MISSIONMINTBOX", "MENUS,GUI");
			dialog.gameObject.SetActive(true);
			if (nextToReveal.OnlyGiveFigureToMission())
			{
				dialog.LayoutOnlyConfirmButton();
			}
			yield return new WaitForSeconds(1f);
			while (dialog.gameObject.activeSelf)
			{
				yield return null;
			}
			if (dialog.isConfirmed)
			{
				openBox = false;
				GameObject figureBoxCopy = Object.Instantiate(figureReveal.figureRevealToyBox.gameObject);
				figureReveal.figureRevealScreenAnimator.Play("NewFigureReveal_Outro");
				figureBoxCopy.transform.position = figureReveal.figureRevealToyBox.transform.position;
				figureBoxCopy.gameObject.SetLayerRecursively(LayerMask.NameToLayer("UI"));
				figureBoxCopy.transform.position = GetComponent<Camera>().ScreenToWorldPoint(ShopCart.instance.camera.WorldToScreenPoint(figureReveal.figureRevealToyBox.transform.position));
				figureBoxCopy.transform.localScale = new Vector3(150f, 150f, 150f);
				GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_bean_collect", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
				figureBoxCopy.transform.DOMove(missionFlagTarget.position, 0.5f).SetEase(Ease.OutSine).OnComplete(delegate
				{
					figureBoxCopy.gameObject.SetActive(false);
				});
				figureReveal.figureRevealAnimator.transform.localScale = Vector3.zero;
				figureBoxCopy.transform.DOScale(Vector3.zero, 0.5f).SetEase(Ease.OutSine);
				Character tempCharacter = new Character(nextToReveal.charDef.uid);
				tempCharacter.Init(CharacterRoller.RollCharacterData(GameManager.instance.characterDatabase.GetCharacter(nextToReveal.charDef.uid), tempCharacter.uid, nextToReveal.charDef.uid, 1));
				missionFlag.CheckCharacterAdded(tempCharacter);
				revealFigureNxtBtn.SetActive(false);
				while (figureBoxCopy.gameObject.activeSelf)
				{
					figureReveal.figureRevealToyBox.gameObject.SetActive(false);
					yield return null;
				}
				yield return new WaitForSeconds(2f);
				figureReveal.gameObject.SetActive(false);
				figureReveal.figureRevealAnimator.transform.localScale = Vector3.one;
				nextToReveal.inCart = false;
				ShopToyBox toyBox = nextToReveal.GetComponent<ShopToyBox>();
				Player.instance.AddFigureToPurchaseData(ShopController.inventory.name, string.Concat(new string[5]
				{
					toyBox.hangerRack.ToString(),
					"-",
					toyBox.hangerNumber.ToString(),
					"-",
					toyBox.hangerSpot.ToString()
				}));
				Player.instance.RemoveCurrency(toyBox.Cost());
				RevealNextButton();
			}
		}
		if (!openBox)
		{
			yield break;
		}
		figureReveal.waitToOpenBox = true;
		while (figureReveal.waitToOpenBox)
		{
			yield return new WaitForEndOfFrame();
		}
		figureReveal.figureRevealAnimator.Play("NewFigureReveal_Fig_Tap");
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_newfigreveal_open", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		yield return new WaitForSeconds(1.6f);
		if (!string.IsNullOrEmpty(nextToReveal.charDef.shopRevealNameSoundPath))
		{
			GFAudioManager.instance.PlayClipFromResources(nextToReveal.charDef.shopRevealNameSoundPath, GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
		yield return new WaitForSeconds(0.6f);
		revealFigureNxtBtn.SetActive(true);
		figureReveal.figuresDiscoveredAmt.text = Player.instance.charactersAcquired.Count.ToString() + "/" + (GameManager.instance.characterDatabase.totalCharacters - 1).ToString();
		figureReveal.figureRevealToyBox.figure.transform.DOLocalRotate(new Vector3(0f, 900f, 0f), 25f, RotateMode.FastBeyond360);
	}

	public void RevealFreeFigure()
	{
		ShopToyBox freeFigureToReveal = ShopController.instance.GetFreeFigureToReveal();
		freeFigureReveal = true;
		if (freeFigureToReveal != null)
		{
			revealFigureNxtBtn.SetActive(false);
			homeButton.SetActive(false);
			retryButton.SetActive(false);
			changeGroup.SetActive(false);
			HideCheckOutButton();
			StartCoroutine(RevealNextFigure(false));
		}
	}

	public void ShowCinemaBars(float t)
	{
		cinemaBarTop.ShowCinemaBars(t);
		cinemaBarBottom.ShowCinemaBars(t);
	}

	public void HideCinemaBars(float t)
	{
		cinemaBarTop.HideCinemaBars(t, 0f);
		cinemaBarBottom.HideCinemaBars(t, 0f);
	}

	private void CheckOutButtonDown()
	{
		ShopController.instance.initialTouchOnButton = true;
	}

	private void CheckOutButtonUp()
	{
		ShopController.instance.initialTouchOnButton = false;
	}

	private void CartArrowPressedDown()
	{
		ShopController.instance.initialTouchOnButton = true;
	}

	private void CartArrowPressedUp()
	{
		ShopController.instance.initialTouchOnButton = false;
	}

	private void CartArrowPressed()
	{
		ShopController.instance.CartArrowPressed();
	}

	private void RestartShopScene()
	{
		ShopController.fromRetry = true;
		SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().name);
	}

	private void ExitToTitansTower()
	{
		ShopController.newsFlashUID = -1;
		Player.instance.RemoveCurrencyTickets(Player.instance.currencyTickets);
		LoadingScreenCover.LoadScene("TitanTower", true, null);
	}

	private void ExitShop()
	{
		ShopController.newsFlashUID = -1;
		Player.instance.RemoveCurrencyTickets(Player.instance.currencyTickets);
		LoadingScreenCover.LoadScene(GameManager.instance.gameSettings.citySceneName, true, null);
	}
}
