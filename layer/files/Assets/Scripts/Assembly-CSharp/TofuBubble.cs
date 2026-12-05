using System;
using System.Collections;
using System.Diagnostics;
using DG.Tweening;
using UnityEngine;

public class TofuBubble : MonoBehaviour, IPoolable
{
	private static string[] tofuSpriteNames = new string[5] { "gui_tofu_heal", "gui_tofu_spicy", "gui_tofu_speedy", "gui_tofu_sleepy", "gui_tofu_cleanse" };

	private Action Minimized__BackingField;

	private Action Maximized__BackingField;

	private Action TofuUsed__BackingField;

	public tk2dSprite tofuSprite;

	public Transform followTrans;

	public Vector3 followOffset;

	private Animator animator;

	private Character currentCharacter;

	private BattleCamera otherCamera;

	private Vector3 scale = new Vector3(0.008f, 0.008f, 0.008f);

	private float timeout = 3f;

	private bool spinning;

	private bool used;

	private bool paused;

	private int currentIndex;

	private int previousIndex;

	private Transform cameraTrans;

	private AudioSource audioSource;

	private bool forceTofu;

	private TofuType forceTofuType;

	private BattleController _battleController;

	public bool Spinning
	{
		get
		{
			return spinning;
		}
	}

	public bool Paused
	{
		get
		{
			return paused;
		}
	}

	private BattleController battleController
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

	public event Action Minimized
	{
		add
		{
			Minimized__BackingField = (Action)Delegate.Combine(Minimized__BackingField, value);
		}
		remove
		{
			Minimized__BackingField = (Action)Delegate.Remove(Minimized__BackingField, value);
		}
	}

	public event Action Maximized
	{
		add
		{
			Maximized__BackingField = (Action)Delegate.Combine(Maximized__BackingField, value);
		}
		remove
		{
			Maximized__BackingField = (Action)Delegate.Remove(Maximized__BackingField, value);
		}
	}

	public event Action TofuUsed
	{
		add
		{
			TofuUsed__BackingField = (Action)Delegate.Combine(TofuUsed__BackingField, value);
		}
		remove
		{
			TofuUsed__BackingField = (Action)Delegate.Remove(TofuUsed__BackingField, value);
		}
	}

	private void Awake()
	{
		animator = GetComponent<Animator>();
	}

	private void OnEnable()
	{
		battleController.CharacterSwapOutStart += HandleCharacterSwapOutStart;
		battleController.CharacterSwappedIn += HandleCharacterSwappedIn;
		battleController.BattleEnded += HandleBattleEnded;
		if (otherCamera == null)
		{
			otherCamera = battleController.enemyBattleCamera;
		}
		otherCamera.OffsetInStart += HandleOffsetInStart;
		otherCamera.OffsetOutComplete += HandleOffsetOutComplete;
	}

	private void OnDisable()
	{
		StopCoroutine("StartRoulette");
		if (audioSource != null && audioSource.clip.name == "sfx_battle_tofu_rouletteloop" && audioSource.isPlaying)
		{
			audioSource.Stop();
		}
		audioSource = null;
		if (battleController != null)
		{
			battleController.CharacterSwapOutStart -= HandleCharacterSwapOutStart;
			battleController.CharacterSwappedIn -= HandleCharacterSwappedIn;
			battleController.BattleEnded -= HandleBattleEnded;
		}
		if (otherCamera != null)
		{
			otherCamera.OffsetInStart -= HandleOffsetInStart;
			otherCamera.OffsetOutComplete -= HandleOffsetOutComplete;
		}
		if (currentCharacter != null)
		{
			currentCharacter.Transformed -= HandleTransformed;
			currentCharacter.DeathCharacter -= HandleDeathCharacter;
			currentCharacter = null;
		}
	}

	private void OnDestroy()
	{
		if (currentCharacter != null)
		{
			currentCharacter.Transformed -= HandleTransformed;
			currentCharacter.DeathCharacter -= HandleDeathCharacter;
			currentCharacter = null;
		}
	}

