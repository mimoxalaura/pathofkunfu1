using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using IEvent;
using UnityEngine;

public class GymsManager : GamePlaySingleton<GymsManager>
{
	public class GymsNpcEntity
	{
		public NpcEntity npcEntity;

		public GymsStaffData gymsStaffData;

		public GymsStaffType staffType_orignal;

		public int gymsId;

		public GymsNpcEntity(int gymsId, GymsStaffData gymsStaffData, NpcEntity npcEntity)
		{
			this.gymsId = gymsId;
			this.gymsStaffData = gymsStaffData;
			staffType_orignal = gymsStaffData.staffType;
			this.npcEntity = npcEntity;
		}
	}

	public int defierGenerateProb = 30;

	public int defierGenerateFromOldOwnerPro = 50;

	public int defierMaxCountOnWorld = 3;

	public List<GymsNpcEntity> currGymsNpcEntityList;

	private Dictionary<int, (int itemId, int amount)> totalMonthlyIncomeDic = new Dictionary<int, (int, int)>();

	public GymsGlobalData m_gymsGlobalData => Singleton<GDataManager>.Instance.playerData?.m_gymsGlobalData;

	public Dictionary<int, GymsData> GetAllGymsData()
	{
		if (m_gymsGlobalData == null)
		{
			return new Dictionary<int, GymsData>();
		}
		return m_gymsGlobalData.allGymsData;
	}

	public Dictionary<string, GymsStaffData> GetAllDefierDataFromOldOwner()
	{
		return m_gymsGlobalData.allDefierDataFromOldOwner;
	}

	public bool CheckMonthlyIncomeTimeSign(long time)
	{
		int timeAtTime = WorldTime.GetTimeAtTime(time, TimeUnit.Y);
		int timeAtTime2 = WorldTime.GetTimeAtTime(time, TimeUnit.M);
		int timeAtTime3 = WorldTime.GetTimeAtTime(time, TimeUnit.D);
		string text = $"{timeAtTime}_{timeAtTime2}_{timeAtTime3}";
		if (text.Equals(m_gymsGlobalData.lastMonthlyIncomeTimeSign))
		{
			return false;
		}
		m_gymsGlobalData.lastMonthlyIncomeTimeSign = text;
		return true;
	}

	public List<GymsData> GetAllGymsDataListOnMap(int mapId)
	{
		return GetAllGymsData().Values.Where((GymsData d) => d.mapId == mapId).ToList();
	}

	public List<GymsData> GetAllMyOwnGymsDataList()
	{
		return GetAllGymsData().Values.Where((GymsData d) => d.IsMyOwn).ToList();
	}

	public List<GymsData> GetAllHasDefierGymsDataList()
	{
		return GetAllGymsData().Values.Where((GymsData d) => d.GetStaffData(GymsStaffType.Defier) != null).ToList();
	}

	public void ReBindStaffNpcData()
	{
		if (Singleton<GDataManager>.Instance.playerData.m_nPCDataDic == null || Singleton<GDataManager>.Instance.playerData.m_touch == null)
		{
			return;
		}
		foreach (GymsData value2 in GetAllGymsData().Values)
		{
			foreach (GymsStaffData staff in value2.staffList)
			{
				if (Singleton<GDataManager>.Instance.playerData.m_nPCDataDic.TryGetValue(staff.npcData.jiaoQingId, out var value))
				{
					staff.npcData = value;
				}
				else if (Singleton<GDataManager>.Instance.playerData.m_touch.TryGetValue(staff.npcData.jiaoQingId, out value))
				{
					staff.npcData = value;
				}
				if (staff.staffType != GymsStaffType.Guarder)
				{
					staff.UpdateNpcData(value2.id);
				}
			}
		}
		foreach (GymsStaffData value3 in GetAllDefierDataFromOldOwner().Values)
		{
			if (value3.staffType != GymsStaffType.DefierWaiting)
			{
				value3.staffType = GymsStaffType.DefierWaiting;
				value3.UpdateNpcData();
			}
		}
	}

