using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class LanguageLocal
{
	private static Dictionary<string, string> allLanguageConfigData_EN = new Dictionary<string, string>();

	private static Dictionary<string, string> allLanguageConfigData_JT = new Dictionary<string, string>();

	private static Dictionary<string, string> allLanguageConfigData_FT = new Dictionary<string, string>();

	private static void LoadText(string texName, Dictionary<string, string> languageList)
	{
		languageList.Clear();
		using StreamReader streamReader = new StreamReader(Application.streamingAssetsPath + "/LanguageConfig/LanguageConfig" + texName + ".txt");
		string text = streamReader.ReadToEnd();
		if (text == null)
		{
			return;
		}
		string[] array = text.Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string text2 = array[i];
			int num = array[i].IndexOf('=');
			if (num > 0)
			{
				string key = text2.Substring(0, num);
				string value = text2.Substring(num + 1, text2.Length - num - 1);
				if (!languageList.ContainsKey(key))
				{
					languageList.Add(key, value);
				}
			}
		}
	}

	public static string GetTextByKeyForLanguageLocal(string key, LanguageId language)
	{
		if (string.IsNullOrEmpty(key))
		{
			return string.Empty;
		}
		_ = allLanguageConfigData_EN.Count;
		if (allLanguageConfigData_JT.Count == 0)
		{
			LoadText("_jt", allLanguageConfigData_JT);
		}
		_ = allLanguageConfigData_FT.Count;
		string value = string.Empty;
		switch (language)
		{
		case LanguageId.Language_EN:
			allLanguageConfigData_EN.TryGetValue(key, out value);
			break;
		case LanguageId.Language_JT:
			allLanguageConfigData_JT.TryGetValue(key, out value);
			break;
		case LanguageId.Language_FT:
			allLanguageConfigData_FT.TryGetValue(key, out value);
			break;
		}
		return value;
	}

	public static void UpDataLanguageText()
	{
		allLanguageConfigData_JT.Clear();
		allLanguageConfigData_EN.Clear();
		allLanguageConfigData_FT.Clear();
		_ = allLanguageConfigData_EN.Count;
		if (allLanguageConfigData_JT.Count == 0)
		{
			LoadText("_jt", allLanguageConfigData_JT);
		}
		_ = allLanguageConfigData_FT.Count;
	}
}
