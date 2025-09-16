using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using Common;
using Cysharp.Threading.Tasks;
using IEvent;
using Steamworks;
using UnityEngine;

[DisallowMultipleComponent]
public class ModProjManager : MonoSingleton<ModProjManager>
{
	public const string MODPROJROOTPATHKEY = "MODPROJROOTPATHKEY";

	public const string rootPathFolderDefaultName = "ModWorkSpace_JHL";

	public const string modContentFolderName = "Content";

	public const string modProjSourceFolderName = "Source";

	public const string modProjTempFolderName = "Temp";

	public const string modProjSuffix = "modproj";

	public const string modSuffix = "mod";

	public const string modInfoDefaultName = "ModInfo";

	public const string modProjDefaultFolderName = "ModProj_";

	public const string modPackageSuffix = "modpkg";

	public const string previewImageDefaultName = "preview";

	public const string avatarReplaceFolderName = "Avatar";

	public const string avatarSuffix = ".png";

	public const string avatarMiniExtrname = "__mini";

	private const bool encryptMod = true;

	public static ModProjShortInfo currDebugModProj;

	private static string currDebugModProjDesc = string.Empty;

	[SerializeField]
	private string projRootPath;

	private List<ModProjShortInfo> modProjShortInfoList = new List<ModProjShortInfo>();

	private GUIStyle debug_guiStyle = new GUIStyle();

	private Dictionary<PublishedFileId_t, WorkshopItemInfo> exportModShortInfoListCache = new Dictionary<PublishedFileId_t, WorkshopItemInfo>();

	public static bool IsEditing => GetCurrEditorProjInfo() != null;

	public static bool IsDebugging => currDebugModProj != null;

	public static List<ModProjShortInfo> GetModProjShortInfoList()
	{
		MonoSingleton<ModProjManager>.Instance.LoadModProjInfoList();
		return MonoSingleton<ModProjManager>.Instance.modProjShortInfoList;
	}

	public static string GetModProjRootPathDefault()
	{
		return Application.dataPath.Substring(0, 3) + "ModWorkSpace_JHL";
	}

	public static ModProjShortInfo GetCurrEditorProjInfo()
	{
		return UIModProjEditor.currModProjInfo;
	}

	[ContextMenu("清除mod根目录记录数据", false)]
	private void Test_RemoveRootPathStorge()
	{
	}

	private void Start()
	{
		debug_guiStyle.fontSize = (int)(0.01953125f * (float)Screen.height);
		debug_guiStyle.normal.textColor = new Color(145f, 115f, 0f, 125f);
		InitModProjRootPath();
		LoadModProjInfoList();
	}

	private void OnGUI()
	{
		if (IsDebugging)
		{
			GUI.Label(new Rect(20f, 50f, 300f, 200f), currDebugModProjDesc, debug_guiStyle);
		}
	}

	public string GetModProjRootPath()
	{
		if (!string.IsNullOrEmpty(projRootPath) && Directory.Exists(projRootPath))
		{
			return projRootPath;
		}
		string text = LocalStorage.GetString("MODPROJROOTPATHKEY");
		if (string.IsNullOrEmpty(text))
		{
			text = GetModProjRootPathDefault();
			SetModProjRootPath(text);
		}
		return text;
	}

	public void SetModProjRootPath(string path)
	{
		if (!string.IsNullOrEmpty(path))
		{
			LocalStorage.SetString("MODPROJROOTPATHKEY", path);
			projRootPath = path;
		}
	}

	private void InitModProjRootPath()
	{
		projRootPath = GetModProjRootPath();
		if (!FileUtil.IsExistsDirectory(projRootPath))
		{
			FileUtil.CreateDirectory(projRootPath);
		}
	}

