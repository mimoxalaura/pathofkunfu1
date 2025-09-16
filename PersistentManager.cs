using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using Newtonsoft.Json;
using UnityEngine;

public class PersistentManager : Singleton<PersistentManager>
{
	private const string SaveName = "PlayerData_{0}.save";

	private string playerSavePathName;

	private const string KeyPlayer = "KeyPlayerData";

	private const string m_commonName = "mmjh2023";

	public void Init()
	{
		playerSavePathName = Application.persistentDataPath + "/../saves/PlayerData_{0}.save";
	}

	private string GetCurrSavaPath(int keyIndex)
	{
		return string.Format(playerSavePathName, keyIndex);
	}

	private string GetPlayerDataSaveKey(int keyIndex)
	{
		return string.Format("{0}{1}{2}", "KeyPlayerData", "mmjh2023", keyIndex);
	}

	public bool PersistentDelete(int keyIndex)
	{
		try
		{
			string currSavaPath = GetCurrSavaPath(keyIndex);
			if (!File.Exists(currSavaPath))
			{
				return false;
			}
			using (FileStream input = new FileStream(currSavaPath, FileMode.Open, FileAccess.Read))
			{
				using BinaryReader binaryReader = new BinaryReader(input, Encoding.UTF8);
				string playerDataSaveKey = GetPlayerDataSaveKey(keyIndex);
				if (playerDataSaveKey != binaryReader.ReadString())
				{
					Debug.LogError("PersistentDelete  error, saveKey :'" + playerDataSaveKey + "'.");
					return false;
				}
			}
			File.Delete(currSavaPath);
			return true;
		}
		catch (Exception arg)
		{
			Debug.LogError($"PersistentDelete with exception '{arg}'.");
		}
		return false;
	}

	private bool PersistentWirte(int keyIndex, string saveData)
	{
		try
		{
			using FileStream output = new FileStream(GetCurrSavaPath(keyIndex), FileMode.Create, FileAccess.Write);
			using BinaryWriter binaryWriter = new BinaryWriter(output, Encoding.UTF8);
			string playerDataSaveKey = GetPlayerDataSaveKey(keyIndex);
			if (playerDataSaveKey != null)
			{
				binaryWriter.Write(playerDataSaveKey);
				binaryWriter.Write(saveData);
			}
		}
		catch (Exception arg)
		{
			Debug.LogError($"Save PlayerData with exception '{arg}'.");
			return false;
		}
		return true;
	}

	private bool PersistentWirteByte(int keyIndex, byte[] saveData)
	{
		try
		{
			using FileStream output = new FileStream(GetCurrSavaPath(keyIndex), FileMode.Create, FileAccess.Write);
			using BinaryWriter binaryWriter = new BinaryWriter(output, Encoding.UTF8);
			string playerDataSaveKey = GetPlayerDataSaveKey(keyIndex);
			if (playerDataSaveKey != null)
			{
				binaryWriter.Write(playerDataSaveKey);
				binaryWriter.Write7BitEncodedInt32(saveData.Length);
				binaryWriter.Write(saveData);
			}
		}
		catch (Exception arg)
		{
			Debug.LogError($"Save PlayerData with exception '{arg}'.");
			return false;
		}
		return true;
	}

	private bool PersistentWirteByte(string path, byte[] saveData, bool verify)
	{
		try
		{
			using FileStream output = new FileStream(path, FileMode.Create, FileAccess.Write);
			using BinaryWriter binaryWriter = new BinaryWriter(output, Encoding.UTF8);
			if (verify)
			{
				binaryWriter.Write7BitEncodedInt32(saveData.Length);
			}
			binaryWriter.Write(saveData);
		}
		catch (Exception arg)
		{
			Debug.LogError($"PersistentWirteByte with exception '{arg}'.");
			return false;
		}
		return true;
	}

	private string PersistentRead(int keyIndex)
	{
		try
		{
			string currSavaPath = GetCurrSavaPath(keyIndex);
			if (!File.Exists(currSavaPath))
			{
				Debug.LogError("Load PlayerData path error :'" + currSavaPath + "'.");
				return null;
			}
			using FileStream input = new FileStream(currSavaPath, FileMode.Open, FileAccess.Read);
			using BinaryReader binaryReader = new BinaryReader(input, Encoding.UTF8);
			string playerDataSaveKey = GetPlayerDataSaveKey(keyIndex);
			string text = binaryReader.ReadString();
			if (!playerDataSaveKey.Equals(text, StringComparison.Ordinal))
			{
				Debug.LogError("Load PlayerData saveKey error :'" + playerDataSaveKey + "/" + text + "'.");
			}
			return binaryReader.ReadString();
		}
		catch (Exception arg)
		{
			Debug.LogError($"Load PlayerData with exception '{arg}'.");
		}
		return null;
	}

	private byte[] PersistentReadByte(int keyIndex)
	{
		try
		{
			string currSavaPath = GetCurrSavaPath(keyIndex);
			if (!File.Exists(currSavaPath))
			{
				Debug.LogError("Load PlayerData path error :'" + currSavaPath + "'.");
				return null;
			}
			using FileStream input = new FileStream(currSavaPath, FileMode.Open, FileAccess.Read);
			using BinaryReader binaryReader = new BinaryReader(input, Encoding.UTF8);
			string playerDataSaveKey = GetPlayerDataSaveKey(keyIndex);
			string text = binaryReader.ReadString();
			if (!playerDataSaveKey.Equals(text, StringComparison.Ordinal))
			{
				Debug.LogError("Load PlayerData saveKey error :'" + playerDataSaveKey + "/" + text + "'.");
			}
			int count = binaryReader.Read7BitEncodedInt32();
			return binaryReader.ReadBytes(count);
		}
		catch (Exception arg)
		{
			Debug.LogError($"Load PlayerData with exception '{arg}'.");
		}
		return null;
	}

