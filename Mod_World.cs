using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using SpringGUI;
using UnityEngine;

public class Mod_World : Mod
{
	public const int MapBuffIconSize_Width = 64;

	public const int MapBuffIconSize_Height = 64;

	public const int LipsImageSize_Width = 752;

	public const int LipsImageSize_Height = 752;

	public const string MapBuffFileName = "MapBuff";

	public const string LipsImageFileName = "LipsImage";

	public static Dictionary<string, Sprite> WorldModCustomSprites = new Dictionary<string, Sprite>();

	public static Dictionary<string, MapBufferData> AllModMapBufferDatas = new Dictionary<string, MapBufferData>();

	public static List<CaptureLipsNode> AllCaptureLipsDatas = new List<CaptureLipsNode>();

	[JsonConverter(typeof(PolyJsonConverter))]
	public CaptureLipsNode mCaptureLipsData = new CaptureLipsNode(null, 0);

	public Dictionary<string, MapBufferData> MapBufferDatas_BuildIn = new Dictionary<string, MapBufferData>();

	public Dictionary<string, MapBufferData> MapBufferDatas_Custom = new Dictionary<string, MapBufferData>();

	private int NeedLoadCount;

	public static Sprite GetModCustomSprite(string name)
	{
		Dictionary<string, Sprite> worldModCustomSprites = WorldModCustomSprites;
		if (!string.IsNullOrEmpty(name) && worldModCustomSprites.TryGetValue(name, out var value))
		{
			return value;
		}
		return null;
	}

	public Mod_World(ModHandle handle)
		: base(handle)
	{
	}

	public override void Init()
	{
		MapBufferDatas_BuildIn.Clear();
		foreach (KeyValuePair<string, MapBufferData> mapBufferDatum in Singleton<GDataManager>.Instance.m_mapBufferData)
		{
			MapBufferDatas_BuildIn.Add(mapBufferDatum.Key, mapBufferDatum.Value);
		}
		MapBufferDatas_Custom.Clear();
	}

	public override bool IsLoadFinish()
	{
		return NeedLoadCount <= 0;
	}

	public override void Load()
	{
		NeedLoadCount = 0;
		LoadAllCustomSprites();
		ReSetLipsParent(mCaptureLipsData);
		AllCaptureLipsDatas.Add(mCaptureLipsData);
		if (Singleton<GDataManager>.Instance.m_mapBufferData != null)
		{
			foreach (KeyValuePair<string, MapBufferData> mapBufferDatum in Singleton<GDataManager>.Instance.m_mapBufferData)
			{
				if (!MapBufferDatas_BuildIn.ContainsKey(mapBufferDatum.Key))
				{
					MapBufferDatas_BuildIn.Add(mapBufferDatum.Key, mapBufferDatum.Value);
				}
			}
		}
		foreach (KeyValuePair<string, MapBufferData> item in MapBufferDatas_BuildIn)
		{
			if (AllModMapBufferDatas.ContainsKey(item.Key))
			{
				AllModMapBufferDatas[item.Key] = item.Value;
			}
			else
			{
				AllModMapBufferDatas.Add(item.Key, item.Value);
			}
		}
		foreach (KeyValuePair<string, MapBufferData> item2 in MapBufferDatas_Custom)
		{
			if (!AllModMapBufferDatas.ContainsKey(item2.Key))
			{
				AllModMapBufferDatas.Add(item2.Key, item2.Value);
			}
		}
	}

	public override void Save()
	{
	}

	public override void Dispose()
	{
		UnLoadAllCustomSprites();
		AllCaptureLipsDatas.Clear();
		AllModMapBufferDatas.Clear();
	}

	private void ReSetLipsParent(UITreeData node)
	{
		foreach (UITreeData childNode in node.ChildNodes)
		{
			childNode.Parent = node;
			ReSetLipsParent(childNode);
		}
	}

	public MapBufferData CreateNewMapBuff()
	{
		MapBufferData mapBufferData = new MapBufferData();
		mapBufferData.name = "名字";
		mapBufferData.des = "描述";
		mapBufferData.icon = "mapbuff/buff_default";
		mapBufferData.time = "-1";
		mapBufferData.id = Guid.NewGuid().ToString("N");
		MapBufferDatas_Custom.Add(mapBufferData.id, mapBufferData);
		return mapBufferData;
	}

	public void DelMapBuff(MapBufferData data)
	{
		if (MapBufferDatas_BuildIn.ContainsKey(data.id))
		{
			MapBufferDatas_BuildIn.Remove(data.id);
		}
		else
		{
			MapBufferDatas_Custom.Remove(data.id);
		}
		RemoveCustomBuffIconImage(data);
	}

	public void ResetMapBuff(MapBufferData data)
	{
		if (data.id != null && MapBufferDatas_BuildIn.ContainsKey(data.id) && Singleton<GDataManager>.Instance.m_mapBufferData.TryGetValue(data.id, out var value))
		{
			data.name = value.name;
			data.des = value.des;
			RemoveCustomBuffIconImage(data);
		}
	}

	public MapBufferData GetMapBufferData(string id)
	{
		if (MapBufferDatas_Custom.TryGetValue(id, out var value))
		{
			return value;
		}
		if (MapBufferDatas_BuildIn.TryGetValue(id, out value))
		{
			return value;
		}
		return null;
	}

	public void RemoveCustomBuffIconImage(MapBufferData data)
	{
		WorldModCustomSprites.Remove(data.GetModBuffIconName());
		MonoSingleton<ModProjManager>.Instance.DelModProjMapBuffIcon(data, ModProjManager.GetCurrEditorProjInfo());
	}

	public string[] GetAllImagePath()
	{
		string path_dir = base.Handle.Path_dir;
		if (!new DirectoryInfo(path_dir).Exists)
		{
			return null;
		}
		string[] files = Directory.GetFiles(path_dir, "*.png", SearchOption.AllDirectories);
		if (files.Length > 500)
		{
			Debug.LogError("world自定义资源数量过多！");
		}
		return files;
	}

	public void LoadAllCustomSprites()
	{
		string[] allImagePath = GetAllImagePath();
		if (allImagePath != null)
		{
			string[] array = allImagePath;
			foreach (string path in array)
			{
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path);
				LoadSprite(path, fileNameWithoutExtension);
			}
		}
	}

	private void LoadSprite(string path, string name)
	{
		NeedLoadCount++;
		if (IsOnProjEdit())
		{
			MonoSingleton<ModResManager>.Instance.LoadSprite(path, delegate(Sprite sprite2)
			{
				SetCustomSprites(sprite2, name);
				NeedLoadCount--;
			});
		}
		else
		{
			Sprite sprite = MonoSingleton<ModResManager>.Instance.LoadEncryptSprite(path);
			SetCustomSprites(sprite, name);
			NeedLoadCount--;
		}
	}

	public void SetCustomSprites(Sprite sprite, string name)
	{
		if (sprite != null)
		{
			WorldModCustomSprites[name] = sprite;
		}
		else
		{
			WorldModCustomSprites.Remove(name);
		}
	}

	public void UnLoadAllCustomSprites()
	{
		WorldModCustomSprites.Clear();
	}
}
