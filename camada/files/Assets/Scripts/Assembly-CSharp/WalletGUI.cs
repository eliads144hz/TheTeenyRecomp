using TMPro;
using UnityEngine;

public class WalletGUI : MonoBehaviour
{
	public Animator animator;

	public bool cityWallet;

	public TextMeshPro totalText;

	public ParticleAttractor particleAttractor;

	public tk2dBaseSprite coinSprite;

	public tk2dBaseSprite ticketSprite;

	public float displayTime = 3f;

	private int total;

	private int totalTickets;

	private float displayTimeCounter;

	public bool isShown
	{
		get
		{
			return !animator.GetCurrentAnimatorStateInfo(0).IsName("Hidden");
		}
	}

	public bool isHidden
	{
		get
		{
			return animator.GetCurrentAnimatorStateInfo(0).IsName("Hidden");
		}
	}

	private void Awake()
	{
		total = Player.instance.currency;
		totalText.text = total.ToString();
		UpdateCurrencySprite();
		if (cityWallet)
		{
			Player.instance.CurrencyUpdated += CurrencyUpdated;
		}
	}

	private void OnDestory()
	{
		if (cityWallet)
		{
			Player.instance.CurrencyUpdated -= CurrencyUpdated;
		}
	}

	private void CurrencyUpdated(int currency)
	{
		if (FlashSaleController.instance != null && FlashSaleController.instance.FlashSaleActive)
		{
			SetTotalText(totalTickets.ToString());
			return;
		}
		total = Player.instance.currency;
		SetTotalText(total.ToString());
	}

	private void Update()
	{
		if (!cityWallet && displayTimeCounter > 0f)
		{
			displayTimeCounter -= Time.deltaTime;
			if (displayTimeCounter < 0f)
			{
				displayTimeCounter = 0f;
				Hide();
			}
		}
	}

	public void Show()
	{
		if (!cityWallet)
		{
			animator.Play("Show");
		}
		UpdateCurrencySprite();
	}

	public void Hide()
	{
		if (isShown)
		{
			animator.Play("Hide");
		}
	}

	public void AddToWallet(int amount)
	{
		if (FlashSaleController.instance != null && FlashSaleController.instance.FlashSaleActive)
		{
			if (amount < 0)
			{
				Player.instance.RemoveCurrency(amount);
			}
			else
			{
				Player.instance.AddCurrency(amount);
			}
			total += amount;
			total = Mathf.Max(total, 0);
			PlayBumpAnimation();
			return;
		}
		Show();
		displayTimeCounter = displayTime;
		AddToTotal(amount);
	}

	public void AddToWalletDontShow(int amount)
	{
		displayTimeCounter = displayTime;
		AddToTotal(amount);
	}

	public void AddToWalletTickets(int amount, bool show = true)
	{
		if (show)
		{
			Show();
		}
		displayTimeCounter = displayTime;
		AddToTotalTickets(amount);
	}

	private void AddToTotal(int amount)
	{
		if (amount < 0)
		{
			Player.instance.RemoveCurrency(-amount);
		}
		else
		{
			Player.instance.AddCurrency(amount);
		}
		if (!cityWallet)
		{
			total += amount;
		}
		total = Mathf.Max(total, 0);
		totalText.text = total.ToString();
		PlayBumpAnimation();
	}

	private void AddToTotalTickets(int amount)
	{
		if (amount < 0)
		{
			Player.instance.RemoveCurrencyTickets(-amount);
		}
		else
		{
			Player.instance.AddCurrencyTickets(amount);
		}
		totalTickets += amount;
		totalTickets = Mathf.Max(totalTickets, 0);
		totalText.text = totalTickets.ToString();
		PlayBumpAnimation();
	}

	private void PlayBumpAnimation()
	{
		if (!cityWallet)
		{
			if (isShown)
			{
				animator.Play("Bump", 0, 0f);
			}
		}
		else
		{
			animator.Play("WalletCity_Bump", 0, 0f);
		}
	}

	public void BumpAmount(int amount)
	{
		if (!cityWallet)
		{
			return;
		}
		total += amount;
		if (FlashSaleController.instance != null && !FlashSaleController.instance.FlashSaleActive)
		{
			totalText.text = total.ToString();
		}
		animator.Play("WalletCity_Bump", 0, 0f);
	}

	public void UpdateCurrencySprite()
	{
		if (FlashSaleController.instance != null && (FlashSaleController.instance.FlashSaleActive || FlashSaleController.instance.IntroSequenceActive))
		{
			coinSprite.gameObject.SetActive(false);
			if (ticketSprite != null)
			{
				ticketSprite.gameObject.SetActive(true);
			}
			SetTotalText(totalTickets.ToString());
		}
		else
		{
			coinSprite.gameObject.SetActive(true);
			if (ticketSprite != null)
			{
				ticketSprite.gameObject.SetActive(false);
			}
			SetTotalText(total.ToString());
		}
	}

	private void SetTotalText(string newText)
	{
		totalText.text = newText;
	}

	public void Add200Coins()
	{
		if (FlashSaleController.instance != null && FlashSaleController.instance.FlashSaleActive)
		{
			Player.instance.AddCurrency(200);
			total += 200;
			total = Mathf.Max(total, 0);
			PlayBumpAnimation();
			return;
		}
		Show();
		displayTimeCounter = displayTime;
		AddToTotal(200);
	}
}
