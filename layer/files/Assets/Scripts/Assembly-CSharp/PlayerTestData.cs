using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class PlayerTestData : ScriptableObject
{
	public new string name;

	public int currency;

	public List<InventoryItemData> inventory;

	public List<CharacterData> characters;

	public List<int> activeParty;

	public List<int> activeTeam;

	public List<int> charactersAcquired;

	public List<string> unlockedTunnels;

	public List<int> viewedLibraryCharacters;

	public List<string> triggers;

	[SerializeField]
	private int _nextPlayerCharacterUID;

	public int nextPlayerCharacterUID
	{
		get
		{
			return _nextPlayerCharacterUID++;
		}
	}

	public CharacterData GetCharacterDataByUid(int uid)
	{
		return characters.Find((CharacterData obj) => obj.uid == uid);
	}
}
