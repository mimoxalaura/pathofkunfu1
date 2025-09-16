using System;
using System.IO;
using UnityEngine;

public class FileTool
{
	private static string mBasePath => Application.persistentDataPath + "/gamecaches/";

	private static void CreateDirectory(string path)
	{
		string directoryName = Path.GetDirectoryName(path);
		if (!Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
	}

	public static string ToFileName(string url)
	{
		string[] array = url.Split('?');
		return $"{Path.GetFileNameWithoutExtension(array[0])}_{StringComparer.Ordinal.GetHashCode(url)}{Path.GetExtension(array[0])}";
	}

	public static bool SaveFile<T>(string path, T context)
	{
		return true;
	}

	public static void GetFile<T>(string path)
	{
	}

	public static bool SaveText(string path, string text)
	{
		string path2 = mBasePath + path;
		CreateDirectory(path2);
		File.WriteAllText(path2, text);
		return File.Exists(path2);
	}

	public static string GetText(string path)
	{
		string path2 = mBasePath + path;
		if (File.Exists(path2))
		{
			return File.ReadAllText(path2);
		}
		return "";
	}

	public static Texture2D GetImage(string path)
	{
		string path2 = mBasePath + path;
		if (File.Exists(path2))
		{
			Texture2D texture2D = new Texture2D(0, 0);
			texture2D.LoadImage(File.ReadAllBytes(path2));
			return texture2D;
		}
		return null;
	}

	public static bool SaveImage(string path, Texture2D texture)
	{
		byte[] bytes = texture.EncodeToPNG();
		string path2 = mBasePath + path;
		CreateDirectory(path2);
		File.WriteAllBytes(path2, bytes);
		return File.Exists(path2);
	}
}