	public void Init(BattleCharacter battleCharacter)
	{
		currentCharacter = battleCharacter.character;
		currentCharacter.Transformed += HandleTransformed;
		currentCharacter.DeathCharacter += HandleDeathCharacter;
		followTrans = battleCharacter.tofuAnchor;
		followOffset = currentCharacter.tofuBubbleOffsetPosition;
		base.transform.position = followTrans.position + followOffset;
		if (battleController.waiting || battleController.playerActionMeter.isCasting)
		{
			paused = true;
			animator.Play("TofuBubble_mini_loop");
			if (Minimized__BackingField != null)
			{
				Minimized__BackingField();
			}
		}
		StartCoroutine("StartRoulette");
	}

	public void ForceTofuType(TofuType type)
	{
		forceTofu = true;
		forceTofuType = type;
	}

	private void HandleOffsetInStart()
	{
		GameObject go = base.gameObject;
		int layer = LayerMask.NameToLayer("CameraMask1");
		go.layer = layer;
		int childCount = go.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			go.transform.GetChild(i).gameObject.SetLayerRecursively(layer);
		}
	}

	private void HandleOffsetOutComplete()
	{
		GameObject go = base.gameObject;
		int layer = LayerMask.NameToLayer("Buildings");
		go.layer = layer;
		int childCount = go.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			go.transform.GetChild(i).gameObject.SetLayerRecursively(layer);
		}
	}

	[DebuggerHidden]
	private IEnumerator StartRoulette()
	{
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_battle_tofu_bubbleappear", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, true);
		base.transform.localScale = Vector3.zero;
		base.transform.DOScale(scale.y, 0.1f).OnComplete(delegate
		{
			base.transform.DOPunchScale(scale, 0.2f, 10, 1f);
		});
		spinning = true;
		float nextIconWaitTime = 0.08f;
		currentIndex = 0;
		previousIndex = 0;
		audioSource = GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_battle_tofu_rouletteloop", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, true);
		while (spinning)
		{
			if (paused)
			{
				if (audioSource != null)
				{
					audioSource.volume = 0.2f;
				}
				yield return new WaitForEndOfFrame();
			}
			else if (audioSource != null)
			{
				audioSource.volume = 1f;
			}
			previousIndex = currentIndex;
			tofuSprite.SetSprite(tofuSpriteNames[currentIndex]);
			if (!paused)
			{
				animator.Play("TofuBubble_random_bump");
			}
			while (previousIndex == currentIndex)
			{
				currentIndex = UnityEngine.Random.Range(0, tofuSpriteNames.Length);
			}
			timeout -= nextIconWaitTime;
			if (timeout <= 0f)
			{
				Pressed();
			}
			yield return new WaitForSeconds(nextIconWaitTime);
		}
	}

	private void Hide()
	{
		if (!paused)
		{
			paused = true;
			animator.Play("TofuBubble_mini_intro");
			OnMinimized();
		}
	}

	private void Show()
	{
		if (paused)
		{
			animator.Play("TofuBubble_mini_outro");
			paused = false;
			OnMaximized();
		}
	}

	private void Update()
	{
		if (followTrans != null)
		{
			base.transform.position = Vector3.Lerp(base.transform.position, followTrans.position + followOffset, Time.deltaTime * 12f);
		}
		base.transform.LookAt(battleController.playerBattleCamera.camera.transform);
		if (used)
		{
			return;
		}
		if (!battleController.waiting && !battleController.playerActionMeter.isCasting)
		{
			Show();
			RaycastHit hitInfo;
			// Port-only: PortPointer instead of Input (same mouse, plus the -portdebug test taps).
			if (PortPointer.MouseDown() && !battleController.playerPortraits.IsSelectMode && Physics.Raycast(battleController.playerBattleCamera.camera.ScreenPointToRay(PortPointer.MousePos()), out hitInfo) && hitInfo.collider.transform == base.transform)
			{
				Pressed();
			}
		}
		else
		{
			Hide();
		}
	}

	private void Pressed()
	{
		if (spinning)
		{
			StopCoroutine("StartRoulette");
			if (audioSource != null)
			{
				audioSource.Stop();
				audioSource = null;
			}
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_battle_tofu_roulettestop", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, true);
			if (forceTofu)
			{
				currentIndex = (int)forceTofuType;
				forceTofu = false;
			}
			tofuSprite.SetSprite(tofuSpriteNames[currentIndex]);
			if (!paused)
			{
				animator.Play("TofuBubble_random_bump");
			}
			spinning = false;
		}
		else if (!used && !paused)
		{
			used = true;
			animator.Play("TofuBubble_select");
			UseTofu();
		}
	}

	private void UseTofu()
	{
		if (currentCharacter == null)
		{
			return;
		}
		if (currentCharacter.characterDefinition.sounds.useTofuSounds.soundPaths.Count > 0 && UnityEngine.Random.value < currentCharacter.characterDefinition.sounds.useTofuSounds.probability)
		{
			GFAudioManager.instance.PlayClipFromResources(currentCharacter.characterDefinition.sounds.useTofuSounds.GetRandomSound(), GFAudioManager.VOICEOVER_GROUP, string.Empty, 1f, 0f, false, false);
		}
		new GameObject("TofuEffect - " + battleController.playerCharacter.characterDefinition.characterName).AddComponent<TofuEffect>().StartEffectForTarget((TofuType)currentIndex, battleController.playerCharacter, this);
		CommunicatorManager.instance.UpdateMissionWithTargetMessage("TofuUsed", 1);
		BattleObjectManager.instance.RemoveObject(base.gameObject);
		ObjectPool.PoolObject(base.gameObject, 1f);
		battleController.tofuUsed = true;
		if (TofuUsed__BackingField != null)
		{
			TofuUsed__BackingField();
		}
	}

	private void HandleCharacterSwapOutStart(Character character)
	{
		if (currentCharacter == character)
		{
			if (character != null)
			{
				character.Transformed -= HandleTransformed;
				currentCharacter.DeathCharacter -= HandleDeathCharacter;
			}
			currentCharacter = null;
			followTrans = null;
		}
	}

	private void HandleCharacterSwappedIn(Character character)
	{
		if (battleController.playerCharacter.character == character)
		{
			if (currentCharacter != null)
			{
				currentCharacter.Transformed -= HandleTransformed;
				currentCharacter.DeathCharacter -= HandleDeathCharacter;
			}
			currentCharacter = character;
			currentCharacter.Transformed += HandleTransformed;
			currentCharacter.DeathCharacter += HandleDeathCharacter;
			followTrans = battleController.playerCharacter.tofuAnchor;
			followOffset = currentCharacter.tofuBubbleOffsetPosition;
		}
	}

	private void HandleTransformed()
	{
		currentCharacter.Transformed -= HandleTransformed;
		currentCharacter.DeathCharacter -= HandleDeathCharacter;
		currentCharacter = null;
		followTrans = null;
		battleController.WaitingEnded += HandleWaitingEndedPostTransform;
	}

	private void HandleDeathCharacter(Character character)
	{
		character.Transformed -= HandleTransformed;
		character.DeathCharacter -= HandleDeathCharacter;
	}

	private void HandleWaitingEndedPostTransform()
	{
		battleController.WaitingEnded -= HandleWaitingEndedPostTransform;
		currentCharacter = battleController.playerCharacter.character;
		currentCharacter.Transformed += HandleTransformed;
		currentCharacter.DeathCharacter += HandleDeathCharacter;
		followTrans = battleController.playerCharacter.tofuAnchor;
		followOffset = currentCharacter.tofuBubbleOffsetPosition;
	}

	private void HandleBattleEnded()
	{
		if (currentCharacter != null)
		{
			currentCharacter.Transformed -= HandleTransformed;
			currentCharacter.DeathCharacter -= HandleDeathCharacter;
			currentCharacter = null;
		}
		BattleObjectManager.instance.RemoveObject(base.gameObject);
		ObjectPool.PoolObject(base.gameObject);
	}

	protected void OnMinimized()
	{
		if (Minimized__BackingField != null)
		{
			Minimized__BackingField();
		}
	}

	protected void OnMaximized()
	{
		if (Maximized__BackingField != null)
		{
			Maximized__BackingField();
		}
	}

	protected void OnTofuUsed()
	{
		if (TofuUsed__BackingField != null)
		{
			TofuUsed__BackingField();
		}
	}

	public void ResetObject()
	{
		spinning = false;
		used = false;
		paused = false;
		timeout = 3f;
		forceTofu = false;
		GameObject go = base.gameObject;
		int layer = LayerMask.NameToLayer("Buildings");
		go.layer = layer;
		int childCount = go.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			go.transform.GetChild(i).gameObject.SetLayerRecursively(layer);
		}
	}
}
