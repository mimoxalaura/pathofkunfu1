using System.Collections.Generic;
using System.Drawing;
using GProject;
using UnityEngine;

public static class CaptureConfig
{
	private static CaptureGlobalConf _globalConfDic;

	public static int captureBagItemId => 908091;

	public static int servantDeedItemId => 908176;

	public static int servantRebeDialogId => 3417;

	public static CaptureGlobalConf globalConfDic
	{
		get
		{
			_globalConfDic = _globalConfDic ?? Singleton<GDataManager>.Instance.dicCaptureGlobal[1];
			return _globalConfDic;
		}
	}

	public static void ReLoadAllConf()
	{
		Singleton<LanguageManager>.Instance.LoadLanguageData();
		Singleton<GDataManager>.Instance.dicCaptureGlobal = ExcelUtil.GetDictionary<int, CaptureGlobalConf>("Capture", "config", "A2");
		Singleton<GDataManager>.Instance.dicInitDialog = ExcelUtil.GetDictionary<int, DialogData>("NPC", "Dialog", "A2");
		Singleton<GDataManager>.Instance.dicNpcDialog = ExcelUtil.GetDictionary<int, NpcDialogData>("NPC", "NpcDialog", "A2");
		Singleton<GDataManager>.Instance.dicNpcDialogLips = ExcelUtil.GetDictionary<int, NpcDialogLipsData>("NPC", "NpcDialogLips", "A2");
		Singleton<GDataManager>.Instance.dicBackRoom = ExcelUtil.GetDictionary<int, BackroomData>("dungeon", "config", "A2", "uid");
		Singleton<GDataManager>.Instance.m_dicShopData = ExcelUtil.GetDictionary<int, ShopData>("shop", "shop", "A2");
		Singleton<GDataManager>.Instance.m_listShopItemData = ExcelUtil.GetDictionary<int, ShopItemData>("shop", "wares", "A2");
		Singleton<GDataManager>.Instance.dicGItemData9 = ExcelUtil.GetDictionary<int, GItemData>("item", "其他");
		Singleton<GDataManager>.Instance.dicFriendship = ExcelUtil.GetDictionary<string, FriendshipData>("friendship", "config", "A2", "property");
		foreach (KeyValuePair<int, GItemData> item in Singleton<GDataManager>.Instance.dicGItemData9)
		{
			Singleton<GDataManager>.Instance.dicItemDataAll.Remove(item.Key);
			Singleton<GDataManager>.Instance.dicItemDataAll.Add(item.Key, item.Value);
		}
		_globalConfDic = null;
	}

	public static bool IsCaptivityMap(int mapId)
	{
		foreach (BackroomData value in Singleton<GDataManager>.Instance.dicBackRoom.Values)
		{
			if (value.id == mapId)
			{
				return true;
			}
		}
		return false;
	}

	public static int GetCaptivityIdByInPoint(int mapId, Point point)
	{
		int result = 1001;
		foreach (BackroomData value in Singleton<GDataManager>.Instance.dicBackRoom.Values)
		{
			if (value.id == mapId)
			{
				if (FunTool.GetPoint(value.inPoint) == point)
				{
					return value.uid;
				}
				result = value.uid;
			}
		}
		Debug.LogError($"当前正交互中的地牢房间id获取失败{mapId}, {point.X},{point.Y}");
		return result;
	}

	public static int GetCaptivityIdByTouchPoint(int mapId, Point point)
	{
		int result = 1001;
		foreach (BackroomData value in Singleton<GDataManager>.Instance.dicBackRoom.Values)
		{
			if (value.id != mapId)
			{
				continue;
			}
			Point point2 = FunTool.GetPoint(value.touchPoint);
			if (point2 == point)
			{
				return value.uid;
			}
			result = value.uid;
			foreach (Point touchRangePoint in FunTool.GetTouchRangePoints(mapId, point2))
			{
				if (touchRangePoint == point)
				{
					return value.uid;
				}
			}
		}
		Debug.LogError($"当前正交互中的地牢房间id获取失败{mapId}, {point.X},{point.Y}");
		return result;
	}

