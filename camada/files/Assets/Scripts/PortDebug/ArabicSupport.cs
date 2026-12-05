namespace ArabicSupport
{
	// shortcut: the exported ArabicSupport.dll targets .NET 4 and Unity 2017's compiler cannot load it.
	// The game ships no Arabic language file, so text passes through unchanged; port the real fixer
	// (ArabicSupport.dll in the APK) if an Arabic sheet is ever added.
	public static class ArabicFixer
	{
		public static string Fix(string str, bool showTashkeel, bool useHinduNumbers)
		{
			return str;
		}
	}
}
