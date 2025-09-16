using System;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;

public static class GymsConfig
{
	private static Dictionary<int, GymsMainConf> _gymsMainConfDic;

	private static Dictionary<int, GymsJobConf> _gymsJobConfDic;

	private static GymsGlobalConf _gymsGlobalConfDic;

	public static int gymsShopTypeId => gymsGlobalConfDic.ShopId;

	public static Dictionary<int, GymsMainConf> gymsMainConfDic
	{
		get
		{
			_gymsMainConfDic = _gymsMainConfDic ?? Singleton<GDataManager>.Instance.dicGymsMain;
			return _gymsMainConfDic;
		}
	}

	public static Dictionary<int, GymsJobConf> gymsJobConfDic
	{
		get
		{
			_gymsJobConfDic = _gymsJobConfDic ?? Singleton<GDataManager>.Instance.dicGymsJob;
			return _gymsJobConfDic;
		}
	}

	public static GymsGlobalConf gymsGlobalConfDic
	{
		get
		{
			_gymsGlobalConfDic = _gymsGlobalConfDic ?? Singleton<GDataManager>.Instance.dicGymsGlobal[1];
			return _gymsGlobalConfDic;
		}
	}

	public static void ReLoadAllConf()
	{
		Singleton<LanguageManager>.Instance.LoadLanguageData();
		Singleton<GDataManager>.Instance.dicGymsMain = ExcelUtil.GetDictionary<int, GymsMainConf>("Gyms", "Main", "A2");
		Singleton<GDataManager>.Instance.dicGymsJob = ExcelUtil.GetDictionary<int, GymsJobConf>("Gyms", "Job", "A2");
		Singleton<GDataManager>.Instance.dicGymsGlobal = ExcelUtil.GetDictionary<int, GymsGlobalConf>("Gyms", "config", "A2");
		_gymsGlobalConfDic = null;
		_gymsJobConfDic = null;
		_gymsMainConfDic = null;
		Singleton<GDataManager>.Instance.dicInitDialog = ExcelUtil.GetDictionary<int, DialogData>("NPC", "Dialog", "A2");
		Singleton<GDataManager>.Instance.dicNpcDialog = ExcelUtil.GetDictionary<int, NpcDialogData>("NPC", "NpcDialog", "A2");
		Singleton<GDataManager>.Instance.dicNpcDialogLips = ExcelUtil.GetDictionary<int, NpcDialogLipsData>("NPC", "NpcDialogLips", "A2");
	}

	public static string GetGymsName(int id)
	{
		if (!gymsMainConfDic.ContainsKey(id))
		{
			Debug.LogError($"武馆配置异常,不存在id: {id}");
			return string.Empty;
		}
		return gymsMainConfDic[id].Name;
	}

	public static int GetGymsMapId(int id)
	{
		if (!gymsMainConfDic.ContainsKey(id))
		{
			Debug.LogError($"武馆配置异常,不存在id: {id}");
			return 0;
		}
		return gymsMainConfDic[id].MapId;
	}

	public static int GetGymsRandomDefierId(int id)
	{
		if (!gymsMainConfDic.ContainsKey(id))
		{
			Debug.LogError($"武馆配置异常,不存在id: {id}");
			return 0;
		}
		return FunTool.GetRandomItemInCollection(gymsMainConfDic[id].Defiers.ToIntList('_'));
	}

	public static (int itemId, int amount) GetGymsMonthlyIncome(int id)
	{
		if (!gymsMainConfDic.ContainsKey(id))
		{
			Debug.LogError($"武馆配置异常,不存在id: {id}");
			return (itemId: 1002, amount: 0);
		}
		var (num, num2, num3) = gymsMainConfDic[id].MonthlyIncome.ToIntValueTuple3('_');
		if (num == 0 || num3 == 0 || num3 < num2)
		{
			Debug.LogError($"武馆MonthlyIncome配置异常, id: {id}");
			return (itemId: 1002, amount: 0);
		}
		float num4 = (float)gymsGlobalConfDic.MonthlyIncomeAttrbuteFactor.ToIntList('_')[Singleton<GDataManager>.Instance.playerData.attribute - 1] * 0.01f;
		int item = Mathf.CeilToInt((float)UnityEngine.Random.Range(num2, num3 + 1) * num4);
		return (itemId: num, amount: item);
	}

