using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

public class JCloudManager : MonoBehaviour
{
	public struct DocumentStatus
	{
		public bool success;

		public JCloudDocumentError? error;
	}

	[StructLayout((LayoutKind)0, Size = 8)]
	private struct DocumentLock
	{
		public int index;

		public int count;

		public DocumentLock(int index, int count)
		{
			this.index = 0;
			this.count = 0;
		}
	}

	public static string JCloudDocumentFallbackPath;

	public static bool persistentDataPathIsSet;

	public static Dictionary<int, JCloudDocumentState> documentState;

	public static Dictionary<int, DocumentStatus> documentStatus;

	public static Dictionary<int, float> documentProgress;

	public static Dictionary<int, int> documentAccess;

	private static Dictionary<int, DocumentLock> documentLock;

	protected static JCloudManager sharedManager;

	protected static object checkLock;

	public static bool PlatformIsCloudCompatible()
	{
		return false;
	}

	public static void CheckManagerStatus()
	{
	}

	public static JCloudManager GetSharedManager()
	{
		return null;
	}

	public static void WatchDocument(int uid)
	{
	}

	public static JCloudDocumentState GetDocumentState(int uid)
	{
		return JCloudDocumentState.JCloudDocumentStateClosed;
	}

	public static void UnwatchDocument(int uid)
	{
	}

	public static bool GetDocumentStatus(int uid, out DocumentStatus? status)
	{
		status = null;
		return false;
	}

	public static bool GetDocumentProgress(int uid, out float progress)
	{
		progress = default(float);
		return false;
	}

	public static int GetDocumentLock(int uid)
	{
		return 0;
	}

	public static bool CheckDocumentLock(int uid, int lockId)
	{
		return false;
	}

	public static void ReleaseDocumentLock(int uid)
	{
	}

	public static string[] PathListFromBytes(byte[] bytes, bool directories)
	{
		return null;
	}

	public static void CopyDirectory(string src, string dst)
	{
	}
}
