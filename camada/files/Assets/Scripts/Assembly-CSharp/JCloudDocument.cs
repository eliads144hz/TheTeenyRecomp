using System.Collections;
using System.Diagnostics;
using UnityEngine;

public class JCloudDocument : MonoBehaviour
{
	public delegate void CloudDocumentExternalChangesCallbackFunction(JCloudDocumentExternalChange[] changes);

	private static CloudDocumentExternalChangesCallbackFunction externalChanges;

	public static bool AcceptJailbrokenDevices;

	public static CloudDocumentExternalChangesCallbackFunction ExternalChanges
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public static JCloudDocumentOperation FileExists(string path)
	{
		return null;
	}

	public static JCloudDocumentOperation FileDelete(string path)
	{
		return null;
	}

	public static JCloudDocumentOperation FileWriteAllBytes(string path, byte[] bytes)
	{
		return null;
	}

	public static JCloudDocumentOperation FileReadAllBytes(string path)
	{
		return null;
	}

	public static JCloudDocumentOperation FileModificationDate(string path)
	{
		return null;
	}

	public static JCloudDocumentOperation FileCopy(string sourcePath, string destinationPath, bool overwrite)
	{
		return null;
	}

	public static JCloudDocumentOperation FileMove(string sourcePath, string destinationPath, bool overwrite)
	{
		return null;
	}

	public static JCloudDocumentOperation FileHasConflictVersions(string path)
	{
		return null;
	}

	public static JCloudDocumentOperation FileFetchAllVersions(string path)
	{
		return null;
	}

	public static JCloudDocumentOperation FileReadVersionBytes(string path, byte[] uniqueIdentifier)
	{
		return null;
	}

	public static JCloudDocumentOperation FilePickVersion(string path, byte[] uniqueIdentifier, string versionsHash)
	{
		return null;
	}

	public static JCloudDocumentOperation DirectoryCreate(string path)
	{
		return null;
	}

	public static JCloudDocumentOperation DirectoryExists(string path)
	{
		return null;
	}

	public static JCloudDocumentOperation DirectoryDelete(string path)
	{
		return null;
	}

	public static JCloudDocumentOperation DirectoryGetFiles(string path)
	{
		return null;
	}

	public static JCloudDocumentOperation DirectoryGetDirectories(string path)
	{
		return null;
	}

	public static JCloudDocumentOperation DirectoryModificationDate(string path)
	{
		return null;
	}

	public static JCloudDocumentOperation DirectoryCopy(string sourcePath, string destinationPath, bool overwrite)
	{
		return null;
	}

	public static JCloudDocumentOperation DirectoryMove(string sourcePath, string destinationPath, bool overwrite)
	{
		return null;
	}

	public static JCloudDocumentOperation FileCopyLocalToCloud(string path, bool overwrite)
	{
		return null;
	}

	public static JCloudDocumentOperation FileCopyCloudToLocal(string path, bool overwrite)
	{
		return null;
	}

	[DebuggerHidden]
	protected static IEnumerator FileExistsOperation(string path, JCloudDocumentOperation operation)
	{
		return null;
	}

	[DebuggerHidden]
	protected static IEnumerator FileDeleteOperation(string path, JCloudDocumentOperation operation)
	{
		return null;
	}

	[DebuggerHidden]
	protected static IEnumerator FileWriteAllBytesOperation(string path, byte[] bytes, JCloudDocumentOperation operation)
	{
		return null;
	}

	[DebuggerHidden]
	protected static IEnumerator FileReadAllBytesOperation(string path, JCloudDocumentOperation operation)
	{
		return null;
	}

	[DebuggerHidden]
	protected static IEnumerator FileModificationDateOperation(string path, JCloudDocumentOperation operation)
	{
		return null;
	}

	[DebuggerHidden]
	protected static IEnumerator FileCopyOperation(string sourcePath, string destinationPath, bool overwrite, JCloudDocumentOperation operation)
	{
		return null;
	}

	[DebuggerHidden]
	protected static IEnumerator FileMoveOperation(string sourcePath, string destinationPath, bool overwrite, JCloudDocumentOperation operation)
	{
		return null;
	}

	[DebuggerHidden]
	protected static IEnumerator FileHasConflictVersionsOperation(string path, JCloudDocumentOperation operation)
	{
		return null;
	}

	[DebuggerHidden]
	protected static IEnumerator FileFetchAllVersionsOperation(string path, JCloudDocumentOperation operation)
	{
		return null;
	}

	[DebuggerHidden]
	protected static IEnumerator FileReadVersionBytesOperation(string path, byte[] uniqueIdentifier, JCloudDocumentOperation operation)
	{
		return null;
	}

	[DebuggerHidden]
	protected static IEnumerator FilePickVersionOperation(string path, byte[] uniqueIdentifier, string versionsHash, JCloudDocumentOperation operation)
	{
		return null;
	}

	[DebuggerHidden]
	protected static IEnumerator DirectoryCreateOperation(string path, JCloudDocumentOperation operation)
	{
		return null;
	}

	[DebuggerHidden]
	protected static IEnumerator DirectoryExistsOperation(string path, JCloudDocumentOperation operation)
	{
		return null;
	}

	[DebuggerHidden]
	protected static IEnumerator DirectoryDeleteOperation(string path, JCloudDocumentOperation operation)
	{
		return null;
	}

	[DebuggerHidden]
	protected static IEnumerator DirectoryGetFilesOperation(string path, JCloudDocumentOperation operation)
	{
		return null;
	}

	[DebuggerHidden]
	protected static IEnumerator DirectoryGetDirectoriesOperation(string path, JCloudDocumentOperation operation)
	{
		return null;
	}

	[DebuggerHidden]
	protected static IEnumerator DirectoryModificationDateOperation(string path, JCloudDocumentOperation operation)
	{
		return null;
	}

	[DebuggerHidden]
	protected static IEnumerator DirectoryCopyOperation(string sourcePath, string destinationPath, bool overwrite, JCloudDocumentOperation operation)
	{
		return null;
	}

	[DebuggerHidden]
	protected static IEnumerator DirectoryMoveOperation(string sourcePath, string destinationPath, bool overwrite, JCloudDocumentOperation operation)
	{
		return null;
	}

	[DebuggerHidden]
	protected static IEnumerator FileCopyCloudToLocalOperation(string path, bool overwrite, JCloudDocumentOperation operation)
	{
		return null;
	}

	[DebuggerHidden]
	protected static IEnumerator FileCopyLocalToCloudOperation(string path, bool overwrite, JCloudDocumentOperation operation)
	{
		return null;
	}

	public static void SetLocalToCloudPolicy(bool enabled)
	{
	}

	public static string GetLocalFallbackPath()
	{
		return null;
	}

	public static bool SetLocalFallbackPath(string path)
	{
		return false;
	}

	public static void UseCloudRootPath(bool enabled)
	{
	}

	public static void IgnoreHiddenFiles(bool enabled)
	{
	}

	public static bool PollCloudDocumentAvailability()
	{
		return false;
	}

	public static bool RegisterCloudDocumentExternalChanges(Component componentOrGameObject)
	{
		return false;
	}

	public static bool UnregisterCloudDocumentExternalChanges(Component componentOrGameObject)
	{
		return false;
	}
}
