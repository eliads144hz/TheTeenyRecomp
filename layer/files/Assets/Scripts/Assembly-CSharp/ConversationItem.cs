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
			return _type;
		}
	}

	public ConversationItem(ConversationItemType type)
	{
		message = string.Empty;
		key = string.Empty;
		_type = type;
		if (type == ConversationItemType.ChoiceList)
		{
			choices = new List<Choice>();
			choices.Add(new Choice());
			choices.Add(new Choice());
			choices.Add(new Choice());
		}
	}
}
