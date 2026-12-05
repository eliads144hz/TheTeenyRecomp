using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

[Serializable]
public class PlayerData
{
	public string name;

	public int nextPlayerCharacterUID;

	public List<CharacterData> characters = new List<CharacterData>();

	public List<int> activeParty = new List<int>();

	public List<int> activeTeam = new List<int>();

	public List<int> charactersAcquired = new List<int>();

	public List<string> defeatedNPCs = new List<string>();

	public List<string> triggers = new List<string>();

	public int currentDay;

	public int currentTime;

	public List<InventoryItemData> inventory = new List<InventoryItemData>();

	public List<MailData> activeMail = new List<MailData>();

	public List<MissionData> activeMissions = new List<MissionData>();

	public List<NewsFlashData> activeNewsFlashes = new List<NewsFlashData>();

	[OptionalField]
	public List<MissionCompletedData> completedMissions = new List<MissionCompletedData>();

	[OptionalField]
	public List<TournamentCompletedData> completedTournaments = new List<TournamentCompletedData>();

	public List<int> completedNewsFlashes = new List<int>();

	public List<string> unlockedTunnels = new List<string>();

	public List<int> viewedLibraryCharacters = new List<int>();

	public List<ShopPurchaseData> shopPurchaseData = new List<ShopPurchaseData>();

	public int currency;

	public PlayerData()
	{
		characters = new List<CharacterData>();
		activeParty = new List<int>();
		activeTeam = new List<int>();
		charactersAcquired = new List<int>();
		defeatedNPCs = new List<string>();
		triggers = new List<string>();
		inventory = new List<InventoryItemData>();
		activeMissions = new List<MissionData>();
		activeNewsFlashes = new List<NewsFlashData>();
		activeMail = new List<MailData>();
		completedMissions = new List<MissionCompletedData>();
		completedTournaments = new List<TournamentCompletedData>();
		completedNewsFlashes = new List<int>();
		unlockedTunnels = new List<string>();
		viewedLibraryCharacters = new List<int>();
		shopPurchaseData = new List<ShopPurchaseData>();
		currency = 0;
		currentDay = 0;
		currentTime = 0;
	}

	[OnDeserializing]
	private void HandleSerializationVersioning(StreamingContext context)
	{
		completedMissions = new List<MissionCompletedData>();
		completedTournaments = new List<TournamentCompletedData>();
	}
}
