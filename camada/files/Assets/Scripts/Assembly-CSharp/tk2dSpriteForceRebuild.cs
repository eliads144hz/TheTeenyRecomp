using UnityEngine;

public class tk2dSpriteForceRebuild : MonoBehaviour
{
	private void OnEnable()
	{
		if (GetComponent<tk2dBaseSprite>() != null)
		{
			GetComponent<tk2dBaseSprite>().ForceBuild();
		}
	}
}
