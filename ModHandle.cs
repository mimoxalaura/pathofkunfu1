using System;
using System.Text;
using Steamworks;
using UnityEngine;

public class ModHandle
{
	public ModType Type { get; set; }

	public string Name => Enum.GetName(typeof(ModType), Type);

	public string Path_modFile
	{
		get
		{
			if (Path_dir != null)
			{
				return Path_dir + Name + ".mod";
			}
			return null;
		}
	}

	public string Path_dir
	{
		get
		{
			if (ProjInfo != null)
			{
				return MonoSingleton<ModProjManager>.Instance.GetModProjPath(ProjInfo) + "/Source/" + Name + "/";
			}
			if (ActiveInfo != null)
			{
				string pchFolder;
				if (ActiveInfo.isDebugMod)
				{
					pchFolder = ModProjManager.currDebugModProj.contentPath;
				}
				else if (ActiveInfo.IsExportMod)
				{
					pchFolder = MonoSingleton<ModProjManager>.Instance.GetExportModPath(ActiveInfo.publishedFileId);
				}
				else
				{
					SteamUGC.GetItemInstallInfo(ActiveInfo.publishedFileId, out var _, out pchFolder, 255u, out var _);
				}
				return pchFolder + "/" + Name + "/";
			}
			return null;
		}
	}

	public long UpdatedTime
	{
		get
		{
			if (ProjInfo != null)
			{
				return ProjInfo.lastEditorTime;
			}
			if (ActiveInfo != null)
			{
				if (ActiveInfo.isDebugMod)
				{
					return ModProjManager.currDebugModProj.lastEditorTime;
				}
				return ActiveInfo.m_rtimeUpdated;
			}
			return 0L;
		}
	}

	public bool IsExist => FileUtil.IsExistsFile(Path_modFile);

	public ModProjShortInfo ProjInfo { get; set; }

	public ModActiveInfo ActiveInfo { get; set; }

	public ModHandle(ModType type, ModProjShortInfo projInfo)
	{
		Type = type;
		ProjInfo = projInfo;
		ActiveInfo = null;
	}

	public ModHandle(ModType type, ModActiveInfo activeInfo)
	{
		Type = type;
		ActiveInfo = activeInfo;
		ProjInfo = null;
	}

	public IModable Load(ModType type)
	{
		if (!IsExist)
		{
			return Mod.New(this);
		}
		IModable modable = null;
		bool succ = false;
		switch (type)
		{
		case ModType.Avatar:
			modable = Singleton<PersistentManager>.Instance.GetObject<Mod_Avatar>(Path_modFile, Encoding.UTF8, out succ);
			break;
		case ModType.Task:
			modable = Singleton<PersistentManager>.Instance.GetObject<Mod_Task>(Path_modFile, Encoding.UTF8, out succ);
			break;
		case ModType.World:
			modable = Singleton<PersistentManager>.Instance.GetObject<Mod_World>(Path_modFile, Encoding.UTF8, out succ);
			break;
		}
		if (!succ)
		{
			Debug.LogError("工程" + ProjInfo.name + "中的mod:" + Name + "加载失败");
			return null;
		}
		modable.Handle = this;
		if (modable.guid == null)
		{
			modable.guid = Guid.NewGuid().ToString("N");
		}
		modable.Load();
		return modable;
	}

	public bool Save(IModable modable)
	{
		if (ActiveInfo != null)
		{
			return false;
		}
		if (!FileUtil.IsExistsDirectory(Path_dir))
		{
			FileUtil.CreateDirectory(Path_dir);
		}
		bool result = false;
		switch (modable.Handle.Type)
		{
		case ModType.Avatar:
			result = Singleton<PersistentManager>.Instance.SetObject(Path_modFile, modable as Mod_Avatar);
			break;
		case ModType.Task:
			result = Singleton<PersistentManager>.Instance.SetObject(Path_modFile, modable as Mod_Task);
			break;
		case ModType.World:
			result = Singleton<PersistentManager>.Instance.SetObject(Path_modFile, modable as Mod_World);
			break;
		}
		modable.Save();
		return result;
	}
}
