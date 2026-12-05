using System;
using System.Collections.Generic;

[Serializable]
public class DFPGameConfiguration
{
	public string GameName;

	public string PropertyName;

	public string SchemeName;

	public string AdUnitId;

	public string Promo;

	public string PackageName;

	public List<int> TimesPlayedThresholds;

	public List<int> TimeSpentThresholds;

	public List<int> MoneySpentThresholds;

	public List<DFPKeyValue> KeyValuePairs;

	public DFPGameConfiguration()
	{
	}

	public DFPGameConfiguration(DFPGameConfiguration config)
	{
	}
}
