using UnityEngine;

[RequireComponent(typeof(AbilityButton))]
public class AbilityButtonShinyEffect : MonoBehaviour
{
	[SerializeField]
	private AbilityButton button;

	private Character _character;

	private AbilityData _abilityData;

	private bool isPrepared;

	private void Awake()
	{
		if (button == null)
		{
			button = GetComponent<AbilityButton>();
		}
	}

	private void Reset()
	{
		button = GetComponent<AbilityButton>();
	}

	private void OnDestroy()
	{
		if (_character != null && _abilityData != null)
		{
			Unprepare();
		}
		_abilityData = null;
		_character = null;
	}

	public void Init(Character character, AbilityData abilityData)
	{
		if (_character == character && abilityData == _abilityData)
		{
			return;
		}
		if (isPrepared)
		{
			Unprepare();
		}
		_character = character;
		_abilityData = abilityData;
		if (character != null && abilityData != null)
		{
			Prepare();
		}
	}

	private void Prepare()
	{
		if (!isPrepared)
		{
			if (_abilityData.shinyEffect.triggerType == AbilityShinyEffectTriggerType.OnHit && _abilityData.type == AbilityType.Attack)
			{
				_character.DamageDealt += HandleDamageDealt;
			}
			isPrepared = true;
		}
	}

	private void Unprepare()
	{
		if (isPrepared)
		{
			if (_abilityData.shinyEffect.triggerType == AbilityShinyEffectTriggerType.OnHit && _abilityData.type == AbilityType.Attack)
			{
				_character.DamageDealt -= HandleDamageDealt;
			}
			isPrepared = false;
		}
	}

	private void ProcessEffect(Character target)
	{
		// Port-only: the arm64 body is a single branch to the IL2CPP NullReferenceException thrower (the compiler
		// proved a null dereference); left empty instead of throwing inside Character.DamageDealt.
	}

	private void HandleDamageDealt(DamageResult damageResult)
	{
		if (!damageResult.isDodged)
		{
			ProcessEffect(damageResult.target);
		}
	}
}
