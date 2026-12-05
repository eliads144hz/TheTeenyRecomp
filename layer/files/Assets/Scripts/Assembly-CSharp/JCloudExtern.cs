using System;
using System.Runtime.InteropServices;

public class JCloudExtern
{
	[StructLayout((LayoutKind)0, Size = 48)]
	public struct JCloudDocumentVersionsInternal
	{
		public IntPtr versionsHash;

		public IntPtr versionsUniqueIdentifiers;

		public IntPtr versionsUniqueIdentifiersLengthes;

		public IntPtr versionsModificationDates;

		public IntPtr versionsIsCurrent;

		public int versionsCount;
	}
}
