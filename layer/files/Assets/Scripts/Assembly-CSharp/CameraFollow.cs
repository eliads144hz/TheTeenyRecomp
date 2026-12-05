using UnityEngine;

public class CameraFollow : MonoBehaviour
{
	public Transform follow;

	public bool approach;

	public float approachFactor = 8f;

	private Vector3 offset;

	private void Awake()
	{
		if (follow != null)
		{
			offset = base.transform.position - follow.position;
		}
	}

	private void Start()
	{
		if (PlayerPrefs.HasKey("CameraApproach"))
		{
			approach = PlayerPrefs.GetInt("CameraApproach") == 1;
		}
	}

	private void OnApplicationPause(bool pauseStatus)
	{
		if (!pauseStatus && PlayerPrefs.HasKey("CameraApproach"))
		{
			approach = PlayerPrefs.GetInt("CameraApproach") == 1;
		}
	}

	private void LateUpdate()
	{
		if (follow != null)
		{
			if (!approach)
			{
				base.transform.position = follow.position + offset;
			}
			else
			{
				base.transform.position = Vector3.Lerp(base.transform.position, follow.position + offset, Time.deltaTime * approachFactor);
			}
		}
	}
}
