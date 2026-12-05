using TMPro;
using UnityEngine;

public class TournamentEnemyPortrait : MonoBehaviour, IPoolable
{
	public Animator portraitAnimator;

	public Animator tofuAnimator;

	public Animator tofuBackingAnimator;

	public tk2dSprite portraitSprite;

	public tk2dSprite defeatedSprite;

	public tk2dSprite leftTrophySprite;

	public tk2dSprite rightTrophySprite;

	public tk2dSprite tofuBackingSprite;

	public tk2dSprite tofuSprite;

	public tk2dSpriteRoulette tofuSpriteRoulette;

	public TextMeshPro tofuNumberText;

	public TextMeshPro tofuHeaderText;

	public TextMeshPro tofuDescriptionText;

	public GameObject chooseGrp;

	private TournamentDefinition _tournament;

	private TournamentRound _round;

	public TournamentDefinition tournament
	{
		get
		{
			return _tournament;
		}
	}

	public TournamentRound round
	{
		get
		{
			return _round;
		}
	}

	private void Awake()
	{
		leftTrophySprite.gameObject.SetActive(false);
		rightTrophySprite.gameObject.SetActive(false);
		tofuBackingSprite.gameObject.SetActive(false);
	}

	private void OnDestroy()
	{
		_tournament = null;
		_round = null;
	}

	public void Init(TournamentDefinition tournament, TournamentRound round, bool isChampion = false)
	{
		if (_round == round)
		{
			return;
		}
		_tournament = tournament;
		_round = round;
		leftTrophySprite.SetSprite(tournament.tournamentSpriteCollection, _tournament.trophySpriteId);
		rightTrophySprite.SetSprite(_tournament.tournamentSpriteCollection, _tournament.trophySpriteId);
		if (round.type == TournamentRoundType.Tofu)
		{
			InitTofu();
		}
		else if (round.type == TournamentRoundType.Battle)
		{
			InitBattle(isChampion);
		}
	}

	private void InitBattle(bool isChampion)
	{
		NPCDefinition nPCDef = GameManager.instance.npcDatabase.GetNPCDef(_round.opponentNPCIndex);
		portraitSprite.SetSprite(nPCDef.battleIconSpriteCollection, nPCDef.preBattleSprite);
		leftTrophySprite.gameObject.SetActive(isChampion);
		rightTrophySprite.gameObject.SetActive(isChampion);
	}

	private void InitTofu()
	{
		portraitAnimator.gameObject.SetActive(false);
		tofuBackingSprite.gameObject.SetActive(true);
		tofuAnimator.gameObject.SetActive(true);
	}

	public void ResetObject()
	{
		leftTrophySprite.gameObject.SetActive(false);
		rightTrophySprite.gameObject.SetActive(false);
		tofuBackingSprite.gameObject.SetActive(false);
	}
}
