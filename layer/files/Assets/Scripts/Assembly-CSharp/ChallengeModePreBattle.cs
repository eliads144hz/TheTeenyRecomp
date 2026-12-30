using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using DG.Tweening;
using UnityEngine;

public class ChallengeModePreBattle : MonoBehaviour
{
	public PreBattleController prebattleController;

	public GameObject challengeModeBanner;

	public GameObject challengeModeButton;

	public tk2dSprite challengeModeIcon;

	public ChallengeRoulette challengeRoulette;

	private Vector3 modeButtonShownPosition;

	public GameObject surpriseSquadGroup;

	public Animator rouletteAnimator;

	public BoxCollider2D rouleteTouchBlocker;

	private List<string> initialEnemyPortraits = new List<string>();

	private List<string> initialEnemyLvls = new List<string>();

	private bool hideBannerDirty;

	[DebuggerHidden]
	private IEnumerator Start()
	{
		if (!ChallengeModeManager.challengeModeDirty)
		{
			// Port-only: a JLA pre-battle reloaded by an orientation flip (PortDisplaySettings) after the roulette already
			// picked the mode: keep that mode and bring its button (and the Surprise Squad lock) back instead of hiding it.
			if (ChallengeModeManager.isChallengeModeActive && ChallengeModeManager.modeDefinition != null && PreBattleController.battleDefinition != null && PreBattleController.battleDefinition.type == BattleType.Challenge)
			{
				while (!LoadingScreenCover.allowInit)
				{
					yield return null;
				}
				modeButtonShownPosition = challengeModeButton.transform.position;
				challengeModeButton.transform.position = new Vector3(modeButtonShownPosition.x + 300f, modeButtonShownPosition.y, modeButtonShownPosition.z);
				while (!prebattleController.handheld.gameObject.activeSelf)
				{
					yield return null;
				}
				yield return new WaitForEndOfFrame();
				if (ChallengeModeManager.modeDefinition.challengeModeType == ChallengeModeType.SurpriseSquad)
				{
					SetupChallengeModeSurpiseParty(); // PreBattleController.Start cleared the team: deal a new surprise squad
				}
				ShowChallengeModeButton();
				yield break;
			}
			base.gameObject.SetActive(false);
			yield break;
		}
		while (!LoadingScreenCover.allowInit)
		{
			yield return null;
		}
		modeButtonShownPosition = challengeModeButton.transform.position;
		challengeModeButton.transform.position = new Vector3(modeButtonShownPosition.x + 300f, modeButtonShownPosition.y, modeButtonShownPosition.z);
		challengeRoulette.challengeModePreBattle = this;
		PortWidenRouletteBacking(); // Port-only
		yield return new WaitForEndOfFrame();
		for (int i = 0; i < prebattleController.teamSelectScreen.enemyPortraits.Count; i++)
		{
			initialEnemyPortraits.Add(prebattleController.teamSelectScreen.enemyPortraits[i].portraitSprite.CurrentSprite.name);
			initialEnemyLvls.Add(prebattleController.teamSelectScreen.enemyPortraits[i].levelText.text);
			prebattleController.teamSelectScreen.enemyPortraits[i].portraitSprite.SetSprite("icon_shadowcharacter");
			prebattleController.teamSelectScreen.enemyPortraits[i].levelText.text = string.Empty;
		}
		while (!prebattleController.handheld.gameObject.activeSelf)
		{
			yield return null;
		}
		if (ChallengeModeManager.challengeModeDirty)
		{
			ChallengeModeManager.challengeModeDirty = false;
			challengeModeBanner.SetActive(true);
			rouleteTouchBlocker.enabled = true;
		}
	}

	// Port-only: the roulette dim tint (442 wide) and purple stripe band only covered the phone width; on a landscape
	// screen widen their parent to the visible width, like TournamentController.Widen does for its overlays.
	private void PortWidenRouletteBacking()
	{
		Transform backing = challengeRoulette.transform.Find("Roulette_backing");
		tk2dCamera cam = challengeRoulette.GetComponentInParent<tk2dCamera>();
		if (Screen.width <= Screen.height || backing == null || cam == null)
		{
			return;
		}
		float k = Mathf.Max(1f, cam.ScreenExtents.width * 1.02f / 442.66f);
		backing.localScale = new Vector3(backing.localScale.x * k, backing.localScale.y, backing.localScale.z);
	}

	private void OnChallangeModeClicked()
	{
		challengeModeBanner.SetActive(true);
		rouletteAnimator.Play("challengeRoulette_intro");
		rouleteTouchBlocker.enabled = true;
	}

	private void ShowChallengeModeButton()
	{
		challengeModeButton.transform.DOMove(modeButtonShownPosition, 0.3f).SetEase(Ease.OutSine);
		challengeModeIcon.SetSprite(ChallengeModeManager.modeDefinition.challengeModeSprite);
		challengeModeButton.SetActive(true);
	}

