using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class LanguageManager : Singleton<LanguageManager>
{
	private LanguageId languageId = LanguageId.Language_JT;

	private string[] languageKey = new string[3] { "_en", "_jt", "_ft" };

	private string languageBiaoShi = "_jt";

	private Dictionary<string, string> allLanguageConfigData = new Dictionary<string, string>();

	public LanguageId CurrentLanguageId => languageId;

	public string GetLanguageConfigName => languageBiaoShi;

	private void InitLanguageData()
	{
		string currentGameLanguage = SteamHelper.GetCurrentGameLanguage();
		if (currentGameLanguage == "schinese")
		{
			languageId = LanguageId.Language_JT;
			languageBiaoShi = "_jt";
		}
		else if (currentGameLanguage == "tchinese")
		{
			languageId = LanguageId.Language_FT;
			languageBiaoShi = "_ft";
		}
		else
		{
			languageId = LanguageId.Language_EN;
			languageBiaoShi = "_en";
		}
	}

	public void LoadLanguageData()
	{
		InitLanguageData();
		allLanguageConfigData.Clear();
		LoadText(GetLanguageConfigName);
	}

	public void LoadText(string texName)
	{
		string text = new StreamReader(Application.streamingAssetsPath + "/LanguageConfig/LanguageConfig" + texName + ".txt").ReadToEnd();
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
				if (!allLanguageConfigData.ContainsKey(key))
				{
					allLanguageConfigData.Add(key, value);
				}
			}
		}
	}

	public string GetTextByKey(string key)
	{
		if (allLanguageConfigData.Count == 0)
		{
			LoadLanguageData();
		}
		if (string.IsNullOrEmpty(key))
		{
			return string.Empty;
		}
		allLanguageConfigData.TryGetValue(key, out var value);
		if (value == null)
		{
			Debug.LogError("GetTextByKey error:[" + key + "]");
			return key;
		}
		return value.Replace("\\n", "\n", StringComparison.Ordinal);
	}

	public string GetTextByKey(string key, params string[] args)
	{
		return string.Format(GetTextByKey(key), args);
	}

	public string GetTextByKey(string key, params object[] args)
	{
		return string.Format(GetTextByKey(key), args);
	}

	public string GetTextByKeyWithCz(string key, string[] c = null)
	{
		string text = GetTextByKey(key);
		if (c != null)
		{
			text = string.Format(text, c);
		}
		return text;
	}

	public void ShowTipsByLanguage(string languageKey, string[] c = null)
	{
		string textByKeyWithCz = GetTextByKeyWithCz(languageKey, c);
		UIManager.Instance.ShowGetItemAddToList(null, textByKeyWithCz, 0L);
	}

	private int GetLanguageAtlasIndex()
	{
		if (allLanguageConfigData.Count == 0)
		{
			LoadLanguageData();
		}
		int num = 5;
		return languageId switch
		{
			LanguageId.Language_EN => 4, 
			LanguageId.Language_JT => 5, 
			LanguageId.Language_FT => 6, 
			_ => 5, 
		};
	}

	public Sprite GetLanguageSpriteByName(string spriteName)
	{
		int style = 5;
		Sprite spriteByAtlasIndex = MonoSingleton<ResManager>.Instance.GetSpriteByAtlasIndex(GetLanguageAtlasIndex(), spriteName);
		if (spriteByAtlasIndex == null)
		{
			spriteByAtlasIndex = MonoSingleton<ResManager>.Instance.GetSpriteByAtlasIndex(style, spriteName);
		}
		return spriteByAtlasIndex;
	}

	public void ShowLanguageTips(string key)
	{
		UIManager.Instance.ShowGetItemAddToList(null, GetTextByKey(key), 0L);
	}

	public void ShowLanguageTips(string key, string tip01 = "", string tip02 = "", string tip03 = "")
	{
		string text = GetTextByKey(key);
		if (!string.IsNullOrEmpty(tip01))
		{
			text = (string.IsNullOrEmpty(tip02) ? string.Format(text, tip01) : ((!string.IsNullOrEmpty(tip03)) ? string.Format(text, tip01, tip02, tip03) : string.Format(text, tip01, tip02)));
		}
		UIManager.Instance.ShowGetItemAddToList(null, text, 0L);
	}
}
