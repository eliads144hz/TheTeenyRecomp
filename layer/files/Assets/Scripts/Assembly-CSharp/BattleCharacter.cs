using System;
using DG.Tweening;
using UnityEngine;

public class BattleCharacter : MonoBehaviour, IPoolable
{
	private Action Transformed__BackingField;

	private Action DeathCompleted__BackingField;

	public Transform model;

	public Animator animator;

	public AnimatorEventListener animatorEventListener;

	public Animator faceAnimator;

	public AnimatorEventListener faceAnimatorEventListener;

	public Animator extrasAnimator;

	public AnimatorEventListener extrasAnimatorEventListener;

	public Transform top;

	public Transform center;

	public Transform tofuAnchor;

	private Character _character;

	private Material _sharedMat;

	private Material _sharedFaceMat;

	[SerializeField]
	private RuntimeAnimatorController _cameraController;

	[SerializeField]
	private Avatar _cameraAvatar;

	private float _dizzyWeight;

	private float _dancingWeight;

	private float _straightLookWeight;

	private float _cuteWeight;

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
					_character.HealReceived -= HandleHealReceived;
					_character.BuffReceived -= HandleBuffReceived;
					_character.Transformed -= HandleTransformed;
				}
				_character = value;
				if (value != null)
				{
					value.DamageReceived += HandleDamageReceived;
					_character.HealReceived += HandleHealReceived;
					_character.BuffReceived += HandleBuffReceived;
					_character.Transformed += HandleTransformed;
				}
			}
		}
	}

	public CharacterDefinition characterDefinition
	{
		get
		{
			if (_character == null)
			{
				return null;
			}
			return _character.characterDefinition;
		}
	}

	public Material sharedMat
	{
		get
		{
			return _sharedMat;
		}
	}

	public Material sharedFaceMat
	{
		get
		{
			return _sharedFaceMat;
		}
	}

	public RuntimeAnimatorController cameraController
	{
		get
		{
			return _cameraController;
		}
	}

	public Avatar cameraAvatar
	{
		get
		{
			return _cameraAvatar;
		}
	}

	public float dizzyWeight
	{
		get
		{
			return _dizzyWeight;
		}
		set
		{
			if (_dizzyWeight != value)
			{
				_dizzyWeight = value;
				SetAnimationLayerWeights("Dizzy", value);
			}
		}
	}

	public float dancingWeight
	{
		get
		{
			return _dancingWeight;
		}
		set
		{
			if (_dancingWeight != value)
			{
				_dancingWeight = value;
				SetAnimationLayerWeights("Dancing", value);
			}
		}
	}

	public float straightLookWeight
	{
		get
		{
			return _straightLookWeight;
		}
		set
		{
			if (_straightLookWeight != value)
			{
				_straightLookWeight = value;
				SetAnimationLayerWeights("Straight Look", value);
			}
		}
	}

	public float cuteWeight
	{
		get
		{
			return _cuteWeight;
		}
		set
		{
			if (_cuteWeight != value)
			{
				_cuteWeight = value;
				SetAnimationLayerWeights("Cute", value);
			}
		}
	}

	public event Action Transformed
	{
		add
		{
			Transformed__BackingField = (Action)Delegate.Combine(Transformed__BackingField, value);
		}
		remove
		{
			Transformed__BackingField = (Action)Delegate.Remove(Transformed__BackingField, value);
		}
	}

	public event Action DeathCompleted
	{
		add
		{
			DeathCompleted__BackingField = (Action)Delegate.Combine(DeathCompleted__BackingField, value);
		}
		remove
		{
			DeathCompleted__BackingField = (Action)Delegate.Remove(DeathCompleted__BackingField, value);
		}
	}

	private void Awake()
	{
		if (animatorEventListener == null)
		{
			animatorEventListener = animator.GetComponent<AnimatorEventListener>();
		}
		if (faceAnimatorEventListener == null && faceAnimator != null)
		{
			faceAnimatorEventListener = faceAnimator.GetComponent<AnimatorEventListener>();
		}
		if (extrasAnimatorEventListener == null)
		{
			extrasAnimatorEventListener = extrasAnimator.GetComponent<AnimatorEventListener>();
		}
		if (tofuAnchor == null)
		{
			model.Find("Model_Master_jnt/Model_C_COM_jnt");
		}
		SkinnedMeshRenderer[] componentsInChildren = GetComponentsInChildren<SkinnedMeshRenderer>(true);
		_sharedMat = new Material(componentsInChildren[0].sharedMaterial);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].material = _sharedMat;
		}
		if (!(faceAnimator != null))
		{
			return;
		}
		MeshRenderer[] componentsInChildren2 = faceAnimator.GetComponentsInChildren<MeshRenderer>(true);
		if (componentsInChildren2.Length > 0)
		{
			_sharedFaceMat = new Material(componentsInChildren2[0].sharedMaterial);
			for (int j = 0; j < componentsInChildren2.Length; j++)
			{
				componentsInChildren2[j].material = _sharedFaceMat;
			}
		}
	}

	private void OnEnable()
	{
		animatorEventListener.EventTriggered += HandleAnimatorEventTriggered;
	}

	private void OnDisable()
	{
		animatorEventListener.EventTriggered -= HandleAnimatorEventTriggered;
	}

	private void OnDestroy()
	{
		UnityEngine.Object.Destroy(_sharedMat);
		if (_sharedFaceMat != null)
		{
			UnityEngine.Object.Destroy(_sharedFaceMat);
		}
		if (_character != null)
		{
			_character.DamageReceived -= HandleDamageReceived;
			_character.HealReceived -= HandleHealReceived;
			_character.BuffReceived -= HandleBuffReceived;
			_character.Transformed -= HandleTransformed;
			_character = null;
		}
	}

	public bool Play(string stateName, float normalizedTime = 0f)
	{
		if (animator.HasState(0, Animator.StringToHash("Base Layer." + stateName)))
		{
			animator.Play(stateName, 0, normalizedTime);
			if (faceAnimator != null)
			{
				faceAnimator.Play(stateName, 0, normalizedTime);
			}
			if (extrasAnimator != null)
			{
				extrasAnimator.Play(stateName, 0, normalizedTime);
			}
			return true;
		}
		return false;
	}

	public void PlayHit()
	{
		Play("hit");
		DOTween.Kill(_sharedMat);
		_sharedMat.SetColor("_TintColor", Color.white);
		_sharedMat.DOFade(0f, "_TintColor", 0.4f).SetEase(Ease.InSine);
		if (_sharedFaceMat != null)
		{
			DOTween.Kill(_sharedFaceMat);
			_sharedFaceMat.SetColor("_TintColor", Color.white);
			_sharedFaceMat.DOFade(0f, "_TintColor", 0.4f).SetEase(Ease.InSine);
		}
		GameObject objectFromResource = ObjectPool.GetObjectFromResource("Prefabs/FX/Hit_ParticleSystem", Vector3.zero, true);
		objectFromResource.transform.position = new Vector3(top.position.x, top.position.y * 0.5f, top.position.z);
		objectFromResource.transform.localRotation = Quaternion.Euler(0f, (!(base.transform.localScale.z < 0f)) ? 0f : 180f, 0f);
	}

	public void PlaySmallHit()
	{
		Play("hit small");
		DOTween.Kill(_sharedMat);
		_sharedMat.SetColor("_TintColor", Color.white);
		_sharedMat.DOFade(0f, "_TintColor", 0.4f).SetEase(Ease.InSine);
		if (_sharedFaceMat != null)
		{
			DOTween.Kill(_sharedFaceMat);
			_sharedFaceMat.SetColor("_TintColor", Color.white);
			_sharedFaceMat.DOFade(0f, "_TintColor", 0.4f).SetEase(Ease.InSine);
		}
		GameObject objectFromResource = ObjectPool.GetObjectFromResource("Prefabs/FX/SmallHit_ParticleSystem", Vector3.zero, true);
		objectFromResource.transform.position = new Vector3(top.position.x, top.position.y * 0.5f, top.position.z);
		objectFromResource.transform.localRotation = Quaternion.Euler(0f, (!(base.transform.localScale.z < 0f)) ? 0f : 180f, 0f);
	}

	public void PlayDeath()
	{
		Play("death");
		DOTween.Kill(_sharedMat);
		_sharedMat.SetColor("_TintColor", Color.white);
		if (_sharedFaceMat != null)
		{
			DOTween.Kill(_sharedFaceMat);
			_sharedFaceMat.SetColor("_TintColor", Color.white);
		}
		GameObject objectFromResource = ObjectPool.GetObjectFromResource("Prefabs/FX/Hit_ParticleSystem", Vector3.zero, true);
		objectFromResource.transform.position = new Vector3(top.position.x, top.position.y * 0.5f, top.position.z);
		objectFromResource.transform.localRotation = Quaternion.Euler(0f, (!(base.transform.localScale.z < 0f)) ? 0f : 180f, 0f);
		if (DOTween.IsTweening("deathTime"))
		{
			DOTween.Kill("deathTime");
		}
		Time.timeScale = 0.25f;
		DOTween.To(() => Time.timeScale, delegate(float x)
		{
			Time.timeScale = x;
		}, 1f, 0.5f).SetDelay(1f).SetEase(Ease.InSine)
			.SetUpdate(true)
			.SetId("deathTime");
	}

	private void SetAnimationLayerWeights(string layerName, float weight)
	{
		weight = Mathf.Clamp01(weight);
		int layerIndex = animator.GetLayerIndex(layerName);
		if (layerIndex != -1)
		{
			animator.SetLayerWeight(layerIndex, weight);
			if (faceAnimator != null)
			{
				faceAnimator.SetLayerWeight(layerIndex, Mathf.RoundToInt(weight));
			}
			if (extrasAnimator != null)
			{
				extrasAnimator.SetLayerWeight(layerIndex, weight);
			}
		}
	}

	public void SetFloatParameter(string paramName, float value)
	{
		animator.SetFloat(paramName, value);
		if (faceAnimator != null)
		{
			faceAnimator.SetFloat(paramName, value);
		}
		if (extrasAnimator != null)
		{
			extrasAnimator.SetFloat(paramName, value);
		}
	}

	private void HandleAnimatorEventTriggered(AnimationEvent evt)
	{
		string stringParameter = evt.stringParameter;
		if (stringParameter == null || !(stringParameter == "deathComplete"))
		{
			return;
		}
		animator.gameObject.SetActive(false);
		if (faceAnimator != null)
		{
			faceAnimator.gameObject.SetActive(false);
		}
		if (extrasAnimator != null)
		{
			extrasAnimator.gameObject.SetActive(false);
		}
		GameObject objectFromResource = ObjectPool.GetObjectFromResource("Prefabs/FX/HitDeath_ParticleSystem", Vector3.zero, true);
		objectFromResource.transform.position = new Vector3(top.position.x, top.position.y * 0.5f, top.position.z);
		objectFromResource.transform.localRotation = Quaternion.Euler(0f, (!(base.transform.localScale.z < 0f)) ? 0f : 180f, 0f);
		GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_battle_death", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		if (_character.characterDefinition.sounds.deathSounds.soundPaths.Count > 0 && UnityEngine.Random.value < _character.characterDefinition.sounds.deathSounds.probability)
		{
			GFAudioManager.instance.PlayClipFromResources(_character.characterDefinition.sounds.deathSounds.GetRandomSound(), GFAudioManager.VOICEOVER_GROUP, string.Empty, 1f, 0f, false, false);
		}
		OnDeathCompleted();
	}

	private void HandleDamageReceived(DamageResult damageResult)
	{
		if (damageResult.isDodged)
		{
			ObjectPool.GetObjectFromResource("Prefabs/GUI/Battle/Dodge_Text", BattleDisplayManager.instance.GetPositionInGUICamera(this, false), true);
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_battle_dodge", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
			return;
		}
		BattleDisplayManager.instance.ShowDamageResult(damageResult, this);
		if (damageResult.luckBonusDamage > 0)
		{
			ObjectPool.GetObjectFromResource("Prefabs/FX/LuckyDuck_Particle", top.position - new Vector3(0f, top.position.y * 0.5f, 0f), true);
		}
		if (damageResult.impactType != ImpactType.None)
		{
			if (damageResult.abilityData != null && !string.IsNullOrEmpty(damageResult.abilityData.hitSoundPath))
			{
				GFAudioManager.instance.PlayClipFromResources(damageResult.abilityData.hitSoundPath, GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
			}
			else
			{
				GFAudioManager.instance.PlayClipFromResources("Audio/SFX/sfx_battle_charhurt", GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
			}
		}
		if (_character.isDead && damageResult.isKillingBlow)
		{
			PlayDeath();
		}
		else
		{
			if (damageResult.totalDamage <= 0)
			{
				return;
			}
			if (damageResult.impactType == ImpactType.Normal)
			{
				PlayHit();
			}
			else
			{
				if (damageResult.impactType != ImpactType.Small)
				{
					return;
				}
				PlaySmallHit();
			}
			if (_character.characterDefinition.sounds.hurtSounds.soundPaths.Count > 0 && UnityEngine.Random.value < _character.characterDefinition.sounds.hurtSounds.probability)
			{
				GFAudioManager.instance.PlayClipFromResources(_character.characterDefinition.sounds.hurtSounds.GetRandomSound(), GFAudioManager.VOICEOVER_GROUP, string.Empty, 1f, 0f, false, false);
			}
		}
	}

	private void HandleHealReceived(HealResult healResult)
	{
		BattleDisplayManager.instance.ShowHealResult(healResult, this);
	}

	private void HandleBuffReceived(BuffResult buffResult)
	{
		BattleDisplayManager.instance.ShowBuffResult(buffResult, this);
	}

	private void HandleTransformed()
	{
		if (Transformed__BackingField != null)
		{
			Transformed__BackingField();
		}
	}

	protected void OnDeathCompleted()
	{
		if (DeathCompleted__BackingField != null)
		{
			DeathCompleted__BackingField();
		}
	}

	public void ResetObject()
	{
		base.transform.localScale = Vector3.one;
		base.transform.localPosition = Vector3.zero;
		animator.gameObject.SetActive(true);
		if (faceAnimator != null)
		{
			faceAnimator.gameObject.SetActive(true);
		}
		if (extrasAnimator != null)
		{
			extrasAnimator.gameObject.SetActive(true);
		}
		_sharedMat.SetColor("_TintColor", new Color(1f, 1f, 1f, 0f));
		if (_sharedFaceMat != null)
		{
			_sharedFaceMat.SetColor("_TintColor", new Color(1f, 1f, 1f, 0f));
		}
		if (_character != null)
		{
			_character.DamageReceived -= HandleDamageReceived;
			_character = null;
		}
		dancingWeight = 0f;
		dizzyWeight = 0f;
		straightLookWeight = 0f;
		cuteWeight = 0f;
	}
}
