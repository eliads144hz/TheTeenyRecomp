using System;

[Serializable]
public class AchievementData
{
	public string id;

	public string title;

	public string description;

	public string icon;

	public int iconSpriteId;

	public string playID;

	public bool reportProgress;

	public int amountNeeded;

	public bool foldout;

	public AchievementData(string _id, string _title, string _description, string _icon, string _playID)
	{
	}
}
