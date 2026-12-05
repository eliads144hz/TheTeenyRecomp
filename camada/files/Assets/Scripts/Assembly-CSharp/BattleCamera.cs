using System;
using DG.Tweening;
using UnityEngine;

public class BattleCamera : MonoBehaviour
{
	private Action OffsetInStart__BackingField;

	private Action OffsetInComplete__BackingField;

	private Action OffsetOutStart__BackingField;

	private Action OffsetOutComplete__BackingField;

	private Action AnimationComplete__BackingField;

	public SplitCameras splitCameras;

	public Camera camera;

	public Camera fxCamera;

	public Camera iconCamera;

	public Animator animator;

	public Transform offset;

	public CameraShake cameraShake;

	public AnimatorEventListener animatorEventListener;

	private CharacterDefinition otherCharacterData;

	private BattleCamera otherCamera;

	private Vector3 otherCharacterPortraitOffset;

	private Vector3 splitOffset;

	private Vector3 fullSplitOffset;

	private string prevMode;

	private float prevAngle;

	private Quaternion prevOtherCameraRotation;

	private bool isOffsetRunning;

	private Tweener positionTween;

	private Tweener rotationTween;

	private BattleController _battleController;

	private bool _isPlaying;

	private Character _character;

	private Vector3 targetOffsetPosition
	{
		get
		{
			if (_character == null)
			{
				return Vector3.zero;
			}
			if (base.tag == "Player")
			{
				if (_character.playerCameraOffsetPositionZoomedOut != Vector3.zero && (_character.HasZoomedOutStatusEffect() || battleController.playerActionMeter.HasZoomedOutStatusEffect()))
				{
					return _character.playerCameraOffsetPositionZoomedOut;
				}
				return _character.playerCameraOffsetPosition;
			}
			if (_character.enemyCameraOffsetPositionZoomedOut != Vector3.zero && (_character.HasZoomedOutStatusEffect() || battleController.enemyActionMeter.HasZoomedOutStatusEffect()))
			{
				return _character.enemyCameraOffsetPositionZoomedOut;
			}
			return _character.enemyCameraOffsetPosition;
		}
	}

	private Vector3 targetOffsetRotation
	{
		get
		{
			if (_character == null)
			{
				return Vector3.zero;
			}
			if (base.tag == "Player")
			{
				if (_character.playerCameraOffsetRotationZoomedOut != Vector3.zero && (_character.HasZoomedOutStatusEffect() || battleController.playerActionMeter.HasZoomedOutStatusEffect()))
				{
					return _character.playerCameraOffsetRotationZoomedOut;
				}
				return _character.playerCameraOffsetRotation;
			}
			if (_character.enemyCameraOffsetRotationZoomedOut != Vector3.zero && (_character.HasZoomedOutStatusEffect() || battleController.enemyActionMeter.HasZoomedOutStatusEffect()))
			{
				return _character.enemyCameraOffsetRotationZoomedOut;
			}
			return _character.enemyCameraOffsetRotation;
		}
	}

	public bool isFullscreen { get; private set; }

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

	public bool isPlaying
	{
		get
		{
			return _isPlaying || isOffsetRunning;
		}
	}

	public Character character
	{
		get
		{
			return _character;
		}
		set
		{
			if (_character != value)
			{
				if (_character != null)
				{
					_character.DamageReceived -= HandleDamageReceived;
					_character.StatusEffectAdded -= HandleStatusEffectUpdate;
					_character.StatusEffectRemoved -= HandleStatusEffectUpdate;
				}
				_character = value;
				if (value != null)
				{
					value.DamageReceived += HandleDamageReceived;
					_character.StatusEffectAdded += HandleStatusEffectUpdate;
					_character.StatusEffectRemoved += HandleStatusEffectUpdate;
				}
			}
		}
	}

	public event Action OffsetInStart
	{
		add
		{
			OffsetInStart__BackingField = (Action)Delegate.Combine(OffsetInStart__BackingField, value);
		}
		remove
		{
			OffsetInStart__BackingField = (Action)Delegate.Remove(OffsetInStart__BackingField, value);
		}
	}

	public event Action OffsetInComplete
	{
		add
		{
			OffsetInComplete__BackingField = (Action)Delegate.Combine(OffsetInComplete__BackingField, value);
		}
		remove
		{
			OffsetInComplete__BackingField = (Action)Delegate.Remove(OffsetInComplete__BackingField, value);
		}
	}

