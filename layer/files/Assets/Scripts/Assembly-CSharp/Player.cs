using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.Serialization;
using UnityEngine;

public class Player
{
	public sealed class VersionDeserializationBinder : SerializationBinder
	{
		public override Type BindToType(string assemblyName, string typeName)
		{
			if (!string.IsNullOrEmpty(assemblyName) && !string.IsNullOrEmpty(typeName))
			{
				assemblyName = Assembly.GetExecutingAssembly().FullName;
				return Type.GetType(string.Format("{0}, {1}", typeName, assemblyName));
			}
			return null;
		}
	}

	private static string filename = "PlayerInfo.ttd";

	private Action<Character> CharacterAdded__BackingField;

	private Action<Character> CharacterRemoved__BackingField;

	private Action CharacterCollectionChanged__BackingField;

	private Action PartyChanged__BackingField;

	private Action TeamChanged__BackingField;

	private Action<int> CharacterAcquired__BackingField;

	private Action<int> CurrencyUpdated__BackingField;

	private Action<int, bool> MissionAdded__BackingField;

	private Action<int> MissionUpdated__BackingField;

	private Action<int> MissionCompleted__BackingField;

	private Action<int> MissionCollected__BackingField;

	private Action<int> MissionViewed__BackingField;

	private Action<int> MissionPinned__BackingField;

	private Action InventoryChanged__BackingField;

	private Action GameKeyTotalChange__BackingField;

	private Action<string> TriggerSet__BackingField;

	private Action<string> TriggerUnset__BackingField;

	private Action<int> MailAdded__BackingField;

	private Action<int> MailViewed__BackingField;

	private string _name = "Robin";

	private int _nextPlayerCharacterUID;

	private List<Character> _characters = new List<Character>();

	private List<Character> _activeParty = new List<Character>();

	private List<Character> _activeTeam = new List<Character>();

	private List<int> _charactersAcquired = new List<int>();

	private List<string> _defeatedNPCs = new List<string>();

	private List<string> _triggers = new List<string>();

	private List<InventoryItem> _inventory = new List<InventoryItem>();

	private List<MailData> _activeMail = new List<MailData>();

	private List<MissionData> _activeMissions = new List<MissionData>();

	private List<NewsFlashData> _activeNewsFlashes = new List<NewsFlashData>();

	private List<int> _completedNewsFlashes = new List<int>();

	private List<MissionCompletedData> _completedMissions = new List<MissionCompletedData>();

	private List<TournamentCompletedData> _completedTournaments = new List<TournamentCompletedData>();

	private List<string> _unlockedTunnels = new List<string>();

	private List<int> _viewedLibraryCharacters = new List<int>();

	private List<ShopPurchaseData> _shopPurchaseData = new List<ShopPurchaseData>();

	private int _currency = GameManager.instance.gameSettings.startingCurrency;

	private int _currencyTickets;

	private int _currentDay;

	private int _currentTime;

	private bool usingTestData;

	private static bool awardedSupedUpSqaudAchievement;

	private bool _isSavingEnabled = true;

	private static Player _instance;

	private int nextPlayerCharacterUID
	{
		get
		{
			return _nextPlayerCharacterUID++;
		}
	}

	public string name
	{
		get
		{
			return _name;
		}
	}

	public List<Character> characters
	{
		get
		{
			return _characters;
		}
	}

	public List<Character> activeParty
	{
		get
		{
			return _activeParty;
		}
	}

	public List<Character> activeTeam
	{
		get
		{
			return _activeTeam;
		}
	}

	public List<int> charactersAcquired
	{
		get
		{
			return _charactersAcquired;
		}
	}

	public int currency
	{
		get
		{
			return _currency;
		}
	}

	public int currencyTickets
	{
		get
		{
			return _currencyTickets;
		}
	}

	public int currentDay
	{
		get
		{
			return _currentDay;
		}
	}

	public int currentTime
	{
		get
		{
			return _currentTime;
		}
	}

	public List<InventoryItem> inventory
	{
		get
		{
			return _inventory;
		}
	}

	public List<MissionData> activeMissions
	{
		get
		{
			return _activeMissions;
		}
		set
		{
			_activeMissions = value;
		}
	}

	public List<MissionCompletedData> completedMissions
	{
		get
		{
			return _completedMissions;
		}
	}

	public List<TournamentCompletedData> completedTournaments
	{
		get
		{
			return _completedTournaments;
		}
	}

	public List<int> completedNewsFlashes
	{
		get
		{
			return _completedNewsFlashes;
		}
	}

	public List<MailData> activeMail
	{
		get
		{
			return _activeMail;
		}
	}

	public int totalUnreadMail
	{
		get
		{
			return _activeMail.FindAll((MailData obj) => !obj.viewed).Count;
		}
	}

	public int totalNewCharacters
	{
		get
		{
			return _characters.FindAll((Character obj) => !obj.isViewed).Count;
		}
	}

	public bool allPartyAlive
	{
		get
		{
			for (int i = 0; i < _activeParty.Count; i++)
			{
				if (_activeParty[i].isDead)
				{
					return false;
				}
			}
			return true;
		}
	}

	public bool isActivePartyFull
	{
		get
		{
			return _activeParty.Count > 5;
		}
	}

	public bool isSavingEnabled
	{
		get
		{
			return _isSavingEnabled;
		}
		set
		{
			_isSavingEnabled = value;
		}
	}

