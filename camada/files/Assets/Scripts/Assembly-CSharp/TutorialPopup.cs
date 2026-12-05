using System.Collections;
using System.Diagnostics;
using TMPro;
using UnityEngine;

public class TutorialPopup : MonoBehaviour, IPoolable
{
	public enum TailPosition
	{
		Bottom = 0,
		Top = 1
	}

	public Animator animator;

	public tk2dBaseSprite backingSprite;

	public TextMeshPro messageText;

	public tk2dSprite bottomTail;

	public tk2dSprite sideTail;

	public KeepOnScreenSpriteTk2d box;

	private TailPosition _tailPosition;

	public TailPosition tailPosition
	{
		get
		{
			return _tailPosition;
		}
		set
		{
			SetTailPosition(value);
		}
	}

	public void SetMessage(string message)
	{
		messageText.text = message;
	}

	public void SetTailPosition(TailPosition position)
	{
		if (_tailPosition == position)
		{
			return;
		}
		_tailPosition = position;
		switch (position)
		{
		case TailPosition.Bottom:
			box.SetOriginalPosition(new Vector3(-30f, 60f, 0f));
			bottomTail.gameObject.SetActive(true);
			bottomTail.scale = Vector3.one;
			bottomTail.transform.localPosition = new Vector3(13f, 33f, -2f);
			break;
		case TailPosition.Top:
			box.SetOriginalPosition(new Vector3(-30f, -224f, 0f));
			bottomTail.gameObject.SetActive(true);
			bottomTail.scale = new Vector3(1f, -1f, 1f);
			bottomTail.transform.localPosition = new Vector3(13f, -33f, -2f);
			break;
		default:
			return;
		}
		sideTail.gameObject.SetActive(false);
	}

	public void ResetObject()
	{
		base.gameObject.SetLayerRecursively(LayerMask.NameToLayer("Tutorial_FitHeight"));
	}
}