	public void LoadModProjInfoList()
	{
		if (string.IsNullOrEmpty(projRootPath))
		{
			InitModProjRootPath();
		}
		DirectoryInfo directoryInfo = new DirectoryInfo(projRootPath);
		if (!directoryInfo.Exists)
		{
			return;
		}
		modProjShortInfoList.Clear();
		DirectoryInfo[] directories = directoryInfo.GetDirectories();
		for (int i = 0; i < directories.Length; i++)
		{
			string[] files = Directory.GetFiles(directories[i].FullName, "ModInfo.modproj", SearchOption.TopDirectoryOnly);
			if (files.Length != 0)
			{
				if (files.Length > 1)
				{
					Debug.LogError("modInfo 文件不唯一");
				}
				bool succ;
				ModProjShortInfo item = Singleton<PersistentManager>.Instance.GetObject<ModProjShortInfo>(files[0], Encoding.UTF8, out succ, compress: true, verify: false);
				if (succ)
				{
					modProjShortInfoList.Add(item);
				}
				else
				{
					Debug.LogError("modInfo 文件读取失败:" + files[0]);
				}
			}
		}
	}

	public Dictionary<string, bool> GetModProjFolderNameDic()
	{
		if (string.IsNullOrEmpty(projRootPath))
		{
			InitModProjRootPath();
		}
		Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
		DirectoryInfo directoryInfo = new DirectoryInfo(projRootPath);
		if (!directoryInfo.Exists)
		{
			return dictionary;
		}
		DirectoryInfo[] directories = directoryInfo.GetDirectories();
		foreach (DirectoryInfo directoryInfo2 in directories)
		{
			dictionary.Add(directoryInfo2.Name, value: true);
		}
		return dictionary;
	}

	public string GenNewModProjFolderName()
	{
		Dictionary<string, bool> modProjFolderNameDic = GetModProjFolderNameDic();
		string text = string.Empty;
		for (int i = 0; i < 256; i++)
		{
			text = "ModProj_" + $"{i:D4}";
			if (!modProjFolderNameDic.ContainsKey(text))
			{
				break;
			}
		}
		return text;
	}

	public string FindModProjFolderName(ModProjShortInfo _info)
	{
		if (string.IsNullOrEmpty(projRootPath))
		{
			InitModProjRootPath();
		}
		DirectoryInfo directoryInfo = new DirectoryInfo(projRootPath);
		if (!directoryInfo.Exists)
		{
			return null;
		}
		DirectoryInfo[] directories = directoryInfo.GetDirectories();
		foreach (DirectoryInfo directoryInfo2 in directories)
		{
			string[] files = Directory.GetFiles(directoryInfo2.FullName, "ModInfo.modproj", SearchOption.TopDirectoryOnly);
			if (files.Length != 0)
			{
				if (files.Length > 1)
				{
					Debug.Log("modInfo 文件不唯一");
				}
				bool succ;
				ModProjShortInfo modProjShortInfo = Singleton<PersistentManager>.Instance.GetObject<ModProjShortInfo>(files[0], Encoding.UTF8, out succ, compress: true, verify: false);
				if (!succ)
				{
					Debug.LogError("modInfo 文件读取失败:" + files[0]);
					return null;
				}
				if (_info.guid == modProjShortInfo.guid || _info.guid_old == modProjShortInfo.guid)
				{
					return directoryInfo2.Name;
				}
			}
		}
		return null;
	}

	public string GetModProjPath(ModProjShortInfo info)
	{
		string text = FindModProjFolderName(info);
		return projRootPath + "/" + text;
	}

	public bool SaveModProjInfo(ModProjShortInfo info, string projPath)
	{
		info.lastEditorTime = TimeTool.Now();
		if (!FileUtil.IsExistsDirectory(projPath))
		{
			UIManager.Instance.ShowGetItemAddToList(null, "模组项目保存失败：" + projPath, 0L);
			return false;
		}
		string path = projPath + "/ModInfo.modproj";
		return Singleton<PersistentManager>.Instance.SetObject(path, info, compress: true, verify: false);
	}

