using System;
using UnityEngine;

public class tk2dCameraAnchorOffsetDeviceOverride : MonoBehaviour
{
	public enum MatchBy
	{
		Resolution = 0,
		AspectRatio = 1
	}

	[Serializable]
	public class OffsetOverride
	{
		public MatchBy matchBy;

		public Vector2 matchValue;

		public Vector2 offset;
	}

	public tk2dCameraAnchor cameraAnchor;

	public Vector2 offset;

	private string deviceModel;

	public Vector2 Offset
	{
		get
		{
			if (Screen.height != 2436 && Screen.height != 609 && Screen.height != 1792 && deviceModel != "iPhone11,8" && Screen.safeArea.height >= (float)Screen.height)
			{
				return Vector2.zero;
			}
			return offset;
		}
	}

	private void Awake()
	{
		if (cameraAnchor == null)
		{
			cameraAnchor = GetComponent<tk2dCameraAnchor>();
		}
		deviceModel = SystemInfo.deviceModel;
	}

	private void Start()
	{
		ForceOffsetUpdate();
	}

	public void ForceOffsetUpdate()
	{
		cameraAnchor.AnchorOffsetPixels = Offset;
		cameraAnchor.ForceUpdateTransform();
	}
}
