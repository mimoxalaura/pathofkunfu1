using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using ICSharpCode.SharpZipLib.Core;
using ICSharpCode.SharpZipLib.Zip;
using UnityEngine;

public static class FileUtil
{
	public static Encoding encoding = Encoding.UTF8;

	public static void UnZip(string sourceArchiveFileName, string destinationDirectoryName)
	{
		System.IO.Compression.ZipFile.ExtractToDirectory(sourceArchiveFileName, destinationDirectoryName, Encoding.GetEncoding("GBK"), overwrite: true);
	}

	public static void UnZip(string sourceArchiveFileName, string password, string destinationDirectoryName)
	{
		ICSharpCode.SharpZipLib.Zip.ZipFile zipFile = new ICSharpCode.SharpZipLib.Zip.ZipFile(File.OpenRead(sourceArchiveFileName));
		if (!string.IsNullOrEmpty(password))
		{
			zipFile.Password = password;
		}
		foreach (ZipEntry item in zipFile)
		{
			if (!item.IsFile)
			{
				CreateDirectory(Path.Combine(destinationDirectoryName, item.Name));
			}
		}
		byte[] buffer = new byte[4096];
		string text = null;
		foreach (ZipEntry item2 in zipFile)
		{
			if (!item2.IsFile)
			{
				continue;
			}
			text = Path.Combine(destinationDirectoryName, item2.Name);
			if (Singleton<GDataManager>.Instance.threadPool != null)
			{
				Singleton<GDataManager>.Instance.threadPool.EnqueueWorkItem(SaveZipChildFile, zipFile, item2, text);
				continue;
			}
			using Stream stream = zipFile.GetInputStream(item2);
			using Stream destination = File.Create(text);
			StreamUtils.Copy(stream, destination, buffer);
			stream.Close();
			stream.Dispose();
		}
	}

	public static void SaveZipChildFile(ICSharpCode.SharpZipLib.Zip.ZipFile zf, ZipEntry zipEntry, string savePath)
	{
		if (zf == null || zipEntry == null || string.IsNullOrEmpty(savePath) || !zipEntry.IsFile)
		{
			return;
		}
		byte[] buffer = new byte[4096];
		using Stream source = zf.GetInputStream(zipEntry);
		using Stream destination = File.Create(savePath);
		StreamUtils.Copy(source, destination, buffer);
	}

	public static void CreateZip(string outPathname, string password, string folderName)
	{
		using FileStream baseOutputStream = File.Create(outPathname);
		using ZipOutputStream zipOutputStream = new ZipOutputStream(baseOutputStream);
		zipOutputStream.SetLevel(3);
		zipOutputStream.Password = password;
		int folderOffset = folderName.Length + ((!folderName.EndsWith("\\")) ? 1 : 0);
		CompressFolder(folderName, zipOutputStream, folderOffset);
	}

	private static void CompressFolder(string path, ZipOutputStream zipStream, int folderOffset)
	{
		string[] files = Directory.GetFiles(path);
		foreach (string obj in files)
		{
			FileInfo fileInfo = new FileInfo(obj);
			zipStream.PutNextEntry(new ZipEntry(ZipEntry.CleanName(obj.Substring(folderOffset)))
			{
				DateTime = fileInfo.LastWriteTime,
				Size = fileInfo.Length
			});
			byte[] buffer = new byte[4096];
			using (FileStream source = File.OpenRead(obj))
			{
				StreamUtils.Copy(source, zipStream, buffer);
			}
			zipStream.CloseEntry();
		}
		files = Directory.GetDirectories(path);
		for (int i = 0; i < files.Length; i++)
		{
			CompressFolder(files[i], zipStream, folderOffset);
		}
	}