	public static Player instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new Player();
				_instance.Load();
			}
			return _instance;
		}
	}

	public event Action<Character> CharacterAdded
	{
		add
		{
			CharacterAdded__BackingField = (Action<Character>)Delegate.Combine(CharacterAdded__BackingField, value);
		}
		remove
		{
			CharacterAdded__BackingField = (Action<Character>)Delegate.Remove(CharacterAdded__BackingField, value);
		}
	}

	public event Action<Character> CharacterRemoved
	{
		add
		{
			CharacterRemoved__BackingField = (Action<Character>)Delegate.Combine(CharacterRemoved__BackingField, value);
		}
		remove
		{
			CharacterRemoved__BackingField = (Action<Character>)Delegate.Remove(CharacterRemoved__BackingField, value);
		}
	}

	public event Action CharacterCollectionChanged
	{
		add
		{
			CharacterCollectionChanged__BackingField = (Action)Delegate.Combine(CharacterCollectionChanged__BackingField, value);
		}
		remove
		{
			CharacterCollectionChanged__BackingField = (Action)Delegate.Remove(CharacterCollectionChanged__BackingField, value);
		}
	}

	public event Action PartyChanged
	{
		add
		{
			PartyChanged__BackingField = (Action)Delegate.Combine(PartyChanged__BackingField, value);
		}
		remove
		{
			PartyChanged__BackingField = (Action)Delegate.Remove(PartyChanged__BackingField, value);
		}
	}

	public event Action TeamChanged
	{
		add
		{
			TeamChanged__BackingField = (Action)Delegate.Combine(TeamChanged__BackingField, value);
		}
		remove
		{
			TeamChanged__BackingField = (Action)Delegate.Remove(TeamChanged__BackingField, value);
		}
	}

	public event Action<int> CharacterAcquired
	{
		add
		{
			CharacterAcquired__BackingField = (Action<int>)Delegate.Combine(CharacterAcquired__BackingField, value);
		}
		remove
		{
			CharacterAcquired__BackingField = (Action<int>)Delegate.Remove(CharacterAcquired__BackingField, value);
		}
	}

	public event Action<int> CurrencyUpdated
	{
		add
		{
			CurrencyUpdated__BackingField = (Action<int>)Delegate.Combine(CurrencyUpdated__BackingField, value);
		}
		remove
		{
			CurrencyUpdated__BackingField = (Action<int>)Delegate.Remove(CurrencyUpdated__BackingField, value);
		}
	}

	public event Action<int, bool> MissionAdded
	{
		add
		{
			MissionAdded__BackingField = (Action<int, bool>)Delegate.Combine(MissionAdded__BackingField, value);
		}
		remove
		{
			MissionAdded__BackingField = (Action<int, bool>)Delegate.Remove(MissionAdded__BackingField, value);
		}
	}

	public event Action<int> MissionUpdated
	{
		add
		{
			MissionUpdated__BackingField = (Action<int>)Delegate.Combine(MissionUpdated__BackingField, value);
		}
		remove
		{
			MissionUpdated__BackingField = (Action<int>)Delegate.Remove(MissionUpdated__BackingField, value);
		}
	}

	public event Action<int> MissionCompleted
	{
		add
		{
			MissionCompleted__BackingField = (Action<int>)Delegate.Combine(MissionCompleted__BackingField, value);
		}
		remove
		{
			MissionCompleted__BackingField = (Action<int>)Delegate.Remove(MissionCompleted__BackingField, value);
		}
	}

	public event Action<int> MissionCollected
	{
		add
		{
			MissionCollected__BackingField = (Action<int>)Delegate.Combine(MissionCollected__BackingField, value);
		}
		remove
		{
			MissionCollected__BackingField = (Action<int>)Delegate.Remove(MissionCollected__BackingField, value);
		}
	}

	public event Action<int> MissionViewed
	{
		add
		{
			MissionViewed__BackingField = (Action<int>)Delegate.Combine(MissionViewed__BackingField, value);
		}
		remove
		{
			MissionViewed__BackingField = (Action<int>)Delegate.Remove(MissionViewed__BackingField, value);
		}
	}

	public event Action<int> MissionPinned
	{
		add
		{
			MissionPinned__BackingField = (Action<int>)Delegate.Combine(MissionPinned__BackingField, value);
		}
		remove
		{
			MissionPinned__BackingField = (Action<int>)Delegate.Remove(MissionPinned__BackingField, value);
		}
	}

	public event Action InventoryChanged
	{
		add
		{
			InventoryChanged__BackingField = (Action)Delegate.Combine(InventoryChanged__BackingField, value);
		}
		remove
		{
			InventoryChanged__BackingField = (Action)Delegate.Remove(InventoryChanged__BackingField, value);
		}
	}

	public event Action GameKeyTotalChange
	{
		add
		{
			GameKeyTotalChange__BackingField = (Action)Delegate.Combine(GameKeyTotalChange__BackingField, value);
		}
		remove
		{
			GameKeyTotalChange__BackingField = (Action)Delegate.Remove(GameKeyTotalChange__BackingField, value);
		}
	}

	public event Action<string> TriggerSet
	{
		add
		{
			TriggerSet__BackingField = (Action<string>)Delegate.Combine(TriggerSet__BackingField, value);
		}
		remove
		{
			TriggerSet__BackingField = (Action<string>)Delegate.Remove(TriggerSet__BackingField, value);
		}
	}

	public event Action<string> TriggerUnset
	{
		add
		{
			TriggerUnset__BackingField = (Action<string>)Delegate.Combine(TriggerUnset__BackingField, value);
		}
		remove
		{
			TriggerUnset__BackingField = (Action<string>)Delegate.Remove(TriggerUnset__BackingField, value);
		}
	}

	public event Action<int> MailAdded
	{
		add
		{
			MailAdded__BackingField = (Action<int>)Delegate.Combine(MailAdded__BackingField, value);
		}
		remove
		{
			MailAdded__BackingField = (Action<int>)Delegate.Remove(MailAdded__BackingField, value);
		}
	}

	public event Action<int> MailViewed
	{
		add
		{
			MailViewed__BackingField = (Action<int>)Delegate.Combine(MailViewed__BackingField, value);
		}
		remove
		{
			MailViewed__BackingField = (Action<int>)Delegate.Remove(MailViewed__BackingField, value);
		}
	}

	public void Init()
	{
	}

	public void AddCharacter(ShopFigure shopFigure)
	{
		Character character = new Character(nextPlayerCharacterUID);
		CharacterDefinition charDef = GameManager.instance.characterDatabase.GetCharacter(shopFigure.characterUID);
		CharacterData data = CharacterRoller.RollCharacterData(charDef, character.uid, shopFigure.characterUID, shopFigure.level);
		character.Init(data);
		_characters.Add(character);
		OnCharacterAdded(character);
		OnCharacterCollectionChanged();
	}

	public void AddCharacter(CharacterDefinition definition, int characterLevel)
	{
		Character character = new Character(nextPlayerCharacterUID, definition);
		character.level = characterLevel;
		_characters.Add(character);
		OnCharacterAdded(character);
		OnCharacterCollectionChanged();
	}

	public void AddCharacter(CharacterDefinition definition)
	{
		Character character = new Character(nextPlayerCharacterUID, definition);
		_characters.Add(character);
		OnCharacterAdded(character);
		OnCharacterCollectionChanged();
	}

	public void AddCharacter(CharacterData data)
	{
		data.uid = nextPlayerCharacterUID;
		Character character = new Character(data);
		_characters.Add(character);
		OnCharacterAdded(character);
		OnCharacterCollectionChanged();
	}

	public void RemoveCharacter(Character character)
	{
		if (_characters.Contains(character))
		{
			_characters.Remove(character);
			OnCharacterRemoved(character);
			OnCharacterCollectionChanged();
		}
	}

	public void RemoveCharacterFromAll(Character character)
	{
		RemoveFromParty(character);
		RemoveCharacter(character);
	}

	public void RemoveLowestLevelCharacterWithUID(int playerCharacterUID)
	{
		Character character = null;
		for (int i = 0; i < _characters.Count; i++)
		{
			Character character2 = _characters[i];
			if (character2.characterDefinition.uid == playerCharacterUID && (character == null || character2.level < character.level))
			{
				character = character2;
			}
		}
		if (character != null)
		{
			RemoveCharacterFromAll(character);
		}
	}

	public void AddToParty(Character character)
	{
		if (!_characters.Contains(character) || _activeParty.Contains(character))
		{
			return;
		}
		if (_activeParty.Count < 6)
		{
			_activeParty.Add(character);
			OnPartyChanged();
		}
		else
		{
			SetTrigger("runTutorialSquadFull");
		}
	}

	public void RemoveFromParty(Character character)
	{
		if (_activeParty.Contains(character))
		{
			RemoveFromTeam(character);
			_activeParty.Remove(character);
			OnPartyChanged();
		}
	}

	public void AddToTeam(Character character)
	{
		if (_activeParty.Contains(character) && !_activeTeam.Contains(character) && _activeTeam.Count <= 2)
		{
			_activeTeam.Add(character);
			OnTeamChanged();
		}
	}

	public void RemoveFromTeam(Character character)
	{
		if (_activeTeam.Contains(character))
		{
			_activeTeam.Remove(character);
			OnTeamChanged();
		}
	}

	public void HealActiveParty()
	{
		for (int i = 0; i < _activeParty.Count; i++)
		{
			_activeParty[i].hitPoints = _activeParty[i].maxHitPoints;
		}
	}

	public Character GetCharacter(int playerCharacterUID)
	{
		return _characters.Find((Character obj) => obj.uid == playerCharacterUID);
	}

	public bool IsCharacterInParty(Character character)
	{
		return _activeParty.Contains(character);
	}

	public bool IsCharacterInTeam(Character character)
	{
		return _activeTeam.Contains(character);
	}

	public void AcquireCharacter(int characterUID)
	{
		if (_charactersAcquired.Contains(characterUID))
		{
			return;
		}
		_charactersAcquired.Add(characterUID);
		OnCharacterAcquired(characterUID);
		int count = _charactersAcquired.Count;
		AchievementData achievementData = GameManager.instance.achievementsDatabase.AchievementDataForId("TTG_MAYBEJUSTONEMORE");
		if (count >= achievementData.amountNeeded)
		{
			AchievementsDatabase.UnlockAchievementId("TTG_MAYBEJUSTONEMORE", achievementData.amountNeeded);
		}
		achievementData = GameManager.instance.achievementsDatabase.AchievementDataForId("TTG_YOUREMYFAVORITECUSTOMER");
		if (count >= achievementData.amountNeeded)
		{
			AchievementsDatabase.UnlockAchievementId("TTG_YOUREMYFAVORITECUSTOMER", achievementData.amountNeeded);
		}
		if (count >= GameManager.instance.characterDatabase.totalCharacters - 1)
		{
			AchievementsDatabase.UnlockAchievementId("TTG_GOTTASNATCHEMALL");
		}
		if (!GameManager.instance.characterDatabase.GetCharacter(characterUID).is80sFigure)
		{
			return;
		}
		List<CharacterDefinition> list = GameManager.instance.characterDatabase.characters.FindAll((CharacterDefinition x) => x.is80sFigure);
		for (int i = 0; i < list.Count; i++)
		{
			if (!HasAcquiredCharacter(list[i]))
			{
				return;
			}
		}
		AchievementsDatabase.UnlockAchievementId("TTG_80SKIDS");
	}

	public bool HasAcquiredCharacter(CharacterDefinition definition)
	{
		return _charactersAcquired.Contains(definition.uid);
	}

	public bool HasAcquiredCharacter(int characterUID)
	{
		return _charactersAcquired.Contains(characterUID);
	}

	public bool HasCharacter(int defUID)
	{
		for (int i = 0; i < _characters.Count; i++)
		{
			if (_characters[i].characterDefinition.uid == defUID)
			{
				return true;
			}
		}
		return false;
	}

	public bool HasCharacterAtLevel(int level)
	{
		for (int i = 0; i < _characters.Count; i++)
		{
			if (_characters[i].level >= level)
			{
				return true;
			}
		}
		return false;
	}

	public bool HasCharacterAtLevelAndNotShinyRank(int level, int shinyRank)
	{
		for (int i = 0; i < _characters.Count; i++)
		{
			if (_characters[i].level >= level && _characters[i].shinyRank != shinyRank)
			{
				return true;
			}
		}
		return false;
	}

	public bool HasCharacterAtLevelAndModChipUnlocked(int level)
	{
		for (int i = 0; i < _characters.Count; i++)
		{
			if (_characters[i].level >= level && _characters[i].modChipUnlocked)
			{
				return true;
			}
		}
		return false;
	}

	public void CheckSupedUpSquadAchievement()
	{
		if (awardedSupedUpSqaudAchievement)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < _characters.Count; i++)
		{
			if (_characters[i].isMaxLevel && ++num >= 10)
			{
				awardedSupedUpSqaudAchievement = true;
				AchievementsDatabase.UnlockAchievementId("TTG_SUPEDUPSQUAD");
				break;
			}
		}
	}

	public void AddCurrency(int amount)
	{
		_currency += amount;
		OnCurrencyUpdated();
	}

	public void AddCurrencyNoEvent(int amount)
	{
		_currency += amount;
	}

	public void RemoveCurrency(int amount)
	{
		_currency = Mathf.Max(_currency - amount, 0);
		OnCurrencyUpdated();
	}

	public void AddCurrencyTickets(int amount)
	{
		_currencyTickets += amount;
	}

	public void RemoveCurrencyTickets(int amount)
	{
		_currencyTickets = Mathf.Max(_currencyTickets - amount, 0);
	}

	public void AddToDefeatedNPCs(string npcGUID)
	{
		if (!string.IsNullOrEmpty(npcGUID) && !_defeatedNPCs.Contains(npcGUID))
		{
			_defeatedNPCs.Add(npcGUID);
		}
	}

	public bool HasDefeatedNPC(string npcGUID)
	{
		return _defeatedNPCs.Contains(npcGUID);
	}

	public void ClearDefeatedNPCs()
	{
		_defeatedNPCs.Clear();
	}

	private ShopPurchaseData GetShopPurchaseData(string inventoryName)
	{
		for (int i = 0; i < _shopPurchaseData.Count; i++)
		{
			if (_shopPurchaseData[i].storeInventoryName.Equals(inventoryName))
			{
				return _shopPurchaseData[i];
			}
		}
		return null;
	}

	public void AddFigureToPurchaseData(string inventoryName, string figureSpot)
	{
		ShopPurchaseData shopPurchaseData = GetShopPurchaseData(inventoryName);
		if (shopPurchaseData == null)
		{
			shopPurchaseData = new ShopPurchaseData();
			shopPurchaseData.storeInventoryName = inventoryName;
			shopPurchaseData.lastRestockDay = _currentDay;
			_shopPurchaseData.Add(shopPurchaseData);
		}
		if (!shopPurchaseData.purchasedFigures.Contains(figureSpot))
		{
			shopPurchaseData.purchasedFigures.Add(figureSpot);
		}
	}

	public bool HasPurchasedShopFigure(string inventoryName, string figureSpot)
	{
		ShopPurchaseData data = GetShopPurchaseData(inventoryName);
		return data != null && data.purchasedFigures.Contains(figureSpot);
	}

	public void ClearShopPurchaseData()
	{
		_shopPurchaseData.Clear();
	}

	public void SetCurrentDay(int day)
	{
		_currentDay = day;
	}

	public void SetCurrentTime(int time)
	{
		_currentTime = time;
	}

	public void IncreaseCurrentTime(int increaseTime)
	{
		List<NewsFlash> newsFlashes = GameManager.instance.communicatorDatabase.newsFlashes;
		List<NewsFlash> list = new List<NewsFlash>();
		for (int i = 0; i < newsFlashes.Count; i++)
		{
			NewsFlash newsFlash = newsFlashes[i];
			NewsFlashData newsFlashData = GetNewsFlashData(newsFlash.uid);
			MissionCompletedData missionCompletedData = GetMissionCompletedData(newsFlash.missionUIDRequired);
			if (missionCompletedData != null && (newsFlashData == null || _currentDay <= newsFlashData.dayActive + newsFlash.durationDays) && _currentDay >= missionCompletedData.dayCompleted + newsFlash.daysAfter && (_currentTime <= newsFlash.timeOfDay || (_currentTime >= newsFlash.timeOfDay && _currentTime <= newsFlash.timeOfDay + newsFlash.durationTime)) && !list.Contains(newsFlash) && (newsFlashData == null || !newsFlashData.completed))
			{
				list.Add(newsFlash);
			}
		}
		bool flag = true;
		int num = _currentTime + increaseTime;
		for (int j = 0; j < list.Count; j++)
		{
			NewsFlash newsFlash2 = list[j];
			if (newsFlash2.timeOfDay <= num && num <= newsFlash2.timeOfDay + newsFlash2.durationTime)
			{
				Debug.Log("Increasing time will pass news flash: " + newsFlash2.title);
				flag = false;
			}
		}
		if (flag)
		{
			_currentTime += increaseTime;
		}
		else
		{
			Debug.Log("Do not allow time increase");
		}
	}

	public void AddItem(ItemDefinition item, int count)
	{
		if (count < 1 || item == null)
		{
			return;
		}
		if (item.stackSize == 1)
		{
			do
			{
				_inventory.Add(new InventoryItem(item, 1));
				count--;
			}
			while (count != 0);
		}
		else
		{
			List<InventoryItem> list = _inventory.FindAll((InventoryItem obj) => obj.item == item);
			for (int i = 0; i < list.Count; i++)
			{
				int num = item.stackSize - list[i].count;
				if (count <= num)
				{
					list[i].count += count;
					count = 0;
					break;
				}
				list[i].count += num;
				count -= num;
			}
			if (count > 0)
			{
				int num2 = Mathf.CeilToInt((float)count / (float)item.stackSize);
				while (num2 > 0)
				{
					num2--;
					if (num2 == 0)
					{
						_inventory.Add(new InventoryItem(item, count));
						count = 0;
					}
					else
					{
						_inventory.Add(new InventoryItem(item, item.stackSize));
						count -= item.stackSize;
					}
				}
			}
		}
		if (item is ModChipDefinition)
		{
			SetTrigger("runTutorialFirstModChipFound");
		}
		OnInventoryChanged();
	}

	public void AddItem(int uid, int count)
	{
		AddItem(GameManager.instance.itemDatabase.GetItem(uid), count);
	}

	public void AddItem(ItemDefinition item)
	{
		AddItem(item, 1);
	}

	public void RemoveItem(ItemDefinition item, int count)
	{
		if (count < 1 || item == null)
		{
			return;
		}
		List<InventoryItem> list = _inventory.FindAll((InventoryItem obj) => obj.item == item);
		if (list.Count == 0)
		{
			Debug.LogError("There are no instances of this item in the player's inventory to remove");
			return;
		}
		if (item.stackSize == 1)
		{
			if (list.Count < count)
			{
				Debug.LogError("The player doesn't have the sufficient number of items that need to be removed");
				return;
			}
			for (int i = 0; i < count; i++)
			{
				_inventory.Remove(list[i]);
			}
		}
		else
		{
			int num = 0;
			for (int j = 0; j < list.Count; j++)
			{
				num += list[j].count;
			}
			if (num < count)
			{
				Debug.LogError("The player doesn't have enough to remove");
				return;
			}
			for (int k = 0; k < list.Count; k++)
			{
				if (count <= list[k].count)
				{
					list[k].count -= count;
					if (list[k].count == 0)
					{
						_inventory.Remove(list[k]);
					}
					break;
				}
				count -= list[k].count;
				_inventory.Remove(list[k]);
			}
		}
		OnInventoryChanged();
	}

	public void RemoveItem(int uid, int count)
	{
		RemoveItem(GameManager.instance.itemDatabase.GetItem(uid), count);
	}

	public void RemoveItem(ItemDefinition item)
	{
		RemoveItem(item, 1);
	}

	public bool HasItemOfType(Type type)
	{
		return _inventory.Find((InventoryItem obj) => obj.item.GetType() == type) != null;
	}

	// Port-only: generic body not dumped; forwards to the Type overload above.
	public bool HasItemOfType<T>() where T : ItemDefinition
	{
		return HasItemOfType(typeof(T));
	}

	public bool HasAcquiredItem(ItemDefinition itemDef)
	{
		for (int i = 0; i < _inventory.Count; i++)
		{
			if (_inventory[i].item.Equals(itemDef))
			{
				return true;
			}
		}
		return false;
	}

	public bool HasMissionCompleted(int missionUID)
	{
		for (int i = 0; i < _completedMissions.Count; i++)
		{
			if (_completedMissions[i].uid.Equals(missionUID))
			{
				return true;
			}
		}
		return false;
	}

	public MissionCompletedData GetMissionCompletedData(int missionUID)
	{
		for (int i = 0; i < _completedMissions.Count; i++)
		{
			if (_completedMissions[i].uid.Equals(missionUID))
			{
				return _completedMissions[i];
			}
		}
		return null;
	}

	public void DeleteCompletedMission(int missionUID)
	{
		for (int i = 0; i < _completedMissions.Count; i++)
		{
			if (_completedMissions[i].uid == missionUID)
			{
				_completedMissions.RemoveAt(i);
			}
		}
	}

	public MissionData GetMissionData(int missionUID)
	{
		for (int i = 0; i < _activeMissions.Count; i++)
		{
			if (_activeMissions[i].uid == missionUID)
			{
				return _activeMissions[i];
			}
		}
		return null;
	}

	public MissionData GetPinnedMission()
	{
		for (int i = 0; i < _activeMissions.Count; i++)
		{
			MissionData missionData = _activeMissions[i];
			if (missionData.pinned && !missionData.collected)
			{
				return missionData;
			}
		}
		return null;
	}

	public void AddMission(int missionUID)
	{
		if (GetMissionData(missionUID) == null && GetMissionCompletedData(missionUID) == null)
		{
			MissionData missionData = new MissionData();
			missionData.uid = missionUID;
			missionData.active = true;
			_activeMissions.Add(missionData);
			OnMissionAdded(missionUID);
			if (_activeMissions.Count == 1)
			{
				PinMission(missionUID);
			}
		}
		Save();
	}

	public void AddDialogueMission(int missionUID)
	{
		if (GetMissionData(missionUID) == null && GetMissionCompletedData(missionUID) == null)
		{
			MissionData missionData = new MissionData();
			missionData.uid = missionUID;
			missionData.active = true;
			_activeMissions.Add(missionData);
			OnDialogueMissionAdded(missionUID);
			if (_activeMissions.Count == 1)
			{
				PinMission(missionUID);
			}
		}
		Save();
	}

	public void CompleteMission(int missionUID, bool autoCollect = false)
	{
		if (autoCollect)
		{
			MissionData missionData = GetMissionData(missionUID);
			CollectMission(missionUID);
			OnMissionCompleted(missionUID);
			if (missionData != null && missionData.pinned)
			{
				PinFirstMissionIfAvailable(missionUID);
			}
		}
		for (int i = 0; i < _activeMissions.Count; i++)
		{
			MissionData missionData2 = _activeMissions[i];
			if (missionData2.uid == missionUID)
			{
				missionData2.completed = true;
				OnMissionCompleted(missionUID);
				if (missionData2.pinned)
				{
					PinFirstMissionIfAvailable(missionUID);
				}
			}
		}
		Save();
	}

	public void RemoveMission(int missionUID)
	{
		int num = -1;
		for (int i = 0; i < _activeMissions.Count; i++)
		{
			if (_activeMissions[i].uid == missionUID)
			{
				num = i;
				if (_activeMissions[i].pinned)
				{
					PinFirstMissionIfAvailable(missionUID);
				}
			}
		}
		if (num > -1)
		{
			_activeMissions.RemoveAt(num);
		}
		OnMissionUpdated(missionUID);
	}

	public void UpdateMission(int missionUID)
	{
		for (int i = 0; i < _activeMissions.Count; i++)
		{
			if (_activeMissions[i].uid == missionUID)
			{
				OnMissionUpdated(missionUID);
			}
		}
	}

	public void CollectMission(int missionUID, bool notify = true)
	{
		int missionUID2 = -1;
		int num = -1;
		for (int i = 0; i < _activeMissions.Count; i++)
		{
			MissionData missionData = _activeMissions[i];
			if (missionData.uid != missionUID)
			{
				continue;
			}
			missionData.collected = true;
			MissionCompletedData missionCompletedData = new MissionCompletedData();
			missionCompletedData.uid = missionUID;
			missionCompletedData.dayCompleted = _currentDay;
			if (!_completedMissions.Contains(missionCompletedData))
			{
				_completedMissions.Add(missionCompletedData);
			}
			Mission mission = GameManager.instance.communicatorDatabase.GetMission(missionUID);
			if (mission.activatesMission > -1)
			{
				AddMission(mission.activatesMission);
			}
			num = i;
			missionUID2 = missionUID;
			if (missionData.pinned)
			{
				PinFirstMissionIfAvailable(missionUID);
			}
		}
		if (num > -1)
		{
			_activeMissions.RemoveAt(num);
			_activeMissions.TrimExcess();
			if (notify)
			{
				OnMissionUpdated(missionUID2);
			}
		}
		if (_activeMissions.Count == 0)
		{
			OnMissionPinned(-1);
		}
		OnMissionCollected(missionUID);
		if (GameManager.instance != null)
		{
			AchievementData achievementData = GameManager.instance.achievementsDatabase.AchievementDataForId("TTG_MISSIONMASTER");
			if (_completedMissions.Count == achievementData.amountNeeded)
			{
				AchievementsDatabase.UnlockAchievementId("TTG_MISSIONMASTER", achievementData.amountNeeded);
			}
			if (GameManager.instance.communicatorDatabase.GetMission(missionUID).type == MissionType.Side)
			{
				List<Mission> allSideMissions = GameManager.instance.communicatorDatabase.GetAllSideMissions();
				bool flag2 = true;
				for (int j = 0; j < allSideMissions.Count; j++)
				{
					if (!HasMissionCompleted(allSideMissions[j].uid))
					{
						flag2 = false;
						break;
					}
				}
				if (flag2)
				{
					AchievementsDatabase.UnlockAchievementId("TTG_QUESTKING");
				}
			}
			CharacterName npcOwner = GameManager.instance.communicatorDatabase.GetMission(missionUID).npcOwner;
			string text = string.Empty;
			switch (npcOwner)
			{
			case CharacterName.Cyborg:
				text = "TTG_BOOTOTHEYAH";
				break;
			case CharacterName.BeastBoy:
				text = "TTG_BEASTYBESTIES";
				break;
			case CharacterName.Raven:
				text = "TTG_THANKSIGUESS";
				break;
			case CharacterName.Starfire:
				text = "TTG_THEACHIEVEMENT";
				break;
			}
			if (npcOwner != CharacterName.None && !string.IsNullOrEmpty(text))
			{
				List<Mission> allMissionsOwnedByNPC = GameManager.instance.communicatorDatabase.GetAllMissionsOwnedByNPC(npcOwner);
				bool flag = true;
				for (int k = 0; k < allMissionsOwnedByNPC.Count; k++)
				{
					if (!HasMissionCompleted(allMissionsOwnedByNPC[k].uid))
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					AchievementsDatabase.UnlockAchievementId(text);
				}
			}
		}
		Save();
	}

	public void PinFirstMissionIfAvailable(int unpinnedMissionUID)
	{
		int num = -1;
		for (int i = 0; i < _activeMissions.Count; i++)
		{
			Mission mission = GameManager.instance.communicatorDatabase.GetMission(_activeMissions[i].uid);
			if (mission.type == MissionType.Story && mission.uid != unpinnedMissionUID)
			{
				num = _activeMissions[i].uid;
				break;
			}
		}
		if (num == -1)
		{
			for (int j = 0; j < _activeMissions.Count; j++)
			{
				if (_activeMissions[j].uid != unpinnedMissionUID)
				{
					num = _activeMissions[j].uid;
					break;
				}
			}
		}
		if (num > -1)
		{
			MissionData missionData = GetMissionData(num);
			missionData.pinned = true;
			OnMissionPinned(missionData.uid);
		}
		if (_activeMissions.Count == 0)
		{
			OnMissionPinned(-1);
		}
	}

	public void PinMission(int missionUID)
	{
		if (_activeMissions.Count == 1)
		{
			_activeMissions[0].pinned = true;
			OnMissionPinned(_activeMissions[0].uid);
			return;
		}
		bool flag = false;
		for (int i = 0; i < _activeMissions.Count; i++)
		{
			MissionData missionData = _activeMissions[i];
			if (missionData.uid == missionUID && !missionData.pinned)
			{
				missionData.pinned = true;
				continue;
			}
			flag |= missionUID > 0 && missionData.uid == missionUID;
			missionData.pinned = false;
		}
		OnMissionPinned(missionUID);
		if (flag)
		{
			PinFirstMissionIfAvailable(missionUID);
		}
	}

	public void ViewMission(int missionUID)
	{
		for (int i = 0; i < _activeMissions.Count; i++)
		{
			if (_activeMissions[i].uid == missionUID)
			{
				_activeMissions[i].viewed = true;
				OnMissionViewed(missionUID);
			}
		}
	}

	public MailData GetMailData(int mailUID)
	{
		for (int i = 0; i < _activeMail.Count; i++)
		{
			if (_activeMail[i].uid == mailUID)
			{
				return _activeMail[i];
			}
		}
		return null;
	}

	public int GetMailIndex(int mailUID)
	{
		for (int i = 0; i < _activeMail.Count; i++)
		{
			if (_activeMail[i].uid == mailUID)
			{
				return i;
			}
		}
		return -1;
	}

	public void AddMail(int mailUID)
	{
		bool flag = false;
		for (int i = 0; i < _activeMail.Count; i++)
		{
			flag |= _activeMail[i].uid == mailUID;
		}
		if (!flag)
		{
			MailData mailData = new MailData();
			mailData.uid = mailUID;
			_activeMail.Add(mailData);
		}
		OnMailAdded(mailUID);
	}

	public void ViewMail(int mailUID)
	{
		for (int i = 0; i < _activeMail.Count; i++)
		{
			if (_activeMail[i].uid == mailUID)
			{
				_activeMail[i].viewed = true;
			}
		}
		OnMailViewed(mailUID);
	}

	public NewsFlashData GetNewsFlashData(int newsFlashUID)
	{
		for (int i = 0; i < _activeNewsFlashes.Count; i++)
		{
			if (_activeNewsFlashes[i].uid == newsFlashUID)
			{
				return _activeNewsFlashes[i];
			}
		}
		return null;
	}

	public bool HasCompletedNewsFlash(int newsFlashUID)
	{
		for (int i = 0; i < _completedNewsFlashes.Count; i++)
		{
			if (_completedNewsFlashes[i] == newsFlashUID)
			{
				return true;
			}
		}
		return false;
	}

	public void AddNewsFlash(int newsFlashUID)
	{
		if (GetNewsFlashData(newsFlashUID) == null)
		{
			NewsFlashData newsFlashData = new NewsFlashData();
			newsFlashData.uid = newsFlashUID;
			newsFlashData.dayActive = _currentDay;
			newsFlashData.timeActive = _currentTime;
			newsFlashData.active = true;
			_activeNewsFlashes.Add(newsFlashData);
		}
	}

	public void MarkNewsFlashShown(int newsFlashUID)
	{
		for (int i = 0; i < _activeNewsFlashes.Count; i++)
		{
			if (_activeNewsFlashes[i].uid == newsFlashUID)
			{
				_activeNewsFlashes[i].shown = true;
			}
		}
	}

	public void CompleteNewsFlash(int newsFlashUID)
	{
		for (int i = 0; i < _activeNewsFlashes.Count; i++)
		{
			if (_activeNewsFlashes[i].uid == newsFlashUID)
			{
				_activeNewsFlashes[i].completed = true;
			}
		}
	}

	public void CollectGlint(string guid, int dayCollected)
	{
		SaveUtility.SetInt(guid, dayCollected);
	}

	public bool HasCollectedGlintGUID(string guid)
	{
		return SaveUtility.GetInt(guid, -1) > -1;
	}

	public int GetCollectedGlintGUIDDay(string guid)
	{
		return SaveUtility.GetInt(guid);
	}

	public void ClearCollectedGlintGUID(string guid)
	{
		SaveUtility.SetInt(guid, -1);
	}

	public void AddUnlockedTunnel(string guid)
	{
		if (!_unlockedTunnels.Contains(guid))
		{
			_unlockedTunnels.Add(guid);
		}
	}

	public bool HasUnlockedTunnel(string guid)
	{
		return _unlockedTunnels.Contains(guid);
	}

	public int GetUnlockedTunnelCount()
	{
		return _unlockedTunnels.Count;
	}

	public void AddViewedLibraryCharacter(int uid)
	{
		if (!_viewedLibraryCharacters.Contains(uid))
		{
			_viewedLibraryCharacters.Add(uid);
		}
	}

	public bool HasViewedLibraryCharacter(int uid)
	{
		return _viewedLibraryCharacters.Contains(uid);
	}

	public int GetViewedLibraryCharacterCount()
	{
		return _viewedLibraryCharacters.Count;
	}

	public void SetTrigger(string trigger)
	{
		if (_triggers.Contains(trigger))
		{
			Debug.Log(string.Format("Trigger '{0}' has already been set", trigger));
			return;
		}
		_triggers.Add(trigger);
		OnTriggerSet(trigger);
	}

	public void UnsetTrigger(string trigger)
	{
		if (_triggers.Contains(trigger))
		{
			_triggers.Remove(trigger);
			OnTriggerUnset(trigger);
		}
	}

	public bool HasTriggered(string trigger)
	{
		return _triggers.Contains(trigger);
	}

	public void AddToKeyTotal(string keyName)
	{
		SaveUtility.SetInt(keyName, SaveUtility.GetInt(keyName) + 1, false);
		OnGameKeyTotalChange();
	}

	public void RemoveFromKeyTotal(string keyName)
	{
		SaveUtility.SetInt(keyName, Mathf.Max(0, SaveUtility.GetInt(keyName) - 1), false);
		OnGameKeyTotalChange();
	}

	public int TotalForKey(string keyName)
	{
		return SaveUtility.GetInt(keyName);
	}

	public void AddCompletedTournament(TournamentDefinition tournamentDef)
	{
		bool flag = false;
		for (int i = 0; i < _completedTournaments.Count; i++)
		{
			flag |= _completedTournaments[i].tournamentName.Equals(tournamentDef.tournamentName);
		}
		if (!flag)
		{
			TournamentCompletedData tournamentCompletedData = new TournamentCompletedData();
			tournamentCompletedData.dayCompleted = _currentDay;
			tournamentCompletedData.tournamentName = tournamentDef.tournamentName;
			_completedTournaments.Add(tournamentCompletedData);
			Save();
		}
	}

	public TournamentCompletedData GetTournamentCompletedData(TournamentDefinition tournamentDef)
	{
		for (int i = 0; i < _completedTournaments.Count; i++)
		{
			if (_completedTournaments[i].tournamentName.Equals(tournamentDef.tournamentName))
			{
				return _completedTournaments[i];
			}
		}
		return null;
	}

	public void Save()
	{
		if (usingTestData)
		{
			Debug.Log("Skipping Save since using test data");
			return;
		}
		if (!_isSavingEnabled)
		{
			Debug.Log("Saving is currently disabled");
			return;
		}
		PlayerData playerData = new PlayerData();
		playerData.name = _name;
		playerData.nextPlayerCharacterUID = _nextPlayerCharacterUID;
		playerData.currency = _currency;
		playerData.currentDay = _currentDay;
		playerData.currentTime = _currentTime;
		for (int i = 0; i < _characters.Count; i++)
		{
			playerData.characters.Add(_characters[i].GetCharacterData());
		}
		for (int j = 0; j < _activeParty.Count; j++)
		{
			playerData.activeParty.Add(_activeParty[j].uid);
		}
		for (int k = 0; k < _activeTeam.Count; k++)
		{
			playerData.activeTeam.Add(_activeTeam[k].uid);
		}
		for (int l = 0; l < _charactersAcquired.Count; l++)
		{
			playerData.charactersAcquired.Add(_charactersAcquired[l]);
		}
		for (int m = 0; m < _activeMissions.Count; m++)
		{
			playerData.activeMissions.Add(_activeMissions[m]);
		}
		for (int n = 0; n < _activeMail.Count; n++)
		{
			playerData.activeMail.Add(_activeMail[n]);
		}
		for (int num = 0; num < _inventory.Count; num++)
		{
			playerData.inventory.Add(_inventory[num].GetInventoryItemData());
		}
		for (int num2 = 0; num2 < _activeNewsFlashes.Count; num2++)
		{
			playerData.activeNewsFlashes.Add(_activeNewsFlashes[num2]);
		}
		for (int num3 = 0; num3 < _completedMissions.Count; num3++)
		{
			playerData.completedMissions.Add(_completedMissions[num3]);
		}
		for (int num4 = 0; num4 < _completedTournaments.Count; num4++)
		{
			playerData.completedTournaments.Add(_completedTournaments[num4]);
		}
		for (int num5 = 0; num5 < _completedNewsFlashes.Count; num5++)
		{
			playerData.completedNewsFlashes.Add(_completedNewsFlashes[num5]);
		}
		for (int num6 = 0; num6 < _defeatedNPCs.Count; num6++)
		{
			playerData.defeatedNPCs.Add(_defeatedNPCs[num6]);
		}
		for (int num7 = 0; num7 < _unlockedTunnels.Count; num7++)
		{
			playerData.unlockedTunnels.Add(_unlockedTunnels[num7]);
		}
		for (int num8 = 0; num8 < _viewedLibraryCharacters.Count; num8++)
		{
			playerData.viewedLibraryCharacters.Add(_viewedLibraryCharacters[num8]);
		}
		for (int num9 = 0; num9 < _shopPurchaseData.Count; num9++)
		{
			playerData.shopPurchaseData.Add(_shopPurchaseData[num9]);
		}
		playerData.triggers.AddRange(_triggers);
		SaveUtility.SavePlayerData(playerData);
	}

	public void Load()
	{
		if (GameManager.instance.gameSettings.useTestDataInBuild && GameManager.instance.gameSettings.playerTestData != null)
		{
			PlayerTestData playerTestData = GameManager.instance.gameSettings.playerTestData;
			_name = playerTestData.name;
			_currency = playerTestData.currency;
			_nextPlayerCharacterUID = playerTestData.nextPlayerCharacterUID;
			_characters.Clear();
			_activeParty.Clear();
			_activeTeam.Clear();
			_charactersAcquired.Clear();
			_defeatedNPCs.Clear();
			_triggers.Clear();
			_inventory.Clear();
			_activeMissions.Clear();
			_activeMail.Clear();
			_activeNewsFlashes.Clear();
			_completedMissions.Clear();
			_completedTournaments.Clear();
			_completedNewsFlashes.Clear();
			_unlockedTunnels.Clear();
			_viewedLibraryCharacters.Clear();
			_shopPurchaseData.Clear();
			for (int i = 0; i < playerTestData.characters.Count; i++)
			{
				_characters.Add(new Character(playerTestData.characters[i]));
			}
			for (int j = 0; j < playerTestData.activeParty.Count; j++)
			{
				_activeParty.Add(GetCharacter(playerTestData.activeParty[j]));
			}
			for (int k = 0; k < playerTestData.activeTeam.Count; k++)
			{
				_activeTeam.Add(GetCharacter(playerTestData.activeTeam[k]));
			}
			for (int l = 0; l < playerTestData.charactersAcquired.Count; l++)
			{
				_charactersAcquired.Add(playerTestData.charactersAcquired[l]);
			}
			for (int m = 0; m < playerTestData.inventory.Count; m++)
			{
				_inventory.Add(new InventoryItem(playerTestData.inventory[m]));
			}
			for (int n = 0; n < playerTestData.unlockedTunnels.Count; n++)
			{
				_unlockedTunnels.Add(playerTestData.unlockedTunnels[n]);
			}
			for (int num = 0; num < playerTestData.viewedLibraryCharacters.Count; num++)
			{
				_viewedLibraryCharacters.Add(playerTestData.viewedLibraryCharacters[num]);
			}
			for (int num2 = 0; num2 < playerTestData.triggers.Count; num2++)
			{
				_triggers.Add(playerTestData.triggers[num2]);
			}
			usingTestData = true;
			Debug.Log("Loaded Player Test Data for Player Named " + _name);
			return;
		}
		if (!SaveUtility.PlayerDataAvailable())
		{
			Debug.Log("Save File Doesn't Exist. Creating One...");
			Save();
			return;
		}
		PlayerData playerData = SaveUtility.LoadPlayerData();
		_name = playerData.name;
		_nextPlayerCharacterUID = playerData.nextPlayerCharacterUID;
		_currency = playerData.currency;
		_characters.Clear();
		_activeParty.Clear();
		_activeTeam.Clear();
		_charactersAcquired.Clear();
		_defeatedNPCs.Clear();
		_triggers.Clear();
		_inventory.Clear();
		_activeMissions.Clear();
		_activeMail.Clear();
		_activeNewsFlashes.Clear();
		_completedMissions.Clear();
		_completedTournaments.Clear();
		_completedNewsFlashes.Clear();
		_unlockedTunnels.Clear();
		_viewedLibraryCharacters.Clear();
		_shopPurchaseData.Clear();
		_currentDay = playerData.currentDay;
		_currentTime = playerData.currentTime;
		if (playerData.characters == null)
		{
			playerData.characters = new List<CharacterData>();
		}
		for (int num3 = 0; num3 < playerData.characters.Count; num3++)
		{
			if (playerData.characters[num3] != null && playerData.characters[num3].uid > -1)
			{
				_characters.Add(new Character(playerData.characters[num3]));
			}
		}
		if (playerData.activeParty == null)
		{
			playerData.activeParty = new List<int>();
		}
		int count = playerData.activeParty.Count;
		List<int> list = new List<int>();
		for (int num4 = 0; num4 < count; num4++)
		{
			Character character = GetCharacter(playerData.activeParty[num4]);
			if (character == null)
			{
				list.Add(playerData.activeParty[num4]);
			}
			else
			{
				_activeParty.Add(character);
			}
		}
		for (int num5 = 0; num5 < list.Count; num5++)
		{
			playerData.activeParty.Remove(list[num5]);
		}
		if (playerData.activeTeam == null)
		{
			playerData.activeTeam = new List<int>();
		}
		if (playerData.charactersAcquired == null)
		{
			playerData.charactersAcquired = new List<int>();
		}
		for (int num6 = 0; num6 < playerData.charactersAcquired.Count; num6++)
		{
			_charactersAcquired.Add(playerData.charactersAcquired[num6]);
		}
		if (playerData.defeatedNPCs == null)
		{
			playerData.defeatedNPCs = new List<string>();
		}
		for (int num7 = 0; num7 < playerData.defeatedNPCs.Count; num7++)
		{
			if (!string.IsNullOrEmpty(playerData.defeatedNPCs[num7]))
			{
				_defeatedNPCs.Add(playerData.defeatedNPCs[num7]);
			}
		}
		if (playerData.triggers == null)
		{
			playerData.triggers = new List<string>();
		}
		_triggers.AddRange(playerData.triggers);
		if (System.Environment.GetEnvironmentVariable("PORT_ADD_TRIGGERS") != null) _triggers.AddRange(System.Environment.GetEnvironmentVariable("PORT_ADD_TRIGGERS").Split(',')); // PORTDEBUG-TEMP
		if (playerData.inventory == null)
		{
			playerData.inventory = new List<InventoryItemData>();
		}
		for (int num8 = 0; num8 < playerData.inventory.Count; num8++)
		{
			if (playerData.inventory[num8] != null)
			{
				_inventory.Add(new InventoryItem(playerData.inventory[num8]));
			}
		}
		if (playerData.activeMissions == null)
		{
			playerData.activeMissions = new List<MissionData>();
		}
		for (int num9 = 0; num9 < playerData.activeMissions.Count; num9++)
		{
			if (playerData.activeMissions[num9] != null && playerData.activeMissions[num9].uid > -1)
			{
				_activeMissions.Add(playerData.activeMissions[num9]);
			}
		}
		if (playerData.activeMail == null)
		{
			playerData.activeMail = new List<MailData>();
		}
		for (int num10 = 0; num10 < playerData.activeMail.Count; num10++)
		{
			if (playerData.activeMail[num10] != null && playerData.activeMail[num10].uid > -1)
			{
				_activeMail.Add(playerData.activeMail[num10]);
			}
		}
		if (playerData.activeNewsFlashes == null)
		{
			playerData.activeNewsFlashes = new List<NewsFlashData>();
		}
		for (int num11 = 0; num11 < playerData.activeNewsFlashes.Count; num11++)
		{
			if (playerData.activeNewsFlashes[num11] != null && playerData.activeNewsFlashes[num11].uid > -1)
			{
				_activeNewsFlashes.Add(playerData.activeNewsFlashes[num11]);
			}
		}
		if (playerData.completedMissions == null)
		{
			playerData.completedMissions = new List<MissionCompletedData>();
		}
		for (int num12 = 0; num12 < playerData.completedMissions.Count; num12++)
		{
			if (playerData.completedMissions[num12] != null && playerData.completedMissions[num12].uid > -1)
			{
				_completedMissions.Add(playerData.completedMissions[num12]);
			}
		}
		if (playerData.completedTournaments == null)
		{
			playerData.completedTournaments = new List<TournamentCompletedData>();
		}
		for (int num13 = 0; num13 < playerData.completedTournaments.Count; num13++)
		{
			if (playerData.completedTournaments[num13] != null)
			{
				_completedTournaments.Add(playerData.completedTournaments[num13]);
			}
		}
		if (playerData.completedNewsFlashes == null)
		{
			playerData.completedNewsFlashes = new List<int>();
		}
		for (int num14 = 0; num14 < playerData.completedNewsFlashes.Count; num14++)
		{
			if (playerData.completedNewsFlashes[num14] > -1)
			{
				_completedNewsFlashes.Add(playerData.completedNewsFlashes[num14]);
			}
		}
		if (playerData.unlockedTunnels == null)
		{
			playerData.unlockedTunnels = new List<string>();
		}
		for (int num15 = 0; num15 < playerData.unlockedTunnels.Count; num15++)
		{
			if (!string.IsNullOrEmpty(playerData.unlockedTunnels[num15]))
			{
				_unlockedTunnels.Add(playerData.unlockedTunnels[num15]);
			}
		}
		if (playerData.viewedLibraryCharacters == null)
		{
			playerData.viewedLibraryCharacters = new List<int>();
		}
		for (int num16 = 0; num16 < playerData.viewedLibraryCharacters.Count; num16++)
		{
			_viewedLibraryCharacters.Add(playerData.viewedLibraryCharacters[num16]);
		}
		if (playerData.shopPurchaseData == null)
		{
			playerData.shopPurchaseData = new List<ShopPurchaseData>();
		}
		for (int num17 = 0; num17 < playerData.shopPurchaseData.Count; num17++)
		{
			if (playerData.shopPurchaseData[num17] != null)
			{
				_shopPurchaseData.Add(playerData.shopPurchaseData[num17]);
			}
		}
		Debug.Log("Loaded File");
		PortAddCharacters(); // PORTDEBUG-TEMP
	}

	// PORTDEBUG-TEMP: env PORT_ADD_CHARACTERS = comma list of character uids; each is owned, put in the squad and (up to 3) in the team.
	private void PortAddCharacters()
	{
		// PORTDEBUG-TEMP: env PORT_ADD_MISSIONS = comma list of mission uids; each is added (as its NPC would) and pinned.
		string ms = System.Environment.GetEnvironmentVariable("PORT_ADD_MISSIONS");
		if (!string.IsNullOrEmpty(ms)) foreach (string m in ms.Split(',')) { AddMission(int.Parse(m)); PinMission(int.Parse(m)); }
		string v = System.Environment.GetEnvironmentVariable("PORT_ADD_CHARACTERS");
		if (string.IsNullOrEmpty(v)) return;
		foreach (string n in v.Split(','))
		{
			CharacterDefinition d = GameManager.instance.characterDatabase.GetCharacter(int.Parse(n));
			Character c = _characters.Find((Character x) => x.characterDefinition.uid == d.uid);
			if (c == null)
			{
				AddCharacter(d, 5);
				c = _characters[_characters.Count - 1];
			}
			AddToParty(c);
			AddToTeam(c);
		}
		Debug.Log("[PortAdd] team=" + string.Join(",", _activeTeam.ConvertAll((Character x) => x.characterDefinition.characterName).ToArray()));
		// PORTDEBUG-TEMP: env PORT_TOWER_GRANT=1 sets every owned character to level 6 and selects its ModChipUnlock reward and adds 2 of each mod chip.
		if (System.Environment.GetEnvironmentVariable("PORT_TOWER_GRANT") == null) return;
		foreach (Character c in _characters)
		{
			if (c.level < 6) typeof(Character).GetField("_level", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(c, 6);
			LevelUpReward unlock = null;
			foreach (LevelData ld in c.levelTable.levelData) { unlock = unlock ?? ld.rewards.Find((LevelUpReward r) => r.type == LevelUpRewardType.ModChipUnlock); }
			if (unlock != null) c.SelectReward(unlock); // saved in selectedRewards, so the chip slot survives a reload
		}
		foreach (ModChipDefinition m in GameManager.instance.itemDatabase.modChips) AddItem(m, 2);
		Debug.Log("[PortAdd] tower grant: chars=" + _characters.Count + " chips=" + GameManager.instance.itemDatabase.modChips.Count);
	}

	public void ResetPlayerData()
	{
		_nextPlayerCharacterUID = 0;
		_name = "Robin";
		_characters.Clear();
		_activeParty.Clear();
		_activeTeam.Clear();
		_charactersAcquired.Clear();
		_defeatedNPCs.Clear();
		_triggers.Clear();
		_inventory.Clear();
		_activeMissions.Clear();
		_activeMail.Clear();
		_activeNewsFlashes.Clear();
		_completedMissions.Clear();
		_completedTournaments.Clear();
		_completedNewsFlashes.Clear();
		_unlockedTunnels.Clear();
		_viewedLibraryCharacters.Clear();
		_shopPurchaseData.Clear();
		_currentDay = 0;
		_currentTime = 0;
		_currency = GameManager.instance.gameSettings.startingCurrency;
		List<CharacterDefinition> list = GameManager.instance.gameSettings.startingCharacters.ConvertAll((int input) => GameManager.instance.characterDatabase.GetCharacter(input));
		for (int i = 0; i < list.Count; i++)
		{
			AddCharacter(list[i]);
			if (!_charactersAcquired.Contains(list[i].uid))
			{
				_charactersAcquired.Add(list[i].uid);
			}
			if (_activeParty.Count < 6)
			{
				_activeParty.Add(_characters[_characters.Count - 1]);
			}
		}
		Save();
		SaveUtility.DeleteAll();
		string value = PlayerPrefs.GetString("M2H_lastLanguage");
		PlayerPrefs.DeleteAll();
		PlayerPrefs.SetString("M2H_lastLanguage", value);
		PlayerPrefs.Save();
		Debug.Log("Player's data has been reset");
	}

	protected void OnCharacterAdded(Character character)
	{
		if (character.level > 4)
		{
			instance.SetTrigger("runTutorialEnhancementUnlocked");
		}
		if (CharacterAdded__BackingField != null)
		{
			CharacterAdded__BackingField(character);
		}
	}

	protected void OnCharacterRemoved(Character character)
	{
		if (CharacterRemoved__BackingField != null)
		{
			CharacterRemoved__BackingField(character);
		}
	}

	protected void OnCharacterCollectionChanged()
	{
		if (CharacterCollectionChanged__BackingField != null)
		{
			CharacterCollectionChanged__BackingField();
		}
	}

	protected void OnPartyChanged()
	{
		if (PartyChanged__BackingField != null)
		{
			PartyChanged__BackingField();
		}
	}

	protected void OnTeamChanged()
	{
		if (TeamChanged__BackingField != null)
		{
			TeamChanged__BackingField();
		}
	}

	protected void OnCharacterAcquired(int characterUID)
	{
		if (CharacterAcquired__BackingField != null)
		{
			CharacterAcquired__BackingField(characterUID);
		}
	}

	protected void OnCurrencyUpdated()
	{
		if (CurrencyUpdated__BackingField != null)
		{
			CurrencyUpdated__BackingField(_currency);
		}
	}

	protected void OnMissionAdded(int missionUID)
	{
		if (MissionAdded__BackingField != null)
		{
			MissionAdded__BackingField(missionUID, false);
		}
	}

	protected void OnDialogueMissionAdded(int missionUID)
	{
		if (MissionAdded__BackingField != null)
		{
			MissionAdded__BackingField(missionUID, true);
		}
	}

	protected void OnMissionUpdated(int missionUID)
	{
		if (MissionUpdated__BackingField != null)
		{
			MissionUpdated__BackingField(missionUID);
		}
	}

	protected void OnMissionCompleted(int missionUID)
	{
		if (MissionCompleted__BackingField != null)
		{
			MissionCompleted__BackingField(missionUID);
		}
	}

	protected void OnMissionCollected(int missionUID)
	{
		if (MissionCollected__BackingField != null)
		{
			MissionCollected__BackingField(missionUID);
		}
	}

	protected void OnMissionViewed(int missionUID)
	{
		if (MissionViewed__BackingField != null)
		{
			MissionViewed__BackingField(missionUID);
		}
	}

	protected void OnMissionPinned(int missionUID)
	{
		if (MissionPinned__BackingField != null)
		{
			MissionPinned__BackingField(missionUID);
		}
	}

	protected void OnMailAdded(int mailUID)
	{
		if (MailAdded__BackingField != null)
		{
			MailAdded__BackingField(mailUID);
		}
	}

	protected void OnMailViewed(int mailUID)
	{
		if (MailViewed__BackingField != null)
		{
			MailViewed__BackingField(mailUID);
		}
	}

	protected void OnInventoryChanged()
	{
		if (InventoryChanged__BackingField != null)
		{
			InventoryChanged__BackingField();
		}
	}

	protected void OnGameKeyTotalChange()
	{
		if (GameKeyTotalChange__BackingField != null)
		{
			GameKeyTotalChange__BackingField();
		}
	}

	protected void OnTriggerSet(string trigger)
	{
		if (TriggerSet__BackingField != null)
		{
			TriggerSet__BackingField(trigger);
		}
	}

	protected void OnTriggerUnset(string trigger)
	{
		if (TriggerUnset__BackingField != null)
		{
			TriggerUnset__BackingField(trigger);
		}
	}
}
