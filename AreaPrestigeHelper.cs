using System;
using System.Collections.Generic;
using GProject.Data;

public static class AreaPrestigeHelper
{
	public static void ChangeCurrentAreaPrestige(long num)
	{
		ChangeAreaPrestige(MapManager.Instance.GetCurrMapId(), num);
	}

	public static void ChangeAreaPrestige(int mapId, long num)
	{
		if (num == 0L)
		{
			return;
		}
		Dictionary<int, MapConfig> dicMapConfig = Singleton<GDataManager>.Instance.dicMapConfig;
		MapConfig mapConfig = dicMapConfig[mapId];
		mapConfig = dicMapConfig[mapConfig.归属父地图];
		if (mapConfig.BigMap == 1)
		{
			mapId = mapConfig.地图ID;
			PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
			playerData.areaPrestigeDict.TryGetValue(mapId, out var value);
			long value2 = value + num;
			AreaPrestigeSettingData areaPrestigeSettingData = Singleton<GDataManager>.Instance.areaPrestigeSettingData;
			value2 = Math.Clamp(value2, areaPrestigeSettingData.min, areaPrestigeSettingData.max);
			playerData.areaPrestigeDict[mapId] = value2;
			long num2 = value2 - value;
			string 地图名称 = mapConfig.地图名称;
			string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("AreaPrestige");
			if (num2 > 0)
			{
				UIManager.Instance.ShowGetItemAddToList(null, $"{地图名称}{textByKey}+ {num2}", 0L);
			}
			else
			{
				UIManager.Instance.ShowGetItemAddToList(null, $"{地图名称}{textByKey}- {Math.Abs(num2)}", 0L);
			}
		}
	}

	public static void TryChangeAreaPrestigeByNpcLove(int oldLove, int newLove)
	{
		AreaPrestigeSettingData areaPrestigeSettingData = Singleton<GDataManager>.Instance.areaPrestigeSettingData;
		if (oldLove < areaPrestigeSettingData.npcLove && newLove >= areaPrestigeSettingData.npcLove)
		{
			ChangeCurrentAreaPrestige(areaPrestigeSettingData.loveAddAreaPrestige);
		}
		else if (oldLove >= areaPrestigeSettingData.npcLove && newLove < areaPrestigeSettingData.npcLove)
		{
			ChangeCurrentAreaPrestige(-areaPrestigeSettingData.loveAddAreaPrestige);
		}
	}

	public static long GetCurrentAreaPrestige()
	{
		return GetAreaPrestige(MapManager.Instance.GetCurrMapId());
	}

	public static long GetAreaPrestige(int mapId)
	{
		Singleton<GDataManager>.Instance.playerData.areaPrestigeDict.TryGetValue(mapId, out var value);
		return value;
	}

	public static int GetCurrentAreaPrestigeLv()
	{
		return GetAreaPrestigeLv(MapManager.Instance.GetCurrMapId());
	}

	public static int GetAreaPrestigeLv(int mapId)
	{
		long areaPrestige = GetAreaPrestige(mapId);
		List<int> rangeList = Singleton<GDataManager>.Instance.areaPrestigeSettingData.rangeList;
		for (int i = 0; i < rangeList.Count; i++)
		{
			int num = rangeList[i];
			if (areaPrestige <= num)
			{
				return i;
			}
		}
		return rangeList.Count - 1;
	}
}
