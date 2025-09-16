using System;
using System.Collections.Generic;
using System.Linq;
using ActionFrame.Runtime;
using Manager;
using Newtonsoft.Json;
using UnityEngine;

public class GangGroup
{
	public string guid;

	public List<int> allGangIdList = new List<int>();

	public int relation;

	public List<int> dependcyGangIdList = new List<int>();

	public List<int> suzerainGangIdList = new List<int>();

	public int lowMoneyDays;

	public long attackOtherCD;

	private static PlayerData playerData => Singleton<GDataManager>.Instance.playerData;

	public static int GangBattleTeamMemberCountLimit
	{
		get
		{
			if (playerData.teamCount != 0)
			{
				return 5;
			}
			return 3;
		}
	}

	[JsonIgnore]
	public int MainId => GetMainGang()?.gangDataId ?? 0;

	[JsonIgnore]
	public bool IsOnAttckOtherCD => attackOtherCD > WorldTime.CurrTime;

	[JsonIgnore]
	public int attckOtherCDremainDays => WorldTime.GetTimeUnitByTime(attackOtherCD - WorldTime.CurrTime, TimeUnit.D);

	[JsonIgnore]
	public long Money => GetMainGang()?.Money ?? 0;

	[JsonIgnore]
	public int GangLv => GetMainGang()?.gangLv ?? 1;

	[JsonIgnore]
	public bool IsDisuse => GetMainGang()?.isDisuse ?? false;

	[JsonIgnore]
	public bool IsEmpty => GetMainGang()?.isEmpty ?? false;

	[JsonIgnore]
	public string Name => GetMainGang()?.GangName;

	[JsonIgnore]
	public bool IsPlayerOwnGroup
	{
		get
		{
			if (MainId != 0 && MainId == playerData.gang)
			{
				return playerData.gangLv == 1;
			}
			return false;
		}
	}

	[JsonIgnore]
	public bool IsPlayerJoinGroup
	{
		get
		{
			if (MainId != 0)
			{
				return MainId == playerData.gang;
			}
			return false;
		}
	}

	public static GangGroup Get(RuntimeGangData gang)
	{
		if (gang == null)
		{
			return null;
		}
		if (playerData == null || playerData.gangGroups == null)
		{
			return null;
		}
		foreach (GangGroup gangGroup in playerData.gangGroups)
		{
			if (gangGroup.IsGroupGang(gang))
			{
				return gangGroup;
			}
		}
		return new GangGroup(gang);
	}

	public static GangGroup Get(int gangId)
	{
		if (gangId == 0)
		{
			return null;
		}
		return Get(GamePlaySingleton<GangManager>.Instance.GetGangById(gangId));
	}

	public static void InitGangGroup()
	{
		if (playerData.gangGroups == null)
		{
			playerData.gangGroups = new List<GangGroup>();
		}
		foreach (RuntimeGangData value in GamePlaySingleton<GangManager>.Instance.RuntimeGangDataDict.Values)
		{
			if (Get(value) == null)
			{
				new GangGroup(value);
			}
		}
		List<GangGroup> list = new List<GangGroup>();
		foreach (GangGroup gangGroup in playerData.gangGroups)
		{
			if (gangGroup.MainId == 0)
			{
				list.Add(gangGroup);
			}
			else
			{
				RuntimeGangData mainGang = gangGroup.GetMainGang();
				if (mainGang.canCreate)
				{
					if (mainGang.isDisuse)
					{
						mainGang.UnDisuse();
					}
				}
				else if (mainGang.GetHeader() == null)
				{
					mainGang.Disuse();
					list.Add(gangGroup);
				}
			}
			for (int num = gangGroup.dependcyGangIdList.Count - 1; num >= 0; num--)
			{
				int item = gangGroup.dependcyGangIdList[num];
				if (gangGroup.allGangIdList.Contains(item))
				{
					gangGroup.dependcyGangIdList.Remove(item);
				}
			}
			for (int num2 = gangGroup.suzerainGangIdList.Count - 1; num2 >= 0; num2--)
			{
				int item2 = gangGroup.suzerainGangIdList[num2];
				if (gangGroup.allGangIdList.Contains(item2))
				{
					gangGroup.suzerainGangIdList.Remove(item2);
				}
			}
		}
		foreach (GangGroup item3 in list)
		{
			playerData.gangGroups.Remove(item3);
		}
	}

	public static void ResetGroupRelation()
	{
		GangGroup gangGroup = Get(GamePlaySingleton<GangManager>.Instance.GetGangById(playerData.gang));
		foreach (GangGroup gangGroup2 in playerData.gangGroups)
		{
			if (gangGroup2 == gangGroup)
			{
				gangGroup2.relation = 100;
			}
			else
			{
				gangGroup2.relation = 0;
			}
		}
	}

