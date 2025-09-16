using System;
using System.Collections.Generic;
using System.Drawing;
using GProject.Data;
using IEvent;
using Manager;
using Newtonsoft.Json;
using UnityEngine;

[Serializable]
public class RuntimeGangData
{
	public int gangDataId;

	public int _gangLv;

	public GroupGangType typeOnGroup;

	public int Style;

	public string GangName = "";

	[JsonIgnore]
	public string NameM = "";

	[JsonIgnore]
	public string NameS = "";

	public long _money;

	public int City;

	public List<int> WuXueList = new List<int>();

	public Dictionary<int, List<int>> GangAllNpc = new Dictionary<int, List<int>>();

	public bool canCreate;

	public bool isEmpty;

	public bool isDisuse;

	public Dictionary<int, GangTask> taskDict = new Dictionary<int, GangTask>();

	public List<int> exShopItemIdList = new List<int>();

	public int originalNpcCount;

	public long nextRecruitmentTime;

	public long nextTaskRefreshTime;

	public int stationMapId;

	public NPCData deaconNpc;

	public NPCData managerNpc;

	public NPCData adviserNpc;

	public NPCData depotManagerNpc;

	public Dictionary<int, List<NPCData>> guardNpcDict = new Dictionary<int, List<NPCData>>();

	public long lastPlayerJoinTime;

	public long lastPlayerExitTime;

	public List<int> chaseNpcIds = new List<int>();

	public List<GangPropertyInfo> propertyInfos;

	private static PlayerData playerData => Singleton<GDataManager>.Instance.playerData;

	[JsonIgnore]
	public int gangLv
	{
		get
		{
			if (_gangLv == 0)
			{
				_gangLv = GangData.lv;
			}
			return _gangLv;
		}
		set
		{
			_gangLv = Math.Min(value, GangLvData.GetGangLvMax());
		}
	}

	[JsonIgnore]
	public GangData GangData
	{
		get
		{
			Singleton<GDataManager>.Instance.m_gangDataDic.TryGetValue(gangDataId, out var value);
			return value;
		}
	}

	[JsonIgnore]
	public string NameWithCity => GangName + "(" + MapManager.GetMapName(StationData.parentMapId) + ")";

	[JsonIgnore]
	public string NameWithGroupType => GangName + "(" + GangNameData.GetGroupGangTypeTitle(typeOnGroup) + ")";

	[JsonIgnore]
	public string NameWithCityAndGroupType => GangName + "(" + MapManager.GetMapName(StationData.parentMapId) + "-" + GangNameData.GetGroupGangTypeTitle(typeOnGroup) + ")";

	[JsonIgnore]
	public string NameWithRelation
	{
		get
		{
			if (GangGroup.GetTypeWithGroup(playerData.gang, gangDataId) != GroupGangType.None)
			{
				return GangName + "(" + GangNameData.GetGroupGangTypeTitle(GangGroup.GetTypeWithGroup(playerData.gang, gangDataId)) + ")";
			}
			return GangName;
		}
	}

	[JsonIgnore]
	public long Money
	{
		get
		{
			return _money;
		}
		set
		{
			value = Math.Max(value, 0L);
			_money = value;
		}
	}

	[JsonIgnore]
	public Dictionary<int, List<int>> GroupAllNpc => GangGroup.Get(this).GetMainGang().GangAllNpc;

	[JsonIgnore]
	public int GangNpcCount
	{
		get
		{
			int num = 0;
			foreach (KeyValuePair<int, List<int>> item in GangAllNpc)
			{
				num += item.Value.Count;
			}
			return num;
		}
	}

	[JsonIgnore]
	public bool IsPlayJoin => gangDataId == playerData.gang;

	[JsonIgnore]
	public bool IsPlayOwn
	{
		get
		{
			if (GangGroup.IsSameGangGroup(gangDataId, playerData.gang))
			{
				return playerData.gangLv == 1;
			}
			return false;
		}
	}

	[JsonIgnore]
	public GangStationData StationData => Singleton<GDataManager>.Instance.gangStationDict[stationMapId];