	public static bool IsExistsFile(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return false;
		}
		return File.Exists(path);
	}

	public static bool IsExistsDirectory(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return false;
		}
		return Directory.Exists(path);
	}

	public static void SaveFile(string path, string strData)
	{
		if (!string.IsNullOrEmpty(path))
		{
			SaveFile(path, encoding.GetBytes(strData));
		}
	}

	public static void SaveFile(string path, byte[] bytes)
	{
		if (string.IsNullOrEmpty(path))
		{
			return;
		}
		FileStream fileStream = File.Create(path);
		if (fileStream != null)
		{
			if (fileStream.CanWrite)
			{
				fileStream.Write(bytes, 0, bytes.Length);
			}
			fileStream.Close();
			fileStream.Dispose();
			fileStream = null;
		}
	}

	public static void CopyDirectory(string sourceDirectory, string destDirectory, string exclude = ".exe|.bat", bool deepExclude = false)
	{
		if (string.IsNullOrEmpty(sourceDirectory) || string.IsNullOrEmpty(destDirectory) || !Directory.Exists(sourceDirectory))
		{
			return;
		}
		try
		{
			if (!Directory.Exists(destDirectory))
			{
				CreateDirectory(destDirectory);
			}
			CopyDirectoryFiles(sourceDirectory, destDirectory, exclude);
			string[] directories = Directory.GetDirectories(sourceDirectory);
			foreach (string text in directories)
			{
				string destDirectory2 = Path.Combine(destDirectory, text.Substring(sourceDirectory.Length + 1));
				CopyDirectory(text, destDirectory2, deepExclude ? exclude : null);
			}
		}
		catch (Exception ex)
		{
			throw new Exception("CopyDirectory error:" + ex.Message);
		}
	}

	public static void CopyDirectory(string path, string toPath, List<string> copyFileNames)
	{
		if (copyFileNames == null || copyFileNames.Count == 0 || string.IsNullOrEmpty(path) || string.IsNullOrEmpty(toPath) || toPath.Contains(path) || !Directory.Exists(path) || Directory.GetFiles(path).Length == 0)
		{
			return;
		}
		if (!Directory.Exists(toPath))
		{
			Directory.CreateDirectory(toPath);
		}
		for (int i = 0; i < copyFileNames.Count; i++)
		{
			string text = copyFileNames[i];
			string path2 = $"{path}/{copyFileNames[i]}";
			if (File.Exists(path2))
			{
				string text2 = text.ToLower();
				if (text2.EndsWith("png") || text2.EndsWith("jpg"))
				{
					text = $"{toPath}/{text}";
					CopyFile(path2, text);
				}
			}
		}
	}

	public static void CopyDirectoryFiles(string sourceDirectory, string destDirectory, string exclude = ".exe|.bat")
	{
		try
		{
			List<string> list = new List<string>();
			if (!string.IsNullOrEmpty(exclude))
			{
				list = exclude.ToStringList("|");
			}
			string[] files = Directory.GetFiles(sourceDirectory);
			foreach (string text in files)
			{
				string text2 = Path.Combine(destDirectory, text.Substring(sourceDirectory.Length + 1));
				string extension = Path.GetExtension(text);
				if (!list.Contains(extension))
				{
					if (File.Exists(text2))
					{
						CopyFile(text, text2, overwrite: true);
					}
					else
					{
						CopyFile(text, text2);
					}
				}
			}
		}
		catch (Exception ex)
		{
			throw new Exception("CopyDirectoryFiles error:" + ex.Message);
		}
	}

	public static void CopyFile(string path, string toPath, bool overwrite = false)
	{
		if (string.IsNullOrEmpty(path) || string.IsNullOrEmpty(toPath) || toPath.Equals(path, StringComparison.CurrentCultureIgnoreCase) || (!overwrite && File.Exists(toPath)))
		{
			return;
		}
		try
		{
			File.Copy(path, toPath, overwrite);
		}
		catch (Exception ex)
		{
			throw new Exception("文件复制失败：" + ex.Message);
		}
	}

	public static void DeleteFile(string filePath)
	{
		if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
		{
			return;
		}
		try
		{
			File.Delete(filePath);
		}
		catch (Exception ex)
		{
			throw new Exception("文件删除失败：" + ex.Message);
		}
	}

	public static void DeleteDirectory(string path)
	{
		if (string.IsNullOrEmpty(path) || !Directory.Exists(path))
		{
			return;
		}
		try
		{
			Directory.Delete(path, recursive: true);
		}
		catch (Exception ex)
		{
			throw new Exception("删除目标目录失败：" + ex.Message);
		}
	}

	public static void DeleteAllDirectoryFiles(string path)
	{
		if (string.IsNullOrEmpty(path) || !Directory.Exists(path))
		{
			return;
		}
		try
		{
			string[] files = Directory.GetFiles(path);
			for (int i = 0; i < files.Length; i++)
			{
				DeleteFile(files[i]);
			}
			files = Directory.GetDirectories(path);
			for (int i = 0; i < files.Length; i++)
			{
				_ = files[i];
				DeleteDirectory(path);
			}
		}
		catch (Exception ex)
		{
			UIManager.Instance.ShowGetItemAddToList(null, "删除目标目录文件失败,请先关闭对应的资源管理器界面", 0L);
			throw new Exception("删除目标目录文件失败：" + ex.Message);
		}
	}

	public static void DeleteAllDirectoryFiles(string directory, string extension)
	{
		if (Directory.Exists(directory))
		{
			string[] files = Directory.GetFiles(directory, "*" + extension, SearchOption.AllDirectories);
			foreach (string text in files)
			{
				try
				{
					File.Delete(text);
					Console.WriteLine("已删除文件: " + text);
				}
				catch (Exception ex)
				{
					Console.WriteLine("删除文件 " + text + " 时出现错误: " + ex.Message);
				}
			}
		}
		else
		{
			Console.WriteLine("指定的目录 " + directory + " 不存在。");
		}
	}

	public static void CreateDirectory(string path)
	{
		if (string.IsNullOrEmpty(path) || Directory.Exists(path))
		{
			return;
		}
		try
		{
			Directory.CreateDirectory(path);
		}
		catch (Exception ex)
		{
			throw new Exception("创建目标目录失败：" + ex.Message);
		}
	}

	public static byte[] ReadFile(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return null;
		}
		if (!File.Exists(path))
		{
			Debug.LogError("ReadFile error path：" + path);
			return null;
		}
		return File.ReadAllBytes(path);
	}

	public static string[] ReadFileAllLines(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return null;
		}
		return File.ReadAllLines(path);
	}

	public static void ReNameFile(string path, string newPath)
	{
		if (!IsExistsFile(path))
		{
			return;
		}
		try
		{
			File.Move(path, newPath);
		}
		catch (Exception ex)
		{
			throw new Exception("ReNameFile error:" + ex.Message);
		}
	}

	public static void ReNameFolder(string path, string newFolderName)
	{
		try
		{
			if (Directory.Exists(path))
			{
				string text = Path.Combine(Directory.GetParent(path).FullName, newFolderName);
				if (!Directory.Exists(text))
				{
					Directory.Move(path, text);
				}
				else
				{
					Debug.LogError("新的文件夹名 " + newFolderName + " 已被使用，请选择其他名称。");
				}
			}
			else
			{
				Debug.LogError("原始文件夹 " + path + " 不存在。");
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("发生错误: " + ex.Message);
		}
	}

	public static long GetFileSize(string sFullName)
	{
		long result = 0L;
		if (File.Exists(sFullName))
		{
			result = new FileInfo(sFullName).Length;
		}
		return result;
	}
}
