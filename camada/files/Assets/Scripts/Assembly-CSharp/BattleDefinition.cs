using System.Collections.Generic;

public class BattleDefinition
{
	public BattleType type;

	public string enemyName = string.Empty;

	public string enemyPortraitSprite = string.Empty;

	public string enemyGUID = string.Empty;

	public string enemyDefeatedMsg = string.Empty;

	public CharacterName enemyCharacterName;

	public List<Character> enemyTeam;

	public List<NPCBattleCondition> battleConditions;

	public List<Character> playerCharactersTeamBoosted = new List<Character>();

	public CharacterStatType playerStatTeamBoosted;

	public int playerStatTeamBoostAmount;

	public string battleThemePath = "Audio/Music/music_battle1";

	public int xpReward = 50;

	public int coinReward = 50;

	public PlayerAIType playerAIType;

	public int startingAttackBonus;

	public bool useDefaultPreBattleSound;

	public BattleCharacterSounds.BattleCharacterSoundData soundData;

	public int countdownCharacterUID = -1;

	public CityDistrictType districtLocation;

	public BattleDefinition(BattleType type = BattleType.Normal)
	{
		this.type = type;
		enemyTeam = new List<Character>();
	}
}