	public static int GetGymsJobDialogId(int id, GymsStaffType type)
	{
		if (!gymsMainConfDic.ContainsKey(id))
		{
			Debug.LogError($"武馆配置异常,不存在id: {id}");
			return 500;
		}
		List<int> list = gymsMainConfDic[id].DialogIds.ToIntList('_');
		int num = (int)(type - 1);
		if (num < 0 || num >= list.Count)
		{
			Debug.LogError($"武馆配置DialogIds异常,id: {id}, index:{num}");
			return 500;
		}
		return list[num];
	}

	public static string GetGymsJobExtraName(GymsStaffType type)
	{
		List<string> list = gymsGlobalConfDic.JobExtraName.ToStringList('_');
		int num = (int)(type - 1);
		if (num < 0 || num >= list.Count)
		{
			Debug.LogError($"武馆全局配置JobExtraName异常,index:{num}");
			return "(武馆人员)";
		}
		return list[num];
	}

	public static int GetGymsStaffNpcId(GymsStaffType staffType, int gymsId = 999)
	{
		return (int)(gymsId * 100 + staffType);
	}

	public static string GetGymsStaffName(GymsStaffData staffData, int gymsId)
	{
		return GetGymsStaffName(staffData.npcData.GetOriginName(), staffData.staffType, gymsId);
	}

	public static string GetGymsStaffName(string originalName, GymsStaffType staffType, int gymsId)
	{
		originalName = originalName.Replace(GetGymsStaffExtrName(staffType, gymsId), string.Empty, StringComparison.Ordinal);
		return originalName + GetGymsStaffExtrName(staffType, gymsId);
	}

	public static string GetGymsStaffExtrName(GymsStaffType staffType, int gymsId)
	{
		string gymsName = GetGymsName(gymsId);
		return "\n" + gymsName + GetGymsJobExtraName(staffType);
	}

	public static int GetGymsStaffAttribute(GymsJobConf conf)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		int value = conf.Attribute;
		if (conf.Type == GymsStaffType.Defier)
		{
			value = (FunTool.Prob(10) ? (playerData.attribute + 1) : ((!FunTool.Prob(22)) ? (playerData.attribute - UnityEngine.Random.Range(1, 3)) : playerData.attribute));
		}
		return Mathf.Clamp(value, 1, 7);
	}

	public static Point GetGymsStaffPoint(int id, GymsStaffType type)
	{
		if (!gymsMainConfDic.ContainsKey(id))
		{
			Debug.LogError($"武馆配置异常,不存在id: {id}");
			return default(Point);
		}
		List<string> list = gymsMainConfDic[id].Points.ToStringList('_');
		int num = (int)(type - 1);
		if (num < 0 || num >= list.Count)
		{
			Debug.LogError($"武馆配置Point异常,id: {id}, index:{num}");
			return default(Point);
		}
		return FunTool.GetPoint(list[num]);
	}

	public static int GetGymsChallengeTimeLimit()
	{
		return gymsGlobalConfDic.ChallengeTimeLimit * 120;
	}

	public static int GetDefierGenerateRandomDelay()
	{
		var (num, num2) = gymsGlobalConfDic.DefierGenerateDelay.ToIntValueTuple('_');
		if (num > num2 || num2 == 0)
		{
			Debug.LogError("武馆全局配置DefierGenerateDelay异常");
			return 0;
		}
		return UnityEngine.Random.Range(num, num2 + 1) * 120;
	}

	public static long GetDefierGenerateNextCDEndTIme()
	{
		List<int> list = gymsGlobalConfDic.DefierGenerateCD.ToIntList('_');
		if (list.Count < 3)
		{
			Debug.LogError("武馆全局配置DefierGenerateCD异常");
			return Singleton<GDataManager>.Instance.playerData.gameTime;
		}
		return list[0] * 120 + Singleton<GDataManager>.Instance.playerData.gameTime;
	}

	public static long GetDefierGenerateNextCDEndTIme(bool isFirstTime)
	{
		List<int> list = gymsGlobalConfDic.DefierGenerateCD.ToIntList('_');
		if (list.Count < 3)
		{
			Debug.LogError("武馆全局配置DefierGenerateCD异常");
			return Singleton<GDataManager>.Instance.playerData.gameTime;
		}
		return (isFirstTime ? list[1] : list[2]) * 120 + Singleton<GDataManager>.Instance.playerData.gameTime;
	}

	public static void ClearGymsStaffJiaoQing(NPCData npcData)
	{
		if (npcData != null && npcData.JiaoQing != null)
		{
			if (npcData.JiaoQing.ContainsKey("TuDi"))
			{
				npcData.JiaoQing["TuDi"].Clear();
			}
			if (npcData.JiaoQing.ContainsKey("ShiFu"))
			{
				npcData.JiaoQing["ShiFu"].Clear();
			}
		}
	}
}
