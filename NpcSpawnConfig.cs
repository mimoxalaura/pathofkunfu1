using System.Collections.Generic;

public static class NpcSpawnConfig
{
	public const string PregnancyBuffId = "10026";

	private static NpcSpawnGlobalConf _globalConfDic;

	private static PlayerData playerData => Singleton<GDataManager>.Instance.playerData;

	public static NpcSpawnGlobalConf globalConfDic
	{
		get
		{
			_globalConfDic = _globalConfDic ?? Singleton<GDataManager>.Instance.dicNpcSpawnGlobalConf[1];
			return _globalConfDic;
		}
	}

	public static int GetBirthAge()
	{
		return globalConfDic.BirthAge.ToIntList('_')[playerData.npcGrowTimeOption];
	}

	public static int GetBabyEndAge()
	{
		return globalConfDic.BabyEndAge.ToIntList('_')[playerData.npcGrowTimeOption];
	}

	public static int GetChildEndAge()
	{
		return globalConfDic.ChildEndAge.ToIntList('_')[playerData.npcGrowTimeOption];
	}

	public static int GetRealAdultAge()
	{
		List<int> list = globalConfDic.ChildEndAge.ToIntList('_');
		if (list.Count == 0)
		{
			return 14;
		}
		return list[list.Count - 1];
	}

	public static List<int> GetAddAttrAges()
	{
		return globalConfDic.AddAttrAges.ToIntList2()[playerData.npcGrowTimeOption];
	}

	public static void ReLoadAllConf()
	{
		Singleton<LanguageManager>.Instance.LoadLanguageData();
		Singleton<GDataManager>.Instance.dicNpcSpawnGlobalConf = ExcelUtil.GetDictionary<int, NpcSpawnGlobalConf>("NpcSpawn", "config", "A2", "id", isClearZero: true);
		Singleton<GDataManager>.Instance.dicInitDialog = ExcelUtil.GetDictionary<int, DialogData>("NPC", "Dialog", "A2");
		Singleton<GDataManager>.Instance.dicNpcDialog = ExcelUtil.GetDictionary<int, NpcDialogData>("NPC", "NpcDialog", "A2");
		Singleton<GDataManager>.Instance.dicNpcDialogLips = ExcelUtil.GetDictionary<int, NpcDialogLipsData>("NPC", "NpcDialogLips", "A2");
		_globalConfDic = null;
	}
}