	public void LvUp()
	{
		if (gangLv < GangLvData.GetGangLvMax())
		{
			MoneyAdd(GangLvData.GetData(gangLv).reqGangMoney * -1, tip: true);
			gangLv++;
		}
	}

	public void MoneyAdd(long delta, bool tip = false)
	{
		if (delta == 0L)
		{
			return;
		}
		long money = Money;
		Money += delta;
		long num = Money - money;
		if (tip && num != 0L)
		{
			string text = ((num > 0) ? $"+{num}" : num.ToString());
			if (IsPlayOwn)
			{
				UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("GangMoneyChangeTip", text), 0L);
			}
		}
		if (IsPlayJoin)
		{
			EventSystem.Fire(EventName.OnMyGangMoneyChange, num);
		}
	}

	public int GetMemberNum()
	{
		int num = 0;
		foreach (KeyValuePair<int, List<int>> item in GroupAllNpc)
		{
			if (item.Key <= 5)
			{
				num += item.Value.Count;
			}
		}
		return num;
	}

	public void Dissolve()
	{
		if (canCreate)
		{
			isEmpty = true;
		}
		gangLv = 1;
		Money = 0L;
		if (IsPlayJoin)
		{
			GamePlaySingleton<GangManager>.Instance.PlayerExitGang();
		}
		ClearAllMember();
		StationData.SetFreezPos(state: true);
		StationData.UpdateStationTouch(hasGang: false);
		for (int num = chaseNpcIds.Count - 1; num >= 0; num--)
		{
			IJiaoQingable jiaoQingableById = Singleton<NpcDataManager>.Instance.GetJiaoQingableById(chaseNpcIds[num]);
			if (jiaoQingableById != null)
			{
				UndoChaseMember(jiaoQingableById);
			}
		}
		chaseNpcIds.Clear();
		GangGroup gangGroup = GangGroup.Get(this);
		List<GangAttackAgentInfo> list = new List<GangAttackAgentInfo>();
		List<GangAttackAgentInfo> list2 = new List<GangAttackAgentInfo>();
		foreach (GangAttackAgentInfo attackPlayerGangAgent in playerData.attackPlayerGangAgents)
		{
			if (gangGroup.IsGroupGang(attackPlayerGangAgent.gangId_src))
			{
				list.Add(attackPlayerGangAgent);
			}
			if (gangGroup.IsGroupGang(attackPlayerGangAgent.gangId_dest))
			{
				list2.Add(attackPlayerGangAgent);
			}
		}
		foreach (GangAttackAgentInfo item in list)
		{
			item.DoResult(succ: false);
		}
		foreach (GangAttackAgentInfo item2 in list2)
		{
			item2.DoResult(succ: true);
		}
		if (propertyInfos == null)
		{
			return;
		}
		foreach (GangPropertyInfo propertyInfo in propertyInfos)
		{
			propertyInfo.UpdatePropertyTouch();
		}
	}

	public void Form(string name)
	{
		GangName = name;
		isEmpty = false;
		GamePlaySingleton<GangManager>.Instance.PlayerJoinGang(gangDataId);
		ClearAllMember();
		gangLv = 1;
		Money = 0L;
		GangAllNpc[1].Add(1);
		playerData.gang = gangDataId;
		playerData.gangLv = 1;
		playerData.gangCoin = StationData.initGangCoin;
		StationData.SetFreezPos(state: false);
		StationData.UpdateStationTouch(hasGang: true);
		if (propertyInfos != null)
		{
			foreach (GangPropertyInfo propertyInfo in propertyInfos)
			{
				propertyInfo.UpdatePropertyTouch();
			}
		}
		Singleton<PlayerDataManager>.Instance.ChangeCurrency(CurrencyStyle.CurrencyStyle_Sliver, StationData.reqGold * -1);
		MoneyAdd(StationData.reqGold, tip: true);
	}

	public void Disuse()
	{
		isDisuse = true;
		guardNpcDict.Clear();
		deaconNpc = null;
		managerNpc = null;
		adviserNpc = null;
		depotManagerNpc = null;
		if (propertyInfos == null)
		{
			return;
		}
		foreach (GangPropertyInfo propertyInfo in propertyInfos)
		{
			propertyInfo.UpdatePropertyTouch();
		}
	}

	public void UnDisuse()
	{
		isDisuse = false;
		GenFuncNpcs();
		if (propertyInfos != null)
		{
			return;
		}
		InitProperty();
		foreach (GangPropertyInfo propertyInfo in propertyInfos)
		{
			propertyInfo.UpdatePropertyTouch();
		}
	}

	public void GenFuncNpcs()
	{
		GangStationTypeData gangStationTypeData = GangStationTypeData.Get(StationData.stationType);
		deaconNpc = GenNpc(gangStationTypeData.deaconPos, stationMapId, string.Format(Singleton<LanguageManager>.Instance.GetTextByKey("GangStationDeacon"), GangName));
		managerNpc = GenNpc(gangStationTypeData.managerPos, stationMapId, string.Format(Singleton<LanguageManager>.Instance.GetTextByKey("GangStationManager"), GangName));
		adviserNpc = GenNpc(gangStationTypeData.adviserPos, stationMapId, string.Format(Singleton<LanguageManager>.Instance.GetTextByKey("GangStationAdviser"), GangName));
		depotManagerNpc = GenNpc(gangStationTypeData.depotManagerPos, StationData.depotMapId, string.Format(Singleton<LanguageManager>.Instance.GetTextByKey("GangStationDepotManager"), GangName));
		depotManagerNpc.SetTagIcon("Tag/1003");
		string guardNpcName = string.Format(Singleton<LanguageManager>.Instance.GetTextByKey("GangStationGuard"), GangName);
		GenGuardNpc(stationMapId, gangStationTypeData.stationGuardPosList);
		GenGuardNpc(StationData.depotMapId, gangStationTypeData.depotGuardPosList);
		GenGuardNpc(StationData.backRoomMapId, gangStationTypeData.backRoomGuardPosList);
		void GenGuardNpc(int mapId, List<Point> posList)
		{
			List<NPCData> list = new List<NPCData>();
			guardNpcDict.Add(mapId, list);
			foreach (Point pos in posList)
			{
				NPCData nPCData = GenNpc(pos, mapId, guardNpcName);
				nPCData.dialogTsID = Singleton<GDataManager>.Instance.gangStationDialog.guardDialogId;
				list.Add(nPCData);
			}
		}
		NPCData GenNpc(Point point, int mapId, string name)
		{
			int sex = UnityEngine.Random.Range(1, 2);
			NpcTempData npcTempData = new NpcTempData
			{
				name = name,
				sex = sex,
				attribute = 6,
				map = mapId,
				point = point
			};
			npcTempData.id = GamePlaySingleton<WorldEvolutionManager>.Instance.GenNpcId(FunTool.GetUniqueID());
			NPCData temporarilyNpcData = Singleton<NpcManager>.Instance.GetTemporarilyNpcData(npcTempData);
			temporarilyNpcData.gang = gangDataId;
			return temporarilyNpcData;
		}
	}

	public int GetMemberCountGreaterEqualAttribute(int attr)
	{
		int num = 0;
		foreach (List<int> value in GroupAllNpc.Values)
		{
			foreach (int item in value)
			{
				IJiaoQingable jiaoQingableById = Singleton<NpcDataManager>.Instance.GetJiaoQingableById(item);
				if (jiaoQingableById.gang != 0 && jiaoQingableById.attribute >= attr)
				{
					num++;
				}
			}
		}
		return num;
	}

	public List<IJiaoQingable> GetMemberListGreaterEqualAttribute(int attr)
	{
		List<IJiaoQingable> list = new List<IJiaoQingable>();
		foreach (List<int> value in GroupAllNpc.Values)
		{
			foreach (int item in value)
			{
				IJiaoQingable jiaoQingableById = Singleton<NpcDataManager>.Instance.GetJiaoQingableById(item);
				if (jiaoQingableById.gang != 0 && jiaoQingableById.attribute >= attr)
				{
					list.Add(jiaoQingableById);
				}
			}
		}
		return list;
	}

	public List<IJiaoQingable> GetMemberListOfStrongest(int count, Func<IJiaoQingable, bool> checkFunc = null)
	{
		return FunTool.GetSortItemListInCollection(GetAllMember(), count, checkFunc, (IJiaoQingable d) => d.attribute);
	}

	public IJiaoQingable GetHeader()
	{
		if (GangAllNpc[1].Count == 0)
		{
			return null;
		}
		return Singleton<NpcDataManager>.Instance.GetJiaoQingableById(GangAllNpc[1][0]);
	}

	public List<IJiaoQingable> GetAllMember()
	{
		List<IJiaoQingable> list = new List<IJiaoQingable>();
		foreach (KeyValuePair<int, List<int>> item in GangAllNpc)
		{
			foreach (int item2 in item.Value)
			{
				IJiaoQingable jiaoQingableById = Singleton<NpcDataManager>.Instance.GetJiaoQingableById(item2);
				if (jiaoQingableById != null)
				{
					list.Add(jiaoQingableById);
				}
			}
		}
		return list;
	}

	public List<NPCData> GetAllGroupBattleNpcMember()
	{
		List<NPCData> list = new List<NPCData>();
		foreach (KeyValuePair<int, List<int>> item in GangAllNpc)
		{
			if (item.Key > 5)
			{
				continue;
			}
			foreach (int item2 in item.Value)
			{
				NPCData npcData = FunTool.GetNpcData(item2);
				if (npcData != null && npcData.CanJoinBattle())
				{
					list.Add(npcData);
				}
			}
		}
		return list;
	}

	public void ClearAllMember()
	{
		foreach (KeyValuePair<int, List<int>> item in GangAllNpc)
		{
			foreach (int item2 in item.Value)
			{
				IJiaoQingable jiaoQingableById = Singleton<NpcDataManager>.Instance.GetJiaoQingableById(item2);
				if (jiaoQingableById != null)
				{
					jiaoQingableById.gang = 0;
					jiaoQingableById.gangLv = 0;
				}
			}
			GangAllNpc[item.Key].Clear();
		}
	}

	public void AddMember(IJiaoQingable data, int rank = 5, bool addLife = false)
	{
		if (data.gang != gangDataId)
		{
			if (IsRankMemberCountLimit(rank))
			{
				rank = 6;
			}
			if (data.gang != 0)
			{
				GamePlaySingleton<GangManager>.Instance.GetGangById(data.gang).RemoveMember(data, addLife: true);
			}
			GangAllNpc[rank].Add(data.jiaoQingId);
			data.gang = gangDataId;
			data.gangLv = rank;
			NPCData nPCData = data as NPCData;
			if (addLife)
			{
				nPCData?.AddLife(Singleton<LanguageManager>.Instance.GetTextByKey("JoinGangSuccess", GangName));
			}
		}
	}

	public void RemoveMember(IJiaoQingable data, bool addLife = false)
	{
		if (data != null && data.gangLv != 0 && data.gang != 0 && data.gang == gangDataId)
		{
			GangAllNpc[data.gangLv].Remove(data.jiaoQingId);
			data.gang = 0;
			data.gangLv = 0;
			NPCData nPCData = data as NPCData;
			if (addLife)
			{
				nPCData?.AddLife(Singleton<LanguageManager>.Instance.GetTextByKey("GangExpelMemberNpcLife", GangName));
			}
		}
	}

	public void RemoveMember(int id, bool addLife = false)
	{
		IJiaoQingable jiaoQingableById = Singleton<NpcDataManager>.Instance.GetJiaoQingableById(id);
		RemoveMember(jiaoQingableById, addLife);
	}

	public bool IsMember(IJiaoQingable data)
	{
		foreach (List<int> value in GangAllNpc.Values)
		{
			if (value.Contains(data.jiaoQingId))
			{
				return true;
			}
		}
		return false;
	}

	public void ChaseMember(IJiaoQingable data)
	{
		if (data.jiaoQingId != 1 && data.chaseGang != gangDataId && !chaseNpcIds.Contains(data.jiaoQingId))
		{
			data.chaseGang = gangDataId;
			NPCData nPCData = (NPCData)data;
			nPCData.name = "（被" + GangName + "追杀）\n" + nPCData.name;
			chaseNpcIds.Add(nPCData.jiaoQingId);
			nPCData.PlayerLove(-50);
			nPCData.AddLife(Singleton<LanguageManager>.Instance.GetTextByKey("GangChaseMemberNpcLife", GangName, nPCData.GetOriginName()));
			EventSystem.Fire(EventName.OnNpcReName, nPCData);
			EventSystem.Fire(EventName.OnUpDataTouch);
			Debug.Log($"{nPCData.name}在{nPCData.birthplace} :{nPCData.point}");
		}
	}

	public void UndoChaseMember(IJiaoQingable data)
	{
		data.chaseGang = 0;
		chaseNpcIds.Remove(data.jiaoQingId);
		NPCData nPCData = (NPCData)data;
		nPCData.name = nPCData.name.Replace("（被" + GangName + "追杀）\n", string.Empty);
		nPCData.PlayerLove(10);
		nPCData.AddLife(Singleton<LanguageManager>.Instance.GetTextByKey("GangUndoChaseMemberNpcLife", GangName, nPCData.GetOriginName()));
		EventSystem.Fire(EventName.OnNpcReName, nPCData);
		EventSystem.Fire(EventName.OnUpDataTouch);
	}

	public void CaptivityMember(IJiaoQingable data)
	{
		if (data.jiaoQingId != 1)
		{
			NPCData nPCData = (NPCData)data;
			bool flag = nPCData.gangCaptivity == 0;
			nPCData.StopAction(finish: false);
			nPCData.gangCaptivity = gangDataId;
			nPCData.kidnapState = 2;
			nPCData.dialogID = 0;
			nPCData.entity?.PlayIdle();
			nPCData.entity?.SetDialog(isShow: false);
			nPCData.dialogName = string.Empty;
			nPCData.animationName = string.Empty;
			nPCData.dialogActionID = 0;
			if (flag)
			{
				nPCData.PlayerLove(-50);
			}
			nPCData.MarkJuQingPos();
			Point[] points = FunTool.GetPoints(StationData.capturePos);
			int num = (nPCData.gangCaptureIndex = UnityEngine.Random.Range(0, points.Length));
			Point point = points[num];
			nPCData.SetPoint(point, StationData.backRoomMapId, warpEntity: true);
		}
	}

	public void ReleaseCaptivityMember(IJiaoQingable data)
	{
		if (data.jiaoQingId != 1)
		{
			NPCData obj = (NPCData)data;
			obj.gangCaptivity = 0;
			obj.kidnapState = 0;
			Point mapDefaultPoint = MapManager.GetMapDefaultPoint(StationData.parentMapId);
			obj.SetPoint(mapDefaultPoint, StationData.parentMapId, warpEntity: true);
		}
	}

	public void GangAbdicate(IJiaoQingable data)
	{
		if (data.jiaoQingId != 1 && playerData.gangLv == 1)
		{
			int key = data.gangLv;
			int key2 = 1;
			GangAllNpc[key2].Remove(1);
			GangAllNpc[key2].Add(data.jiaoQingId);
			data.gangLv = key2;
			GangAllNpc[key].Remove(data.jiaoQingId);
			GangAllNpc[key].Add(1);
			playerData.gangLv = key;
		}
	}

	public void InitProperty()
	{
		if (propertyInfos == null)
		{
			propertyInfos = new List<GangPropertyInfo>();
		}
		foreach (int initPropertyId in StationData.GetInitPropertyIds())
		{
			if (GangGroup.GetPropertyInfo(initPropertyId) != null)
			{
				continue;
			}
			GangPropertyInfo gangPropertyInfo = new GangPropertyInfo(gangDataId, initPropertyId);
			if (!isEmpty || gangPropertyInfo.GetPropertyType() == GangPropertyType.Trade)
			{
				propertyInfos.Add(gangPropertyInfo);
				if (gangPropertyInfo.GetPropertyType() == GangPropertyType.Mine)
				{
					GangPropertyData.InitMineTouch(gangPropertyInfo);
				}
			}
		}
	}

	public GangPropertyInfo GetPropertyInfo(int id)
	{
		if (propertyInfos == null)
		{
			return null;
		}
		foreach (GangPropertyInfo propertyInfo in propertyInfos)
		{
			if (propertyInfo.id == id)
			{
				return propertyInfo;
			}
		}
		return null;
	}

	public GangPropertyInfo GetPropertyInfoByTouchId(int touchId)
	{
		if (touchId == 0)
		{
			return null;
		}
		if (propertyInfos == null)
		{
			return null;
		}
		foreach (GangPropertyInfo propertyInfo in propertyInfos)
		{
			if (propertyInfo.GetPropertyType() == GangPropertyType.Shop)
			{
				TouchData propertyTouch = GangPropertyData.GetPropertyTouch(propertyInfo.id);
				if (propertyTouch != null && propertyTouch.id == touchId)
				{
					return propertyInfo;
				}
			}
		}
		return null;
	}

	public bool IsOwnProperty(int id)
	{
		if (propertyInfos == null)
		{
			return false;
		}
		foreach (GangPropertyInfo propertyInfo in propertyInfos)
		{
			if (propertyInfo.id == id)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsOwnPropertyTouch(NPCData npc)
	{
		if (npc == null || npc.touchId == 0)
		{
			return false;
		}
		if (propertyInfos == null)
		{
			return false;
		}
		foreach (GangPropertyInfo propertyInfo in propertyInfos)
		{
			TouchData propertyTouch = GangPropertyData.GetPropertyTouch(propertyInfo.id);
			if (propertyTouch != null && propertyTouch.addTouchDataType != 14 && propertyTouch.id == npc.touchId)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsRankMemberCountLimit(int rank = 5)
	{
		int rankMemberCountLimit = GangLvData.GetRankMemberCountLimit(gangLv, rank);
		if (rankMemberCountLimit > 0)
		{
			return GroupAllNpc[rank].Count >= rankMemberCountLimit;
		}
		return false;
	}

	public bool IsLowMoneyCoverMemberSalary()
	{
		int gangMemberSalary = GangOrderData.GetGangMemberSalary(this, 2);
		return (float)GangGroup.GetTotalNetIncome(gangDataId) * 0.8f <= (float)gangMemberSalary;
	}

	public bool CheckCanRecruitNew(out string resson, int rank = 5)
	{
		resson = null;
		GangGroup gangGroup = GangGroup.Get(this);
		if (gangGroup != null && gangGroup.lowMoneyDays > 0)
		{
			resson = Singleton<LanguageManager>.Instance.GetTextByKey("GangRecruitFailResultStr_LowMoney");
			return false;
		}
		if (IsRankMemberCountLimit(rank))
		{
			resson = Singleton<LanguageManager>.Instance.GetTextByKey("GangRecruitFailResultStr_MemberLimit");
			return false;
		}
		if (IsLowMoneyCoverMemberSalary())
		{
			resson = Singleton<LanguageManager>.Instance.GetTextByKey("GangRecruitFailResultStr_SalaryLimit");
			return false;
		}
		return true;
	}

	public NPCData RecruitNew(int mapId = 0, int rank = 5)
	{
		int reqAttr = GangOrderData.Get(rank).reqAttribute;
		return FunTool.GetRandomItemInCollection(playerData.m_nPCDataDic.Values, (NPCData d) => d.attribute >= reqAttr && d.gang == 0 && (mapId == 0 || d.birthplace == mapId) && d.CanJoinBattle());
	}

	public void DoRecruitAhead(int cost)
	{
		if (cost <= 0)
		{
			return;
		}
		if (Money < cost)
		{
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("GangMoneyLackTip"), 0L);
			return;
		}
		MoneyAdd(-cost);
		long recruitAheadTime = GangLvData.GetRecruitAheadTime(gangLv, cost);
		nextRecruitmentTime -= recruitAheadTime;
		nextRecruitmentTime = Math.Max(nextRecruitmentTime, 1L);
		if (!GamePlaySingleton<GangManager>.Instance.CheckGangMemberRecruit(this, out var resson, 0L))
		{
			int num = Math.Max(1, WorldTime.GetTimeUnitByTime(nextRecruitmentTime - WorldTime.CurrTime, TimeUnit.D));
			if (resson == null)
			{
				resson = Singleton<LanguageManager>.Instance.GetTextByKey("GangRecruitAheadCostResultStr", num);
			}
			UIManager.Instance.ShowGetItemAddToList(null, resson, 0L);
		}
	}
}
