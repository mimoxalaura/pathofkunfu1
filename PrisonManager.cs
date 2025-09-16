using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using GProject;
using GProject.Data;
using IEvent;
using UnityEngine;
using UnityEngine.Pool;

public class PrisonManager : GamePlaySingleton<PrisonManager>
{
	[Serializable]
	public class NpcRandomExecutionInfo
	{
		public int npcId;

		public int prisonId;

		public int cellId;

		public long endExecuteTimeStamp;

		public int mapId;

		public Point executionPos;
	}

	private Dictionary<int, int> mapToPrisonIdDict;

	private Dictionary<int, List<int>> prisonToCellList;

	public bool isCallingPrisonGuard;

	public bool IsExecutingPlayerDeathPenalty { get; private set; }

	private Dictionary<int, List<ImprisonInfo>> ImprisonInfoListDict
	{
		get
		{
			PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
			return playerData.imprisonInfoListDict ?? (playerData.imprisonInfoListDict = new Dictionary<int, List<ImprisonInfo>>());
		}
	}

	public ImprisonInfo PlayerImprisonInfo
	{
		get
		{
			foreach (KeyValuePair<int, List<ImprisonInfo>> item in ImprisonInfoListDict)
			{
				foreach (ImprisonInfo item2 in item.Value)
				{
					if (item2.npcId == -1)
					{
						return item2;
					}
				}
			}
			return null;
		}
	}

	private void ReplacePlayerSkin()
	{
		if (Singleton<GDataManager>.Instance.playerData.MSkinEquipID != 0)
		{
			MyItemData myItemData = new MyItemData();
			myItemData.itemId = Singleton<GDataManager>.Instance.playerData.MSkinEquipID;
			myItemData.count = 1;
			if (Singleton<GDataManager>.Instance.playerData.listMyItemData == null)
			{
				Singleton<GDataManager>.Instance.playerData.listMyItemData = new List<MyItemData>();
			}
			Singleton<GDataManager>.Instance.playerData.listMyItemData.Add(myItemData);
		}
		string avatarData = Singleton<CreateRoleDataManager>.Instance.ReplaceAvatar(Singleton<GDataManager>.Instance.playerData.avatarName, CreateRoleBodyDataStyle.Clothes, (Singleton<GDataManager>.Instance.playerData.sex == 1) ? 66 : 32);
		Singleton<GDataManager>.Instance.playerData.avatarData = avatarData;
		MapManager.Instance.Player.UpdateOutfit(Singleton<GDataManager>.Instance.playerData.avatarData);
		EventSystem.Fire(EventName.UpDataAvatarShowTou);
	}

	public void ReplaceNpcSkin(NPCData npcData)
	{
		string avatarName = Singleton<CreateRoleDataManager>.Instance.ReplaceAvatar(npcData.avatarName, CreateRoleBodyDataStyle.Clothes, (npcData.sex == 1) ? 66 : 32);
		npcData.avatarName = avatarName;
	}

