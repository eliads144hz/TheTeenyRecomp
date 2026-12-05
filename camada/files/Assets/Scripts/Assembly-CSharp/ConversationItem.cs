using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ConversationItem
{
	public string id;

	public bool isEnd;

	public bool isPrismCreature;

	public bool useAlienLanguage;

	public CharacterName character;

	public AvatarPosition position;

	public string bodySpriteName;

	public string faceSpriteName;

	public string poseSpriteName;

	public string message;

	public string key;

	public AudioClip clip;

	public string otherFaceSpriteName;

	public List<Choice> choices = new List<Choice>();

	[SerializeField]
	private ConversationItemType _type;

	public ConversationItemType type
	{
		get
		{
			return ConversationItemType.Dialogue;
		}
	}

	public ConversationItem(ConversationItemType type)
	{
	}
}
