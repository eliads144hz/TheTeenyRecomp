using TMPro;
using UnityEngine;

public class CharacterStatInfoBox : MonoBehaviour
{
	public Animator animator;

	public TextMeshPro headerTextMesh;

	public TextMeshPro messageTextMesh;

	private CharacterViewStat _characterViewStat;

	public CharacterViewStat characterViewStat
	{
		get
		{
			return _characterViewStat;
		}
		set
		{
			if (value == _characterViewStat)
			{
				return;
			}
			_characterViewStat = value;
			if (!(value != null))
			{
				return;
			}
			headerTextMesh.text = _characterViewStat.GetLocalizedStatType().ToUpper();
			string key;
			switch (value.statType)
			{
			case CharacterStatType.HitPoints:
				key = GameManager.instance.gameSettings.healthStatDescriptionKey;
				break;
			case CharacterStatType.Attack:
				key = GameManager.instance.gameSettings.attackStatDescriptionKey;
				break;
			case CharacterStatType.Luck:
				key = GameManager.instance.gameSettings.luckStatDescriptionKey;
				break;
			case CharacterStatType.Dodge:
				key = GameManager.instance.gameSettings.dodgeStatDescriptionKey;
				break;
			default:
				return;
			}
			messageTextMesh.text = Language.Get(key, "MENUS,GUI");
		}
	}

	public void Init(CharacterViewStat stat)
	{
		characterViewStat = stat;
	}
}
