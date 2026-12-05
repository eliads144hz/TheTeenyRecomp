using UnityEngine;

public class CityModel : MonoBehaviour
{
	public static CityModel instance;

	public GameObject tutorialShopBuilding;

	public GameObject tutorialShopBuilding2;

	public GameObject tutorialTournamentBuilding;

	public GameObject tournamentShady;

	public GameObject tournamentUptown;

	private void Awake()
	{
		if (instance != null)
		{
			Object.DestroyImmediate(base.gameObject);
			return;
		}
		instance = this;
		Object.DontDestroyOnLoad(base.gameObject);
	}
}
