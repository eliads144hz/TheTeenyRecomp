using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class TeamSelectScreen : MonoBehaviour
{
	public tk2dUIItem exitButton;

	public tk2dUIItem goButton;

	public tk2dSprite goButtonBackingSprite;

	public tk2dSprite goButtonGoSprite;

	public tk2dSprite goButtonSprite;

	public Transform goButtonScaleGroup;

	public TextMeshPro choosePartyText;

	public Transform playerBar;

	public Transform enemyBar;

	public PreBattleParty preBattleParty;

	public HandheldConsole handheldConsole;

	public List<EnemyPortrait> enemyPortraits;

	public int minFigsToGo = 1;

	private Tweener goTween;

	private Player _player;

	private BattleDefinition _definition;

	public Player player
	{
		get
		{
			return _player;
		}
		set
		{
			if (_player == value)
			{
				return;
			}
			if (_player != null)
			{
				_player.TeamChanged -= HandleTeamChanged;
			}
			_player = value;
			if (value != null)
			{
				value.TeamChanged += HandleTeamChanged;
				HandleTeamChanged();
				preBattleParty.Init(_player, _definition);
			}
		}
	}

	private void OnEnable()
	{
		exitButton.OnClick += HandleOnExitClick;
	}

	private void OnDisable()
	{
		exitButton.OnClick -= HandleOnExitClick;
	}

	private void OnDestroy()
	{
		if (_player != null)
		{
			_player.TeamChanged -= HandleTeamChanged;
		}
		_player = null;
	}

	public void Init(Player player, BattleDefinition definition)
	{
		if (_player == player)
		{
			return;
		}
		if (_player != null)
		{
			_player.TeamChanged -= HandleTeamChanged;
		}
		_player = player;
		_definition = definition;
		if (player != null)
		{
			player.TeamChanged += HandleTeamChanged;
			HandleTeamChanged();
			preBattleParty.Init(_player, _definition);
		}
	}

	private void HandleTeamChanged()
	{
		if (_player.activeTeam.Count < minFigsToGo)
		{
			goButton.enabled = false;
			goButtonBackingSprite.color = new Color(0.5f, 0.5f, 0.5f);
			goButtonGoSprite.color = new Color(0.5f, 0.5f, 0.5f);
		}
		else
		{
			goButton.enabled = true;
			goButtonBackingSprite.color = Color.white;
			goButtonGoSprite.color = Color.white;
			if (_player.activeTeam.Count == 3)
			{
				goTween = goButtonScaleGroup.DOScale(1.25f, 0.5f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
			}
			else if (goTween != null)
			{
				goTween.Kill();
				goTween = null;
				goButtonScaleGroup.localScale = Vector3.one;
			}
		}
	}

	private void HandleOnExitClick()
	{
		Debug.Log("EXIT");
	}
}
