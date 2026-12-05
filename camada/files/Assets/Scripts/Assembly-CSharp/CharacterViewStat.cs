using DG.Tweening;
using TMPro;
using UnityEngine;

public class CharacterViewStat : MonoBehaviour
{
	public tk2dSprite backingSprite;

	public tk2dClippedSprite fillSprite;

	public tk2dSprite iconSprite;

	public TextMeshPro textMesh;

	public tk2dUIItem uiItem;

	public bool isAnimated = true;

	private float statFillSpriteMin = 0.21f;

	private float statFillSpriteMax = 0.73f;

	private Tweener barTween;

	[SerializeField]
	private CharacterStatType _statType;

	public CharacterStatType statType
	{
		get
		{
			return _statType;
		}
	}

	private void Awake()
	{
		if (uiItem == null)
		{
			uiItem = GetComponent<tk2dUIItem>();
		}
	}

	public void Init(Character character)
	{
		int baseStat;
		switch (_statType)
		{
		case CharacterStatType.HitPoints:
			baseStat = character.baseHitPoints;
			break;
		case CharacterStatType.Attack:
			baseStat = character.baseAttack;
			break;
		case CharacterStatType.Speed:
			baseStat = character.baseSpeed;
			break;
		case CharacterStatType.Luck:
			baseStat = character.baseLuck;
			break;
		default:
			baseStat = character.baseDodge;
			break;
		}
		int offset = character.GetBaseStatOffsetByType(_statType);
		int value = character.GetModifiedBaseStatByType(_statType) + character.GetBaseStatOffsetByType(_statType);
		CharacterDefinition definition = character.characterDefinition;
		int max;
		switch (_statType)
		{
		case CharacterStatType.HitPoints:
			max = definition.maxHitPoints;
			break;
		case CharacterStatType.Attack:
			max = definition.maxAttack;
			break;
		case CharacterStatType.Speed:
			max = definition.maxSpeed;
			break;
		case CharacterStatType.Dodge:
			max = definition.maxDodge;
			break;
		default:
			max = definition.maxLuck;
			break;
		}
		textMesh.text = value.ToString();
		if (offset + baseStat < value)
		{
			textMesh.color = Color.yellow;
		}
		else if (value < offset + baseStat)
		{
			textMesh.color = Color.red;
		}
		else
		{
			textMesh.color = Color.white;
		}
		Rect rect = new Rect(0f, 0f, statFillSpriteMin + (statFillSpriteMax - statFillSpriteMin) * Mathf.Clamp01((float)value / (float)max), 1f);
		if (!isAnimated)
		{
			fillSprite.ClipRect = rect;
			return;
		}
		if (barTween != null)
		{
			barTween.Kill();
		}
		barTween = DOTween.To(() => fillSprite.ClipRect, x => fillSprite.ClipRect = x, rect, 0.25f).SetEase(Ease.OutSine).OnComplete(HandleTweenComplete);
	}

	public void Init(CharacterDefinition definition)
	{
		int baseStat;
		int offset;
		int max;
		switch (_statType)
		{
		case CharacterStatType.HitPoints:
			baseStat = definition.baseHitPoints;
			offset = definition.baseHitPointsOffset;
			max = definition.maxHitPoints;
			break;
		case CharacterStatType.Attack:
			baseStat = definition.baseAttack;
			offset = definition.baseAttackOffset;
			max = definition.maxAttack;
			break;
		case CharacterStatType.Speed:
			baseStat = definition.baseSpeed;
			offset = definition.baseSpeedOffset;
			max = definition.maxSpeed;
			break;
		case CharacterStatType.Dodge:
			baseStat = definition.baseDodge;
			offset = definition.baseDodgeOffset;
			max = definition.maxDodge;
			break;
		default:
			baseStat = definition.baseLuck;
			offset = definition.baseLuckOffset;
			max = definition.maxLuck;
			break;
		}
		int value = offset + baseStat;
		textMesh.text = value.ToString();
		Rect rect = new Rect(0f, 0f, statFillSpriteMin + (statFillSpriteMax - statFillSpriteMin) * Mathf.Clamp01((float)value / (float)max), 1f);
		if (!isAnimated)
		{
			fillSprite.ClipRect = rect;
			return;
		}
		if (barTween != null)
		{
			barTween.Kill();
		}
		barTween = DOTween.To(() => fillSprite.ClipRect, x => fillSprite.ClipRect = x, rect, 0.25f).SetEase(Ease.OutSine).OnComplete(HandleTweenComplete);
	}

	public void Init(ShopFigure shopFigure)
	{
	}

	private void HandleTweenComplete()
	{
		barTween = null;
	}

	public string GetLocalizedStatType()
	{
		string key = string.Empty;
		switch (_statType)
		{
		case CharacterStatType.HitPoints:
			key = "HEALTH";
			break;
		case CharacterStatType.Attack:
			key = "POWER";
			break;
		case CharacterStatType.Speed:
			key = "SPEED";
			break;
		case CharacterStatType.Luck:
			key = "LUCK";
			break;
		case CharacterStatType.Dodge:
			key = "DODGESTAT";
			break;
		}
		return Language.Get(key, "MENUS,GUI").ToUpper();
	}
}
