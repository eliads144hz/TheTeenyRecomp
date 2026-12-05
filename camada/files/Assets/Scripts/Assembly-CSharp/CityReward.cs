using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class CityReward : MonoBehaviour
{
	public static CityReward instance;

	public tk2dSprite iconSprite;

	public TextMeshPro rewardName;

	public TextMeshPro rewardLvl;

	public Animator animator;

	public GameObject nextBtn;

	public GameObject titanTowerBtn;

	public Transform newFigureRevealScreenParent;

	private GameObject _newFigureRevealScreen;

	public ModChipDescriptionBox modchipReveal;

	public GameObject newFigureRevealNxtBtn;

	public ModChipSelectPortrait modchipPortrait;

	public bool showingRewards;

	public bool isChallengeReward;

	private bool waitForInput;

	private bool waitForNxtBtnInput;

	private Mission mission;

	private List<CityRewardData> rewardsQueue = new List<CityRewardData>();

	private List<ShopFigure> newFiguresToReveal = new List<ShopFigure>();

	private bool playedOutro;

	private bool startedExit;

	public GameObject newFigureRevealScreen
	{
		get
		{
			if (_newFigureRevealScreen == null)
			{
				_newFigureRevealScreen = Object.Instantiate(Resources.Load("Prefabs/Shop/NewFigureRevealScreen") as GameObject);
				_newFigureRevealScreen.transform.parent = newFigureRevealScreenParent;
				_newFigureRevealScreen.transform.localPosition = Vector3.zero;
				_newFigureRevealScreen.transform.localScale = Vector3.one;
				_newFigureRevealScreen.transform.localEulerAngles = Vector3.zero;
			}
			return _newFigureRevealScreen;
		}
	}

	private void Awake()
	{
		instance = this;
	}

	private void OnDestroy()
	{
		instance = null;
	}

	private void OnApplicationPause(bool pauseStatus)
	{
		if (!pauseStatus && newFigureRevealScreen.activeSelf)
		{
			PauseManager.instance.Resume();
		}
	}

	public void ShowRewardForMission(int missionUID)
	{
		mission = GameManager.instance.communicatorDatabase.GetMission(missionUID);
		rewardsQueue.Clear();
		playedOutro = false;
		if (!(mission != null))
		{
			return;
		}
		if (mission.coinReward > 0)
		{
			rewardsQueue.Add(new CityRewardData(mission.coinReward, -1, -1, -1));
		}
		if (mission.characterRewards.Count > 0)
		{
			for (int i = 0; i < mission.characterRewards.Count; i++)
			{
				rewardsQueue.Add(new CityRewardData(0, mission.characterRewards[i].characterUID, Mathf.Max(1, mission.characterRewards[i].characterLvl), -1));
			}
		}
		if (mission.modChipReward > -1)
		{
			rewardsQueue.Add(new CityRewardData(0, -1, 0, mission.modChipReward));
		}
		if (rewardsQueue.Count > 0)
		{
			showingRewards = true;
			StartCoroutine("StartRewardsQueue");
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_achievement", GFAudioManager.SFX_GROUP, string.Empty);
		}
	}

	public void ShowRewardWithRewards(List<CityRewardData> rewards)
	{
		rewardsQueue.Clear();
		playedOutro = false;
		rewardsQueue = rewards;
		if (rewards.Count > 0)
		{
			showingRewards = true;
			StartCoroutine("StartRewardsQueue");
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_achievement", GFAudioManager.SFX_GROUP, string.Empty);
		}
	}

	public void ShowFigureReward(List<CharacterRewardData> characterRewards)
	{
		rewardsQueue.Clear();
		playedOutro = false;
		if (characterRewards.Count > 0)
		{
			for (int i = 0; i < characterRewards.Count; i++)
			{
				int characterUID = characterRewards[i].characterUID;
				int characterLvl = characterRewards[i].characterLvl;
				bool blindBox = characterRewards[i].blindBox;
				bool goldBox = characterRewards[i].goldBox;
				if (blindBox && characterRewards[i].blindBoxShopFigures.Count > 0)
				{
					int index = Random.Range(0, characterRewards[i].blindBoxShopFigures.Count);
					characterUID = characterRewards[i].blindBoxShopFigures[index].characterUID;
					characterLvl = characterRewards[i].blindBoxShopFigures[index].level;
				}
				rewardsQueue.Add(new CityRewardData(0, characterUID, Mathf.Max(1, characterLvl), -1, blindBox, goldBox));
			}
		}
		if (rewardsQueue.Count > 0)
		{
			showingRewards = true;
			StartCoroutine("StartRewardsQueue");
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_achievement", GFAudioManager.SFX_GROUP, string.Empty);
		}
	}

	public void ShowModChipReward(int modchipUID)
	{
		playedOutro = false;
		rewardsQueue.Clear();
		rewardsQueue.Add(new CityRewardData(0, -1, 0, modchipUID));
		if (rewardsQueue.Count > 0)
		{
			showingRewards = true;
			StartCoroutine("StartRewardsQueue");
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_achievement", GFAudioManager.SFX_GROUP, string.Empty);
		}
	}

	[DebuggerHidden]
	private IEnumerator StartRewardsQueue()
	{
		yield return new WaitForEndOfFrame();
		if (!isChallengeReward)
		{
			GUICamera.instance.gameObject.SetActive(false);
			CityController.instance.communicator.gameObject.SetActive(false);
			GameUI.instance.HideMySquad();
		}
		animator.gameObject.SetActive(true);
		if (modchipReveal != null)
		{
			modchipReveal.gameObject.SetActive(false);
		}
		bool wasShowingModchip = false;
		bool hasMrChibiBefore = Player.instance.HasAcquiredCharacter(81);
		if (rewardsQueue.Count > 0)
		{
			CityRewardData rewardData = rewardsQueue[0];
			if (rewardData.coinAmount > 0)
			{
				UnityEngine.Debug.Log("Coin reward");
				modchipPortrait.gameObject.SetActive(false);
				iconSprite.gameObject.SetActive(true);
				iconSprite.SetSprite("gui_coin");
				rewardName.text = Language.Get("LOOSECHANGE", "MENUS,GUI");
				rewardLvl.text = rewardData.coinAmount.ToString();
				Player.instance.AddCurrency(rewardData.coinAmount);
				animator.Play("CityReward_Figure1_Intro", 0, 0f);
			}
			else if (rewardData.characterUID > -1)
			{
				UnityEngine.Debug.Log("Character reward");
				CharacterDefinition character = GameManager.instance.characterDatabase.GetCharacter(rewardData.characterUID);
				modchipPortrait.gameObject.SetActive(false);
				iconSprite.gameObject.SetActive(true);
				iconSprite.SetSprite(character.portraitSprite);
				rewardName.text = Language.Get(character.characterNameKey, "NPCS,FIGS");
				rewardLvl.text = Language.Get("LVL", "MENUS,GUI") + " " + rewardData.characterLvl.ToString();
				bool isNewFigure = !Player.instance.HasAcquiredCharacter(rewardData.characterUID);
				Player.instance.AddCharacter(CharacterRoller.RollCharacterData(character, -1, character.uid, rewardData.characterLvl));
				Player.instance.AddToParty(Player.instance.characters.GetLastItem());
				if (isNewFigure || rewardData.blindBox)
				{
					ShopFigure figureData = new ShopFigure();
					figureData.level = rewardData.characterLvl;
					figureData.characterUID = rewardData.characterUID;
					newFiguresToReveal.Add(figureData);
					animator.gameObject.SetActive(false);
					nextBtn.SetActive(false);
					titanTowerBtn.SetActive(false);
					newFigureRevealNxtBtn.SetActive(false);
					yield return StartCoroutine(RevealNextFigure(rewardData.blindBox, rewardData.goldBox));
					newFigureRevealNxtBtn.SetActive(true);
					waitForNxtBtnInput = true;
					while (waitForNxtBtnInput)
					{
						yield return null;
					}
					animator.gameObject.SetActive(true);
					animator.Play("CityReward_Figure1_Intro", 0, 0f);
					nextBtn.SetActive(true);
				}
				else
				{
					animator.Play("CityReward_Figure1_Intro", 0, 0f);
				}
			}
			else if (rewardData.chipUID > -1)
			{
				UnityEngine.Debug.Log("Chip reward");
				animator.gameObject.SetActive(false);
				ItemDefinition modchipDef = GameManager.instance.itemDatabase.GetItem(rewardData.chipUID);
				if (modchipDef != null)
				{
					wasShowingModchip = true;
					modchipReveal.gameObject.SetActive(true);
					modchipReveal.Init((ModChipDefinition)modchipDef);
					modchipReveal.animator.Play("ModChip_Reveal_Intro", 0, 0f);
					GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_modchip_reveal", GFAudioManager.SFX_GROUP, string.Empty);
					yield return new WaitForSeconds(1f);
					yield return new WaitForTap();
					modchipReveal.animator.Play("ModChip_Reveal_Outro", 0, 0f);
					yield return new WaitForEndOfFrame();
					float normalizedTime;
					do
					{
						normalizedTime = modchipReveal.animator.NormalizedTime();
						yield return new WaitForEndOfFrame();
					}
					while (normalizedTime < 0.9f);
					Player.instance.AddItem(modchipDef);
				}
				else
				{
					UnityEngine.Debug.Log("null chip def");
				}
			}
			if (rewardsQueue.Count > 0)
			{
				rewardsQueue.RemoveAt(0);
				rewardsQueue.TrimExcess();
			}
			UnityEngine.Debug.Log(string.Concat("rewardsQueue.Count ", rewardsQueue.Count, " wasShowingModchip: ", wasShowingModchip));
			if (rewardsQueue.Count < 1)
			{
				ShowTitanTowerBtn();
			}
			else
			{
				HideTitanTowerBtn();
			}
			if (wasShowingModchip)
			{
				wasShowingModchip = false;
				OnClickPlay();
			}
		}
		yield return new WaitForEndOfFrame();
		if (!hasMrChibiBefore && Player.instance.HasAcquiredCharacter(81))
		{
			GameLinkPopupDialog.Show(Language.Get("GAMELINK_POPUP_TITLE_SECRETFIG", "MENUS,GUI"), Language.Get("GAMELINK_POPUP_MESSAGE_UNLOCKEDBONUS", "MENUS,GUI"), Language.Get("OK", "MENUS,GUI"));
		}
	}

	private void HideTitanTowerBtn()
	{
		titanTowerBtn.SetActive(false);
		nextBtn.transform.localPosition = new Vector3(0f, nextBtn.transform.localPosition.y, nextBtn.transform.localPosition.z);
	}

	private void ShowTitanTowerBtn()
	{
		startedExit = false;
		titanTowerBtn.SetActive(true);
		nextBtn.transform.localPosition = new Vector3(-50f, nextBtn.transform.localPosition.y, nextBtn.transform.localPosition.z);
	}

	private ShopFigure NextFigureToReveal()
	{
		if (newFiguresToReveal.Count < 1)
		{
			return null;
		}
		return newFiguresToReveal[0];
	}

	[DebuggerHidden]
	private IEnumerator RevealNextFigure(bool isBlindBox, bool isGoldBox = false)
	{
		ShopFigureReveal figureReveal = newFigureRevealScreen.GetComponent<ShopFigureReveal>();
		bool firstReveal = !figureReveal.gameObject.activeSelf;
		if (!firstReveal)
		{
			figureReveal.figureRevealAnimator.Play("NewFigureReveal_Fig_outro");
			yield return new WaitForEndOfFrame();
			while (figureReveal.figureRevealAnimator.IsName("NewFigureReveal_Fig_outro") && figureReveal.figureRevealAnimator.NormalizedTime() < 0.9f)
			{
				yield return new WaitForEndOfFrame();
			}
		}
		figureReveal.figureRevealBoxGroupAnimator.Play("empty");
		if (!isBlindBox)
		{
			figureReveal.newFigureBacking.SetActive(true);
			figureReveal.RemoveBlindBox();
		}
		else
		{
			figureReveal.newFigureBacking.SetActive(false);
			figureReveal.isGoldBox = isGoldBox;
			figureReveal.MakeBlindBox();
		}
		ShopFigure figureData = NextFigureToReveal();
		if (figureData == null)
		{
			yield break;
		}
		if (newFiguresToReveal.Count > 0)
		{
			newFiguresToReveal.RemoveAt(0);
		}
		CharacterDefinition currentRevealCharacterDef = GameManager.instance.characterDatabase.GetCharacter(figureData.characterUID);
		bool isNewFigure = !Player.instance.HasAcquiredCharacter(currentRevealCharacterDef);
		figureReveal.figureRevealToyBox.figureData = figureData;
		figureReveal.figureRevealToyBox.UpdateBoxForCharacter(currentRevealCharacterDef, true);
		Player.instance.AcquireCharacter(figureData.characterUID);
		if (figureReveal.figureRevealToyBox.figure != null)
		{
			figureReveal.figureRevealToyBox.figure.SetActive(false);
		}
		yield return new WaitForSeconds(0.2f);
		if (!firstReveal)
		{
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_newfigreveal_subsequentfigappear", GFAudioManager.SFX_GROUP, string.Empty);
		}
		else
		{
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_newfigreveal_firstfigappear", GFAudioManager.SFX_GROUP, string.Empty);
		}
		figureReveal.gameObject.SetActive(true);
		figureReveal.figuresDiscoveredAmt.gameObject.transform.parent.gameObject.SetActive(isNewFigure);
		figureReveal.figuresDiscoveredAmt.text = Mathf.Max(0, Player.instance.charactersAcquired.Count - 1).ToString() + " /" + (GameManager.instance.characterDatabase.totalCharacters - 1).ToString();
		figureReveal.figuredRevealName.text = Language.Get(currentRevealCharacterDef.characterNameKey, "NPCS,FIGS");
		if (figureReveal.figureRevealToyBox.figure != null)
		{
			figureReveal.figureRevealToyBox.figure.transform.DOKill();
			figureReveal.figureRevealToyBox.figure.transform.localEulerAngles = new Vector3(currentRevealCharacterDef.shopFigureRotationOffset.x, currentRevealCharacterDef.shopFigureRotationOffset.y + 180f, currentRevealCharacterDef.shopFigureRotationOffset.z);
		}
		if (firstReveal)
		{
			figureReveal.figureRevealAnimator.Play("NewFigureReveal_Fig_Intro");
			figureReveal.figureRevealScreenAnimator.Play("NewFigureReveal_Intro");
		}
		else
		{
			while (figureReveal.figureRevealAnimator.IsName("NewFigureReveal_Fig_Outro") && figureReveal.figureRevealAnimator.NormalizedTime() < 0.9f)
			{
				yield return new WaitForEndOfFrame();
			}
			figureReveal.figureRevealAnimator.Play("NewFigureReveal_Fig_Intro");
		}
		yield return new WaitForSeconds(0.1f);
		if (figureReveal.figureRevealToyBox.figure != null)
		{
			figureReveal.figureRevealToyBox.figure.SetActive(true);
		}
		figureReveal.waitToOpenBox = true;
		float lastTimeWigglePlayed = Time.time;
		while (figureReveal.waitToOpenBox)
		{
			yield return new WaitForEndOfFrame();
		}
		figureReveal.figureRevealAnimator.Play("NewFigureReveal_Fig_Tap");
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_newfigreveal_open", GFAudioManager.SFX_GROUP, string.Empty);
		yield return new WaitForSeconds(1.6f);
		if (!string.IsNullOrEmpty(currentRevealCharacterDef.shopRevealNameSoundPath))
		{
			GFAudioManager.instance.PlayClipFromResources(currentRevealCharacterDef.shopRevealNameSoundPath, GFAudioManager.SFX_GROUP, string.Empty);
		}
		yield return new WaitForSeconds(0.6f);
		figureReveal.figuresDiscoveredAmt.text = Player.instance.charactersAcquired.Count.ToString() + "/" + (GameManager.instance.characterDatabase.totalCharacters - 1).ToString();
		figureReveal.figureRevealToyBox.figure.transform.DOLocalRotate(new Vector3(0f, 900f, 0f), 25f, RotateMode.FastBeyond360);
	}

	private void Update()
	{
		if (PortPointer.MouseUp())
		{
			waitForInput = false;
		}
	}

	private void OnClickPlay()
	{
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_gui_button_press", GFAudioManager.SFX_GROUP, string.Empty);
		UnityEngine.Debug.Log("click play");
		StartCoroutine((rewardsQueue.Count < 1) ? "PlayOutro" : "StartRewardsQueue");
	}

	[DebuggerHidden]
	private IEnumerator PlayOutro()
	{
		if (playedOutro)
		{
			yield break;
		}
		playedOutro = true;
		if (mission != null)
		{
			Player.instance.CollectMission(mission.uid, true);
		}
		bool savingPreviouslyEnabled = Player.instance.isSavingEnabled;
		Player.instance.isSavingEnabled = true;
		Player.instance.Save();
		Player.instance.isSavingEnabled = savingPreviouslyEnabled;
		if (animator.gameObject.activeSelf)
		{
			animator.Play("CityReward_Figure1_Outro");
			yield return new WaitForEndOfFrame();
			while (animator.NormalizedTime() < 0.8f)
			{
				yield return new WaitForEndOfFrame();
			}
		}
		animator.gameObject.SetActive(false);
		if (!isChallengeReward)
		{
			GUICamera.instance.gameObject.SetActive(true);
			GameUI.instance.ShowMySquad();
			CityController.instance.communicator.gameObject.SetActive(true);
			CityController.instance.communicator.ShowCurrentTicker();
			CityController.instance.communicator.UpdateMissions(false);
			CityController.instance.communicator.CheckForNewMissions();
		}
		showingRewards = false;
	}

	private void OnClickNewFigureNextBtn()
	{
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_gui_button_press", GFAudioManager.SFX_GROUP, string.Empty);
		waitForInput = false;
		waitForNxtBtnInput = false;
		newFigureRevealNxtBtn.SetActive(false);
		if (newFiguresToReveal.Count <= 0)
		{
			StartCoroutine("StartOutro");
		}
	}

	[DebuggerHidden]
	private IEnumerator StartOutro()
	{
		if (mission != null)
		{
			Player.instance.CollectMission(mission.uid, true);
		}
		bool savingPreviouslyEnabled = Player.instance.isSavingEnabled;
		Player.instance.isSavingEnabled = true;
		Player.instance.Save();
		Player.instance.isSavingEnabled = savingPreviouslyEnabled;
		newFigureRevealNxtBtn.SetActive(false);
		ShopFigureReveal figureReveal = newFigureRevealScreen.GetComponent<ShopFigureReveal>();
		figureReveal.figureRevealAnimator.Play("NewFigureReveal_Fig_outro", 0, 0f);
		figureReveal.figureRevealScreenAnimator.Play("NewFigureReveal_Outro", 0, 0f);
		yield return new WaitForEndOfFrame();
		while (figureReveal.figureRevealScreenAnimator.IsPlaying())
		{
			yield return new WaitForEndOfFrame();
		}
		newFigureRevealScreen.SetActive(false);
	}

	private void OnClickTower()
	{
		if (newFiguresToReveal.Count >= 1 || startedExit)
		{
			return;
		}
		if (mission != null)
		{
			Player.instance.CollectMission(mission.uid, true);
		}
		startedExit = true;
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_gui_button_press", GFAudioManager.SFX_GROUP, string.Empty);
		if (!isChallengeReward)
		{
			CityController.prevPosition = CityController.instance.cityCharacter.transform.position;
			CityController.prevCameraAngleIndex = CityController.instance.curCameraAngleIndex;
			CityController.usePrevPosition = true;
			CityController.instance.communicator.SaveDayAndTime(true);
		}
		else
		{
			TitanTowerController.fromChallengeScene = true;
		}
		LoadingScreenCover.LoadScene("TitanTower", true, null);
		showingRewards = false;
	}
}