	public ModProjShortInfo CreateModProj(string projName, string desc)
	{
		string text = GenNewModProjFolderName();
		if (string.IsNullOrEmpty(text))
		{
			UIManager.Instance.ShowGetItemAddToList(null, "创建失败：当前ModProj 数量过多，请整理", 0L);
			return null;
		}
		string text2 = projRootPath + "/" + text;
		FileUtil.CreateDirectory(text2);
		ModProjShortInfo modProjShortInfo = new ModProjShortInfo(projName, desc);
		modProjShortInfoList.Add(modProjShortInfo);
		SaveModProjInfo(modProjShortInfo, text2);
		string path = text2 + "/Content";
		if (!FileUtil.IsExistsDirectory(path))
		{
			FileUtil.CreateDirectory(path);
		}
		string path2 = text2 + "/Source";
		if (!FileUtil.IsExistsDirectory(path2))
		{
			FileUtil.CreateDirectory(path2);
		}
		string path3 = text2 + "/Temp";
		if (!FileUtil.IsExistsDirectory(path3))
		{
			FileUtil.CreateDirectory(path3);
		}
		EventSystem.Fire(EventName.ModProj_OnCreateNew);
		return modProjShortInfo;
	}

	public async UniTask SaveModProj(ModProjShortInfo info, bool block = false)
	{
		if (block)
		{
			UIModSaving.OpenView();
		}
		string projPath = GetModProjPath(info);
		await UniTask.SwitchToThreadPool();
		if (SaveModProjInfo(info, projPath))
		{
			foreach (IModable value in info.modables.Values)
			{
				try
				{
					value.Handle.Save(value);
				}
				catch (Exception ex)
				{
					string text = "error 模组工程保存时出错， 出错子模块:" + value.Handle.Name;
					Debug.LogError(text + ex.Message);
					UIManager.Instance.ShowGetItemAddToList(null, text, 0L);
				}
			}
		}
		await UniTask.SwitchToMainThread();
		if (block)
		{
			UIModSaving.CloseView();
		}
		UIManager.Instance.ShowGetItemAddToList(null, "保存成功", 0L);
	}

	public void DelModProj(ModProjShortInfo info)
	{
		modProjShortInfoList.Remove(info);
		string modProjPath = GetModProjPath(info);
		if (!projRootPath.Equals(modProjPath) && FileUtil.IsExistsDirectory(modProjPath))
		{
			FileUtil.DeleteDirectory(modProjPath);
		}
	}

	public void CopyModProjTo(ModProjShortInfo info, string targetPath)
	{
		if (!string.IsNullOrEmpty(targetPath))
		{
			string text = FindModProjFolderName(info);
			FileUtil.CopyDirectory(projRootPath + "/" + text, targetPath + "/" + text);
			OpenDialogDir.OpenWinFolder(targetPath, text);
		}
	}

	public void CopyToModProjPreviewImage(ModProjShortInfo info, string sourcePath)
	{
		string modProjPath = GetModProjPath(info);
		string extension = Path.GetExtension(sourcePath);
		string text = "preview" + extension;
		FileUtil.CopyFile(sourcePath, modProjPath + "/" + text, overwrite: true);
		info.previewImageName = text;
		SaveModProjInfo(info, modProjPath);
	}

	public string GetModProjPreviewImagePath(ModProjShortInfo info)
	{
		return GetModProjPath(info) + "/" + info.previewImageName;
	}

	public async UniTaskVoid PublishModProjToSteam(ModProjShortInfo info)
	{
		if (SteamManager.Initialized)
		{
			string projPath = GetModProjPath(info);
			string contentPath = projPath + "/Content";
			string sourcePath = projPath + "/Source";
			info.contentPath = contentPath;
			info.previewImagePath = projPath + "/" + info.previewImageName;
			bool isOpenSource = !info.encryptPublish;
			info.isEncryptPacking = true;
			await UniTask.Yield();
			await UniTask.SwitchToThreadPool();
			FileUtil.DeleteAllDirectoryFiles(contentPath);
			if (isOpenSource)
			{
				string text = contentPath + "/ModProj_";
				FileUtil.CreateDirectory(text);
				FileUtil.CreateDirectory(text + "/Content");
				FileUtil.CopyDirectoryFiles(projPath, text, ".exe|.bat|.modpkg");
				FileUtil.CopyDirectory(sourcePath, text + "/Source");
			}
			SteamHelper.EncryptDirectoryFilesTo(sourcePath, contentPath);
			await UniTask.SwitchToMainThread();
			info.isEncryptPacking = false;
			if (info.workshopItemId == PublishedFileId_t.Invalid)
			{
				MonoSingleton<SteamWorkshop>.Instance.ReqCreateWorkshopItem(info);
			}
			else
			{
				MonoSingleton<SteamWorkshop>.Instance.ReqUpdateWorkshopItem(info);
			}
		}
	}

