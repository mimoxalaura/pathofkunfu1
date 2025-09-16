using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Steamworks;
using UnityEngine;

public class ModProjShortInfo : IHandleModable
{
	[JsonIgnore]
	public UGCQueryHandle_t currUGCQueryHandle = UGCQueryHandle_t.Invalid;

	[JsonIgnore]
	public UGCUpdateHandle_t currUGCUpdateHandle = UGCUpdateHandle_t.Invalid;

	public string guid { get; set; }

	[JsonIgnore]
	public string guid_old { get; set; }

	public PublishedFileId_t workshopItemId { get; set; }

	public PublishedFileId_t exportModId { get; set; }

	public ulong exportModSize { get; set; }

	public string name { get; set; } = "Mod名称";

	public ulong authorId { get; set; }

	public string authorName { get; set; } = "作者名称";

	public string desc { get; set; } = "Mod描述";

	public string tags { get; set; } = "标签1,标签2";

	[JsonIgnore]
	public string contentPath { get; set; } = "content";

	public string previewImageName { get; set; } = "preview.png";

	[JsonIgnore]
	public string previewImagePath { get; set; } = "preview.png";

	public long creatTime { get; set; }

	public long lastEditorTime { get; set; }

	public long lastPublishTime { get; set; }

	public string version { get; set; } = "1.0.0";

	[JsonIgnore]
	public string changeNotes { get; set; } = "changeNotes";

	[JsonIgnore]
	public bool privatePublish { get; set; } = true;

	[JsonIgnore]
	public bool encryptPublish { get; set; } = true;

	[JsonIgnore]
	public bool isEncryptPacking { get; set; }

	[JsonIgnore]
	public Dictionary<ModType, IModable> modables { get; set; } = new Dictionary<ModType, IModable>();

	public ModProjShortInfo()
	{
	}

	public ModProjShortInfo(string _name, string _desc)
	{
		if (guid == null)
		{
			guid = Guid.NewGuid().ToString("N");
		}
		name = _name;
		desc = _desc;
		if (creatTime <= 0)
		{
			creatTime = TimeTool.Now();
		}
		authorId = SteamHelper.m_SteamID;
		authorName = SteamHelper.m_SteamName;
	}

	public void Verify(Action succ = null, Action fail = null)
	{
		if (authorName != SteamHelper.m_SteamName)
		{
			UIManager.Instance.ShowUI<UITip>().ShowTip("", "检测到该模组原作者并非当前Steam用户!进行保存将会把工程视为新的创意工坊物品，对工程进行发布也不会对原来的创意工坊物品进行更新了。\n是否确定继续？", delegate
			{
				guid_old = guid;
				guid = Guid.NewGuid().ToString("N");
				creatTime = TimeTool.Now();
				lastPublishTime = TimeTool.Now();
				authorId = SteamHelper.m_SteamID;
				authorName = SteamHelper.m_SteamName;
				workshopItemId = PublishedFileId_t.Invalid;
				succ?.Invoke();
			}, fail);
		}
		else
		{
			succ?.Invoke();
		}
	}

	public void LoadModables()
	{
		modables.Clear();
		foreach (ModType value in Enum.GetValues(typeof(ModType)))
		{
			IModable modable = new ModHandle(value, this).Load(value);
			if (modable != null)
			{
				modables.Add(value, modable);
			}
		}
	}

	public void ReleaseModables()
	{
		foreach (IModable value in modables.Values)
		{
			value.Dispose();
		}
	}

	public bool AllModablesLoadFinish()
	{
		foreach (IModable value in modables.Values)
		{
			if (!value.IsLoadFinish())
			{
				return false;
			}
		}
		return true;
	}

	public IModable GenMod(ModType type)
	{
		if (HasMod(type))
		{
			return GetMod(type);
		}
		IModable modable = Mod.New(new ModHandle(type, this));
		modables.Add(type, modable);
		return modable;
	}

	public bool HasMod(ModType type)
	{
		IModable value;
		return modables.TryGetValue(type, out value);
	}

	public IModable GetMod(ModType type)
	{
		modables.TryGetValue(type, out var value);
		return value;
	}

	public bool IsPublished()
	{
		return workshopItemId != PublishedFileId_t.Invalid;
	}

	public string GetWorkshopItemIdStr()
	{
		if (!IsPublished())
		{
			return "未发布";
		}
		return workshopItemId.ToString();
	}

	public string GetSteamUrl()
	{
		if (!IsPublished())
		{
			return string.Empty;
		}
		return $"steam://url/CommunityFilePage/{workshopItemId}";
	}

	public void GoToSteamPage()
	{
		if (IsPublished())
		{
			Application.OpenURL(GetSteamUrl());
		}
	}

	public string[] GetTags()
	{
		if (tags.Contains(','))
		{
			return tags.ToStringArray();
		}
		if (tags.Contains('，'))
		{
			return tags.ToStringArray('，');
		}
		return new string[1] { tags };
	}

	public PublishedFileId_t GenExportModId()
	{
		if (exportModId != PublishedFileId_t.Invalid)
		{
			return exportModId;
		}
		if (creatTime <= 0)
		{
			creatTime = TimeTool.Now();
		}
		if (guid == null)
		{
			guid = Guid.NewGuid().ToString("N");
		}
		int hashCode = guid.GetHashCode();
		hashCode = Math.Abs(hashCode);
		string text = creatTime.ToString();
		ulong value = $"{hashCode}{text.Substring(4, text.Length - 5)}".ToUlong();
		exportModId = new PublishedFileId_t(value);
		return exportModId;
	}
}
