using System;
using System.Collections.Generic;

[Serializable]
public class CharacterRewardData
{
	public int characterUID;

	public int characterLvl;

	public bool blindBox;

	public bool goldBox;

	public List<BlindBoxShopFigure> blindBoxShopFigures = new List<BlindBoxShopFigure>();
}
