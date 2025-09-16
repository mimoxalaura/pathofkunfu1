using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using GProject.Data;
using UnityEngine;

public static class NpcActionUtil
{
	public static WorldTimeData worldTimeConfig => Singleton<GDataManager>.Instance.dicWorldTime[1];

	public static PlayerData m_playerData => Singleton<GDataManager>.Instance.playerData;

	public static Point GetPointByConfStr(int mapId, string str)
	{
		try
		{
			if (string.IsNullOrEmpty(str))
			{
				return default(Point);
			}
			System.Random random = new System.Random();
			string[] source = str.Split(";");
			string text = (from x in source
				where !NpcAction.IsOnOccupy(mapId, x)
				orderby random.Next()
				select x).FirstOrDefault() ?? source.OrderBy((string x) => random.Next()).FirstOrDefault();
			if (text == null)
			{
				return default(Point);
			}
			Point point = FunTool.GetPoint(text);
			if (point.X == -1 && point.Y == -1)
			{
				Debug.LogError($"坐标解析异常{mapId}：{str}");
			}
			return point;
		}
		catch (Exception ex)
		{
			Debug.LogError("<color=#FF0000>坐标: " + str + " 错误</color>:\n stackTrace:" + ex.StackTrace + " msg:" + ex.Message);
		}
		return default(Point);
	}

	public static int GetCurMapId()
	{
		return MapManager.Instance?.GetCurrMapId() ?? 0;
	}

	public static bool IsMatchMapReq(string mapReq, int currMapId)
	{
		if (mapReq.Equals(string.Empty))
		{
			return true;
		}
		List<int> list = mapReq.ToIntList('_');
		if (list.Count == 0)
		{
			return true;
		}
		return list.Contains(currMapId);
	}

	public static Point GetTransferPoint(int currMapId, int targetMapId, bool isEscortCart = false)
	{
		MapConfig mapConfigById = Singleton<GDataManager>.Instance.GetMapConfigById(currMapId);
		if (mapConfigById == null)
		{
			Debug.LogError($"地图传送点配置异常：{currMapId}");
			return default(Point);
		}
		string text = mapConfigById.TransferPoints;
		if (isEscortCart)
		{
			text = mapConfigById.EscortCartTransferPoints;
		}
		Point mapDefaultPoint = MapManager.GetMapDefaultPoint(currMapId);
		if (text == null)
		{
			return mapDefaultPoint;
		}
		foreach (string item in text.ToStringList('|'))
		{
			var (num, num2, num3) = item.ToIntValueTuple3('_');
			if (num == targetMapId)
			{
				if (num2 < 0 || num3 < 0)
				{
					Debug.LogError($"获取传送点失败，{currMapId}->{targetMapId}");
				}
				return new Point(num2, num3);
			}
		}
		return mapDefaultPoint;
	}

	public static void BroadcastWorldActionMsg(string content, WorldMsgFiltrType filtrType, int param = 0, NPCData actionNpc = null)
	{
		switch (filtrType)
		{
		case WorldMsgFiltrType.Silent:
			return;
		case WorldMsgFiltrType.AllBigMap:
			if (!MapManager.IsBigMap(GetCurMapId()))
			{
				return;
			}
			break;
		case WorldMsgFiltrType.SameMap:
			if (GetCurMapId() != actionNpc.birthplace)
			{
				return;
			}
			break;
		case WorldMsgFiltrType.Around:
		{
			if (actionNpc == null || null == MapManager.Instance?.Player)
			{
				break;
			}
			if (GetCurMapId() != actionNpc.birthplace)
			{
				return;
			}
			if (param == 0)
			{
				Debug.LogError("BroadcastWorldActionMsg 参数异常");
				break;
			}
			List<string> list = worldTimeConfig.worldMsgRange.ToStringList();
			if (param > list.Count)
			{
				Debug.LogError("worldMsgRange 范围档次未定义：" + param);
				break;
			}
			(int, int) tuple = list[param - 1].ToIntValueTuple('_');
			int item = tuple.Item1;
			int item2 = tuple.Item2;
			Point point = actionNpc.point;
			Point currentPoint = MapManager.Instance.Player.currentPoint;
			if (Mathf.Abs(point.X - currentPoint.X) <= item && Mathf.Abs(point.Y - currentPoint.Y) <= item2)
			{
				break;
			}
			return;
		}
		}
		UIManager.Instance.GetUI<UIWorldTime>().SetContent(content);
	}

	public static void BroadcastWorldActionMsg(string content, ActionConfBase actionConfig, NPCData actionNpc, NPCData actionNpc_b = null)
	{
		string str = actionConfig.msgTypeParam;
		if (actionNpc.IsKithKin(m_playerData) && !string.IsNullOrEmpty(actionConfig.msgTypeParam_kithKin))
		{
			str = actionConfig.msgTypeParam_kithKin;
		}
		if (actionNpc_b != null && actionNpc_b.IsKithKin(m_playerData) && !string.IsNullOrEmpty(actionConfig.msgTypeParam_kithKin_B))
		{
			str = actionConfig.msgTypeParam_kithKin_B;
		}
		var (num, param) = str.ToIntValueTuple();
		if (DebugConfig.b_npcActionLog)
		{
			LogTool.lsm_log((object)$"ActionMsg, actionId:{actionConfig.id} type:{actionNpc.currAction?.ActionType}, npc:{actionNpc?.name}, filtrType:{num}, content:{content}");
		}
		BroadcastWorldActionMsg(content, (WorldMsgFiltrType)num, param, actionNpc);
	}

	public static int GetRamdomIntByWeightConf(string str)
	{
		List<List<int>> list = str.ToIntList2();
		int num = 0;
		foreach (List<int> item in list)
		{
			num += item[1];
		}
		int num2 = UnityEngine.Random.Range(0, num);
		num = 0;
		foreach (List<int> item2 in list)
		{
			num += item2[1];
			if (num2 < num)
			{
				return item2[0];
			}
		}
		Debug.LogError("GetRamdomIntByWeightConf error :" + str);
		return 0;
	}
}