	private void TakePlayerAllItem()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		ImprisonInfo playerImprisonInfo = PlayerImprisonInfo;
		int prisonId = playerImprisonInfo.prisonId;
		playerData.depotId = prisonId;
		foreach (int item in playerData.myEuipList.Keys.ToList())
		{
			MyEuipData myEuipData = playerData.myEuipList[item];
			if (myEuipData != null)
			{
				playerData.myEuipList[item] = null;
				playerData.AddDepotItem(myEuipData);
				playerImprisonInfo.takeBodyEquipGuidOnImprisonDict[myEuipData.guid] = item;
			}
		}
		List<MyItemData> listMyItemData = playerData.GetListMyItemData();
		List<MyEuipData> listMyEuipData = playerData.GetListMyEuipData();
		for (int num = listMyItemData.Count - 1; num >= 0; num--)
		{
			MyItemData myItemData = listMyItemData[num];
			if (Singleton<GDataManager>.Instance.GetGItemDataById(myItemData.itemId) != null)
			{
				playerData.RemoveItemNew(myItemData, myItemData.count, toDepot: true);
				if (myItemData.kidnapInfo == null)
				{
					playerData.AddDepotItem(myItemData, myItemData.count);
					playerImprisonInfo.takeItemOnImprisonList.Add(myItemData);
				}
			}
		}
		for (int num2 = listMyEuipData.Count - 1; num2 >= 0; num2--)
		{
			MyEuipData myEuipData2 = listMyEuipData[num2];
			if (Singleton<GDataManager>.Instance.GetGEquipData(myEuipData2.quipId) != null)
			{
				playerData.RemoveItemNew(myEuipData2);
				playerData.AddDepotItem(myEuipData2);
				playerImprisonInfo.takeEquipGuidOnImprisonList.Add(myEuipData2.guid);
			}
		}
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("TakePlayerAllItemTips");
		UIManager.Instance.ShowGetItemAddToList(null, textByKey, 0L);
	}

	public void GivePlayerAllTakeItem()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		ImprisonInfo playerImprisonInfo = PlayerImprisonInfo;
		int depotId = (playerData.depotId = playerImprisonInfo.prisonId);
		foreach (MyItemData takeItemOnImprison in playerImprisonInfo.takeItemOnImprisonList)
		{
			Singleton<PlayerDataManager>.Instance.AddItem(takeItemOnImprison.itemId, takeItemOnImprison.count, 0, showTip: false, null, takeItemOnImprison);
			playerData.RemoveDepotItem(takeItemOnImprison.itemId, takeItemOnImprison.count);
		}
		HashSet<string> hashSet = playerImprisonInfo.takeEquipGuidOnImprisonList.ToHashSet();
		List<MyEuipData> depotEuipDataList = playerData.GetDepotEuipDataList(depotId);
		List<MyEuipData> list = new List<MyEuipData>();
		for (int num = depotEuipDataList.Count - 1; num >= 0; num--)
		{
			MyEuipData myEuipData = depotEuipDataList[num];
			if (playerImprisonInfo.takeBodyEquipGuidOnImprisonDict.TryGetValue(myEuipData.guid, out var value))
			{
				playerData.myEuipList[value] = myEuipData;
				playerData.RemoveDepotEquip(myEuipData.guid);
			}
			else if (hashSet.Contains(myEuipData.guid))
			{
				list.Add(myEuipData);
				playerData.RemoveDepotEquip(myEuipData.guid);
			}
		}
		Singleton<NpcManager>.Instance.AddEuipItemByNpc(list, null, null);
	}

	private void TakeNpcAllItem(int prisonId, ImprisonInfo info)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		playerData.depotId = prisonId;
		NPCData npcData = FunTool.GetNpcData(info.npcId);
		if (npcData.itemList != null)
		{
			foreach (KeyValuePair<int, int> item in npcData.itemList)
			{
				int key = item.Key;
				int value = item.Value;
				MyItemData myItemData = new MyItemData();
				myItemData.itemId = key;
				myItemData.count = value;
				playerData.AddDepotItem(myItemData, myItemData.count);
				info?.takeItemOnImprisonList.Add(myItemData);
			}
			npcData.itemList.Clear();
		}
		if (npcData.miJiitemList != null)
		{
			foreach (MyItemData miJiitem in npcData.miJiitemList)
			{
				playerData.AddDepotItem(miJiitem, miJiitem.count);
				info?.takeMiJiItemOnImprisonList.Add(miJiitem);
			}
			npcData.miJiitemList.Clear();
		}
		if (npcData.listEquip != null)
		{
			foreach (int item2 in npcData.listEquip.Keys.ToList())
			{
				MyEuipData myEuipData = npcData.listEquip[item2];
				if (myEuipData != null)
				{
					npcData.listEquip[item2] = null;
					playerData.AddDepotItem(myEuipData);
					if (info != null)
					{
						info.takeBodyEquipGuidOnImprisonDict[myEuipData.guid] = item2;
					}
				}
			}
		}
		if (npcData.listMyEuipData == null)
		{
			return;
		}
		foreach (MyEuipData listMyEuipDatum in npcData.listMyEuipData)
		{
			playerData.AddDepotItem(listMyEuipDatum);
			info?.takeEquipGuidOnImprisonList.Add(listMyEuipDatum.guid);
		}
		npcData.listMyEuipData.Clear();
	}

	private void GiveNpcAllTakeItem(ImprisonInfo info)
	{
		int prisonId = info.prisonId;
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		playerData.depotId = prisonId;
		NPCData npcData = FunTool.GetNpcData(info.npcId);
		if (npcData.itemList != null)
		{
			foreach (MyItemData takeItemOnImprison in info.takeItemOnImprisonList)
			{
				npcData.itemList.Add(takeItemOnImprison.itemId, takeItemOnImprison.count);
				playerData.RemoveDepotItem(takeItemOnImprison, takeItemOnImprison.count);
			}
		}
		if (npcData.miJiitemList != null)
		{
			foreach (MyItemData takeMiJiItemOnImprison in info.takeMiJiItemOnImprisonList)
			{
				npcData.miJiitemList.Add(takeMiJiItemOnImprison);
				playerData.RemoveDepotItem(takeMiJiItemOnImprison, takeMiJiItemOnImprison.count);
			}
		}
		NPCData nPCData = npcData;
		if (nPCData.listEquip == null)
		{
			Dictionary<int, MyEuipData> dictionary = (nPCData.listEquip = new Dictionary<int, MyEuipData>());
		}
		nPCData = npcData;
		if (nPCData.listMyEuipData == null)
		{
			List<MyEuipData> list = (nPCData.listMyEuipData = new List<MyEuipData>());
		}
		HashSet<string> hashSet = info.takeEquipGuidOnImprisonList.ToHashSet();
		foreach (MyEuipData item in playerData.GetDepotEuipDataList(prisonId).ToList())
		{
			if (info.takeBodyEquipGuidOnImprisonDict.TryGetValue(item.guid, out var value))
			{
				npcData.listEquip[value] = item;
				playerData.RemoveDepotItem(item);
			}
			else if (hashSet.Contains(item.guid))
			{
				npcData.listMyEuipData.Add(item);
				playerData.RemoveDepotItem(item);
			}
		}
	}

	private void OnEnable()
	{
		GenPrisonTouch();
		EventSystem.Bind<int>(EventName.WorldTimeS, OnWorldTimeS);
		EventSystem.Bind<int>(EventName.WorldTimeD, OnWorldTimeD);
		EventSystem.Bind(EventName.OnReSetGame, OnResetGame);
		EventSystem.Bind<int, int, int>(EventName.OnBeginLoadMap, OnBeginLoadMap);
		EventSystem.Bind<int, int, int>(EventName.OnEndLoadMap, OnEndLoadMap);
	}

	private void OnDisable()
	{
		EventSystem.UnBind<int>(EventName.WorldTimeS, OnWorldTimeS);
		EventSystem.UnBind<int>(EventName.WorldTimeD, OnWorldTimeD);
		EventSystem.UnBind(EventName.OnReSetGame, OnResetGame);
		EventSystem.UnBind<int, int, int>(EventName.OnBeginLoadMap, OnBeginLoadMap);
		EventSystem.UnBind<int, int, int>(EventName.OnEndLoadMap, OnEndLoadMap);
	}

	public void Init()
	{
		mapToPrisonIdDict = new Dictionary<int, int>();
		foreach (KeyValuePair<int, PrisonData> item in Singleton<GDataManager>.Instance.prisonDataDict)
		{
			MapConfig mapConfig = Singleton<GDataManager>.Instance.dicMapConfig[item.Value.id];
			mapToPrisonIdDict.Add(mapConfig.归属父地图, item.Value.id);
		}
		prisonToCellList = new Dictionary<int, List<int>>();
		foreach (KeyValuePair<int, PrisonCellData> item2 in Singleton<GDataManager>.Instance.prisonCellDataDict)
		{
			if (!prisonToCellList.TryGetValue(item2.Value.prisonId, out var value))
			{
				value = new List<int>();
				prisonToCellList.Add(item2.Value.prisonId, value);
			}
			value.Add(item2.Value.id);
		}
		GamePlaySingleton<CaptorsManager>.Instance.ShowCaptorsDialog(OnCatchPlayer);
	}

	private void OnWorldTimeS(int sNum)
	{
		RefreshRemainPrisonTermView();
		HandlePrisoner();
	}

	private void OnWorldTimeD(int dNum)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.isNormalPrisonRandomEventMode)
		{
			HandleRandomEvent();
		}
		else if (playerData.firstPrisonRandomEventTriggerTime > 0 && playerData.firstPrisonRandomEventTriggerTime < WorldTime.CurrTime && !TriggerFirstRandomEvent())
		{
			playerData.firstPrisonRandomEventTriggerTime = WorldTime.CurrTime + UnityEngine.Random.Range(3, 10) * WorldTime.Standard_day;
		}
	}

	private void OnResetGame()
	{
		IsExecutingPlayerDeathPenalty = false;
	}

	private void OnBeginLoadMap(int mapId, int x, int y)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.firstPrisonRandomEventTriggerTime == 0L && (playerData.isFirstPrisonRandomEventMode || (mapId == 13000 && !playerData.m_allMapId.Contains(13000))))
		{
			playerData.firstPrisonRandomEventTriggerTime = WorldTime.CurrTime + UnityEngine.Random.Range(3, 10) * WorldTime.Standard_day;
		}
	}

	private void OnEndLoadMap(int mapId, int x, int y)
	{
		foreach (KeyValuePair<int, List<ImprisonInfo>> item in ImprisonInfoListDict)
		{
			foreach (ImprisonInfo item2 in item.Value)
			{
				if (item2.prisonId == mapId && item2.npcId > 0)
				{
					NPCData npcData = FunTool.GetNpcData(item2.npcId);
					if (npcData.IsJuQing())
					{
						ReplaceNpcSkin(npcData);
						npcData.SetPoint(npcData.point, 0, warpEntity: true);
					}
				}
			}
		}
	}

	private void RefreshRemainPrisonTermView()
	{
		ImprisonInfo playerImprisonInfo = PlayerImprisonInfo;
		if (playerImprisonInfo != null)
		{
			PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
			if (playerData != null && playerData.mapId != playerImprisonInfo.PrisonData.id)
			{
				GameManager.Instance.GoToMapPos(playerImprisonInfo.PrisonData.id, playerImprisonInfo.CellData.pos.X, playerImprisonInfo.CellData.pos.Y, delegate
				{
					long num3 = playerImprisonInfo.imprisonTimeStamp - Singleton<GDataManager>.Instance.playerData.gameTime;
					int num4 = Mathf.FloorToInt(1f * (float)num3 / (float)WorldTime.Standard_day);
					int timeUnitByTime2 = WorldTime.GetTimeUnitByTime(num3, TimeUnit.S);
					timeUnitByTime2 %= 12;
					string textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey("RemainPrisonTerm", num4.ToString(), timeUnitByTime2.ToString());
					UIWorldTime component2 = UIManager.Instance.GetUI("UIWorldTime").GetComponent<UIWorldTime>();
					component2.ShowRemainPrisonTerm(isShow: true, PlayerImprisonInfo.isDeathPenalty);
					component2.RefreshRemainPrisonTerm(textByKey2);
				});
			}
			else
			{
				long num = playerImprisonInfo.imprisonTimeStamp - Singleton<GDataManager>.Instance.playerData.gameTime;
				int num2 = Mathf.FloorToInt(1f * (float)num / (float)WorldTime.Standard_day);
				int timeUnitByTime = WorldTime.GetTimeUnitByTime(num, TimeUnit.S);
				timeUnitByTime %= 12;
				string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("RemainPrisonTerm", num2.ToString(), timeUnitByTime.ToString());
				UIWorldTime component = UIManager.Instance.GetUI("UIWorldTime").GetComponent<UIWorldTime>();
				component.ShowRemainPrisonTerm(isShow: true, PlayerImprisonInfo.isDeathPenalty);
				component.RefreshRemainPrisonTerm(textByKey);
			}
		}
		else
		{
			UIManager.Instance.GetUI("UIWorldTime").GetComponent<UIWorldTime>().ShowRemainPrisonTerm(isShow: false, isDeathPenalty: false);
		}
	}

	private void HandlePrisoner()
	{
		long gameTime = Singleton<GDataManager>.Instance.playerData.gameTime;
		bool flag = false;
		bool flag2 = false;
		List<ImprisonInfo> list = new List<ImprisonInfo>();
		List<ImprisonInfo> list2 = new List<ImprisonInfo>();
		foreach (KeyValuePair<int, List<ImprisonInfo>> item in ImprisonInfoListDict)
		{
			foreach (ImprisonInfo item2 in item.Value)
			{
				if (item2.imprisonTimeStamp > gameTime)
				{
					continue;
				}
				if (!item2.isDeathPenalty)
				{
					if (item2.npcId == -1)
					{
						flag = true;
					}
					else
					{
						list.Add(item2);
					}
				}
				else if (item2.npcId == -1)
				{
					flag2 = true;
				}
				else
				{
					list2.Add(item2);
				}
			}
		}
		if (flag)
		{
			HashSet<int> hashSet = PlayerImprisonInfo.togetherImprisonTeamNpcIdList.ToHashSet();
			List<ImprisonInfo> list3 = new List<ImprisonInfo>();
			for (int num = list.Count - 1; num >= 0; num--)
			{
				ImprisonInfo imprisonInfo = list[num];
				if (hashSet.Contains(imprisonInfo.npcId))
				{
					list3.Add(imprisonInfo);
					list.RemoveAt(num);
				}
			}
			ReleasePlayer(list3);
		}
		foreach (ImprisonInfo item3 in list)
		{
			ReleaseNpc(item3);
		}
		if (flag2)
		{
			LastMealTalk();
			return;
		}
		foreach (ImprisonInfo item4 in list2)
		{
			ExecuteNpcDeathPenalty(item4);
		}
	}

	private void OnCatchPlayer(CaptorsData captorsData)
	{
		ScriptTalkData scriptTalkData = new ScriptTalkData(ScriptTalkData.Type.Prison);
		scriptTalkData.prisonTalkData = new PrisonTalkData(PrisonTalkData.Type.PrisonGuard_Catch, 0, captorsData);
		ScriptTalkData scriptTalkData2 = scriptTalkData;
		UIMain uI = UIManager.Instance.GetUI<UIMain>();
		NpcEntity npcEntity = Singleton<NpcManager>.Instance.GetNpcEntity(captorsData.npcData);
		uI.m_npcTalk.SetUiData(captorsData.npcData, npcEntity, isYeWaiBoss: false, captors: false, 0, scriptTalkData2);
	}

	public void GenPrisonTouch()
	{
		foreach (KeyValuePair<int, PrisonData> item in Singleton<GDataManager>.Instance.prisonDataDict)
		{
			Point boxPos = item.Value.boxPos;
			if (Singleton<PlayerDataManager>.Instance.GetSpecialTouchData(item.Value.id, AddTouchDataType.AddTouchData_Prison, boxPos, $"{6},{item.Value.id}") == null)
			{
				Singleton<PlayerDataManager>.Instance.AddTouchData(item.Value.boxTouchName, item.Value.boxTouchId, AddTouchDataType.AddTouchData_Prison, $"{6},{item.Value.id}", item.Value.id, boxPos.X, boxPos.Y);
			}
		}
		foreach (KeyValuePair<int, PrisonCellData> item2 in Singleton<GDataManager>.Instance.prisonCellDataDict)
		{
			int prisonId = item2.Value.prisonId;
			Point pos = item2.Value.pos;
			if (Singleton<PlayerDataManager>.Instance.GetSpecialTouchData(prisonId, AddTouchDataType.AddTouchData_Prison, pos, $"{1},{item2.Value.id}") == null)
			{
				Singleton<PlayerDataManager>.Instance.AddTouchData(item2.Value.touchName, item2.Value.touchIconId, AddTouchDataType.AddTouchData_Prison, $"{1},{item2.Value.id}", prisonId, pos.X, pos.Y);
				pos = GetCellDoorOutsidePos(pos);
				Singleton<PlayerDataManager>.Instance.AddTouchData(item2.Value.touchName, item2.Value.touchIconId, AddTouchDataType.AddTouchData_Prison, $"{2},{item2.Value.id}", prisonId, pos.X, pos.Y);
			}
		}
	}

	public Point GetCellDoorOutsidePos(Point cellDoorPos)
	{
		return new Point(cellDoorPos.X - 1, cellDoorPos.Y);
	}

	public CaptorsData GetPrisonGuardData(int prisonId = 0)
	{
		if (prisonId == 0)
		{
			prisonId = MapManager.Instance.GetCurrMapId();
		}
		foreach (GoOnPatrolData curMapAllGoOnPatrolDatum in GamePlaySingleton<CaptorsManager>.Instance.GetCurMapAllGoOnPatrolData(prisonId))
		{
			foreach (KeyValuePair<string, CaptorsData> allCaptor in curMapAllGoOnPatrolDatum.allCaptors)
			{
				if (allCaptor.Value.npcData.IsAlive())
				{
					return allCaptor.Value;
				}
			}
		}
		return null;
	}

	public CaptorsData GenPrisonGuardData()
	{
		GoOnPatrolConfig goOnPatrolConfig = null;
		foreach (KeyValuePair<int, GoOnPatrolConfig> item in Singleton<GDataManager>.Instance.dicGoOnPatrolConfig)
		{
			if (item.Value.MapID == MapManager.Instance.GetCurrMapId())
			{
				goOnPatrolConfig = item.Value;
				break;
			}
		}
		if (goOnPatrolConfig == null)
		{
			goOnPatrolConfig = Singleton<GDataManager>.Instance.dicGoOnPatrolConfig.Values.ToList()[0];
		}
		CaptorsData captorsData = new CaptorsData();
		captorsData.UpdateNpcData(goOnPatrolConfig);
		return captorsData;
	}

	private void LastMealTalk()
	{
		UIManager.Instance.GetUI("UIWorldTime").GetComponent<UIWorldTime>().ShowRemainPrisonTerm(isShow: false, isDeathPenalty: false);
		CaptorsData captorsData = GenPrisonGuardData();
		ScriptTalkData scriptTalkData = new ScriptTalkData(ScriptTalkData.Type.Prison);
		scriptTalkData.prisonTalkData = new PrisonTalkData(PrisonTalkData.Type.LastMeal, PlayerImprisonInfo.cellId, captorsData);
		ScriptTalkData scriptTalkData2 = scriptTalkData;
		UIManager.Instance.GetUI<UIMain>().m_npcTalk.SetUiData(captorsData.npcData, null, isYeWaiBoss: false, captors: false, 0, scriptTalkData2);
	}

	public void ExecutePlayerDeathPenalty(NPCData prisonGuard)
	{
		ImprisonInfo playerImprisonInfo = PlayerImprisonInfo;
		List<int> list = new List<int>();
		foreach (List<ImprisonInfo> item in ImprisonInfoListDict.Values.ToList())
		{
			for (int num = item.Count - 1; num >= 0; num--)
			{
				ImprisonInfo imprisonInfo = item[num];
				if (imprisonInfo.npcId > 0 && imprisonInfo.isDeathPenalty && imprisonInfo.imprisonTimeStamp == playerImprisonInfo.imprisonTimeStamp)
				{
					list.Add(imprisonInfo.npcId);
					ExitCell(imprisonInfo.cellId, imprisonInfo.npcId);
				}
			}
		}
		ExitCell(playerImprisonInfo.cellId, playerImprisonInfo.npcId);
		List<NPCData> list2 = new List<NPCData>();
		list2.Add(prisonGuard);
		CaptorsData captorsData = GenPrisonGuardData();
		list2.Add(captorsData.npcData);
		new PlayerDeathPenaltyExecutor(playerImprisonInfo.prisonId, list, list2, playerImprisonInfo.recordArrestNum).StartExecute();
		IsExecutingPlayerDeathPenalty = true;
	}

	public void TryGiveWeaponToPlayer()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.myEuipList[2] == null)
		{
			MyEuipData validWeapon = GetValidWeapon(playerData.m_myWxSkillList, playerData.attribute);
			GEquipData gEquipData = Singleton<GDataManager>.Instance.dicGEquipData[validWeapon.quipId];
			if (Singleton<PlayerDataManager>.Instance.UpEquip(validWeapon))
			{
				playerData.myEuipList[2] = validWeapon;
				string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("GiveWeaponToPlayerTips", gEquipData.道具名);
				UIManager.Instance.ShowGetItemAddToList(null, textByKey, 0L);
			}
			else
			{
				Debug.LogError("给玩家装备" + gEquipData.道具名 + "失败了");
			}
		}
	}

	private MyEuipData GetValidWeapon(Dictionary<int, Dictionary<int, string>> myWxSkillList, int attribute)
	{
		Dictionary<int, BattleWuxueToSkillData> dicBattleWuxueToSkillData = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
		int key = 0;
		using (Dictionary<int, Dictionary<int, string>>.Enumerator enumerator = myWxSkillList.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				key = enumerator.Current.Key;
			}
		}
		int weaponId = dicBattleWuxueToSkillData[key].GetWeaponId();
		GEquipData gEquipData = null;
		GEquipData gEquipData2 = null;
		foreach (KeyValuePair<int, GEquipData> dicGEquipDatum in Singleton<GDataManager>.Instance.dicGEquipData)
		{
			gEquipData2 = dicGEquipDatum.Value;
			if (dicGEquipDatum.Value.GetWeaponId() == weaponId && dicGEquipDatum.Value.品质 == 1)
			{
				gEquipData = dicGEquipDatum.Value;
				break;
			}
		}
		if (gEquipData == null)
		{
			gEquipData = gEquipData2;
			if (gEquipData == null)
			{
				Debug.LogError($"配置表中不存在{weaponId}类武器");
				return null;
			}
		}
		MyEuipData myEuipData = new MyEuipData();
		myEuipData.quipId = gEquipData.id;
		myEuipData.guid = MyEuipData.GetNewGuid();
		MyEuipData euipDAttributeBaseData = Singleton<UIRoleAttributeDataManager>.Instance.GetEuipDAttributeBaseData(myEuipData, attribute, 1);
		myEuipData.quality = euipDAttributeBaseData.quality;
		myEuipData.addAtributeZhu = euipDAttributeBaseData.addAtributeZhu;
		myEuipData.addAtributeFu = euipDAttributeBaseData.addAtributeFu;
		myEuipData.addAtributeFuShow = euipDAttributeBaseData.addAtributeFuShow;
		myEuipData.zhuShuXingType = euipDAttributeBaseData.zhuShuXingType;
		return myEuipData;
	}

	public void EnterExecutionPlayerBattle(List<NpcEntity> prisonGuardList, List<int> npcIdList, int recordArrestNum)
	{
		PrisonSettingData prisonSettingData = Singleton<GDataManager>.Instance.prisonSettingData;
		MonsterTeamData monsterTeam = Singleton<GDataManager>.Instance.dicMonsterTeamData[prisonSettingData.monsterTeamId];
		if (npcIdList != null)
		{
			foreach (int npcId in npcIdList)
			{
				NPCData npcData = FunTool.GetNpcData(npcId);
				Singleton<NpcManager>.Instance.tempExAllBattle.Add(npcId, npcData);
			}
		}
		List<NPCData> npcList = prisonGuardList.Select((NpcEntity entity) => entity.npcData).ToList();
		Singleton<NpcManager>.Instance.GoToBattleGeDou(monsterTeam, delegate(bool isWin)
		{
			if (isWin)
			{
				foreach (NpcEntity prisonGuard in prisonGuardList)
				{
					prisonGuard.npcData.Kill();
					prisonGuard.OnDie();
				}
				int num = recordArrestNum + Singleton<GDataManager>.Instance.prisonSettingData.playerExecutionBattleVectoryArrest;
				GamePlaySingleton<CaptorsManager>.Instance.AddPlayerArrestNum(num);
				string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("ExecutionBattleWinTips");
				UIManager.Instance.ShowGetItemAddToList(null, textByKey, 0L);
			}
		}, jqNpc: true, 0, 0, isNoPartner: false, npcList);
		IsExecutingPlayerDeathPenalty = false;
	}

	public List<int> RandomBreakExecutionNpcIdList(HashSet<int> ignoreNpcIdSet)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.JiaoQing == null)
		{
			return new List<int>();
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<string, List<int>> item in playerData.JiaoQing)
		{
			if (item.Key == "ChouDi")
			{
				continue;
			}
			foreach (int item2 in item.Value)
			{
				NPCData npcData = FunTool.GetNpcData(item2);
				if (npcData == null || !npcData.IsAlive() || IsImprisoned(npcData.id) || !npcData.isAdult || npcData.isGymsGuarder || npcData.IsWorkOnShop || ignoreNpcIdSet.Contains(item2))
				{
					continue;
				}
				float num = (float)npcData.love / 100f;
				if (UnityEngine.Random.Range(0f, 1f) <= num)
				{
					list.Add(item2);
					if (list.Count >= 2)
					{
						break;
					}
				}
			}
			if (list.Count >= 2)
			{
				break;
			}
		}
		foreach (int item3 in list)
		{
			FunTool.GetNpcData(item3).SetPoint(MapManager.Instance.Player.currentPoint, MapManager.Instance.GetCurrMapId(), warpEntity: true);
		}
		return list;
	}

	private void ExecuteNpcDeathPenalty(ImprisonInfo info)
	{
		NPCData npcData = FunTool.GetNpcData(info.npcId);
		MapConfig mapConfig = Singleton<GDataManager>.Instance.dicMapConfig[info.prisonId];
		if (MapManager.Instance.GetCurrMapId() == info.prisonId)
		{
			NpcEntity npcEntity = Singleton<NpcManager>.Instance.GetNpcEntity(npcData);
			if (npcEntity != null)
			{
				Singleton<NpcManager>.Instance.DeleteNpcEntity(npcEntity);
			}
		}
		NpcRandomExecutionInfo npcRandomExecutionInfo = Singleton<GDataManager>.Instance.playerData.npcRandomExecutionInfo;
		if (npcRandomExecutionInfo != null && npcRandomExecutionInfo.npcId == info.npcId)
		{
			if (!NpcDeathPenaltyExecutor.IsExecutingNpcDeathPenalty)
			{
				new NpcDeathPenaltyExecutor().OnCreate();
			}
		}
		else
		{
			ExitCell(info.cellId, info.npcId);
			npcData.Kill();
			npcData.SetPoint(info.PrisonData.executionGroundPos, mapConfig.归属父地图);
		}
	}

	public void ExitCell(int cellId, int npcId)
	{
		List<ImprisonInfo> imprisonInfoList = GetImprisonInfoList(cellId);
		for (int num = imprisonInfoList.Count - 1; num >= 0; num--)
		{
			ImprisonInfo imprisonInfo = imprisonInfoList[num];
			if (imprisonInfo.npcId == npcId)
			{
				imprisonInfoList.RemoveAt(num);
				if (imprisonInfo.npcId == -1)
				{
					RefreshRemainPrisonTermView();
				}
				break;
			}
		}
	}

	private void ReleasePlayer(List<ImprisonInfo> teamNpcInfoList)
	{
		ImprisonInfo playerImprisonInfo = PlayerImprisonInfo;
		GivePlayerAllTakeItem();
		TeamNpcReturn(teamNpcInfoList);
		ExitCell(playerImprisonInfo.cellId, playerImprisonInfo.npcId);
		UITip uITip = UIManager.Instance.ShowUI<UITip>();
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("Tips");
		string textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey("ReleasePlayerContent");
		uITip.ShowTip(textByKey, textByKey2, delegate
		{
			PlayerExitPrison(playerImprisonInfo.prisonId);
		}, null, hideCancelBtn: true);
	}

	private void TeamNpcReturn(List<ImprisonInfo> teamNpcInfoList)
	{
		foreach (ImprisonInfo teamNpcInfo in teamNpcInfoList)
		{
			NPCReturn(teamNpcInfo, isPrisonBreak: false);
		}
	}

	public void NPCReturn(ImprisonInfo info, bool isPrisonBreak)
	{
		NPCData npcData = FunTool.GetNpcData(info.npcId);
		if (npcData != null)
		{
			GiveNpcAllTakeItem(info);
			ExitCell(info.cellId, info.npcId);
			npcData.avatarName = info.npcAvatarName;
			if (isPrisonBreak)
			{
				Singleton<NpcManager>.Instance.DeleteNpcEntity(npcData);
				npcData.SetPoint(MapManager.Instance.Player.GetPoint(), 0, warpEntity: true);
			}
			if (npcData.IsServant())
			{
				GamePlaySingleton<CaptureManager>.Instance.SetToServant(npcData, showTip: false);
			}
			else
			{
				Singleton<PlayerDataManager>.Instance.PlayerTeamChange(npcData.id, inTeam: true, npcData, null, npcData.IsJuQing());
			}
		}
	}

	private void PlayerExitPrison(int prisonId)
	{
		PrisonData prisonData = Singleton<GDataManager>.Instance.prisonDataDict[prisonId];
		MapConfig mapConfig = Singleton<GDataManager>.Instance.dicMapConfig[prisonId];
		GameManager.Instance.GoToMapPos(mapConfig.归属父地图, prisonData.entryPos.X, prisonData.entryPos.Y, null);
	}

	private void ReleaseNpc(ImprisonInfo info)
	{
		GiveNpcAllTakeItem(info);
		ExitCell(info.cellId, info.npcId);
		PrisonData prisonData = Singleton<GDataManager>.Instance.prisonDataDict[info.prisonId];
		MapConfig mapConfig = Singleton<GDataManager>.Instance.dicMapConfig[info.prisonId];
		NPCData npcData = FunTool.GetNpcData(info.npcId);
		Point point = new Point(prisonData.entryPos.X, prisonData.entryPos.Y);
		npcData.avatarName = info.npcAvatarName;
		if (MapManager.Instance.GetCurrMapId() == mapConfig.归属父地图)
		{
			npcData.SetPoint(point, mapConfig.归属父地图, warpEntity: true);
		}
		else
		{
			NpcEntity npcEntity = Singleton<NpcManager>.Instance.GetNpcEntity(npcData);
			if (npcEntity != null)
			{
				Singleton<NpcManager>.Instance.DeleteNpcEntity(npcEntity);
			}
			npcData.SetPoint(point, mapConfig.归属父地图);
		}
		if (npcData.IsJuQing())
		{
			Singleton<GDataManager>.Instance.playerData.m_touch[npcData.touchId] = npcData;
		}
	}

	public bool IsImprisoned(int npcId)
	{
		foreach (KeyValuePair<int, List<ImprisonInfo>> item in ImprisonInfoListDict)
		{
			foreach (ImprisonInfo item2 in item.Value)
			{
				if (item2.npcId == npcId)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void PlayerImprison(int parentMapId)
	{
		(int, bool) tuple = CalImprisonTime();
		int item = tuple.Item1;
		bool isDeathPenalty = tuple.Item2;
		ImprisonInfo playerImprisonInfo = Imprison(parentMapId, null, item, isDeathPenalty);
		if (playerImprisonInfo == null)
		{
			return;
		}
		if (GamePlaySingleton<EscortAgencyManager>.Instance.IsDoingEscortTask)
		{
			EscortCart playerDoingTaskEscort = GamePlaySingleton<EscortAgencyManager>.Instance.GetPlayerDoingTaskEscort();
			EscortCartEntity cartEntity = GamePlaySingleton<EscortAgencyManager>.Instance.GetCartEntity(playerDoingTaskEscort.id);
			MapManager.Instance.ResumeRun();
			Singleton<NpcManager>.Instance.DeleteNpcEntity(cartEntity.robNpcEntity);
			GamePlaySingleton<EscortAgencyManager>.Instance.RemoveCart(playerDoingTaskEscort.id);
			GamePlaySingleton<EscortAgencyManager>.Instance.RemoveCartEntity(playerDoingTaskEscort.id);
		}
		playerImprisonInfo.recordArrestNum = Singleton<GDataManager>.Instance.playerData.ArrestNum;
		GamePlaySingleton<CaptorsManager>.Instance.RestPlayerArrestNum();
		PrisonData prisonData = playerImprisonInfo.PrisonData;
		PrisonCellData cellData = playerImprisonInfo.CellData;
		List<NPCData> teamNpc = Singleton<GDataManager>.Instance.playerData.m_TeamNpc;
		TakePlayerAllItem();
		for (int num = teamNpc.Count - 1; num >= 0; num--)
		{
			NPCData nPCData = teamNpc[num];
			if (nPCData.isAdult && !nPCData.IsGoOutGangBattle && !nPCData.IsCaptureOnGang())
			{
				if (nPCData.IsJuQing())
				{
					GamePlaySingleton<NpcFollowManager>.Instance.SetNpcFollowRole(nPCData, follow: false);
				}
				else
				{
					if (nPCData.IsServant())
					{
						GamePlaySingleton<CaptureManager>.Instance.SetServantToImprison(nPCData);
					}
					else
					{
						Singleton<PlayerDataManager>.Instance.PlayerTeamChange(nPCData.id, inTeam: false, nPCData);
					}
					if (NpcImprison(nPCData, parentMapId, item, isDeathPenalty) != null)
					{
						if (nPCData.IsSuiJi())
						{
							playerImprisonInfo.togetherImprisonTeamNpcIdList.Add(nPCData.id);
						}
						else if (nPCData.IsJuQing())
						{
							playerImprisonInfo.togetherImprisonTeamNpcIdList.Add(nPCData.touchId);
						}
					}
				}
			}
		}
		ReplacePlayerSkin();
		GameManager.Instance.GoToMapPos(prisonData.id, cellData.pos.X, cellData.pos.Y, delegate
		{
			UITip uITip = UIManager.Instance.ShowUI<UITip>();
			string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("Tips");
			string textByKey2;
			if (!isDeathPenalty)
			{
				WorldTime.GetTime(playerImprisonInfo.imprisonTimeStamp - Singleton<GDataManager>.Instance.playerData.gameTime, out var _, out var _, out var paramD, out var paramS);
				paramD--;
				textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey("PlayerImprisonContent", paramD.ToString(), paramS.ToString());
			}
			else
			{
				int deathPenaltyTime = Singleton<GDataManager>.Instance.prisonSettingData.deathPenaltyTime;
				textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey("PlayerDeathPenaltyContent", deathPenaltyTime.ToString());
			}
			uITip.ShowTip(textByKey, textByKey2, null, null, hideCancelBtn: true);
			RefreshRemainPrisonTermView();
			foreach (int togetherImprisonTeamNpcId in playerImprisonInfo.togetherImprisonTeamNpcIdList)
			{
				NPCData npcData = FunTool.GetNpcData(togetherImprisonTeamNpcId);
				if (npcData.IsJuQing())
				{
					npcData.SetPoint(npcData.point, 0, warpEntity: true);
				}
			}
			foreach (NPCData item2 in Singleton<GDataManager>.Instance.playerData.m_TeamNpc)
			{
				item2.StopAction(finish: false);
				item2.SetPoint(cellData.pos, prisonData.id, warpEntity: true);
			}
			if (GetPrisonGuardData() == null)
			{
				GamePlaySingleton<CaptorsManager>.Instance.RefreshCurrentMapAllCaptor();
			}
		});
	}

	private ImprisonInfo NpcImprison(NPCData npcData, int parentMapId, int imprisonTime, bool isDeathPenalty)
	{
		ImprisonInfo imprisonInfo = Imprison(parentMapId, npcData, imprisonTime, isDeathPenalty);
		if (imprisonInfo == null)
		{
			return null;
		}
		imprisonInfo.npcAvatarName = npcData.avatarName;
		ReplaceNpcSkin(npcData);
		NpcEntity npcEntity = Singleton<NpcManager>.Instance.GetNpcEntity(npcData);
		if (npcEntity != null)
		{
			Singleton<NpcManager>.Instance.DeleteNpcEntity(npcEntity);
		}
		npcData.StopAction(finish: true);
		bool warpEntity = MapManager.Instance.GetCurrMapId() == imprisonInfo.prisonId;
		npcData.SetPoint(imprisonInfo.CellData.pos, imprisonInfo.prisonId, warpEntity);
		TakeNpcAllItem(imprisonInfo.prisonId, imprisonInfo);
		if (npcData.IsJuQing())
		{
			Singleton<GDataManager>.Instance.playerData.m_touch[npcData.touchId] = npcData;
		}
		return imprisonInfo;
	}

	private void AddImprisonInfo(ImprisonInfo info)
	{
		GetImprisonInfoList(info.cellId).Add(info);
	}

	private ImprisonInfo Imprison(int parentMapId, NPCData npcData, int imprisonTime, bool isDeathPenalty)
	{
		int num = mapToPrisonIdDict[parentMapId];
		int validCell = GetValidCell(num);
		if (validCell == 0)
		{
			Debug.LogError($"入狱失败 牢狱{num}没有符合规则的牢房了");
			return null;
		}
		long num2 = WorldTime.GetGameTimeStampByAddTime(0, 0, 0, imprisonTime);
		WorldTime.GetTime(num2, out var paramY, out var paramM, out var paramD, out var paramS);
		if (isDeathPenalty)
		{
			paramS = 7;
			num2 = WorldTime.GetGameTimeStamp(paramY, paramM, paramD, paramS);
		}
		int npcId = -1;
		if (npcData != null)
		{
			npcId = (npcData.IsJuQing() ? npcData.touchId : npcData.id);
		}
		ImprisonInfo imprisonInfo = new ImprisonInfo(num, validCell, npcId, num2, isDeathPenalty);
		AddImprisonInfo(imprisonInfo);
		DeBugHelper.Log($"有人入狱了,npcId:{imprisonInfo.npcId},是否死刑:{isDeathPenalty}, 牢狱:{imprisonInfo.prisonId},牢房{imprisonInfo.cellId},位置:{imprisonInfo.CellData.pos},关押{imprisonTime}个时辰，处理犯人的时间:{paramY}年{paramM}月{paramD}日{paramS}时辰", "red");
		return imprisonInfo;
	}

	private int GetValidCell(int prisonId)
	{
		int result = 0;
		int num = int.MaxValue;
		List<int> list = CollectionPool<List<int>, int>.Get();
		foreach (KeyValuePair<int, PrisonCellData> item in Singleton<GDataManager>.Instance.prisonCellDataDict)
		{
			if (item.Value.prisonId != prisonId)
			{
				continue;
			}
			List<ImprisonInfo> imprisonInfoList = GetImprisonInfoList(item.Value.id);
			if (imprisonInfoList.Count != 1 || imprisonInfoList[0].npcId != -1)
			{
				if (imprisonInfoList.Count == 0)
				{
					list.Add(item.Value.id);
				}
				else if (imprisonInfoList.Count < num)
				{
					num = imprisonInfoList.Count;
					result = item.Value.id;
				}
			}
		}
		if (list.Count > 0)
		{
			int index = UnityEngine.Random.Range(0, list.Count);
			result = list[index];
		}
		CollectionPool<List<int>, int>.Release(list);
		return result;
	}

	public List<ImprisonInfo> GetImprisonInfoList(int cellId)
	{
		if (!ImprisonInfoListDict.TryGetValue(cellId, out var value))
		{
			value = new List<ImprisonInfo>();
			ImprisonInfoListDict.Add(cellId, value);
		}
		return value;
	}

	private (int imprisonTime, bool isDeathPenalty) CalImprisonTime()
	{
		(int, bool) result = (12, false);
		int num = 1;
		int arrestNum = Singleton<GDataManager>.Instance.playerData.ArrestNum;
		List<ArrestData> list = Singleton<GDataManager>.Instance.dicArrestConfig.Values.ToList();
		for (int i = 0; i < list.Count; i++)
		{
			List<int> list2 = list[i].ArrestNum.ToIntList();
			if (arrestNum >= list2[0] && arrestNum < list2[1])
			{
				num = list[i].ArrestLevel;
				break;
			}
		}
		if (arrestNum >= list[^1].ArrestNum.ToIntList()[1])
		{
			num = list[^1].ArrestLevel;
		}
		PrisonSettingData prisonSettingData = Singleton<GDataManager>.Instance.prisonSettingData;
		if (num > prisonSettingData.prisonTermList.Count)
		{
			result.Item2 = true;
		}
		else
		{
			result.Item1 = prisonSettingData.prisonTermList[num - 1];
		}
		if (result.Item2)
		{
			result.Item1 = Singleton<GDataManager>.Instance.prisonSettingData.deathPenaltyTime * 12;
		}
		return result;
	}

	private bool CanPlayerTriggerRandomPrisonEvent()
	{
		if (Singleton<GDataManager>.Instance.playerData.JiaoQing == null)
		{
			return false;
		}
		if (PlayerImprisonInfo != null)
		{
			return false;
		}
		if (MapManager.Instance != null && prisonToCellList.ContainsKey(MapManager.Instance.GetCurrMapId()))
		{
			return false;
		}
		return true;
	}

	private bool CanNpcTriggerRandomPrisonEvent(NPCData npcData)
	{
		if (npcData == null)
		{
			return false;
		}
		if (!npcData.IsAlive())
		{
			return false;
		}
		if (npcData.IsJuQing())
		{
			return false;
		}
		if (npcData.IsOnPlayerTeam())
		{
			return false;
		}
		if (IsImprisoned(npcData.id))
		{
			return false;
		}
		if (npcData.IsCapture() || npcData.IsOnBag() || npcData.IsOnCaptivity() || npcData.IsCaptureOnGang() || npcData.IsGoOutGangBattle)
		{
			return false;
		}
		if (npcData.isGymsGuarder)
		{
			return false;
		}
		if (npcData.IsWorkOnShop)
		{
			return false;
		}
		return true;
	}

	private NPCData HandleFirstRandomEvent()
	{
		if (!CanPlayerTriggerRandomPrisonEvent())
		{
			return null;
		}
		foreach (KeyValuePair<string, List<int>> item in Singleton<GDataManager>.Instance.playerData.JiaoQing)
		{
			if (item.Key == "ChouDi")
			{
				continue;
			}
			foreach (int item2 in item.Value)
			{
				NPCData npcData = FunTool.GetNpcData(item2);
				if (CanNpcTriggerRandomPrisonEvent(npcData) && npcData.love >= 40)
				{
					return npcData;
				}
			}
		}
		return null;
	}

	private bool TriggerFirstRandomEvent()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		NPCData nPCData = HandleFirstRandomEvent();
		if (nPCData == null)
		{
			return false;
		}
		if (RandomEventNpcImprison(nPCData))
		{
			playerData.isFirstPrisonRandomEventMode = false;
			playerData.isNormalPrisonRandomEventMode = true;
			int num = (int)(playerData.gameTime / WorldTime.Standard_day) + 1;
			PrisonSettingData prisonSettingData = Singleton<GDataManager>.Instance.prisonSettingData;
			playerData.nextCheckPrisonRandomEventDayNum = num + prisonSettingData.randomEventCD;
			return true;
		}
		return false;
	}

	private void HandleRandomEvent()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		int num = (int)(playerData.gameTime / WorldTime.Standard_day) + 1;
		PrisonSettingData prisonSettingData = Singleton<GDataManager>.Instance.prisonSettingData;
		if (num < playerData.nextCheckPrisonRandomEventDayNum)
		{
			DeBugHelper.Log($"牢狱事件轮询间隔未满足,当前天数:{num},下次轮询天数:{playerData.nextCheckPrisonRandomEventDayNum}", "red");
		}
		else if (CheckRandomEvent())
		{
			playerData.nextCheckPrisonRandomEventDayNum = num + prisonSettingData.randomEventCD;
		}
		else
		{
			playerData.nextCheckPrisonRandomEventDayNum = num + prisonSettingData.randomEventCheckInterval;
		}
	}

	private bool CheckRandomEvent()
	{
		if (!CanPlayerTriggerRandomPrisonEvent())
		{
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (KeyValuePair<string, List<int>> item in Singleton<GDataManager>.Instance.playerData.JiaoQing)
		{
			if (item.Key == "ChouDi")
			{
				continue;
			}
			foreach (int item2 in item.Value)
			{
				hashSet.Add(item2);
			}
		}
		int num = 0;
		foreach (KeyValuePair<int, List<ImprisonInfo>> item3 in ImprisonInfoListDict)
		{
			foreach (ImprisonInfo item4 in item3.Value)
			{
				if (hashSet.Contains(item4.npcId))
				{
					num++;
				}
			}
		}
		PrisonSettingData prisonSettingData = Singleton<GDataManager>.Instance.prisonSettingData;
		if (num >= prisonSettingData.randomEventNumLimit)
		{
			return false;
		}
		foreach (int item5 in hashSet)
		{
			NPCData npcData = FunTool.GetNpcData(item5);
			if (!CanNpcTriggerRandomPrisonEvent(npcData))
			{
				return false;
			}
			bool flag = CheckRandomImprison(item5);
			if (!flag)
			{
				flag = CheckRandomExecuteDeathPenalty(item5);
			}
			if (flag)
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckRandomImprison(int npcId)
	{
		NPCData npcData = FunTool.GetNpcData(npcId);
		float num = (float)npcData.love / (float)Singleton<GDataManager>.Instance.prisonSettingData.relationshipNpcPrisonDenominator;
		if (UnityEngine.Random.Range(0f, 1f) <= num && RandomEventNpcImprison(npcData))
		{
			return true;
		}
		return false;
	}

	private bool RandomEventNpcImprison(NPCData npcData)
	{
		int relationshipNpcPrisonTerm = Singleton<GDataManager>.Instance.prisonSettingData.relationshipNpcPrisonTerm;
		int num = 16000;
		int key = mapToPrisonIdDict[num];
		MapConfig mapConfig = Singleton<GDataManager>.Instance.dicMapConfig[key];
		ImprisonInfo imprisonInfo = NpcImprison(npcData, num, relationshipNpcPrisonTerm, isDeathPenalty: false);
		if (imprisonInfo == null)
		{
			return false;
		}
		string gameTime = TimeUtil.GetGameTime(imprisonInfo.imprisonTimeStamp);
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("NpcImprisonPigeonMsgTitle", npcData.name);
		string textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey("NpcImprisonPigeonMsgContent", mapConfig.地图名称, gameTime);
		PigeonMsgHelper.SendPigeonMsg(PigeonMsg.Type.Default, textByKey, textByKey2, npcData);
		return true;
	}

	private bool CheckRandomExecuteDeathPenalty(int npcId)
	{
		NpcRandomExecutionInfo npcRandomExecutionInfo = Singleton<GDataManager>.Instance.playerData.npcRandomExecutionInfo;
		if (npcRandomExecutionInfo != null && npcRandomExecutionInfo.npcId != 0)
		{
			return false;
		}
		NPCData npcData = FunTool.GetNpcData(npcId);
		float num = (float)npcData.love / (float)Singleton<GDataManager>.Instance.prisonSettingData.relationshipNpcDeathPenaltyDenominator;
		if (UnityEngine.Random.Range(0f, 1f) <= num)
		{
			int num2 = 16000;
			int num3 = mapToPrisonIdDict[num2];
			int imprisonTime = Singleton<GDataManager>.Instance.prisonSettingData.deathPenaltyTime * 12;
			ImprisonInfo imprisonInfo = NpcImprison(npcData, num2, imprisonTime, isDeathPenalty: true);
			if (imprisonInfo == null)
			{
				return false;
			}
			npcRandomExecutionInfo = new NpcRandomExecutionInfo();
			npcRandomExecutionInfo.npcId = npcId;
			npcRandomExecutionInfo.prisonId = num3;
			npcRandomExecutionInfo.cellId = imprisonInfo.cellId;
			WorldTime.GetTime(imprisonInfo.imprisonTimeStamp, out var paramY, out var paramM, out var paramD, out var _);
			npcRandomExecutionInfo.endExecuteTimeStamp = WorldTime.GetGameTimeStamp(paramY, paramM, paramD, 8);
			npcRandomExecutionInfo.mapId = 16000;
			PrisonData prisonData = Singleton<GDataManager>.Instance.prisonDataDict[num3];
			npcRandomExecutionInfo.executionPos = prisonData.executionGroundPos;
			Singleton<GDataManager>.Instance.playerData.npcRandomExecutionInfo = npcRandomExecutionInfo;
			string gameTime = TimeUtil.GetGameTime(imprisonInfo.imprisonTimeStamp);
			MapConfig mapConfig = Singleton<GDataManager>.Instance.dicMapConfig[npcRandomExecutionInfo.mapId];
			string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("NpcExecuteDeathPenaltyPigeonMsgTitle", npcData.name);
			string textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey("NpcExecuteDeathPenaltyPigeonMsgContent", gameTime, mapConfig.地图名称);
			PigeonMsgHelper.SendPigeonMsg(PigeonMsg.Type.Default, textByKey, textByKey2, npcData);
			return true;
		}
		return false;
	}

	public void GetWeaponToNpc(NPCData npcData)
	{
		MyEuipData validWeapon = GetValidWeapon(npcData.m_myWxSkillList, npcData.attribute);
		GEquipData gEquipData = Singleton<GDataManager>.Instance.dicGEquipData[validWeapon.quipId];
		npcData.listEquip[2] = validWeapon;
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("GiveWeaponToNpcTips", npcData.name, gEquipData.道具名);
		UIManager.Instance.ShowGetItemAddToList(null, textByKey, 0L);
	}

	public void EnterExecutionNpcBattle(NPCData npcData, List<NpcEntity> prisonGuardList)
	{
		PrisonSettingData prisonSettingData = Singleton<GDataManager>.Instance.prisonSettingData;
		MonsterTeamData monsterTeam = Singleton<GDataManager>.Instance.dicMonsterTeamData[prisonSettingData.monsterTeamId];
		Singleton<NpcManager>.Instance.tempExAllBattle.Add(npcData.id, npcData);
		List<NPCData> npcList = prisonGuardList.Select((NpcEntity entity) => entity.npcData).ToList();
		Singleton<NpcManager>.Instance.GoToBattleGeDou(monsterTeam, delegate(bool isWin)
		{
			if (isWin)
			{
				string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("ExecutionBattleWinTips");
				UIManager.Instance.ShowGetItemAddToList(null, textByKey, 0L);
				foreach (NpcEntity prisonGuard in prisonGuardList)
				{
					prisonGuard.npcData.Kill();
					prisonGuard.OnDie();
				}
				int playerExecutionBattleVectoryArrest = Singleton<GDataManager>.Instance.prisonSettingData.playerExecutionBattleVectoryArrest;
				GamePlaySingleton<CaptorsManager>.Instance.AddPlayerArrestNum(playerExecutionBattleVectoryArrest);
			}
			else
			{
				npcData.Kill();
				UITip uITip = UIManager.Instance.ShowUI<UITip>();
				string textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey("Tips");
				string textByKey3 = Singleton<LanguageManager>.Instance.GetTextByKey("breakExecutionFailedContent");
				uITip.ShowTip(textByKey2, textByKey3, delegate
				{
					foreach (NpcEntity prisonGuard2 in prisonGuardList)
					{
						Singleton<NpcManager>.Instance.DeleteNpcEntity(prisonGuard2);
					}
					int currMapId = MapManager.Instance.GetCurrMapId();
					GamePlaySingleton<CaptorsManager>.Instance.AddPlayerArrestNum(Singleton<GDataManager>.Instance.prisonSettingData.breakExecutionFailedArrest);
					PlayerImprison(currMapId);
				}, null, hideCancelBtn: true);
			}
		}, jqNpc: false, 0, 0, isNoPartner: false, npcList);
	}
}
