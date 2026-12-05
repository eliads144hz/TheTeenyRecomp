using System.Collections;
using UnityEngine;

// Translated from decompiled-clean/DistrictBanner*.c. Shows the district name when the player enters a district.
public class DistrictBanner : MonoBehaviour
{
	public Animator animator;

	public GameObject downtownObj;

	public GameObject shadyObj;

	public GameObject beachObj;

	public GameObject uptownObj;

	public GameObject jailObj;

	private void OnEnable()
	{
		animator.gameObject.SetActive(false);
	}

	private void Start()
	{
		CityController.instance.OnDistrictChanged += OnDistrictChanged;
	}

	private void OnDestroy()
	{
		if (CityController.instance != null)
		{
			CityController.instance.OnDistrictChanged -= OnDistrictChanged;
		}
	}

	private void OnDistrictChanged(CityDistrictType district)
	{
		bool titleActive = TitleScreenController.instance != null && TitleScreenController.instance.titleScreenActive;
		if (district == CityDistrictType.None || titleActive || !gameObject.activeInHierarchy)
		{
			animator.gameObject.SetActive(false);
			return;
		}
		animator.gameObject.SetActive(true);
		if (district >= CityDistrictType.Downtown && district <= CityDistrictType.Prison)
		{
			downtownObj.SetActive(district == CityDistrictType.Downtown);
			shadyObj.SetActive(district == CityDistrictType.Shady);
			beachObj.SetActive(district == CityDistrictType.Beach);
			uptownObj.SetActive(district == CityDistrictType.Uptown);
			jailObj.SetActive(district == CityDistrictType.Prison);
		}
		StartCoroutine(WaitForAnimationFinish());
	}

	private IEnumerator WaitForAnimationFinish()
	{
		yield return new WaitForEndOfFrame();
		while (animator.NormalizedTime() < 0.99f)
		{
			yield return null;
		}
		animator.gameObject.SetActive(false);
	}
}
