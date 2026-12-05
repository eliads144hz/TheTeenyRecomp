using System;
using UnityEngine;

// Port-only: method bodies translated from decompiled-clean (export left them empty).
public class ClassFilter : MonoBehaviour
{
	private Action<CharacterClass> ClassChanged__BackingField;

	public tk2dUIToggleButtonGroup buttons;

	public Transform portraitsRightExtents;

	private CharacterClass _characterClass = CharacterClass.MartialArts;

	public CharacterClass characterClass
	{
		get
		{
			return _characterClass;
		}
	}

	public event Action<CharacterClass> ClassChanged
	{
		add
		{
			ClassChanged__BackingField = (Action<CharacterClass>)Delegate.Combine(ClassChanged__BackingField, value);
		}
		remove
		{
			ClassChanged__BackingField = (Action<CharacterClass>)Delegate.Remove(ClassChanged__BackingField, value);
		}
	}

	private void Awake()
	{
		Vector3 screen = TitanTowerController.instance.guiCamera2.GetComponent<Camera>().WorldToScreenPoint(portraitsRightExtents.position);
		Vector3 position = base.transform.position;
		position.x = GUICamera.instance.camera.ScreenToWorldPoint(screen).x;
		base.transform.position = position;
	}

	private void OnEnable()
	{
		buttons.OnChange += HandleOnChange;
	}

	private void OnDisable()
	{
		buttons.OnChange -= HandleOnChange;
	}

	private void HandleOnChange(tk2dUIToggleButtonGroup group)
	{
		CharacterClass newClass;
		switch (group.SelectedToggleButton.name)
		{
		case "DarkArts":
			newClass = CharacterClass.DarkArts;
			break;
		case "Super":
			newClass = CharacterClass.Super;
			break;
		case "Beast":
			newClass = CharacterClass.Beast;
			break;
		case "Tech":
			newClass = CharacterClass.Tech;
			break;
		case "Cute":
			newClass = CharacterClass.Cute;
			break;
		default:
			newClass = CharacterClass.MartialArts;
			break;
		}
		if (newClass != _characterClass)
		{
			_characterClass = newClass;
			OnClassChanged(newClass);
		}
	}

	protected void OnClassChanged(CharacterClass characterClass)
	{
		if (ClassChanged__BackingField != null)
		{
			ClassChanged__BackingField(characterClass);
		}
	}
}
