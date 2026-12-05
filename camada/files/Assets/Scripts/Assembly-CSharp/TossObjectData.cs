using System;

[Serializable]
public class TossObjectData
{
	public string path = string.Empty;

	public int damage = 3;

	public int weight = 50;

	public TossObjectData()
	{
	}

	public TossObjectData(string path)
	{
		this.path = path;
	}

	public TossObjectData(string path, int damage, int weight)
	{
		this.path = path;
		this.damage = damage;
		this.weight = weight;
	}
}
