namespace TMPro
{
	public static class TMP_Compatibility
	{
		public enum AnchorPositions
		{
			TopLeft = 0,
			Top = 1,
			TopRight = 2,
			Left = 3,
			Center = 4,
			Right = 5,
			BottomLeft = 6,
			Bottom = 7,
			BottomRight = 8,
			BaseLine = 9,
			None = 10
		}

		public static TextAlignmentOptions ConvertTextAlignmentEnumValues(TextAlignmentOptions oldValue)
		{
			switch ((int)oldValue)
			{
			case 0:
				return (TextAlignmentOptions)257;
			case 1:
				return (TextAlignmentOptions)258;
			case 2:
				return (TextAlignmentOptions)260;
			case 3:
				return (TextAlignmentOptions)264;
			case 4:
				return (TextAlignmentOptions)513;
			case 5:
				return (TextAlignmentOptions)514;
			case 6:
				return (TextAlignmentOptions)516;
			case 7:
				return (TextAlignmentOptions)520;
			case 8:
				return (TextAlignmentOptions)1025;
			case 9:
				return (TextAlignmentOptions)1026;
			case 10:
				return (TextAlignmentOptions)1028;
			case 11:
				return (TextAlignmentOptions)1032;
			case 12:
				return (TextAlignmentOptions)2049;
			case 13:
				return (TextAlignmentOptions)2050;
			case 14:
				return (TextAlignmentOptions)2052;
			case 15:
				return (TextAlignmentOptions)2056;
			case 16:
				return (TextAlignmentOptions)4097;
			case 17:
				return (TextAlignmentOptions)4098;
			case 18:
				return (TextAlignmentOptions)4100;
			case 19:
				return (TextAlignmentOptions)4104;
			case 20:
				return (TextAlignmentOptions)8193;
			case 21:
				return (TextAlignmentOptions)8194;
			case 22:
				return (TextAlignmentOptions)8196;
			case 23:
				return (TextAlignmentOptions)8200;
			default:
				return TextAlignmentOptions.TopLeft;
			}
		}
	}
}