	public event Action OffsetOutStart
	{
		add
		{
			OffsetOutStart__BackingField = (Action)Delegate.Combine(OffsetOutStart__BackingField, value);
		}
		remove
		{
			OffsetOutStart__BackingField = (Action)Delegate.Remove(OffsetOutStart__BackingField, value);
		}
	}

	public event Action OffsetOutComplete
	{
		add
		{
			OffsetOutComplete__BackingField = (Action)Delegate.Combine(OffsetOutComplete__BackingField, value);
		}
		remove
		{
			OffsetOutComplete__BackingField = (Action)Delegate.Remove(OffsetOutComplete__BackingField, value);
		}
	}

	public event Action AnimationComplete
	{
		add
		{
			AnimationComplete__BackingField = (Action)Delegate.Combine(AnimationComplete__BackingField, value);
		}
		remove
		{
			AnimationComplete__BackingField = (Action)Delegate.Remove(AnimationComplete__BackingField, value);
		}
	}

	private void Awake()
	{
		if (animator == null)
		{
			animator = GetComponent<Animator>();
		}
		if (animatorEventListener == null)
		{
			animatorEventListener = GetComponent<AnimatorEventListener>();
		}
		if (base.tag.Equals("Player"))
		{
			splitOffset = new Vector2(0.03f, 0.075f);
			fullSplitOffset = new Vector2(0.16f, 0.075f);
		}
		else
		{
			splitOffset = new Vector2(-0.03f, -0.075f);
			fullSplitOffset = new Vector2(-0.16f, -0.075f);
		}
		// Port-only: "fullscreen" pushes the split divider just past the corner of a portrait phone (line at 240 deg,
		// normal (0.5, 0.866)); on a wide screen the corner is further out, so push it proportionally further (9:16 reference).
		float aspect = (float)Screen.width / Screen.height;
		// The 15% margin clears the divider's thickness, which left a purple sliver in the corner (e.g. on VICTORY).
		if (aspect > 0.5625f)
		{
			fullSplitOffset *= (aspect * 0.5f + 0.866f) / (0.5625f * 0.5f + 0.866f) * 1.15f;
		}
	}

	private void Start()
	{
		ActionMeter actionMeter = ((!(base.tag == "Player")) ? battleController.enemyActionMeter : battleController.playerActionMeter);
		actionMeter.StatusEffectAdded += HandleStatusEffectUpdate;
		actionMeter.StatusEffectRemoved += HandleStatusEffectUpdate;
	}

	private void OnDestroy()
	{
		if (_character != null)
		{
			_character.DamageReceived -= HandleDamageReceived;
			_character.StatusEffectAdded -= HandleStatusEffectUpdate;
			_character.StatusEffectRemoved -= HandleStatusEffectUpdate;
			_character = null;
		}
		if (battleController != null)
		{
			ActionMeter actionMeter = ((!(base.tag == "Player")) ? battleController.enemyActionMeter : battleController.playerActionMeter);
			actionMeter.StatusEffectAdded -= HandleStatusEffectUpdate;
			actionMeter.StatusEffectRemoved -= HandleStatusEffectUpdate;
		}
		OffsetOutComplete__BackingField = null;
		AnimationComplete__BackingField = null;
		OffsetInComplete__BackingField = null;
		OffsetOutStart__BackingField = null;
		OffsetInStart__BackingField = null;
	}

	public void Play(string stateName, float normalizedTime = 0f)
	{
		Debug.Log("[PortCam] " + name + "/" + tag + " Play " + stateName + " has=" + animator.HasState(0, Animator.StringToHash("Base Layer." + stateName)) + " ctrl=" + (animator.runtimeAnimatorController ? animator.runtimeAnimatorController.name : "null") + " t=" + Time.time); // PORTDEBUG-TEMP
		if (animator.HasState(0, Animator.StringToHash("Base Layer." + stateName)))
		{
			animator.Play(stateName, 0, normalizedTime);
			_isPlaying = true;
		}
	}

	public void EnableCameras(bool enable = true)
	{
		Debug.Log("[PortCam] " + name + "/" + tag + " EnableCameras " + enable + " t=" + Time.time); // PORTDEBUG-TEMP
		camera.enabled = enable;
		if (fxCamera != null)
		{
			fxCamera.enabled = enable;
		}
		if (iconCamera != null)
		{
			iconCamera.enabled = enable;
		}
	}

	private void ShowAbstract(AnimationEvent evt)
	{
		camera.cullingMask &= ~(1 << LayerMask.NameToLayer("Default"));
		AbstractCamera.instance.Show(evt.objectReferenceParameter);
	}

	private void HideAbstract(AnimationEvent evt)
	{
		camera.cullingMask |= 1 << LayerMask.NameToLayer("Default");
		AbstractCamera.instance.Hide();
	}

