using UnityEngine;
using UnityEngine.SceneManagement;

public class DefeatScreen : MonoBehaviour
{
	public tk2dSprite headerSprite;

	public tk2dUIItem homeButton;

	public tk2dUIItem retryButton;

	private void OnEnable()
	{
		homeButton.OnClick += HandleOnHomeClick;
		retryButton.OnClick += HandleOnRetryClick;
	}

	private void OnDisable()
	{
		homeButton.OnClick -= HandleOnHomeClick;
		retryButton.OnClick -= HandleOnRetryClick;
	}

	private void HandleOnHomeClick()
	{
		SaveUtility.SetString("AFTER_BATTLE_CONVO", string.Empty, false);
		LoadingScreenCover.LoadScene(GameManager.instance.gameSettings.citySceneName, true, null);
	}

	private void HandleOnRetryClick()
	{
		LoadingScreenCover.LoadScene(SceneManager.GetActiveScene().name, true, null);
	}
}
