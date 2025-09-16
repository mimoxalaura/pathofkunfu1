using System.Collections.Generic;
using UnityEngine;

public static class NpcTalkCDCtrl
{
	private static List<string> removeTemp = new List<string>();

	public static long nowTime => Singleton<GDataManager>.Instance.playerData.gameTime;

	private static NpcTalkGlobalData globalData => Singleton<GDataManager>.Instance.playerData.npcTalkGlobalData;

	private static NpcDialogLipsData GetConf(int lipsId)
	{
		if (Singleton<GDataManager>.Instance.dicNpcDialogLips == null || !Singleton<GDataManager>.Instance.dicNpcDialogLips.TryGetValue(lipsId, out var value))
		{
			Debug.LogError($"npc dialogLip配置异常：{lipsId}");
			return null;
		}
		return value;
	}

	private static string GetKey(NpcDialogLipsData conf, NPCData npcData)
	{
		int num = ((npcData.id != 0) ? npcData.id : npcData.touchId);
		return $"{conf.id}_{num}";
	}

	public static void OnTalkEnable()
	{
		removeTemp.Clear();
		foreach (KeyValuePair<string, NpcTalkLimitData> item in globalData.dialogLimit)
		{
			if (LimitTimesGain(item.Value))
			{
				removeTemp.Add(item.Key);
			}
		}
		foreach (string item2 in removeTemp)
		{
			globalData.dialogLimit.Remove(item2);
		}
		removeTemp.Clear();
		foreach (KeyValuePair<string, long> item3 in globalData.dialogOnCD)
		{
			if (nowTime >= item3.Value)
			{
				removeTemp.Add(item3.Key);
			}
		}
		foreach (string item4 in removeTemp)
		{
			globalData.dialogOnCD.Remove(item4);
		}
	}

	public static bool IsLimit(NpcDialogLipsData conf, NPCData npcData)
	{
		if (conf.count >= 1000)
		{
			return false;
		}
		if (!globalData.dialogLimit.TryGetValue(GetKey(conf, npcData), out var value))
		{
			return false;
		}
		return value.remain <= 0;
	}

	public static string GetTimesLimitDesc(NpcDialogLipsData conf, NPCData npcData)
	{
		if (conf.count >= 1000)
		{
			return string.Empty;
		}
		int num = conf.count;
		if (globalData.dialogLimit.TryGetValue(GetKey(conf, npcData), out var value))
		{
			num = value.remain;
		}
		return Singleton<LanguageManager>.Instance.GetTextByKey("NPCTalk_LipsLimitTimesDesc", num, conf.count);
	}

	public static void LimitTimesTake(NpcDialogLipsData conf, NPCData npcData)
	{
		if (conf.count < 1000)
		{
			string key = GetKey(conf, npcData);
			if (!globalData.dialogLimit.TryGetValue(key, out var value))
			{
				value = new NpcTalkLimitData();
				value.lipsId = conf.id;
				value.remain = conf.count;
				value.nextGainTime = nowTime + conf.regainTime;
				globalData.dialogLimit[key] = value;
			}
			value.remain = Mathf.Max(value.remain - 1, 0);
		}
	}

	private static bool LimitTimesGain(NpcTalkLimitData limit)
	{
		if (limit.nextGainTime == 0L || limit.nextGainTime > nowTime)
		{
			return false;
		}
		NpcDialogLipsData conf = GetConf(limit.lipsId);
		if (conf == null)
		{
			return false;
		}
		limit.remain = conf.count;
		limit.nextGainTime = 0L;
		return true;
	}

	public static bool IsOnCD(NpcDialogLipsData conf, NPCData npcData)
	{
		if (conf.cdTime == 0)
		{
			return false;
		}
		if (!globalData.dialogOnCD.TryGetValue(GetKey(conf, npcData), out var value))
		{
			return false;
		}
		return value > nowTime;
	}

	public static void CDEnter(NpcDialogLipsData conf, NPCData npcData)
	{
		if (conf.cdTime != 0)
		{
			string key = GetKey(conf, npcData);
			if (globalData.dialogOnCD.ContainsKey(key))
			{
				globalData.dialogOnCD[key] = nowTime + conf.cdTime;
			}
			else
			{
				globalData.dialogOnCD.Add(key, nowTime + conf.cdTime);
			}
		}
	}
}