	public void OffsetIn(AnimationEvent evt)
	{
		Debug.Log("[PortCam] " + name + "/" + tag + " OffsetIn " + evt.stringParameter + " " + evt.intParameter + " t=" + Time.time); // PORTDEBUG-TEMP
		isOffsetRunning = true;
		if (base.tag.Equals("Player"))
		{
			Character character = BattleController.instance.enemyCharacter.character;
			otherCharacterData = ((!(character != null)) ? null : character.characterDefinition);
			otherCamera = BattleController.instance.enemyBattleCamera;
			if (otherCharacterData != null)
			{
				otherCharacterPortraitOffset = otherCharacterData.topRightPortraitOffset;
			}
		}
		else
		{
			Character character2 = BattleController.instance.playerCharacter.character;
			otherCharacterData = ((!(character2 != null)) ? null : character2.characterDefinition);
			otherCamera = BattleController.instance.playerBattleCamera;
			if (otherCharacterData != null)
			{
				otherCharacterPortraitOffset = otherCharacterData.bottomLeftPortraitOffset;
			}
		}
		prevAngle = splitCameras.angle;
		prevMode = evt.stringParameter.ToLower();
		prevOtherCameraRotation = otherCamera.camera.transform.localRotation;
		float duration = (float)evt.intParameter / 60f;
		DOTween.Kill(offset);
		Sequence sequence = DOTween.Sequence().OnComplete(HandleOffsetInComplete);
		sequence.Append(offset.DOLocalMove(Vector3.zero, duration).SetEase(Ease.InOutSine));
		sequence.Insert(0f, offset.DOLocalRotate(Vector3.zero, duration).SetEase(Ease.InOutSine));
		if (prevMode.Equals("portrait"))
		{
			DOTween.Kill(otherCamera.offset);
			sequence.Insert(0f, DOTween.To(() => splitCameras.offset, delegate(Vector3 x)
			{
				splitCameras.offset = x;
			}, splitOffset, duration).SetEase(Ease.InOutSine));
			sequence.Insert(0f, DOTween.To(() => splitCameras.angle, delegate(float x)
			{
				splitCameras.angle = x;
			}, 240f, duration).SetEase(Ease.InOutSine));
			sequence.Insert(0f, otherCamera.offset.DOLocalMove(otherCharacterPortraitOffset, duration).SetEase(Ease.InOutSine));
		}
		else if (prevMode.Equals("fullscreen"))
		{
			sequence.Insert(0f, DOTween.To(() => splitCameras.offset, delegate(Vector3 x)
			{
				splitCameras.offset = x;
			}, fullSplitOffset, duration).SetEase(Ease.InOutSine));
			sequence.Insert(0f, DOTween.To(() => splitCameras.angle, delegate(float x)
			{
				splitCameras.angle = x;
			}, 240f, duration).SetEase(Ease.InOutSine));
			isFullscreen = true;
		}
		else if (prevMode.Equals("merge"))
		{
			DOTween.Kill(otherCamera.offset);
			splitCameras.SetMainCamera(camera);
			positionTween = otherCamera.offset.DOMove(camera.transform.position, duration).SetEase(Ease.InOutSine).SetUpdate(true);
			positionTween.OnUpdate(UpdatePosition);
			positionTween.OnComplete(OnTweenComplete);
			rotationTween = otherCamera.camera.transform.DORotate(camera.transform.rotation.eulerAngles, duration).SetEase(Ease.InOutSine).SetUpdate(true);
			rotationTween.OnUpdate(UpdateRotation);
			rotationTween.OnComplete(OnTweenComplete);
		}
		sequence.Play();
		OnOffsetInStart();
	}

