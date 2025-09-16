using System;
using System.Collections.Generic;
using System.Linq;
using GProject;
using IEvent;
using Manager;
using UnityEngine;
using UnityEngine.Pool;

public class GangManager : GamePlaySingleton<GangManager>
{
	private enum GangShopItemSetType
	{
		None,
		WuXue,
		QingGong,
		NeiGong
	}

	private class GangShopItemSet
	{
		public int wuxueId;

		public GangShopItemSetType type;

		public HashSet<ShopItemData> itemList = new HashSet<ShopItemData>();
	}

	private long needShowWorkerPay;

	public const int RankCount = 6;

	public const int MassRank = 5;

	public const int ShopId = 21001;

	private Dictionary<int, Dictionary<int, List<GangTaskData>>> gangTaskRankDict = new Dictionary<int, Dictionary<int, List<GangTaskData>>>();

	public Dictionary<int, RuntimeGangData> RuntimeGangDataDict
	{
		get
		{
			if (Singleton<GDataManager>.Instance.playerData.m_allGangDataDic == null)
			{
				Singleton<GDataManager>.Instance.playerData.m_allGangDataDic = new Dictionary<int, RuntimeGangData>();
			}
			return Singleton<GDataManager>.Instance.playerData.m_allGangDataDic;
		}
	}

	public static int GetGangMemberBattlePower(List<NPCData> npcs)
	{
		int num = 0;
		foreach (NPCData npc in npcs)
		{
			num += AttributeData.GetBattlePower(npc.attribute);
		}
		return num;
	}

	private void CheckMemberRecruit(long time = 0L)
	{
		foreach (RuntimeGangData value in RuntimeGangDataDict.Values)
		{
			CheckGangMemberRecruit(value, out var _, time);
		}
	}

	public bool CheckGangMemberRecruit(RuntimeGangData gang, out string resson, long time = 0L)
	{
		resson = null;
		if (gang.typeOnGroup != GroupGangType.MainGang)
		{
			return false;
		}
		if (time == 0L)
		{
			time = WorldTime.CurrTime;
		}
		if (gang.nextRecruitmentTime <= 0)
		{
			if (!gang.CheckCanRecruitNew(out resson))
			{
				return false;
			}
			gang.nextRecruitmentTime = time + GangLvData.GetRecruitTimeNeed(gang.gangLv, gang.IsPlayOwn);
		}
		else if (gang.nextRecruitmentTime <= time)
		{
			bool flag = gang.IsRankMemberCountLimit();
			int rank = (flag ? 6 : 5);
			NPCData npc = gang.RecruitNew(gang.City, rank) ?? gang.RecruitNew(0, rank);
			if (npc == null)
			{
				resson = Singleton<LanguageManager>.Instance.GetTextByKey("GangRecruitFailResultStr_NoNpc");
				return false;
			}
			gang.nextRecruitmentTime = time + GangLvData.GetRecruitTimeNeed(gang.gangLv, gang.IsPlayOwn);
			if (gang.IsPlayOwn)
			{
				UIGangRecruitNew.OpenView(gang, npc, delegate(bool succ)
				{
					if (succ)
					{
						NpcJoinGang(gang, rank, npc);
						string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("GangRecruitNewSuccTip", npc.GetOriginName(), gang.GangName, GetGangRankName(gang.gangDataId, rank));
						UIManager.Instance.ShowGetItemAddToList(null, textByKey, 0L);
						if (rank != 6)
						{
							npc.PlayerLove(10);
						}
					}
					else
					{
						npc.PlayerLove(-10);
					}
				});
			}
			else
			{
				NpcJoinGang(gang, rank, npc);
				if (gang.IsPlayJoin)
				{
					UIGang.OnRankMemberUpdate(npc.gangLv);
				}
			}
			return true;
		}
		return false;
	}

	public void CheckChaseNpc()
	{
		foreach (RuntimeGangData value in RuntimeGangDataDict.Values)
		{
			if (value.chaseNpcIds.Count <= 0)
			{
				continue;
			}
			List<int> list = new List<int>();
			foreach (int chaseNpcId in value.chaseNpcIds)
			{
				NPCData npc = FunTool.GetNpcData(chaseNpcId);
				if (npc == null || !npc.IsAlive())
				{
					list.Add(chaseNpcId);
				}
				else if (value.GetMemberCountGreaterEqualAttribute(npc.attribute) > 0)
				{
					IJiaoQingable randomItemInCollection = FunTool.GetRandomItemInCollection(value.GetMemberListGreaterEqualAttribute(npc.attribute), (IJiaoQingable d) => d.jiaoQingId != 1 && d.jiaoQingId != npc.jiaoQingId);
					if (randomItemInCollection != null)
					{
						DoChaseNpc(value, npc, randomItemInCollection);
						list.Add(chaseNpcId);
					}
				}
			}
			foreach (int item in list)
			{
				value.chaseNpcIds.Remove(item);
			}
		}
	}

	public void DoChaseNpc(RuntimeGangData gang, NPCData npc, IJiaoQingable killer)
	{
		npc.Kill();
		npc.AddJiaoQing(JiaoQinType.ChouDi, killer.jiaoQingId);
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("GangChaseMemberNpcMsgTitle");
		string textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey("GangChaseMemberNpcMsgContent", gang.GangName, killer.GetOriginName(), npc.GetOriginName());
		PigeonMsgHelper.SendPigeonMsg(PigeonMsg.Type.Default, textByKey, textByKey2, npc);
	}

	public void OnShopWorkerDie(NPCData npc)
	{
		if (npc.IsWorkOnShop)
		{
			GangGroup.GetPropertyInfo(npc.workOnShopId)?.SetWorker(null);
		}
	}

	public void CheckShopWorkerPay()
	{
		long num = 0L;
		foreach (RuntimeGangData value in RuntimeGangDataDict.Values)
		{
			if (value.propertyInfos == null)
			{
				continue;
			}
			foreach (GangPropertyInfo propertyInfo in value.propertyInfos)
			{
				if (propertyInfo.HasWorker())
				{
					num += propertyInfo.GetWoklDayMoney(isPartner: true);
				}
			}
		}
		Singleton<GDataManager>.Instance.playerData.sliver += num;
		needShowWorkerPay += num;
	}

