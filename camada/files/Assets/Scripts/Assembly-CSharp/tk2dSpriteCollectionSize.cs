using System;

[Serializable]
public class tk2dSpriteCollectionSize
{
	public enum Type
	{
		Explicit = 0,
		PixelsPerMeter = 1
	}

	public Type type = Type.PixelsPerMeter;

	public float orthoSize = 10f;

	public float pixelsPerMeter = 100f;

	public float width = 960f;

	public float height = 640f;

	public float OrthoSize
	{
		get
		{
			if (type == Type.PixelsPerMeter)
			{
				return 0.5f;
			}
			return orthoSize;
		}
	}

	public float TargetHeight
	{
		get
		{
			if (type == Type.PixelsPerMeter)
			{
				return pixelsPerMeter;
			}
			return height;
		}
	}

	public static tk2dSpriteCollectionSize Explicit(float orthoSize, float targetHeight)
	{
		return ForResolution(orthoSize, targetHeight, targetHeight);
	}

	public static tk2dSpriteCollectionSize PixelsPerMeter(float pixelsPerMeter)
	{
		tk2dSpriteCollectionSize s = new tk2dSpriteCollectionSize();
		s.type = Type.PixelsPerMeter;
		s.pixelsPerMeter = pixelsPerMeter;
		return s;
	}

	public static tk2dSpriteCollectionSize ForResolution(float orthoSize, float width, float height)
	{
		tk2dSpriteCollectionSize s = new tk2dSpriteCollectionSize();
		s.type = Type.Explicit;
		s.orthoSize = orthoSize;
		s.width = width;
		s.height = height;
		return s;
	}

	public static tk2dSpriteCollectionSize ForTk2dCamera()
	{
		tk2dSpriteCollectionSize s = new tk2dSpriteCollectionSize();
		s.type = Type.PixelsPerMeter;
		s.pixelsPerMeter = 1f;
		return s;
	}

	public static tk2dSpriteCollectionSize ForTk2dCamera(tk2dCamera camera)
	{
		tk2dSpriteCollectionSize s = new tk2dSpriteCollectionSize();
		tk2dCameraSettings cameraSettings = camera.SettingsRoot.CameraSettings;
		if (cameraSettings.projection == tk2dCameraSettings.ProjectionType.Orthographic)
		{
			switch (cameraSettings.orthographicType)
			{
			case tk2dCameraSettings.OrthographicType.PixelsPerMeter:
				s.type = Type.PixelsPerMeter;
				s.pixelsPerMeter = cameraSettings.orthographicPixelsPerMeter;
				break;
			case tk2dCameraSettings.OrthographicType.OrthographicSize:
				s.type = Type.Explicit;
				s.height = camera.nativeResolutionHeight;
				s.orthoSize = cameraSettings.orthographicSize;
				break;
			}
		}
		else if (cameraSettings.projection == tk2dCameraSettings.ProjectionType.Perspective)
		{
			s.type = Type.PixelsPerMeter;
			s.pixelsPerMeter = 100f;
		}
		return s;
	}

	public static tk2dSpriteCollectionSize Default()
	{
		return PixelsPerMeter(100f);
	}

	public void CopyFromLegacy(bool useTk2dCamera, float orthoSize, float targetHeight)
	{
		if (useTk2dCamera)
		{
			type = Type.PixelsPerMeter;
			pixelsPerMeter = 1f;
		}
		else
		{
			type = Type.Explicit;
			height = targetHeight;
			this.orthoSize = orthoSize;
		}
	}

	public void CopyFrom(tk2dSpriteCollectionSize source)
	{
		type = source.type;
		width = source.width;
		height = source.height;
		orthoSize = source.orthoSize;
		pixelsPerMeter = source.pixelsPerMeter;
	}
}
