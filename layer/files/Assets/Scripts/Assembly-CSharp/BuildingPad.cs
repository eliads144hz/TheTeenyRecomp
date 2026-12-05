using System;
using UnityEngine;

public class BuildingPad : MonoBehaviour
{
	public GameObject buildingObj;

	public tk2dUIItem uiItem;

	public GameObject openModel;

	public GameObject closedModel;

	private IInteractiveBuilding building;

	private void Awake()
	{
		if (buildingObj != null)
		{
			building = buildingObj.GetComponentInChildren<IInteractiveBuilding>();
		}
		if (building == null)
		{
			Debug.LogError("BuildingPad.buildingObj is not referencing an object that implements the IInteractiveBuilding interface");
			return;
		}
		building.OpenStatusUpdated += HandleOpenStatusUpdated;
		uiItem.OnClick += HandlePadClicked;
	}

	private void OnDestroy()
	{
		if (building != null)
		{
			building.OpenStatusUpdated -= HandleOpenStatusUpdated;
		}
		uiItem.OnClick -= HandlePadClicked;
	}

	private void HandlePadClicked()
	{
		if (CityController.instance.cityCharacter.AllowInput && building != null)
		{
			building.interactionFunction();
		}
	}

	private void HandleOpenStatusUpdated(bool isOpen)
	{
		openModel.SetActive(isOpen);
		closedModel.SetActive(!isOpen);
	}
}
