using System.Runtime.InteropServices;

namespace TMPro
{
	[StructLayout((LayoutKind)0, Size = 12)]
	public struct TagAttribute
	{
		public int startIndex;

		public int length;

		public int hashCode;
	}
}
