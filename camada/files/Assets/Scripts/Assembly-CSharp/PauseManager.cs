using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
	private static bool applicationDidQuit;

	private Action<bool> Paused__BackingField;

	private bool _isPaused;

	private bool _isEnabled = true;

	private static PauseManager _instance;

	public bool isPaused
	{
		get
		{
			return _isPaused;
		}
	}

	public bool isEnabled
	{
		get
		{
			return _isEnabled;
		}
		set
		{
			if (_isEnabled != value)
			{
				_isEnabled = value;
			}
		}
	}

	public static PauseManager instance
	{
		get
		{
			if (_instance == null && !applicationDidQuit)
			{
				_instance = new GameObject("PauseManager").AddComponent<PauseManager>();
			}
			return _instance;
		}
	}

	public event Action<bool> Paused
	{
		add
		{
			Paused__BackingField = (Action<bool>)Delegate.Combine(Paused__BackingField, value);
		}
		remove
		{
			Paused__BackingField = (Action<bool>)Delegate.Remove(Paused__BackingField, value);
		}
	}

	private void Awake()
	{
		_instance = this;
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	private void OnApplicationPause(bool pauseStatus)
	{
		if (pauseStatus)
		{
			Pause();
		}
	}

	private void OnApplicationQuit()
	{
		applicationDidQuit = true;
	}

	public void Pause()
	{
		string sceneName = SceneManager.GetActiveScene().name;
		if (sceneName.Equals("ShopTest") || sceneName.Equals("PreBattle") || sceneName.Equals("Loading"))
		{
			return;
		}
		if (TitleScreenController.instance != null && TitleScreenController.instance.titleScreenActive)
		{
			return;
		}
		if (LoadingScreenCover.isLoading)
		{
			return;
		}
		if (DialogueTree.instance != null && DialogueTree.instance.gameObject.activeInHierarchy)
		{
			return;
		}
		if (Tutorial.instance != null && Tutorial.instance.isActive)
		{
			return;
		}
		if (_isEnabled && !_isPaused)
		{
			_isPaused = true;
			if (Paused__BackingField != null)
			{
				Paused__BackingField(true);
			}
		}
	}

	public void Resume()
	{
		if (_isEnabled && _isPaused)
		{
			_isPaused = false;
			if (Paused__BackingField != null)
			{
				Paused__BackingField(false);
			}
		}
	}

	public void Toggle()
	{
		if (!_isPaused)
		{
			Pause();
		}
		else
		{
			Resume();
		}
	}
}
