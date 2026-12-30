using TMPro;
using UnityEngine;

public class TempDialogueButton : MonoBehaviour
{
	public tk2dUIItem uiItem;

	public tk2dSprite backSprite;

	public TextMeshPro textMesh;

	private bool _isEnabled = true;

	public bool isEnabled
	{
		get
		{
			return _isEnabled;
		}
		set
		{
			if (value)
			{
				Enable();
			}
			else
			{
				Disable();
			}
		}
	}

	public void Enable()
	{
		if (!_isEnabled)
		{
			SetLook(Color.white);
			uiItem.enabled = true;
			_isEnabled = true;
		}
	}

	public void Disable()
	{
		if (_isEnabled)
		{
			SetLook(new Color(0.6f, 0.6f, 0.6f));
			uiItem.enabled = false;
			_isEnabled = false;
		}
	}

	// Port-only helper: the original inlines this in Enable, Disable and the isEnabled setter.
	private void SetLook(Color color)
	{
		backSprite.color = color;
		textMesh.color = color;
		Transform parent = backSprite.transform.parent;
		if (parent != null && backSprite != null)
		{
			foreach (Transform child in parent)
			{
				tk2dSprite sprite = child.GetComponent<tk2dSprite>();
				if (sprite != null)
				{
					sprite.color = color;
				}
			}
		}
	}
}
