using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class NPCDefinition : ScriptableObject
{
	public CharacterName characterType;

	public string preBattleSprite;

	public string prefabPath;

	public string conversationBodySprite;

	public string conversationBubbleSprite;

	public bool prefabFacingLeft;

	public bool prefabPreventFlip;

	public Vector3 colliderCenter;

	public Vector3 colliderSize;

	public int conversationBodySpriteId;

	public List<ConversationFace> conversationFaces = new List<ConversationFace>();

	public List<NPCSpawnPointSetup> spawnSetups = new List<NPCSpawnPointSetup>();

	public int conversationFacePreviewIndex;

	public Color dialogueFaceColor;

	public Color dialogueOutlineColor;

	public bool useDefaultPreBattleSounds;

	public BattleCharacterSounds.BattleCharacterSoundData preBattleSoundData;

	public int countdownCharacterUID;

	[SerializeField]
	[HideInInspector]
	private int _uid;

	[SerializeField]
	private string _guid;

	[SerializeField]
	private string _name;

	[SerializeField]
	private string _nameKey;

	[SerializeField]
	private int _preBattleSpriteId;

	[SerializeField]
	private int _nextSpawnSetupId;

	[SerializeField]
	private tk2dSpriteCollectionData _dialogueSpriteCollection;

	[SerializeField]
	private tk2dSpriteCollectionData _battleIconSpriteCollection;

	[SerializeField]
	private List<string> _cityIdleSFX;

	public int uid
	{
		get
		{
			return _uid;
		}
	}

	public string guid
	{
		get
		{
			return _guid;
		}
	}

	public new string name
	{
		get
		{
			return _name;
		}
	}

	public string nameKey
	{
		get
		{
			return _nameKey;
		}
	}

	public int preBattleSpriteId
	{
		get
		{
			return _preBattleSpriteId;
		}
	}

	public int nextSpawnSetupId
	{
		get
		{
			return ++_nextSpawnSetupId;
		}
	}

	public tk2dSpriteCollectionData dialogueSpriteCollection
	{
		get
		{
			return _dialogueSpriteCollection;
		}
	}

	public tk2dSpriteCollectionData battleIconSpriteCollection
	{
		get
		{
			return _battleIconSpriteCollection;
		}
	}

	public List<string> cityIdleSFX
	{
		get
		{
			return _cityIdleSFX;
		}
	}
}