	public void OnModProjCreateFinish(ModProjShortInfo info)
	{
		string modProjPath = GetModProjPath(info);
		SaveModProjInfo(info, modProjPath);
	}

	public void OnModProjPublishFinish(ModProjShortInfo info)
	{
	}

	public void DebugModProj(ModProjShortInfo info)
	{
		string modProjPath = GetModProjPath(info);
		string text = modProjPath + "/Content";
		string sourceDirectory = modProjPath + "/Source";
		info.contentPath = text;
		FileUtil.DeleteAllDirectoryFiles(text);
		SteamHelper.EncryptDirectoryFilesTo(sourceDirectory, text);
		SetModProjDebugState(info);
	}

	public void SetModProjDebugState(ModProjShortInfo info)
	{
		if (info != null)
		{
			currDebugModProjDesc = "DebugMod:" + info.name + "\n读取或创建档案进行模组测试\n再次进入模组编辑界面可退出测试模式";
			if (!IsDebugging)
			{
				UIManager.Instance.ShowGetItemAddToList(null, "进入模组测试模式", 0L);
				MonoSingleton<ModActiveManager>.Instance.SetDirty();
			}
			currDebugModProj = info;
		}
		else if (IsDebugging)
		{
			UIManager.Instance.ShowGetItemAddToList(null, "已退出模组测试模式", 0L);
			MonoSingleton<ModActiveManager>.Instance.SetDirty();
			currDebugModProj = info;
			MonoSingleton<ModActiveManager>.Instance.CheckActiveModsLoad();
		}
	}

	public string GetAvatarModPath_Replace(CommonAvatarData m_avatardata, string projPath)
	{
		string text = Enum.GetName(typeof(CreateRoleBodyDataStyle), m_avatardata.m_bodyIndex);
		string text2 = ((m_avatardata.m_sex == 1) ? "Male" : "Female");
		return projPath + "/Source/Avatar/" + text + "/" + text2;
	}

	public string CheckAvatarModPath_Replace(CommonAvatarData m_avatardata, string projPath)
	{
		string avatarModPath_Replace = GetAvatarModPath_Replace(m_avatardata, projPath);
		if (!FileUtil.IsExistsDirectory(avatarModPath_Replace))
		{
			FileUtil.CreateDirectory(avatarModPath_Replace);
		}
		return avatarModPath_Replace;
	}

	public string CopyToModProj_Temp(string name, ModProjShortInfo info, string sourcePath)
	{
		string text = GetModProjPath(info) + "/Temp";
		if (!FileUtil.IsExistsDirectory(text))
		{
			FileUtil.CreateDirectory(text);
		}
		string extension = Path.GetExtension(sourcePath);
		string text2 = name + extension;
		string text3 = text + "/" + text2;
		FileUtil.CopyFile(sourcePath, text3, overwrite: true);
		return text3;
	}

	public string CopyToModProjAvatarImage(CommonAvatarData m_avatardata, ModProjShortInfo info, string sourcePath)
	{
		string modProjPath = GetModProjPath(info);
		string text = CheckAvatarModPath_Replace(m_avatardata, modProjPath);
		string extension = Path.GetExtension(sourcePath);
		string text2 = m_avatardata.m_imageName + extension;
		string text3 = text + "/" + text2;
		FileUtil.CopyFile(sourcePath, text3, overwrite: true);
		if (Mod_Avatar.NeedMiniAvatar(m_avatardata))
		{
			string text4 = m_avatardata.m_imageName + "__mini" + extension;
			string targetPath_mini = text + "/" + text4;
			MonoSingleton<ModResManager>.Instance.LoadTexture(sourcePath, delegate(Texture2D texure)
			{
				if (!(texure == null))
				{
					SteamHelper.SaveTextureToPng(SteamHelper.ResizeTexture(texure, 0.1f), targetPath_mini);
				}
			});
		}
		return text3;
	}

