using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Conversation : ScriptableObject
{
	public bool tintScreen;

	public bool triggersBattle;

	public bool triggersImmediately;

	public bool assignInitialFaces;

	public CharacterName initialLeftCharacter;

	public CharacterName initialRightCharacter;

	public string initialLeftBodySpriteName;

	public string initialLeftFaceSpriteName;

	public string initialRightBodySpriteName;

	public string initialRightFaceSpriteName;

	public int missionUID;

	public int completesMissionUID;

	public List<ConversationItem> items = new List<ConversationItem>();
}
