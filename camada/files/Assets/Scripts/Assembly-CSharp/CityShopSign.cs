using System.Collections;
using System.Diagnostics;
using TMPro;
using UnityEngine;

public class CityShopSign : MonoBehaviour
{
	public TextMeshPro closedComingSoonText;

	public TextMeshPro closedUntilText;

	public MeshRenderer sunMesh;

	public MeshRenderer moonMesh;

	public bool standAloneSign;

	public TimeOfDay standAloneTimeOfDay;

	public GameObject signObject;

	private bool standAloneIsSetup;

	private string comingSoonTextKey = string.Empty;

	private bool hasSetup;

	private void OnEnable()
	{
		if (standAloneSign)
		{
			CheckStandAloneShouldOpen();
		}
		if (!hasSetup)
		{
			hasSetup = true;
			if (TitleScreenController.instance != null)
			{
				TitleScreenController.instance.LanguageChanged += HandleLanguageUpdated;
			}
		}
	}

	[DebuggerHidden]
	private IEnumerator Start()
	{
		yield return new WaitForEndOfFrame();
		if (!hasSetup)
		{
			hasSetup = true;
			if (TitleScreenController.instance != null)
			{
				TitleScreenController.instance.LanguageChanged += HandleLanguageUpdated;
			}
		}
	}

	private void OnDisable()
	{
		if (standAloneSign && standAloneIsSetup && CityController.instance != null)
		{
			standAloneIsSetup = false;
			CityController.instance.communicator.StartDayTime -= CheckStandAloneShouldOpen;
			CityController.instance.communicator.StartNightTime -= CheckStandAloneShouldOpen;
		}
		if (hasSetup)
		{
			hasSetup = false;
			if (TitleScreenController.instance != null)
			{
				TitleScreenController.instance.LanguageChanged -= HandleLanguageUpdated;
			}
		}
	}

	private void HandleLanguageUpdated()
	{
		if (!string.IsNullOrEmpty(comingSoonTextKey) && closedComingSoonText.gameObject.activeInHierarchy)
		{
			closedComingSoonText.text = Language.Get(comingSoonTextKey, "MENUS,GUI");
		}
	}

	private void CheckStandAloneShouldOpen()
	{
		StartCoroutine("DelayCheckStandAloneShouldOpen");
	}

	[DebuggerHidden]
	private IEnumerator DelayCheckStandAloneShouldOpen()
	{
		yield return new WaitForEndOfFrame();
		if (standAloneSign && !standAloneIsSetup)
		{
			standAloneIsSetup = true;
			CityController.instance.communicator.StartDayTime += CheckStandAloneShouldOpen;
			CityController.instance.communicator.StartNightTime += CheckStandAloneShouldOpen;
		}
		if (standAloneTimeOfDay == TimeOfDay.Day && CityController.instance.communicator.isDayTime)
		{
			signObject.SetActive(false);
		}
		if (standAloneTimeOfDay == TimeOfDay.Night && !CityController.instance.communicator.isDayTime)
		{
			signObject.SetActive(false);
		}
		if (standAloneTimeOfDay == TimeOfDay.Day && !CityController.instance.communicator.isDayTime)
		{
			signObject.SetActive(true);
			ShowClosedUntilDaySign();
		}
		if (standAloneTimeOfDay == TimeOfDay.Night && CityController.instance.communicator.isDayTime)
		{
			signObject.SetActive(true);
			ShowClosedUntilNightSign();
		}
	}

	public void ShowClosedSign()
	{
		closedComingSoonText.gameObject.SetActive(true);
		closedUntilText.gameObject.SetActive(false);
		comingSoonTextKey = "CLOSED";
		closedComingSoonText.text = Language.Get(comingSoonTextKey, "MENUS,GUI");
		sunMesh.enabled = false;
		moonMesh.enabled = false;
	}

	public void ShowComingSoonSign()
	{
		closedComingSoonText.gameObject.SetActive(true);
		closedUntilText.gameObject.SetActive(false);
		comingSoonTextKey = "COMING_SOON";
		closedComingSoonText.text = Language.Get(comingSoonTextKey, "MENUS,GUI");
		sunMesh.enabled = false;
		moonMesh.enabled = false;
	}

	public void ShowClosedUntilDaySign()
	{
		closedComingSoonText.gameObject.SetActive(false);
		closedUntilText.gameObject.SetActive(true);
		sunMesh.enabled = true;
		moonMesh.enabled = false;
	}

	public void ShowClosedUntilNightSign()
	{
		closedComingSoonText.gameObject.SetActive(false);
		closedUntilText.gameObject.SetActive(true);
		sunMesh.enabled = false;
		moonMesh.enabled = true;
	}
}