	public void OffsetOut(AnimationEvent evt)
	{
		Debug.Log("[PortCam] " + name + "/" + tag + " OffsetOut " + evt.intParameter + " prevMode=" + prevMode + " t=" + Time.time); // PORTDEBUG-TEMP
		DOTween.Kill(offset);
		otherCamera.EnableCameras(true);
		Sequence sequence = DOTween.Sequence().OnComplete(HandleOffsetOutComplete);
		float duration = (float)evt.intParameter / 60f;
		sequence.Append(offset.DOLocalMove(targetOffsetPosition, duration).SetEase(Ease.InOutSine));
		sequence.Insert(0f, offset.DOLocalRotate(targetOffsetRotation, duration).SetEase(Ease.InOutSine));
		if (prevMode.Equals("portrait"))
		{
			DOTween.Kill(otherCamera.offset);
			sequence.Insert(0f, DOTween.To(() => splitCameras.offset, delegate(Vector3 x)
			{
				splitCameras.offset = x;
			}, Vector3.zero, duration).SetEase(Ease.InOutSine));
			sequence.Insert(0f, DOTween.To(() => splitCameras.angle, delegate(float x)
			{
				splitCameras.angle = x;
			}, prevAngle, duration).SetEase(Ease.InOutSine));
			sequence.Insert(0f, otherCamera.offset.DOLocalMove(otherCamera.targetOffsetPosition, duration).SetEase(Ease.InOutSine));
		}
		else if (prevMode.Equals("fullscreen"))
		{
			sequence.Insert(0f, DOTween.To(() => splitCameras.offset, delegate(Vector3 x)
			{
				splitCameras.offset = x;
			}, Vector3.zero, duration).SetEase(Ease.InOutSine));
			sequence.Insert(0f, DOTween.To(() => splitCameras.angle, delegate(float x)
			{
				splitCameras.angle = x;
			}, prevAngle, duration).SetEase(Ease.InOutSine));
			isFullscreen = false;
		}
		else if (prevMode.Equals("merge"))
		{
			DOTween.Kill(otherCamera.offset);
			otherCamera.offset.position = camera.transform.position;
			otherCamera.camera.transform.rotation = camera.transform.rotation;
			splitCameras.InstantSplit();
			positionTween = otherCamera.offset.DOLocalMove(otherCamera.targetOffsetPosition, duration).SetEase(Ease.InOutSine).SetUpdate(true);
			rotationTween = otherCamera.camera.transform.DOLocalRotate(prevOtherCameraRotation.eulerAngles, duration).SetEase(Ease.InOutSine).SetUpdate(true);
		}
		sequence.Play();
		OnOffsetOutStart();
	}

	private void UpdatePosition()
	{
		float num = positionTween.Duration() - positionTween.fullPosition;
		if (num == 0f)
		{
			positionTween.Complete();
			positionTween = null;
		}
		else
		{
			positionTween = positionTween.ChangeEndValue(camera.transform.position, num, true);
		}
	}

	private void UpdateRotation()
	{
		float num = rotationTween.Duration() - rotationTween.fullPosition;
		if (num == 0f)
		{
			rotationTween.Complete();
			rotationTween = null;
		}
		else
		{
			rotationTween = rotationTween.ChangeEndValue(camera.transform.rotation.eulerAngles, num, true);
		}
	}

	private void HandleDamageReceived(DamageResult damageResult)
	{
		if (!damageResult.isDodged && !_character.isDead && damageResult.impactType == ImpactType.Normal && damageResult.totalDamage > 0)
		{
			Play("hit");
		}
	}

	private void HandleStatusEffectUpdate(StatusEffect effect)
	{
		if (!isOffsetRunning)
		{
			DOTween.Kill(offset);
			offset.DOLocalMove(targetOffsetPosition, 1f).SetEase(Ease.InOutSine);
			offset.DOLocalRotate(targetOffsetRotation, 1f).SetEase(Ease.InOutSine);
		}
	}

	private void HandleOffsetInComplete()
	{
		otherCamera.EnableCameras(false);
		OnOffsetInComplete();
	}

	private void HandleOffsetOutComplete()
	{
		isOffsetRunning = false;
		OnOffsetOutComplete();
	}

	private void OnTweenComplete()
	{
		if (positionTween == null && rotationTween == null)
		{
			splitCameras.InstantMerge(true);
		}
	}

	protected void OnOffsetInStart()
	{
		if (OffsetInStart__BackingField != null)
		{
			OffsetInStart__BackingField();
		}
	}

	protected void OnOffsetInComplete()
	{
		if (OffsetInComplete__BackingField != null)
		{
			OffsetInComplete__BackingField();
		}
	}

	protected void OnOffsetOutStart()
	{
		if (OffsetOutStart__BackingField != null)
		{
			OffsetOutStart__BackingField();
		}
	}

	protected void OnOffsetOutComplete()
	{
		if (OffsetOutComplete__BackingField != null)
		{
			OffsetOutComplete__BackingField();
		}
	}

	protected void OnAnimationComplete()
	{
		if (AnimationComplete__BackingField != null)
		{
			AnimationComplete__BackingField();
		}
	}

	private void Complete(AnimationEvent evt)
	{
		Debug.Log("[PortCam] " + name + "/" + tag + " Complete t=" + Time.time); // PORTDEBUG-TEMP
		_isPlaying = false;
		OnAnimationComplete();
	}
}
