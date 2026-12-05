using System;
using UnityEngine;

[Serializable]
public class TrophyGroup
{
	public TournamentDefinition definition;

	public GameObject trophyObj;

	public Renderer[] allRenderers;

	public TrophyBanner banner;

	public int pageIndex;

	public Vector3 holderLocalPosition;

	public TrophyGroup(TournamentDefinition newDefinition, GameObject newTrophyObj, TrophyBanner newBanner, int newPageIndex, Vector3 newHolderLocalPos)
	{
		definition = newDefinition;
		trophyObj = newTrophyObj;
		pageIndex = newPageIndex;
		holderLocalPosition = newHolderLocalPos;
		banner = newBanner;
		allRenderers = newTrophyObj.GetComponentsInChildren<Renderer>(true);
	}
}
