using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

[Serializable]
public class TofuSettings
{
	[Serializable]
	[StructLayout((LayoutKind)0, Size = 8)]
	public struct SpicyTofuTier
	{
		public int minLevel;

		public int bonus;

		public SpicyTofuTier(int bonus)
		{
			minLevel = 1;
			this.bonus = bonus;
		}
	}

	public int healMin;

	public float healPercent;

	public List<SpicyTofuTier> spicyTiers;

	public SpicyTofuTier GetSpicyTofuTier(int level)
	{
		for (int i = spicyTiers.Count - 1; i >= 0; i--)
		{
			if (spicyTiers[i].minLevel <= level)
			{
				return spicyTiers[i];
			}
		}
		SpicyTofuTier result = default(SpicyTofuTier);
		result.minLevel = 1;
		result.bonus = 1;
		return result;
	}
}
