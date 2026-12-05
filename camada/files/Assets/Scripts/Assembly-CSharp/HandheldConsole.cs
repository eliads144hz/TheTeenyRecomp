using UnityEngine;

public class HandheldConsole : MonoBehaviour
{
	public Animator animator;

	public Transform joystick;

	public Transform aButton;

	public Transform bButton;

	public Transform startButton;

	public PreBattleArrow leftArrow;

	public PreBattleArrow centerArrow;

	public PreBattleArrow rightArrow;

	public Renderer leftEffect;

	public Renderer centerEffect;

	public Renderer rightEffect;

	public Renderer leftCircle;

	public Renderer centerCircle;

	public Renderer rightCircle;

	public GameObject classCircle;

	private PreBattleArrow[] _arrows;

	public PreBattleArrow[] arrows
	{
		get
		{
			return _arrows;
		}
	}

	private void Awake()
	{
		leftEffect.enabled = false;
		centerEffect.enabled = false;
		rightEffect.enabled = false;
		_arrows = new PreBattleArrow[3] { centerArrow, leftArrow, rightArrow };
	}

	public void ShowArrows()
	{
		if (leftArrow.character == null)
		{
			leftArrow.sprite.gameObject.SetActive(true);
		}
		if (centerArrow.character == null)
		{
			centerArrow.sprite.gameObject.SetActive(true);
		}
		if (rightArrow.character == null)
		{
			rightArrow.sprite.gameObject.SetActive(true);
		}
	}

	public void HideArrows()
	{
		leftArrow.sprite.gameObject.SetActive(false);
		centerArrow.sprite.gameObject.SetActive(false);
		rightArrow.sprite.gameObject.SetActive(false);
	}
}