	public void RemoveModProjAvatarImage(CommonAvatarData m_avatardata, ModProjShortInfo info)
	{
		string modProjPath = GetModProjPath(info);
		string text = CheckAvatarModPath_Replace(m_avatardata, modProjPath);
		FileUtil.DeleteFile(text + "/" + m_avatardata.m_imageName + ".png");
		FileUtil.DeleteFile(text + "/" + m_avatardata.m_imageName + "__mini.png");
		if (m_avatardata.m_bodyIndex == 11)
		{
			FileUtil.DeleteFile(text + "/" + m_avatardata.GetFullLengthIconName() + ".png");
		}
	}

	public void CopyAvatarModOriginImageTo(Sprite sprite, string fileFullName)
	{
		if (!string.IsNullOrEmpty(fileFullName) && !(sprite == null) && !(sprite.texture == null))
		{
			SteamHelper.SaveTextureToPng(sprite.texture, fileFullName);
		}
	}

	public string GetWorldModMapBuffPath(string projPath)
	{
		string text = UIModEditor_World.GetCurrEditorWorldModInfo().Handle.Name;
		return projPath + "/Source/" + text + "/MapBuff";
	}

	public string CheckWorldModMapBuffPath(string projPath)
	{
		string worldModMapBuffPath = GetWorldModMapBuffPath(projPath);
		if (!FileUtil.IsExistsDirectory(worldModMapBuffPath))
		{
			FileUtil.CreateDirectory(worldModMapBuffPath);
		}
		return worldModMapBuffPath;
	}

	public string CopyToModProjMapBuffIcon(MapBufferData buffData, ModProjShortInfo info, string sourcePath)
	{
		string modProjPath = GetModProjPath(info);
		string text = CheckWorldModMapBuffPath(modProjPath);
		string text2 = string.Concat(str1: Path.GetExtension(sourcePath), str0: buffData.GetModBuffIconName());
		string text3 = text + "/" + text2;
		FileUtil.CopyFile(sourcePath, text3, overwrite: true);
		return text3;
	}

	public void DelModProjMapBuffIcon(MapBufferData buffData, ModProjShortInfo info)
	{
		string modProjPath = GetModProjPath(info);
		string text = CheckWorldModMapBuffPath(modProjPath);
		string text2 = buffData.GetModBuffIconName() + ".png";
		FileUtil.DeleteFile(text + "/" + text2);
	}

	public string GetWorldModLipsImagePath(string projPath)
	{
		string text = UIModEditor_World.GetCurrEditorWorldModInfo().Handle.Name;
		return projPath + "/Source/" + text + "/LipsImage";
	}

	public string CheckWorldModLipsImagePath(string projPath)
	{
		string worldModLipsImagePath = GetWorldModLipsImagePath(projPath);
		if (!FileUtil.IsExistsDirectory(worldModLipsImagePath))
		{
			FileUtil.CreateDirectory(worldModLipsImagePath);
		}
		return worldModLipsImagePath;
	}

	public string CopyToModProjLipsImage(CaptureLipsNode lipsNode, ModProjShortInfo info, string sourcePath)
	{
		string modProjPath = GetModProjPath(info);
		string text = CheckWorldModLipsImagePath(modProjPath);
		string text2 = string.Concat(str1: Path.GetExtension(sourcePath), str0: lipsNode.guid);
		string text3 = text + "/" + text2;
		FileUtil.CopyFile(sourcePath, text3, overwrite: true);
		return text3;
	}

	public void DelModProjLipsImage(CaptureLipsNode lipsNode, ModProjShortInfo info)
	{
		string modProjPath = GetModProjPath(info);
		string text = CheckWorldModLipsImagePath(modProjPath);
		string text2 = lipsNode.guid + ".png";
		FileUtil.DeleteFile(text + "/" + text2);
	}

