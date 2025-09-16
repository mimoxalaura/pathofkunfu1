using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using DaVikingCode.AssetPacker;
using GProject.Data;
using UnityEngine;

[DisallowMultipleComponent]
public class ModResManager : MonoSingleton<ModResManager>
{
	public static string modResExName = "_mod";

	public AssetPacker avatarAssetPacker;

	private bool assetPackerInited;

	private Dictionary<int, Dictionary<int, List<string>>> avatarUnitSpriteNameDic;

	private Dictionary<string, string> currActiveModMiniImageFileDic = new Dictionary<string, string>();

	private Dictionary<string, Sprite> WorkshopItemPreviewSpriteCache = new Dictionary<string, Sprite>();

	private void Start()
	{
		InitAssetPacker();
	}

	public void ClearModRes()
	{
		if (avatarAssetPacker != null)
		{
			avatarAssetPacker.Dispose();
		}
		currActiveModMiniImageFileDic.Clear();
		avatarUnitSpriteNameDic = null;
		ResetConfigs();
	}

	public void ResetConfigs()
	{
		if (Mod_Avatar.CurrAllStoryNpcFullLengthMap.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, TouchData> item in Singleton<GDataManager>.Instance.dicTouchData_orignal)
		{
			int key = item.Key;
			if (Singleton<GDataManager>.Instance.dicTouchData.TryGetValue(key, out var _))
			{
				Singleton<GDataManager>.Instance.dicTouchData[key] = item.Value;
			}
		}
	}

	private void InitAvatarUnitSpriteNames()
	{
		avatarUnitSpriteNameDic = new Dictionary<int, Dictionary<int, List<string>>>();
		int num = Enum.GetNames(typeof(CreateRoleBodyDataStyle)).Length;
		int sex;
		for (sex = 1; sex <= 2; sex++)
		{
			avatarUnitSpriteNameDic[sex] = new Dictionary<int, List<string>>();
			for (int i = 0; i < num; i++)
			{
				avatarUnitSpriteNameDic[sex][i] = new List<string>();
				AvatarData avatarDataDataByKey = Singleton<GDataManager>.Instance.GetAvatarDataDataByKey(i, sex);
				int nameStart = avatarDataDataByKey.nameStart;
				int num2 = int.Parse(avatarDataDataByKey.imageAll);
				for (int j = 1; j <= num2; j++)
				{
					string item = avatarDataDataByKey.GetIdByIndex(j).ToString();
					avatarUnitSpriteNameDic[sex][i].Add(item);
				}
				if (i != 11)
				{
					continue;
				}
				Mod_Avatar.CurrInnerStoryNpcFullLengthCount[sex] = avatarUnitSpriteNameDic[sex][i].Count;
				int currModsCreatedFullLengthAvatarCount = Mod_Avatar.GetCurrModsCreatedFullLengthAvatarCount(sex);
				int num3 = 100;
				for (int k = num3; k < num3 + currModsCreatedFullLengthAvatarCount; k++)
				{
					string item2 = (nameStart + k).ToString();
					avatarUnitSpriteNameDic[sex][i].Add(item2);
				}
				avatarUnitSpriteNameDic[sex][i].Sort(delegate(string a, string b)
				{
					if (a == b)
					{
						return 0;
					}
					bool flag = Mod_Avatar.IsModsCreatedFullLengthAvatar(sex, a);
					bool flag2 = Mod_Avatar.IsModsCreatedFullLengthAvatar(sex, b);
					if (flag == flag2)
					{
						if (!flag)
						{
							int num4 = a.Substring(3, 3).ToInt();
							int num5 = b.Substring(3, 3).ToInt();
							if (num4 > 99 && num5 > 99)
							{
								if (a.ToInt() >= b.ToInt())
								{
									return -1;
								}
								return 1;
							}
							if (a.ToInt() <= b.ToInt())
							{
								return -1;
							}
							return 1;
						}
						if (flag)
						{
							if (a.ToInt() >= b.ToInt())
							{
								return -1;
							}
							return 1;
						}
					}
					return flag2.CompareTo(flag);
				});
			}
		}
	}

