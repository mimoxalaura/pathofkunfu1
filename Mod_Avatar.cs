using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using IEvent;
using UnityEngine;

public class Mod_Avatar : Mod
{
	public const string avatarSuffixMatch = "*.png";

	public const string avatarMiniSuffixMatch = "*__mini.png";

	public const string FullLengthIconName = "_icon";

	public const int FullLengthCountDefault = 0;

	public const int FullLengthCountMax = 99;

	public const int FullLengthSize_Width = 1200;

	public const int FullLengthSize_Height = 1300;

	public const int FullLengthIconSize_Width = 512;

	public const int FullLengthIconSize_Height = 512;

	public static Dictionary<string, Sprite> AvatarModUnitSprites = new Dictionary<string, Sprite>();

	public static Dictionary<int, HashSet<string>> CurrFullLengthAvatarCountDic = new Dictionary<int, HashSet<string>>
	{
		[1] = new HashSet<string>(),
		[2] = new HashSet<string>()
	};

	public static Dictionary<int, int> CurrAllStoryNpcFullLengthMap = new Dictionary<int, int>();

	public static Dictionary<int, int> CurrInnerStoryNpcFullLengthCount = new Dictionary<int, int>
	{
		[1] = 0,
		[2] = 0
	};

	public Dictionary<int, int> StoryNpcFullLengthMap = new Dictionary<int, int>();

	public Dictionary<int, int> FullLengthCount = new Dictionary<int, int>
	{
		[1] = 0,
		[2] = 0
	};

	private int NeedLoadCount;

	public static bool NeedMiniAvatar(CommonAvatarData m_avatardata)
	{
		CreateRoleBodyDataStyle bodyIndex = (CreateRoleBodyDataStyle)m_avatardata.m_bodyIndex;
		if (bodyIndex == CreateRoleBodyDataStyle.Clothes || bodyIndex == CreateRoleBodyDataStyle.FullLength)
		{
			return false;
		}
		return true;
	}

	public static bool IsModsCreatedFullLengthAvatar(int sex, int suffixIndex)
	{
		ModProjShortInfo currEditorProjInfo = ModProjManager.GetCurrEditorProjInfo();
		if (currEditorProjInfo != null && currEditorProjInfo.GetMod(ModType.Avatar) is Mod_Avatar mod_Avatar)
		{
			int fullLengthAvatarCount = mod_Avatar.GetFullLengthAvatarCount(sex);
			if (suffixIndex > 99)
			{
				return suffixIndex <= 99 + fullLengthAvatarCount;
			}
			return false;
		}
		if (CurrFullLengthAvatarCountDic.TryGetValue(sex, out var value))
		{
			int num = Singleton<GDataManager>.Instance.GetAvatarDataDataByKey(11, sex).nameStart + 99 + 1;
			int i;
			for (i = 0; value.Contains((num + i).ToString()); i++)
			{
			}
			if (suffixIndex > 99)
			{
				return suffixIndex <= 99 + i;
			}
			return false;
		}
		return false;
	}

	public static bool IsModsCreatedFullLengthAvatar(int sex, string name)
	{
		return IsModsCreatedFullLengthAvatar(sex, name.Substring(3, 3).ToInt());
	}

	public static int GetCurrModsCreatedFullLengthAvatarCount(int sex)
	{
		ModProjShortInfo currEditorProjInfo = ModProjManager.GetCurrEditorProjInfo();
		if (currEditorProjInfo != null && currEditorProjInfo.GetMod(ModType.Avatar) is Mod_Avatar mod_Avatar)
		{
			return mod_Avatar.GetFullLengthAvatarCount(sex);
		}
		if (CurrFullLengthAvatarCountDic.TryGetValue(sex, out var value))
		{
			int num = Singleton<GDataManager>.Instance.GetAvatarDataDataByKey(11, sex).nameStart + 99 + 1;
			int i;
			for (i = 0; value.Contains((num + i).ToString()); i++)
			{
			}
			return i;
		}
		return 0;
	}

	public static int GetCurrModsStoryNpcFullLengthIndex(int touchId)
	{
		ModProjShortInfo currEditorProjInfo = ModProjManager.GetCurrEditorProjInfo();
		if (currEditorProjInfo != null && currEditorProjInfo.GetMod(ModType.Avatar) is Mod_Avatar mod_Avatar)
		{
			return mod_Avatar.GetStoryNpcFullLengthIndex(touchId);
		}
		if (!CurrAllStoryNpcFullLengthMap.ContainsKey(touchId))
		{
			return 0;
		}
		return CurrAllStoryNpcFullLengthMap[touchId];
	}

	public int GetStoryNpcFullLengthIndex(int touchId)
	{
		if (!StoryNpcFullLengthMap.ContainsKey(touchId))
		{
			return 0;
		}
		return StoryNpcFullLengthMap[touchId];
	}

	public void SetStoryNpcFullLengthIndex(int touchId, int index)
	{
		if (!StoryNpcFullLengthMap.ContainsKey(touchId))
		{
			StoryNpcFullLengthMap.Add(touchId, index);
			EventSystem.Fire(EventName.ModEditor_OnNewSetNpcFullLength);
		}
		StoryNpcFullLengthMap[touchId] = index;
	}

