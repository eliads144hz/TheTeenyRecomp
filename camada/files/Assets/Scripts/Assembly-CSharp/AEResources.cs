using UnityEngine;

public static class AEResources
{
	public static AESpriteTk2d CreateSpriteTk2d()
	{
		GameObject gameObject = Object.Instantiate(Resources.Load("AESpriteTk2d")) as GameObject;
		return gameObject.GetComponent<AESpriteTk2d>();
	}

	public static AEAnimationBuilderSprite CreateAnimationBuilderSprite()
	{
		GameObject gameObject = Object.Instantiate(Resources.Load("AEAnimationBuilderSprite")) as GameObject;
		return gameObject.GetComponent<AEAnimationBuilderSprite>();
	}
}