	public int GetStoryNpcFullLengthIndex(int touchId)
	{
		int currModsStoryNpcFullLengthIndex = Mod_Avatar.GetCurrModsStoryNpcFullLengthIndex(touchId);
		if (currModsStoryNpcFullLengthIndex == 0)
		{
			return GetOriginalStoryNpcFullLengthIndex(touchId);
		}
		return currModsStoryNpcFullLengthIndex;
	}

	public int GetOriginalStoryNpcFullLengthIndex(int touchId)
	{
		if (!Singleton<GDataManager>.Instance.dicTouchData_orignal.TryGetValue(touchId, out var value))
		{
			return 0;
		}
		string avatarData = value.avatarData;
		if (string.IsNullOrEmpty(avatarData))
		{
			return 0;
		}
		AvatarSavaJsonData avatarSavaData = Singleton<CreateRoleDataManager>.Instance.GetAvatarSavaData(avatarData);
		if (avatarSavaData.m_avatarData.Count <= 11)
		{
			return 0;
		}
		return avatarSavaData.m_avatarData[11].m_imageName.ToInt();
	}

	public void ModifyTouchAvatarByMod(ref TouchData origin)
	{
		if (Mod_Avatar.CurrAllStoryNpcFullLengthMap.TryGetValue(origin.id, out var value))
		{
			string avatarData = origin.avatarData;
			string avatarData2 = MonoSingleton<ModResManager>.Instance.ModifyAvatarStrByFullLenthIndex(avatarData, value);
			origin.avatarData = avatarData2;
		}
	}

	public string ModifyAvatarStrByFullLenthIndex(string avatarName, int fullLengthIndex)
	{
		if (string.IsNullOrEmpty(avatarName))
		{
			return avatarName;
		}
		string[] localAllDataTips = Singleton<CreateRoleDataManager>.Instance.LocalAllDataTips;
		AvatarSavaJsonData avatarSavaData = Singleton<CreateRoleDataManager>.Instance.GetAvatarSavaData(avatarName);
		int sex = avatarSavaData.m_sex;
		if (avatarSavaData.m_avatarData.Count > 11)
		{
			avatarSavaData.m_avatarData[11].m_imageName = fullLengthIndex.ToString();
		}
		else
		{
			CreateRoleAvatarData createRoleAvatarData = new CreateRoleAvatarData();
			createRoleAvatarData.m_style = 11;
			createRoleAvatarData.m_sex = sex;
			createRoleAvatarData.m_imageName = fullLengthIndex.ToString();
			createRoleAvatarData.m_showName = Singleton<LanguageManager>.Instance.GetTextByKey("AvatarPartName_" + createRoleAvatarData.m_style);
			avatarSavaData.m_avatarData.Add(createRoleAvatarData);
		}
		string text = localAllDataTips[0] + avatarSavaData.m_dataName + ";" + localAllDataTips[1] + "1;" + localAllDataTips[2] + "0;" + localAllDataTips[3] + sex + ";";
		for (int i = 0; i < avatarSavaData.m_avatarData.Count; i++)
		{
			CreateRoleAvatarData createRoleAvatarData2 = avatarSavaData.m_avatarData[i];
			text = text + localAllDataTips[i + 4] + createRoleAvatarData2.m_imageName + "/" + createRoleAvatarData2.m_offset.ToJsonString() + ";";
		}
		return text;
	}

	public void DelFullLengthAvatarUnitSpriteName(int sex, string name)
	{
		if (avatarUnitSpriteNameDic != null)
		{
			avatarUnitSpriteNameDic[sex][11].Remove(name);
		}
	}

	public string GetFullLengthAvatarUnitSpriteNewName(int sex, int index)
	{
		if (avatarUnitSpriteNameDic == null)
		{
			InitAvatarUnitSpriteNames();
		}
		AvatarData avatarDataDataByKey = Singleton<GDataManager>.Instance.GetAvatarDataDataByKey(11, sex);
		int nameStart = avatarDataDataByKey.nameStart;
		int num = int.Parse(avatarDataDataByKey.imageAll);
		int num2 = index - num + 99 + 1;
		return (nameStart + num2).ToString();
	}