	public GymsData GetGymsDataByNpcData(NPCData npcdata)
	{
		foreach (GymsData value in GetAllGymsData().Values)
		{
			foreach (GymsStaffData staff in value.staffList)
			{
				if (staff.npcData.jiaoQingId == npcdata.jiaoQingId)
				{
					return value;
				}
			}
		}
		return null;
	}

	public GymsStaffData GetGymsStaffDataByNpcData(NPCData npcdata)
	{
		foreach (GymsData value in GetAllGymsData().Values)
		{
			foreach (GymsStaffData staff in value.staffList)
			{
				if (staff.npcData.jiaoQingId == npcdata.jiaoQingId)
				{
					return staff;
				}
			}
		}
		return null;
	}

	public NPCData GetGymsStaffNpcDataByNpcId(int id)
	{
		foreach (GymsData value in GetAllGymsData().Values)
		{
			foreach (GymsStaffData staff in value.staffList)
			{
				if (staff.npcData.jiaoQingId == id)
				{
					return staff.npcData;
				}
			}
		}
		foreach (GymsStaffData value2 in GetAllDefierDataFromOldOwner().Values)
		{
			if (value2.npcData.jiaoQingId == id)
			{
				return value2.npcData;
			}
		}
		return null;
	}

	public bool CanNpcDataOnGymsTouch(NPCData npcdata)
	{
		return true;
	}

	public bool IsMyOwnGyms(int id)
	{
		if (!GetAllGymsData().TryGetValue(id, out var value))
		{
			Debug.LogError($"武馆不存在id: {id}");
			return false;
		}
		return value.IsMyOwn;
	}

	public List<int> GetGymsShopItemIds(int id)
	{
		if (!GetAllGymsData().TryGetValue(id, out var value))
		{
			Debug.LogError($"武馆不存在id: {id}");
			return new List<int>();
		}
		return value.shopItemIds ?? new List<int>();
	}

	public bool IsShopItemSellOnGyms(int shopItemId)
	{
		foreach (GymsData value in GetAllGymsData().Values)
		{
			if (value.shopItemIds.Contains(shopItemId))
			{
				return true;
			}
		}
		return false;
	}

	public void DoGymsBattle(NPCData npcData, int staffTypeParam, Action<bool> callback)
	{
		GymsStaffData battleNpcData = GetGymsDataByNpcData(npcData)?.GetStaffData((GymsStaffType)staffTypeParam);
		if (battleNpcData == null)
		{
			Debug.LogError($"武馆开启战斗失败 step: {staffTypeParam}");
			callback?.Invoke(obj: false);
			return;
		}
		string currName = battleNpcData.npcData.name;
		battleNpcData.npcData.name = battleNpcData.npcData.GetOriginName();
		Singleton<NpcManager>.Instance.GoToBattleGeDouNPC(battleNpcData.npcData, jqNpc: false, delegate(bool state)
		{
			battleNpcData.npcData.name = currName;
			callback?.Invoke(state);
		}, isDropGear: false, 1037, isNoPartner: true);
	}

	public void DoGymsOwn(NPCData npcData)
	{
		GymsData gymsDataByNpcData = GetGymsDataByNpcData(npcData);
		if (gymsDataByNpcData != null)
		{
			GymsStaffData staffData = gymsDataByNpcData.GetStaffData(GymsStaffType.Owner);
			GetAllDefierDataFromOldOwner()[staffData.guid] = staffData.Owner2DefierWaiting(gymsDataByNpcData.id);
			staffData.npcData.AddJiaoQing("ChouDi", 1);
			if (staffData.npcData.love > -30)
			{
				staffData.npcData.PlayerLove(-30 - staffData.npcData.love);
			}
			gymsDataByNpcData.SetStaffData(GymsStaffType.Defier);
			gymsDataByNpcData.SetStaffData(GymsStaffType.Owner);
			gymsDataByNpcData.defierOwnTime = 0L;
			gymsDataByNpcData.defierGenerateCDEndTime = GymsConfig.GetDefierGenerateNextCDEndTIme(isFirstTime: true);
			UpdateGymsAllNpcEntity(gymsDataByNpcData);
			string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("Gyms_GymsOwn", GymsConfig.GetGymsName(gymsDataByNpcData.id));
			UIManager.Instance.ShowGetItemAddToList(null, textByKey, 0L);
			StartCoroutine(ShowGymsOwnPopBoxTip(gymsDataByNpcData));
		}
	}

