using System;
using System.Collections.Generic;

public class DFPKeyValues
{
	public List<int> timesPlayedThresholds;

	public List<int> timeSpentThresholds;

	public List<int> moneySpentThresholds;

	private string timespent;

	private string timesplayed;

	private string moneyspent;

	private int timespentOld;

	private DateTime startTime;

	private int timesplayedOld;

	private int moneyspentOld;

	private int moneyspentCurrent;

	private static DFPKeyValues instance;

	public static DFPKeyValues Instance
	{
		get
		{
			return null;
		}
	}

	public void LoadValues(DFPGameConfiguration gameConfig)
	{
	}

	public string getTimeSpent()
	{
		return null;
	}

	public string getTimesPlayed()
	{
		return null;
	}

	public string getMoneySpent()
	{
		return null;
	}

	public void loadTimeSpent()
	{
	}

	public void saveTimeSpent()
	{
	}

	public void loadTimesPlayed()
	{
	}

	public void saveTimesPlayed()
	{
	}

	public void loadMoneySpent()
	{
	}

	public void saveMoneySpent()
	{
	}
}
