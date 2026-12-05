public class CityRewardData
{
	public int coinAmount;

	public int characterUID = -1;

	public int characterLvl = -1;

	public int chipUID = -1;

	public bool blindBox;

	public bool goldBox;

	public CityRewardData(int coin, int character, int charLvl, int chip, bool isBlindBox = false, bool isGoldBox = false)
	{
		coinAmount = coin;
		characterUID = character;
		characterLvl = charLvl;
		chipUID = chip;
		goldBox = isGoldBox;
		blindBox = isBlindBox;
	}
}
