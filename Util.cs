using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

public class Util
{
	private static List<string> luaPaths = new List<string>();

	public static string platformPath => "file:///";

	public static string DataPath
	{
		get
		{
			string text = "saves".ToLower();
			return Application.dataPath + "/../" + text + "/";
		}
	}

	public static string DataPathAb
	{
		get
		{
			string text = "ResData".ToLower();
			return Application.dataPath + "/../" + text + "/";
		}
	}

	public static string PersistentDataPath
	{
		get
		{
			string text = "saves".ToLower();
			return Application.persistentDataPath + "/../" + text + "/";
		}
	}

	public static string ArchivePath => Application.persistentDataPath + "/../";

	public static bool NetAvailable => Application.internetReachability != NetworkReachability.NotReachable;

	public static bool IsWifi => Application.internetReachability == NetworkReachability.ReachableViaLocalAreaNetwork;

	public static int Int(object o)
	{
		return Convert.ToInt32(o);
	}

	public static float Float(object o)
	{
		return (float)Math.Round(Convert.ToSingle(o), 2);
	}

	public static long Long(object o)
	{
		return Convert.ToInt64(o);
	}

	public static int Random(int min, int max)
	{
		return UnityEngine.Random.Range(min, max);
	}

	public static float Random(float min, float max)
	{
		return UnityEngine.Random.Range(min, max);
	}

	public static string Uid(string uid)
	{
		int num = uid.LastIndexOf('_');
		return uid.Remove(0, num + 1);
	}

	public static long GetTime()
	{
		TimeSpan timeSpan = new TimeSpan(DateTime.UtcNow.Ticks - new DateTime(1970, 1, 1, 0, 0, 0).Ticks);
		return (long)timeSpan.TotalMilliseconds;
	}

	public static T Get<T>(GameObject go, string subnode) where T : Component
	{
		if (go != null)
		{
			Transform transform = go.transform.Find(subnode);
			if (transform != null)
			{
				return transform.GetComponent<T>();
			}
		}
		return null;
	}

	public static T Get<T>(Transform go, string subnode) where T : Component
	{
		if (go != null)
		{
			Transform transform = go.Find(subnode);
			if (transform != null)
			{
				return transform.GetComponent<T>();
			}
		}
		return null;
	}

	public static T Get<T>(Component go, string subnode) where T : Component
	{
		return go.transform.Find(subnode).GetComponent<T>();
	}

	public static T Add<T>(GameObject go) where T : Component
	{
		if (go != null)
		{
			T[] components = go.GetComponents<T>();
			for (int i = 0; i < components.Length; i++)
			{
				if (components[i] != null)
				{
					UnityEngine.Object.Destroy(components[i]);
				}
			}
			return go.gameObject.AddComponent<T>();
		}
		return null;
	}

	public static string md5file(string file)
	{
		try
		{
			FileStream fileStream = new FileStream(file, FileMode.Open);
			byte[] array = new MD5CryptoServiceProvider().ComputeHash(fileStream);
			fileStream.Close();
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < array.Length; i++)
			{
				stringBuilder.Append(array[i].ToString("x2"));
			}
			return stringBuilder.ToString();
		}
		catch (Exception ex)
		{
			throw new Exception("md5file() fail, error:" + ex.Message);
		}
	}

	public static long fileLength(string file)
	{
		try
		{
			return Mathf.CeilToInt(new FileInfo(file).Length / 1024);
		}
		catch (Exception ex)
		{
			throw new Exception("fileLength() fail, error:" + ex.Message);
		}
	}

	public static T Add<T>(Transform go) where T : Component
	{
		return Add<T>(go.gameObject);
	}

	public static string KBTOMB(float kbs)
	{
		return (kbs / 1024f).ToString("F2");
	}

	public static GameObject Child(GameObject go, string subnode)
	{
		return Child(go.transform, subnode);
	}

	public static GameObject Child(Transform go, string subnode)
	{
		Transform transform = go.Find(subnode);
		if (transform == null)
		{
			return null;
		}
		return transform.gameObject;
	}

	public static GameObject Peer(GameObject go, string subnode)
	{
		return Peer(go.transform, subnode);
	}

	public static GameObject Peer(Transform go, string subnode)
	{
		Transform transform = go.parent.Find(subnode);
		if (transform == null)
		{
			return null;
		}
		return transform.gameObject;
	}

	public static void ClearChild(Transform go)
	{
		if (!(go == null))
		{
			for (int num = go.childCount - 1; num >= 0; num--)
			{
				UnityEngine.Object.Destroy(go.GetChild(num).gameObject);
			}
		}
	}

	public static string GetFileText(string path)
	{
		return File.ReadAllText(path);
	}

	public static bool IsARM64()
	{
		bool flag = false;
		if (IntPtr.Size == 4)
		{
			return false;
		}
		return true;
	}

	public static string GetMD5String(string str)
	{
		MD5 mD = MD5.Create();
		byte[] bytes = Encoding.UTF8.GetBytes(str);
		return GetbyteToString(mD.ComputeHash(bytes));
	}

	private static string GetbyteToString(byte[] data)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < data.Length; i++)
		{
			stringBuilder.Append(data[i].ToString("x2"));
		}
		return stringBuilder.ToString();
	}

	public static string GetMD5(string s)
	{
		byte[] array = new MD5CryptoServiceProvider().ComputeHash(Encoding.GetEncoding("utf-8").GetBytes(s));
		StringBuilder stringBuilder = new StringBuilder(32);
		for (int i = 0; i < array.Length; i++)
		{
			stringBuilder.Append(array[i].ToString("x").PadLeft(2, '0'));
		}
		return stringBuilder.ToString();
	}

	public static Vector2 WorldToScreenPoint(Vector3 worldPoint)
	{
		return RectTransformUtility.WorldToScreenPoint(Camera.main, worldPoint);
	}
}
