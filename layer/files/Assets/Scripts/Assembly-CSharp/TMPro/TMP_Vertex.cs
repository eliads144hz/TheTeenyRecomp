using System.Runtime.InteropServices;
using UnityEngine;

namespace TMPro
{
	[StructLayout((LayoutKind)0, Size = 40)]
	public struct TMP_Vertex
	{
		public Vector3 position;

		public Vector2 uv;

		public Vector2 uv2;

		public Vector2 uv4;

		public Color32 color;
	}
}
