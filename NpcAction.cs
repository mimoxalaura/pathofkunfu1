using System.Collections.Generic;
using System.Drawing;
using Newtonsoft.Json;
using UnityEngine;

public class NpcAction
{
	public int ActionId { get; set; }

	public NpcActionType ActionType { get; set; }

	public int MainNpcId { get; set; }

	public int GuestNpcIdB { get; set; }

	public int GuestNpcIdC { get; set; }

	public Point Destination { get; set; }

	public NpcMoveType MoveType { get; set; }

	public int DestMapId { get; set; }

	public long CJoinTime { get; set; }

	public long GiveUpTime { get; set; }

	public long StartTime { get; set; }

	public bool IsStart { get; set; }

	public bool IsArrived { get; set; }

	public bool IsCJoinArrived { get; set; }

	public bool IsFinished { get; set; }

	public long FinishTime { get; set; }

	[JsonIgnore]
	public NPCData mainNpcData => FunTool.GetNpcData(MainNpcId);

	[JsonIgnore]
	public static int currPlayerMapId => MapManager.Instance?.GetCurrMapId() ?? 0;

	[JsonIgnore]
	public static NpcActionGlobalData npcActionGlobalData => Singleton<GDataManager>.Instance.playerData.npcActionGlobalData;

	[JsonIgnore]
	public static List<NpcActionCDData> actionOnCD => npcActionGlobalData.actionOnCD;

	[JsonIgnore]
	public static Dictionary<string, int> pointOccupys => npcActionGlobalData.pointOccupys;

	[JsonIgnore]
	public static long nowTime => Singleton<GDataManager>.Instance.playerData.gameTime;

	[JsonIgnore]
	public static bool isPlayerActionOnGlobalCD => npcActionGlobalData.playerActionEndTime > nowTime;

	[JsonIgnore]
	private static Role playerEntity => MapManager.Instance?.Player;

	public virtual dynamic GetActionConf()
	{
		return null;
	}

	public NpcAction SetMoveType(NpcMoveType MoveType)
	{
		this.MoveType = MoveType;
		return this;
	}

	public NpcAction(int actionId, int npcId)
	{
		ActionId = actionId;
		MainNpcId = npcId;
	}

	public void Init()
	{
		if (!IsStart)
		{
			Start();
		}
		else if (!IsArrived)
		{
			StartMove();
		}
	}

	private void Start()
	{
		if (mainNpcData == null)
		{
			Debug.LogError("Action启动异常,npc无数据");
		}
		Reset();
		StartTime = nowTime;
		DoOnStart();
		EnterCD();
		IsStart = true;
		if (DebugConfig.b_npcActionLog)
		{
			LogTool.lsm_logObject($"nowTime{nowTime},{mainNpcData.name} ~开始Action point:{mainNpcData.point}", this);
		}
	}

	public void Release()
	{
		mainNpcData?.DoActionEnd(ActionId);
		DoOnRelease();
	}

	public void Reset()
	{
		IsArrived = false;
		IsFinished = false;
		FinishTime = 0L;
	}

	public void Evolut()
	{
		if (!IsStart)
		{
			Start();
		}
		if (FinishTime != 0L && nowTime >= FinishTime)
		{
			IsFinished = true;
			DoOnFinish();
			if (DebugConfig.b_npcActionLog)
			{
				LogTool.lsm_logObject($"nowTime{nowTime},{mainNpcData.name} ~完成Action", this);
			}
			FinishTime = 0L;
		}
		if (IsStart && !IsArrived && DestMapId == mainNpcData.birthplace && Destination == mainNpcData.point)
		{
			DoOnArrive();
		}
		if (IsFinished)
		{
			Release();
		}
		DoOnEvolut();
		if (IsOverTime())
		{
			mainNpcData?.StopAction(ActionType != NpcActionType.ActionAP);
		}
	}

	public bool IsOverTime()
	{
		return nowTime - StartTime > WorldTime.Standard_day;
	}

	public void EnterCD()
	{
		ActionConfBase actionConfBase = GetActionConf();
		if (actionConfBase != null && actionConfBase.cdTime > 0)
		{
			int num = actionConfBase.cdTime;
			if (Singleton<GDataManager>.Instance.playerData.isSandBoxMode && (ActionType == NpcActionType.ActionAP || ActionType == NpcActionType.ActionAB))
			{
				num = num * NpcActionUtil.worldTimeConfig.cdSandBoxFactor / 100;
			}
			actionOnCD.Add(new NpcActionCDData
			{
				type = ActionType,
				actionId = ActionId,
				npcId = ((ActionType == NpcActionType.ActionAP) ? 1 : MainNpcId),
				endTime = nowTime + num
			});
		}
	}

	public void EnterActionSpecificCD()
	{
		ActionConfBase actionConfBase = GetActionConf();
		if (actionConfBase != null && actionConfBase.gcdTime > 0)
		{
			actionOnCD.Add(new NpcActionCDData
			{
				type = ActionType,
				actionId = ActionId,
				npcId = 0,
				endTime = nowTime + actionConfBase.gcdTime
			});
		}
	}

	public static void CheckExitCD()
	{
		List<NpcActionCDData> list = new List<NpcActionCDData>();
		foreach (NpcActionCDData item in actionOnCD)
		{
			if (nowTime >= item.endTime)
			{
				list.Add(item);
			}
		}
		foreach (NpcActionCDData item2 in list)
		{
			actionOnCD.Remove(item2);
		}
	}

	public static bool IsOnCD(int actionId, NpcActionType actionType, int npcId)
	{
		return actionOnCD.Exists((NpcActionCDData d) => d.actionId == actionId && d.type == actionType && d.npcId == npcId);
	}

	public static bool IsOnCD(int actionId, NpcActionType actionType)
	{
		return actionOnCD.Exists((NpcActionCDData d) => d.actionId == actionId && d.type == actionType);
	}

	public static void AddOccupy(int mapId, Point point)
	{
		string key = $"{mapId}_{point.X},{point.Y}";
		if (!pointOccupys.ContainsKey(key))
		{
			pointOccupys.Add(key, 1);
		}
	}

	public static void RemoveOccupy(int mapId, Point point)
	{
		string key = $"{mapId}_{point.X},{point.Y}";
		pointOccupys.Remove(key);
	}

	public static bool IsOnOccupy(int mapId, Point point)
	{
		string key = $"{mapId}_{point.X},{point.Y}";
		return pointOccupys.ContainsKey(key);
	}

	public static bool IsOnOccupy(int mapId, string point)
	{
		string key = $"{mapId}_{point}";
		return pointOccupys.ContainsKey(key);
	}

	public virtual void DoOnStart()
	{
	}

	public virtual void DoOnArrive()
	{
	}

	public virtual void DoOnFinish()
	{
	}

	public virtual void DoOnEvolut()
	{
	}

	public virtual void StartMove()
	{
	}

	public virtual void OnConfError()
	{
		mainNpcData?.StopAction(finish: false);
		Debug.LogError($"GetActionConf error:{ActionType}->{ActionId}");
	}

	public virtual void DoOnRelease()
	{
	}
}
