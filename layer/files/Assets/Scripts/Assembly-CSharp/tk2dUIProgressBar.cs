using System;
using UnityEngine;

public class tk2dUIProgressBar : MonoBehaviour
{
	private Action OnProgressComplete__BackingField;

	public Transform scalableBar;

	public tk2dClippedSprite clippedSpriteBar;

	public tk2dSlicedSprite slicedSpriteBar;

	private bool initializedSlicedSpriteDimensions;

	private Vector2 emptySlicedSpriteDimensions = Vector2.zero;

	private Vector2 fullSlicedSpriteDimensions = Vector2.zero;

	private Vector2 currentDimensions = Vector2.zero;

	[SerializeField]
	private float percent;

	private bool isProgressComplete;

	public GameObject sendMessageTarget;

	public string SendMessageOnProgressCompleteMethodName = string.Empty;

	public float Value
	{
		get
		{
			return percent;
		}
		set
		{
			percent = Mathf.Clamp(value, 0f, 1f);
			if (!Application.isPlaying)
			{
				return;
			}
			if (clippedSpriteBar != null)
			{
				clippedSpriteBar.clipTopRight = new Vector2(percent, 1f);
			}
			else if (scalableBar != null)
			{
				scalableBar.localScale = new Vector3(percent, scalableBar.localScale.y, scalableBar.localScale.z);
			}
			else if (slicedSpriteBar != null)
			{
				InitializeSlicedSpriteDimensions();
				float x = Mathf.Lerp(emptySlicedSpriteDimensions.x, fullSlicedSpriteDimensions.x, percent);
				currentDimensions.Set(x, fullSlicedSpriteDimensions.y);
				slicedSpriteBar.dimensions = currentDimensions;
			}
			if (!isProgressComplete)
			{
				if (percent == 1f)
				{
					isProgressComplete = true;
					if (OnProgressComplete__BackingField != null)
					{
						OnProgressComplete__BackingField();
					}
					if (sendMessageTarget != null && SendMessageOnProgressCompleteMethodName.Length > 0)
					{
						sendMessageTarget.SendMessage(SendMessageOnProgressCompleteMethodName, this, SendMessageOptions.RequireReceiver);
					}
				}
			}
			else if (percent < 1f)
			{
				isProgressComplete = false;
			}
		}
	}

	public event Action OnProgressComplete
	{
		add
		{
			OnProgressComplete__BackingField = (Action)Delegate.Combine(OnProgressComplete__BackingField, value);
		}
		remove
		{
			OnProgressComplete__BackingField = (Action)Delegate.Remove(OnProgressComplete__BackingField, value);
		}
	}

	private void Start()
	{
		InitializeSlicedSpriteDimensions();
		Value = percent;
	}

	private void InitializeSlicedSpriteDimensions()
	{
		if (!initializedSlicedSpriteDimensions)
		{
			if (slicedSpriteBar != null)
			{
				tk2dSpriteDefinition currentSprite = slicedSpriteBar.CurrentSprite;
				Vector3 vector = currentSprite.boundsData[1];
				fullSlicedSpriteDimensions = slicedSpriteBar.dimensions;
				emptySlicedSpriteDimensions.Set(vector.x * (slicedSpriteBar.borderLeft + slicedSpriteBar.borderRight) / currentSprite.texelSize.x, fullSlicedSpriteDimensions.y);
			}
			initializedSlicedSpriteDimensions = true;
		}
	}
}
