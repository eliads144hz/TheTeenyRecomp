using System;

[Serializable]
public class NPCSpawnPointSetup
{
	public int id;

	public string name;

	public bool foldout;

	public bool disablesGameObject;

	public bool activatesManually;

	public bool movesAfterConversation;

	public string invalidAfterSpawnSetup;

	public TimeOfDay timeOfDay;

	public CityNPCData npcData;
}
