using UnityEngine;

// Translated from decompiled/GameManager.c: lazily loaded ScriptableObject databases.
public class GameManager
{
	private CharacterDatabase _characterDatabase;

	private CommunicatorDatabase _communicatorDatabase;

	private ShopDatabase _shopDatabase;

	private AbilityDatabase _abilityDatabase;

	private ItemDatabase _itemDatabase;

	private NPCDatabase _npcDatabase;

	private BattleArenaDatabase _battleArenaDatabase;

	private GameSettings _gameSettings;

	private FlashSaleSettings _flashSaleSettings;

	private AchievementsDatabase _achievementsDatabase;

	private JusticePointsLevel _justiceLevels;

	private ChallengeModeDatabase _challengeModeDatabase;

	private TeamStatBonusDatabase _teamStatBonusDatabase;

	private static GameManager _instance;

	private static T Load<T>(ref T field, string path) where T : Object
	{
		if (field == null)
		{
			field = Resources.Load<T>(path);
		}
		return field;
	}

	public CharacterDatabase characterDatabase { get { return Load(ref _characterDatabase, "Data/Characters/AllCharacters"); } }

	public CommunicatorDatabase communicatorDatabase { get { return Load(ref _communicatorDatabase, "Data/Communicator/CommunicatorDatabase"); } }

	public ShopDatabase shopDatabase { get { return Load(ref _shopDatabase, "Data/ShopDatabase"); } }

	public AbilityDatabase abilityDatabase { get { return Load(ref _abilityDatabase, "Data/Abilities/AllAbilities"); } }

	public ItemDatabase itemDatabase { get { return Load(ref _itemDatabase, "Data/Items/ItemDatabase"); } }

	public NPCDatabase npcDatabase { get { return Load(ref _npcDatabase, "Data/NPC/NPCDatabase"); } }

	public BattleArenaDatabase battleArenaDatabase { get { return Load(ref _battleArenaDatabase, "Data/BattleArenaDatabase"); } }

	public GameSettings gameSettings { get { return Load(ref _gameSettings, "Data/GameSettings"); } }

	public FlashSaleSettings flashSaleSettings { get { return Load(ref _flashSaleSettings, "Data/FlashSaleSettings"); } }

	public AchievementsDatabase achievementsDatabase { get { return Load(ref _achievementsDatabase, "Data/AchievementsDatabase"); } }

	public JusticePointsLevel justiceLevels { get { return Load(ref _justiceLevels, "Data/Challenges/JusticePointsLevels"); } }

	public ChallengeModeDatabase challengeModeDatabase { get { return Load(ref _challengeModeDatabase, "Data/Challenges/ChallengeModeDatabase"); } }

	public TeamStatBonusDatabase teamStatBonusDatabase { get { return Load(ref _teamStatBonusDatabase, "Data/TeamStatBonusDatabase"); } }

	public static GameManager instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new GameManager();
			}
			return _instance;
		}
	}

	public void Init()
	{
		Load(ref _characterDatabase, "Data/Characters/AllCharacters");
		Load(ref _abilityDatabase, "Data/Abilities/AllAbilities");
		Load(ref _itemDatabase, "Data/Items/ItemDatabase");
		Load(ref _battleArenaDatabase, "Data/BattleArenaDatabase");
		Load(ref _gameSettings, "Data/GameSettings");
		Load(ref _communicatorDatabase, "Data/Communicator/CommunicatorDatabase");
		Load(ref _shopDatabase, "Data/ShopDatabase");
		Load(ref _npcDatabase, "Data/NPC/NPCDatabase");
		// The original Init uses "Data/Achievements" here, unlike the getter's "Data/AchievementsDatabase".
		Load(ref _achievementsDatabase, "Data/Achievements");
	}
}
