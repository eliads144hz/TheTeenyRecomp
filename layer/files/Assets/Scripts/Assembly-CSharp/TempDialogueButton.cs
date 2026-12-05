using TMPro;
using UnityEngine;

public class TempDialogueButton : MonoBehaviour
{
	public tk2dUIItem uiItem;

	public tk2dSprite backSprite;

	public TextMeshPro textMesh;

	private bool _isEnabled;

	public bool isEnabled
	{
		get
		{
			return _isEnabled;
		}
		set
		{
		}
	}

	public void Enable()
	{
	}

	public void Disable()
	{
	}
}
