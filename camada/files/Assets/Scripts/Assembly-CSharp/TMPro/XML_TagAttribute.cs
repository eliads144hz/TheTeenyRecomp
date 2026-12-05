using System.Runtime.InteropServices;

namespace TMPro
{
	[StructLayout((LayoutKind)0, Size = 20)]
	public struct XML_TagAttribute
	{
		public int nameHashCode;

		public TagType valueType;

		public int valueStartIndex;

		public int valueLength;

		public int valueHashCode;
	}
}
