using TMPro;
using UnityEngine;

public class TrophyBanner : MonoBehaviour
{
	public tk2dBaseSprite bannerBacking;

	public TextMeshPro title;

	private Material bannerTextMaterial;

	public void SetBanner(TournamentDefinition tournament)
	{
		bannerBacking.SetSprite(tournament.bannerSprite);
		title.text = Language.Get(tournament.tournamentNameKey, "MENUS,GUI");
		if (bannerTextMaterial == null)
		{
			bannerTextMaterial = Resources.Load<Material>(tournament.bannerTextMaterial);
		}
		if (bannerTextMaterial != null)
		{
			title.fontSharedMaterial = bannerTextMaterial;
		}
	}

	public void SetUnlocked(bool unlocked)
	{
		bannerBacking.color = ((!unlocked) ? Color.black : Color.white);
		title.gameObject.SetActive(unlocked);
	}
}
