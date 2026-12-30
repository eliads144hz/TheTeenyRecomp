using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using TMPro;
using UnityEngine;

public class ChallengeRoulette : MonoBehaviour
{
	private static List<ChallengeModeType> ignoreTypes = new List<ChallengeModeType> { ChallengeModeType.KeepItClassy };

	public TextMeshPro challengeNameHeader;

	public TextMeshPro challengeDescription;

	public tk2dSpriteRoulette rouletteSprite;

	public ChallengeModePreBattle challengeModePreBattle;

	public bool isSpinning;

	private void Start()
	{
		challengeNameHeader.text = string.Empty;
		challengeDescription.text = string.Empty;
		BuildRouletteSprites();
		StartCoroutine("ActivateChallengeRoulette");
	}

	private void BuildRouletteSprites()
	{
		ChallengeModeDatabase challengeModeDatabase = GameManager.instance.challengeModeDatabase;
		rouletteSprite.spriteNames.Clear();
		int num = SaveUtility.GetInt("CHALLENGE_ROULETTE_COUNT") + 1;
		if (num >= 2147483638)
		{
			num = 0;
		}
		SaveUtility.SetInt("CHALLENGE_ROULETTE_COUNT", num, false);
		int availableCount = 0;
		for (int i = 0; i < challengeModeDatabase.items.Count; i++)
		{
			availableCount += challengeModeDatabase.items[i].isAvailable ? 1 : 0;
		}
		for (int j = 0; j < challengeModeDatabase.items.Count; j++)
		{
			ChallengeModeDefinition definition = challengeModeDatabase.items[j];
			if (ignoreTypes.Contains(definition.challengeModeType))
			{
				continue;
			}
			bool hasKey = SaveUtility.HasKey("CHALLENGE_ROULETTE_ID_" + definition.uid.ToString());
			int lastCount = SaveUtility.GetInt("CHALLENGE_ROULETTE_ID_" + definition.uid.ToString());
			if (!definition.isAvailable)
			{
				continue;
			}
			if (!hasKey || num - lastCount > definition.minChallengesBetween)
			{
				rouletteSprite.spriteNames.Add(definition.challengeModeSprite);
			}
			else if (num == 0)
			{
				if (availableCount == 1 || definition.minChallengesBetween < 2)
				{
					rouletteSprite.spriteNames.Add(definition.challengeModeSprite);
				}
			}
			else if (availableCount == 1)
			{
				rouletteSprite.spriteNames.Add(definition.challengeModeSprite);
			}
		}
	}

	private ChallengeModeDefinition GetChallengeModeDefinition(string spriteName)
	{
		ChallengeModeDatabase challengeModeDatabase = GameManager.instance.challengeModeDatabase;
		for (int i = 0; i < challengeModeDatabase.items.Count; i++)
		{
			ChallengeModeDefinition definition = challengeModeDatabase.items[i];
			if (spriteName.Equals(definition.challengeModeSprite))
			{
				return definition;
			}
		}
		return null;
	}

	[DebuggerHidden]
	private IEnumerator ActivateChallengeRoulette()
	{
		if (PreBattleController.battleDefinition == null)
		{
			yield break;
		}
		isSpinning = true;
		rouletteSprite.StartRoulette();
		yield return new WaitForSeconds(1f);
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_battle_tofu_rouletteloop", GFAudioManager.SFX_GROUP, "roulette", 1f, 0f, true, false);
		while (!(PortPointer.MouseDown() || PortKeys.ConfirmDown())) // Port-only: Enter/Space/pad A too (PortKeys.Confirm)
		{
			yield return null;
		}
		yield return new WaitForSeconds(Random.Range(0.1f, 0.3f));
		if (PreBattleController.battleDefinition == null)
		{
			yield break;
		}
		rouletteSprite.StopRoulette();
		if (ChallengeModeManager.useTestMode)
		{
			ChallengeModeDefinition testDefinition = GameManager.instance.challengeModeDatabase.GetItem(ChallengeModeManager.testMode);
			if (testDefinition != null)
			{
				rouletteSprite.sprite.SetSprite(testDefinition.challengeModeSprite);
			}
		}
		GetComponent<Animator>().Play("challengeRoulette_select");
		GFAudioManager.instance.StopById("roulette");
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_battle_tofu_roulettestop", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		ChallengeModeDefinition modeDefinition = GetChallengeModeDefinition(rouletteSprite.sprite.CurrentSprite.name);
		ChallengeModeManager.modeDefinition = modeDefinition;
		ChallengeModeManager.currentModeValues = ChallengeModeManager.challengeModeHard ? modeDefinition.hardModeValues : modeDefinition.easyModeValues;
		PreBattleController.battleDefinition.coinReward = ChallengeModeManager.currentModeValues.battleCoinReward;
		PreBattleController.battleDefinition.xpReward = ChallengeModeManager.currentModeValues.xpReward;
		SaveUtility.SetInt("CHALLENGE_ROULETTE_ID_" + modeDefinition.uid.ToString(), SaveUtility.GetInt("CHALLENGE_ROULETTE_COUNT"), false);
		challengeNameHeader.text = Language.Get(modeDefinition.challengeModeNameKey, "MENUS,GUI");
		challengeDescription.text = Language.Get(modeDefinition.challengeModeDescriptionKey, "MENUS,GUI");
		if (ChallengeModeManager.modeDefinition.challengeModeType == ChallengeModeType.SurpriseSquad)
		{
			challengeModePreBattle.SetupChallengeModeSurpiseParty();
		}
		else if (ChallengeModeManager.modeDefinition.challengeModeType == ChallengeModeType.BossFight)
		{
			PreBattleController.battleDefinition.battleThemePath = "Audio/Music/music_battle-tournament";
			challengeModePreBattle.SetupChallengeModeBossFight();
		}
		else if (ChallengeModeManager.modeDefinition.challengeModeType != ChallengeModeType.KeepItClassy)
		{
			challengeModePreBattle.DisplayEnemyFigurePortraits();
		}
		yield return new WaitForSeconds(0.1f);
		isSpinning = false;
	}
}
