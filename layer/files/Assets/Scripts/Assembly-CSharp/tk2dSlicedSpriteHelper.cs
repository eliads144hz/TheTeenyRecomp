using UnityEngine;

[RequireComponent(typeof(tk2dSlicedSprite))]
public class tk2dSlicedSpriteHelper : MonoBehaviour
{
	public float minWidth = 50f;

	public float minHeight = 50f;

	private float _width;

	private float _height;

	private Vector3 _baseScale;

	private bool isInitialized;

	[SerializeField]
	private tk2dSlicedSprite _slicedSprite;

	public tk2dSlicedSprite slicedSprite
	{
		get
		{
			if (_slicedSprite == null)
			{
				_slicedSprite = GetComponent<tk2dSlicedSprite>();
			}
			return _slicedSprite;
		}
	}

	public float width
	{
		get
		{
			return _width;
		}
		set
		{
			if (!isInitialized)
			{
				Init();
			}
			if (_width == value)
			{
				return;
			}
			_width = value;
			Vector2 dimensions = slicedSprite.dimensions;
			Vector3 scale = slicedSprite.scale;
			if (_width < minWidth)
			{
				slicedSprite.dimensions = new Vector2(minWidth, dimensions.y);
				slicedSprite.scale = new Vector3(_baseScale.x * (_width / minWidth), scale.y, scale.z);
			}
			else
			{
				slicedSprite.scale = new Vector3(_baseScale.x, scale.y, scale.z);
				slicedSprite.dimensions = new Vector2(_width, dimensions.y);
			}
		}
	}

	public float height
	{
		get
		{
			return _height;
		}
		set
		{
			if (!isInitialized)
			{
				Init();
			}
			if (_height == value)
			{
				return;
			}
			_height = value;
			Vector2 dimensions = slicedSprite.dimensions;
			Vector3 scale = slicedSprite.scale;
			if (_height < minHeight)
			{
				slicedSprite.dimensions = new Vector2(dimensions.x, minHeight);
				slicedSprite.scale = new Vector3(scale.x, _baseScale.y * (_height / minHeight), scale.z);
			}
			else
			{
				slicedSprite.scale = new Vector3(scale.x, _baseScale.y, scale.z);
				slicedSprite.dimensions = new Vector2(dimensions.x, _height);
			}
		}
	}

	private void Awake()
	{
		Init();
	}

	private void Reset()
	{
		_slicedSprite = GetComponent<tk2dSlicedSprite>();
		if (_slicedSprite != null)
		{
			minWidth = _slicedSprite.dimensions.x;
			width = minWidth;
			minHeight = _slicedSprite.dimensions.y;
			height = minHeight;
		}
	}

	private void Init()
	{
		if (!isInitialized)
		{
			_baseScale = slicedSprite.scale;
			_width = slicedSprite.dimensions.x;
			_height = slicedSprite.dimensions.y;
			isInitialized = true;
		}
	}
}
