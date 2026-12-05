using UnityEngine;

public class ObjectDisabler : MonoBehaviour
{
	private static int totalIndex;

	private Vector2 renderRange;

	private int checkIndex;

	private bool disabled;

	private float lastCheck;

	private float distanceFactor;

	public GameObject objectToDisable;

	private Camera _mainCamera;

	private Camera mainCamera
	{
		get
		{
			return null;
		}
	}

	private void Start()
	{
	}

	private void Update()
	{
	}
}
