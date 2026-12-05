using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class GameSettings : ScriptableObject
{
	[SerializeField]
	private PlayerTestData _playerTestData;

	[SerializeField]
	private bool _useTestDataInBuild;

	[SerializeField]
	private string _citySceneName;

	[SerializeField]
	private bool _easyBattles;

	[SerializeField]
	private float _goTapBonus;

	[SerializeField]
	private int _currencyPerBattle;

	[SerializeField]
	private float _classBonusDamage;

	[SerializeField]
	private float _luckyBonusDamage;

	[SerializeField]
	private bool _actionMeterSizeEnabled;

	[SerializeField]
	private bool _resetActionMeterOnSwitch;

	[SerializeField]
	private int _actionMeterMultiplierTiers;

	[SerializeField]
	private bool _healthCapEnabled;

	[SerializeField]
	private float _defaultCoinDropChance;

	[SerializeField]
	private float _defaultTofuDropChance;

	[SerializeField]
	[HideInInspector]
	private TofuSettings _tofuSettings;

	[SerializeField]
	[HideInInspector]
	private BonusDropSettings _bonusDropSettings;

	[SerializeField]
	private float _stunDurationReduction;

	[SerializeField]
	private float _minStunDurationFactor;

	[SerializeField]
	private bool _showBattleMessages;

	[SerializeField]
	private List<ClassPhrase> _cutePhrases;

	[SerializeField]
	private List<string> _cuteSounds;

	[SerializeField]
	private List<ClassPhrase> _darkArtsPhrases;

	[SerializeField]
	private List<string> _darkArtsSounds;

	[SerializeField]
	private List<ClassPhrase> _superPhrases;

	[SerializeField]
	private List<string> _superSounds;

	[SerializeField]
	private List<ClassPhrase> _techPhrases;

	[SerializeField]
	private List<string> _techSounds;

	[SerializeField]
	private List<ClassPhrase> _martialArtsPhrases;

	[SerializeField]
	private List<string> _martialArtsSounds;

	[SerializeField]
	private List<ClassPhrase> _beastPhrases;

	[SerializeField]
	private List<string> _beastSounds;

	[SerializeField]
	private int _startingCurrency;

	[SerializeField]
	private List<int> _startingCharacters;

	[SerializeField]
	[HideInInspector]
	private List<CountdownSoundSet> _countdownSoundSets;

	[SerializeField]
	private BattleCharacterSounds.BattleCharacterSoundData _defaultPreBattleSoundData;

	[SerializeField]
	private int _hotelCost;

	[SerializeField]
	[HideInInspector]
	private string _healthStatDescription;

	[SerializeField]
	[HideInInspector]
	private string _healthStatDescriptionKey;

	[SerializeField]
	[HideInInspector]
	private string _attackStatDescription;

	[SerializeField]
	[HideInInspector]
	private string _attackStatDescriptionKey;

	[SerializeField]
	[HideInInspector]
	private string _dodgeStatDescription;

	[SerializeField]
	[HideInInspector]
	private string _dodgeStatDescriptionKey;

	[SerializeField]
	[HideInInspector]
	private string _luckStatDescription;

	[SerializeField]
	[HideInInspector]
	private string _luckStatDescriptionKey;

	[SerializeField]
	private string[] _tapToMoveSFX;

	[SerializeField]
	private string[] _swipeSFX;

	[SerializeField]
	private bool _useSwipeFXOnlyOnSwipe;

	public PlayerTestData playerTestData
	{
		get
		{
			return _playerTestData;
		}
	}

	public bool useTestDataInBuild
	{
		get
		{
			return _useTestDataInBuild;
		}
	}

	public string citySceneName
	{
		get
		{
			return _citySceneName;
		}
	}

	public bool easyBattles
	{
		get
		{
			return _easyBattles;
		}
	}

	public float goTapBonus
	{
		get
		{
			return _goTapBonus;
		}
	}

	public int currencyPerBattle
	{
		get
		{
			return _currencyPerBattle;
		}
	}

	public float classBonusDamage
	{
		get
		{
			return _classBonusDamage;
		}
	}

	public float luckyBonusDamage
	{
		get
		{
			return _luckyBonusDamage;
		}
	}

	public bool actionMeterSizeEnabled
	{
		get
		{
			return _actionMeterSizeEnabled;
		}
	}

	public bool resetActionMeterOnSwitch
	{
		get
		{
			return _resetActionMeterOnSwitch;
		}
	}

	public int actionMeterMultiplierTiers
	{
		get
		{
			return _actionMeterMultiplierTiers;
		}
	}

	public bool healthCapEnabled
	{
		get
		{
			return _healthCapEnabled;
		}
	}

	public float defaultCoinDropChance
	{
		get
		{
			return _defaultCoinDropChance;
		}
	}

	public float defaultTofuDropChance
	{
		get
		{
			return _defaultTofuDropChance;
		}
	}

	public TofuSettings tofuSettings
	{
		get
		{
			return _tofuSettings;
		}
	}

	public BonusDropSettings bonusDropSettings
	{
		get
		{
			return _bonusDropSettings;
		}
	}

	public float stunDurationReduction
	{
		get
		{
			return _stunDurationReduction;
		}
	}

	public float minStunDurationFactor
	{
		get
		{
			return _minStunDurationFactor;
		}
	}

	public bool showBattleMessages
	{
		get
		{
			return _showBattleMessages;
		}
	}

	public List<ClassPhrase> cutePhrases
	{
		get
		{
			return _cutePhrases;
		}
	}

	public List<string> cuteSounds
	{
		get
		{
			return _cuteSounds;
		}
	}

	public List<ClassPhrase> darkArtsPhrases
	{
		get
		{
			return _darkArtsPhrases;
		}
	}

	public List<string> darkArtsSounds
	{
		get
		{
			return _darkArtsSounds;
		}
	}

	public List<ClassPhrase> superPhrases
	{
		get
		{
			return _superPhrases;
		}
	}

	public List<string> superSounds
	{
		get
		{
			return _superSounds;
		}
	}

	public List<ClassPhrase> techPhrases
	{
		get
		{
			return _techPhrases;
		}
	}

	public List<string> techSounds
	{
		get
		{
			return _techSounds;
		}
	}

	public List<ClassPhrase> martialArtsPhrases
	{
		get
		{
			return _martialArtsPhrases;
		}
	}

	public List<string> martialArtsSounds
	{
		get
		{
			return _martialArtsSounds;
		}
	}

	public List<ClassPhrase> beastPhrases
	{
		get
		{
			return _beastPhrases;
		}
	}

	public List<string> beastSounds
	{
		get
		{
			return _beastSounds;
		}
	}

	public int startingCurrency
	{
		get
		{
			return _startingCurrency;
		}
	}

	public List<int> startingCharacters
	{
		get
		{
			return _startingCharacters;
		}
	}

	public List<CountdownSoundSet> countdownSoundSets
	{
		get
		{
			return _countdownSoundSets;
		}
	}

	public BattleCharacterSounds.BattleCharacterSoundData defaultPreBattleSoundData
	{
		get
		{
			return _defaultPreBattleSoundData;
		}
	}

	public int hotelCost
	{
		get
		{
			return _hotelCost;
		}
	}

	public string healthStatDescription
	{
		get
		{
			return _healthStatDescription;
		}
		set
		{
			_healthStatDescription = value;
		}
	}

	public string healthStatDescriptionKey
	{
		get
		{
			return _healthStatDescriptionKey;
		}
		set
		{
			_healthStatDescriptionKey = value;
		}
	}

	public string attackStatDescription
	{
		get
		{
			return _attackStatDescription;
		}
		set
		{
			_attackStatDescription = value;
		}
	}

	public string attackStatDescriptionKey
	{
		get
		{
			return _attackStatDescriptionKey;
		}
		set
		{
			_attackStatDescriptionKey = value;
		}
	}

	public string dodgeStatDescription
	{
		get
		{
			return _dodgeStatDescription;
		}
		set
		{
			_dodgeStatDescription = value;
		}
	}

	public string dodgeStatDescriptionKey
	{
		get
		{
			return _dodgeStatDescriptionKey;
		}
		set
		{
			_dodgeStatDescriptionKey = value;
		}
	}

	public string luckStatDescription
	{
		get
		{
			return _luckStatDescription;
		}
		set
		{
			_luckStatDescription = value;
		}
	}

	public string luckStatDescriptionKey
	{
		get
		{
			return _luckStatDescriptionKey;
		}
		set
		{
			_luckStatDescriptionKey = value;
		}
	}

	public string[] tapToMoveSFX
	{
		get
		{
			return _tapToMoveSFX;
		}
		set
		{
			_tapToMoveSFX = value;
		}
	}

	public string[] swipeSFX
	{
		get
		{
			return _swipeSFX;
		}
		set
		{
			_swipeSFX = value;
		}
	}

	public bool useSwipeFXOnlyOnSwipe
	{
		get
		{
			return _useSwipeFXOnlyOnSwipe;
		}
		set
		{
			_useSwipeFXOnlyOnSwipe = value;
		}
	}

	private void OnEnable()
	{
	}

	public string GetRandomClassPhrase(CharacterClass characterClass)
	{
		List<ClassPhrase> list;
		switch (characterClass)
		{
		case CharacterClass.Cute:
			list = _cutePhrases;
			break;
		case CharacterClass.DarkArts:
			list = _darkArtsPhrases;
			break;
		case CharacterClass.Super:
			list = _superPhrases;
			break;
		case CharacterClass.Tech:
			list = _techPhrases;
			break;
		case CharacterClass.MartialArts:
			list = _martialArtsPhrases;
			break;
		case CharacterClass.Beast:
			list = _beastPhrases;
			break;
		default:
			return string.Empty;
		}
		return Language.Get(list[UnityEngine.Random.Range(0, list.Count)].key, "MENUS,GUI");
	}

	public string GetRandomClassSound(CharacterClass characterClass)
	{
		List<string> list;
		switch (characterClass)
		{
		case CharacterClass.Cute:
			list = _cuteSounds;
			break;
		case CharacterClass.DarkArts:
			list = _darkArtsSounds;
			break;
		case CharacterClass.Super:
			list = _superSounds;
			break;
		case CharacterClass.Tech:
			list = _techSounds;
			break;
		case CharacterClass.MartialArts:
			list = _martialArtsSounds;
			break;
		case CharacterClass.Beast:
			list = _beastSounds;
			break;
		default:
			return string.Empty;
		}
		string value = list[UnityEngine.Random.Range(0, list.Count)];
		return string.IsNullOrEmpty(value) ? string.Empty : value;
	}

	public CountdownSoundSet GetSoundSetForCharacter(int characterUID)
	{
		return _countdownSoundSets.Find((CountdownSoundSet obj) => obj.characterUID == characterUID);
	}

	public CountdownSoundSet GetRandomCountdownSoundSet()
	{
		if (_countdownSoundSets.Count < 1)
		{
			return null;
		}
		return _countdownSoundSets[UnityEngine.Random.Range(0, _countdownSoundSets.Count)];
	}
}
