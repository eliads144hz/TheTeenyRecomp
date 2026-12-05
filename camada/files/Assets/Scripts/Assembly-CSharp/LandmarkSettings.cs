using System;

[Serializable]
public class LandmarkSettings
{
	public bool visible;

	public bool snapToEdge;

	public bool showTail;

	public bool hideWhenInView;

	public bool hideAtMinScale;

	public float scaleFactor;

	public float minScale;

	public float maxScale;
}
