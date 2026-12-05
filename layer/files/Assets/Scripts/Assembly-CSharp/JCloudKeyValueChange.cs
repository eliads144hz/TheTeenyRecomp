using System.Runtime.InteropServices;

[StructLayout((LayoutKind)0, Size = 40)]
public struct JCloudKeyValueChange
{
	public string Key;

	public JCloudDataValueType OldValueType;

	public object OldValue;

	public JCloudDataValueType NewValueType;

	public object NewValue;
}