	public static int GetGroupRelation(int gangId)
	{
		if (playerData.gang == 0)
		{
			return 0;
		}
		if (playerData.IsMyGroupGang(gangId))
		{
			return 100;
		}
		return Get(GamePlaySingleton<GangManager>.Instance.GetGangById(gangId))?.relation ?? 0;
	}

	public static int SetGroupRelation(int gangId, int relation)
	{
		GangGroup gangGroup = Get(GamePlaySingleton<GangManager>.Instance.GetGangById(gangId));
		if (gangGroup == null)
		{
			return 0;
		}
		return SetGroupRelation(gangGroup, relation);
	}

	public static int SetGroupRelation(GangGroup group, int relation)
	{
		int delta = relation - group.relation;
		return SetGroupRelationDelta(group, delta);
	}

	public static int SetGroupRelationDelta(int gangId, int delta)
	{
		if (playerData.gang == 0)
		{
			return 0;
		}
		if (playerData.IsMyGroupGang(gangId))
		{
			return 100;
		}
		GangGroup gangGroup = Get(GamePlaySingleton<GangManager>.Instance.GetGangById(gangId));
		if (gangGroup == null)
		{
			return 0;
		}
		return SetGroupRelationDelta(gangGroup, delta);
	}

	public static int SetGroupRelationDelta(GangGroup group, int delta)
	{
		int num = group.relation;
		int num2 = Math.Clamp(num + delta, -100, 100);
		int num3 = num2 - num;
		group.relation = num2;
		if (num3 != 0)
		{
			string text = ((num3 > 0) ? $"+{num3}" : num3.ToString());
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("GangRelationChangeLips", group.Name, text), 0L);
		}
		return num2;
	}

	public static bool IsSameGangGroup(int gangId_1, int gangId_2)
	{
		if (gangId_1 == 0 || gangId_2 == 0)
		{
			return false;
		}
		if (gangId_1 == gangId_2)
		{
			return true;
		}
		GangGroup gangGroup = Get(GamePlaySingleton<GangManager>.Instance.GetGangById(gangId_1));
		GangGroup gangGroup2 = Get(GamePlaySingleton<GangManager>.Instance.GetGangById(gangId_2));
		return gangGroup == gangGroup2;
	}

	public static bool IsOnSameGangGroup(IJiaoQingable data_1, IJiaoQingable data_2)
	{
		if (data_1.gang == 0 || data_2.gang == 0)
		{
			return false;
		}
		if (data_1.gang == data_2.gang)
		{
			return true;
		}
		GangGroup gangGroup = Get(GamePlaySingleton<GangManager>.Instance.GetGangById(data_1.gang));
		GangGroup gangGroup2 = Get(GamePlaySingleton<GangManager>.Instance.GetGangById(data_2.gang));
		return gangGroup == gangGroup2;
	}

	public static bool IsOnDiffGangGroup(IJiaoQingable data_1, IJiaoQingable data_2)
	{
		if (data_1.gang == 0 || data_2.gang == 0)
		{
			return false;
		}
		if (data_1.gang == data_2.gang)
		{
			return false;
		}
		GangGroup gangGroup = Get(GamePlaySingleton<GangManager>.Instance.GetGangById(data_1.gang));
		GangGroup gangGroup2 = Get(GamePlaySingleton<GangManager>.Instance.GetGangById(data_2.gang));
		return gangGroup != gangGroup2;
	}

	public static GroupGangType GetTypeWithGroup(int src, int desc)
	{
		RuntimeGangData gangById = GamePlaySingleton<GangManager>.Instance.GetGangById(src);
		RuntimeGangData gangById2 = GamePlaySingleton<GangManager>.Instance.GetGangById(desc);
		GangGroup gangGroup = Get(gangById);
		GangGroup gangGroup2 = Get(gangById2);
		if (gangGroup == null || gangGroup2 == null)
		{
			return GroupGangType.None;
		}
		if (gangGroup == gangGroup2)
		{
			return gangById2.typeOnGroup;
		}
		if (gangGroup2.dependcyGangIdList.Contains(src) || gangGroup.suzerainGangIdList.Contains(desc))
		{
			return GroupGangType.SuzerainGang;
		}
		if (gangGroup.dependcyGangIdList.Contains(desc) || gangGroup2.suzerainGangIdList.Contains(src))
		{
			return GroupGangType.DependcyGang;
		}
		return GroupGangType.None;
	}

	public static long GetGroupMoney(RuntimeGangData gang)
	{
		GangGroup gangGroup = Get(gang);
		RuntimeGangData mainGang = gangGroup.GetMainGang();
		if (mainGang == null)
		{
			return 0L;
		}
		foreach (int allGangId in gangGroup.allGangIdList)
		{
			RuntimeGangData gangById = GamePlaySingleton<GangManager>.Instance.GetGangById(allGangId);
			if (gangById != null && gangById != mainGang)
			{
				mainGang.Money += gangById.Money;
				gangById.Money = 0L;
			}
		}
		return mainGang.Money;
	}

	public static long GetTotalNetIncome(int gangId)
	{
		long allPropertyIncome = GetAllPropertyIncome(gangId);
		long gangTributeIn = GetGangTributeIn(gangId);
		long gangTributeOut = GetGangTributeOut(gangId);
		long gangMemberTotalSalary = GetGangMemberTotalSalary(gangId);
		return allPropertyIncome + gangTributeIn - gangTributeOut - gangMemberTotalSalary;
	}

	public static long GetGangMemberTotalSalary(int gangId)
	{
		long num = 0L;
		GangGroup gangGroup = Get(GamePlaySingleton<GangManager>.Instance.GetGangById(gangId));
		if (gangGroup == null)
		{
			return num;
		}
		RuntimeGangData mainGang = gangGroup.GetMainGang();
		if (mainGang == null)
		{
			return num;
		}
		foreach (List<int> value in mainGang.GangAllNpc.Values)
		{
			foreach (int item in value)
			{
				IJiaoQingable jiaoQingableById = Singleton<NpcDataManager>.Instance.GetJiaoQingableById(item);
				num += GangOrderData.GetGangMemberSalary(jiaoQingableById);
			}
		}
		return num;
	}

	public static long PayGangMemberSalary(RuntimeGangData gang)
	{
		long num = 0L;
		GangGroup gangGroup = Get(gang);
		if (gangGroup == null)
		{
			return num;
		}
		RuntimeGangData mainGang = gangGroup.GetMainGang();
		if (mainGang == null)
		{
			return num;
		}
		foreach (List<int> value in mainGang.GangAllNpc.Values)
		{
			foreach (int item in value)
			{
				IJiaoQingable jiaoQingableById = Singleton<NpcDataManager>.Instance.GetJiaoQingableById(item);
				long val = GangOrderData.GetGangMemberSalary(jiaoQingableById);
				val = Math.Min(val, mainGang.Money - num);
				if (val > 0)
				{
					jiaoQingableById.SetCoin(jiaoQingableById.GetCoin() + val);
					num += val;
				}
			}
		}
		return num;
	}

	public static List<GangPropertyInfo> GetGangGroupPropetys(int gangId)
	{
		List<GangPropertyInfo> list = new List<GangPropertyInfo>();
		GangGroup gangGroup = Get(GamePlaySingleton<GangManager>.Instance.GetGangById(gangId));
		if (gangGroup == null)
		{
			return list;
		}
		foreach (RuntimeGangData gang in gangGroup.GetGangs(GroupGangType.MainAndSubGang))
		{
			if (gang.propertyInfos != null)
			{
				list.AddRange(gang.propertyInfos);
			}
		}
		return list;
	}

	public static GangPropertyInfo GetPropertyInfo(int id)
	{
		foreach (RuntimeGangData value in GamePlaySingleton<GangManager>.Instance.RuntimeGangDataDict.Values)
		{
			GangPropertyInfo propertyInfo = value.GetPropertyInfo(id);
			if (propertyInfo != null)
			{
				return propertyInfo;
			}
		}
		return null;
	}

	public static long GetPropertyTypeIncome(int gangId, GangPropertyType type)
	{
		long num = 0L;
		foreach (GangPropertyInfo gangGroupPropety in GetGangGroupPropetys(gangId))
		{
			if (gangGroupPropety.GetPropertyType() == type)
			{
				num += gangGroupPropety.GetIncome();
			}
		}
		return num;
	}

	public static long GetAllPropertyIncome(int gangId)
	{
		long num = 0L;
		foreach (GangPropertyInfo gangGroupPropety in GetGangGroupPropetys(gangId))
		{
			num += gangGroupPropety.GetIncome();
		}
		return num;
	}

	public static long GetGangTributeIn(int gangId)
	{
		long num = 0L;
		GangGroup gangGroup = Get(GamePlaySingleton<GangManager>.Instance.GetGangById(gangId));
		if (gangGroup == null)
		{
			return num;
		}
		RuntimeGangData mainGang = gangGroup.GetMainGang();
		if (mainGang == null)
		{
			return num;
		}
		List<RuntimeGangData> gangs = gangGroup.GetGangs(GroupGangType.DependcyGang);
		HashSet<GangGroup> hashSet = new HashSet<GangGroup>();
		foreach (RuntimeGangData item in gangs)
		{
			GangGroup gangGroup2 = Get(item);
			if (gangGroup2 != null && gangGroup2.MainId != 0 && gangGroup2 != gangGroup)
			{
				hashSet.Add(gangGroup2);
			}
		}
		foreach (GangGroup item2 in hashSet)
		{
			long gangTributeOutSingleValue = GetGangTributeOutSingleValue(item2.MainId, mainGang);
			num += gangTributeOutSingleValue;
		}
		return num;
	}

	public static long GetGangTributeOut(int gangId)
	{
		long num = 0L;
		GangGroup gangGroup = Get(GamePlaySingleton<GangManager>.Instance.GetGangById(gangId));
		if (gangGroup == null)
		{
			return num;
		}
		if (gangGroup.MainId == 0)
		{
			return num;
		}
		foreach (RuntimeGangData gang in gangGroup.GetGangs(GroupGangType.SuzerainGang))
		{
			long gangTributeOutSingleValue = GetGangTributeOutSingleValue(gangGroup.MainId, gang);
			num += gangTributeOutSingleValue;
		}
		return num;
	}

	public static long GetGangTributeOutSingleValue(int dependentMainId, RuntimeGangData gang_suzerain)
	{
		GangGroup gangGroup = Get(gang_suzerain);
		if (gangGroup == null)
		{
			return 0L;
		}
		RuntimeGangData mainGang = gangGroup.GetMainGang();
		if (mainGang == null)
		{
			return 0L;
		}
		long allPropertyIncome = GetAllPropertyIncome(dependentMainId);
		long gangMemberTotalSalary = GetGangMemberTotalSalary(dependentMainId);
		long gangTributeIn = GetGangTributeIn(dependentMainId);
		int tributeFactor = GangLvData.GetData(mainGang.gangLv).tributeFactor;
		return Math.Max(0L, allPropertyIncome + gangTributeIn - gangMemberTotalSalary) * tributeFactor / 100;
	}

	public static void PlayerAttackProperty(GangPropertyInfo info, Action<bool, NPCData> callback)
	{
		GangGroup playerGroup = playerData.GetMyGangGroup();
		if (playerGroup == null || playerGroup.IsOwnProperty(info.id))
		{
			return;
		}
		if (playerGroup.IsOnAttckOtherCD)
		{
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("GangOnAttackOtherCDTip", playerGroup.attckOtherCDremainDays), 0L);
			return;
		}
		if (info.GetAttackAgentInfo() != null)
		{
			Debug.LogError("攻占产业出现异常，该产业还存在一个战争代理！");
		}
		List<NPCData> npcList = new List<NPCData>();
		RuntimeGangData gangById = GamePlaySingleton<GangManager>.Instance.GetGangById(info.gangId);
		GangGroup group = Get(gangById);
		RuntimeGangData runtimeGangData = group?.GetMainGang();
		if (runtimeGangData != null)
		{
			npcList = (from d in runtimeGangData.GetMemberListOfStrongest(GangBattleTeamMemberCountLimit, (IJiaoQingable d) => d.id != 1 && d.gangLv < 6 && !@group.IsGroupGang(d.chaseGang) && !d.IsPartner() && d.CanJoinBattle())
				select d as NPCData).ToList();
		}
		if (npcList.Count < GangBattleTeamMemberCountLimit)
		{
			int gangLv = playerGroup.GangLv;
			int num = GangBattleTeamMemberCountLimit - npcList.Count;
			for (int num2 = 0; num2 < num; num2++)
			{
				int attribute = Mathf.Clamp(gangLv + UnityEngine.Random.Range(-1, 0), 1, 5);
				NPCData nPCData = Singleton<NpcManager>.Instance.NewBaseNpcData(attribute);
				nPCData.name = Singleton<LanguageManager>.Instance.GetTextByKey("GangPropertyGuard");
				npcList.Add(nPCData);
			}
		}
		SetGroupRelationDelta(info.gangId, -10);
		Singleton<NpcManager>.Instance.GoToBattleGeDouNPC(null, jqNpc: false, delegate(bool state)
		{
			callback(state, npcList[0]);
			if (state)
			{
				playerGroup.OccupyProperty(info);
			}
			else
			{
				int num3 = 100 * Math.Max(1, group.GangLv - playerGroup.GangLv);
				playerGroup.GetMainGang()?.MoneyAdd(-num3, tip: true);
				group.GetMainGang()?.MoneyAdd(num3);
			}
			playerGroup.SetAttckOtherCD(state);
		}, isDropGear: false, 1037, isNoPartner: false, npcList, isGangBattle: true);
	}

	public static List<int> GenBatltleTeamMembers(int gangId, GangPropertyInfo propertyInfo)
	{
		RuntimeGangData gangById = GamePlaySingleton<GangManager>.Instance.GetGangById(gangId);
		GangGroup group = Get(gangById);
		if (group == null)
		{
			return new List<int>();
		}
		RuntimeGangData mainGang = group.GetMainGang();
		if (mainGang == null)
		{
			return new List<int>();
		}
		List<NPCData> list = (from d in mainGang.GetMemberListOfStrongest(GangBattleTeamMemberCountLimit, (IJiaoQingable d) => d.id != 1 && d.gangLv < 6 && !@group.IsGroupGang(d.chaseGang) && !d.IsOnBattleTeam() && !d.IsGoOutGangBattle && d.CanJoinBattle())
			select d as NPCData).ToList();
		foreach (NPCData item in list)
		{
			item.IsGoOutGangBattle = true;
			if (item.IsFollowRole())
			{
				GamePlaySingleton<NpcFollowManager>.Instance.SetNpcFollowRole(item, follow: false);
			}
			if (propertyInfo != null)
			{
				item.StopAction(finish: false);
				item.SetPoint(propertyInfo.GetTouchPoint(), propertyInfo.GetPropertyCity(), warpEntity: true);
			}
		}
		return list.Select((NPCData d) => d.jiaoQingId).ToList();
	}

	public static List<GangGroup> GenGroupBattleAidTeam(GangGroup group_src, GangGroup group_dest)
	{
		List<GangGroup> result = new List<GangGroup>();
		if (!group_src.IsPlayerOwnGroup)
		{
			return result;
		}
		int gangCountPerc = group_src.GetGangCountPerc();
		if (gangCountPerc < 30)
		{
			return result;
		}
		int num = 1 + (gangCountPerc - 30) / 10;
		return FunTool.GetRandomItemListInCollection(playerData.gangGroups, num, delegate(GangGroup g)
		{
			if (g == group_src || g == group_dest)
			{
				return false;
			}
			return !g.IsEmpty && !g.IsDisuse && g.relation < -5;
		});
	}

	public static void DoGroupBattle(RuntimeGangData gang_target, List<NPCData> groupTeamNpcs, Action<bool> callback)
	{
		GangGroup myGangGroup = playerData.GetMyGangGroup();
		GangGroup gangGroup = Get(gang_target);
		List<NPCData> allGroupBattleNpcMember = myGangGroup.GetMainGang().GetAllGroupBattleNpcMember();
		List<NPCData> allGroupBattleNpcMember2 = gangGroup.GetMainGang().GetAllGroupBattleNpcMember();
		int battleId = 730;
		int battleSceneId = 1085;
		allGroupBattleNpcMember2.AddRange(groupTeamNpcs);
		foreach (NPCData item in allGroupBattleNpcMember)
		{
			Singleton<UIRoleAttributeDataManager>.Instance.SetNpcAttributeData(item, isZhanDou: true);
		}
		foreach (NPCData item2 in allGroupBattleNpcMember2)
		{
			Singleton<UIRoleAttributeDataManager>.Instance.SetNpcAttributeData(item2, isZhanDou: true);
		}
		List<BattleData> list = BattleDataHelper.GenBattleDataListByNPCDataList(allGroupBattleNpcMember2, sjNpc: false, battleId, 0, isDropGear: false);
		Singleton<NpcManager>.Instance.SetPartnerData(list, allGroupBattleNpcMember.ToDictionary((NPCData p) => p.jiaoQingId, (NPCData p) => p), isAllPartner: false);
		UIManager.Instance.GetUI<UIMain>().GoToBattleGeDou(list, delegate(bool isWin)
		{
			callback?.Invoke(isWin);
		}, sjNpc: false, 0, battleSceneId);
	}

	public GangGroup()
	{
		guid = guid ?? Guid.NewGuid().ToString("N");
	}

	public GangGroup(RuntimeGangData gang)
		: this()
	{
		gang.typeOnGroup = GroupGangType.MainGang;
		allGangIdList.Add(gang.gangDataId);
		if (playerData.gangGroups == null)
		{
			playerData.gangGroups = new List<GangGroup>();
		}
		playerData.gangGroups.Add(this);
	}

	public void SetAttckOtherCD(bool win)
	{
		attackOtherCD = WorldTime.CurrTime + WorldTime.Standard_day * GangLvData.GetBattleCdDay(GangLv, win);
	}

	public IJiaoQingable GetHeader()
	{
		return GetMainGang()?.GetHeader();
	}

	public int GetGangCountPerc()
	{
		return Mathf.CeilToInt((float)(allGangIdList.Count + dependcyGangIdList.Count) * 100f / (float)GamePlaySingleton<GangManager>.Instance.RuntimeGangDataDict.Count);
	}

	public List<RuntimeGangData> GetGangs(GroupGangType type = GroupGangType.All)
	{
		List<RuntimeGangData> list = new List<RuntimeGangData>();
		foreach (int allGangId in allGangIdList)
		{
			RuntimeGangData runtimeGangData = GamePlaySingleton<GangManager>.Instance.GetRuntimeGangData(allGangId);
			if ((runtimeGangData != null && runtimeGangData.typeOnGroup == type) || type == GroupGangType.All || type == GroupGangType.MainAndSubGang)
			{
				list.Add(runtimeGangData);
			}
		}
		foreach (int dependcyGangId in dependcyGangIdList)
		{
			RuntimeGangData runtimeGangData2 = GamePlaySingleton<GangManager>.Instance.GetRuntimeGangData(dependcyGangId);
			if ((runtimeGangData2 != null && GroupGangType.DependcyGang == type) || type == GroupGangType.All)
			{
				list.Add(runtimeGangData2);
			}
		}
		foreach (int suzerainGangId in suzerainGangIdList)
		{
			RuntimeGangData runtimeGangData3 = GamePlaySingleton<GangManager>.Instance.GetRuntimeGangData(suzerainGangId);
			if ((runtimeGangData3 != null && GroupGangType.SuzerainGang == type) || type == GroupGangType.All)
			{
				list.Add(runtimeGangData3);
			}
		}
		return list;
	}

	public RuntimeGangData GetMainGang()
	{
		foreach (int allGangId in allGangIdList)
		{
			RuntimeGangData runtimeGangData = GamePlaySingleton<GangManager>.Instance.GetRuntimeGangData(allGangId);
			if (runtimeGangData != null && runtimeGangData.typeOnGroup == GroupGangType.MainGang)
			{
				return runtimeGangData;
			}
		}
		return null;
	}

	public bool IsGroupGang(RuntimeGangData gang)
	{
		if (gang != null)
		{
			return allGangIdList.Contains(gang.gangDataId);
		}
		return false;
	}

	public bool IsGroupGang(int gangId)
	{
		return allGangIdList.Contains(gangId);
	}

	public void AddGang(int gangId)
	{
		AddGang(GamePlaySingleton<GangManager>.Instance.GetGangById(gangId));
	}

	public void AddGang(RuntimeGangData gang)
	{
		if (!allGangIdList.Contains(gang.gangDataId))
		{
			gang.typeOnGroup = GroupGangType.SubGang;
			if (GetMainGang() == null)
			{
				gang.typeOnGroup = GroupGangType.MainGang;
			}
			dependcyGangIdList.Remove(gang.gangDataId);
			suzerainGangIdList.Remove(gang.gangDataId);
			allGangIdList.Add(gang.gangDataId);
			GamePlaySingleton<GangManager>.Instance.RefreshStationNpcDialogId(gang.gangDataId);
		}
	}

	public void RemoveGang(int gangId)
	{
		RemoveGang(GamePlaySingleton<GangManager>.Instance.GetGangById(gangId));
	}

	public void RemoveGang(RuntimeGangData gang)
	{
		if (allGangIdList.Count <= 1)
		{
			Debug.LogError("联盟仅剩下不超过一个帮派了！");
			return;
		}
		allGangIdList.Remove(gang.gangDataId);
		if (gang.typeOnGroup == GroupGangType.MainGang)
		{
			int randomItemInCollection = FunTool.GetRandomItemInCollection(allGangIdList);
			if (GamePlaySingleton<GangManager>.Instance.GetRuntimeGangData(randomItemInCollection) != null)
			{
				gang.typeOnGroup = GroupGangType.MainGang;
				return;
			}
		}
		GamePlaySingleton<GangManager>.Instance.RefreshStationNpcDialogId(gang.gangDataId);
	}

	public bool IsOwnProperty(int id)
	{
		foreach (int allGangId in allGangIdList)
		{
			RuntimeGangData gangById = GamePlaySingleton<GangManager>.Instance.GetGangById(allGangId);
			if (gangById != null && gangById.IsOwnProperty(id))
			{
				return true;
			}
		}
		return false;
	}

	public GangPropertyInfo GetOwnPropertyInfo(int id)
	{
		foreach (int allGangId in allGangIdList)
		{
			RuntimeGangData gangById = GamePlaySingleton<GangManager>.Instance.GetGangById(allGangId);
			if (gangById != null)
			{
				GangPropertyInfo propertyInfo = gangById.GetPropertyInfo(id);
				if (propertyInfo != null)
				{
					return propertyInfo;
				}
			}
		}
		return null;
	}

	public void OccupyProperty(GangPropertyInfo info)
	{
		RuntimeGangData mainGang = GetMainGang();
		if (mainGang.gangDataId == info.gangId)
		{
			return;
		}
		RuntimeGangData gangById = GamePlaySingleton<GangManager>.Instance.GetGangById(info.gangId);
		if (!gangById.propertyInfos.Contains(info))
		{
			return;
		}
		gangById.propertyInfos.Remove(info);
		if (!mainGang.propertyInfos.Contains(info))
		{
			info.gangId = mainGang.gangDataId;
			mainGang.propertyInfos.Add(info);
			info.UpdatePropertyTouch();
			if (IsPlayerOwnGroup)
			{
				UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("GangOccupyPropertyTip", info.GetName()), 0L);
			}
			else if (Singleton<GDataManager>.Instance.playerData.IsMyGroupGang(gangById.gangDataId))
			{
				UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("GangPropertyBeOccupyedTip", info.GetName()), 0L);
			}
		}
	}

	public void ClearDependcy()
	{
		foreach (int dependcyGangId in dependcyGangIdList)
		{
			Get(GamePlaySingleton<GangManager>.Instance.GetGangById(dependcyGangId))?.suzerainGangIdList.Remove(MainId);
		}
		dependcyGangIdList.Clear();
	}

	public void TransferAllDependcy(GangGroup newSuzerain)
	{
		foreach (int dependcyGangId in dependcyGangIdList)
		{
			GangGroup gangGroup = Get(GamePlaySingleton<GangManager>.Instance.GetGangById(dependcyGangId));
			if (gangGroup != null)
			{
				gangGroup.suzerainGangIdList.Remove(MainId);
				if (!gangGroup.suzerainGangIdList.Contains(newSuzerain.MainId))
				{
					gangGroup.suzerainGangIdList.Add(newSuzerain.MainId);
				}
				if (!newSuzerain.dependcyGangIdList.Contains(dependcyGangId))
				{
					newSuzerain.dependcyGangIdList.Add(dependcyGangId);
				}
			}
		}
		dependcyGangIdList.Clear();
	}

	public void ClearSuzerain()
	{
		foreach (int suzerainGangId in suzerainGangIdList)
		{
			Get(GamePlaySingleton<GangManager>.Instance.GetGangById(suzerainGangId))?.dependcyGangIdList.Remove(MainId);
		}
		suzerainGangIdList.Clear();
	}

	public void Dissolve()
	{
		lowMoneyDays = 0;
		List<int> list = allGangIdList.Copy();
		int mainId = MainId;
		allGangIdList.Clear();
		foreach (int item in list)
		{
			RuntimeGangData gangById = GamePlaySingleton<GangManager>.Instance.GetGangById(item);
			if (gangById == null)
			{
				continue;
			}
			gangById.Dissolve();
			if (gangById.gangDataId != mainId)
			{
				gangById.typeOnGroup = GroupGangType.MainGang;
				if (!gangById.canCreate)
				{
					gangById.Disuse();
				}
			}
		}
		AddGang(mainId);
		ClearDependcy();
		ClearSuzerain();
		if (IsPlayerJoinGroup)
		{
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("GangGroupDissolveTip", Name), 0L);
		}
	}

	public void MergeGroup(RuntimeGangData gang)
	{
		GangGroup gangGroup = Get(gang);
		string name = gangGroup.Name;
		if (gang.typeOnGroup == GroupGangType.MainGang)
		{
			playerData.gangGroups.Remove(gangGroup);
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
			RuntimeGangData mainGang = GetMainGang();
			RuntimeGangData mainGang2 = gangGroup.GetMainGang();
			foreach (IJiaoQingable item3 in mainGang2.GetAllMember())
			{
				if (item3.gangLv == 1)
				{
					mainGang2.RemoveMember(item3);
				}
				else
				{
					mainGang.AddMember(item3, 6, addLife: true);
				}
			}
			foreach (int allGangId in gangGroup.allGangIdList)
			{
				AddGang(allGangId);
				RuntimeGangData gangById = GamePlaySingleton<GangManager>.Instance.GetGangById(allGangId);
				if (gangById == null || gangById == mainGang)
				{
					continue;
				}
				mainGang.Money += gangById.Money;
				gangById.Money = 0L;
				foreach (GangPropertyInfo propertyInfo in gangById.propertyInfos)
				{
					propertyInfo.UpdatePropertyTouch();
				}
			}
			gangGroup.ClearSuzerain();
			gangGroup.TransferAllDependcy(this);
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("GangGroupMergeTip", Name, name), 0L);
		}
		else
		{
			gangGroup.RemoveGang(gang);
			AddGang(gang);
			GetMainGang().Money += gang.Money;
			gang.Money = 0L;
			foreach (GangPropertyInfo propertyInfo2 in gang.propertyInfos)
			{
				propertyInfo2.UpdatePropertyTouch();
			}
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("GangGroupMergeTip", Name, gang.NameWithCityAndGroupType), 0L);
		}
		if (!IsPlayerOwnGroup || GetGangCountPerc() < 30)
		{
			return;
		}
		foreach (GangGroup gangGroup2 in playerData.gangGroups)
		{
			if (gangGroup2 != this && !gangGroup2.IsDisuse && !gangGroup2.IsEmpty)
			{
				SetGroupRelationDelta(gangGroup2, -5);
			}
		}
	}

	public void AddDependcy(GangGroup dependcyGroup)
	{
		if (!dependcyGroup.suzerainGangIdList.Contains(MainId))
		{
			dependcyGroup.suzerainGangIdList.Add(MainId);
		}
		foreach (int allGangId in dependcyGroup.allGangIdList)
		{
			if (!dependcyGangIdList.Contains(allGangId))
			{
				dependcyGangIdList.Add(allGangId);
			}
		}
		if (IsPlayerOwnGroup)
		{
			SetGroupRelationDelta(dependcyGroup, 50);
		}
		if (IsPlayerOwnGroup && GetGangCountPerc() >= 30)
		{
			foreach (GangGroup gangGroup in playerData.gangGroups)
			{
				if (gangGroup != this && gangGroup != dependcyGroup && !gangGroup.IsDisuse && !gangGroup.IsEmpty)
				{
					SetGroupRelationDelta(gangGroup, -5);
				}
			}
		}
		UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("GangGroupDependcyTip", Name, dependcyGroup.Name), 0L);
	}

	public long TakeGroupEveryDayIncome()
	{
		RuntimeGangData mainGang = GetMainGang();
		if (mainGang == null || mainGang.isEmpty || mainGang.isDisuse)
		{
			return 0L;
		}
		long totalNetIncome = GetTotalNetIncome(MainId);
		long money = mainGang.Money;
		mainGang.MoneyAdd(totalNetIncome);
		PayGangMemberSalary(mainGang);
		long num = mainGang.Money - money;
		if (mainGang.Money > 0 || num != 0L)
		{
			return Math.Max(totalNetIncome, num);
		}
		return 0L;
	}

	public void ChangMainStation(RuntimeGangData gang_dest)
	{
		RuntimeGangData gang_src = GetMainGang();
		if (gang_src == null)
		{
			LogTool.TLog("迁移总舵出现异常，联盟没有总舵");
			return;
		}
		if (!IsSameGangGroup(gang_src.gangDataId, gang_dest.gangDataId))
		{
			LogTool.TLog("迁移总舵出现异常，不是同一个联盟");
			return;
		}
		foreach (KeyValuePair<int, List<int>> item in gang_src.GangAllNpc)
		{
			gang_dest.GangAllNpc[item.Key].Clear();
			gang_dest.GangAllNpc[item.Key] = gang_src.GangAllNpc[item.Key];
			foreach (int item2 in gang_dest.GangAllNpc[item.Key])
			{
				IJiaoQingable jiaoQingableById = Singleton<NpcDataManager>.Instance.GetJiaoQingableById(item2);
				if (jiaoQingableById != null)
				{
					jiaoQingableById.gang = gang_dest.gangDataId;
				}
			}
		}
		for (int i = 1; i <= 6; i++)
		{
			gang_src.GangAllNpc[i] = new List<int>();
		}
		gang_dest.Money = gang_src.Money;
		gang_src.Money = 0L;
		foreach (NPCData item3 in playerData.allNpcDataList.FindAll((NPCData d) => IsSameGangGroup(d.gangCaptivity, gang_src.gangDataId)))
		{
			gang_dest.CaptivityMember(item3);
		}
		Dictionary<int, GangTask> taskDict = gang_dest.taskDict;
		gang_dest.taskDict = gang_src.taskDict;
		gang_src.taskDict = taskDict;
		foreach (int dependcyGangId in dependcyGangIdList)
		{
			GangGroup gangGroup = Get(dependcyGangId);
			if (gangGroup != null)
			{
				gangGroup.suzerainGangIdList.Remove(gang_src.gangDataId);
				gangGroup.suzerainGangIdList.Add(gang_dest.gangDataId);
			}
		}
		foreach (GangAttackAgentInfo attackPlayerGangAgent in playerData.attackPlayerGangAgents)
		{
			if (attackPlayerGangAgent.gangId_src == gang_src.gangDataId)
			{
				attackPlayerGangAgent.gangId_src = gang_dest.gangDataId;
			}
			if (attackPlayerGangAgent.gangId_dest == gang_src.gangDataId)
			{
				attackPlayerGangAgent.gangId_dest = gang_dest.gangDataId;
			}
		}
		gang_src.typeOnGroup = GroupGangType.SubGang;
		gang_dest.typeOnGroup = GroupGangType.MainGang;
		foreach (GangPropertyInfo gangGroupPropety in GetGangGroupPropetys(gang_src.gangDataId))
		{
			gangGroupPropety.UpdatePropertyTouch();
		}
	}
}
