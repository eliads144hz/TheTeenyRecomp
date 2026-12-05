using System;
using System.Collections;
using UnityEngine;

// Translated from decompiled-clean/TransitionScene._Start_c__Iterator0.c.
public class TransitionScene : MonoBehaviour
{
	[Serializable]
	public class TransitionSceneData
	{
		public string prevScene;

		public string nextScene;

		public tk2dSpriteCollectionData[] spriteCollectionToUnload;
	}

	public static bool isDone;

	public TransitionSceneData[] transitionData;

	private IEnumerator Start()
	{
		for (int i = 0; i < transitionData.Length; i++)
		{
			TransitionSceneData data = transitionData[i];
			if (LoadingScreenCover.prevScene == data.prevScene && LoadingScreenCover.nextScene == data.nextScene)
			{
				Debug.Log(string.Format("Unloading tk2d sprite collection data for transition {0} -> {1}", data.prevScene, data.nextScene));
				foreach (tk2dSpriteCollectionData collection in data.spriteCollectionToUnload)
				{
					collection.UnloadTextures();
					collection.ResetPlatformData();
				}
				break;
			}
		}
		yield return null;
		yield return Resources.UnloadUnusedAssets();
		isDone = true;
	}
}
