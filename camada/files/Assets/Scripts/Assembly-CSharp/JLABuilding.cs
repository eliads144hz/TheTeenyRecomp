using System.Collections;
using System.Diagnostics;
using UnityEngine;

public class JLABuilding : MonoBehaviour
{
	private CityEvent cityEvent;

	public CityShopSign shopSign;

	public Animator animator;

	public Animator lightsAnimator;

	public GameObject[] disabledObjects;

	private AnimatorDisabler _animatorDisabler;

	private AnimatorDisabler _lightsAnimatorDisabler;

	private AnimatorDisabler animatorDisabler
	{
		get
		{
			if (_animatorDisabler == null)
			{
				_animatorDisabler = animator.gameObject.GetComponent<AnimatorDisabler>();
			}
			return _animatorDisabler;
		}
	}

	private AnimatorDisabler lightsAnimatorDisabler
	{
		get
		{
			if (_lightsAnimatorDisabler == null)
			{
				_lightsAnimatorDisabler = lightsAnimator.gameObject.GetComponent<AnimatorDisabler>();
			}
			return _lightsAnimatorDisabler;
		}
	}

	[DebuggerHidden]
	private IEnumerator Start()
	{
		cityEvent = GetComponent<CityEvent>();
		cityEvent.EventEnabled += HandleCityEventEnabled;
		cityEvent.animator = animator;
		yield return new WaitForEndOfFrame();
		if (!portJlaStarted && System.Environment.GetEnvironmentVariable("PORT_JLA") != null) { portJlaStarted = true; StartCoroutine(PortEnterJla()); } // PORTDEBUG-TEMP
	}

	// PORTDEBUG-TEMP (J1): env PORT_JLA=1 marks mission 13 (the JLA unlock, CityEvent.activeOnCompletedMissionUID) completed in
	// the test save and taps the building through CityEvent's own click path (walk there, load "Challenge"), once per run.
	private static bool portJlaStarted; // PORTDEBUG-TEMP
	private IEnumerator PortEnterJla() // PORTDEBUG-TEMP
	{
		if (Player.instance.GetMissionCompletedData(13) == null)
		{
			MissionCompletedData done = new MissionCompletedData();
			done.uid = 13;
			done.dayCompleted = Player.instance.currentDay;
			Player.instance.completedMissions.Add(done);
		}
		cityEvent.ForceCheckShouldEnable();
		string level = System.Environment.GetEnvironmentVariable("PORT_JLA_LEVEL"); // PORTDEBUG-TEMP
		if (level != null) { SaveUtility.SetInt("PLAYER_JUSTICE_LEVEL", int.Parse(level), true); SaveUtility.SetInt("GAME_PLAYED_CHALLENGE_INTRO", 1, true); } // PORTDEBUG-TEMP
		if (System.Environment.GetEnvironmentVariable("PORT_JLA_WIN") != null) // PORTDEBUG-TEMP: fake a won easy challenge
		{
			SaveUtility.SetInt("GAME_PLAYED_CHALLENGE_INTRO", 1, true);
			ChallengeModeManager.modeDefinition = GameManager.instance.challengeModeDatabase.items[0];
			ChallengeModeManager.currentModeValues = ChallengeModeManager.modeDefinition.easyModeValues;
			ChallengeModeManager.challengeModeHard = false;
			ChallengeModeManager.challengeWon = true;
			string points = System.Environment.GetEnvironmentVariable("PORT_JLA_POINTS");
			if (points != null) SaveUtility.SetInt("PLAYER_JUSTICE_POINTS", int.Parse(points), true);
		}
		yield return new WaitForSeconds(4f);
		UnityEngine.Debug.Log("[PortJLA] tap building");
		cityEvent.interactionFunction();
	}

	private void OnDestroy()
	{
		cityEvent.EventEnabled -= HandleCityEventEnabled;
	}

	private void HandleCityEventEnabled(bool isEnabled, CityEventData cityEventData)
	{
		if (cityEventData == null || !isEnabled)
		{
			DisableBuilding();
		}
		else
		{
			EnableBuilding();
		}
	}

	private void EnableBuilding()
	{
		shopSign.gameObject.SetActive(false);
		PlayBuildingAnimation();
		for (int i = 0; i < disabledObjects.Length; i++)
		{
			disabledObjects[i].SetActive(true);
		}
		cityEvent.CheckBuildingPad();
	}

	private void DisableBuilding()
	{
		shopSign.gameObject.SetActive(true);
		shopSign.ShowComingSoonSign();
		StopBuildingAnimation();
		for (int i = 0; i < disabledObjects.Length; i++)
		{
			disabledObjects[i].SetActive(false);
		}
		cityEvent.CheckBuildingPad();
	}

	private void PlayBuildingAnimation()
	{
		if (animator != null)
		{
			if (animatorDisabler != null)
			{
				animatorDisabler.enabled = true;
			}
			animator.Play("ShopBuilding_AnimLoop", 0, 0f);
		}
		if (lightsAnimator != null)
		{
			if (lightsAnimatorDisabler != null)
			{
				lightsAnimatorDisabler.enabled = true;
			}
			lightsAnimator.Play(Animator.StringToHash("JLA_building_loop"), 0, 0f);
		}
	}

	private void StopBuildingAnimation()
	{
		if (animator != null)
		{
			animator.Play("ShopBuilding_AnimLoop", 0, 0f);
			animator.enabled = false;
			if (animatorDisabler != null)
			{
				animatorDisabler.enabled = false;
			}
			animator.transform.localScale = Vector3.one;
		}
		if (lightsAnimator != null)
		{
			lightsAnimator.enabled = false;
			if (lightsAnimatorDisabler != null)
			{
				lightsAnimatorDisabler.enabled = false;
			}
		}
	}
}
