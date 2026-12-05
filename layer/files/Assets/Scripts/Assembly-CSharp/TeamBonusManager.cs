using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using TMPro;
using UnityEngine;

public class TeamBonusManager : MonoBehaviour
{
	public GameObject characterLeftBonusGrp;

	public GameObject characterCenterBonusGrp;

	public GameObject characterRightBonusGrp;

	public GameObject teamBonusNameGroup;

	public TextMeshPro teamBonusNameText;

	public TextMeshPro characterLeftBonusText;

	public TextMeshPro characterCenterBonusText;

	public TextMeshPro characterRightBonusText;

	public PreBattleArrow leftArrow;

	public PreBattleArrow centerArrow;

	public PreBattleArrow rightArrow;

	public tk2dSprite teamBackingSprite;

	public tk2dSprite statSpriteLeft;

	public tk2dSprite statSpriteCenter;

	public tk2dSprite statSpriteRight;

	private Player player;

	private TeamStatBonusDatabase _teamStatBonusDatabase;

	private TeamStatBonusDatabase teamStatBonusDatabase
	{
		get
		{
			if (_teamStatBonusDatabase == null)
			{
				_teamStatBonusDatabase = GameManager.instance.teamStatBonusDatabase;
			}
			return _teamStatBonusDatabase;
		}
	}

	private void Awake()
	{
		teamBonusNameGroup.SetActive(false);
		characterLeftBonusGrp.SetActive(false);
		characterCenterBonusGrp.SetActive(false);
		characterRightBonusGrp.SetActive(false);
	}

	private void Start()
	{
		player = Player.instance;
		player.TeamChanged += CheckActiveParty;
	}

	private void OnDestroy()
	{
		if (player != null)
		{
			player.TeamChanged -= CheckActiveParty;
		}
	}

	private void CheckActiveParty()
	{
		StopCoroutine("CheckActivePartyRoutine");
		StartCoroutine("CheckActivePartyRoutine");
	}

