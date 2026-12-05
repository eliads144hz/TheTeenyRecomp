using System.Collections.Generic;
using UnityEngine;

public class StatusEffectManager : MonoBehaviour
{
	private List<StatusEffect> _allStatusEffects = new List<StatusEffect>();

	private static StatusEffectManager _instance;

	public static StatusEffectManager instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new GameObject("StatusEffectManager").AddComponent<StatusEffectManager>();
			}
			return _instance;
		}
	}

	private void Awake()
	{
		if (_instance != null && _instance != this)
		{
			Object.Destroy(base.gameObject);
			return;
		}
		_instance = this;
	}

	private void OnDestroy()
	{
		if (_instance != null && _instance == this)
		{
			_instance = null;
		}
	}

	private void Update()
	{
		int num = _allStatusEffects.Count;
		while (--num >= 0)
		{
			if (num < _allStatusEffects.Count)
			{
				_allStatusEffects[num].Update();
			}
		}
	}

	public void AddCharacterStatusEffect(Character character, StatusEffect effect)
	{
		if (!effect.isStackable)
		{
			StatusEffect statusEffect = character.statusEffects.Find((StatusEffect obj) => obj.GetType() == effect.GetType());
			if (statusEffect != null)
			{
				if (effect.isResettable)
				{
					statusEffect.Reset();
					return;
				}
				statusEffect.Remove();
			}
		}
		effect.Removed += HandleStatusEffectRemoved;
		_allStatusEffects.Add(effect);
		character.AddStatusEffect(effect);
		effect.Init();
	}

	public void AddActionMeterStatusEffect(ActionMeter meter, StatusEffect effect)
	{
		if (!effect.isStackable)
		{
			StatusEffect statusEffect = meter.statusEffects.Find((StatusEffect obj) => obj.GetType() == effect.GetType());
			if (statusEffect != null)
			{
				if (effect.isResettable)
				{
					statusEffect.Reset();
					return;
				}
				statusEffect.Remove();
			}
		}
		effect.Removed += HandleStatusEffectRemoved;
		_allStatusEffects.Add(effect);
		meter.AddStatusEffect(effect);
		effect.Init();
	}

	public bool CharacterHasAbilityBlockerOnButton(Character character, AbilityButton button)
	{
		if (character != null)
		{
			for (int i = 0; i < character.statusEffects.Count; i++)
			{
				CharacterAbilityBlocker characterAbilityBlocker = character.statusEffects[i] as CharacterAbilityBlocker;
				if (characterAbilityBlocker != null && characterAbilityBlocker.button == button)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool MeterHasAbilityBlockerOnButton(ActionMeter meter, AbilityButton button)
	{
		if (meter != null)
		{
			for (int i = 0; i < meter.statusEffects.Count; i++)
			{
				AbilityBlocker abilityBlocker = meter.statusEffects[i] as AbilityBlocker;
				if (abilityBlocker != null && abilityBlocker.button == button)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void HandleStatusEffectRemoved(StatusEffect effect)
	{
		effect.Removed -= HandleStatusEffectRemoved;
		_allStatusEffects.Remove(effect);
	}
}
