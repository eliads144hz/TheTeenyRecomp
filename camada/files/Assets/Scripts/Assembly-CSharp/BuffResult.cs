public class BuffResult
{
	public CharacterStatType statType;

	public int amount;

	public float modifier;

	public Character source;

	public Character target;

	public bool display;

	public string statTypeKey;

	public bool isBonus { get; private set; }

	public BuffResult(CharacterStatType statType, int amount, Character source = null, Character target = null, bool display = true)
	{
		this.statType = statType;
		this.amount = amount;
		this.source = source;
		this.target = target;
		this.display = display;
		statTypeKey = GetStatTypeKey(statType);
		isBonus = true;
	}

	public BuffResult(float modifier, CharacterStatType statType, Character source = null, Character target = null, bool display = true)
	{
		this.statType = statType;
		this.modifier = modifier;
		this.source = source;
		this.target = target;
		this.display = display;
		statTypeKey = GetStatTypeKey(statType);
		isBonus = false;
	}

	// The binary inlines this switch into both constructors; stat types above 4 leave the key null.
	private static string GetStatTypeKey(CharacterStatType statType)
	{
		switch ((int)statType)
		{
		case 1:
			return "POWER";
		case 3:
			return "LUCK";
		case 4:
			return "DODGE";
		case 0:
		case 2:
			return string.Empty;
		default:
			return null;
		}
	}
}