	private IEnumerator ShowGymsOwnPopBoxTip(GymsData gymsData)
	{
		while (GameManager.Instance.IsOnTalk)
		{
			yield return null;
		}
		UIManager.Instance.ShowUI<UITip>().ShowTip(Singleton<LanguageManager>.Instance.GetTextByKey("Gyms_GymsOwnTipTile"), Singleton<LanguageManager>.Instance.GetTextByKey("Gyms_GymsOwnTipContent", GymsConfig.GetGymsName(gymsData.id)), onOk, null, hideCancelBtn: true);
		void onOk()
		{
			UIManager.Instance.ShowUI<UITip>().ShowTip(Singleton<LanguageManager>.Instance.GetTextByKey("Gyms_GymsOwnTipTile_GuardSet"), Singleton<LanguageManager>.Instance.GetTextByKey("Gyms_GymsOwnTipContent_GuardSett", GymsConfig.GetGymsName(gymsData.id)), delegate
			{
				StartGymsGuardSetTalk(gymsData);
			}, null);
		}
	}

	public void GymsKeep(NPCData npcData)
	{
		GymsData gymsDataByNpcData = GetGymsDataByNpcData(npcData);
		if (gymsDataByNpcData != null)
		{
			GymsStaffData staffData = gymsDataByNpcData.GetStaffData(GymsStaffType.Defier);
			GetAllDefierDataFromOldOwner()[staffData.guid] = staffData;
			gymsDataByNpcData.SetStaffData(GymsStaffType.Defier);
			gymsDataByNpcData.defierOwnTime = 0L;
			UpdateGymsNpcEntity(gymsDataByNpcData, GymsStaffType.Defier);
			string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("Gyms_GymsKeep", GymsConfig.GetGymsName(gymsDataByNpcData.id));
			UIManager.Instance.ShowGetItemAddToList(null, textByKey, 0L);
		}
	}

	public void DoGymsLose(NPCData npcData)
	{
		GymsData gymsDataByNpcData = GetGymsDataByNpcData(npcData);
		DoGymsLose(gymsDataByNpcData);
	}

	public void DoGymsLose(GymsData gymsData)
	{
		if (gymsData != null)
		{
			GymsStaffData staffData = gymsData.GetStaffData(GymsStaffType.Defier);
			if (staffData == null)
			{
				Debug.LogError("武馆没有挑战者");
				return;
			}
			gymsData.SetStaffData(GymsStaffType.Owner, staffData.Defier2Owner(gymsData.id));
			gymsData.defierOwnTime = 0L;
			UpdateGymsNpcEntity(gymsData, GymsStaffType.Defier);
			UpdateGymsAllNpcEntity(gymsData);
			string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("Gyms_GymsLose", GymsConfig.GetGymsName(gymsData.id));
			UIManager.Instance.ShowGetItemAddToList(null, textByKey, 0L);
		}
	}

	public void StartGymsGuardSetTalk(GymsData gymsData)
	{
		GymsStaffData staffData = gymsData.GetStaffData(GymsStaffType.PupilBig);
		if (staffData != null)
		{
			int gymsJobDialogId = GymsConfig.GetGymsJobDialogId(gymsData.id, staffData.staffType);
			UIMain uI = UIManager.Instance.GetUI<UIMain>();
			if (!uI.GetIsTalkIng())
			{
				uI.m_npcTalk.SetUiData(staffData.npcData, staffData.npcData.entity);
				uI.m_npcTalk.ShowNpcDialog(gymsJobDialogId, isBackDialog: false);
			}
		}
	}