	public void AnimateOutChallengeModeButton()
	{
		challengeModeButton.transform.DOMove(modeButtonShownPosition + new Vector3(200f, 0f, 0f), 0.4f).SetEase(Ease.InBack);
	}

	public void DisplayEnemyFigurePortraits()
	{
		for (int i = 0; i < prebattleController.teamSelectScreen.enemyPortraits.Count; i++)
		{
			prebattleController.teamSelectScreen.enemyPortraits[i].portraitSprite.SetSprite(initialEnemyPortraits[i]);
			prebattleController.teamSelectScreen.enemyPortraits[i].levelText.text = initialEnemyLvls[i];
		}
	}

	public void SetupChallengeModeSurpiseParty()
	{
		for (int i = 0; i < prebattleController.preBattleParty.slots.Count; i++)
		{
			prebattleController.preBattleParty.slots[i].boxCollider2D.enabled = false;
		}
		prebattleController.handheldConsole.classCircle.SetActive(false);
		surpriseSquadGroup.SetActive(true);
		int count = Player.instance.activeParty.Count;
		List<Character> list = new List<Character>();
		int num = 0;
		if (count != 0)
		{
			do
			{
				Character character;
				do
				{
					character = Player.instance.activeParty[Random.Range(0, count)];
				}
				while (list.Contains(character));
				list.Add(character);
			}
			while (num < 2 && ++num != count);
		}
		for (int j = 0; j < prebattleController.teamSelectScreen.enemyPortraits.Count; j++)
		{
			prebattleController.teamSelectScreen.enemyPortraits[j].portraitSprite.SetSprite("icon_shadowcharacter");
			prebattleController.teamSelectScreen.enemyPortraits[j].levelText.text = string.Empty;
		}
		prebattleController.handheldConsole.leftArrow.uiItem.enabled = false;
		prebattleController.handheldConsole.centerArrow.uiItem.enabled = false;
		prebattleController.handheldConsole.rightArrow.uiItem.enabled = false;
		Player.instance.activeTeam.Clear();
		for (int k = 0; k < list.Count; k++)
		{
			if (k == 2)
			{
				prebattleController.handheldConsole.rightArrow.character = list[2];
			}
			else if (k == 1)
			{
				prebattleController.handheldConsole.leftArrow.character = list[1];
			}
			else if (k == 0)
			{
				prebattleController.handheldConsole.centerArrow.character = list[0];
			}
			Player.instance.AddToTeam(list[k]);
		}
		for (int l = 0; l < prebattleController.preBattleParty.slots.Count; l++)
		{
			if (prebattleController.preBattleParty.slots[l].portraitSprite != null)
			{
				prebattleController.preBattleParty.slots[l].portraitSprite.color = new Color(0.5f, 0.5f, 0.5f);
			}
		}
	}

	public void SetupChallengeModeBossFight()
	{
		for (int i = PreBattleController.battleDefinition.enemyTeam.Count - 1; i >= 0; i--)
		{
			if (i == 0)
			{
				// Original writes offset 0x134 = hitPointsTempIncrease (not _hitPoints at 0x13C).
				PreBattleController.battleDefinition.enemyTeam[0].hitPointsTempIncrease = ChallengeModeManager.currentModeValues.intValue1;
				PreBattleController.battleDefinition.enemyTeam[0].shinyRank = 3;
			}
			else
			{
				PreBattleController.battleDefinition.enemyTeam.RemoveAt(i);
			}
		}
		for (int j = 0; j < prebattleController.teamSelectScreen.enemyPortraits.Count; j++)
		{
			EnemyPortrait enemyPortrait = prebattleController.teamSelectScreen.enemyPortraits[j];
			if (j == 0)
			{
				enemyPortrait.portraitSprite.SetSprite(initialEnemyPortraits[0]);
				prebattleController.teamSelectScreen.enemyPortraits[0].levelText.text = initialEnemyLvls[0];
			}
			else
			{
				enemyPortrait.gameObject.SetActive(false);
			}
		}
	}

	public void SetupChallengeModeKeepItClassy()
	{
	}

	private void Update()
	{
		if (rouletteAnimator.IsNamed("challengeRoulette_intro", "challengeRoulette_select") && !challengeRoulette.isSpinning && (PortPointer.MouseDown() || PortKeys.ConfirmDown())) // Port-only: Enter/Space/pad A too (PortKeys.Confirm)
		{
			hideBannerDirty = true;
		}
	}

	private void LateUpdate()
	{
		if (hideBannerDirty)
		{
			hideBannerDirty = false;
			rouleteTouchBlocker.enabled = false;
			rouletteAnimator.Play("challengeRoulette_outro");
			ShowChallengeModeButton();
		}
	}
}
