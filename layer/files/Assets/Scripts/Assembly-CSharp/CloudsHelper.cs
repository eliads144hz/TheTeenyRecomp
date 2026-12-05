using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using DG.Tweening;
using UnityEngine;

public class CloudsHelper : MonoBehaviour
{
	public CityDistrictType district;

	public GameObject cloudGroup;

	public GameObject tournamentBuilding;

	public int missionUID = -1;

	private bool unlockedDistrict;

	public Transform districtCenter;

	public List<CloudsAnimationAdapter> cloudsAnimationAdapaters;

	public string cloudOutroName;

	public bool animatingCloudOutro;

	private void Awake()
	{
		if (Player.instance.GetMissionCompletedData(missionUID) == null)
		{
			if (!unlockedDistrict)
			{
				cloudGroup.SetActive(true);
				cloudsAnimationAdapaters = new List<CloudsAnimationAdapter>();
				tk2dAnimationAdapter[] adapters = cloudGroup.transform.GetComponentsInChildren<tk2dAnimationAdapter>(true);
				for (int i = 0; i < adapters.Length; i++)
				{
					cloudsAnimationAdapaters.Add(new CloudsAnimationAdapter(adapters[i], null));
				}
			}
		}
		else
		{
			unlockedDistrict = true;
		}
	}

	[DebuggerHidden]
	private IEnumerator Start()
	{
		yield return new WaitForEndOfFrame();
		CameraPinchZoomer pinchZoomer = CityController.instance.pinchZoomer;
		pinchZoomer.ZoomedIn += HandleZoomedIn;
		pinchZoomer.ZoomedOut += HandleZoomedOut;
		cloudGroup.SetActive(false);
		CommunicatorManager.instance.AnimationEvent += UnlockedDistrict;
	}

	private void OnDestroy()
	{
		if (CityController.instance != null && CityController.instance.pinchZoomer != null)
		{
			CameraPinchZoomer pinchZoomer = CityController.instance.pinchZoomer;
			pinchZoomer.ZoomedIn -= HandleZoomedIn;
			pinchZoomer.ZoomedOut -= HandleZoomedOut;
		}
		if (CommunicatorManager._instance != null)
		{
			CommunicatorManager.instance.AnimationEvent -= UnlockedDistrict;
		}
	}

	private void UnlockedDistrict(string eventName)
	{
		if (district == CityDistrictType.Shady && eventName.Equals("UnlockShadyDistrict"))
		{
			StartCoroutine("StartCloudAnimationOutro");
		}
		if (district == CityDistrictType.Beach && eventName.Equals("UnlockBeachDistrict"))
		{
			StartCoroutine("StartCloudAnimationOutro");
		}
		if (district == CityDistrictType.Uptown && eventName.Equals("UnlockUptownDistrict"))
		{
			StartCoroutine("StartCloudAnimationOutro");
		}
	}

