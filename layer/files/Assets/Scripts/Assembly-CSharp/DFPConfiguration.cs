using System;
using System.Collections.Generic;

[Serializable]
public class DFPConfiguration
{
	public static readonly int UNLIMITED_APPS;

	public int Version;

	public List<DFPGameConfiguration> GameConfigs;

	public int MaxInstalledApps;

	public DFPGameConfiguration GetGameConfigByName(string name)
	{
		return null;
	}

	public List<string> GetGameSchemes()
	{
		return null;
	}

	public List<string> GetPackages()
	{
		return null;
	}

	public List<string> GetSchemeNamesFromAndroidPackages(List<string> packageList)
	{
		return null;
	}
}
