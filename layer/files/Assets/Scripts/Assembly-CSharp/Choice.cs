using System;
using UnityEngine;

[Serializable]
public class Choice
{
	public string text;

	public string key;

	public CharacterName benefits;

	public int xpReward;

	public int harmonyReward;

	public string nextId;

	public bool isEnd;

	public string leftFaceSprite;

	public string rightFaceSprite;

	public AudioClip clip;
}
