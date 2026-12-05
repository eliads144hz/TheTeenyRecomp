using System.Runtime.InteropServices;

namespace TMPro
{
	[StructLayout((LayoutKind)0, Size = 8)]
	public struct CaretInfo
	{
		public int index;

		public CaretPosition position;

		public CaretInfo(int index, CaretPosition position)
		{
			this.index = index;
			this.position = position;
		}
	}
}
