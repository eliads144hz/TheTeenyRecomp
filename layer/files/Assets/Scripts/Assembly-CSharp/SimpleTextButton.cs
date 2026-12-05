using TMPro;
using UnityEngine;

public class SimpleTextButton : MonoBehaviour
{
	public tk2dSprite backing;

	public TextMeshPro textMesh;

	public tk2dUIItem uiItem;

	public Color disabledColor;

	public Color disabledTextColor;

	[SerializeField]
	private bool _isEnabled;

	public bool isEnabled
	{
		get
		{
			return _isEnabled;
		}
		set
		{
			if (_isEnabled != value)
			{
				_isEnabled = value;
				Refresh();
			}
		}
	}

	private void Awake()
	{
		Refresh();
	}

	private void Reset()
	{
		backing = GetComponentInChildren<tk2dSprite>();
		textMesh = GetComponentInChildren<TextMeshPro>();
		uiItem = GetComponentInChildren<tk2dUIItem>();
	}

	private void Refresh()
	{
		if (!_isEnabled)
		{
			uiItem.enabled = false;
			backing.color = disabledColor;
			textMesh.color = disabledTextColor;
		}
		else
		{
			uiItem.enabled = true;
			backing.color = Color.white;
			textMesh.color = Color.white;
		}
	}
}
