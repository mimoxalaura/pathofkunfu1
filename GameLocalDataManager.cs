using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

public class GameLocalDataManager : Singleton<GameLocalDataManager>
{
	private string m_dataPath;

	private string m_dataPathCd;

	public void Init()
	{
		m_dataPath = Util.PersistentDataPath;
		m_dataPathCd = Application.persistentDataPath + "/../saves/";
	}

	public string[] GetJsonByName(string name, string houZui = "")
	{
		string.IsNullOrEmpty(houZui);
		string path = m_dataPath + name + ".json";
		string path2 = m_dataPath + name + ".save";
		if (name == "ArchiveDataFenDang")
		{
			if (!File.Exists(path2))
			{
				return null;
			}
			return FileUtil.ReadFileAllLines(path2);
		}
		if (!File.Exists(path))
		{
			return null;
		}
		return FileUtil.ReadFileAllLines(path);
	}

	public string[] GetJsonByNameNew(string name)
	{
		string path = m_dataPath + name + ".json";
		if (!File.Exists(path))
		{
			File.Create(path).Dispose();
			return null;
		}
		return FileUtil.ReadFileAllLines(path);
	}

	public string[] GetJsonByAssets(string jsonName)
	{
		return FileUtil.ReadFileAllLines(Application.streamingAssetsPath + "/Json/" + jsonName + ".json");
	}

	public void SaveJsonByName(List<string> data, string name, string houZui = "")
	{
		SaveJsonByName(data.ToArray(), name, houZui);
	}

	public void SaveJsonByName(string[] data, string name, string houZui = "")
	{
		string text = ".json";
		if (!string.IsNullOrEmpty(houZui))
		{
			text = houZui;
		}
		string path = m_dataPath + name + text;
		if (name == "ArchiveDataFenDang")
		{
			path = m_dataPath + name + ".save";
		}
		string text2 = "";
		for (int i = 0; i < data.Length; i++)
		{
			text2 += data[i];
			if (i < data.Length - 1)
			{
				text2 += ",";
			}
		}
		FileUtil.SaveFile(path, text2);
	}

	public async UniTask CreaterLocalData(string name, string houZui = "")
	{
		string text = ".json";
		if (!string.IsNullOrEmpty(houZui))
		{
			text = houZui;
		}
		if (!Directory.Exists(m_dataPath))
		{
			Directory.CreateDirectory(m_dataPath);
		}
		string path = m_dataPath + name + text;
		string path2 = m_dataPath + name + ".save";
		if (name == "ArchiveDataFenDang")
		{
			if (!FileUtil.IsExistsFile(path2))
			{
				File.Create(path2).Dispose();
				if (FileUtil.IsExistsFile(path))
				{
					string[] array = FileUtil.ReadFileAllLines(path);
					if (array != null && array.Length != 0)
					{
						List<string> data = new List<string>(array[0].Split(','));
						SaveJsonByName(data, "ArchiveDataFenDang");
						File.Delete(path);
					}
				}
			}
		}
		else if (!FileUtil.IsExistsFile(path))
		{
			File.Create(path).Dispose();
		}
		await UniTask.Delay(100, ignoreTimeScale: true);
	}

	public void CreaterLocalJson(string jsonName, string text)
	{
		if (!Directory.Exists(m_dataPath + "Json"))
		{
			Directory.CreateDirectory(m_dataPath + "Json");
		}
		string path = m_dataPath + "Json/" + jsonName + ".json";
		if (!FileUtil.IsExistsFile(path))
		{
			File.Create(path).Dispose();
		}
		string[] array = new string[1] { text };
		string text2 = "";
		for (int i = 0; i < array.Length; i++)
		{
			text2 += array[i];
			if (i < array.Length - 1)
			{
				text2 += ",";
			}
		}
		FileUtil.SaveFile(path, text2);
	}

	public T GetObject<T>(string name, out bool succ)
	{
		succ = false;
		byte[] array = PersistentReadByte(name);
		if (array == null)
		{
			return default(T);
		}
		T result;
		try
		{
			byte[] bytes = Deflate.DecompressBytes(array);
			result = JsonConvert.DeserializeObject<T>(Encoding.Unicode.GetString(bytes));
		}
		catch (Exception ex)
		{
			Debug.LogError($"GetObject with exception '{ex.InnerException}'.");
			return default(T);
		}
		succ = true;
		return result;
	}

	private byte[] PersistentReadByte(string name)
	{
		try
		{
			string text = m_dataPathCd + name + ".save";
			if (!File.Exists(text))
			{
				Debug.LogError("Load PlayerData path error :'" + text + "'.");
				return null;
			}
			using FileStream input = new FileStream(text, FileMode.Open, FileAccess.Read);
			using BinaryReader binaryReader = new BinaryReader(input, Encoding.UTF8);
			binaryReader.ReadString();
			int count = binaryReader.Read7BitEncodedInt32();
			return binaryReader.ReadBytes(count);
		}
		catch (Exception arg)
		{
			Debug.LogError($"Load PlayerData with exception '{arg}'.");
		}
		return null;
	}

	public bool SetObject<T>(T obj, string name)
	{
		try
		{
			string s = JsonConvert.SerializeObject(obj);
			byte[] saveData = Deflate.CompressBytes(Encoding.Unicode.GetBytes(s));
			return PersistentWirteByte(saveData, name);
		}
		catch (Exception ex)
		{
			Debug.LogError($"SetObject with exception '{ex.InnerException}'：'{ex.Message}.");
			return false;
		}
	}

	private bool PersistentWirteByte(byte[] saveData, string name)
	{
		try
		{
			using FileStream output = new FileStream(m_dataPathCd + name + ".save", FileMode.Create, FileAccess.Write);
			using BinaryWriter binaryWriter = new BinaryWriter(output, Encoding.UTF8);
			binaryWriter.Write7BitEncodedInt32(saveData.Length);
			binaryWriter.Write(saveData);
		}
		catch (Exception arg)
		{
			Debug.LogError($"Save PlayerData with exception '{arg}'.");
			return false;
		}
		return true;
	}
}
