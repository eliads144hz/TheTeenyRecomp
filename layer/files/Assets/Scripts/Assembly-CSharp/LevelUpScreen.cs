using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using TMPro;
using UnityEngine;

public class LevelUpScreen : MonoBehaviour
{
	private List<int> silkieUIDs = new List<int> { 30, 51, 45, 41, 71, 23 };

	public Animator bgAnimator;

	public Animator modelAnimator;

	public AnimatorEventListener bgAnimatorEventListener;

	public AnimatorEventListener modelAnimatorEventListener;

	public Transform modelPosition;

	public TextMeshPro characterName;

	public TextMeshPro levelNumber;

	public float buttonRevealStagger = 0.1f;

	private GameObject currentModel;

	private Character currentCharacter;

	private List<Character> charactersToLevelUp = new List<Character>();

	private List<LevelUpScreenButton> rewardButtons = new List<LevelUpScreenButton>();

	private void OnEnable()
	{
		bgAnimatorEventListener.EventTriggered += HandleOnBGEventTriggered;
		modelAnimatorEventListener.EventTriggered += HandleOnModelEventTriggered;
	}

	private void OnDisable()
	{
		bgAnimatorEventListener.EventTriggered -= HandleOnBGEventTriggered;
		modelAnimatorEventListener.EventTriggered -= HandleOnModelEventTriggered;
	}

	private void HandleOnBGEventTriggered(AnimationEvent evt)
	{
		if (evt.stringParameter != null && evt.stringParameter == "outroComplete")
		{
			base.gameObject.SetActive(false);
		}
	}

	private void HandleOnModelEventTriggered(AnimationEvent evt)
	{
		if (evt.stringParameter == null)
		{
			return;
		}
		if (evt.stringParameter == "introComplete")
		{
			StartCoroutine(ShowRewards());
		}
		else if (evt.stringParameter == "outroComplete" && charactersToLevelUp.Count > 0)
		{
			UpdateWithCharacter(charactersToLevelUp[0], true);
		}
	}

	public void QueueUpCharacter(Character character)
	{
		if (!charactersToLevelUp.Contains(character))
		{
			charactersToLevelUp.Add(character);
		}
	}

	public void CheckQueue()
	{
		if (charactersToLevelUp.Count >= 1)
		{
			UpdateWithCharacter(charactersToLevelUp[0]);
		}
	}

	public void UpdateWithCharacter(Character character, bool startFromDrop = false)
	{
		base.gameObject.SetActive(true);
		characterName.text = Language.Get(character.characterDefinition.characterNameKey, "NPCS,FIGS");
		levelNumber.text = Language.Get("LVL", "MENUS,GUI") + " " + character.level;
		if (currentModel != null)
		{
			Object.Destroy(currentModel);
		}
		currentModel = Object.Instantiate(Resources.Load(character.characterDefinition.shopFigurePath) as GameObject);
		currentModel.SetLayerRecursively(LayerMask.NameToLayer("UI"));
		currentModel.transform.parent = modelPosition.parent;
		currentModel.transform.localPosition = modelPosition.localPosition;
		currentModel.transform.localEulerAngles = Vector3.zero;
		currentModel.transform.localScale = Vector3.one;
		if (silkieUIDs.Contains(character.characterDefinition.uid))
		{
			currentModel.transform.localPosition += new Vector3(0f, 0.4f, 0f);
		}
		currentCharacter = character;
		if (!startFromDrop)
		{
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_upgradescreen_firstfigureland", GFAudioManager.SFX_GROUP, string.Empty, 1f, 1.15f, false, false);
		}
		modelAnimator.Play("Intro", 0, (!startFromDrop) ? 0f : 0.2875f);
	}