	public async UniTask ExportProjToMod(ModProjShortInfo info)
	{
		string projPath = GetModProjPath(info);
		string contentPath = projPath + "/Content";
		string sourcePath = projPath + "/Source";
		info.contentPath = contentPath;
		info.previewImagePath = projPath + "/" + info.previewImageName;
		await UniTask.Yield();
		await UniTask.SwitchToThreadPool();
		try
		{
			info.GenExportModId();
			info.exportModSize = (ulong)SteamHelper.CalculateFolderSize(sourcePath);
			if (FileUtil.IsExistsFile(info.previewImagePath))
			{
				FileInfo fileInfo = new FileInfo(info.previewImagePath);
				info.exportModSize += (ulong)fileInfo.Length;
			}
			SaveModProjInfo(info, projPath);
			FileUtil.DeleteAllDirectoryFiles(contentPath);
			SteamHelper.EncryptDirectoryFilesTo(sourcePath, contentPath);
			FileUtil.CopyFile(projPath + "/ModInfo.modproj", contentPath + "/ModInfo.modproj", overwrite: true);
			if (FileUtil.IsExistsFile(info.previewImagePath))
			{
				FileUtil.CopyFile(info.previewImagePath, contentPath + "/" + info.previewImageName, overwrite: true);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError($"ExportProjToMod with exception '{ex.InnerException}'：'{ex.Message}.");
			await UniTask.SwitchToMainThread();
			UIManager.Instance.ShowGetItemAddToList(null, "外部模组打包出错，可能存在文件访问限制", 0L);
			return;
		}
		string packageName = info.name + ".modpkg";
		string packagePath = projPath + "/" + packageName;
		if (FileUtil.IsExistsFile(packagePath))
		{
			FileUtil.DeleteFile(packagePath);
		}
		try
		{
			ZipFile.CreateFromDirectory(contentPath, packagePath, System.IO.Compression.CompressionLevel.Optimal, includeBaseDirectory: true, Encoding.UTF8);
		}
		catch (Exception ex2)
		{
			Debug.LogError($"ZipFile.CreateFromDirectory with exception '{ex2.InnerException}'：'{ex2.Message}.");
			await UniTask.SwitchToMainThread();
			UIManager.Instance.ShowGetItemAddToList(null, "外部模组打包出错 " + packageName, 0L);
			return;
		}
		await UniTask.SwitchToMainThread();
		FileUtil.DeleteAllDirectoryFiles(contentPath);
		OpenDialogDir.OpenWinFolder(Path.GetDirectoryName(packagePath), Path.GetFileName(packagePath));
		UIManager.Instance.ShowGetItemAddToList(null, "外部模组包 " + packageName + " 生成完毕", 0L);
	}

	public async UniTask ImportModPackage(string pkgFile)
	{
		if (!FileUtil.IsExistsFile(pkgFile))
		{
			return;
		}
		string text = CheckExportModRootPath();
		if (!FileUtil.IsExistsDirectory(text))
		{
			return;
		}
		try
		{
			ZipFile.ExtractToDirectory(pkgFile, text, Encoding.UTF8, overwrite: true);
			string text2 = text + "/Content";
			string path = text2 + "/ModInfo.modproj";
			if (!FileUtil.IsExistsFile(path))
			{
				UIManager.Instance.ShowGetItemAddToList(null, "外部模组包导入失败，文件不完整", 0L);
				return;
			}
			bool succ;
			ModProjShortInfo modProjShortInfo = Singleton<PersistentManager>.Instance.GetObject<ModProjShortInfo>(path, Encoding.UTF8, out succ, compress: true, verify: false);
			if (!succ)
			{
				UIManager.Instance.ShowGetItemAddToList(null, "外部模组包导入失败，文件不完整", 0L);
				return;
			}
			if (exportModShortInfoListCache.TryGetValue(modProjShortInfo.exportModId, out var value))
			{
				UIManager.Instance.ShowUI<UITip>().ShowTip("", $"当前本地模组中已存在该模组:\n{value.m_rgchTitle}\nID:{value.m_nPublishedFileId}\n若想更新请先删除该模组的旧版本.", null, null, hideCancelBtn: true);
				FileUtil.DeleteDirectory(text2);
				return;
			}
			FileUtil.ReNameFolder(text2, modProjShortInfo.exportModId.ToString());
			MonoSingleton<ModActiveManager>.Instance.OnSubscribeWorkshopItem(modProjShortInfo.exportModId);
		}
		catch (Exception ex)
		{
			Debug.LogError($"ZipFile.ExtractToDirectory with exception '{ex.InnerException}'：'{ex.Message}.");
			await UniTask.SwitchToMainThread();
			return;
		}
		await UniTask.Yield();
	}

	public void DelExportMod(WorkshopItemInfo info)
	{
		FileUtil.DeleteDirectory(GetExportModPath(info.m_nPublishedFileId));
		if (exportModShortInfoListCache.ContainsKey(info.m_nPublishedFileId))
		{
			exportModShortInfoListCache.Remove(info.m_nPublishedFileId);
		}
		MonoSingleton<ModActiveManager>.Instance.OnUnSubscribeWorkshopItem(info.m_nPublishedFileId);
	}

	public static string GetExportModRootPath()
	{
		return Path.GetDirectoryName(Application.dataPath) + "/Mod";
	}

	public static string CheckExportModRootPath()
	{
		string exportModRootPath = GetExportModRootPath();
		if (!FileUtil.IsExistsDirectory(exportModRootPath))
		{
			FileUtil.CreateDirectory(exportModRootPath);
		}
		return exportModRootPath;
	}

	public string GetExportModPath(PublishedFileId_t m_nPublishedFileId)
	{
		if (exportModShortInfoListCache.TryGetValue(m_nPublishedFileId, out var value))
		{
			return value.exportModPath;
		}
		string exportModRootPath = GetExportModRootPath();
		return $"{exportModRootPath}/{m_nPublishedFileId}";
	}

	public List<WorkshopItemInfo> GetCurrExportModList()
	{
		List<WorkshopItemInfo> list = new List<WorkshopItemInfo>();
		DirectoryInfo directoryInfo = new DirectoryInfo(CheckExportModRootPath());
		if (!directoryInfo.Exists)
		{
			return list;
		}
		DirectoryInfo[] directories = directoryInfo.GetDirectories();
		foreach (DirectoryInfo directoryInfo2 in directories)
		{
			string[] files = Directory.GetFiles(directoryInfo2.FullName, "ModInfo.modproj", SearchOption.TopDirectoryOnly);
			if (files.Length == 0)
			{
				continue;
			}
			if (files.Length > 1)
			{
				Debug.Log("modInfo 文件不唯一");
			}
			bool succ;
			ModProjShortInfo modProjShortInfo = Singleton<PersistentManager>.Instance.GetObject<ModProjShortInfo>(files[0], Encoding.UTF8, out succ, compress: true, verify: false);
			if (succ)
			{
				if (!exportModShortInfoListCache.TryGetValue(modProjShortInfo.exportModId, out var value))
				{
					value = new WorkshopItemInfo(modProjShortInfo);
					exportModShortInfoListCache.Add(modProjShortInfo.exportModId, value);
				}
				list.Add(value);
				value.exportModPath = GetExportModRootPath() + "/" + directoryInfo2.Name;
			}
			else
			{
				Debug.LogError("modInfo 文件读取失败:" + files[0]);
			}
		}
		return list;
	}

	public List<PublishedFileId_t> GetCurrExportModIdList()
	{
		return (from x in GetCurrExportModList()
			select x.m_nPublishedFileId).ToList();
	}

	public WorkshopItemInfo GetExportModInfo(PublishedFileId_t m_nPublishedFileId)
	{
		foreach (WorkshopItemInfo currExportMod in GetCurrExportModList())
		{
			if (currExportMod.m_nPublishedFileId == m_nPublishedFileId)
			{
				return currExportMod;
			}
		}
		return null;
	}
}