	public void DoGymsGuardSet(GymsData gymsData, NPCData npcData)
	{
		GymsStaffData staffData = gymsData.GetStaffData(GymsStaffType.Guarder);
		if (staffData != null)
		{
			DoGymsGuardRemove(staffData.npcData);
		}
		gymsData.SetGuarder(npcData);
		Singleton<PlayerDataManager>.Instance.PlayerTeamChange(npcData.id, inTeam: false, npcData, null, isJqInTeam: false, donotChangeLove: true);
		GamePlaySingleton<NpcFollowManager>.Instance.SetNpcFollowRole(npcData, follow: false);
		npcData.StopAction(finish: false);
		UpdateGymsNpcEntity(gymsData, GymsStaffType.Guarder);
		UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("Gyms_GuardSetTip", npcData.GetOriginName(), MapManager.GetMapName(gymsData.mapId), GymsConfig.GetGymsName(gymsData.id)).Replace("\n", string.Empty), 0L);
	}

	public bool DoGymsGuardRemove(NPCData npcData)
	{
		GymsData gymsDataByNpcData = GetGymsDataByNpcData(npcData);
		if (gymsDataByNpcData == null)
		{
			return false;
		}
		GymsStaffData staffData = gymsDataByNpcData.GetStaffData(GymsStaffType.Guarder);
		if (staffData == null || staffData.npcData.jiaoQingId != npcData.jiaoQingId)
		{
			return false;
		}
		gymsDataByNpcData.SetGuarder(null);
		npcData.name = npcData.name.Replace(GymsConfig.GetGymsStaffExtrName(GymsStaffType.Guarder, gymsDataByNpcData.id), string.Empty);
		npcData.dialogTsID = 0;
		UpdateGymsNpcEntity(gymsDataByNpcData, GymsStaffType.Guarder);
		if (!npcData.IsAlive())
		{
			UIManager.Instance.ShowUI<UITip>().ShowTip(Singleton<LanguageManager>.Instance.GetTextByKey("Gyms_GuardRemoveTipTile_Die"), Singleton<LanguageManager>.Instance.GetTextByKey("Gyms_GuardRemoveTipContent_Die", npcData.GetOriginName(), MapManager.GetMapName(gymsDataByNpcData.mapId), GymsConfig.GetGymsName(gymsDataByNpcData.id)), null, null, hideCancelBtn: true);
		}
		else if (npcData.IsServant() || npcData.love >= 10)
		{
			Singleton<PlayerDataManager>.Instance.PlayerTeamChange(npcData.id, inTeam: true, npcData, null, isJqInTeam: true, donotChangeLove: false, isGymsGuarder: true);
		}
		else
		{
			UIManager.Instance.ShowUI<UITip>().ShowTip(Singleton<LanguageManager>.Instance.GetTextByKey("Gyms_GuardRemoveTipTile_LowLove"), Singleton<LanguageManager>.Instance.GetTextByKey("Gyms_GuardRemoveTipContent_LowLove", npcData.GetOriginName(), MapManager.GetMapName(gymsDataByNpcData.mapId), GymsConfig.GetGymsName(gymsDataByNpcData.id)), null, null, hideCancelBtn: true);
		}
		return true;
	}

	[ContextMenu("重新生成武馆数据（测试）", false)]
	private void ReGenerateAllGymsData()
	{
	}

	[ContextMenu("刷新武馆人员实体（测试）", false)]
	private void RefreshAllGymsNpcEntity()
	{
		int currMapId = MapManager.Instance.GetCurrMapId();
		foreach (GymsData item in GetAllGymsDataListOnMap(currMapId))
		{
			if (!UpdateGymsAllNpcEntity(item))
			{
				Debug.LogError($"武馆没有需要更新的实体 id:{item.id}");
			}
		}
	}

	[ContextMenu("拥有当前武馆（测试）", false)]
	private void TestOwnGyms()
	{
		NPCData npcData = UIManager.Instance.GetUI<UIMain>().m_npcTalk.GetNpcData();
		if (npcData != null)
		{
			DoGymsOwn(npcData);
		}
	}

	[ContextMenu("检查武馆人员id（测试）", false)]
	private void TestGymsStaffNpcId()
	{
		foreach (GymsData value in GetAllGymsData().Values)
		{
			foreach (GymsStaffData staff in value.staffList)
			{
				LogTool.lsm_log((object)$"{value.mapId}-{GymsConfig.GetGymsName(value.id)} 的 {staff.staffType}的id: {staff.npcData.jiaoQingId}");
			}
		}
		foreach (GymsStaffData value2 in GetAllDefierDataFromOldOwner().Values)
		{
			LogTool.lsm_log((object)$"挑战者池子{value2.staffType}的id: {value2.npcData.jiaoQingId}");
		}
	}

	[ContextMenu("刷新武馆配置（测试）", false)]
	private void RefreshAllGymsConfig()
	{
		GymsConfig.ReLoadAllConf();
		InitConfParamas();
	}

	public IEnumerator GenerateAllGymsData()
	{
		yield return Singleton<GymsDataGenerator>.Instance.GenerateAllGymsData();
	}

	public void UpdateAllGymsNpcEntity()
	{
		currGymsNpcEntityList = currGymsNpcEntityList ?? new List<GymsNpcEntity>();
		foreach (GymsNpcEntity currGymsNpcEntity in currGymsNpcEntityList)
		{
			Singleton<NpcManager>.Instance.DeleteNpcEntity(currGymsNpcEntity.npcEntity);
		}
		currGymsNpcEntityList.Clear();
		int currMapId = MapManager.Instance.GetCurrMapId();
		foreach (GymsData item in GetAllGymsDataListOnMap(currMapId))
		{
			if (!UpdateGymsAllNpcEntity(item))
			{
				Debug.LogError($"武馆没有可展示的实体 id:{item.id}");
			}
		}
	}

	public bool UpdateGymsNpcEntity(GymsData gymsData, GymsStaffType staffType)
	{
		if (MapManager.Instance.GetCurrMapId() != gymsData.mapId)
		{
			return false;
		}
		GymsNpcEntity gymsNpcEntity = currGymsNpcEntityList.FirstOrDefault((GymsNpcEntity d) => d.gymsId == gymsData.id && d.staffType_orignal == staffType);
		GymsStaffData staffData = gymsData.GetStaffData(staffType);
		bool flag = gymsData.NeedShowGymsStaffNpcEntity(staffType);
		if (gymsNpcEntity != null)
		{
			if (flag && gymsNpcEntity.gymsStaffData == staffData)
			{
				gymsNpcEntity.gymsStaffData?.UpdateNpcData(gymsData.id);
				return false;
			}
			Singleton<NpcManager>.Instance.DeleteNpcEntity(gymsNpcEntity.npcEntity);
			currGymsNpcEntityList.Remove(gymsNpcEntity);
		}
		if (staffData != null)
		{
			if ((bool)staffData.npcData.entity)
			{
				Singleton<NpcManager>.Instance.DeleteNpcEntity(staffData.npcData.entity);
			}
			if (!flag)
			{
				return false;
			}
			staffData.UpdateNpcData(gymsData.id);
			GymsNpcEntity gymsNpcEntity2 = MakeGymsNpcEntity(gymsData, staffData);
			if (gymsNpcEntity2 == null)
			{
				return false;
			}
			currGymsNpcEntityList.Add(gymsNpcEntity2);
			return true;
		}
		return false;
	}

	public bool UpdateGymsAllNpcEntity(GymsData gymsData)
	{
		bool result = false;
		foreach (GymsStaffType value in Enum.GetValues(typeof(GymsStaffType)))
		{
			if (UpdateGymsNpcEntity(gymsData, value))
			{
				result = true;
			}
		}
		return result;
	}

	public GymsNpcEntity MakeGymsNpcEntity(GymsData gymsData, GymsStaffData staffData)
	{
		NPCData npcData = staffData.npcData;
		MakeNpcData data = new MakeNpcData
		{
			MyData = npcData,
			targetTran = MapManager.Instance.tran_npcRoot,
			point = GymsConfig.GetGymsStaffPoint(gymsData.id, staffData.staffType),
			myDirection = MyDirection.Down,
			mapId = gymsData.mapId,
			npcId_createType = "gyms_" + npcData.id,
			touchId = npcData.id
		};
		NpcEntity npcEntity = Singleton<NpcManager>.Instance.MakeNpcEntity(data);
		if (null == npcEntity)
		{
			return null;
		}
		return new GymsNpcEntity(gymsData.id, staffData, npcEntity);
	}

	private void OnEnable()
	{
		StartCoroutine(InitConfParamas());
		Singleton<GymsDataGenerator>.Instance.CheckNewGymsGen();
		EventSystem.Bind<int, int, int>(EventName.OnEndLoadMap, OnEnterMap);
		EventSystem.Bind<int>(EventName.WorldTimeM, OnWorldTimeMonthUpdate);
		EventSystem.Bind<int>(EventName.WorldTimeD, OnWorldTimeDayUpdate);
		EventSystem.Bind<int>(EventName.WorldTimeS, OnWorldTimeHourUpdate);
	}

	private void OnDisable()
	{
		EventSystem.UnBind<int, int, int>(EventName.OnEndLoadMap, OnEnterMap);
		EventSystem.UnBind<int>(EventName.WorldTimeM, OnWorldTimeMonthUpdate);
		EventSystem.UnBind<int>(EventName.WorldTimeD, OnWorldTimeDayUpdate);
		EventSystem.UnBind<int>(EventName.WorldTimeS, OnWorldTimeHourUpdate);
	}

	private IEnumerator InitConfParamas()
	{
		while (Singleton<GDataManager>.Instance.dicGymsGlobal == null)
		{
			yield return null;
		}
		defierGenerateProb = GymsConfig.gymsGlobalConfDic.DefierGenerateProb;
		defierGenerateFromOldOwnerPro = GymsConfig.gymsGlobalConfDic.DefierGenerateFromOldOwnerPro;
		defierMaxCountOnWorld = GymsConfig.gymsGlobalConfDic.DefierMaxCountOnWorld;
	}

	public void OnEnterMap(int mapId, int x, int y)
	{
		UpdateAllGymsNpcEntity();
	}

	public void OnWorldTimeMonthUpdate(int delta)
	{
	}

	public void OnWorldTimeDayUpdate(int day)
	{
		for (int i = 0; i < day; i++)
		{
			long gameTime = Singleton<GDataManager>.Instance.playerData.gameTime - (day - i - 1) * WorldTime.Standard_day;
			CheckGymsDefierWillGenerate(gameTime);
		}
	}

	public void OnWorldTimeHourUpdate(int shour)
	{
		CheckGymsLose();
		CheckGymsDefierGenerate();
		totalMonthlyIncomeDic.Clear();
		for (int i = 0; i < shour; i++)
		{
			long time = Singleton<GDataManager>.Instance.playerData.gameTime - (shour - i - 1) * 120;
			if (WorldTime.GetTimeAtTime(time, TimeUnit.S) == 10)
			{
				TakeAllGymsMonthlyIncome(time);
			}
		}
		DoTakeAllGymsMonthlyIncomeResult();
	}

	public void TakeAllGymsMonthlyIncome(long time)
	{
		if (!CheckMonthlyIncomeTimeSign(time))
		{
			return;
		}
		foreach (GymsData allMyOwnGymsData in GetAllMyOwnGymsDataList())
		{
			(int, int) monthlyIncome = allMyOwnGymsData.monthlyIncome;
			allMyOwnGymsData.monthlyIncome = GymsConfig.GetGymsMonthlyIncome(allMyOwnGymsData.id);
			if (totalMonthlyIncomeDic.TryGetValue(allMyOwnGymsData.id, out (int, int) value))
			{
				totalMonthlyIncomeDic[allMyOwnGymsData.id] = (value.Item1, value.Item2 + monthlyIncome.Item2);
			}
			else
			{
				totalMonthlyIncomeDic.Add(allMyOwnGymsData.id, monthlyIncome);
			}
		}
	}

	private void DoTakeAllGymsMonthlyIncomeResult()
	{
		foreach (KeyValuePair<int, (int, int)> item in totalMonthlyIncomeDic)
		{
			string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("Gyms_MonthlyIncomeMsgContent", GymsConfig.GetGymsName(item.Key));
			UIManager.Instance.ShowGetItemAddToList(null, textByKey, 0L);
			Singleton<GDataManager>.Instance.playerData.AddItem(item.Value.Item1, item.Value.Item2);
		}
	}

	public bool CheckGymsDefierWillGenerate(long gameTime)
	{
		if (m_gymsGlobalData.nextDefierGenerateTime != 0L)
		{
			return false;
		}
		if (m_gymsGlobalData.defierGenerateCDEndTime > gameTime + WorldTime.Standard_day)
		{
			return false;
		}
		if (GetAllHasDefierGymsDataList().Count >= defierMaxCountOnWorld)
		{
			return false;
		}
		if (!FunTool.Prob(defierGenerateProb))
		{
			return false;
		}
		GymsData randomItemInCollection = FunTool.GetRandomItemInCollection(GetAllMyOwnGymsDataList(), (GymsData d) => d.GetStaffData(GymsStaffType.Defier) == null && d.defierGenerateCDEndTime <= gameTime);
		if (randomItemInCollection == null)
		{
			return false;
		}
		long num = (long)Mathf.Max(gameTime, m_gymsGlobalData.defierGenerateCDEndTime);
		m_gymsGlobalData.nextDefierGenerateTime = num + GymsConfig.GetDefierGenerateRandomDelay();
		m_gymsGlobalData.nextDefierGenerateGymsId = randomItemInCollection.id;
		LogTool.lsm_log((object)$"决定生成一个武馆挑战者,武馆id: {randomItemInCollection.id}, 延迟时间： {m_gymsGlobalData.nextDefierGenerateTime - num}");
		return true;
	}

	public bool CheckGymsDefierGenerate()
	{
		if (m_gymsGlobalData.nextDefierGenerateTime == 0L)
		{
			return false;
		}
		if (m_gymsGlobalData.nextDefierGenerateTime > Singleton<GDataManager>.Instance.playerData.gameTime)
		{
			return false;
		}
		if (!GetAllGymsData().TryGetValue(m_gymsGlobalData.nextDefierGenerateGymsId, out var value))
		{
			return false;
		}
		m_gymsGlobalData.nextDefierGenerateTime = 0L;
		m_gymsGlobalData.nextDefierGenerateGymsId = 0;
		m_gymsGlobalData.defierGenerateCDEndTime = GymsConfig.GetDefierGenerateNextCDEndTIme();
		return value.GenerateDifier();
	}

	public void CheckGymsLose()
	{
		foreach (GymsData allHasDefierGymsData in GetAllHasDefierGymsDataList())
		{
			if (allHasDefierGymsData.defierOwnTime != 0L && allHasDefierGymsData.defierOwnTime <= Singleton<GDataManager>.Instance.playerData.gameTime)
			{
				DoGymsLose(allHasDefierGymsData);
				string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("Gyms_GymsLose_ByTimeOutMsgTitle");
				string textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey("Gyms_GymsLose_ByTimeOutMsgContent", GymsConfig.GetGymsName(allHasDefierGymsData.id));
				PigeonMsgHelper.SendPigeonMsg(PigeonMsg.Type.Default, textByKey, textByKey2, allHasDefierGymsData.GetStaffData(GymsStaffType.Owner).npcData);
			}
		}
	}
}