	[DebuggerHidden]
	private IEnumerator ShowRewards()
	{
		LevelData levelData = currentCharacter.characterDefinition.levelTable.GetDataForLevel(currentCharacter.lastRewardLevel + 1);
		List<LevelUpReward> rewards = new List<LevelUpReward>();
		int len = levelData.rewards.Count;
		for (int j = 0; j < len; j++)
		{
			if (levelData.rewards[j].isForced)
			{
				rewards.Add(levelData.rewards[j]);
			}
		}
		if (rewards.Count == 0 && levelData.fillWithStats)
		{
			List<int> stats = new List<int> { 0, 1, 3, 4 };
			for (int k = currentCharacter.selectedRewards.Count - 1; k >= 0; k--)
			{
				LevelUpReward lastReward = currentCharacter.characterDefinition.levelTable.GetRewardById(currentCharacter.selectedRewards[k]);
				if (lastReward.type == LevelUpRewardType.StatUpgrade)
				{
					stats.Remove((int)lastReward.statType);
					break;
				}
			}
			while (rewards.Count <= 2 && stats.Count >= 1)
			{
				int index = Random.Range(0, stats.Count);
				int stat = stats[index];
				stats.RemoveAt(index);
				switch ((CharacterStatType)stat)
				{
				case CharacterStatType.HitPoints:
					if (currentCharacter.hitPointsTier < currentCharacter.levelTable.hitPointsUpgradeRewards.Count && currentCharacter.GetBaseStatPlusOffsetByType(CharacterStatType.HitPoints) < currentCharacter.characterDefinition.maxHitPoints)
					{
						rewards.Add(currentCharacter.levelTable.hitPointsUpgradeRewards[currentCharacter.hitPointsTier]);
					}
					break;
				case CharacterStatType.Attack:
					if (currentCharacter.attackTier < currentCharacter.levelTable.attackUpgradeRewards.Count && currentCharacter.GetBaseStatPlusOffsetByType(CharacterStatType.Attack) < currentCharacter.characterDefinition.maxAttack)
					{
						rewards.Add(currentCharacter.levelTable.attackUpgradeRewards[currentCharacter.attackTier]);
					}
					break;
				case CharacterStatType.Speed:
					if (currentCharacter.speedTier < currentCharacter.levelTable.speedUpgradeRewards.Count && currentCharacter.GetBaseStatPlusOffsetByType(CharacterStatType.Speed) < currentCharacter.characterDefinition.maxSpeed)
					{
						rewards.Add(currentCharacter.levelTable.speedUpgradeRewards[currentCharacter.speedTier]);
					}
					break;
				case CharacterStatType.Luck:
					if (currentCharacter.luckTier < currentCharacter.levelTable.luckUpgradeRewards.Count && currentCharacter.GetBaseStatPlusOffsetByType(CharacterStatType.Luck) < currentCharacter.characterDefinition.maxLuck)
					{
						rewards.Add(currentCharacter.levelTable.luckUpgradeRewards[currentCharacter.luckTier]);
					}
					break;
				case CharacterStatType.Dodge:
					if (currentCharacter.dodgeTier < currentCharacter.levelTable.dodgeUpgradeRewards.Count && currentCharacter.GetBaseStatPlusOffsetByType(CharacterStatType.Dodge) < currentCharacter.characterDefinition.maxDodge)
					{
						rewards.Add(currentCharacter.levelTable.dodgeUpgradeRewards[currentCharacter.dodgeTier]);
					}
					break;
				}
			}
		}
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_upgradescreen_buttonsappear", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		int numRewards = rewards.Count;
		Vector3 newPosition = new Vector3((float)(numRewards - 1) * 104f * -0.5f, 0f, -400f);
		for (int i = 0; i < numRewards; i++)
		{
			LevelUpScreenButton button = ObjectPool.GetObjectFromResource<LevelUpScreenButton>("Prefabs/GUI/Battle/LevelUp_Screen_Button" + ((numRewards != 1) ? string.Empty : "_Single"), Vector3.zero, true);
			button.ignoreRefresh = false;
			button.Init(currentCharacter, rewards[i]);
			button.transform.parent = base.transform;
			button.transform.localPosition = newPosition;
			button.transform.localScale = new Vector3(0.9f, 0.9f, 0.9f);
			button.collider2D.enabled = false;
			rewardButtons.Add(button);
			newPosition.x += 104f;
			yield return new WaitForSeconds(buttonRevealStagger);
		}
		len = rewardButtons.Count;
		for (int l = 0; l < len; l++)
		{
			rewardButtons[l].collider2D.enabled = true;
			rewardButtons[l].uiItem.OnClickUIItem += HandleOnRewardClick;
		}
	}

	private void HandleOnRewardClick(tk2dUIItem uiItem)
	{
		LevelUpScreenButton button = uiItem.GetComponent<LevelUpScreenButton>();
		button.ignoreRefresh = true;
		currentCharacter.SelectReward(button.reward);
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_upgradescreen_makingachoice", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		button.Select();
		UnityEngine.Debug.Log(string.Format("Selected reward of type {0}", button.reward.type));
		int len = rewardButtons.Count;
		for (int i = 0; i < len; i++)
		{
			rewardButtons[i].collider2D.enabled = false;
			rewardButtons[i].uiItem.OnClickUIItem -= HandleOnRewardClick;
			if (rewardButtons[i] != button)
			{
				rewardButtons[i].animator.Play("Outro");
			}
		}
		StartCoroutine(DelayedOutro(button));
	}

	[DebuggerHidden]
	private IEnumerator DelayedOutro(LevelUpScreenButton button)
	{
		yield return new WaitForSeconds(1.5f);
		button.animator.Play("Outro");
		yield return new WaitForSeconds(1f);
		int len = rewardButtons.Count;
		for (int i = 0; i < len; i++)
		{
			ObjectPool.PoolObject(rewardButtons[i].gameObject);
		}
		rewardButtons.Clear();
		if (currentCharacter.lastRewardLevel < currentCharacter.level)
		{
			StartCoroutine(ShowRewards());
			yield break;
		}
		if (charactersToLevelUp.Count > 0)
		{
			charactersToLevelUp.RemoveAt(0);
		}
		if (charactersToLevelUp.Count < 1)
		{
			bgAnimator.Play("Outro");
			modelAnimator.Play("Outro");
		}
		else
		{
			modelAnimator.Play("Outro");
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_menus_upgradescreen_subsequentfigureland", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0.1f, false, false);
		}
	}
}
