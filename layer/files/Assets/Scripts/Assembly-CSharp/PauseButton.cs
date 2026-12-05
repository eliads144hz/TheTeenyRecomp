using UnityEngine;

public class PauseButton : MonoBehaviour
{
	public tk2dUIItem uiItem;

	private void Awake()
	{
		if (uiItem == null)
		{
			uiItem = GetComponent<tk2dUIItem>();
		}
	}

	private void Reset()
	{
		uiItem = GetComponent<tk2dUIItem>();
	}

	private void Start()
	{
		PauseManager.instance.Paused += HandlePaused;
	}

	private void OnDestroy()
	{
		PauseManager.instance.Paused -= HandlePaused;
	}

	private void OnEnable()
	{
		uiItem.OnDown += HandleOnDown;
	}

	private void OnDisable()
	{
		uiItem.OnDown -= HandleOnDown;
	}

	private void HandleOnDown()
	{
		PauseManager.instance.Pause();
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_gui_pausebutton", GFAudioManager.SFX_GROUP);
	}

	private void HandlePaused(bool pauseStatus)
	{
		base.gameObject.SetActive(!pauseStatus);
	}
}
