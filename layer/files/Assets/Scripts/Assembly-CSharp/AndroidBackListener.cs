using UnityEngine;

public class AndroidBackListener : MonoBehaviour
{
	public static float lastUsed;

	public static bool lastInputNotUsed;

	public static bool inputDirty;

	public bool highPriotity;

	public int priorityNumber;

	private bool paused;

	private void OnEnable()
	{
		PauseManager.instance.Paused += HandleOnPaused;
		paused = PauseManager.instance.isPaused;
	}

	private void OnDisable()
	{
		PauseManager.instance.Paused -= HandleOnPaused;
	}

	private void HandleOnPaused(bool isPaused)
	{
		paused = isPaused;
	}

	private void Start()
	{
	}

	private bool isButtonAvailable(AndroidBackListener button)
	{
		bool flag = false;
		if ((bool)button.gameObject.GetComponent<BoxCollider>() && button.gameObject.GetComponent<tk2dUIItem>().enabled)
		{
			flag = button.gameObject.GetComponent<BoxCollider>().enabled;
		}
		if ((bool)button.gameObject.GetComponent<BoxCollider2D>() && button.gameObject.GetComponent<tk2dUIItem>().enabled)
		{
			flag = button.gameObject.GetComponent<BoxCollider2D>().enabled;
		}
		return flag & (button.gameObject.transform.lossyScale.x >= 0.01f) & button.gameObject.activeInHierarchy;
	}

	private void Update()
	{
		if (((Input.GetKeyDown(KeyCode.Escape) && !PortKeys.Quiet() /* Port-only: Esc cancels a key capture only (PortControls) */) || PortKeys.Pressed(PortKeys.Pause)) && !inputDirty && (Time.time - lastUsed > 0.01f || paused)) // Port-only: pad Menu/Start = Esc
		{
			lastUsed = Time.time;
			lastInputNotUsed = false;
			inputDirty = true;
		}
		if (!inputDirty)
		{
			return;
		}
		AndroidBackListener[] array = Object.FindObjectsOfType<AndroidBackListener>();
		int num = 0;
		for (int i = 0; i < array.Length; i++)
		{
			if (isButtonAvailable(array[i]))
			{
				num = Mathf.Max(array[i].priorityNumber, num);
			}
		}
		for (int j = 0; j < array.Length; j++)
		{
			if (array[j].highPriotity && array[j].priorityNumber == num && isButtonAvailable(array[j]) && inputDirty)
			{
				inputDirty = false;
				lastInputNotUsed = false;
				array[j].gameObject.GetComponent<tk2dUIItem>().SimulateClick();
			}
		}
		for (int k = 0; k < array.Length; k++)
		{
			if (isButtonAvailable(array[k]) && inputDirty)
			{
				inputDirty = false;
				lastInputNotUsed = false;
				array[k].gameObject.GetComponent<tk2dUIItem>().SimulateClick();
			}
		}
		lastInputNotUsed = inputDirty;
		inputDirty = false;
	}
}
