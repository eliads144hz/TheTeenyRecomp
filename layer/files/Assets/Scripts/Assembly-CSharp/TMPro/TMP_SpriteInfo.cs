using System.Runtime.InteropServices;

namespace TMPro
{
	[StructLayout((LayoutKind)0, Size = 12)]
	public struct TMP_SpriteInfo
	{
		public int spriteIndex;

		public int characterIndex;

		public int vertexIndex;
	}
}
