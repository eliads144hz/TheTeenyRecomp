public class DamageResult
{
	public int damage;

	public int luckBonusDamage;

	public int classBonusDamage;

	public CharacterClass bonusClass;

	public bool isDodged;

	public ImpactType impactType;

	public bool isKillingBlow;

	public Character source;

	public Character target;

	public AbilityData abilityData;

	public bool isDirect;

	public bool isCounter;

	public int totalDamage
	{
		get
		{
			return damage + luckBonusDamage + classBonusDamage;
		}
	}

	public DamageResult(int damage, ImpactType impactType = ImpactType.Normal, bool isKillingBlow = true)
	{
		this.damage = damage;
		isDodged = false;
		this.impactType = impactType;
		source = null;
		target = null;
		classBonusDamage = 0;
		bonusClass = CharacterClass.None;
		isDirect = true;
		isCounter = false;
		this.isKillingBlow = isKillingBlow;
	}

	public DamageResult(Character source, Character target)
	{
		this.source = source;
		this.target = target;
		damage = 0;
		isDodged = false;
		classBonusDamage = 0;
		bonusClass = CharacterClass.None;
		isCounter = false;
		impactType = ImpactType.Normal;
		isKillingBlow = true;
		isDirect = true;
	}

	public DamageResult(int damage, int classBonusDamage, CharacterClass characterClass, Character source = null, Character target = null)
	{
		this.damage = damage;
		this.classBonusDamage = classBonusDamage;
		bonusClass = characterClass;
		isDodged = false;
		this.source = source;
		this.target = target;
		isDirect = true;
		isCounter = false;
		impactType = ImpactType.Normal;
		isKillingBlow = true;
	}
}
