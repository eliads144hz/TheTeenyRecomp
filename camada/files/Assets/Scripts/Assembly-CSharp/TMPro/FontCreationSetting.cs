using System;
using System.Runtime.InteropServices;

namespace TMPro
{
	[Serializable]
	[StructLayout((LayoutKind)0, Size = 56)]
	public struct FontCreationSetting
	{
		public string fontSourcePath;

		public int fontSizingMode;

		public int fontSize;

		public int fontPadding;

		public int fontPackingMode;

		public int fontAtlasWidth;

		public int fontAtlasHeight;

		public int fontCharacterSet;

		public int fontStyle;

		public float fontStlyeModifier;

		public int fontRenderMode;

		public bool fontKerning;
	}
}
