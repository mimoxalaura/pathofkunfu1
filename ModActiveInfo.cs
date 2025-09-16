using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Steamworks;
using UnityEngine;

public class ModActiveInfo : IHandleModable
{
	public PublishedFileId_t publishedFileId;

	public long m_rtimeUpdated;

	public bool isActive;

	public int order = -1;

	[JsonIgnore]
	public bool isDebugMod;

	[JsonIgnore]
	public bool IsExportMod => SteamHelper.IsExportMod(publishedFileId);

	[JsonIgnore]
	public Dictionary<ModType, IModable> modables { get; set; } = new Dictionary<ModType, IModable>();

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
		if (!isDebugMod)
		{
			MonoSingleton<SteamWorkshop>.Instance.ReqQuerySingleWorkshopItemDetail(publishedFileId, delegate(SteamUGCDetails_t detail)
			{
				m_rtimeUpdated = detail.m_rtimeUpdated;
			});
		}
	}

	public void ReleaseModables()
	{
		foreach (IModable value in modables.Values)
		{
			value.Dispose();
		}
		if (!isDebugMod)
		{
			modables.Clear();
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
		Debug.LogError("生效模组无法再创建新部件");
		return null;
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

	public bool IsModProjDebug()
	{
		if (isDebugMod)
		{
			return false;
		}
		if (!ModProjManager.IsDebugging)
		{
			return false;
		}
		return ModProjManager.currDebugModProj.workshopItemId == publishedFileId;
	}
}
