using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class AssetBundleManager
{
	private static Dictionary<string, AssetBundle> dictAssetBundle;

	private static Dictionary<string, bool> dicAssetBundleDownloaded;

	public static List<string> listAssetBundleDownloaded;

	public static List<string> listAssetBundleDownloadedMap;

	public static List<string> listAssetBundleDownloadedNow;

	static AssetBundleManager()
	{
		dictAssetBundle = new Dictionary<string, AssetBundle>();
		dicAssetBundleDownloaded = new Dictionary<string, bool>();
		listAssetBundleDownloaded = new List<string>();
		listAssetBundleDownloadedMap = new List<string>();
		listAssetBundleDownloadedNow = new List<string>();
	}

	public static AssetBundle GetAssetBundle(string url)
	{
		if (dictAssetBundle.TryGetValue(url, out var value))
		{
			return value;
		}
		return null;
	}

	public static bool AbIsDownIng(string url)
	{
		return listAssetBundleDownloadedNow.Contains(url);
	}

	public static void AddAbIsDownIng(string url)
	{
		listAssetBundleDownloadedNow.Add(url);
	}

	public static void RemoveAbIsDownIng(string url)
	{
		if (listAssetBundleDownloadedNow.Contains(url))
		{
			listAssetBundleDownloadedNow.Remove(url);
		}
	}

	public static void AddAssetBundle(string url, AssetBundle assetBundle, bool isMap = false)
	{
		if (!dictAssetBundle.ContainsKey(url))
		{
			dictAssetBundle.Add(url, assetBundle);
			if (isMap)
			{
				listAssetBundleDownloadedMap.Add(url);
			}
			dicAssetBundleDownloaded[url] = true;
		}
	}

	public static void DeleteAssetBundle(string url)
	{
		if (!dictAssetBundle.TryGetValue(url, out var value))
		{
			return;
		}
		try
		{
			if ((bool)value)
			{
				value.Unload(unloadAllLoadedObjects: true);
			}
			dictAssetBundle.Remove(url);
			dicAssetBundleDownloaded.Remove(url);
		}
		catch (Exception ex)
		{
			Debug.LogWarning("AssetBundleManager.DeleteAllAssetBundle url=>" + url + " Exception ex=>" + ex.ToString());
		}
	}

	public static void DeleteAllAssetBundle()
	{
		foreach (string item in listAssetBundleDownloaded)
		{
			if (dictAssetBundle.TryGetValue(item, out var value))
			{
				if ((bool)value)
				{
					value.Unload(unloadAllLoadedObjects: true);
				}
				dictAssetBundle.Remove(item);
				dicAssetBundleDownloaded.Remove(item);
			}
		}
		listAssetBundleDownloaded = new List<string>();
		GC.Collect();
	}

	public static void DeleteAllAssetBundleMap()
	{
		foreach (string item in listAssetBundleDownloadedMap)
		{
			if (dictAssetBundle.TryGetValue(item, out var value))
			{
				if ((bool)value)
				{
					value.Unload(unloadAllLoadedObjects: true);
				}
				dictAssetBundle.Remove(item);
				dicAssetBundleDownloaded.Remove(item);
			}
		}
		listAssetBundleDownloadedMap = new List<string>();
		GC.Collect();
	}

	public static Texture LoadAbTexture(string urlPath)
	{
		Texture result = null;
		AssetBundle assetBundle = GetAssetBundle(urlPath.ToLower() + ".unity3d");
		if (assetBundle != null)
		{
			string fileName = GetFileName(urlPath);
			result = assetBundle.LoadAsset(fileName, typeof(Texture)) as Texture;
		}
		return result;
	}

	public static T LoadAbAsset<T>(string urlPath) where T : UnityEngine.Object
	{
		T result = null;
		AssetBundle assetBundle = GetAssetBundle(urlPath.ToLower() + ".unity3d");
		if (assetBundle != null)
		{
			string fileName = GetFileName(urlPath);
			return assetBundle.LoadAsset(fileName, typeof(T)) as T;
		}
		return result;
	}

	public static GameObject LoadAbPrefabs(string urlPath)
	{
		GameObject result = null;
		AssetBundle assetBundle = GetAssetBundle(urlPath.ToLower() + ".unity3d");
		if (assetBundle != null)
		{
			string fileName = GetFileName(urlPath);
			result = assetBundle.LoadAsset(fileName, typeof(GameObject)) as GameObject;
		}
		return result;
	}

	public static IEnumerator DownloadAssetBundle(string urlPath, ThreadPriority level, bool isMap = false)
	{
		_ = urlPath.ToLower() + ".unity3d";
		yield return null;
	}

	public static void UnloadAll()
	{
		try
		{
			foreach (AssetBundle value in dictAssetBundle.Values)
			{
				if (value != null)
				{
					value.Unload(unloadAllLoadedObjects: false);
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("AssetBundleManager.UnloadAll Exception ex=>" + ex.ToString());
			Resources.UnloadUnusedAssets();
		}
		dictAssetBundle = new Dictionary<string, AssetBundle>();
		dicAssetBundleDownloaded = new Dictionary<string, bool>();
	}

	public static string GetFileName(string path)
	{
		string text = path;
		int num = path.LastIndexOf("/");
		if (num != -1)
		{
			text = text.Substring(num + 1);
		}
		return text.Split('.')[0];
	}
}
