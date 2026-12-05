using System;
using System.Collections.Generic;

// Generic bodies have no pseudo-C (shared generic code); written from the method names. The static Random is from the binary.
public static class ListExtensions
{
	private static Random rng = new Random();

	public static T Pop<T>(this List<T> list)
	{
		T item = list[list.Count - 1];
		list.RemoveAt(list.Count - 1);
		return item;
	}

	public static T Shift<T>(this List<T> list)
	{
		T item = list[0];
		list.RemoveAt(0);
		return item;
	}

	public static List<T> ShiftAll<T>(this List<T> list)
	{
		List<T> all = new List<T>(list);
		list.Clear();
		return all;
	}

	public static int Unshift<T>(this List<T> list, T element)
	{
		list.Insert(0, element);
		return list.Count;
	}

	public static List<T> Concat<T>(this List<T> list, List<T> otherList)
	{
		List<T> result = new List<T>(list);
		result.AddRange(otherList);
		return result;
	}

	public static T GetFirstItem<T>(this List<T> list)
	{
		return list[0];
	}

	public static T GetLastItem<T>(this List<T> list)
	{
		return list[list.Count - 1];
	}

	public static T GetRandomItem<T>(this List<T> list)
	{
		if (list.Count == 0) // empty list gives default: AbilityScript heal VO null-checks the result (self-heal leaves no other healed figure)
		{
			return default(T);
		}
		return list[rng.Next(list.Count)];
	}

	public static void Shuffle<T>(this IList<T> list)
	{
		for (int n = list.Count - 1; n > 0; n--)
		{
			int k = rng.Next(n + 1);
			T value = list[k];
			list[k] = list[n];
			list[n] = value;
		}
	}
}