	public void CheckShowShopWorkerPayTip()
	{
		if (needShowWorkerPay > 0)
		{
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("GangShopPartnerWorkResultTip", NumTool.GetGoldShow2(needShowWorkerPay)), 0L);
			needShowWorkerPay = 0L;
		}
	}

	public void InitProperty()
	{
		foreach (RuntimeGangData value in RuntimeGangDataDict.Values)
		{
			value.InitProperty();
		}
	}

	public int GetOwnPropertyTouchGangId(NPCData npc)
	{
		foreach (RuntimeGangData value in RuntimeGangDataDict.Values)
		{
			if (value.IsOwnPropertyTouch(npc))
			{
				return value.gangDataId;
			}
		}
		return 0;
	}

	public GangPropertyInfo GetPropertyInfoByTouch(NPCData npc)
	{
		foreach (RuntimeGangData value in RuntimeGangDataDict.Values)
		{
			GangPropertyInfo propertyInfoByTouchId = value.GetPropertyInfoByTouchId(npc.touchId);
			if (propertyInfoByTouchId != null)
			{
				return propertyInfoByTouchId;
			}
		}
		return null;
	}

	public RuntimeGangData GetRuntimeGangData(int id)
	{
		RuntimeGangDataDict.TryGetValue(id, out var value);
		return value;
	}

	public string GetGangRankName(int gangId, int rank)
	{
		RuntimeGangData runtimeGangData = RuntimeGangDataDict[gangId];
		GangNameData gangNameData = Singleton<GDataManager>.Instance.m_gangNameDataDic[runtimeGangData.Style];
		return rank switch
		{
			1 => gangNameData.firstName, 
			2 => gangNameData.sencondName, 
			3 => gangNameData.thirdName, 
			4 => gangNameData.fourthName, 
			5 => gangNameData.fifthName, 
			6 => Singleton<LanguageManager>.Instance.GetTextByKey("UnderstudyGangMember"), 
			_ => Singleton<LanguageManager>.Instance.GetTextByKey("None"), 
		};
	}

	public void Init()
	{
		gangTaskRankDict = new Dictionary<int, Dictionary<int, List<GangTaskData>>>();
		foreach (KeyValuePair<int, GangTaskData> item in Singleton<GDataManager>.Instance.m_gangTaskDataDic)
		{
			GangTaskData value = item.Value;
			if (!gangTaskRankDict.TryGetValue(value.rank, out var value2))
			{
				value2 = new Dictionary<int, List<GangTaskData>>();
				gangTaskRankDict.Add(value.rank, value2);
			}
			int key = value.paramList[0];
			if (!value2.TryGetValue(key, out var value3))
			{
				value3 = new List<GangTaskData>();
				value2.Add(key, value3);
			}
			value3.Add(value);
		}
		GangGroup.InitGangGroup();
		CheckNewGang();
		RepairPlayerIdOnNpcRanklist();
		RepairStationTouch();
		InitProperty();
		RepairSixRankNpc();
		RepairMemberRecruitTime();
		RepairErrorIdNpc();
		RepairErrorAttackPlayerGangAgents();
		RepairErrorEmptyGang();
		RepairCaptivityOnGangNpc();
		CheckAllGangTaskRefresh();
		RefreshStationNpcDialogId();
	}

	private void RepairCaptivityOnGangNpc()
	{
		if (Singleton<GDataManager>.Instance.playerData.m_nPCDataDic == null)
		{
			return;
		}
		foreach (NPCData item in Singleton<GDataManager>.Instance.playerData.allNpcDataList.FindAll((NPCData d) => d.gangCaptivity != 0))
		{
			item.kidnapState = 2;
		}
	}

	private void RepairErrorEmptyGang()
	{
		foreach (RuntimeGangData value in RuntimeGangDataDict.Values)
		{
			value.StationData.SetFreezPos(value.isEmpty);
			if (value.isEmpty)
			{
				value.ClearAllMember();
			}
		}
	}

	private void RepairErrorAttackPlayerGangAgents()
	{
		List<GangAttackAgentInfo> attackPlayerGangAgents = Singleton<GDataManager>.Instance.playerData.attackPlayerGangAgents;
		List<GangAttackAgentInfo> list = new List<GangAttackAgentInfo>();
		foreach (GangAttackAgentInfo item in attackPlayerGangAgents)
		{
			if (item.attackTime < WorldTime.CurrTime)
			{
				list.Add(item);
			}
		}
		foreach (GangAttackAgentInfo item2 in list)
		{
			foreach (int item3 in item2.members_src)
			{
				NPCData npcData = FunTool.GetNpcData(item3);
				if (npcData != null)
				{
					npcData.IsGoOutGangBattle = false;
				}
			}
			foreach (int item4 in item2.members_dest)
			{
				NPCData npcData2 = FunTool.GetNpcData(item4);
				if (npcData2 != null)
				{
					npcData2.IsGoOutGangBattle = false;
				}
			}
			attackPlayerGangAgents.Remove(item2);
		}
	}

	private void RepairMemberRecruitTime()
	{
		foreach (RuntimeGangData value in RuntimeGangDataDict.Values)
		{
			if (value.nextRecruitmentTime <= 0)
			{
				value.nextRecruitmentTime = WorldTime.CurrTime + GangLvData.GetRecruitTimeNeed(value.gangLv, Singleton<GDataManager>.Instance.playerData.IsMyGroupGang(value.gangDataId));
			}
		}
	}

	private void RepairSixRankNpc()
	{
		foreach (RuntimeGangData value in RuntimeGangDataDict.Values)
		{
			if (value.GangAllNpc.Count != 6)
			{
				value.GangAllNpc.Add(6, new List<int>());
			}
		}
	}

	private void RepairErrorIdNpc()
	{
		foreach (RuntimeGangData value2 in RuntimeGangDataDict.Values)
		{
			foreach (KeyValuePair<int, List<int>> item in value2.GangAllNpc)
			{
				List<int> value = item.Value;
				int key = item.Key;
				for (int num = value.Count - 1; num >= 0; num--)
				{
					int num2 = value[num];
					IJiaoQingable jiaoQingable = ((num2 != 0) ? Singleton<NpcDataManager>.Instance.GetJiaoQingableById(num2) : null);
					if (jiaoQingable == null)
					{
						value.RemoveAt(num);
					}
					else
					{
						if (jiaoQingable.gangLv != key)
						{
							value.RemoveAt(num);
						}
						jiaoQingable.gang = value2.gangDataId;
						if (jiaoQingable is NPCData nPCData && !nPCData.IsOnAttackPlayerGangAgent())
						{
							jiaoQingable.IsGoOutGangBattle = false;
						}
					}
				}
			}
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.m_nPCDataDic != null)
		{
			foreach (NPCData value3 in playerData.m_nPCDataDic.Values)
			{
				CheckNpcGang(value3);
			}
		}
		if (playerData.m_touch == null)
		{
			return;
		}
		foreach (NPCData value4 in playerData.m_touch.Values)
		{
			CheckNpcGang(value4);
		}
		void CheckNpcGang(NPCData npc)
		{
			bool flag = false;
			foreach (RuntimeGangData value5 in RuntimeGangDataDict.Values)
			{
				if (value5.IsMember(npc))
				{
					npc.gang = value5.gangDataId;
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				npc.gang = 0;
			}
		}
	}

	private void RepairPlayerIdOnNpcRanklist()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.gang == 0 || playerData.gangLv == 0)
		{
			return;
		}
		bool flag = false;
		foreach (RuntimeGangData value in RuntimeGangDataDict.Values)
		{
			foreach (KeyValuePair<int, List<int>> item in value.GangAllNpc)
			{
				if (item.Key == playerData.gangLv && value.IsPlayJoin)
				{
					if (!item.Value.Contains(1))
					{
						flag = true;
					}
					break;
				}
			}
			if (flag)
			{
				List<int> collection = value.GangAllNpc[playerData.gangLv];
				value.GangAllNpc[playerData.gangLv] = new List<int> { 1 };
				value.GangAllNpc[playerData.gangLv].AddRange(collection);
				return;
			}
		}
		RuntimeGangData mainGang = playerData.GetMyGangGroup().GetMainGang();
		if (playerData.gang != mainGang.gangDataId)
		{
			playerData.gang = mainGang.gangDataId;
		}
		foreach (RuntimeGangData value2 in RuntimeGangDataDict.Values)
		{
			foreach (KeyValuePair<int, List<int>> item2 in value2.GangAllNpc)
			{
				if (item2.Value.Contains(1) && (!value2.IsPlayJoin || value2.typeOnGroup != GroupGangType.MainGang))
				{
					item2.Value.Remove(1);
				}
			}
		}
	}

	public void RepairStationTouch()
	{
		foreach (RuntimeGangData value in RuntimeGangDataDict.Values)
		{
			value.StationData.UpdateStationTouch(!value.isEmpty, fireEvent: false);
		}
	}

	private void OnEnable()
	{
		EventSystem.Bind<int>(EventName.WorldTimeS, OnWorldTimeS);
		EventSystem.Bind<int>(EventName.WorldTimeD, OnWorldTimeD);
		EventSystem.Bind<int>(EventName.WorldTimeM, OnWorldTimeM);
		EventSystem.Bind<int, int, int>(EventName.OnEndLoadMap, OnEndLoadMap);
		EventSystem.Bind<NPCData>(EventName.NpcDestroy, OnNpcDestroy);
		EventSystem.Bind<NPCData, bool>(EventName.OnRebelBattleEnd, OnRebelBattleEnd);
		EventSystem.Bind<int>(EventName.OnAddItem, OnAddItem);
		EventSystem.Bind<List<IStealble>, NPCData>(EventName.OnGiveRoleItemData, OnGiveRoleItem);
		EventSystem.Bind<NPCData>(EventName.OnStealWuXueOrJiYiSuccess, OnStealWuXueOrJiYiSuccess);
	}

	private void OnDisable()
	{
		EventSystem.UnBind<int>(EventName.WorldTimeS, OnWorldTimeS);
		EventSystem.UnBind<int>(EventName.WorldTimeD, OnWorldTimeD);
		EventSystem.UnBind<int>(EventName.WorldTimeM, OnWorldTimeM);
		EventSystem.UnBind<int, int, int>(EventName.OnEndLoadMap, OnEndLoadMap);
		EventSystem.UnBind<NPCData>(EventName.NpcDestroy, OnNpcDestroy);
		EventSystem.UnBind<NPCData, bool>(EventName.OnRebelBattleEnd, OnRebelBattleEnd);
		EventSystem.UnBind<int>(EventName.OnAddItem, OnAddItem);
		EventSystem.UnBind<List<IStealble>, NPCData>(EventName.OnGiveRoleItemData, OnGiveRoleItem);
		EventSystem.UnBind<NPCData>(EventName.OnStealWuXueOrJiYiSuccess, OnStealWuXueOrJiYiSuccess);
	}

	private void OnWorldTimeD(int day)
	{
		for (int i = 0; i < day; i++)
		{
			long time = Singleton<GDataManager>.Instance.playerData.gameTime - (day - i - 1) * WorldTime.Standard_day;
			CheckMemberRecruit(time);
			CheckChaseNpc();
			CheckShopWorkerPay();
		}
		CheckShowShopWorkerPayTip();
	}

	private bool Recruitment(RuntimeGangData gang, int mapId = 0, int rank = 5)
	{
		foreach (KeyValuePair<int, NPCData> item in Singleton<GDataManager>.Instance.playerData.m_nPCDataDic)
		{
			NPCData value = item.Value;
			if (value.gang == 0 && (mapId == 0 || value.birthplace == mapId))
			{
				gang.GroupAllNpc[rank].Add(value.jiaoQingId);
				value.gang = gang.gangDataId;
				value.gangLv = rank;
				return true;
			}
		}
		return false;
	}

	private void OnEndLoadMap(int mapId, int x, int y)
	{
		try
		{
			foreach (KeyValuePair<int, RuntimeGangData> item in RuntimeGangDataDict)
			{
				RuntimeGangData value = item.Value;
				if (value.stationMapId == 0 || value.isDisuse || value.isEmpty)
				{
					continue;
				}
				if (mapId == value.stationMapId)
				{
					value.deaconNpc.SetPoint(value.deaconNpc.point, mapId, warpEntity: true).SetNpcPtDaiji(b: true);
					value.managerNpc.SetPoint(value.managerNpc.point, mapId, warpEntity: true).SetNpcPtDaiji(b: true);
					value.adviserNpc.SetPoint(value.adviserNpc.point, mapId, warpEntity: true).SetNpcPtDaiji(b: true);
				}
				else if (mapId == value.StationData.depotMapId)
				{
					value.depotManagerNpc.SetPoint(value.depotManagerNpc.point, mapId, warpEntity: true).SetNpcPtDaiji(b: true);
				}
				else
				{
					_ = value.StationData.backRoomMapId;
				}
				if (!value.guardNpcDict.TryGetValue(mapId, out var value2))
				{
					continue;
				}
				foreach (NPCData item2 in value2)
				{
					item2.SetPoint(item2.point, mapId, warpEntity: true).SetNpcPtDaiji(b: true);
				}
			}
		}
		catch (Exception message)
		{
			Debug.LogError(message);
		}
	}

	public void RefreshStationNpcDialogId()
	{
		foreach (KeyValuePair<int, RuntimeGangData> item in RuntimeGangDataDict)
		{
			RuntimeGangData value = item.Value;
			RefreshStationNpcDialogId(value.gangDataId);
		}
	}

	public void RefreshStationNpcName(int gangId)
	{
		RuntimeGangData runtimeGangData = GetRuntimeGangData(gangId);
		if (runtimeGangData == null || runtimeGangData.stationMapId == 0 || runtimeGangData.isDisuse)
		{
			return;
		}
		runtimeGangData.deaconNpc.name = Singleton<LanguageManager>.Instance.GetTextByKey("GangStationDeacon", runtimeGangData.GangName);
		runtimeGangData.managerNpc.name = Singleton<LanguageManager>.Instance.GetTextByKey("GangStationManager", runtimeGangData.GangName);
		runtimeGangData.adviserNpc.name = Singleton<LanguageManager>.Instance.GetTextByKey("GangStationAdviser", runtimeGangData.GangName);
		runtimeGangData.depotManagerNpc.name = Singleton<LanguageManager>.Instance.GetTextByKey("GangStationDepotManager", runtimeGangData.GangName);
		foreach (List<NPCData> value in runtimeGangData.guardNpcDict.Values)
		{
			foreach (NPCData item in value)
			{
				item.name = Singleton<LanguageManager>.Instance.GetTextByKey("GangStationGuard", runtimeGangData.GangName);
			}
		}
	}

	public void RefreshStationNpcDialogId(int gangId)
	{
		RuntimeGangData gang = GetRuntimeGangData(gangId);
		if (gang != null && gang.stationMapId != 0 && !gang.isDisuse)
		{
			PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
			if (playerData.gang == 0)
			{
				SetDialog(0);
			}
			else if (playerData.IsMyGroupGang(gangId))
			{
				SetDialog(2);
			}
			else
			{
				SetDialog(1);
			}
			RefreshStationNpcName(gangId);
		}
		void SetDialog(int index)
		{
			try
			{
				GangStationDialogData gangStationDialog = Singleton<GDataManager>.Instance.gangStationDialog;
				gang.deaconNpc.dialogTsID = gangStationDialog.deaconDialogIdList[index];
				gang.managerNpc.dialogTsID = gangStationDialog.ManagerDialogIdList[index];
				gang.adviserNpc.dialogTsID = gangStationDialog.adviserDialogIdList[index];
				gang.depotManagerNpc.dialogTsID = gangStationDialog.depotManagerDialogIdList[index];
			}
			catch
			{
			}
		}
	}

	public bool PlayerJoinGang(int gangId)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.gang != 0)
		{
			return false;
		}
		RuntimeGangData runtimeGangData = RuntimeGangDataDict[gangId];
		RuntimeGangData mainGang = GangGroup.Get(runtimeGangData).GetMainGang();
		playerData.gang = mainGang.gangDataId;
		playerData.gangLv = 5;
		runtimeGangData.GroupAllNpc[playerData.gangLv].Add(1);
		runtimeGangData.lastPlayerJoinTime = playerData.gameTime;
		if (mainGang.taskDict.Count == 0)
		{
			RefreshTask();
		}
		RefreshStationNpcDialogId();
		GangGroup.ResetGroupRelation();
		return true;
	}

	public bool PlayerExitGang()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.gang == 0)
		{
			return false;
		}
		RuntimeGangData runtimeGangData = GetRuntimeGangData(playerData.gang);
		runtimeGangData.GangAllNpc[playerData.gangLv].Remove(1);
		runtimeGangData.lastPlayerExitTime = playerData.gameTime;
		foreach (KeyValuePair<int, GangTask> item in GangGroup.Get(runtimeGangData).GetMainGang().taskDict)
		{
			item.Value.state = GangTask.State.NotGet;
		}
		playerData.gang = 0;
		playerData.gangLv = 0;
		playerData.gangCoin = 0L;
		RefreshStationNpcDialogId();
		GangGroup.ResetGroupRelation();
		return true;
	}

	public void PlayerRankUp()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.gangLv <= 1)
		{
			return;
		}
		RuntimeGangData runtimeGangData = GetRuntimeGangData(Singleton<GDataManager>.Instance.playerData.gang);
		playerData.gangLv--;
		if (playerData.gangLv == 1)
		{
			List<int> list = runtimeGangData.GangAllNpc[1];
			if (list.Count >= 1)
			{
				int num = list[0];
				NPCData npcData = FunTool.GetNpcData(num);
				if (npcData != null)
				{
					npcData.gangLv = 2;
					list.RemoveAt(0);
					runtimeGangData.GangAllNpc[2].Add(num);
					npcData.PlayerLove(-200);
					npcData.AddJiaoQing(JiaoQinType.ChouDi, 1);
					UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("RankUpTips3", npcData.name), 0L);
				}
			}
		}
		runtimeGangData.GangAllNpc[playerData.gangLv + 1].Remove(1);
		runtimeGangData.GangAllNpc[playerData.gangLv].Add(1);
		string gangRankName = GetGangRankName(runtimeGangData.gangDataId, Singleton<GDataManager>.Instance.playerData.gangLv);
		string itemName = string.Format(Singleton<LanguageManager>.Instance.GetTextByKey("RankUpTips"), runtimeGangData.GangName, gangRankName);
		UIManager.Instance.ShowGetItemAddToList(null, itemName, 0L);
	}

	public void NpcRankUp(int npcId)
	{
		NPCData npcData = FunTool.GetNpcData(npcId);
		if (npcData == null || npcData.gangLv == 1)
		{
			return;
		}
		RuntimeGangData runtimeGangData = GetRuntimeGangData(npcData.gang);
		if (runtimeGangData == null)
		{
			return;
		}
		List<int> list = runtimeGangData.GangAllNpc[npcData.gangLv];
		for (int i = 0; i < list.Count; i++)
		{
			if (npcId == list[i])
			{
				list.RemoveAt(i);
				npcData.gangLv--;
				if (npcData.attribute < 7)
				{
					Singleton<UIRoleAttributeDataManager>.Instance.SetRoleAttributeLv(npcData);
				}
				list = runtimeGangData.GangAllNpc[npcData.gangLv];
				list.Add(npcId);
				break;
			}
		}
	}

	public bool IsHostileGang(int gangId1, int gangId2)
	{
		if (gangId1 == 0 || gangId2 == 0)
		{
			return false;
		}
		if (!RuntimeGangDataDict.TryGetValue(gangId1, out var value) || !RuntimeGangDataDict.TryGetValue(gangId1, out var value2))
		{
			return false;
		}
		return value.City == value2.City;
	}

	public List<int> GetShopItemList(int gangId)
	{
		List<int> itemList = Singleton<GDataManager>.Instance.m_dicShopData[21001].GetItemList();
		if (RuntimeGangDataDict.TryGetValue(gangId, out var value))
		{
			itemList.AddRange(value.exShopItemIdList);
		}
		itemList.Sort(delegate(int a, int b)
		{
			if (a == b)
			{
				return 0;
			}
			int gangShopItemWuxueId = GetGangShopItemWuxueId(a);
			int gangShopItemWuxueId2 = GetGangShopItemWuxueId(b);
			return (gangShopItemWuxueId <= gangShopItemWuxueId2) ? 1 : (-1);
		});
		return itemList;
	}

	public RuntimeGangData GetGangByMap(int mapId)
	{
		foreach (KeyValuePair<int, RuntimeGangData> item in GamePlaySingleton<GangManager>.Instance.RuntimeGangDataDict)
		{
			RuntimeGangData value = item.Value;
			if (value.stationMapId != 0 && (mapId == value.stationMapId || mapId == value.StationData.depotMapId || mapId == value.StationData.backRoomMapId))
			{
				return value;
			}
		}
		return null;
	}

	public RuntimeGangData GetGangById(int id)
	{
		foreach (KeyValuePair<int, RuntimeGangData> item in GamePlaySingleton<GangManager>.Instance.RuntimeGangDataDict)
		{
			RuntimeGangData value = item.Value;
			if (value.gangDataId == id)
			{
				return value;
			}
		}
		return null;
	}

	public RuntimeGangData GetGangByPreName(string preName)
	{
		foreach (KeyValuePair<int, RuntimeGangData> item in GamePlaySingleton<GangManager>.Instance.RuntimeGangDataDict)
		{
			RuntimeGangData value = item.Value;
			if (value.GangName.Contains(preName, StringComparison.Ordinal))
			{
				return value;
			}
		}
		return null;
	}

	public void GenGangData(Dictionary<int, WuxueData> wuXueDataDict)
	{
		GenAllGangData(wuXueDataDict);
		GenRandomGangShopItem();
		AllowStationAndGenNpc();
		InitProperty();
	}

	private void CheckNewGang()
	{
		if (RuntimeGangDataDict.Count == 0)
		{
			return;
		}
		Dictionary<int, CityData> cityDataDic = Singleton<GDataManager>.Instance.m_cityDataDic;
		List<CityData> list = new List<CityData>();
		List<CityData> list2 = new List<CityData>();
		foreach (CityData value5 in cityDataDic.Values)
		{
			if (value5.gangNum != 0)
			{
				if (GetCityGangNum(value5.id) < value5.gangNum)
				{
					list2.Add(value5);
				}
				if (GetCityGangNum(value5.id) <= 0)
				{
					list.Add(value5);
				}
			}
		}
		if (list.Count == 0 && list2.Count == 0)
		{
			CheckNewGangShopItem();
			return;
		}
		Dictionary<int, GangData> gangDataDic = Singleton<GDataManager>.Instance.m_gangDataDic;
		Dictionary<int, List<GangData>> dictionary = new Dictionary<int, List<GangData>>();
		foreach (KeyValuePair<int, GangData> item in gangDataDic)
		{
			GangData value = item.Value;
			if (GetGangById(value.id) == null)
			{
				if (!dictionary.TryGetValue(value.lv, out var value2))
				{
					value2 = new List<GangData>();
					dictionary.Add(value.lv, value2);
				}
				value2.Add(value);
			}
		}
		Dictionary<int, GangNameData> gangNameDataDic = Singleton<GDataManager>.Instance.m_gangNameDataDic;
		GangNameData gangNameData = gangNameDataDic[1];
		List<string> gangPrefixNameList = (from d in gangNameData.name.ToStringList()
			where GetGangByPreName(d) == null
			select d).ToList();
		List<string> list3 = new List<string>();
		foreach (KeyValuePair<int, GangNameData> item2 in gangNameDataDic)
		{
			gangNameData = item2.Value;
			list3.Add(gangNameData.style);
		}
		List<int> wuXueList = new List<int>();
		foreach (CityData item3 in list)
		{
			if (!dictionary.TryGetValue(item3.gangLv, out var value3))
			{
				Debug.LogError($"没找到对应的等级的帮派随机池列表: cityId:{item3.id}, lv:{item3.gangLv}");
				continue;
			}
			GamePlaySingleton<WorldEvolutionManager>.Instance.GenCityNpc(item3.id);
			for (int num = 0; num < item3.gangNum; num++)
			{
				if (value3.Count == 0)
				{
					break;
				}
				RuntimeGangData runtimeGangData = GenSingleGangData(item3.id, value3, gangPrefixNameList, list3, wuXueList);
				RuntimeGangDataDict.Add(runtimeGangData.GangData.id, runtimeGangData);
				runtimeGangData.originalNpcCount = 8;
				for (int num2 = 1; num2 <= 5; num2++)
				{
					Recruitment(runtimeGangData, runtimeGangData.City, num2);
					if (num2 > 1)
					{
						Recruitment(runtimeGangData, runtimeGangData.City, num2);
					}
					if (num2 > 3)
					{
						Recruitment(runtimeGangData, runtimeGangData.City, num2);
					}
				}
				Recruitment(runtimeGangData);
				Recruitment(runtimeGangData);
			}
		}
		foreach (CityData item4 in list2)
		{
			if (!dictionary.TryGetValue(item4.gangLv, out var value4))
			{
				Debug.LogError($"没找到对应的等级的帮派随机池列表: cityId:{item4.id}, lv:{item4.gangLv}");
				continue;
			}
			if (value4.Count == 0)
			{
				break;
			}
			RuntimeGangData runtimeGangData2 = GenSingleGangData(item4.id, value4, gangPrefixNameList, list3, wuXueList);
			RuntimeGangDataDict.Add(runtimeGangData2.GangData.id, runtimeGangData2);
			runtimeGangData2.originalNpcCount = 8;
			runtimeGangData2.canCreate = true;
			runtimeGangData2.Money = 0L;
			runtimeGangData2.gangLv = 1;
		}
		GenRandomGangShopItem();
		AllowStationAndGenNpc();
	}

	public void CheckNewGangShopItem()
	{
		Dictionary<int, ShopItemData> listShopItemData = Singleton<GDataManager>.Instance.m_listShopItemData;
		foreach (RuntimeGangData value2 in RuntimeGangDataDict.Values)
		{
			value2.depotManagerNpc?.SetTagIcon("Tag/1003");
			List<int> list = new List<int>();
			foreach (int exShopItemId in value2.exShopItemIdList)
			{
				if (!listShopItemData.TryGetValue(exShopItemId, out var value))
				{
					continue;
				}
				int itemId = value.itemId;
				GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(itemId);
				if (gItemDataById == null)
				{
					Debug.LogError($"帮派商店的商品不存在item表中:{exShopItemId}");
					continue;
				}
				int gangShopItemWuxueId = GetGangShopItemWuxueId(gItemDataById);
				if (gangShopItemWuxueId < 100)
				{
					continue;
				}
				foreach (ShopItemData value3 in listShopItemData.Values)
				{
					if (value3.type == 21001 && !value2.exShopItemIdList.Contains(value3.id))
					{
						int itemId2 = value3.itemId;
						GItemData gItemDataById2 = Singleton<GDataManager>.Instance.GetGItemDataById(itemId2);
						if (gItemDataById2 == null)
						{
							Debug.LogError($"帮派商店的商品不存在item表中:{value3.id}");
						}
						else if (!list.Contains(value3.id) && gangShopItemWuxueId == GetGangShopItemWuxueId(gItemDataById2))
						{
							list.Add(value3.id);
						}
					}
				}
			}
			if (list.Count > 0)
			{
				value2.exShopItemIdList.AddRange(list);
			}
		}
	}

	public int GetCityGangNum(int cityId)
	{
		int num = 0;
		foreach (RuntimeGangData value in RuntimeGangDataDict.Values)
		{
			if (value.City == cityId)
			{
				num++;
			}
		}
		return num;
	}

	private void GenAllGangData(Dictionary<int, WuxueData> wuXueDataDict)
	{
		Dictionary<int, GangData> gangDataDic = Singleton<GDataManager>.Instance.m_gangDataDic;
		Dictionary<int, List<GangData>> dictionary = new Dictionary<int, List<GangData>>();
		foreach (KeyValuePair<int, GangData> item in gangDataDic)
		{
			GangData value = item.Value;
			if (!dictionary.TryGetValue(value.lv, out var value2))
			{
				value2 = new List<GangData>();
				dictionary.Add(value.lv, value2);
			}
			value2.Add(value);
		}
		Dictionary<int, GangNameData> gangNameDataDic = Singleton<GDataManager>.Instance.m_gangNameDataDic;
		GangNameData gangNameData = gangNameDataDic[1];
		List<string> gangPrefixNameList = gangNameData.name.ToStringList();
		List<string> list = new List<string>();
		foreach (KeyValuePair<int, GangNameData> item2 in gangNameDataDic)
		{
			gangNameData = item2.Value;
			list.Add(gangNameData.style);
		}
		List<int> list2 = new List<int>();
		foreach (KeyValuePair<int, WuxueData> item3 in wuXueDataDict)
		{
			WuxueData value3 = item3.Value;
			if (!string.IsNullOrEmpty(value3.weapon))
			{
				list2.Add(value3.id);
			}
		}
		foreach (KeyValuePair<int, CityData> item4 in Singleton<GDataManager>.Instance.m_cityDataDic)
		{
			CityData value4 = item4.Value;
			if (value4.gangNum == 0)
			{
				continue;
			}
			if (!dictionary.TryGetValue(value4.gangLv, out var value5))
			{
				Debug.LogError($"没找到对应的等级的帮派随机池列表: cityId:{value4.id}");
				continue;
			}
			LogTool.TLog_E($"------------------{value4.name}生成了{value4.gangNum}个帮派");
			for (int i = 0; i < value4.gangNum; i++)
			{
				if (value5.Count == 0)
				{
					break;
				}
				RuntimeGangData runtimeGangData = GenSingleGangData(value4.id, value5, gangPrefixNameList, list, list2);
				RuntimeGangDataDict.Add(runtimeGangData.GangData.id, runtimeGangData);
				DeBugHelper.Log($"------------------生成帮派数据: id:{runtimeGangData.GangData.id},name:{runtimeGangData.GangName},cityId:{runtimeGangData.City}", "red");
			}
		}
	}

	private RuntimeGangData GenSingleGangData(int mapId, List<GangData> gangDataList, List<string> gangPrefixNameList, List<string> gangSuffixNameList, List<int> wuXueList)
	{
		RuntimeGangData runtimeGangData = new RuntimeGangData();
		runtimeGangData.City = mapId;
		int index = UnityEngine.Random.Range(0, gangDataList.Count);
		GangData gangData = gangDataList[index];
		gangDataList.RemoveAt(index);
		runtimeGangData.gangDataId = gangData.id;
		int index2 = UnityEngine.Random.Range(0, gangPrefixNameList.Count);
		string text = gangPrefixNameList[index2];
		gangPrefixNameList.RemoveAt(index2);
		int num = UnityEngine.Random.Range(0, gangSuffixNameList.Count);
		string text2 = gangSuffixNameList[num];
		string gangName = text + text2;
		runtimeGangData.GangName = gangName;
		runtimeGangData.Style = num + 1;
		if (wuXueList.Count > 0)
		{
			float c = Singleton<GDataManager>.Instance.m_worldParameterDataDic[18].c1;
			for (int i = 0; (float)i < c; i++)
			{
				int index3 = UnityEngine.Random.Range(0, wuXueList.Count);
				int item = wuXueList[index3];
				wuXueList.RemoveAt(index3);
				runtimeGangData.WuXueList.Add(item);
			}
		}
		for (int j = 1; j <= 6; j++)
		{
			runtimeGangData.GangAllNpc[j] = new List<int>();
		}
		List<int> list = GangLvData.GetData(runtimeGangData.gangLv).initMoney.ToIntList('_');
		runtimeGangData.Money = UnityEngine.Random.Range(list[0], list[1] + 1);
		if (GangGroup.Get(runtimeGangData) == null)
		{
			new GangGroup(runtimeGangData);
		}
		return runtimeGangData;
	}

	private int GetGangShopItemWuxueId(int shopItemId)
	{
		if (!Singleton<GDataManager>.Instance.m_listShopItemData.TryGetValue(shopItemId, out var value))
		{
			return -1;
		}
		int itemId = value.itemId;
		GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(itemId);
		if (gItemDataById == null)
		{
			return -1;
		}
		return GetGangShopItemWuxueId(gItemDataById);
	}

	private int GetGangShopItemWuxueId(GItemData itemData)
	{
		List<int> list = itemData.使用效果?.ToIntList(';');
		if (list.Count != 2)
		{
			return 0;
		}
		if (itemData.类型 == "武学研本")
		{
			return list[1];
		}
		if (itemData.类型 == "心诀")
		{
			if (Singleton<GDataManager>.Instance.dicBattleXinJueData.TryGetValue(list[1], out var value))
			{
				return value.belong;
			}
		}
		else if (itemData.类型 == "三才书")
		{
			return 1;
		}
		return 0;
	}

	private GangShopItemSetType GetWuxueSetType(int wuxueId)
	{
		if (!Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData.TryGetValue(wuxueId, out var value))
		{
			return GangShopItemSetType.None;
		}
		string tipType = value.tipType;
		if (!(tipType == "内功"))
		{
			if (tipType == "轻功")
			{
				return GangShopItemSetType.QingGong;
			}
			return GangShopItemSetType.WuXue;
		}
		return GangShopItemSetType.NeiGong;
	}

	public void GenRandomGangShopItem()
	{
		Dictionary<int, GangShopItemSet> itemSetDic = new Dictionary<int, GangShopItemSet>();
		List<ShopItemData> list = new List<ShopItemData>();
		List<ShopItemData> SanCaiShuItems = new List<ShopItemData>();
		foreach (ShopItemData value2 in Singleton<GDataManager>.Instance.m_listShopItemData.Values)
		{
			if (value2.type != 21001)
			{
				continue;
			}
			int itemId = value2.itemId;
			GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(itemId);
			if (gItemDataById == null)
			{
				Debug.LogError($"帮派商店的商品不存在item表中:{value2.id}");
				continue;
			}
			int gangShopItemWuxueId = GetGangShopItemWuxueId(gItemDataById);
			switch (gangShopItemWuxueId)
			{
			case 0:
				list.Add(value2);
				continue;
			case 1:
				SanCaiShuItems.Add(value2);
				continue;
			}
			if (itemSetDic.TryGetValue(gangShopItemWuxueId, out var value))
			{
				value.itemList.Add(value2);
				continue;
			}
			value = new GangShopItemSet();
			value.wuxueId = gangShopItemWuxueId;
			value.type = GetWuxueSetType(gangShopItemWuxueId);
			value.itemList.Add(value2);
			itemSetDic.Add(gangShopItemWuxueId, value);
		}
		foreach (RuntimeGangData value3 in RuntimeGangDataDict.Values)
		{
			value3.exShopItemIdList.Clear();
			GetRandomTypeItemSet(value3, GangShopItemSetType.WuXue);
			for (int i = 0; i < 100; i++)
			{
				if (GetRandomTypeItemSet(value3, (UnityEngine.Random.Range(0, 2) == 1) ? GangShopItemSetType.NeiGong : GangShopItemSetType.QingGong))
				{
					break;
				}
			}
		}
		foreach (RuntimeGangData value4 in RuntimeGangDataDict.Values)
		{
			GetRandomSanCaiShu(value4);
		}
		foreach (ShopItemData item in list)
		{
			foreach (RuntimeGangData value5 in RuntimeGangDataDict.Values)
			{
				value5.exShopItemIdList.Add(item.id);
			}
		}
		void GetRandomSanCaiShu(RuntimeGangData runtimeGangData)
		{
			ShopItemData randomItemInCollection = FunTool.GetRandomItemInCollection(SanCaiShuItems);
			if (randomItemInCollection != null && randomItemInCollection != null)
			{
				runtimeGangData.exShopItemIdList.Add(randomItemInCollection.id);
				SanCaiShuItems.Remove(randomItemInCollection);
			}
		}
		bool GetRandomTypeItemSet(RuntimeGangData runtimeGangData, GangShopItemSetType targetType)
		{
			GangShopItemSet randomItemInCollection = FunTool.GetRandomItemInCollection(itemSetDic.Values, (GangShopItemSet d) => targetType == GangShopItemSetType.None || d.type == targetType);
			if (randomItemInCollection == null || randomItemInCollection == null)
			{
				return false;
			}
			foreach (ShopItemData item2 in randomItemInCollection.itemList)
			{
				runtimeGangData.exShopItemIdList.Add(item2.id);
			}
			itemSetDic.Remove(randomItemInCollection.wuxueId);
			return true;
		}
	}

	[Obsolete]
	private void GenRandomGangShopItem_old()
	{
		List<ShopItemData> list = new List<ShopItemData>();
		List<ShopItemData> list2 = new List<ShopItemData>();
		List<ShopItemData> list3 = new List<ShopItemData>();
		List<ShopItemData> list4 = new List<ShopItemData>();
		List<string> list5 = new List<string>();
		foreach (KeyValuePair<int, ShopItemData> listShopItemDatum in Singleton<GDataManager>.Instance.m_listShopItemData)
		{
			ShopItemData value = listShopItemDatum.Value;
			if (value.type != 21001)
			{
				continue;
			}
			GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(value.itemId);
			if (gItemDataById == null)
			{
				Debug.LogError($"帮派商店的商品不存在item表中:{value.id}");
			}
			else
			{
				if (list5.Contains(gItemDataById.道具名))
				{
					continue;
				}
				bool flag = false;
				if (gItemDataById.类型 == "武学研本")
				{
					if (gItemDataById.附属名 == "内功")
					{
						list2.Add(value);
						flag = true;
					}
					else if (gItemDataById.附属名 == "轻功")
					{
						list3.Add(value);
						flag = true;
					}
					else
					{
						list.Add(value);
						flag = true;
					}
				}
				else if (gItemDataById.类型 == "三才书")
				{
					list4.Add(value);
				}
				if (flag)
				{
					list5.Add(gItemDataById.道具名);
				}
			}
		}
		list = ShuffleList<ShopItemData>(list);
		list2 = ShuffleList<ShopItemData>(list2);
		list3 = ShuffleList<ShopItemData>(list3);
		list4 = ShuffleList<ShopItemData>(list4);
		foreach (KeyValuePair<int, RuntimeGangData> item in RuntimeGangDataDict)
		{
			RuntimeGangData value2 = item.Value;
			GetExShopItem(value2, list);
			GetExShopItem(value2, list2);
			GetExShopItem(value2, list3);
		}
		List<ShopItemData> list6 = new List<ShopItemData>();
		list6.AddRange(list);
		list6.AddRange(list2);
		list6.AddRange(list3);
		list6 = ShuffleList<ShopItemData>(list6);
		List<RuntimeGangData> list7 = RuntimeGangDataDict.Values.ToList();
		while (list6.Count > 0)
		{
			ShopItemData shopItemData = list6[^1];
			list6.RemoveAt(list6.Count - 1);
			list7 = ShuffleList<RuntimeGangData>(list7);
			for (int i = 0; i < list7.Count; i++)
			{
				RuntimeGangData runtimeGangData = list7[i];
				bool flag2 = false;
				foreach (int exShopItemId in runtimeGangData.exShopItemIdList)
				{
					ShopItemData shopItemData2 = Singleton<GDataManager>.Instance.m_listShopItemData[exShopItemId];
					GItemData gItemDataById2 = Singleton<GDataManager>.Instance.GetGItemDataById(shopItemData.itemId);
					GItemData gItemDataById3 = Singleton<GDataManager>.Instance.GetGItemDataById(shopItemData2.itemId);
					if (gItemDataById2.道具名 == gItemDataById3.道具名)
					{
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					runtimeGangData.exShopItemIdList.Add(shopItemData.id);
					break;
				}
			}
		}
		foreach (KeyValuePair<int, RuntimeGangData> item2 in RuntimeGangDataDict)
		{
			RuntimeGangData value3 = item2.Value;
			int num = UnityEngine.Random.Range(0, list4.Count);
			int num2 = 0;
			do
			{
				num2 = UnityEngine.Random.Range(0, list4.Count);
			}
			while (num == num2);
			value3.exShopItemIdList.Add(list4[num].id);
			value3.exShopItemIdList.Add(list4[num2].id);
		}
		static void GetExShopItem(RuntimeGangData runtimeGangData2, List<ShopItemData> exShopItemPool)
		{
			if (exShopItemPool.Count > 0)
			{
				ShopItemData shopItemData3 = exShopItemPool[^1];
				exShopItemPool.RemoveAt(exShopItemPool.Count - 1);
				runtimeGangData2.exShopItemIdList.Add(shopItemData3.id);
			}
		}
		static List<T> ShuffleList<T>(List<T> source)
		{
			System.Random rng = new System.Random();
			return source.OrderBy((T x) => rng.Next()).ToList();
		}
	}

	private void AllowStationAndGenNpc()
	{
		Dictionary<int, List<GangStationData>> dictionary = new Dictionary<int, List<GangStationData>>();
		foreach (KeyValuePair<int, GangStationData> item in Singleton<GDataManager>.Instance.gangStationDict)
		{
			GangStationData value = item.Value;
			if (GamePlaySingleton<GangManager>.Instance.GetGangByMap(value.stationMapId) == null)
			{
				if (!dictionary.TryGetValue(value.parentMapId, out var value2))
				{
					value2 = new List<GangStationData>();
					dictionary.Add(value.parentMapId, value2);
				}
				value2.Add(value);
			}
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, RuntimeGangData> item2 in RuntimeGangDataDict)
		{
			RuntimeGangData value3 = item2.Value;
			if (value3.stationMapId != 0)
			{
				continue;
			}
			if (!dictionary.TryGetValue(value3.City, out var value4))
			{
				Debug.LogError($"城市（{value3.City}）没有合适的帮派驻地");
				list.Add(value3.gangDataId);
				continue;
			}
			if (value4.Count <= 0)
			{
				Debug.LogError($"城市（{value3.City}）没有足够数量的帮派驻地");
				list.Add(value3.gangDataId);
				continue;
			}
			value3.stationMapId = value4[0].stationMapId;
			value4.RemoveAt(0);
			value3.GenFuncNpcs();
			GangStationData stationData = value3.StationData;
			if (stationData.isEmpty == 1)
			{
				value3.canCreate = true;
				value3.Dissolve();
			}
			stationData.InitStationTouch();
		}
		foreach (int item3 in list)
		{
			RuntimeGangDataDict.Remove(item3);
		}
		RefreshStationNpcDialogId();
	}

	public void AllowGangNpc(GenGangNpcParams param)
	{
		Debug.Log($"传入的npc数据中,有门派的{param.sectNpcIdList.Count}个,无门派的{param.otherNpcIdList.Count}个");
		float c = Singleton<GDataManager>.Instance.m_worldParameterDataDic[7].c1;
		float c2 = Singleton<GDataManager>.Instance.m_worldParameterDataDic[7].c2;
		int joinGangNpcNum = GetJoinGangNpcNum(param.sectNpcIdList.Count, c, c2);
		int num = 0;
		c = Singleton<GDataManager>.Instance.m_worldParameterDataDic[8].c1;
		c2 = Singleton<GDataManager>.Instance.m_worldParameterDataDic[8].c2;
		int joinGangNpcNum2 = GetJoinGangNpcNum(param.otherNpcIdList.Count, c, c2);
		int num2 = 0;
		List<int> list = new List<int>();
		list.AddRange(param.sectNpcIdList);
		list.AddRange(param.otherNpcIdList);
		Dictionary<int, List<int>> joinGangNpcDict = new Dictionary<int, List<int>>();
		foreach (int item2 in list)
		{
			int birthplace = GamePlaySingleton<WorldEvolutionManager>.Instance.GetNpcData(item2).birthplace;
			if (!joinGangNpcDict.TryGetValue(birthplace, out var value))
			{
				value = new List<int>();
				joinGangNpcDict.Add(birthplace, value);
			}
			value.Add(item2);
		}
		Debug.Log($"有{list.Count}个npc要加入帮派,其中有门派的名额{joinGangNpcNum}个,无门派的名额{joinGangNpcNum2}个");
		Dictionary<int, (List<int>, List<int>)> gangRankLimitDict = new Dictionary<int, (List<int>, List<int>)>();
		List<RuntimeGangData> list2 = RuntimeGangDataDict.Values.Where((RuntimeGangData d) => !d.isEmpty).ToList();
		List<RuntimeGangData> list3 = new List<RuntimeGangData>();
		List<(NPCData, RuntimeGangData)> list4 = new List<(NPCData, RuntimeGangData)>();
		list.Clear();
		int num3 = 0;
		do
		{
			foreach (KeyValuePair<int, List<int>> item3 in joinGangNpcDict)
			{
				List<int> value2 = item3.Value;
				if (value2.Count != 0)
				{
					int item = value2[value2.Count - 1];
					value2.RemoveAt(value2.Count - 1);
					list.Add(item);
				}
			}
			num3++;
		}
		while (CheckJoinGangNpcDict() && num3 < 1000);
		foreach (int item4 in list)
		{
			NPCData npcData = GamePlaySingleton<WorldEvolutionManager>.Instance.GetNpcData(item4);
			if (num2 >= joinGangNpcNum2 && num >= joinGangNpcNum)
			{
				break;
			}
			if (npcData.sect == 0)
			{
				if (num2 >= joinGangNpcNum2)
				{
					Debug.Log($"{npcData.id} {npcData.name}无法加入帮派，因为无门派的名额满了");
					continue;
				}
			}
			else if (num >= joinGangNpcNum)
			{
				Debug.Log($"{npcData.id} {npcData.name}无法加入帮派，因为有门派的名额满了");
				continue;
			}
			LogTool.TLog_E($"{npcData.id} {npcData.name}开始寻找可加入的帮派");
			for (int num4 = 1; num4 <= 5; num4++)
			{
				RuntimeGangData runtimeGangData = null;
				int num5 = 0;
				int liChang = npcData.lichang;
				List<RuntimeGangData> list5 = list2;
				if (num4 == 5)
				{
					list3.Clear();
					list3.AddRange(list2);
					list3.Sort(delegate(RuntimeGangData x, RuntimeGangData y)
					{
						int key = 5;
						return x.GangAllNpc[key].Count.CompareTo(y.GangAllNpc[key].Count);
					});
					list5 = list3;
				}
				foreach (RuntimeGangData item5 in list5)
				{
					int gangLv = item5.gangLv;
					(List<int> rankAttrLimit, List<int> rankNumLimit) rankLimitPair = GetRankLimitPair(gangRankLimitDict, gangLv);
					int numLimit = rankLimitPair.rankNumLimit[num4];
					num5 = rankLimitPair.rankAttrLimit[num4];
					if (CheckCanJoinGang(item5, num4, num5, numLimit, npcData))
					{
						if (npcData.sect == 0)
						{
							liChang = FunTool.WeightValueInt(item5.GangData.lichang);
							num2++;
						}
						else
						{
							num++;
						}
						runtimeGangData = item5;
						break;
					}
				}
				if (runtimeGangData != null)
				{
					NpcJoinGang(runtimeGangData, num4, npcData, num5, liChang);
					if (num4 < 5)
					{
						AllowGangWuXue(param, runtimeGangData, npcData);
					}
					else
					{
						list4.Add((npcData, runtimeGangData));
					}
					break;
				}
			}
		}
		float c3 = Singleton<GDataManager>.Instance.m_worldParameterDataDic[9].c1;
		int num6 = (int)((float)list4.Count * c3);
		for (int num7 = 0; num7 < num6; num7++)
		{
			var (npcData2, runtimeGangData2) = list4[num7];
			AllowGangWuXue(param, runtimeGangData2, npcData2);
		}
		foreach (KeyValuePair<int, RuntimeGangData> item6 in RuntimeGangDataDict)
		{
			RuntimeGangData value3 = item6.Value;
			foreach (KeyValuePair<int, List<int>> item7 in value3.GangAllNpc)
			{
				value3.originalNpcCount += item7.Value.Count;
			}
		}
		bool CheckJoinGangNpcDict()
		{
			foreach (KeyValuePair<int, List<int>> item8 in joinGangNpcDict)
			{
				if (item8.Value.Count > 0)
				{
					return true;
				}
			}
			return false;
		}
	}

	private List<int> GetJoinGangNpcIdList(float minPercent, float maxPercent, List<int> npcIdList)
	{
		int minInclusive = (int)((float)npcIdList.Count * minPercent);
		int num = (int)((float)npcIdList.Count * maxPercent);
		int getCount = UnityEngine.Random.Range(minInclusive, num + 1);
		List<int> randomNumberList = GamePlaySingleton<WorldEvolutionManager>.Instance.GetRandomNumberList(0, npcIdList.Count - 1, getCount);
		List<int> list = new List<int>();
		for (int i = 0; i < randomNumberList.Count; i++)
		{
			int index = randomNumberList[i];
			int item = npcIdList[index];
			list.Add(item);
		}
		return list;
	}

	private int GetJoinGangNpcNum(int npcIdListCount, float minPercent, float maxPercent)
	{
		int minInclusive = (int)((float)npcIdListCount * minPercent);
		int num = (int)((float)npcIdListCount * maxPercent);
		return UnityEngine.Random.Range(minInclusive, num + 1);
	}

	private (List<int> rankAttrLimit, List<int> rankNumLimit) GetRankLimitPair(Dictionary<int, (List<int> rankAttrLimit, List<int> rankNumLimit)> gangRankLimitDict, int gangLv)
	{
		if (!gangRankLimitDict.TryGetValue(gangLv, out (List<int>, List<int>) value))
		{
			GangLvData gangLvData = Singleton<GDataManager>.Instance.m_gangLvDataDic[gangLv];
			List<int> item = new List<int> { 0, gangLvData.firstLv, gangLvData.sencondLv, gangLvData.thirdLv, gangLvData.fourthLv, gangLvData.fifthLv, 0 };
			List<int> item2 = new List<int> { 0, gangLvData.firstNum, gangLvData.sencondNum, gangLvData.thirdNum, gangLvData.fourthNum, gangLvData.fifthNum, 0 };
			value = (item, item2);
			gangRankLimitDict.Add(gangLv, value);
		}
		return value;
	}

	public int GetGangRankLimitNum(RuntimeGangData runtimeGangData, int rank)
	{
		int gangLv = GangGroup.Get(runtimeGangData).GangLv;
		GangLvData gangLvData = Singleton<GDataManager>.Instance.m_gangLvDataDic[gangLv];
		return new List<int> { 0, gangLvData.firstNum, gangLvData.sencondNum, gangLvData.thirdNum, gangLvData.fourthNum, gangLvData.fifthNum, 0 }[rank];
	}

	private bool CheckCanJoinGang(RuntimeGangData runtimeGangData, int rank, int attrLimit, int numLimit, NPCData npcData)
	{
		List<int> list = runtimeGangData.GangAllNpc[rank];
		if (numLimit != 0 && list.Count >= numLimit)
		{
			return false;
		}
		if (npcData.birthplace != runtimeGangData.City)
		{
			return false;
		}
		if (npcData.sect != 0)
		{
			if (attrLimit != 0 && npcData.attribute < attrLimit)
			{
				return false;
			}
			if (!runtimeGangData.GangData.lichangList.Contains(0))
			{
				return false;
			}
		}
		return true;
	}

	public void NpcJoinGang(RuntimeGangData runtimeGangData, int rank, NPCData npcData, int attribute = 0, int liChang = 0)
	{
		npcData.gang = runtimeGangData.GangData.id;
		npcData.gangLv = rank;
		if (npcData.sect == 0)
		{
			if (attribute == 0)
			{
				attribute = npcData.attribute;
			}
			GamePlaySingleton<WorldEvolutionManager>.Instance.UpdateNpcAttribute(npcData, attribute);
		}
		runtimeGangData.GangAllNpc[rank].Add(npcData.jiaoQingId);
	}

	public void NpcJoinMyGang(NPCData npcData, int rank = 5)
	{
		RuntimeGangData gangById = GamePlaySingleton<GangManager>.Instance.GetGangById(Singleton<GDataManager>.Instance.playerData.gang);
		if (gangById != null)
		{
			gangById.AddMember(npcData, rank, addLife: true);
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("GangRecruitNewSuccTip", npcData.GetOriginName(), gangById.GangName, GetGangRankName(gangById.gangDataId, npcData.gangLv)), 0L);
		}
	}

	private void AllowGangWuXue(GenGangNpcParams param, RuntimeGangData runtimeGangData, NPCData npcData)
	{
		if (runtimeGangData.WuXueList.Count == 0)
		{
			return;
		}
		int index = UnityEngine.Random.Range(0, runtimeGangData.WuXueList.Count);
		int key = runtimeGangData.WuXueList[index];
		WuxueData wuxueData = param.wuXueDataDict[key];
		List<string> list = wuxueData.childIds.ToStringList(';');
		for (int num = list.Count - 1; num >= 0; num--)
		{
			string text = list[num];
			if (string.IsNullOrEmpty(text) || !param.wuXueItemDataDict.ContainsKey(text))
			{
				Debug.LogError("招式名称有误:" + text);
				list.RemoveAt(num);
			}
			else if (param.wuXueItemDataDict[text].attribute > npcData.attribute)
			{
				list.RemoveAt(num);
			}
		}
		npcData.gangSkill[key] = list;
		npcData.m_allSkillList[key] = list;
		npcData.m_allOnSkillList.AddRange(list);
		npcData.m_allOpenSkillList.AddRange(list);
		if (!string.IsNullOrEmpty(wuxueData.NomalSkill))
		{
			int num2 = UnityEngine.Random.Range(0, 3);
			string[] array = wuxueData.NomalSkill.Split(';');
			if (num2 >= 1)
			{
				npcData.m_tongyongR = ((array.Length != 0) ? array[0] : "");
			}
			if (num2 >= 2)
			{
				npcData.m_tongyongF = ((array.Length > 1) ? array[1] : "");
			}
		}
		(bool, int, string) tuple = RandomSkill(param.wuXueItemDataDict, param.flyingSkillList, param.flyingSkillChildList, npcData);
		if (tuple.Item1)
		{
			npcData.m_myQgSkillList[tuple.Item2] = tuple.Item3;
		}
		tuple = RandomSkill(param.wuXueItemDataDict, param.internalSkillList, param.internalSkillChildList, npcData);
		if (tuple.Item1)
		{
			npcData.m_myNxSkillList[tuple.Item2] = tuple.Item3;
		}
	}

	private (bool hasSkill, int id, string str) RandomSkill(Dictionary<string, WuxueItemData> wuXueItemDataDict, List<int> skillList, List<string> skillChildList, NPCData npcData)
	{
		if (UnityEngine.Random.Range(0, 2) == 1)
		{
			int index = UnityEngine.Random.Range(0, skillList.Count);
			int item = skillList[index];
			string[] array = skillChildList[index].Split(';');
			foreach (string text in array)
			{
				if (string.IsNullOrEmpty(text) || !wuXueItemDataDict.ContainsKey(text))
				{
					Debug.LogError("轻功招式名称有误:" + text);
				}
				else if (wuXueItemDataDict[text].attribute <= npcData.attribute)
				{
					return (hasSkill: true, id: item, str: text);
				}
			}
		}
		return (hasSkill: false, id: 0, str: null);
	}

	public int GetPlayerDoingTaskCount()
	{
		int num = 0;
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.gang == 0)
		{
			return num;
		}
		RuntimeGangData runtimeGangData = GetRuntimeGangData(playerData.gang);
		if (runtimeGangData == null)
		{
			return 0;
		}
		foreach (KeyValuePair<int, GangTask> item in runtimeGangData.taskDict)
		{
			if (item.Value.state == GangTask.State.Doing)
			{
				num++;
			}
		}
		return num;
	}

	public void CheckAllGangTaskRefresh()
	{
		foreach (KeyValuePair<int, RuntimeGangData> item in RuntimeGangDataDict)
		{
			RuntimeGangData value = item.Value;
			CheckTaskRefresh(value);
		}
	}

	public void SafeRefreshTask()
	{
		try
		{
			RefreshTask();
		}
		catch (Exception message)
		{
			Debug.LogError(message);
		}
	}

	private void RefreshTask()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		List<GangTask> list = new List<GangTask>();
		if (playerData.gang != 0)
		{
			foreach (KeyValuePair<int, GangTask> item in GetRuntimeGangData(Singleton<GDataManager>.Instance.playerData.gang).taskDict)
			{
				GangTask value = item.Value;
				if (value.state == GangTask.State.Doing)
				{
					list.Add(value);
				}
			}
		}
		foreach (KeyValuePair<int, RuntimeGangData> item2 in RuntimeGangDataDict)
		{
			RuntimeGangData value2 = item2.Value;
			value2.taskDict.Clear();
			if (value2.isEmpty || value2.isDisuse)
			{
				continue;
			}
			if (value2.IsPlayJoin)
			{
				foreach (GangTask item3 in list)
				{
					value2.taskDict.Add(item3.id, item3);
				}
			}
			int key = 5;
			if (playerData.gang != 0)
			{
				key = playerData.gangLv;
			}
			if (!gangTaskRankDict.TryGetValue(key, out var value3))
			{
				continue;
			}
			foreach (KeyValuePair<int, List<GangTaskData>> item4 in value3)
			{
				List<GangTaskData> value4 = item4.Value;
				GangTask gangTask = RandomTask(value2, value4);
				if (gangTask != null)
				{
					value2.taskDict.Add(gangTask.id, gangTask);
				}
			}
		}
	}

	public void GetRankUpTask()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		List<GangTaskData> list = new List<GangTaskData>();
		foreach (KeyValuePair<int, GangTaskData> item in Singleton<GDataManager>.Instance.m_gangTaskDataDic)
		{
			GangTaskData value = item.Value;
			int num = value.paramList[0];
			if (value.rank == playerData.gangLv - 1 && (num == 1 || num == 4))
			{
				list.Add(value);
			}
		}
		RuntimeGangData runtimeGangData = RuntimeGangDataDict[Singleton<GDataManager>.Instance.playerData.gang];
		GangTask gangTask = RandomTask(runtimeGangData, list);
		runtimeGangData.taskDict.Add(gangTask.dataId, gangTask);
		gangTask.isRankUp = true;
		gangTask.name = Singleton<LanguageManager>.Instance.GetTextByKey("RankUpTask");
		gangTask.OnGet();
	}

	private GangTask RandomTask(RuntimeGangData runtimeGangData, List<GangTaskData> randomPool)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (KeyValuePair<int, GangTask> item2 in runtimeGangData.taskDict)
		{
			if (item2.Value.param.npcId != 0)
			{
				hashSet.Add(item2.Value.param.npcId);
			}
		}
		List<GangTask.Type> allTypeList = Enum.GetValues(typeof(GangTask.Type)).Cast<GangTask.Type>().ToList();
		bool flag = true;
		int num = 0;
		int num2 = 0;
		GangTaskData randomItemInCollection;
		do
		{
			flag = true;
			num2++;
			randomItemInCollection = FunTool.GetRandomItemInCollection(randomPool, delegate(GangTaskData d)
			{
				GangTask.Type item = (GangTask.Type)d.paramList[0];
				return allTypeList.Contains(item);
			});
			if (randomItemInCollection == null)
			{
				LogTool.TLog_E("随机生成帮派任务失败~");
				return null;
			}
			GangTask.Type type = (GangTask.Type)randomItemInCollection.paramList[0];
			if ((uint)(type - 1) <= 2u || type == GangTask.Type.GivePresentNpc)
			{
				num = GetTaskTargetNpcId(runtimeGangData.gangDataId, type, randomItemInCollection.rank, hashSet);
				if (num == 0 || FunTool.GetNpcData(num) == null)
				{
					flag = false;
					allTypeList.Remove(type);
				}
			}
		}
		while (!flag && allTypeList.Count > 0 && num2 <= 100);
		if (!flag)
		{
			LogTool.TLog_E("随机生成帮派任务失败");
			return null;
		}
		GangTask gangTask = new GangTask();
		gangTask.id = FunTool.GetUniqueID();
		gangTask.dataId = randomItemInCollection.id;
		gangTask.gangId = runtimeGangData.gangDataId;
		gangTask.state = GangTask.State.NotGet;
		gangTask.type = (GangTask.Type)randomItemInCollection.paramList[0];
		gangTask.param = default(GangTask.Param);
		gangTask.param.npcId = num;
		if (gangTask.type == GangTask.Type.CollectItem)
		{
			gangTask.param.itemId = randomItemInCollection.paramList[1];
			gangTask.param.itemNum = randomItemInCollection.paramList[2];
		}
		gangTask.name = randomItemInCollection.name;
		gangTask.desc = randomItemInCollection.desc;
		if (gangTask.param.npcId != 0)
		{
			NPCData npcData = FunTool.GetNpcData(gangTask.param.npcId);
			if (npcData != null)
			{
				gangTask.name = gangTask.name.Replace("npcName", npcData.name, StringComparison.Ordinal);
			}
			else
			{
				Debug.LogError($"帮派任务npcData为空:{gangTask.param.npcId}");
			}
		}
		if (gangTask.param.itemId != 0)
		{
			GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(gangTask.param.itemId);
			if (gItemDataById != null)
			{
				gangTask.name = gangTask.name.Replace("itemName", gItemDataById.道具名);
				gangTask.desc = gangTask.desc.Replace("itemName", gItemDataById.道具名);
			}
			else
			{
				GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(gangTask.param.itemId);
				if (gEquipData != null)
				{
					gangTask.name = gangTask.name.Replace("itemName", gEquipData.道具名);
					gangTask.desc = gangTask.desc.Replace("itemName", gEquipData.道具名);
				}
			}
		}
		return gangTask;
	}

	public int GetTaskTargetNpcId(int gangId, GangTask.Type taskType, int taskRank, HashSet<int> except = null)
	{
		if (!RuntimeGangDataDict.TryGetValue(gangId, out var value))
		{
			return 0;
		}
		if (except == null)
		{
			except = new HashSet<int>();
			foreach (KeyValuePair<int, GangTask> item in value.taskDict)
			{
				if (item.Value.param.npcId != 0)
				{
					except.Add(item.Value.param.npcId);
				}
			}
		}
		switch (taskType)
		{
		case GangTask.Type.DefeatNpc:
		case GangTask.Type.GivePresentNpc:
		{
			List<int> list = CollectionPool<List<int>, int>.Get();
			foreach (KeyValuePair<int, List<int>> item2 in value.GroupAllNpc)
			{
				if (item2.Key <= 5)
				{
					list.AddRange(item2.Value);
				}
			}
			list = list.Where(delegate(int id)
			{
				if (except.Contains(id))
				{
					return false;
				}
				if (taskType == GangTask.Type.GivePresentNpc)
				{
					NPCData npcData = FunTool.GetNpcData(id);
					if (npcData != null)
					{
						return !npcData.IsOnPlayerTeam();
					}
					return false;
				}
				return true;
			}).ToList();
			if (list.Count == 0)
			{
				DeBugHelper.Log($"帮派没人:{gangId} {value.GangName}", "red");
				return 0;
			}
			int index2 = UnityEngine.Random.Range(0, list.Count);
			int result = list[index2];
			CollectionPool<List<int>, int>.Release(list);
			return result;
		}
		case GangTask.Type.KillNpc:
		case GangTask.Type.KidnapNpc:
		{
			RuntimeGangData runtimeGangData = null;
			foreach (KeyValuePair<int, RuntimeGangData> item3 in RuntimeGangDataDict)
			{
				if (!GangGroup.IsSameGangGroup(item3.Key, gangId))
				{
					runtimeGangData = item3.Value;
					break;
				}
			}
			if (runtimeGangData == null)
			{
				break;
			}
			if (taskRank == 1)
			{
				taskRank = 2;
			}
			List<int> value2;
			do
			{
				runtimeGangData.GroupAllNpc.TryGetValue(taskRank, out value2);
				if (value2 != null)
				{
					value2 = value2.Where((int id) => !except.Contains(id)).ToList();
				}
				taskRank--;
			}
			while ((value2 == null || value2.Count == 0) && taskRank > 0);
			if (value2 != null && value2.Count != 0)
			{
				int index = UnityEngine.Random.Range(0, value2.Count);
				return value2[index];
			}
			break;
		}
		}
		return 0;
	}

	private void OnWorldTimeS(int sNum)
	{
		foreach (KeyValuePair<int, RuntimeGangData> item in RuntimeGangDataDict)
		{
			RuntimeGangData value = item.Value;
			foreach (KeyValuePair<int, GangTask> item2 in value.taskDict)
			{
				GangTask value2 = item2.Value;
				if (value2.state == GangTask.State.Doing && value2.Data.time != 0 && value2.faildTimeStamp <= Singleton<GDataManager>.Instance.playerData.gameTime)
				{
					value2.Failed();
				}
			}
			CheckTaskRefresh(value);
		}
	}

	private void OnWorldTimeM(int mNum)
	{
	}

	private void CheckTaskRefresh(RuntimeGangData gang)
	{
		int num = 10 * WorldTime.Standard_day;
		if (gang.nextTaskRefreshTime == 0L)
		{
			gang.nextTaskRefreshTime = WorldTime.CurrTime + num;
		}
		else if (gang.nextTaskRefreshTime <= WorldTime.CurrTime || gang.taskDict.Count == 0)
		{
			SafeRefreshTask();
			gang.nextTaskRefreshTime = WorldTime.CurrTime + num;
		}
	}

	private void OnNpcDestroy(NPCData npcData)
	{
		foreach (KeyValuePair<int, RuntimeGangData> item in RuntimeGangDataDict)
		{
			RuntimeGangData value = item.Value;
			List<int> list = new List<int>();
			foreach (KeyValuePair<int, GangTask> item2 in value.taskDict)
			{
				item2.Value.OnNpcDestroy(npcData, out var needRemove);
				if (needRemove)
				{
					list.Add(item2.Key);
				}
			}
			foreach (int item3 in list)
			{
				value.taskDict.Remove(item3);
			}
		}
		HandleGangNpcDead(npcData);
	}

	private void HandleGangNpcDead(NPCData npcData)
	{
		if (npcData.gang == 0)
		{
			return;
		}
		RuntimeGangData gang = GetRuntimeGangData(npcData.gang);
		List<int> list = gang.GangAllNpc[npcData.gangLv];
		for (int num = list.Count - 1; num >= 0; num--)
		{
			if (list[num] == npcData.jiaoQingId)
			{
				list.RemoveAt(num);
				break;
			}
		}
		if (npcData.gangLv == 5)
		{
			return;
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (GangGroup.IsOnSameGangGroup(playerData, npcData) && playerData.gangLv == npcData.gangLv + 1)
		{
			GangOrderData gangOrderData = Singleton<GDataManager>.Instance.m_gangOrderDataDic[playerData.gangLv - 1];
			if (playerData.gangCoin >= gangOrderData.gxNum / 2)
			{
				PlayerRankUp();
				ShowTips(playerData.GetName());
			}
			return;
		}
		for (int i = npcData.gangLv + 1; i <= 5; i++)
		{
			list = gang.GangAllNpc[i];
			if (list.Count <= 0)
			{
				continue;
			}
			int index = UnityEngine.Random.Range(0, list.Count);
			int npcId = list[index];
			NpcRankUp(npcId);
			if (GangGroup.IsOnSameGangGroup(playerData, npcData))
			{
				NPCData npcData2 = FunTool.GetNpcData(npcId);
				if (npcData2 != null)
				{
					ShowTips(npcData2.GetOriginName());
				}
			}
			break;
		}
		void ShowTips(string showName)
		{
			GangNameData gangNameData = Singleton<GDataManager>.Instance.m_gangNameDataDic[gang.Style];
			string gangRankName = GetGangRankName(gang.gangDataId, npcData.gangLv);
			string itemName = string.Format(Singleton<LanguageManager>.Instance.GetTextByKey("RankUpTips2"), gangNameData.style, gangRankName, npcData.GetOriginName(), gangNameData.style, showName);
			UIManager.Instance.ShowGetItemAddToList(null, itemName, 0L);
		}
	}

	private void OnRebelBattleEnd(NPCData npcData, bool isWin)
	{
		foreach (KeyValuePair<int, RuntimeGangData> item in RuntimeGangDataDict)
		{
			foreach (KeyValuePair<int, GangTask> item2 in item.Value.taskDict)
			{
				item2.Value.OnRebelBattleEnd(npcData, isWin);
			}
		}
	}

	private void OnAddItem(int itemId)
	{
		foreach (KeyValuePair<int, RuntimeGangData> item in RuntimeGangDataDict)
		{
			foreach (KeyValuePair<int, GangTask> item2 in item.Value.taskDict)
			{
				item2.Value.OnAddItem(itemId);
			}
		}
	}

	private void OnGiveRoleItem(List<IStealble> items, NPCData npcData)
	{
		foreach (KeyValuePair<int, RuntimeGangData> item in RuntimeGangDataDict)
		{
			foreach (KeyValuePair<int, GangTask> item2 in item.Value.taskDict)
			{
				item2.Value.OnGiveRoleItem(items, npcData);
			}
		}
	}

	private void OnStealWuXueOrJiYiSuccess(NPCData npcData)
	{
		foreach (KeyValuePair<int, RuntimeGangData> item in RuntimeGangDataDict)
		{
			foreach (KeyValuePair<int, GangTask> item2 in item.Value.taskDict)
			{
				item2.Value.OnStealWuXueOrJiYiSuccess(npcData);
			}
		}
	}

	public string GetTaskRemainRefreshTime(RuntimeGangData gang)
	{
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("RemainRefreshTime");
		long num = gang.nextTaskRefreshTime - WorldTime.CurrTime;
		if (num < 0)
		{
			num = 0L;
		}
		return textByKey + "：" + WorldTime.GetSpendTimeString_4(num);
	}
}
