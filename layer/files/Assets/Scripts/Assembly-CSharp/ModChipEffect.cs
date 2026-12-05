using System;

[Serializable]
public class ModChipEffect
{
	public ModChipEffectTriggerType triggerType;

	public ModChipEffectType effectType;

	public float probability;

	public CharacterStatType statType;

	public ActionMeterEffect actionMeterEffect;

	public StatusEffectName statusEffect;

	public TargetType targetType;

	public int intValue;

	public float floatValue;

	public StatusEffectData statusEffectData;

	public int effectOrderIntVal;

	public int effectOrderFloatVal;
}
