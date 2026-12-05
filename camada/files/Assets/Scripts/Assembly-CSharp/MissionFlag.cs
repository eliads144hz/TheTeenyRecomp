using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class MissionFlag : MonoBehaviour
{
	private class MissionQueueItem
	{
		public int missionUID;

		public Character character;
	}

	public GameObject missionFlagGroup;

	public Animator animator;

	public tk2dSprite icon;

	public tk2dSprite portrait;

	public GameObject checkMark;

	public TextMeshPro descriptionText;

	public TextMeshPro shortTypeText;

	public TextMeshPro shortTypeText2;

	public TextMeshPro numberNeeded;

	public TextMeshPro numberCompleted;

	public GameObject collect1;

	public GameObject collect2;

	public GameObject collect3;

	public GameObject collect4;

	public GameObject collect5;

	public GameObject battle;

	private List<MissionQueueItem> missionUIDQueue = new List<MissionQueueItem>();

	private bool inQueue;

	private void OnEnable()
	{
		Player.instance.MissionUpdated += HandleMissionUpdated;
		Player.instance.CharacterAdded += HandleCharacterAdded;
		Player.instance.MissionCompleted += HandleMissionCompleted;
	}

	private void Awake() // Port-only
	{
		// Port-only: in ShopTest the flag sits on layer UI3, which only the 3D shop camera draws (the shop UICamera draws just UI),
		// so a mission purchase showed only the two texts already on UI ("Compra" + "2"). Put the whole flag on the UI layer there.
		// The city scene has no single-collect "Number"/"figs_text" at all and starts the description hidden. Match it; destroy
		// (not hide) the two, because the MissionFlag_Trigger animations turn them back on. missionFlagGroup is Mission_Flag.
		if (gameObject.scene.name == "ShopTest") // not ShopController.instance: Awake order between objects is undefined
		{
			gameObject.SetLayerRecursively(LayerMask.NameToLayer("UI"));
			// Port-only: the shop copy mixes sorting layers (backing on "Text", the CollectSingle titles "Compra" on Default), so on
			// one camera the backing covered the title. The city copy has them all on one layer; match it so z order decides.
			foreach (Renderer r in GetComponentsInChildren<Renderer>(true)) r.sortingLayerID = SortingLayer.NameToID("Text");
			descriptionText.gameObject.SetActive(false);
			foreach (string n in new string[] { "Number", "figs_text" })
			{
				Transform t = missionFlagGroup.transform.Find("MissionFlag_Anim_GRP/Collect 1-3/CollectSingle 1/" + n);
				if (t != null) Destroy(t.gameObject);
			}
		}
	}

	// PORTDEBUG-TEMP: env PORT_FLAG_CHAR=<character uid> runs this flag for that figure (as a purchase would) 4 s after it is
	// enabled with the title gone; PORT_FLAG_CHAR_SHOP=1 only in the shop. Was in CityController (city only).
	private static int portFlagRuns; // PORTDEBUG-TEMP
	private System.Collections.IEnumerator Start() // PORTDEBUG-TEMP
	{
		string v = System.Environment.GetEnvironmentVariable("PORT_FLAG_CHAR");
		if (v == null || portFlagRuns > 0 || (System.Environment.GetEnvironmentVariable("PORT_FLAG_CHAR_SHOP") != null && ShopController.instance == null)) yield break;
		while (TitleScreenController.instance != null && TitleScreenController.instance.titleScreenActive) yield return null;
		yield return new WaitForSeconds(4f);
		portFlagRuns++;
		Character c = new Character(999, GameManager.instance.characterDatabase.GetCharacter(int.Parse(v)));
		UnityEngine.Debug.Log("[PortFlag] " + v + " shop=" + (ShopController.instance != null));
		CheckCharacterAdded(c);
		string fz = System.Environment.GetEnvironmentVariable("PORT_FLAG_FREEZE"); // PORTDEBUG-TEMP: freeze the banner mid-animation for screenshots
		if (fz != null) { yield return new WaitForSeconds(float.Parse(fz, System.Globalization.CultureInfo.InvariantCulture)); animator.speed = 0f; }
	}

	private void OnDisable()
	{
		Player.instance.MissionUpdated -= HandleMissionUpdated;
		Player.instance.CharacterAdded -= HandleCharacterAdded;
		Player.instance.MissionCompleted -= HandleMissionCompleted;
	}

	[DebuggerHidden]
	private IEnumerator MissionFlagQueue()
	{
		inQueue = true;
		yield return new WaitForEndOfFrame();
		while (missionUIDQueue.Count > 0)
		{
			int missionUID = missionUIDQueue[0].missionUID;
			Character character = missionUIDQueue[0].character;
			MissionData missionData = Player.instance.GetMissionData(missionUID);
			Mission mission = GameManager.instance.communicatorDatabase.GetMission(missionUID);
			collect1.SetActive(false);
			collect2.SetActive(false);
			collect3.SetActive(false);
			collect4.SetActive(false);
			collect5.SetActive(false);
			battle.SetActive(false);
			bool didAddCheck = false;
			if (missionData != null)
			{
				if (mission.sideType == MissionSideType.Buy)
				{
					didAddCheck = true;
					CheckBuyMission(missionData, mission, character);
				}
				if (mission.sideType == MissionSideType.Collect && mission.collectUIDS.Contains(character.characterDefinition.uid))
				{
					didAddCheck = true;
					CheckCollectMission(missionData, mission, character);
				}
			}
			yield return new WaitForEndOfFrame();
			if (didAddCheck)
			{
				while (animator.NormalizedTime() < 0.99f && !mission.skipMissionBanner)
				{
					yield return new WaitForEndOfFrame();
				}
			}
			missionUIDQueue.RemoveAt(0);
			missionUIDQueue.TrimExcess();
			inQueue = false;
			yield return new WaitForEndOfFrame();
		}
		inQueue = false;
		yield return new WaitForEndOfFrame();
	}

	private void CheckBuyMission(MissionData missionData, Mission mission, Character character)
	{
		if (character == null)
		{
			return;
		}
		CharacterClass buyCharacterClass = mission.buyCharacterClass;
		if ((buyCharacterClass != CharacterClass.None && buyCharacterClass != character.characterDefinition.characterClass) || missionData.currentAmount > mission.amountNeeded)
		{
			return;
		}
		missionData.currentAmount++;
		missionFlagGroup.SetActive(true);
		portrait.gameObject.SetActive(false);
		if (!mission.descriptionOverrides)
		{
			battle.SetActive(true);
			shortTypeText.text = Language.Get("BUY", "MENUS,GUI");
			if (mission.buyCharacterClass == CharacterClass.None)
			{
				shortTypeText2.text = Language.Get("FIGS", "MENUS,GUI");
				shortTypeText2.gameObject.SetActive(true);
			}
			else
			{
				shortTypeText2.gameObject.SetActive(false);
				portrait.gameObject.SetActive(true);
				if (mission.iconSpriteCollection != null)
				{
					portrait.SetSprite(mission.iconSpriteCollection, mission.iconSpriteName);
				}
				else
				{
					portrait.SetSprite(mission.iconSpriteName);
				}
				portrait.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
			}
		}
		else
		{
			battle.SetActive(false);
			descriptionText.gameObject.SetActive(true);
			descriptionText.text = Language.Get(mission.descriptionKey, "MISSIONS");
		}
		icon.SetSprite("gui_communicator_missions_icon_shop");
		int amountNeeded = mission.amountNeeded;
		int currentAmount = missionData.currentAmount;
		numberNeeded.text = Mathf.Max(0, amountNeeded - currentAmount).ToString();
		numberCompleted.text = currentAmount.ToString() + "/" + amountNeeded.ToString();
		if (currentAmount < amountNeeded)
		{
			if (!mission.skipMissionBanner)
			{
				animator.Play("MissionFlag_Trigger", 0, 0f);
			}
			return;
		}
		if (mission.type == MissionType.Story)
		{
			if (amountNeeded < 2)
			{
				numberCompleted.gameObject.SetActive(false);
			}
			CollectMission(mission);
		}
		if (!mission.skipMissionBanner)
		{
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_gui_missioncompletebanner", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
			animator.Play("MissionFlag_Trigger_Complete", 0, 0f);
		}
	}

	private void CheckCollectMission(MissionData missionData, Mission mission, Character character)
	{
		missionFlagGroup.SetActive(true);
		icon.SetSprite("gui_communicator_missions_icon_shop");
		int count = mission.collectUIDS.Count;
		CharacterDatabase characterDatabase = GameManager.instance.characterDatabase;
		GameObject gameObject;
		switch (count)
		{
		case 2:
			gameObject = collect2;
			break;
		case 3:
			gameObject = collect3;
			break;
		case 4:
			gameObject = collect4;
			break;
		case 5:
			gameObject = collect5;
			break;
		default:
			gameObject = collect1;
			break;
		}
		gameObject.SetActive(true);
		MissionCollect[] componentsInChildren = gameObject.GetComponentsInChildren<MissionCollect>(true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			MissionCollect missionCollect = componentsInChildren[i];
			CharacterDefinition characterDefinition = characterDatabase.GetCharacter(mission.collectUIDS[i]);
			missionCollect.iconSprite.SetSprite(characterDefinition.portraitSprite);
			missionCollect.nameText.text = Language.Get(characterDefinition.characterNameKey, "NPCS,FIGS");
			missionCollect.checkmark.SetActive(false);
			Vector3 localPosition = missionCollect.nameText.transform.localPosition;
			missionCollect.nameText.transform.localPosition = new Vector3(localPosition.x, -22.4f, missionCollect.nameText.transform.localPosition.z);
			missionCollect.nameText.enableWordWrapping = true;
			missionCollect.nameText.fontSizeMin = 4f;
		}
		List<int> list = new List<int>();
		for (int j = 0; j < missionData.collectedUIDs.Count; j++)
		{
			bool flag = false;
			for (int k = 0; k < componentsInChildren.Length; k++)
			{
				if (flag)
				{
					continue;
				}
				int num = mission.collectUIDS[k];
				characterDatabase.GetCharacter(num);
				if (missionData.collectedUIDs[j] == num && !list.Contains(k))
				{
					list.Add(k);
					componentsInChildren[k].checkmark.SetActive(true);
					flag = true;
				}
			}
		}
		missionData.collectedUIDs.Add(character.characterDefinition.uid);
		for (int l = 0; l < componentsInChildren.Length; l++)
		{
			MissionCollect missionCollect2 = componentsInChildren[l];
			int num2 = mission.collectUIDS[l];
			CharacterDefinition character2 = characterDatabase.GetCharacter(num2);
			if (character.characterDefinition.uid != num2 || list.Contains(l))
			{
				continue;
			}
			missionCollect2.checkmark.SetActive(true);
			if (character == null || character.characterDefinition.uid != character2.uid)
			{
				break;
			}
			int count2 = missionData.collectedUIDs.Count;
			numberNeeded.text = Mathf.Max(0, count - count2).ToString();
			numberCompleted.text = count2.ToString() + "/" + count.ToString();
			if (count2 < count)
			{
				if (!mission.skipMissionBanner)
				{
					animator.Play("MissionFlag_Trigger", 0, 0f);
				}
				return;
			}
			if ((mission.type == MissionType.Side) ? mission.autoCollect : (mission.type == MissionType.Story))
			{
				CollectMission(mission);
			}
			if (!mission.skipMissionBanner)
			{
				GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_gui_missioncompletebanner", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
				animator.Play("MissionFlag_Trigger_Complete", 0, 0f);
			}
			return;
		}
		missionFlagGroup.SetActive(false);
	}

	private int CharacterUIDNeededForMission(int missionUID, int characterUID)
	{
		Mission mission = GameManager.instance.communicatorDatabase.GetMission(missionUID);
		if (mission != null)
		{
			if (mission.sideType == MissionSideType.Buy)
			{
				return mission.amountNeeded;
			}
			int num = 0;
			if (mission.sideType == MissionSideType.Collect)
			{
				for (int i = 0; i < mission.collectUIDS.Count; i++)
				{
					if (mission.collectUIDS[i] == characterUID)
					{
						num++;
					}
				}
			}
			return num;
		}
		return 0;
	}

	private int CharacterUIDCollectedForMission(int missionUID, int characterUID)
	{
		Mission mission = GameManager.instance.communicatorDatabase.GetMission(missionUID);
		MissionData missionData = Player.instance.GetMissionData(missionUID);
		int num = 0;
		if (missionData != null && mission != null)
		{
			if (mission.sideType == MissionSideType.Collect)
			{
				for (int i = 0; i < missionData.collectedUIDs.Count; i++)
				{
					if (missionData.collectedUIDs[i] == characterUID)
					{
						num++;
					}
				}
			}
			else if (mission.sideType == MissionSideType.Buy)
			{
				num = missionData.currentAmount;
			}
		}
		return num;
	}

	public void HandleCharacterAdded(Character obj)
	{
		if (!(ShopController.instance == null) && Player.instance.GetMissionData(4) != null)
		{
			CheckCharacterAdded(obj);
		}
	}

	public void CheckCharacterAdded(Character obj)
	{
		MissionData[] array = Player.instance.activeMissions.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			int uid = array[i].uid;
			int uid2 = obj.characterDefinition.uid;
			Mission mission = GameManager.instance.communicatorDatabase.GetMission(uid);
			if (!(mission != null) || (uint)mission.sideType >= 2u || (!mission.collectUIDS.Contains(uid2) && mission.sideType != MissionSideType.Buy))
			{
				continue;
			}
			int num = CharacterUIDNeededForMission(uid, uid2);
			if (CharacterUIDCollectedForMission(uid, uid2) < num && (mission.sideType != MissionSideType.Buy || mission.buyCharacterClass == CharacterClass.None || mission.buyCharacterClass == obj.characterClass))
			{
				MissionQueueItem missionQueueItem = new MissionQueueItem();
				missionQueueItem.missionUID = mission.uid;
				missionQueueItem.character = obj;
				missionUIDQueue.Add(missionQueueItem);
				if (!inQueue)
				{
					StartCoroutine("MissionFlagQueue");
				}
				break;
			}
		}
	}

	private void HandleMissionCompleted(int missionUID)
	{
		Mission mission = GameManager.instance.communicatorDatabase.GetMission(missionUID);
		if (!(mission != null))
		{
			return;
		}
		if (!mission.skipMissionBanner)
		{
			missionFlagGroup.SetActive(true);
		}
		if (mission.sideType == MissionSideType.TellCharacter || mission.sideType == MissionSideType.Investigate)
		{
			collect1.SetActive(false);
			collect2.SetActive(false);
			collect3.SetActive(false);
			collect4.SetActive(false);
			collect5.SetActive(false);
			battle.SetActive(false);
			if (!string.IsNullOrEmpty(mission.iconSpriteName))
			{
				icon.SetSprite(mission.iconSpriteName);
			}
			descriptionText.gameObject.SetActive(true);
			descriptionText.text = Language.Get(mission.descriptionKey, "MISSIONS");
			numberCompleted.gameObject.SetActive(false);
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_gui_missioncompletebanner", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
			animator.Play("MissionFlag_Trigger_Complete", 0, 0f);
		}
		if (mission.sideType == MissionSideType.Battle)
		{
			MissionData missionData = Player.instance.GetMissionData(missionUID);
			collect1.SetActive(false);
			collect2.SetActive(false);
			collect3.SetActive(false);
			collect4.SetActive(false);
			collect5.SetActive(false);
			battle.SetActive(true);
			icon.SetSprite("gui_communicator_missions_icon_battle");
			if (mission.iconSpriteCollection != null)
			{
				portrait.SetSprite(mission.iconSpriteCollection, mission.iconSpriteName);
			}
			else
			{
				portrait.SetSprite(mission.iconSpriteName);
			}
			portrait.transform.localScale = mission.iconScale;
			if (!mission.descriptionOverrides)
			{
				descriptionText.gameObject.SetActive(false);
				battle.SetActive(true);
				shortTypeText.text = Language.Get(mission.shortTypeNameKey, "MENUS,GUI");
				numberNeeded.text = Mathf.Max(0, mission.amountNeeded - missionData.currentAmount).ToString();
				numberCompleted.text = missionData.currentAmount.ToString() + "/" + mission.amountNeeded.ToString();
			}
			else
			{
				battle.SetActive(false);
				descriptionText.gameObject.SetActive(true);
				descriptionText.text = Language.Get(mission.descriptionKey, "MISSIONS");
				numberCompleted.gameObject.SetActive(false);
			}
			if (missionData.currentAmount < mission.amountNeeded)
			{
				animator.Play("MissionFlag_Trigger", 0, 0f);
				return;
			}
			if (mission.type == MissionType.Story)
			{
				CollectMission(mission);
			}
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_gui_missioncompletebanner", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
			animator.Play("MissionFlag_Trigger_Complete", 0, 0f);
		}
	}

	private void HandleMissionUpdated(int missionUID)
	{
		Mission mission = GameManager.instance.communicatorDatabase.GetMission(missionUID);
		if (!(mission != null))
		{
			return;
		}
		MissionData missionData = Player.instance.GetMissionData(missionUID);
		if (missionData == null)
		{
			UnityEngine.Debug.LogError("MissionFlag.cs, MISSION DATA IS NULL");
			return;
		}
		if (!mission.skipMissionBanner)
		{
			missionFlagGroup.SetActive(true);
		}
		if (mission.sideType == MissionSideType.Tournament)
		{
			collect1.SetActive(false);
			collect2.SetActive(false);
			collect3.SetActive(false);
			collect4.SetActive(false);
			collect5.SetActive(false);
			battle.SetActive(false);
			icon.SetSprite("gui_communicator_missions_icon_mainmission");
			if (!mission.descriptionOverrides)
			{
				descriptionText.gameObject.SetActive(false);
				battle.SetActive(true);
				shortTypeText.text = Language.Get(mission.shortTypeNameKey, "MENUS,GUI");
				numberNeeded.text = Mathf.Max(0, mission.amountNeeded - missionData.currentAmount).ToString();
				numberCompleted.text = missionData.currentAmount.ToString() + "/" + mission.amountNeeded.ToString();
			}
			else
			{
				battle.SetActive(false);
				descriptionText.gameObject.SetActive(true);
				descriptionText.text = Language.Get(mission.descriptionKey, "MISSIONS");
				numberCompleted.gameObject.SetActive(false);
			}
			if (missionData.currentAmount < mission.amountNeeded)
			{
				animator.Play("MissionFlag_Trigger", 0, 0f);
				return;
			}
			if (mission.type == MissionType.Story)
			{
				CollectMission(mission);
			}
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_gui_missioncompletebanner", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
			animator.Play("MissionFlag_Trigger_Complete", 0, 0f);
		}
		if (mission.sideType == MissionSideType.Battle)
		{
			collect1.SetActive(false);
			collect2.SetActive(false);
			collect3.SetActive(false);
			collect4.SetActive(false);
			collect5.SetActive(false);
			battle.SetActive(true);
			icon.SetSprite("gui_communicator_missions_icon_battle");
			if (mission.iconSpriteCollection != null)
			{
				portrait.SetSprite(mission.iconSpriteCollection, mission.iconSpriteName);
			}
			else
			{
				portrait.SetSprite(mission.iconSpriteName);
			}
			portrait.transform.localScale = mission.iconScale;
			if (!mission.descriptionOverrides)
			{
				descriptionText.gameObject.SetActive(false);
				battle.SetActive(true);
				shortTypeText.text = Language.Get(mission.shortTypeNameKey, "MENUS,GUI");
				numberNeeded.text = Mathf.Max(0, mission.amountNeeded - missionData.currentAmount).ToString();
				numberCompleted.text = missionData.currentAmount.ToString() + "/" + mission.amountNeeded.ToString();
			}
			else
			{
				battle.SetActive(false);
				descriptionText.gameObject.SetActive(true);
				descriptionText.text = Language.Get(mission.descriptionKey, "MISSIONS");
				numberCompleted.gameObject.SetActive(false);
			}
			if (missionData.currentAmount < mission.amountNeeded)
			{
				animator.Play("MissionFlag_Trigger", 0, 0f);
				return;
			}
			if (mission.type == MissionType.Story)
			{
				CollectMission(mission);
			}
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_gui_missioncompletebanner", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
			animator.Play("MissionFlag_Trigger_Complete", 0, 0f);
		}
		if (mission.sideType == MissionSideType.Find)
		{
			collect1.SetActive(false);
			collect2.SetActive(false);
			collect3.SetActive(false);
			collect4.SetActive(false);
			collect5.SetActive(false);
			battle.SetActive(true);
			if (!string.IsNullOrEmpty(mission.iconSpriteName))
			{
				icon.SetSprite(mission.iconSpriteName);
			}
			if (mission.iconSpriteCollection != null)
			{
				portrait.SetSprite(mission.iconSpriteCollection, mission.iconSpriteName);
			}
			else
			{
				portrait.SetSprite(mission.iconSpriteName);
			}
			portrait.transform.localScale = mission.iconScale;
			if (!mission.descriptionOverrides)
			{
				descriptionText.gameObject.SetActive(false);
				battle.SetActive(true);
				shortTypeText.text = Language.Get(mission.shortTypeNameKey, "MENUS,GUI");
				numberNeeded.text = Mathf.Max(0, mission.amountNeeded - missionData.currentAmount).ToString();
				numberCompleted.text = missionData.currentAmount.ToString() + "/" + mission.amountNeeded.ToString();
			}
			else
			{
				battle.SetActive(false);
				descriptionText.gameObject.SetActive(true);
				numberCompleted.gameObject.SetActive(true);
				numberNeeded.text = Mathf.Max(0, mission.amountNeeded - missionData.currentAmount).ToString();
				string oldText = Mathf.Max(0, missionData.currentAmount - 1).ToString() + "/" + mission.amountNeeded.ToString();
				string newText = missionData.currentAmount.ToString() + "/" + mission.amountNeeded.ToString();
				StartCoroutine(DelayNumberBump(numberCompleted, oldText, newText, 0.8f));
				descriptionText.text = Language.Get(mission.descriptionKey, "MISSIONS").Replace("{0}", numberNeeded.text.ToString());
			}
			if (missionData.currentAmount < mission.amountNeeded)
			{
				if (!mission.skipMissionBanner)
				{
					animator.Play("MissionFlag_Trigger", 0, 0f);
				}
				return;
			}
			if (mission.type == MissionType.Story)
			{
				CollectMission(mission);
			}
			if (!mission.skipMissionBanner)
			{
				GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_gui_missioncompletebanner", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
				animator.Play("MissionFlag_Trigger_Complete", 0, 0f);
			}
		}
		if (mission.sideType == MissionSideType.TellCharacter || mission.sideType == MissionSideType.Investigate)
		{
			collect1.SetActive(false);
			collect2.SetActive(false);
			collect3.SetActive(false);
			collect4.SetActive(false);
			collect5.SetActive(false);
			battle.SetActive(false);
			if (!string.IsNullOrEmpty(mission.iconSpriteName))
			{
				icon.SetSprite(mission.iconSpriteName);
			}
			if (mission.amountNeeded == 0)
			{
				numberCompleted.gameObject.SetActive(false);
			}
			else
			{
				numberCompleted.gameObject.SetActive(true);
				numberNeeded.text = Mathf.Max(0, mission.amountNeeded - missionData.currentAmount).ToString();
				numberCompleted.text = missionData.currentAmount.ToString() + "/" + mission.amountNeeded.ToString();
			}
			descriptionText.gameObject.SetActive(true);
			descriptionText.text = Language.Get(mission.descriptionKey, "MISSIONS").Replace("{0}", numberNeeded.text.ToString());
			if (missionData.currentAmount < mission.amountNeeded)
			{
				if (!mission.skipMissionBanner)
				{
					animator.Play("MissionFlag_Trigger", 0, 0f);
				}
				return;
			}
			if (mission.type == MissionType.Story)
			{
				CollectMission(mission);
			}
			if (!mission.skipMissionBanner)
			{
				GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_gui_missioncompletebanner", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
				animator.Play("MissionFlag_Trigger_Complete", 0, 0f);
			}
		}
		if (mission.sideType != MissionSideType.Deliver)
		{
			return;
		}
		collect1.SetActive(false);
		collect2.SetActive(false);
		collect3.SetActive(false);
		collect4.SetActive(false);
		collect5.SetActive(false);
		battle.SetActive(false);
		if (!string.IsNullOrEmpty(mission.iconSpriteName))
		{
			icon.SetSprite(mission.iconSpriteName);
		}
		if (!mission.descriptionOverrides)
		{
			descriptionText.gameObject.SetActive(false);
			battle.SetActive(true);
			shortTypeText.text = Language.Get(mission.shortTypeNameKey, "MENUS,GUI");
		}
		else
		{
			battle.SetActive(false);
			descriptionText.gameObject.SetActive(true);
			descriptionText.text = Language.Get(mission.descriptionKey, "MISSIONS");
			numberCompleted.gameObject.SetActive(true);
		}
		numberNeeded.text = Mathf.Max(0, mission.amountNeeded - missionData.currentAmount).ToString();
		numberCompleted.text = missionData.currentAmount.ToString() + "/" + mission.amountNeeded.ToString();
		if (missionData.currentAmount < mission.amountNeeded)
		{
			if (!mission.skipMissionBanner)
			{
				animator.Play("MissionFlag_Trigger", 0, 0f);
			}
			return;
		}
		if (mission.type == MissionType.Story)
		{
			CollectMission(mission);
		}
		if (!mission.skipMissionBanner)
		{
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_gui_missioncompletebanner", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
			animator.Play("MissionFlag_Trigger_Complete", 0, 0f);
		}
	}

	private void CollectMission(Mission mission)
	{
		Player.instance.CollectMission(mission.uid, false);
		if (mission.coinReward < 1)
		{
			return;
		}
		if (BattleController.instance != null)
		{
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_battle_tofu_coincollect", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
			BattleController.instance.walletGUI.AddToWallet(mission.coinReward);
		}
		else if (ShopController.instance != null)
		{
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_battle_tofu_coincollect", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
			Player.instance.AddCurrency(mission.coinReward);
		}
	}

	[DebuggerHidden]
	private IEnumerator DelayNumberBump(TextMeshPro textMesh, string oldText, string newText, float delay = 1f)
	{
		textMesh.text = oldText;
		yield return new WaitForSeconds(delay);
		textMesh.transform.DOPunchScale(new Vector3(2f, 2f, 2f), 0.1f, 10, 1f).OnComplete(delegate
		{
			textMesh.text = newText;
		});
	}
}