	private byte[] PersistentReadByte(string path, bool verify)
	{
		try
		{
			if (!File.Exists(path))
			{
				Debug.LogError("PersistentReadByte path error :'" + path + "'.");
				return null;
			}
			using FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read);
			using BinaryReader binaryReader = new BinaryReader(fileStream, Encoding.UTF8);
			int count = (int)((!verify) ? (fileStream.Length - fileStream.Position) : binaryReader.Read7BitEncodedInt32());
			return binaryReader.ReadBytes(count);
		}
		catch (Exception arg)
		{
			Debug.LogError($"PersistentReadByte with exception '{arg}'.");
		}
		return null;
	}

	public T GetObject<T>(int keyIndex, Encoding encoding, out bool succ)
	{
		succ = false;
		byte[] array = PersistentReadByte(keyIndex);
		if (array == null)
		{
			return default(T);
		}
		T result;
		try
		{
			byte[] bytes = Deflate.DecompressBytes(array);
			result = JsonConvert.DeserializeObject<T>(encoding.GetString(bytes));
		}
		catch (Exception ex)
		{
			Debug.LogError("GetObject with exception '" + ex.Message + "'.");
			return default(T);
		}
		succ = true;
		return result;
	}

	public T GetObject<T>(string path, Encoding encoding, out bool succ, bool compress = true, bool verify = true)
	{
		succ = false;
		byte[] array = PersistentReadByte(path, verify);
		if (array == null)
		{
			return default(T);
		}
		T result;
		try
		{
			byte[] bytes = ((!compress) ? array : Deflate.DecompressBytes(array));
			result = JsonConvert.DeserializeObject<T>(encoding.GetString(bytes));
		}
		catch (Exception ex)
		{
			Debug.LogError("GetObject with exception '" + ex.Message + "'.");
			return default(T);
		}
		succ = true;
		return result;
	}

	public bool SetObject<T>(int keyIndex, T obj)
	{
		try
		{
			string s = JsonConvert.SerializeObject(obj);
			byte[] saveData = Deflate.CompressBytes(Encoding.UTF8.GetBytes(s));
			GetCurrSavaPath(keyIndex);
			return PersistentWirteByte(keyIndex, saveData);
		}
		catch (Exception ex)
		{
			Debug.LogError($"SetObject with exception '{ex.InnerException}'：'{ex.Message}.");
			return false;
		}
	}

	public bool SetObject<T>(string path, T obj, bool compress = true, bool verify = true)
	{
		try
		{
			string s = JsonConvert.SerializeObject(obj);
			byte[] bytes = Encoding.UTF8.GetBytes(s);
			if (compress)
			{
				byte[] saveData = Deflate.CompressBytes(bytes);
				return PersistentWirteByte(path, saveData, verify);
			}
			return PersistentWirteByte(path, bytes, verify);
		}
		catch (Exception ex)
		{
			Debug.LogError($"SetObject with exception '{ex.InnerException}'：'{ex.Message}.");
			return false;
		}
	}

	public bool EncryptFile(string source, string dest)
	{
		try
		{
			byte[] array = PersistentReadByte(source, verify: false);
			if (array == null)
			{
				return false;
			}
			byte[] saveData = Deflate.CompressBytes(array);
			return PersistentWirteByte(dest, saveData, verify: true);
		}
		catch (Exception ex)
		{
			Debug.LogError($"EncryptFile with exception '{ex.InnerException}'：'{ex.Message}.");
			return false;
		}
	}

	public T DeEncryptObject<T>(string source)
	{
		try
		{
			byte[] array = PersistentReadByte(source, verify: true);
			if (array == null)
			{
				return default(T);
			}
			using MemoryStream serializationStream = new MemoryStream(Deflate.DecompressBytes(array));
			return (T)((IFormatter)new BinaryFormatter()).Deserialize((Stream)serializationStream);
		}
		catch (Exception ex)
		{
			Debug.LogError($"DeEncryptObject with exception '{ex.InnerException}'：'{ex.Message}.");
			return default(T);
		}
	}

	public byte[] DeEncryptFile(string source)
	{
		try
		{
			byte[] array = PersistentReadByte(source, verify: true);
			if (array == null)
			{
				return null;
			}
			return Deflate.DecompressBytes(array);
		}
		catch (Exception ex)
		{
			Debug.LogError($"DeEncryptObject with exception '{ex.InnerException}'：'{ex.Message}.");
			return null;
		}
	}

	public void SaveToJson<T>(T obj, string fileName)
	{
		try
		{
			string path = Util.PersistentDataPath + fileName + ".save";
			string s = JsonConvert.SerializeObject(obj);
			byte[] bytes = Encoding.UTF8.GetBytes(s);
			PersistentWirteByte(path, bytes, verify: false);
		}
		catch (Exception ex)
		{
			Debug.LogError($"SaveToJson with exception '{ex.InnerException}'：'{ex.Message}.");
		}
	}

	public T LoadFromJson<T>(string fileName)
	{
		try
		{
			string path = Util.PersistentDataPath + fileName + ".save";
			if (!File.Exists(path))
			{
				return default(T);
			}
			byte[] bytes = PersistentReadByte(path, verify: false);
			return JsonConvert.DeserializeObject<T>(Encoding.UTF8.GetString(bytes));
		}
		catch (Exception ex)
		{
			Debug.LogError($"LoadFromJson with exception '{ex.InnerException}'：'{ex.Message}.");
			return default(T);
		}
	}
}
