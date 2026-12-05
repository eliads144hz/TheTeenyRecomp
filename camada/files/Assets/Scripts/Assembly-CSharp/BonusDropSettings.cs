using System;
using System.Collections.Generic;

[Serializable]
public class BonusDropSettings
{
	public int heartHealMin;

	public float heartHealPercent;

	public List<TofuSettings.SpicyTofuTier> blueFireTiers;

	public TofuSettings.SpicyTofuTier GetBlueFireTier(int level)
	{
		return default(TofuSettings.SpicyTofuTier);
	}
}
