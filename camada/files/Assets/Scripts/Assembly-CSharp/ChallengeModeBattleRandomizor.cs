using System;
using System.Collections.Generic;
using UnityEngine;

public static class ChallengeModeBattleRandomizor
{
	private static string[] wikiUnlockedCharacters = new string[11] { "Santa Claus", "Multiverse B'wana Beast", "Red Arrow", "Argyle Trigon", "Artemis", "Blue Beetle", "Bizarro", "Multiverse Jinx", "Killer Croc", "Alfred", "Harley Quinn" };

	public static BattleDefinition GetBattleDefinitionForEasyMode()
	{
		return GetBattleDefinition(CharacterName.EasyDoor, false);
	}

	public static BattleDefinition GetBattleDefinitionForHardMode()
	{
		return GetBattleDefinition(CharacterName.IntenseDoor, true);
	}

	// Port-only: the two original methods are identical except for the NPC type and the isHard flag.
	private static BattleDefinition GetBattleDefinition(CharacterName npcType, bool isHard)
	{
		BattleDefinition battleDefinition = new BattleDefinition(BattleType.Challenge);
		NPCDefinition npcDef = GameManager.instance.npcDatabase.GetNPCDefByType(npcType);
		battleDefinition.enemyName = Language.Get(npcDef.nameKey, "NPCS,FIGS");
		battleDefinition.enemyDefeatedMsg = npcDef.name;
		battleDefinition.enemyPortraitSprite = npcDef.preBattleSprite;
		battleDefinition.enemyCharacterName = npcDef.characterType;
		battleDefinition.enemyTeam = GetRandomEnemyCharacters(isHard);
		return battleDefinition;
	}

	private static List<Character> GetRandomEnemyCharacters(bool isHard = false)
	{
		List<Character> list = new List<Character>();
		ChallengeModeDatabase db = GameManager.instance.challengeModeDatabase;
		for (int i = 0; i < 3; i++)
		{
			CharacterDefinition characterDef;
			do
			{
				List<CharacterDefinition> characters = GameManager.instance.characterDatabase.characters;
				characterDef = characters[UnityEngine.Random.Range(0, characters.Count)];
			}
			while (!CharacterAllowed(characterDef));
			Character character;
			if (isHard)
			{
				character = RollHard(characterDef, db);
			}
			else
			{
				int level = UnityEngine.Random.Range(db.minNormalModeEnemyLvl, db.maxNormalModeEnemyLvl);
				character = new Character(CharacterRoller.RollCharacterData(characterDef, -1, characterDef.uid, level));
			}
			CharacterData data = character.GetCharacterData();
			data.dodge = (int)((float)data.dodge * 0.7f);
			list.Add(character);
		}
		return list;
	}

	private static Character RollHard(CharacterDefinition characterDef, ChallengeModeDatabase db)
	{
		Character character = new Character(CharacterRoller.RollCharacterDataChallengeMode(characterDef, -1, characterDef.uid, 20, true));
		character.shinyRank = 3;
		character.hitPointsTempIncrease = UnityEngine.Random.Range(db.minHardModeHitPointsIncrease, db.maxHardModeHitPointsIncrease);
		character.attackTempIncrease = UnityEngine.Random.Range(db.minHardModeAttackIncrease, db.maxHardModeAttackIncrease);
		return character;
	}

	public static List<Character> GetClassyEnemyCharacters(List<Character> otherTeam, bool isHard = false)
	{
		List<Character> list = new List<Character>();
		List<int> definitionsAdded = new List<int>();
		Predicate<CharacterDefinition> any = (CharacterDefinition def) => def.canUseInBattle && !definitionsAdded.Contains(def.uid) && CharacterAllowed(def);
		for (int i = 0; i < otherTeam.Count; i++)
		{
			Character character = otherTeam[i];
			Predicate<CharacterDefinition> match;
			if (character.characterClass == CharacterClass.None)
			{
				match = any;
			}
			else if (i == 1)
			{
				match = (CharacterDefinition def) => def.canUseInBattle && !definitionsAdded.Contains(def.uid) && def.characterClass == AbilityScript.classStrengths[character.characterClass] && CharacterAllowed(def);
			}
			else if (i == 0)
			{
				match = (CharacterDefinition def) => def.canUseInBattle && !definitionsAdded.Contains(def.uid) && def.characterClass == AbilityScript.classWeaknesses[character.characterClass] && CharacterAllowed(def);
			}
			else
			{
				match = any;
			}
			list.Add(RollClassy(GameManager.instance.characterDatabase.GetRandomCharacter(match), definitionsAdded, isHard));
		}
		while (list.Count < 3)
		{
			list.Add(RollClassy(GameManager.instance.characterDatabase.GetRandomCharacter(any), definitionsAdded, isHard));
		}
		list.Shuffle();
		return list;
	}

	private static Character RollClassy(CharacterDefinition def, List<int> definitionsAdded, bool isHard)
	{
		definitionsAdded.Add(def.uid);
		if (isHard)
		{
			return RollHard(def, GameManager.instance.challengeModeDatabase);
		}
		return new Character(CharacterRoller.RollCharacterData(def, -1, def.uid, UnityEngine.Random.Range(8, 13)));
	}

	private static bool CharacterAllowed(CharacterDefinition characterDef)
	{
		if (characterDef == null)
		{
			return false;
		}
		string name = characterDef.characterName;
		if (!MissionDone(name, "80s Cyborg", 8) || !MissionDone(name, "Sticky Joe", 13) || !MissionDone(name, "Pirate Aqualad", 18) || !MissionDone(name, "Terra", 20) || !MissionDone(name, "Jinx", 36) || !MissionDone(name, "The Hooded Hood", 37) || !MissionDone(name, "Mr. Chibi", 37) || !MissionDone(name, "Darkseid", 36) || !MissionDone(name, "Joker", 37))
		{
			return false;
		}
		if (name.Contains("Multiverse") && Player.instance.GetMissionCompletedData(18) == null)
		{
			return false;
		}
		if (NeedsCharacterWikiUnlocked(name) && !Player.instance.HasAcquiredCharacter(characterDef.uid))
		{
			return false;
		}
		return !name.Equals("Shadow Fig");
	}

	// False only when the name matches and its gating mission is not completed.
	private static bool MissionDone(string name, string gatedName, int missionUID)
	{
		return !name.Equals(gatedName) || Player.instance.GetMissionCompletedData(missionUID) != null;
	}

	private static bool NeedsCharacterWikiUnlocked(string characterName)
	{
		return Array.IndexOf(wikiUnlockedCharacters, characterName) >= 0;
	}

	private static NPCDefinition GetRandomOpponentNPC()
	{
		NPCDefinition npcDef;
		do
		{
			List<NPCDefinition> npcs = GameManager.instance.npcDatabase.npcs;
			npcDef = npcs[UnityEngine.Random.Range(0, npcs.Count)];
		}
		while (!NPCAllowed(npcDef));
		return npcDef;
	}

	private static bool NPCAllowed(NPCDefinition npcDef)
	{
		return !npcDef.name.Equals("None") && !npcDef.name.Equals("Robin") && !npcDef.name.Equals("Mr. Chibi Tournament");
	}
}
