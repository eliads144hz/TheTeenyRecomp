using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

public class SaveUtility : MonoBehaviour
{
	public sealed class VersionDeserializationBinder : SerializationBinder
	{
		public override Type BindToType(string assemblyName, string typeName)
		{
			if (!string.IsNullOrEmpty(assemblyName) && !string.IsNullOrEmpty(typeName))
			{
				assemblyName = Assembly.GetExecutingAssembly().FullName;
				return Type.GetType(string.Format("{0}, {1}", typeName, assemblyName));
			}
			return null;
		}
	}

	private static bool locked = false;

	private static SaveUtility _instance;

	public static string fileNameLocal = "TTG.sav";

	public static string backupFileNameLocal = "TTG.bak";

	private static string fileNameCloud = "Documents & Data";

	public static string saveDirectory = dataPath + "/saves";

	private static string _localPath = string.Empty;

	private static string _backupPath = string.Empty;

	private static string _dataPath = string.Empty;

	private static GameData gameSaveData = new GameData();

	private static Stream stream = null;

	private bool savingToCloud;

	private string error;

	public static SaveUtility instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new GameObject("SaveUtility").AddComponent<SaveUtility>();
			}
			return _instance;
		}
	}

	public static string localPath
	{
		get
		{
			if (string.IsNullOrEmpty(_localPath))
			{
				_localPath = saveDirectory + "/" + fileNameLocal;
			}
			return _localPath;
		}
	}

	private static string backupPath
	{
		get
		{
			if (string.IsNullOrEmpty(_backupPath))
			{
				_backupPath = saveDirectory + "/" + backupFileNameLocal;
			}
			return _backupPath;
		}
	}

	public static string dataPath
	{
		get
		{
			if (string.IsNullOrEmpty(_dataPath))
			{
				// not translated: AndroidJNI is mobile-only (the phone takes getFilesDir() of
				// com.unity3d.player.UnityPlayer.currentActivity, logging "Got internal path: " + path, and falls
				// back to persistentDataPath with "Using fallback path" only when that path is empty)
				// Port-only: saves live in Documents\Teeny Titans\saves; "-savedir <dir>" (tests) overrides the folder.
				string[] args = System.Environment.GetCommandLineArgs();
				int i = System.Array.IndexOf(args, "-savedir");
				string path = i >= 0 && i + 1 < args.Length ? args[i + 1]
					: Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments), "Teeny Titans");
				string oldSaves = Application.persistentDataPath + "/saves";
				if (i < 0 && !File.Exists(path + "/saves/" + fileNameLocal) && File.Exists(oldSaves + "/" + fileNameLocal))
				{
					// one-time copy of the saves from the previous port builds (AppData\LocalLow); the old files stay as a backup
					Directory.CreateDirectory(path + "/saves");
					foreach (string f in Directory.GetFiles(oldSaves))
					{
						File.Copy(f, path + "/saves/" + Path.GetFileName(f));
					}
				}
				_dataPath = path;
			}
			return _dataPath;
		}
	}

	public static GameData GameSaveData
	{
		get
		{
			if (gameSaveData.saveVersion == -1 || gameSaveData == null)
			{
				LoadSaveFile();
			}
			return gameSaveData;
		}
	}

	private void Awake()
	{
		_instance = this;
	}

	private void Start()
	{
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	public static bool PlayerDataAvailable()
	{
		return !string.IsNullOrEmpty(GameSaveData.GetString("PlayerData"));
	}

	public static void Save()
	{
		if (!locked)
		{
			locked = true;
			PlayerPrefs.Save();
			SaveLocalFile();
			locked = false;
		}
	}

	public static void SavePlayerData(PlayerData playerData, bool save = true)
	{
		SaveData("PlayerData", playerData);
		if (save)
		{
			Save();
		}
	}

	public static PlayerData LoadPlayerData()
	{
		return LoadData<PlayerData>("PlayerData");
	}

	public static void SaveData(string key, object data)
	{
		if (data != null)
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			MemoryStream memoryStream = new MemoryStream();
			binaryFormatter.Binder = new VersionDeserializationBinder();
			binaryFormatter.Serialize(memoryStream, data);
			// GetBuffer, not ToArray: the phone stores the whole buffer, trailing zero bytes included.
			GameSaveData.SetString(key, Convert.ToBase64String(memoryStream.GetBuffer()));
		}
	}

	public static T LoadData<T>(string key) where T : class
	{
		// Recovered from its copy inlined into LoadPlayerData; the shared generic body has no pseudo-C.
		string data = GameSaveData.GetString(key);
		if (string.IsNullOrEmpty(data))
		{
			return null;
		}
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		binaryFormatter.Binder = new VersionDeserializationBinder();
		MemoryStream serializationStream = new MemoryStream(Convert.FromBase64String(data));
		return (T)binaryFormatter.Deserialize(serializationStream);
	}

	// not translated: the shared generic body (RVA 0x8CDC58) has no pseudo-C and no inlined copy
	public static T LoadDataFromString<T>(string data) where T : class
	{
		return null;
	}

	public static void DeleteAll()
	{
		int value = PlayerPrefs.GetInt("ResetDataNumberLocal");
		gameSaveData = new GameData();
		PlayerPrefs.DeleteAll();
		Save();
		PlayerPrefs.SetInt("ResetDataNumberLocal", value);
	}

	public static void LoadSaveFile()
	{
		if (File.Exists(localPath))
		{
			UnityEngine.Debug.Log("Local File Found:" + localPath);
			object obj = DeserializeObjectFromFile(localPath);
			if (obj != null)
			{
				gameSaveData = (GameData)obj;
			}
			return;
		}
		UnityEngine.Debug.Log("File Not Found, Creating A New Save File if there's no migration");
		if (MigrateSaveFile())
		{
			LoadSaveFile();
		}
		else
		{
			SaveLocalFile(true);
		}
	}

	public static bool MigrateSaveFile()
	{
		string text = Application.persistentDataPath + "/" + fileNameLocal;
		string text2 = Application.persistentDataPath + "/" + backupFileNameLocal;
		if (!Directory.Exists(saveDirectory))
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(saveDirectory);
			if (!directoryInfo.Exists)
			{
				directoryInfo.Create();
			}
		}
		if (File.Exists(text))
		{
			File.Move(text, localPath);
			if (File.Exists(text2))
			{
				File.Move(text2, backupPath);
			}
			return true;
		}
		return false;
	}

	private static void SaveLocalFile(bool skipBackup = false)
	{
		SerializeObjectToFile(gameSaveData, localPath, skipBackup);
	}

	public static void SaveGameDataFile(GameData gameData, string filePath)
	{
		SerializeObjectToFile(gameData, filePath);
	}

	private static bool LocalFileCorrupt()
	{
		return DeserializeObjectFromFile(localPath) == null;
	}

	public static void SerializeObjectToFile(object serializableObject, string filePath, bool skipBackup = true)
	{
		if (!skipBackup && File.Exists(filePath))
		{
			if (LocalFileCorrupt())
			{
				UnityEngine.Debug.Log("Local file corrupt so not storing as backup");
			}
			else
			{
				if (File.Exists(backupPath))
				{
					File.Delete(backupPath);
				}
				File.Move(filePath, backupPath);
			}
		}
		if (stream != null)
		{
			stream.Close();
		}
		stream = File.Open(filePath, FileMode.Create, FileAccess.Write);
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		binaryFormatter.Binder = new VersionDeserializationBinder();
		binaryFormatter.Serialize(stream, serializableObject);
		stream.Close();
	}

	public static object DeserializeObjectFromFile(string filePath)
	{
		object result = null;
		if (File.Exists(filePath))
		{
			if (stream != null)
			{
				stream.Close();
			}
			stream = File.Open(filePath, FileMode.Open);
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			binaryFormatter.Binder = new VersionDeserializationBinder();
			result = binaryFormatter.Deserialize(stream);
			stream.Close();
		}
		return result;
	}

	[DebuggerHidden]
	public IEnumerator SaveGameToCloud()
	{
		SaveLocalFile();
		yield break;
	}

	[DebuggerHidden]
	public IEnumerator SaveGameSkipLocalSave()
	{
		yield break;
	}

	[DebuggerHidden]
	public IEnumerator DeleteiCloudDocument()
	{
		savingToCloud = true;
		JCloudDocumentOperation operation = JCloudDocument.FileDelete(fileNameCloud);
		while (!operation.finished)
		{
			yield return null;
		}
		savingToCloud = false;
		if ((bool)operation.result)
		{
			UnityEngine.Debug.Log("Deleted file " + fileNameCloud);
		}
		else
		{
			UnityEngine.Debug.Log("Did not Delete file " + fileNameCloud);
		}
	}

	[DebuggerHidden]
	public IEnumerator LoadGame()
	{
		UnityEngine.Debug.Log("Load icloud save");
		JCloudDocumentOperation operation = JCloudDocument.FileHasConflictVersions(fileNameCloud);
		while (!operation.finished)
		{
			yield return null;
		}
		if (operation.error.HasValue && operation.error.Value != JCloudDocumentError.CloudUnavailable)
		{
			UnityEngine.Debug.Log("Found error");
			HandleDocumentError(operation.error.Value);
			yield break;
		}
		bool? hasConflicts = (bool?)operation.result;
		if (hasConflicts.HasValue && (bool)operation.result)
		{
			UnityEngine.Debug.Log("Conflicts Found error");
			operation = JCloudDocument.FileFetchAllVersions(fileNameCloud);
			while (!operation.finished)
			{
				yield return null;
			}
			if (operation.error.HasValue && operation.error.Value != JCloudDocumentError.InvalidVersionIdentifier)
			{
				HandleDocumentError(operation.error.Value);
				yield break;
			}
			JCloudDocumentVersions versions = (JCloudDocumentVersions)operation.result;
			byte[] bestVersionIdentifier = null;
			float bestVersionProgress = -1f;
			UnityEngine.Debug.Log("Look for best version");
			JCloudDocumentVersionMetadata[] versionsMetadata = versions.versionsMetadata;
			for (int i = 0; i < versionsMetadata.Length; i++)
			{
				JCloudDocumentVersionMetadata metadata = versionsMetadata[i];
				operation = JCloudDocument.FileReadVersionBytes(fileNameCloud, metadata.uniqueIdentifier);
				while (!operation.finished)
				{
					yield return null;
				}
				if (operation.error.HasValue)
				{
					UnityEngine.Debug.Log("error found looking for best");
					if (operation.error.Value != JCloudDocumentError.InvalidVersionIdentifier)
					{
						HandleDocumentError(operation.error.Value);
						yield break;
					}
				}
				float versionProgress = DeserializeSaveGameProgress((byte[])operation.result);
				UnityEngine.Debug.Log("Progress: " + versionProgress + " best " + bestVersionProgress);
				if (versionProgress > bestVersionProgress)
				{
					bestVersionProgress = versionProgress;
					bestVersionIdentifier = metadata.uniqueIdentifier;
				}
			}
			if (bestVersionIdentifier != null)
			{
				UnityEngine.Debug.Log("found version");
				operation = JCloudDocument.FilePickVersion(fileNameCloud, bestVersionIdentifier, versions.versionsHash);
				while (!operation.finished)
				{
					yield return null;
				}
				if (operation.error.HasValue)
				{
					HandleDocumentError(operation.error.Value);
					yield break;
				}
			}
		}
		UnityEngine.Debug.Log("Conflicts cleared read file " + fileNameCloud);
		yield return StartCoroutine(ReadFileAtPath(fileNameCloud));
	}

	private float DeserializeSaveGameProgress(byte[] data)
	{
		if (data == null)
		{
			return -1f;
		}
		if (stream != null)
		{
			stream.Close();
		}
		stream = new MemoryStream(data);
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		binaryFormatter.Binder = new VersionDeserializationBinder();
		GameData gamedata = (GameData)binaryFormatter.Deserialize(stream);
		stream.Close();
		return GetTotalCompleteForGameData(gamedata);
	}

	[DebuggerHidden]
	private IEnumerator ReadFileAtPath(string iCloudPath)
	{
		JCloudDocumentOperation operation = JCloudDocument.FileReadAllBytes(iCloudPath);
		while (!operation.finished)
		{
			yield return null;
		}
		if (operation.error.HasValue)
		{
			HandleDocumentError(operation.error.Value);
			yield break;
		}
		byte[] saveBytes = operation.result as byte[];
		if (saveBytes == null)
		{
			error = "There is no saved game present on this device. Start a new game.";
			yield break;
		}
		MemoryStream memoryStream = new MemoryStream(saveBytes);
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		binaryFormatter.Binder = new VersionDeserializationBinder();
		GameData gameData = (GameData)binaryFormatter.Deserialize(memoryStream);
		memoryStream.Close();
		int totalCompleteCloud = GetTotalCompleteForGameData(gameData);
		int totalCompleteLocal = GetTotalCompleteForGameData(gameSaveData);
		UnityEngine.Debug.Log("totalCompleteCloudGameData " + totalCompleteCloud + " totalCompleteLocalData " + totalCompleteLocal);
		if (totalCompleteLocal < totalCompleteCloud)
		{
			UnityEngine.Debug.Log("Cloud save better than local save");
			gameSaveData = gameData;
		}
		else
		{
			UnityEngine.Debug.Log("Local save better than cloud save");
		}
		SaveLocalFile(true);
		error = null;
	}

	private int GetTotalCompleteForGameData(GameData gamedata)
	{
		if (gamedata == null)
		{
			return -1;
		}
		return CountTotalCompleted(gamedata);
	}

	public static int CountTotalCompleted(GameData gamedata)
	{
		int characters = 0;
		int side = 0;
		int story = 0;
		if (gamedata != null)
		{
			PlayerData playerData = LoadPlayerDataForGameData(gamedata);
			if (playerData != null)
			{
				for (int i = 0; i < playerData.completedMissions.Count; i++)
				{
					Mission mission = GameManager.instance.communicatorDatabase.GetMission(playerData.completedMissions[i].uid);
					if (mission.type == MissionType.Story)
					{
						story++;
					}
					if (mission.type == MissionType.Side)
					{
						side++;
					}
				}
				characters = playerData.characters.Count;
			}
		}
		return characters + side * 100 + story * 1000;
	}

	private void HandleDocumentError(JCloudDocumentError documentError)
	{
		UnityEngine.Debug.Log("iCloud Document error!: " + documentError.ToString());
		switch (documentError)
		{
		case JCloudDocumentError.PluginError:
		case JCloudDocumentError.InvalidArguments:
		case JCloudDocumentError.NativeError:
			error = "An error ocurred while loading game data. Please retry. Error: " + documentError.ToString();
			break;
		case JCloudDocumentError.DocumentNotFound:
			error = "There is no saved game present on this device. Start a new game.";
			break;
		case JCloudDocumentError.InvalidVersionIdentifier:
			error = "Invalid version Identifier";
			break;
		case JCloudDocumentError.InvalidVersionsHash:
			error = "An error occured while handling conflict versions of your save game data. Please retry.";
			break;
		case JCloudDocumentError.DownloadTimeout:
			error = "Could not download the save game data. Please retry.";
			break;
		case JCloudDocumentError.InvalidPlatform:
			error = "No file access allowed on this platform.";
			break;
		}
		UnityEngine.Debug.Log("Error: " + error);
	}

	public void JCloudDocumentDidChangeExternally(JCloudDocumentExternalChange[] changes)
	{
		UnityEngine.Debug.Log("Document did change externally!");
		for (int i = 0; i < changes.Length; i++)
		{
			switch (changes[i].change)
			{
			case JCloudDocumentChangeType.Added:
				UnityEngine.Debug.Log("iCloud Document added");
				break;
			case JCloudDocumentChangeType.Changed:
				UnityEngine.Debug.Log("iCloud Document changed");
				break;
			case JCloudDocumentChangeType.Removed:
				UnityEngine.Debug.Log("iCloud Document remove");
				break;
			}
		}
	}

	public static PlayerData LoadPlayerDataForGameData(GameData gameData)
	{
		if (gameData != null)
		{
			string value = gameData.GetString("PlayerData");
			if (string.IsNullOrEmpty(value))
			{
				return null;
			}
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			MemoryStream serializationStream = new MemoryStream(Convert.FromBase64String(value));
			return (PlayerData)binaryFormatter.Deserialize(serializationStream);
		}
		return null;
	}

	public static GameData LoadGameSaveDataForFilePath(string filePath)
	{
		if (File.Exists(filePath))
		{
			return (GameData)DeserializeObjectFromFile(filePath);
		}
		return null;
	}

	public static void CopySave()
	{
		UnpackMobileFile("TTG.sav", string.Empty);
		if (instance != null)
		{
			instance.StartCoroutine(instance.SaveGameSkipLocalSave());
		}
	}

	public static void CopySave(string srcFileName, string destFileName = "")
	{
		UnpackMobileFile(srcFileName, destFileName);
	}

	private static void UnpackMobileFile(string fileName, string destFileName = "")
	{
		string path = (!string.IsNullOrEmpty(destFileName)) ? destFileName : fileName;
		string destPath = Path.Combine(saveDirectory + "/", path);
		string srcPath = Path.Combine(Application.streamingAssetsPath, fileName);
		if (srcPath.Contains("://"))
		{
			WWW www = new WWW(srcPath);
			while (!www.isDone)
			{
			}
			if (string.IsNullOrEmpty(www.error))
			{
				byte[] bytes = www.bytes;
				using (FileStream fileStream = File.Create(destPath, 8192))
				{
					fileStream.Write(bytes, 0, bytes.Length);
				}
				return;
			}
		}
		else if (File.Exists(srcPath))
		{
			UnityEngine.Debug.Log("File.Exists " + srcPath);
			if (File.Exists(destPath))
			{
				UnityEngine.Debug.Log("File.Delete " + destPath);
				File.Delete(destPath);
			}
			File.Copy(srcPath, destPath, true);
			return;
		}
		UnityEngine.Debug.Log("ERROR: the file DB named " + fileName + " doesn't exist in the StreamingAssets Folder, please copy it there.");
	}

	public static void SetString(string key, string value, bool save = true)
	{
		GameSaveData.SetString(key, value);
		if (save)
		{
			Save();
		}
	}

	public static void SetInt(string key, int value, bool save = true)
	{
		GameSaveData.SetInt(key, value);
		if (save)
		{
			Save();
		}
	}

	public static int GetInt(string key)
	{
		return GameSaveData.GetInt(key);
	}

	public static string GetString(string key)
	{
		return GameSaveData.GetString(key);
	}

	public static int GetInt(string key, int defaultValue)
	{
		return GameSaveData.GetInt(key, defaultValue);
	}

	public static void DeleteKey(string key, bool save = true)
	{
		GameSaveData.DeleteKey(key);
		if (save)
		{
			Save();
		}
	}

	public static bool HasKey(string key)
	{
		return GameSaveData.HasKey(key);
	}
}
