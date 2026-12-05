using UnityEngine;

public class TitleScreen : MonoBehaviour
{
	public tk2dUIItem settingsButton;

	public tk2dUIItem introButton;

	public tk2dUIItem goButton;

	public Animator goAnimator;

	public Animator titleAnimator;

	private bool outroStarted;

	private void Start()
	{
		goButton.OnDown += GoButton_OnDown;
	}

	private void GoButton_OnDown()
	{
		goAnimator.Play("TitleScreen_Button_downstate", 0, 0f);
	}

	public void PlayOutro()
	{
		goAnimator.Play("TitleScreen_Button_downstate_outro", 0, 0f);
		titleAnimator.Play("TitleScreen_Logo_Outro", 0, 0f);
	}

	public bool IsOutroFinished()
	{
		return goAnimator.NormalizedTime() >= 0.99f && titleAnimator.NormalizedTime() >= 0.99f;
	}
}
