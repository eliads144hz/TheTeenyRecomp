using UnityEngine;
using UnityEngine.UI;

public class ParentalControl : MonoBehaviour
{
	private int value1;

	private int value2;

	private int result;

	public Text mathOperation;

	public InputField userResult;

	public GameObject popUp;

	public TitanTowerController ttController;

	public GameObject blockoutImage;

	public GameObject TopMenu;

	public GameObject ExitButton;

	// Translated from decompiled-clean (export left it empty): the shipped game opens Game Link directly, the age-gate quiz is never shown.
	public void Show()
	{
		ttController.ShowGameLinkMenu();
	}

	public void OnClickAccept()
	{
	}

	private void AnswerSuccess()
	{
	}

	private void AnswerFail()
	{
	}

	public void Close()
	{
	}
}