	[DebuggerHidden]
	private IEnumerator CheckActivePartyRoutine()
	{
		yield return new WaitForEndOfFrame();
		if (PreBattleController.battleDefinition == null)
		{
			yield break;
		}
		if (ChallengeModeManager.isChallengeModeActive && ChallengeModeManager.instance != null && ChallengeModeManager.modeDefinition != null && ChallengeModeManager.modeDefinition.challengeModeType == ChallengeModeType.SurpriseSquad)
		{
			characterLeftBonusGrp.SetActive(false);
			characterCenterBonusGrp.SetActive(false);
			characterRightBonusGrp.SetActive(false);
			teamBonusNameGroup.SetActive(false);
			yield break;
		}
		if (player.activeTeam.Count > 1)
		{
			bool wasActive = characterLeftBonusGrp.activeSelf && characterCenterBonusGrp.activeSelf && characterRightBonusGrp.activeSelf;
			bool hasFullTeam = false;
			int bestCount = 0;
			int bestPriority = -1;
			int bestUid = -1;
			for (int i = 0; i < teamStatBonusDatabase.items.Count; i++)
			{
				List<int> matched = new List<int>();
				TeamStatBonusDefinition definition = teamStatBonusDatabase.items[i];
				for (int j = 0; j < player.activeTeam.Count; j++)
				{
					int uid = player.activeTeam[j].characterDefinition.uid;
					if (definition.characterUIDS.Contains(uid) && !matched.Contains(uid))
					{
						matched.Add(uid);
					}
				}
				if (matched.Count <= 1 || bestUid == definition.uid)
				{
					continue;
				}
				bool select = bestCount < matched.Count;
				if (!select)
				{
					if (definition.characterUIDS.Count == 2 && !hasFullTeam && matched.Count == 2)
					{
						select = true;
					}
					else if (bestCount == 3)
					{
						select = matched.Count == 3 && bestPriority < definition.priority;
					}
					else if (bestCount == 2)
					{
						select = matched.Count == 2 && bestPriority < definition.priority;
					}
				}
				if (select)
				{
					hasFullTeam |= matched.Count == 3;
					bestCount = matched.Count;
					bestUid = definition.uid;
					bestPriority = definition.priority;
				}
			}
			if (bestUid > -1)
			{
				TeamStatBonusDefinition bonus = teamStatBonusDatabase.GetItem(bestUid);
				List<Character> boosted = PreBattleController.battleDefinition.playerCharactersTeamBoosted;
				boosted.Clear();
				bool leftFound = false;
				bool centerFound = false;
				bool rightFound = false;
				for (int k = 0; k < bonus.characterUIDS.Count; k++)
				{
					int uid2 = bonus.characterUIDS[k];
					if (leftArrow.character != null && leftArrow.character.characterDefinition.uid == uid2)
					{
						characterLeftBonusGrp.SetActive(true);
						if (!boosted.Contains(leftArrow.character))
						{
							boosted.Add(leftArrow.character);
						}
						leftFound = true;
					}
					else if (centerArrow.character != null && centerArrow.character.characterDefinition.uid == uid2)
					{
						characterCenterBonusGrp.SetActive(true);
						if (!boosted.Contains(centerArrow.character))
						{
							boosted.Add(centerArrow.character);
						}
						centerFound = true;
					}
					else if (rightArrow.character != null && rightArrow.character.characterDefinition.uid == uid2)
					{
						characterRightBonusGrp.SetActive(true);
						if (!boosted.Contains(rightArrow.character))
						{
							boosted.Add(rightArrow.character);
						}
						rightFound = true;
					}
				}
				if (!wasActive && hasFullTeam)
				{
					characterLeftBonusGrp.SetActive(false);
					characterCenterBonusGrp.SetActive(false);
					characterRightBonusGrp.SetActive(false);
					characterLeftBonusGrp.SetActive(true);
					characterCenterBonusGrp.SetActive(true);
					characterRightBonusGrp.SetActive(true);
					GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_teambonusappear", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
				}
				if (!teamBonusNameGroup.activeSelf)
				{
					GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_teambonusappear", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
				}
				if (!leftFound)
				{
					characterLeftBonusGrp.SetActive(false);
				}
				if (!centerFound)
				{
					characterCenterBonusGrp.SetActive(false);
				}
				if (!rightFound)
				{
					characterRightBonusGrp.SetActive(false);
				}
				PreBattleController.battleDefinition.playerStatTeamBoosted = bonus.statType;
				teamBonusNameGroup.SetActive(true);
				teamBonusNameText.text = Language.Get(bonus.teamNameKey, "MENUS,GUI");
				teamBonusNameText.faceColor = bonus.fontFaceColor;
				teamBonusNameText.outlineColor = bonus.fontOutlineColor;
				teamBackingSprite.SetSprite(bonus.teamBackingSpriteName);
				if (bonus.statType == CharacterStatType.Attack)
				{
					statSpriteLeft.SetSprite("menu_upgrade_icon_strength");
					statSpriteCenter.SetSprite("menu_upgrade_icon_strength");
					statSpriteRight.SetSprite("menu_upgrade_icon_strength");
				}
				if (bonus.statType == CharacterStatType.HitPoints)
				{
					statSpriteLeft.SetSprite("menu_upgrade_icon_health");
					statSpriteCenter.SetSprite("menu_upgrade_icon_health");
					statSpriteRight.SetSprite("menu_upgrade_icon_health");
				}
				if (bonus.statType == CharacterStatType.Luck)
				{
					statSpriteLeft.SetSprite("menu_upgrade_icon_luck");
					statSpriteCenter.SetSprite("menu_upgrade_icon_luck");
					statSpriteRight.SetSprite("menu_upgrade_icon_luck");
				}
				if (bestCount == 2)
				{
					PreBattleController.battleDefinition.playerStatTeamBoostAmount = bonus.statBonus1;
					characterLeftBonusText.text = "+" + bonus.statBonus1.ToString() + "\n";
					characterCenterBonusText.text = "+" + bonus.statBonus1.ToString() + "\n";
					characterRightBonusText.text = "+" + bonus.statBonus1.ToString() + "\n";
				}
				if (bestCount > 2)
				{
					PreBattleController.battleDefinition.playerStatTeamBoostAmount = bonus.statBonus2;
					characterLeftBonusText.text = "+" + bonus.statBonus2.ToString() + "\n";
					characterCenterBonusText.text = "+" + bonus.statBonus2.ToString() + "\n";
					characterRightBonusText.text = "+" + bonus.statBonus2.ToString() + "\n";
				}
				yield break;
			}
		}
		if (PreBattleController.battleDefinition != null)
		{
			PreBattleController.battleDefinition.playerCharactersTeamBoosted.Clear();
			PreBattleController.battleDefinition.playerStatTeamBoostAmount = 0;
		}
		characterLeftBonusGrp.SetActive(false);
		characterCenterBonusGrp.SetActive(false);
		characterRightBonusGrp.SetActive(false);
		teamBonusNameGroup.SetActive(false);
	}

	private string LocalizationForStatType(CharacterStatType statType)
	{
		switch (statType)
		{
		case CharacterStatType.HitPoints:
			return Language.Get("HEALTH", "MENUS,GUI").ToUpper();
		case CharacterStatType.Attack:
			return Language.Get("STRENGTH", "MENUS,GUI").ToUpper();
		case CharacterStatType.Speed:
			return Language.Get("SPEED", "MENUS,GUI").ToUpper();
		case CharacterStatType.Luck:
			return Language.Get("LUCK", "MENUS,GUI").ToUpper();
		case CharacterStatType.Dodge:
			return Language.Get("DODGESTAT", "MENUS,GUI").ToUpper();
		default:
			return string.Empty;
		}
	}
}
