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
		for (int i = blueFireTiers.Count - 1; i >= 0; i--)
		{
			if (blueFireTiers[i].minLevel <= level)
			{
				return blueFireTiers[i];
			}
		}
		return new TofuSettings.SpicyTofuTier(1);
	}
}
