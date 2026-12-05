using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Mission : ScriptableObject
{
	[SerializeField]
	[HideInInspector]
	private int _uid;

	[SerializeField]
	private string _title;

	[SerializeField]
	private string _titleKey;

	[SerializeField]
	private MissionType _type;

	[SerializeField]
	private string _targetClass;

	[SerializeField]
	private string _targetMsg;

	[SerializeField]
	private MissionSideType _sideType;

	[SerializeField]
	private string _description;

	[SerializeField]
	private string _descriptionKey;

	[SerializeField]
	private bool _descriptionOverrides;

	[SerializeField]
	private bool _skipMissionBanner;

	[SerializeField]
	private string _shortTypeName;

	[SerializeField]
	private string _shortTypeNameKey;

	[SerializeField]
	private string _iconSpriteName;

	[SerializeField]
	private tk2dSpriteCollectionData _iconSpriteCollection;

	[SerializeField]
	private int _iconSpriteID;

	[SerializeField]
	private Vector3 _iconScale;

	[SerializeField]
	private int _amountNeeded;

	[SerializeField]
	private int _coinReward;

	[SerializeField]
	private int _characterReward;

	[SerializeField]
	private int _characterRewardLvl;

	[SerializeField]
	private int _modChipReward;

	[SerializeField]
	private int _activatesMission;

	[SerializeField]
	private ScriptableObject _completionConvo;

	[SerializeField]
	private string _completionAnimation;

	[SerializeField]
	private bool _foldout;

	[SerializeField]
	private List<CharacterRewardData> _characterRewards = new List<CharacterRewardData>();

	[SerializeField]
	private List<int> _collectUIDS = new List<int>();

	[SerializeField]
	private CharacterName _npcOwner;

	[SerializeField]
	private TournamentDefinition _tournamentDef;

	[SerializeField]
	private string _missionLocation;

	[SerializeField]
	private CharacterName _missionLocationNPC;

	[SerializeField]
	private int _missionLocationShop;

	[SerializeField]
	private TournamentDefinition _missionTournamentLocation;

	[SerializeField]
	private bool _hideLocationButton;

	[SerializeField]
	private bool _autoCollect;

	[SerializeField]
	private bool _playCompletionConvoEnteringCity;

	[SerializeField]
	private CharacterClass _buyCharacterClass;

	public int uid
	{
		get
		{
			return _uid;
		}
	}

	public string title
	{
		get
		{
			return _title;
		}
	}

	public string titleKey
	{
		get
		{
			return _titleKey;
		}
	}

	public MissionType type
	{
		get
		{
			return _type;
		}
	}

	public string targetClass
	{
		get
		{
			return _targetClass;
		}
	}

	public string targetMsg
	{
		get
		{
			return _targetMsg;
		}
	}

	public MissionSideType sideType
	{
		get
		{
			return _sideType;
		}
	}

	public string description
	{
		get
		{
			return _description;
		}
	}

	public string descriptionKey
	{
		get
		{
			return _descriptionKey;
		}
	}

	public bool descriptionOverrides
	{
		get
		{
			return _descriptionOverrides;
		}
	}

	public bool skipMissionBanner
	{
		get
		{
			return _skipMissionBanner;
		}
	}

	public string shortTypeName
	{
		get
		{
			return _shortTypeName;
		}
	}

	public string shortTypeNameKey
	{
		get
		{
			return _shortTypeNameKey;
		}
	}

	public string iconSpriteName
	{
		get
		{
			return _iconSpriteName;
		}
	}

	public tk2dSpriteCollectionData iconSpriteCollection
	{
		get
		{
			return _iconSpriteCollection;
		}
	}

	public int iconSpriteID
	{
		get
		{
			return _iconSpriteID;
		}
	}

	public Vector3 iconScale
	{
		get
		{
			return _iconScale;
		}
	}

	public int amountNeeded
	{
		get
		{
			return _amountNeeded;
		}
	}

	public int coinReward
	{
		get
		{
			return _coinReward;
		}
	}

	public int characterReward
	{
		get
		{
			return _characterReward;
		}
	}

	public int characterRewardLvl
	{
		get
		{
			return _characterRewardLvl;
		}
	}

	public int modChipReward
	{
		get
		{
			return _modChipReward;
		}
	}

	public int activatesMission
	{
		get
		{
			return _activatesMission;
		}
	}

	public ScriptableObject completionConvo
	{
		get
		{
			return _completionConvo;
		}
	}

	public string completionAnimation
	{
		get
		{
			return _completionAnimation;
		}
	}

	public bool foldout
	{
		get
		{
			return _foldout;
		}
	}

	public List<CharacterRewardData> characterRewards
	{
		get
		{
			return _characterRewards;
		}
		set
		{
			_characterRewards = value;
		}
	}

	public List<int> collectUIDS
	{
		get
		{
			return _collectUIDS;
		}
		set
		{
			_collectUIDS = value;
		}
	}

	public CharacterName npcOwner
	{
		get
		{
			return _npcOwner;
		}
		set
		{
			_npcOwner = value;
		}
	}

	public TournamentDefinition tournamentDef
	{
		get
		{
			return _tournamentDef;
		}
	}

	public string missionLocation
	{
		get
		{
			return _missionLocation;
		}
	}

	public CharacterName missionLocationNPC
	{
		get
		{
			return _missionLocationNPC;
		}
		set
		{
			_missionLocationNPC = value;
		}
	}

	public int missionLocationShop
	{
		get
		{
			return _missionLocationShop;
		}
		set
		{
			_missionLocationShop = value;
		}
	}

	public TournamentDefinition missionTournamentLocation
	{
		get
		{
			return _missionTournamentLocation;
		}
	}

	public bool hideLocationButton
	{
		get
		{
			return _hideLocationButton;
		}
	}

	public bool autoCollect
	{
		get
		{
			return _autoCollect;
		}
	}

	public bool playCompletionConvoEnteringCity
	{
		get
		{
			return _playCompletionConvoEnteringCity;
		}
	}

	public CharacterClass buyCharacterClass
	{
		get
		{
			return _buyCharacterClass;
		}
	}
}
