using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(UnityEngine.Canvas))]
public class PPToUCanvasHelper : MonoBehaviour
{
	public static UnityEvent onOrientationChange;

	public static UnityEvent onResolutionChange;

	private static List<PPToUCanvasHelper> helpers;

	private static bool screenChangeVarsInitialized;

	private static ScreenOrientation lastOrientation;

	private static Vector2 lastResolution;

	private static Rect lastSafeArea;

	private Canvas canvas;

	private RectTransform rectTransform;

	private RectTransform safeAreaTransform;

	public static bool isLandscape { get; private set; }

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void ApplySafeArea()
	{
	}

	private void OnDestroy()
	{
	}

	private static void OrientationChanged()
	{
	}

	private static void ResolutionChanged()
	{
	}

	private static void SafeAreaChanged()
	{
	}

	public static Vector2 GetCanvasSize()
	{
		return default(Vector2);
	}

	public static Vector2 GetSafeAreaSize()
	{
		return default(Vector2);
	}
}