	public int GetFullLengthAvatarCount(int sex)
	{
		return FullLengthCount[sex];
	}

	public void SetFullLengthAvatarCount(int sex, int count)
	{
		FullLengthCount[sex] = count;
	}

	public int GetFullLengthAvatarNextIndex(int sex)
	{
		return GetFullLengthAvatarCount(sex) + MonoSingleton<ModResManager>.Instance.GetAvatarUnitBuildInCount(sex, 11);
	}

	public Mod_Avatar(ModHandle handle)
		: base(handle)
	{
	}

	public override void Init()
	{
	}

	public override bool IsLoadFinish()
	{
		return NeedLoadCount <= 0;
	}

	public override void Load()
	{
		NeedLoadCount = 0;
		LoadAllCustomSprites();
		if (MonoSingleton<ModActiveManager>.Instance.activeAvatarMiniImage)
		{
			string[] allAvatarMiniImagePath = GetAllAvatarMiniImagePath();
			MonoSingleton<ModResManager>.Instance.FindActiveModAvatarMiniImagePath(allAvatarMiniImagePath);
		}
		foreach (KeyValuePair<int, int> item in StoryNpcFullLengthMap)
		{
			if (CurrAllStoryNpcFullLengthMap.ContainsKey(item.Key))
			{
				CurrAllStoryNpcFullLengthMap[item.Key] = item.Value;
			}
			else
			{
				CurrAllStoryNpcFullLengthMap.Add(item.Key, item.Value);
			}
		}
		foreach (int key in CurrAllStoryNpcFullLengthMap.Keys)
		{
			if (Singleton<GDataManager>.Instance.dicTouchData.TryGetValue(key, out var value))
			{
				MonoSingleton<ModResManager>.Instance.ModifyTouchAvatarByMod(ref value);
			}
		}
	}

	public override void Save()
	{
	}

	public override void Dispose()
	{
		UnLoadAllCustomSprites();
		CurrFullLengthAvatarCountDic = new Dictionary<int, HashSet<string>>
		{
			[1] = new HashSet<string>(),
			[2] = new HashSet<string>()
		};
		CurrAllStoryNpcFullLengthMap = new Dictionary<int, int>();
	}

	public void LoadAllCustomSprites()
	{
		string[] allAvatarImagePath = GetAllAvatarImagePath();
		if (allAvatarImagePath == null)
		{
			return;
		}
		string[] array = allAvatarImagePath;
		foreach (string text in array)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text);
			if (text.Contains("FullLength", StringComparison.Ordinal))
			{
				int key = ((!text.Contains("Female", StringComparison.Ordinal)) ? 1 : 2);
				if (!fileNameWithoutExtension.Contains("_icon", StringComparison.Ordinal))
				{
					CurrFullLengthAvatarCountDic[key].Add(fileNameWithoutExtension);
				}
			}
			LoadSprite(text, fileNameWithoutExtension);
		}
	}

	private void LoadSprite(string path, string name)
	{
		NeedLoadCount++;
		if (IsOnProjEdit())
		{
			MonoSingleton<ModResManager>.Instance.LoadSprite(path, delegate(Sprite sprite2)
			{
				ReplaceUnitSprites(sprite2, name);
				NeedLoadCount--;
			});
		}
		else
		{
			Sprite sprite = MonoSingleton<ModResManager>.Instance.LoadEncryptSprite(path);
			ReplaceUnitSprites(sprite, name);
			NeedLoadCount--;
		}
	}

	public string[] GetAllAvatarImagePath()
	{
		string path_dir = base.Handle.Path_dir;
		if (!new DirectoryInfo(path_dir).Exists)
		{
			return null;
		}
		string[] array = (from f in Directory.EnumerateFiles(path_dir, "*.png", SearchOption.AllDirectories)
			where !Path.GetFileName(f).Contains("__mini")
			select f).ToArray();
		if (array.Length > 500)
		{
			Debug.LogError("avatar自定义资源数量过多！");
		}
		return array;
	}

	public void UnLoadAllCustomSprites()
	{
		AvatarModUnitSprites.Clear();
	}

	public void ReplaceUnitSprites(Sprite sprite, string name)
	{
		if (sprite != null)
		{
			AvatarModUnitSprites[name] = sprite;
		}
		else
		{
			AvatarModUnitSprites.Remove(name);
		}
		EventSystem.Fire(EventName.ModEditor_OnAvatarUnitSpriteChange, name, sprite == null);
	}

	public Sprite GetAvatarReplaceUnitSprite(string name)
	{
		AvatarModUnitSprites.TryGetValue(name, out var value);
		return value;
	}

	public string[] GetAllAvatarMiniImagePath()
	{
		string path_dir = base.Handle.Path_dir;
		if (!new DirectoryInfo(path_dir).Exists)
		{
			return null;
		}
		string[] files = Directory.GetFiles(path_dir, "*__mini.png", SearchOption.AllDirectories);
		if (files.Length > 500)
		{
			Debug.LogError("avatar自定义资源数量过多！");
		}
		return files;
	}
}