	public void AddFullLengthAvatarUnitSpriteNewName(int sex, string name)
	{
		if (!avatarUnitSpriteNameDic[sex][11].Contains(name))
		{
			avatarUnitSpriteNameDic[sex][11].Insert(0, name);
		}
	}

	public int GetAvatarUnitBuildInCount(int sex, int tag)
	{
		return int.Parse(Singleton<GDataManager>.Instance.GetAvatarDataDataByKey(tag, sex).imageAll);
	}

	public List<string> GetAvatarUnitSpriteNamesByTag(int sex, int tag)
	{
		if (avatarUnitSpriteNameDic == null)
		{
			InitAvatarUnitSpriteNames();
		}
		return avatarUnitSpriteNameDic[sex][tag];
	}

	public string GetAvatarUnitSpriteName(int sex, int tag, int index)
	{
		List<string> avatarUnitSpriteNamesByTag = GetAvatarUnitSpriteNamesByTag(sex, tag);
		if (avatarUnitSpriteNamesByTag.Count <= index)
		{
			Debug.LogError($"GetAvatarUnitSpriteName error:{sex}, {tag}, {index}");
			return string.Empty;
		}
		return avatarUnitSpriteNamesByTag[index];
	}

	public int GetAvatarUnitIndexByModIndex(int sex, int tag, int index_onMod)
	{
		if (tag != 11)
		{
			return index_onMod;
		}
		return 99 + index_onMod;
	}

	public int GetAvatarUnitSpriteIndexByModIndex(int sex, int tag, int index_onMod)
	{
		if (tag != 11)
		{
			return index_onMod;
		}
		return GetAvatarUnitBuildInCount(sex, tag) + index_onMod;
	}

	public int GetAvatarUnitSpriteCount(int sex, int tag)
	{
		if (tag == 11)
		{
			return MonoSingleton<ModResManager>.Instance.GetRoleCanUseFullLengthAvatarNames(sex).Count;
		}
		return GetAvatarUnitSpriteNamesByTag(sex, tag).Count;
	}

	public List<string> GetRoleCanUseFullLengthAvatarNames(int sex)
	{
		AvatarData avatarDataDataByKey = Singleton<GDataManager>.Instance.GetAvatarDataDataByKey(11, sex);
		List<int> list = avatarDataDataByKey.noShowImageIndex.ToIntList(';');
		List<string> avatarUnitSpriteNamesByTag = MonoSingleton<ModResManager>.Instance.GetAvatarUnitSpriteNamesByTag(sex, 11);
		List<string> list2 = new List<string>();
		for (int i = 0; i < avatarUnitSpriteNamesByTag.Count; i++)
		{
			string text = avatarUnitSpriteNamesByTag[i];
			int item = text.ToInt() - avatarDataDataByKey.nameStart;
			if (!list.Contains(item))
			{
				list2.Add(text);
			}
		}
		return list2;
	}

	public string GetRoleCanUseFullLengthAvatarNames(int sex, int index)
	{
		return (Singleton<GDataManager>.Instance.GetAvatarDataDataByKey(11, sex).nameStart + index).ToString();
	}

	public int GetRoleCanUseFullLengthAvatarIndex(int sex, string name)
	{
		AvatarData avatarDataDataByKey = Singleton<GDataManager>.Instance.GetAvatarDataDataByKey(11, sex);
		if (string.IsNullOrEmpty(name))
		{
			return 0;
		}
		return name.ToInt() - avatarDataDataByKey.nameStart;
	}

	public Sprite GetAvatarUnitSprite(int tag, string name, bool isMini = false)
	{
		if (isMini)
		{
			return GetModAvatarPackSprite(name);
		}
		return GetModAvatarUnitSprite(tag, name);
	}

	public Sprite GetModAvatarUnitSprite(int tag, string name)
	{
		Mod_Avatar.AvatarModUnitSprites.TryGetValue(name, out var value);
		return value;
	}

