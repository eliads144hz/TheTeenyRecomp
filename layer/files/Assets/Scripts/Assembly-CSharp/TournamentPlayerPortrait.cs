using UnityEngine;

public class TournamentPlayerPortrait : MonoBehaviour
{
	public Animator animator;

	public tk2dSprite portraitSprite;

	public tk2dSprite defeatedSprite;

	private void Awake()
	{
		string text = (((int)CityCharacter.RobinType != 13) ? "menu_vsscreen_portrait_robin" : "menu_vsscreen_portrait_robin_dog");
		int spriteIdByName = portraitSprite.Collection.GetSpriteIdByName(text, -1);
		if (spriteIdByName == -1)
		{
			Debug.LogError("SetSprite - Sprite not found in collection: " + text);
		}
		else
		{
			portraitSprite.spriteId = spriteIdByName;
		}
	}
}
