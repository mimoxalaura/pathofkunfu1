using System;
using System.IO;
using Common;
using Steamworks;
using UnityEngine;

public static class SteamHelper
{
	public const string KeyValueName_Tags = "tags";

	public const string KeyValueName_Author = "Author";

	public const string KeyValueName_Encrypt = "Encrypt";

	public static ulong m_SteamID
	{
		get
		{
			if (!SteamManager.Initialized)
			{
				return 0uL;
			}
			return SteamApps.GetAppOwner().m_SteamID;
		}
	}

	public static ulong m_SteamUserID
	{
		get
		{
			if (!SteamManager.Initialized)
			{
				return 0uL;
			}
			return SteamUser.GetSteamID().m_SteamID;
		}
	}

	public static uint m_AccountId
	{
		get
		{
			if (!SteamManager.Initialized)
			{
				return 0u;
			}
			return SteamApps.GetAppOwner().GetAccountID().m_AccountID;
		}
	}

	public static string m_SteamName
	{
		get
		{
			if (!SteamManager.Initialized)
			{
				return string.Empty;
			}
			return SteamFriends.GetPersonaName();
		}
	}

	public static ulong m_PurchaseTime
	{
		get
		{
			if (!SteamManager.Initialized)
			{
				return 0uL;
			}
			return SteamApps.GetEarliestPurchaseUnixTime(new AppId_t(MonoSingleton<SteamEntry>.Instance.MyAppId));
		}
	}

	public static bool IsDebugBranch
	{
		get
		{
			string currentBetaName = GetCurrentBetaName();
			if (currentBetaName == null)
			{
				return false;
			}
			if (currentBetaName.Equals("unityEdior") || currentBetaName.Contains("neibucheshi"))
			{
				return true;
			}
			return false;
		}
	}

	public static bool HasDLC_deluxe()
	{
		if (!SteamManager.Initialized)
		{
			return false;
		}
		return SteamWorkshop.IsDLCAvailability(MonoSingleton<SteamEntry>.Instance.DLCAppId_deluxe);
	}

	public static string GetCurrentBetaName()
	{
		if (!SteamManager.Initialized)
		{
			return null;
		}
		SteamApps.GetCurrentBetaName(out var pchName, 128);
		return pchName;
	}

	public static string GetCurrentGameLanguage()
	{
		if (!SteamManager.Initialized)
		{
			return "schinese";
		}
		return SteamApps.GetCurrentGameLanguage();
	}

	public static bool IsGameLanguage(GameLanguage lan)
	{
		if (!SteamManager.Initialized)
		{
			return Enum.GetName(typeof(GameLanguage), lan) == "schinese";
		}
		string currentGameLanguage = SteamApps.GetCurrentGameLanguage();
		return Enum.GetName(typeof(GameLanguage), lan) == currentGameLanguage;
	}

	public static bool IsExportMod(PublishedFileId_t publishedFileId)
	{
		return MonoSingleton<ModProjManager>.Instance.GetCurrExportModIdList().Contains(publishedFileId);
	}

	public static string SelectWinFolder(string title, string defaultPath)
	{
		return OpenDialogDir.OpenWinDialogToGetFolder(title, defaultPath?.Replace('\\', '/'));
	}

	public static string SelectWinFile(string title, string suffix = "*.*")
	{
		return FileDialog.OpenFile("文件(" + suffix + ")\0" + suffix + "\0", title, suffix);
	}

	public static string SelectWinModPackageFile(string title, string suffix = "*.modpkg")
	{
		return FileDialog.OpenFile("模组包(" + suffix + ")\0" + suffix + "\0", title, suffix);
	}

	public static string SelectWinImageFile(string title, string suffix = "*.png;*.jpg")
	{
		return FileDialog.OpenFile("图片文件(" + suffix + ")\0" + suffix + "\0", title, suffix);
	}

	public static string SelectSaveImageFile(string fileName, string title, string suffix = "*.png")
	{
		return FileDialog.OpenFileDialogToSave(string.Copy(fileName), "图片文件(" + suffix + ")\0" + suffix + "\0", title, "");
	}

	public static void SaveTextureToPng(Texture2D texture, string fileFullName)
	{
		try
		{
			byte[] buffer = (texture.isReadable ? texture.EncodeToPNG() : CopyTexture(texture).EncodeToPNG());
			using FileStream output = File.Open(fileFullName, FileMode.Create);
			using BinaryWriter binaryWriter = new BinaryWriter(output);
			binaryWriter.Write(buffer);
		}
		catch (Exception ex)
		{
			Debug.LogError($"SaveTextureToPng with exception '{ex.InnerException}'：'{ex.Message}.");
		}
	}