	public bool IsFulllengthAvatarExist(int sex, int suffixIndex)
	{
		int avatarId = 11;
		List<string> avatarUnitSpriteNamesByTag = GetAvatarUnitSpriteNamesByTag(sex, avatarId);
		string item = (Singleton<GDataManager>.Instance.GetAvatarDataDataByKey(avatarId, sex).nameStart + suffixIndex).ToString();
		return avatarUnitSpriteNamesByTag.Contains(item);
	}

	private void InitAssetPacker()
	{
		if (!assetPackerInited)
		{
			avatarAssetPacker = base.gameObject.AddComponent<AssetPacker>();
			avatarAssetPacker.pixelsPerUnit = 100f;
			avatarAssetPacker.useCache = false;
			assetPackerInited = true;
		}
	}

	public void FindActiveModAvatarMiniImagePath(string[] files)
	{
		foreach (string text in files)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text);
			currActiveModMiniImageFileDic[fileNameWithoutExtension] = text;
		}
	}

	public Sprite GetModAvatarPackSprite(string name)
	{
		if (avatarAssetPacker != null)
		{
			return avatarAssetPacker.GetSprite(name);
		}
		return null;
	}

	public IEnumerator GenModAvatarPacker(int reduceScale = 1)
	{
		bool isDone = false;
		try
		{
			string[] files = currActiveModMiniImageFileDic.Values.ToArray();
			avatarAssetPacker.Dispose();
			avatarAssetPacker.OnProcessCompleted.AddListener(delegate
			{
				isDone = true;
			});
			avatarAssetPacker.AddTexturesToPack(files, reduceScale);
			avatarAssetPacker.Process();
		}
		catch (Exception ex)
		{
			isDone = true;
			throw new Exception("GenModAvatarPacker error:" + ex.Message);
		}
		yield return new WaitUntil(() => isDone);
	}

	public void ClearWorkshopItemPreviewSpriteCache()
	{
		WorkshopItemPreviewSpriteCache.Clear();
	}

	public void LoadWorkshopItemPreviewSprite(string url, Action<Sprite> callback)
	{
		if (url == null)
		{
			return;
		}
		if (WorkshopItemPreviewSpriteCache.TryGetValue(url, out var value))
		{
			callback(value);
		}
		LoadSprite(url, delegate(Sprite sprite)
		{
			if (!(sprite == null))
			{
				WorkshopItemPreviewSpriteCache[url] = sprite;
				callback(sprite);
			}
		});
	}

	public void LoadSprite(string url, Action<Sprite> callback)
	{
		HttpUtil.Instance.DownloadImage_unAB(url, callback);
	}

	public void LoadTexture(string url, Action<Texture2D> callback)
	{
		HttpUtil.Instance.DownloadTexture_unAB(url, callback);
	}

	public Texture2D LoadEncryptTexture(string url)
	{
		try
		{
			byte[] array = Singleton<PersistentManager>.Instance.DeEncryptFile(url);
			if (array == null)
			{
				return null;
			}
			using MemoryStream stream = new MemoryStream(array);
			using Image image = Image.FromStream(stream);
			Texture2D texture2D = ((image.Width % 4 != 0 || image.Height % 4 != 0) ? new Texture2D(16, 16, TextureFormat.RGBA32, mipChain: false) : new Texture2D(16, 16, TextureFormat.DXT1, mipChain: false));
			if (!texture2D.LoadImage(array, markNonReadable: true))
			{
				Debug.LogErrorFormat("Texture2D create error url:{0}", url);
				return null;
			}
			return texture2D;
		}
		catch (Exception ex)
		{
			throw new Exception("LoadEncryptTexture error:" + ex.Message);
		}
	}

	public Sprite LoadEncryptSprite(string url)
	{
		Texture2D texture2D = LoadEncryptTexture(url);
		return Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), new Vector2(0.5f, 0.5f), 100f, 0u, SpriteMeshType.FullRect, Vector4.zero, generateFallbackPhysicsShape: false);
	}
}
