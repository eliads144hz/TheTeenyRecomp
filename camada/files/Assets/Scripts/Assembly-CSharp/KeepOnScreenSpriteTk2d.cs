using TMPro;
using UnityEngine;

public class KeepOnScreenSpriteTk2d : MonoBehaviour
{
	public Transform holder;

	public tk2dBaseSprite boundsSprite;

	public tk2dTextMesh boundsTextMesh;

	public TextMeshPro boundsTMPro;

	public Vector2 padding;

	public bool useWorldCoordinates;

	public bool checkHorizontal = true;

	public bool checkVertical = true;

	private tk2dCamera _cameraTk2d;

	private Camera _camera;

	private Vector3 _originalPosition;

	private Vector3 previousPosition;

	private Vector3 previousTransformScale;

	private Vector3 previousHolderScale;

	private Vector3 previousScale;

	private Vector3 previousBoundsPosition;

	private bool isDirty;

	private void OnEnable()
	{
		isDirty = true;
	}

	private void Start()
	{
		ResetCameras();
		_originalPosition = holder.localPosition;
		previousPosition = base.transform.position;
		previousTransformScale = base.transform.localScale;
		previousHolderScale = holder.localScale;
		if (boundsSprite != null)
		{
			previousScale = boundsSprite.scale;
		}
		else if (boundsTextMesh != null)
		{
			previousScale = boundsTextMesh.scale;
		}
		else
		{
			previousScale = boundsTMPro.transform.localScale;
		}
		if (boundsSprite != null)
		{
			previousBoundsPosition = boundsSprite.transform.position;
		}
		else if (boundsTextMesh != null)
		{
			previousBoundsPosition = boundsTextMesh.transform.position;
		}
		else
		{
			previousBoundsPosition = boundsTMPro.transform.position;
		}
	}

	private void LateUpdate()
	{
		if (isDirty || base.transform.position != previousPosition || base.transform.localScale != previousTransformScale || holder.localScale != previousHolderScale || IsBoundsDirty())
		{
			isDirty = false;
			Vector3 zero = Vector3.zero;
			float x = zero.x;
			float y = zero.y;
			holder.localPosition = _originalPosition;
			if (!useWorldCoordinates)
			{
				Rect pixelRect = _camera.pixelRect;
				Bounds bounds = GetBounds();
				Vector3 min = Vector3.zero;
				Vector3 max = Vector3.zero;
				if (boundsSprite != null)
				{
					min = _camera.WorldToScreenPoint(boundsSprite.transform.TransformPoint(bounds.min));
					max = _camera.WorldToScreenPoint(boundsSprite.transform.TransformPoint(bounds.max));
				}
				else if (boundsTextMesh != null)
				{
					min = _camera.WorldToScreenPoint(boundsTextMesh.transform.TransformPoint(bounds.min));
					max = _camera.WorldToScreenPoint(boundsTextMesh.transform.TransformPoint(bounds.max));
				}
				else if (boundsTMPro != null)
				{
					min = _camera.WorldToScreenPoint(boundsTMPro.transform.TransformPoint(bounds.min));
					max = _camera.WorldToScreenPoint(boundsTMPro.transform.TransformPoint(bounds.max));
				}
				if (checkHorizontal)
				{
					if (max.x > pixelRect.width - padding.x)
					{
						x = _camera.ScreenToWorldPoint(new Vector3(pixelRect.width - padding.x, 0f)).x - _camera.ScreenToWorldPoint(new Vector3(max.x, 0f)).x;
					}
					else if (min.x < padding.x)
					{
						x = _camera.ScreenToWorldPoint(new Vector3(padding.x, 0f)).x - _camera.ScreenToWorldPoint(new Vector3(min.x, 0f)).x;
					}
				}
				if (checkVertical)
				{
					if (max.y > pixelRect.height - padding.y)
					{
						y = _camera.ScreenToWorldPoint(new Vector3(0f, pixelRect.height - padding.y)).y - _camera.ScreenToWorldPoint(new Vector3(0f, max.y)).y;
					}
					else if (min.y < padding.y)
					{
						y = _camera.ScreenToWorldPoint(new Vector3(0f, padding.y)).y - _camera.ScreenToWorldPoint(new Vector3(0f, min.y)).y;
					}
				}
			}
			else
			{
				Rect screenExtents = _cameraTk2d.ScreenExtents;
				screenExtents.x = screenExtents.x + _cameraTk2d.transform.position.x;
				screenExtents.y = screenExtents.y + _cameraTk2d.transform.position.y;
				Bounds bounds2 = GetBounds();
				Vector3 min2 = Vector3.zero;
				Vector3 max2 = Vector3.zero;
				if (boundsSprite != null)
				{
					min2 = boundsSprite.transform.TransformPoint(bounds2.min);
					max2 = boundsSprite.transform.TransformPoint(bounds2.max);
				}
				else if (boundsTextMesh != null)
				{
					min2 = boundsTextMesh.transform.TransformPoint(bounds2.min);
					max2 = boundsTextMesh.transform.TransformPoint(bounds2.max);
				}
				else if (boundsTMPro != null)
				{
					min2 = boundsTMPro.transform.TransformPoint(bounds2.min);
					max2 = boundsTMPro.transform.TransformPoint(bounds2.max);
				}
				if (checkHorizontal)
				{
					if (max2.x > screenExtents.xMax - padding.x)
					{
						x = new Vector3(screenExtents.xMax - padding.x, 0f).x - new Vector3(max2.x, 0f).x;
					}
					else if (min2.x < screenExtents.xMin + padding.x)
					{
						x = new Vector3(screenExtents.xMin + padding.x, 0f).x - new Vector3(min2.x, 0f).x;
					}
				}
				if (checkVertical)
				{
					if (max2.y > screenExtents.yMax - padding.y)
					{
						y = new Vector3(0f, screenExtents.yMax - padding.y).y - new Vector3(0f, max2.y).y;
					}
					else if (min2.y < screenExtents.yMin + padding.y)
					{
						y = new Vector3(0f, screenExtents.yMin + padding.y).y - new Vector3(0f, min2.y).y;
					}
				}
			}
			holder.localPosition = holder.localPosition + new Vector3(x, y, zero.z);
		}
		previousPosition = base.transform.position;
		previousTransformScale = base.transform.localScale;
		previousHolderScale = holder.localScale;
		if (boundsSprite != null)
		{
			previousScale = boundsSprite.scale;
		}
		else if (boundsTextMesh != null)
		{
			previousScale = boundsTextMesh.scale;
		}
		else
		{
			previousScale = boundsTMPro.transform.localScale;
		}
		if (boundsSprite != null)
		{
			previousBoundsPosition = boundsSprite.transform.position;
		}
		else if (boundsTextMesh != null)
		{
			previousBoundsPosition = boundsTextMesh.transform.position;
		}
		else
		{
			previousBoundsPosition = boundsTMPro.transform.position;
		}
	}

