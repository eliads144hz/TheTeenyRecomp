using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class TempDialogueSystem : MonoBehaviour, IPoolable
{
	private Action<CityNPC> BeginBattle__BackingField;

	public tk2dSprite blackFade;

	public Transform backing;

	public TempDialogueCharacter leftCharacter;

	public TempDialogueCharacter rightCharacter;

	public TempDialogueButton chatButton;

	public TempDialogueButton battleButton;

	public TempDialogueButton tradeButton;

	public tk2dUIItem exitButton;

	public Transform bubble;

	private List<tk2dCameraAnchor> cameraAnchors;

	private Vector3 backingHomePosition;

	private Vector3 leftCharacterHomePosition;

	private Vector3 rightCharacterHomePosition;

	private Vector3 chatButtonHomePosition;

	private Vector3 battleButtonHomePosition;

	private Vector3 tradeButtonHomePosition;

	private Vector3 exitButtonHomePosition;

	private CityNPC _cityNPC;

	public event Action<CityNPC> BeginBattle
	{
		add
		{
		}
		remove
		{
		}
	}

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	[DebuggerHidden]
	private IEnumerator EntranceSequence()
	{
		return null;
	}

	public void Init(Camera camera, CityNPC cityNPC)
	{
	}

	private void HandleOnChatClick()
	{
	}

	private void HandleOnBattleClick()
	{
	}

	private void HandleOnTradeClick()
	{
	}

	private void HandleOnExitClick()
	{
	}

	public void ResetObject()
	{
	}
}