	public static int GetCurrCaptivityId()
	{
		int currMapId = MapManager.Instance.GetCurrMapId();
		Point point = MapManager.Instance.Player.GetPoint();
		return GetCaptivityIdByTouchPoint(currMapId, point);
	}

	public static Point GetInPointOnCaptivity(int captivityId)
	{
		if (!Singleton<GDataManager>.Instance.dicBackRoom.TryGetValue(captivityId, out var value))
		{
			Debug.LogError($"地牢释放位置获取失败{captivityId}");
			return default(Point);
		}
		return FunTool.GetPoint(value.inPoint);
	}

	public static Point GetOutPointOnCaptivity(int captivityId)
	{
		if (!Singleton<GDataManager>.Instance.dicBackRoom.TryGetValue(captivityId, out var value))
		{
			Debug.LogError($"地牢释放位置获取失败{captivityId}");
			return default(Point);
		}
		return FunTool.GetPoint(value.housePoint);
	}

	public static Point GetTouchPointOnCaptivity(int captivityId)
	{
		if (!Singleton<GDataManager>.Instance.dicBackRoom.TryGetValue(captivityId, out var value))
		{
			Debug.LogError($"地牢门外交互获取失败{captivityId}");
			return default(Point);
		}
		return FunTool.GetPoint(value.touchPoint);
	}

	public static int GetCaptivityMaxCapture(int captivityId)
	{
		if (!Singleton<GDataManager>.Instance.dicBackRoom.TryGetValue(captivityId, out var value))
		{
			Debug.LogError($"地牢囚禁人数限制获取失败{captivityId}");
			return 5;
		}
		return value.captureMax;
	}

	public static int GetCapturOnBagDailyCost()
	{
		return globalConfDic.DailyCost;
	}

	public static int GetBeServantPro(NPCData npcData)
	{
		if (npcData.will < globalConfDic.WillNoBeServant)
		{
			return 110 - npcData.will / 3;
		}
		return 0;
	}

	public static bool CheckCanReleaseCapture(MyKidnapInfo kidnapInfo)
	{
		if (kidnapInfo.kidnapState == 1)
		{
			int num = MapManager.Instance?.GetCurrMapId() ?? 0;
			if (num == 11000 || !MapManager.IsBigMap(num))
			{
				UIManager.Instance.ShowGetItemAddToList(null, Singleton<GDataManager>.Instance.m_explainDataDic["noRelease"].txt, 0L);
				return false;
			}
		}
		return true;
	}

	public static int GetServantRebelPro(int buffId)
	{
		List<string> list = globalConfDic.RebelBuffs.ToStringList('|');
		for (int i = 0; i < list.Count; i++)
		{
			var (num, result) = list[i].ToIntValueTuple('_');
			if (num == buffId)
			{
				return result;
			}
		}
		return 0;
	}

	public static int GetCaptureSellPrice(int npcId)
	{
		NPCData npcData = FunTool.GetNpcData(npcId);
		if (npcData == null)
		{
			Debug.LogError("俘虏出售价格获取失败");
			return -1;
		}
		if (npcData.kidnapState != 3)
		{
			return -1;
		}
		return npcData.attribute * globalConfDic.SellPrice;
	}

	public static int GetNewCaptureAttribute()
	{
		var (num, num2) = globalConfDic.AttrabuteRange.ToIntValueTuple('_');
		if (num > num2)
		{
			Debug.LogError("购入家仆随机境界范围配置错误");
			return 1;
		}
		return Random.Range(num, num2 + 1);
	}

	public static bool CanShopSellServant(MyItemData data, int shopId)
	{
		if (data.kidnapInfo == null)
		{
			return true;
		}
		return globalConfDic.SellShops.ToIntList('_').Contains(shopId);
	}

	public static bool CheckCanShopSellServant(MyItemData data, int shopId)
	{
		bool num = CanShopSellServant(data, shopId);
		if (!num)
		{
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("Capture_ForbitServantSellTip"), 0L);
		}
		return num;
	}
}
