namespace DG.Tweening
{
	// DOTween.dll looks this class up by reflection at startup and logs "Couldn't load Modules system" when it is missing
	// (the original game lacked it too). The port needs no extra modules, so Init is empty.
	public static class DOTweenModuleUtils
	{
		public static void Init()
		{
		}
	}
}
