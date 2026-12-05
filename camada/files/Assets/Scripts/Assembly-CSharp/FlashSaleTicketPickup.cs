using System.Collections;
using System.Diagnostics;
using TMPro;
using UnityEngine;

// Port-only: method bodies translated from decompiled-clean (export left them empty).
public class FlashSaleTicketPickup : CityPickup
{
	public Landmark landmark;

	public Animator animator;

	protected override void Start()
	{
	}

	protected override void OnEnable()
	{
		if (landmark.icon != null)
		{
			landmark.icon.transform.parent.gameObject.SetActive(true);
		}
		_collected = false;
	}

	private new void OnDisable()
	{
		if (Application.isPlaying && landmark.icon != null && landmark.icon.transform.parent.gameObject.activeInHierarchy)
		{
			landmark.icon.transform.parent.gameObject.SetActive(false);
		}
	}

	protected override void PlayerCollected()
	{
		CityController.instance.walletGUI.AddToWalletTickets(1, true);
		if (GameManager.instance.flashSaleSettings.allowExtraTimeOnTicketPickup)
		{
			GameObject bonus = ObjectPool.GetObjectFromResource("Prefabs/FlashSale/BonusTime", base.transform.position, true);
			bonus.GetComponentInChildren<TextMeshPro>().text = "+" + GameManager.instance.flashSaleSettings.timeAddedOnTicketPickup + " sec";
			FlashSaleController.instance.AddTime();
		}
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_flashsale_ticketpickup", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		if (landmark.icon != null)
		{
			if (CityController.instance != null)
			{
				CityController.instance.landmarkIcons.Remove(landmark.icon);
			}
			Object.Destroy(landmark.icon.transform.parent.gameObject);
		}
		StartCoroutine(PlayOutroAnimation());
	}

	[DebuggerHidden]
	private IEnumerator PlayOutroAnimation()
	{
		animator.Play("FlashSale_Ticket_Select", 0, 0f);
		yield return new WaitForEndOfFrame();
		while (animator.NormalizedTime() < 0.99f)
		{
			yield return null;
		}
		Camera uiCamera = GUICamera.instance.GetComponent<Camera>();
		Camera mainCamera = CityController.instance.pinchZoomer.thisCamera;
		base.transform.position += (mainCamera.transform.position - base.transform.position).normalized * 1.5f;
		Vector3 offset = new Vector3(0f, -60f);
		Vector3 walletScreenPoint = uiCamera.WorldToScreenPoint(CityController.instance.walletGUI.transform.position + offset);
		Vector3 targetPosition = GetWorldPositionOnPlane(walletScreenPoint, 1.5f, mainCamera);
		float distToTravel = Time.deltaTime * 7f;
		Vector3 translation = (targetPosition - base.transform.position).normalized * distToTravel;
		while (Vector3.Distance(base.transform.position, targetPosition) > distToTravel)
		{
			base.transform.position += translation;
			walletScreenPoint = uiCamera.WorldToScreenPoint(CityController.instance.walletGUI.transform.position + offset);
			targetPosition = GetWorldPositionOnPlane(walletScreenPoint, 1.5f, mainCamera);
			translation = (targetPosition - base.transform.position).normalized * distToTravel;
			yield return null;
		}
		base.transform.position = targetPosition;
		ObjectPool.PoolObject(base.gameObject);
	}

	public Vector3 GetWorldPositionOnPlane(Vector3 screenPosition, float y, Camera camera)
	{
		Ray ray = camera.ScreenPointToRay(screenPosition);
		Plane plane = new Plane(Vector3.up, new Vector3(0f, y, 0f));
		float distance;
		plane.Raycast(ray, out distance);
		return ray.GetPoint(distance);
	}
}
