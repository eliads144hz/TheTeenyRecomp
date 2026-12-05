using UnityEngine;

public class BattleSetupController : MonoBehaviour
{
	public Animator player1Animator;

	public Animator player2Animator;

	public Animator player1CameraAnimator;

	public Animator player2CameraAnimator;

	public SplitCameras splitCameras;

	private bool isPlaying;

	private bool isPlayer1 = true;

	public void PlayAnimation(string stateName, bool isPlayer1)
	{
		if (isPlaying)
		{
			return;
		}
		Animator animator = isPlayer1 ? player1Animator : player2Animator;
		Animator animator2 = isPlayer1 ? player1CameraAnimator : player2CameraAnimator;
		animator.Play(stateName);
		animator2.Play(Animator.StringToHash(stateName), -1);
	}

	private void OnSequenceComplete()
	{
		isPlaying = false;
	}

	private void Update()
	{
		if (Input.GetMouseButtonDown(0) && !isPlaying)
		{
			PlayAnimation((Random.value < 0.5f) ? "birdarang" : "heroic pose", isPlayer1);
			isPlayer1 = !isPlayer1;
		}
	}
}