	[DebuggerHidden]
	private IEnumerator StartCloudAnimationOutro()
	{
		animatingCloudOutro = true;
		CityController.instance.cityCharacter.AllowInput = false;
		CityController.instance.PreventManualWayPoint(true);
		yield return new WaitForSeconds(0.5f);
		while (DialogueTree.instance != null && DialogueTree.instance.gameObject.activeInHierarchy)
		{
			yield return new WaitForEndOfFrame();
		}
		Communicator communicator = CityController.instance.communicator;
		while (communicator.MissionScrollerActive())
		{
			yield return new WaitForEndOfFrame();
		}
		if (CityController.instance.pinchZoomer.isZoomedOut)
		{
			CityController.instance.magnifyingGlassObj.GetComponent<tk2dUIItem>().SimulateClick();
		}
		while (CityController.instance.pinchZoomer.isZoomedOut)
		{
			yield return new WaitForEndOfFrame();
		}
		yield return new WaitForEndOfFrame();
		GameUI.instance.ShowCinemaBars(0.8f);
		yield return new WaitForSeconds(0.8f);
		CityController.instance.communicator.pauseTime = true;
		CityController.instance.magnifyingGlassObj.GetComponent<tk2dUIItem>().SimulateClick();
		CityController.instance.magnifyingGlassObj.GetComponent<BoxCollider2D>().enabled = false;
		CityController.instance.pinchZoomer.allowPinchZoom = false;
		CityController.instance.pinchZoomer.allowPan = false;
		CityController.instance.pinchZoomer.allowDoubleClickZoomIn = false;
		GameUI.instance.HideAll();
		GameUI.instance.HideAllLandmarksBut(null);
		GameUI.instance.communicator.SetActive(false);
		yield return new WaitForSeconds(0.6f);
		cloudGroup.SetActive(true);
		CityController.instance.cameraHolder.transform.DOMove(districtCenter.position, 2f, false);
		for (int i = 0; i < cloudsAnimationAdapaters.Count; i++)
		{
			CloudsAnimationAdapter cloud = cloudsAnimationAdapaters[i];
			cloud.animationAdapter.enabled = false;
			if (cloud.animationAdapter.sprite != null)
			{
				if (cloud.tweener != null)
				{
					cloud.tweener.Kill();
				}
				cloud.tweener = DOTween.ToAlpha(() => cloud.animationAdapter.sprite.color, delegate(Color x)
				{
					cloud.animationAdapter.sprite.color = x;
				}, 1f, 0.1f);
			}
		}
		yield return new WaitForSeconds(2f);
		for (int j = 0; j < cloudsAnimationAdapaters.Count; j++)
		{
			cloudsAnimationAdapaters[j].animationAdapter.enabled = true;
		}
		Animator[] animators = cloudGroup.transform.GetComponentsInChildren<Animator>(true);
		for (int k = 0; k < animators.Length; k++)
		{
			animators[k].Play(cloudOutroName);
		}
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_cloudclear", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		yield return new WaitForSeconds(1f);
		if (district == CityDistrictType.Shady)
		{
			tournamentBuilding = CityModel.instance.tournamentShady;
		}
		if (district == CityDistrictType.Uptown)
		{
			tournamentBuilding = CityModel.instance.tournamentUptown;
		}
		if (tournamentBuilding != null && tournamentBuilding.GetComponent<Landmark>() != null && tournamentBuilding.GetComponent<Landmark>().icon != null)
		{
			tournamentBuilding.GetComponent<Landmark>().icon.tailSprite.color = new Color(1f, 1f, 1f, 1f);
			tournamentBuilding.GetComponent<Landmark>().icon.sprite.color = new Color(1f, 1f, 1f, 1f);
			tournamentBuilding.GetComponent<Landmark>().icon.sprite.gameObject.SetActive(true);
			tournamentBuilding.GetComponent<Landmark>().icon.gameObject.SetActive(true);
			tournamentBuilding.GetComponent<Landmark>().icon.transform.localScale = new Vector3(0f, 0f, 1f);
			tournamentBuilding.GetComponent<Landmark>().icon.transform.parent.gameObject.SetActive(true);
		}
		yield return new WaitForSeconds(1.5f);
		CityController.instance.cameraHolder.transform.DOMove(CityController.instance.cityCharacter.transform.position, 1f, false);
		yield return new WaitForSeconds(0.8f);
		cloudGroup.SetActive(false);
		animatingCloudOutro = false;
		CityController.instance.pinchZoomer.allowPinchZoom = true;
		CityController.instance.pinchZoomer.allowPan = true;
		CityController.instance.pinchZoomer.allowDoubleClickZoomIn = true;
		CityController.instance.communicator.pauseTime = false;
		CityController.instance.magnifyingGlassObj.GetComponent<BoxCollider2D>().enabled = true;
		CityController.instance.magnifyingGlassObj.GetComponent<tk2dUIItem>().SimulateClick();
		yield return new WaitForSeconds(0.6f);
		if (district != CityDistrictType.Uptown && district != CityDistrictType.Beach)
		{
			GameUI.instance.HideCinemaBars(0.6f);
		}
		if (district == CityDistrictType.Beach)
		{
			yield return new WaitForSeconds(0.1f);
			yield return CityController.instance.PlayDialogue("CONVO_HOOD_AFTER2NDTOURNY1");
		}
		if (district == CityDistrictType.Uptown)
		{
			yield return CityController.instance.PlayDialogue("CONVO_HOOD_AFTER3RDTOURNY");
		}
		CityController.instance.cityCharacter.AllowInput = true;
		CityController.instance.PreventManualWayPoint(false);
		GameUI.instance.ShowAllLandmarks();
		GameUI.instance.ShowAll();
		GameUI.instance.communicator.SetActive(true);
	}

	private void HandleZoomedIn()
	{
		for (int i = 0; i < cloudsAnimationAdapaters.Count; i++)
		{
			CloudsAnimationAdapter cloud = cloudsAnimationAdapaters[i];
			cloud.animationAdapter.enabled = false;
			if (!(cloud.animationAdapter.sprite != null))
			{
				continue;
			}
			if (cloud.tweener != null)
			{
				cloud.tweener.Kill();
			}
			if (i == 0)
			{
				cloud.tweener = DOTween.ToAlpha(() => cloud.animationAdapter.sprite.color, delegate(Color x)
				{
					cloud.animationAdapter.sprite.color = x;
				}, 0f, 0.3f).OnComplete(delegate
				{
					cloudGroup.SetActive(false);
				});
			}
			else
			{
				cloud.tweener = DOTween.ToAlpha(() => cloud.animationAdapter.sprite.color, delegate(Color x)
				{
					cloud.animationAdapter.sprite.color = x;
				}, 0f, 0.3f);
			}
		}
	}

	private void HandleZoomedOut()
	{
		if (animatingCloudOutro)
		{
			return;
		}
		if (!unlockedDistrict)
		{
			cloudGroup.SetActive(true);
		}
		for (int i = 0; i < cloudsAnimationAdapaters.Count; i++)
		{
			CloudsAnimationAdapter cloud = cloudsAnimationAdapaters[i];
			cloud.animationAdapter.enabled = false;
			if (cloud.animationAdapter.sprite != null)
			{
				if (cloud.tweener != null)
				{
					cloud.tweener.Kill();
				}
				cloud.tweener = DOTween.ToAlpha(() => cloud.animationAdapter.sprite.color, delegate(Color x)
				{
					cloud.animationAdapter.sprite.color = x;
				}, 1f, 0.3f);
			}
		}
	}
}