	public void ResetCameras()
	{
		GameObject go = ((boundsSprite != null) ? boundsSprite.gameObject : ((!(boundsTextMesh != null)) ? boundsTMPro.gameObject : boundsTextMesh.gameObject));
		_camera = CameraUtility.GetCameraRenderingObject(go);
		if (_camera != null)
		{
			_cameraTk2d = _camera.GetComponent<tk2dCamera>();
			isDirty = true;
		}
	}

	public void SetOriginalPosition(Vector3 position)
	{
		holder.localPosition = position;
		_originalPosition = position;
		isDirty = true;
	}

	private bool IsBoundsDirty()
	{
		if (boundsSprite != null)
		{
			if (boundsSprite.scale != previousScale)
			{
				return true;
			}
			return boundsSprite.transform.position != previousBoundsPosition;
		}
		if (boundsTextMesh != null)
		{
			if (boundsTextMesh.scale != previousScale)
			{
				return true;
			}
			return boundsTextMesh.transform.position != previousBoundsPosition;
		}
		if (boundsTMPro != null)
		{
			if (boundsTMPro.transform.localScale != previousScale)
			{
				return true;
			}
			return boundsTMPro.transform.position != previousBoundsPosition;
		}
		return false;
	}

	private Bounds GetBounds()
	{
		Bounds result = default(Bounds);
		if (boundsSprite != null)
		{
			tk2dSlicedSprite tk2dSlicedSprite2 = boundsSprite as tk2dSlicedSprite;
			if (tk2dSlicedSprite2 == null)
			{
				return boundsSprite.GetBounds();
			}
			Vector3 localPosition = tk2dSlicedSprite2.transform.localPosition;
			float num = localPosition.x;
			float num2 = localPosition.y;
			bool flag = true;
			switch (tk2dSlicedSprite2.anchor)
			{
			case tk2dBaseSprite.Anchor.LowerLeft:
				num += tk2dSlicedSprite2.dimensions.x * 0.5f;
				num2 += tk2dSlicedSprite2.dimensions.y * 0.5f;
				break;
			case tk2dBaseSprite.Anchor.LowerCenter:
				num2 += tk2dSlicedSprite2.dimensions.y * 0.5f;
				break;
			case tk2dBaseSprite.Anchor.LowerRight:
				num -= tk2dSlicedSprite2.dimensions.x * 0.5f;
				num2 += tk2dSlicedSprite2.dimensions.y * 0.5f;
				break;
			case tk2dBaseSprite.Anchor.MiddleLeft:
				num += tk2dSlicedSprite2.dimensions.x * 0.5f;
				break;
			case tk2dBaseSprite.Anchor.MiddleCenter:
				break;
			case tk2dBaseSprite.Anchor.MiddleRight:
				num -= tk2dSlicedSprite2.dimensions.x * 0.5f;
				break;
			case tk2dBaseSprite.Anchor.UpperLeft:
				num += tk2dSlicedSprite2.dimensions.x * 0.5f;
				num2 -= tk2dSlicedSprite2.dimensions.y * 0.5f;
				break;
			case tk2dBaseSprite.Anchor.UpperCenter:
				num2 -= tk2dSlicedSprite2.dimensions.y * 0.5f;
				break;
			case tk2dBaseSprite.Anchor.UpperRight:
				num -= tk2dSlicedSprite2.dimensions.x * 0.5f;
				num2 -= tk2dSlicedSprite2.dimensions.y * 0.5f;
				break;
			default:
				flag = false;
				break;
			}
			if (flag)
			{
				result.center = new Vector3(num, num2, 0f);
			}
			result.extents = new Vector3(tk2dSlicedSprite2.dimensions.x * 0.5f, tk2dSlicedSprite2.dimensions.y * 0.5f, 0f);
		}
		else if (boundsTextMesh != null)
		{
			result = boundsTextMesh.GetEstimatedMeshBoundsForString(boundsTextMesh.text);
		}
		else if (boundsTMPro != null)
		{
			result = boundsTMPro.bounds;
		}
		return result;
	}
}
