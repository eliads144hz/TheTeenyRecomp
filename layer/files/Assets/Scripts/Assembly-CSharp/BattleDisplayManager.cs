using UnityEngine;

public class BattleDisplayManager : MonoBehaviour
{
	private BattleController _battleController;

	private static BattleDisplayManager _instance;

	public BattleController battleController
	{
		get
		{
			if (_battleController == null)
			{
				_battleController = BattleController.instance;
			}
			return _battleController;
		}
	}

	public static BattleDisplayManager instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new GameObject("BattleDisplayManager").AddComponent<BattleDisplayManager>();
			}
			return _instance;
		}
	}

	public void ShowHealResult(HealResult healResult, BattleCharacter character)
	{
		if (GameManager.instance.gameSettings.showBattleMessages && healResult.display)
		{
			DamageText displayText = GetDisplayText();
			displayText.transform.position = BattleController.instance.guiCamera.ScreenToWorldPoint(GetCameraForCharacter(character).WorldToScreenPoint(character.top.position)) + new Vector3(0f, -60f, 100f);
			displayText.Init(healResult);
			displayText.gameObject.SetActive(true);
		}
	}

	public void ShowDamageResult(DamageResult damageResult, BattleCharacter character)
	{
		if (GameManager.instance.gameSettings.showBattleMessages)
		{
			DamageText displayText = GetDisplayText();
			Vector3 vector = BattleController.instance.guiCamera.ScreenToWorldPoint(GetCameraForCharacter(character).WorldToScreenPoint(character.top.position)) + new Vector3(0f, -60f, 100f);
			displayText.transform.position = vector + new Vector3(Random.Range(-10, 10), Random.Range(-30, 20), 0f);
			displayText.Init(damageResult);
			displayText.gameObject.SetActive(true);
		}
	}

	public void ShowBuffResult(BuffResult buffResult, BattleCharacter character)
	{
		if (GameManager.instance.gameSettings.showBattleMessages && buffResult.display)
		{
			ShowMessage(string.Format("{0}{1} {2}", (buffResult.amount < 1) ? string.Empty : "+", buffResult.amount, Language.Get(buffResult.statTypeKey, "MENUS,GUI")), character, false);
		}
	}

	public void ShowMessage(string message, BattleCharacter character, bool autoSize = false)
	{
		if (GameManager.instance.gameSettings.showBattleMessages)
		{
			DamageText displayText = GetDisplayText();
			displayText.damageText.enableAutoSizing = autoSize;
			displayText.transform.position = BattleController.instance.guiCamera.ScreenToWorldPoint(GetCameraForCharacter(character).WorldToScreenPoint(character.top.position)) + new Vector3(0f, -10f, 100f);
			displayText.Init(message);
			displayText.gameObject.SetActive(true);
		}
	}

	public Vector3 GetPositionInGUICamera(BattleCharacter character, bool useCenter = false)
	{
		Camera guiCamera = BattleController.instance.guiCamera;
		Camera cameraForCharacter = GetCameraForCharacter(character);
		Transform transform = ((!useCenter || !(character.center != null)) ? character.top : character.center);
		return guiCamera.ScreenToWorldPoint(cameraForCharacter.WorldToScreenPoint(transform.position)) + new Vector3(0f, -30f, 100f);
	}

	public Vector3 GetPositionInGUICamera(BattleCharacter character, Transform transObj)
	{
		Camera guiCamera = BattleController.instance.guiCamera;
		Camera cameraForCharacter = GetCameraForCharacter(character);
		return guiCamera.ScreenToWorldPoint(cameraForCharacter.WorldToScreenPoint(transObj.position));
	}

	private DamageText GetDisplayText()
	{
		DamageText objectFromResource = ObjectPool.GetObjectFromResource<DamageText>("Prefabs/GUI/Battle/DamageText_ClassBonus", Vector3.zero, false);
		objectFromResource.damageText.enableAutoSizing = false;
		objectFromResource.damageText.fontSize = 45f;
		return objectFromResource;
	}

	private Camera GetCameraForCharacter(BattleCharacter character)
	{
		if (battleController.splitCameras.isSplit)
		{
			if (battleController.playerBattleCamera.isFullscreen)
			{
				return battleController.playerBattleCamera.camera;
			}
			if (battleController.enemyBattleCamera.isFullscreen)
			{
				return battleController.enemyBattleCamera.camera;
			}
			if (battleController.playerParty.Contains(character.character))
			{
				return battleController.playerBattleCamera.camera;
			}
			return battleController.enemyBattleCamera.camera;
		}
		return battleController.splitCameras.activeMainCamera;
	}

	private void OnDestroy()
	{
		_instance = null;
		_battleController = null;
	}
}
