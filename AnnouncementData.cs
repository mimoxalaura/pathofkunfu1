using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

[Serializable]
public class AnnouncementData : Dictionary<string, string>
{
	private static string content;

	private static string gongGaoPath
	{
		get
		{
			if (SteamHelper.IsDebugBranch)
			{
				return "https://jhl-game-1329034634.cos.accelerate.myqcloud.com/gonggao_debug.txt";
			}
			return "https://jhl-game-1329034634.cos.accelerate.myqcloud.com/gonggao.txt";
		}
	}

	public string history { get; set; }

	public string schinese { get; set; }

	public string tchinese { get; set; }

	public string english { get; set; }

	public string japanese { get; set; }

	public string koreana { get; set; }

	public string vietnamese { get; set; }

	public string thai { get; set; }

	public string german { get; set; }

	public string french { get; set; }

	public string spanish { get; set; }

	public static void DownloadContent(Action<string> action)
	{
		HttpUtil.Instance.HttpDownloadTxt(gongGaoPath, delegate(string str)
		{
			content = str;
			action?.Invoke(content);
		});
	}

	public static void GetCurrAnnouncement(Action<string> action)
	{
		if (content != null)
		{
			action?.Invoke(GetLangAnnouncement());
			return;
		}
		DownloadContent(delegate
		{
			action?.Invoke(GetLangAnnouncement());
		});
	}

	public static void GetCurrAnnouncementHistory(Action<string> action)
	{
		if (content != null)
		{
			action?.Invoke(GetLangAnnouncementHistory());
			return;
		}
		DownloadContent(delegate
		{
			action?.Invoke(GetLangAnnouncementHistory());
		});
	}

	public static string GetLangAnnouncement()
	{
		try
		{
			AnnouncementData announcementData = JsonConvert.DeserializeObject<AnnouncementData>(content);
			string currentGameLanguage = SteamHelper.GetCurrentGameLanguage();
			string result = "";
			if (announcementData.ContainsKey(currentGameLanguage))
			{
				result = announcementData[currentGameLanguage];
			}
			else
			{
				Debug.LogError("没有配置对应语言的公告:" + currentGameLanguage);
			}
			return result;
		}
		catch (Exception ex)
		{
			Debug.LogError("公告解析异常 \nstackTrace:\n" + ex.StackTrace + "; \nmsg:" + ex.Message + " ");
		}
		return "";
	}

	public static string GetLangAnnouncementHistory()
	{
		try
		{
			AnnouncementData? announcementData = JsonConvert.DeserializeObject<AnnouncementData>(content);
			string value = "";
			if (!announcementData.TryGetValue("history", out value))
			{
				Debug.LogError("没有配置的公告历史");
			}
			return value;
		}
		catch (Exception ex)
		{
			Debug.LogError("公告历史解析异常 \nstackTrace:\n" + ex.StackTrace + "; \nmsg:" + ex.Message + " ");
		}
		return "";
	}
}