	public static Texture2D CopyTexture(Texture2D source)
	{
		RenderTexture temporary = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.Default, RenderTextureReadWrite.Linear);
		Graphics.Blit(source, temporary);
		RenderTexture active = RenderTexture.active;
		RenderTexture.active = temporary;
		Texture2D texture2D = new Texture2D(source.width, source.height);
		texture2D.ReadPixels(new Rect(0f, 0f, temporary.width, temporary.height), 0, 0);
		texture2D.Apply();
		RenderTexture.active = active;
		RenderTexture.ReleaseTemporary(temporary);
		return texture2D;
	}

	public static Texture2D ResizeTexture(Texture2D source, float resizeScale = 1f)
	{
		Texture2D texture2D = (source.isReadable ? source : CopyTexture(source));
		if (resizeScale == 1f)
		{
			return texture2D;
		}
		int width = Mathf.CeilToInt((float)source.width * resizeScale) / 4 * 4;
		int height = Mathf.CeilToInt((float)source.height * resizeScale) / 4 * 4;
		Texture2D texture2D2 = new Texture2D(width, height);
		for (int i = 0; i < texture2D2.height; i++)
		{
			for (int j = 0; j < texture2D2.width; j++)
			{
				Color pixelBilinear = texture2D.GetPixelBilinear((float)j / (float)texture2D2.width, (float)i / (float)texture2D2.height);
				texture2D2.SetPixel(j, i, pixelBilinear);
			}
		}
		texture2D2.Apply();
		return texture2D2;
	}

	public static long CalculateFolderSize(string folderPath)
	{
		if (!Directory.Exists(folderPath))
		{
			return 0L;
		}
		long num = 0L;
		try
		{
			string[] files = Directory.GetFiles(folderPath);
			for (int i = 0; i < files.Length; i++)
			{
				FileInfo fileInfo = new FileInfo(files[i]);
				num += fileInfo.Length;
			}
			files = Directory.GetDirectories(folderPath);
			foreach (string folderPath2 in files)
			{
				num += CalculateFolderSize(folderPath2);
			}
		}
		catch (UnauthorizedAccessException)
		{
			Debug.LogError("没有权限访问文件夹 " + folderPath + "。");
		}
		catch (Exception ex2)
		{
			Debug.LogError("计算文件夹 " + folderPath + " 大小时出现错误: " + ex2.Message);
		}
		return num;
	}

	public static string FormatBytes(ulong bytes)
	{
		string[] array = new string[5] { "Byte", "KB", "MB", "GB", "TB" };
		int num = 0;
		double num2 = bytes;
		if (bytes > 1024)
		{
			num = 0;
			while (bytes / 1024 != 0)
			{
				num2 = (double)bytes / 1024.0;
				num++;
				bytes /= 1024;
			}
		}
		return $"{num2:0.##}{array[num]}";
	}

	public static void EncryptDirectoryFilesTo(string sourceDirectory, string destDirectory)
	{
		if (string.IsNullOrEmpty(sourceDirectory) || string.IsNullOrEmpty(destDirectory) || !Directory.Exists(sourceDirectory))
		{
			return;
		}
		try
		{
			if (!Directory.Exists(destDirectory))
			{
				FileUtil.CreateDirectory(destDirectory);
			}
			string[] files = Directory.GetFiles(sourceDirectory);
			foreach (string text in files)
			{
				string text2 = Path.Combine(destDirectory, text.Substring(sourceDirectory.Length + 1));
				if (Path.GetExtension(text2) == ".mod")
				{
					FileUtil.CopyFile(text, text2, overwrite: true);
				}
				else
				{
					Singleton<PersistentManager>.Instance.EncryptFile(text, text2);
				}
			}
			files = Directory.GetDirectories(sourceDirectory);
			foreach (string text3 in files)
			{
				string destDirectory2 = Path.Combine(destDirectory, text3.Substring(sourceDirectory.Length + 1));
				EncryptDirectoryFilesTo(text3, destDirectory2);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError($"EncryptDirectoryFilesTo with exception '{ex.InnerException}'：'{ex.Message}.");
		}
	}
}
