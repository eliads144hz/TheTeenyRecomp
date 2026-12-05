using System.Runtime.InteropServices;

[StructLayout((LayoutKind)0, Size = 16)]
public struct JCloudDocumentExternalChange
{
	public string path;

	public JCloudDocumentChangeType change;
}
