using UnityEngine;

public class Roll
{
	private int _rolls = 1;

	private int _faces = 6;

	private int _modifier;

	public Roll(int rolls = 1, int faces = 6, int modifier = 0)
	{
		_rolls = rolls;
		_faces = faces;
		_modifier = modifier;
	}

	public int RollDie()
	{
		int total = 0;
		for (int i = 0; i < _rolls; i++)
		{
			total += Random.Range(1, _faces + 1);
		}
		total += _modifier;
		if (total < 0)
		{
			total = 0;
		}
		return total;
	}

	public static int QuickRoll(int rolls, int faces, int modifier = 0)
	{
		int total = 0;
		for (; rolls > 0; rolls--)
		{
			total += Random.Range(1, faces + 1);
		}
		total += modifier;
		if (total < 0)
		{
			total = 0;
		}
		return total;
	}
}
