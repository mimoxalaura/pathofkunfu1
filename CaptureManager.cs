using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using GProject;
using IEvent;
using Manager;
using UnityEngine;

public class CaptureManager : GamePlaySingleton<CaptureManager>
{
	private long currFeedTotal;

	private bool feedLack;

	private bool feedHasDie;

	public PlayerData m_playerData => Singleton<GDataManager>.Instance.playerData;

	public int MaxCaptureOnBag => m_playerData.attribute * 2 + 3;

	public int CurrCaptureOnBag => GetAllCaptureOnState(CaptureState.OnBag).Count;

	public bool CaptureOnBagLimited => CurrCaptureOnBag >= MaxCaptureOnBag;

	public CaptureGlobalData m_captureGlobalData => m_playerData.m_captureGlobalData;

	public Dictionary<int, CaptureData> GetAllCaptureData()
	{
		return m_captureGlobalData.allCaptureData;
	}

	public List<CaptureData> GetAllCaptureOnState(CaptureState captureState, Func<CaptureData, bool> checkFunc = null)
	{
		List<CaptureData> list = new List<CaptureData>();
		foreach (CaptureData value in GetAllCaptureData().Values)
		{
			if (value.captureState == captureState && (checkFunc == null || checkFunc(value)))
			{
				list.Add(value);
			}
		}
		return list;
	}

	public CaptureData GetCapture(NPCData npcData)
	{
		GetAllCaptureData().TryGetValue(npcData.jiaoQingId, out var value);
		return value;
	}

	public CaptureData CreateCapture(NPCData npcData, CaptureState captureState)
	{
		if (!npcData.IsJuQing() && Singleton<NpcDataManager>.Instance.GetJiaoQingableById(npcData.id) == null)
		{
			Singleton<NpcDataManager>.Instance.AddNpcData(npcData);
		}
		CaptureData result = new CaptureData
		{
			npcId = npcData.jiaoQingId,
			mapId = 0,
			captureState = captureState
		};
		if (GetAllCaptureData().ContainsKey(npcData.jiaoQingId))
		{
			Debug.LogError("俘获数据异常");
			return null;
		}
		npcData.StopAction(finish: false);
		npcData.dialogName = string.Empty;
		npcData.animationName = string.Empty;
		npcData.kidnapState = (int)captureState;
		npcData.birthplace = 0;
		if (!npcData.IsFollowRole())
		{
			if (npcData.IsJuQing())
			{
				Singleton<NpcManager>.Instance.DeleteNpcEntityAtName("jq_" + npcData.touchId);
			}
			else
			{
				Singleton<NpcManager>.Instance.DeleteNpcEntityAtName("sj_" + npcData.id);
			}
		}
		return result;
	}

	public CaptureData AddCapture(NPCData npcData, CaptureState captureState)
	{
		if (GetCapture(npcData) != null)
		{
			Debug.LogError("AddCapture error,already have");
			return null;
		}
		CaptureData captureData = CreateCapture(npcData, captureState);
		GetAllCaptureData().Add(npcData.jiaoQingId, captureData);
		return captureData;
	}

	public CaptureData RemoveCapture(NPCData npcData)
	{
		GetAllCaptureData().Remove(npcData.jiaoQingId, out var value);
		return value;
	}

	public CaptureData SetToBag(NPCData npcData)
	{
		if (GetAllCaptureOnState(CaptureState.OnBag).Count >= MaxCaptureOnBag)
		{
			Debug.LogError("SetToBag error,already MaxCaptureOnBag");
			return null;
		}
		npcData.MarkJuQingPos();
		CaptureData captureData = AddCapture(npcData, CaptureState.OnBag);
		if (captureData != null)
		{
			RemoveCaptureBagItem(npcData.jiaoQingId);
			AddCaptureBagItem(npcData);
		}
		if (npcData.entity != null && npcData.entity.targetCaptorsData != null)
		{
			Singleton<NpcManager>.Instance.DeleteNpcEntity(npcData.entity);
		}
		return captureData;
	}

	public void SetToCaptivity(NPCData npcData, int mapId)
	{
		int captivityId = CaptureConfig.GetCurrCaptivityId();
		if (GetAllCaptureOnState(CaptureState.OnCaptivity, (CaptureData data) => data.captivityId == captivityId).Count < CaptureConfig.GetCaptivityMaxCapture(captivityId))
		{
			RemoveCaptureBagItem(npcData.jiaoQingId);
			CaptureData capture = GetCapture(npcData);
			if (capture == null || capture.captureState == CaptureState.OnCaptivity)
			{
				Debug.LogError("SetToCaptivity error,not capture or already OnCaptivity");
				return;
			}
			capture.captureState = CaptureState.OnCaptivity;
			capture.mapId = mapId;
			capture.captivityId = captivityId;
			npcData.kidnapState = 2;
			npcData.SetPoint(CaptureConfig.GetInPointOnCaptivity(captivityId), mapId, warpEntity: true);
		}
	}

	public void SetToCaptivity(int npcId)
	{
		NPCData npcData = FunTool.GetNpcData(npcId);
		if (npcData == null)
		{
			Debug.LogError("SetToCaptivity error,not npcData");
			return;
		}
		int currMapId = MapManager.Instance.GetCurrMapId();
		SetToCaptivity(npcData, currMapId);
	}

	public bool PutAllOnBagToCaptivity()
	{
		List<CaptureData> allCaptureOnState = GetAllCaptureOnState(CaptureState.OnBag);
		if (allCaptureOnState.Count == 0)
		{
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("Capture_BagEmptyTip"), 0L);
			return false;
		}
		int captivityId = CaptureConfig.GetCurrCaptivityId();
		List<CaptureData> allCaptureOnState2 = GetAllCaptureOnState(CaptureState.OnCaptivity, (CaptureData data) => data.captivityId == captivityId);
		int captivityMaxCapture = CaptureConfig.GetCaptivityMaxCapture(captivityId);
		if (allCaptureOnState2.Count + allCaptureOnState.Count > captivityMaxCapture)
		{
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("Capture_CaptivityFullTip"), 0L);
			if (allCaptureOnState2.Count >= captivityMaxCapture)
			{
				return false;
			}
		}
		foreach (CaptureData item in allCaptureOnState)
		{
			SetToCaptivity(item.npcId);
		}
		UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("Capture_CaptivitySuccTip"), 0L);
		EventSystem.Fire(EventName.OnUpDataTouch);
		return true;
	}

	public NpcEntity SetToFree(NPCData npcData, int mapId, bool isGymsGuarder = false)
	{
		CaptureData capture = GetCapture(npcData);
		if (capture == null || capture.captureState == CaptureState.OnFree)
		{
			Debug.LogError("SetToFree error,not capture or already OnFree");
			return null;
		}
		Point point = MapManager.Instance.Player.currentPoint;
		if (capture.captivityId != 0)
		{
			point = CaptureConfig.GetOutPointOnCaptivity(capture.captivityId);
		}
		if (isGymsGuarder)
		{
			point = npcData.point;
		}
		npcData.kidnapState = 0;
		npcData.dialogID = 0;
		npcData.SetPoint(point, mapId);
		NpcEntity npcEntity = Singleton<NpcManager>.Instance.GetNpcEntity(npcData);
		if (null == npcEntity)
		{
			MakeNpcData data = new MakeNpcData
			{
				MyData = npcData,
				targetTran = MapManager.Instance.tran_npcRoot,
				point = npcData.point,
				myDirection = MyDirection.Down,
				npcId_createType = (npcData.IsJuQing() ? ("jq_" + npcData.touchId) : ("sj_" + npcData.id)),
				mapId = npcData.birthplace,
				touchId = npcData.touchId,
				jqNpc = npcData.IsJuQing()
			};
			Singleton<NpcManager>.Instance.MakeNpcEntity(data, npcData.IsSuiJi());
		}
		else if (capture.captivityId != 0 && npcData.IsAlive())
		{
			DoNpcEntityLeaveCaptivity(npcEntity);
		}
		RemoveCapture(npcData);
		return npcEntity;
	}

	public void SetToFreeFromBag(NPCData npcData)
	{
		SetToFree(npcData, MapManager.Instance.GetCurrMapId());
		RemoveCaptureBagItem(npcData.jiaoQingId);
		if (npcData.IsJuQing())
		{
			npcData.LeavePlayerTeam(isJq: true);
		}
	}

	public void SetToFreeFromCaptivity(NPCData npcData)
	{
		int birthplace = npcData.birthplace;
		SetToFree(npcData, birthplace);
		if (npcData.IsJuQing())
		{
			npcData.LeavePlayerTeam(isJq: true);
		}
	}

	public void SetServantToImprison(NPCData npcData)
	{
		CaptureData capture = GetCapture(npcData);
		Singleton<PlayerDataManager>.Instance.PlayerTeamChange(npcData.id, inTeam: false, npcData, null, isJqInTeam: false, donotChangeLove: true);
		RemoveServantDeedItem(npcData.jiaoQingId);
		if (capture != null)
		{
			capture.captureState = CaptureState.Imprison;
		}
	}

	public void SetToFreeFromServant(NPCData npcData)
	{
		CaptureData capture = GetCapture(npcData);
		bool flag = !npcData.IsPartner();
		if (!flag)
		{
			Singleton<PlayerDataManager>.Instance.PlayerTeamChange(npcData.id, inTeam: false, npcData, null, npcData.IsJuQing(), donotChangeLove: true);
		}
		int currMapId = MapManager.Instance.GetCurrMapId();
		if (capture == null)
		{
			npcData.kidnapState = 0;
			npcData.dialogID = 0;
			npcData.birthplace = MapManager.Instance.GetCurrMapId();
		}
		else
		{
			SetToFree(npcData, currMapId, flag);
			if (!capture.isChouDiBefore)
			{
				npcData.PlayerLove(30);
			}
		}
		RemoveServantDeedItem(npcData.jiaoQingId);
		EventSystem.Fire(EventName.ReleaseServant, npcData);
	}

	public void SetToServant(NPCData npcData, bool showTip = true)
	{
		CaptureData captureData = GetCapture(npcData);
		if (captureData != null && captureData.captureState == CaptureState.OnServant)
		{
			Debug.LogError("SetToServant error,already OnServant");
			return;
		}
		int num = 0;
		if (captureData != null)
		{
			num = captureData.captivityId;
			captureData.captureState = CaptureState.OnServant;
			captureData.mapId = 0;
			captureData.captivityId = 0;
		}
		else
		{
			captureData = AddCapture(npcData, CaptureState.OnServant);
		}
		if (npcData.IsCaptureOnGang())
		{
			GamePlaySingleton<GangManager>.Instance.GetGangById(npcData.gangCaptivity).ReleaseCaptivityMember(npcData);
		}
		npcData.MarkJuQingPos();
		npcData.birthplace = 0;
		npcData.kidnapState = 3;
		if (npcData.IsJiaoQing(m_playerData, JiaoQinType.ChouDi))
		{
			npcData.RemoveJiaoQing(JiaoQinType.ChouDi, 1);
			m_playerData.RemoveJiaoQing(JiaoQinType.ChouDi, npcData.jiaoQingId);
			captureData.isChouDiBefore = true;
		}
		Singleton<PlayerDataManager>.Instance.PlayerTeamChange(npcData.id, inTeam: true, npcData);
		if (npcData.entity != null && num != 0)
		{
			DoNpcEntityLeaveCaptivity(npcData.entity, num, LeaveMap: false);
		}
		if (npcData.love < 0)
		{
			npcData.PlayerLove(-npcData.love);
		}
		AddServantDeedItem(npcData);
		if (showTip)
		{
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("Capture_GetNewServantTip"), 0L);
		}
		EventSystem.Fire(EventName.OnUpDataTouch);
	}

	public void NewServant(NPCData npcData, bool showTip = false)
	{
		AddCapture(npcData, CaptureState.OnServant);
		Singleton<PlayerDataManager>.Instance.PlayerTeamChange(npcData.id, inTeam: true, npcData);
		if (showTip)
		{
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("Capture_GetNewServantTip"), 0L);
		}
	}

	public void DelServant(NPCData npcData)
	{
		Singleton<PlayerDataManager>.Instance.PlayerTeamChange(npcData.id, inTeam: false, npcData);
		Singleton<NpcManager>.Instance.DeleteNpcEntity(npcData);
		RemoveCapture(npcData);
		RemoveServantDeedItem(npcData.jiaoQingId);
		EventSystem.Fire(EventName.ReleaseServant, npcData);
	}

	public void DoNpcEntityLeaveCaptivity(NpcEntity entity)
	{
		CaptureData capture = GetCapture(entity.npcData);
		if (capture != null && capture.captivityId != 0)
		{
			DoNpcEntityLeaveCaptivity(entity, capture.captivityId);
		}
	}

	public void DoNpcEntityLeaveCaptivity(NpcEntity entity, int captivityId, bool LeaveMap = true)
	{
		if (!Singleton<GDataManager>.Instance.dicBackRoom.TryGetValue(captivityId, out var value))
		{
			Debug.LogError($"地牢配置获取失败{captivityId}, {entity.GetPoint().X},{entity.GetPoint().Y}");
		}
		else
		{
			StartCoroutine(_DoNpcEntityLeaveCaptivity(entity, value, LeaveMap));
		}
	}

	private IEnumerator _DoNpcEntityLeaveCaptivity(NpcEntity entity, BackroomData backRoom, bool LeaveMap = true)
	{
		if (LeaveMap)
		{
			entity.MoveTo(backRoom.mapID, FunTool.GetPoint(backRoom.mapPoint), NpcMoveType.Run);
		}
		else
		{
			entity.MoveTo(backRoom.id, FunTool.GetPoint(backRoom.touchPoint), NpcMoveType.Run);
		}
		Singleton<PlayerDataManager>.Instance.SetMapFrontImageShow(backRoom.id, backRoom.close, show: false);
		Singleton<PlayerDataManager>.Instance.SetMapFrontImageShow(backRoom.id, backRoom.open, show: false);
		while (UIManager.Instance.HaveOpenOtherUI())
		{
			yield return null;
		}
		yield return new WaitForSeconds(1f);
		Singleton<PlayerDataManager>.Instance.SetMapFrontImageShow(backRoom.id, backRoom.close, show: true);
		Singleton<PlayerDataManager>.Instance.SetMapFrontImageShow(backRoom.id, backRoom.open, show: true);
		yield return new WaitForSeconds(1f);
		EventSystem.Fire(EventName.OnUpDataTouch);
	}

	public void AddCaptureBagItem(NPCData npcData)
	{
		Dictionary<string, ExplainData> explainDataDic = Singleton<GDataManager>.Instance.m_explainDataDic;
		string title = string.Format(explainDataDic["sackTitle"].txt, npcData.name);
		string content = string.Format(explainDataDic["sackContent"].txt, m_playerData.GetName(), WorldTime.GetTimeString(), npcData.name);
		MyKidnapInfo kidnap = new MyKidnapInfo
		{
			title = title,
			avatar = npcData.avatarName,
			npcId = npcData.jiaoQingId,
			content = content,
			kidnapState = npcData.kidnapState
		};
		m_playerData.AddItem(CaptureConfig.captureBagItemId, 1L, 0, showTip: true, kidnap);
	}

	public void RemoveCaptureBagItem(int npcId)
	{
		MyItemData myItemData = new MyItemData();
		myItemData.itemId = CaptureConfig.captureBagItemId;
		myItemData.kidnapInfo = new MyKidnapInfo
		{
			npcId = npcId
		};
		m_playerData.RemoveItemNew(myItemData);
	}

	public void AddServantDeedItem(NPCData npcData, bool showTip = true)
	{
		if (npcData != null && m_playerData.listMyItemData.Where((MyItemData d) => d.itemId == CaptureConfig.servantDeedItemId && d.kidnapInfo?.npcId == npcData.jiaoQingId).Count() <= 0)
		{
			MyKidnapInfo kidnap = GenerateServantDeedInfo(npcData);
			m_playerData.AddItem(CaptureConfig.servantDeedItemId, 1L, 0, showTip, kidnap);
		}
	}

	public void RemoveServantDeedItem(int npcId)
	{
		MyItemData myItemData = new MyItemData();
		myItemData.itemId = CaptureConfig.servantDeedItemId;
		myItemData.kidnapInfo = new MyKidnapInfo
		{
			npcId = npcId
		};
		m_playerData.RemoveItemNew(myItemData);
	}

	public MyKidnapInfo GenerateServantDeedInfo(NPCData npcData)
	{
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("Capture_ServantDeedTitle", npcData.name);
		string textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey("Capture_ServantDeedContent", m_playerData.GetName(), WorldTime.GetTimeString());
		return new MyKidnapInfo
		{
			title = textByKey,
			avatar = npcData.avatarName,
			npcId = npcData.jiaoQingId,
			content = textByKey2,
			kidnapState = npcData.kidnapState
		};
	}

	public void RepairAllServantDeedItem()
	{
		foreach (CaptureData item in GetAllCaptureOnState(CaptureState.OnServant))
		{
			AddServantDeedItem(item.npcData, showTip: false);
		}
	}

	public void RepairErrorCaptureData()
	{
		List<NPCData> list = new List<NPCData>();
		List<CaptureData> list2 = new List<CaptureData>();
		foreach (CaptureData value in GetAllCaptureData().Values)
		{
			if (value.npcData == null)
			{
				list2.Add(value);
			}
			if (!value.npcData.IsAlive() && value.npcData.destroyTime < WorldTime.CurrTime)
			{
				list.Add(value.npcData);
			}
		}
		foreach (NPCData item in list)
		{
			RemoveCapture(item);
		}
		foreach (CaptureData item2 in list2)
		{
			GetAllCaptureData().Remove(item2.npcId);
		}
	}

	public bool CheckNewServantDeedItem(MyItemData myItemData, MyKidnapInfo kidnap)
	{
		if (kidnap != null)
		{
			myItemData.SetKidnapInfo(kidnap);
			return true;
		}
		return CheckNewServantDeedItem(myItemData);
	}

	public bool CheckNewServantDeedItem(MyItemData myItemData)
	{
		if (myItemData.itemId == CaptureConfig.servantDeedItemId)
		{
			if (myItemData.kidnapInfo == null)
			{
				for (int i = 0; i < myItemData.count; i++)
				{
					NPCData nPCData = GenerateServantNpcData();
					m_playerData.m_nPCDataDic.Add(nPCData.id, nPCData);
					NewServant(nPCData);
					MyKidnapInfo kidnapInfo = GenerateServantDeedInfo(nPCData);
					myItemData.kidnapInfo = kidnapInfo;
				}
			}
			else
			{
				NPCData npcData = FunTool.GetNpcData(myItemData.kidnapInfo.npcId);
				if (npcData == null)
				{
					return false;
				}
				if (GetCapture(npcData) != null)
				{
					return false;
				}
				SetToServant(npcData, showTip: false);
			}
			return true;
		}
		return false;
	}

	public bool CheckDelServantDeedItem(MyItemData myItemData, bool toDepot)
	{
		if (myItemData.kidnapInfo == null)
		{
			return false;
		}
		if (myItemData.kidnapInfo.kidnapState == 1)
		{
			NPCData npcData = FunTool.GetNpcData(myItemData.kidnapInfo.npcId);
			SetToFreeFromBag(npcData);
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("Capture_BagEscapeTip", npcData.name), 0L);
			return true;
		}
		if (myItemData.itemId == CaptureConfig.servantDeedItemId && myItemData.kidnapInfo.kidnapState == 3)
		{
			NPCData npcData2 = FunTool.GetNpcData(myItemData.kidnapInfo.npcId);
			DelServant(npcData2);
			if (!toDepot)
			{
				m_playerData.m_nPCDataDic.Remove(npcData2.id);
			}
			return true;
		}
		return false;
	}

	public NPCData GenerateServantNpcData()
	{
		return Singleton<NpcManager>.Instance.NewBaseNpcData(CaptureConfig.GetNewCaptureAttribute());
	}

	[ContextMenu("将所有俘虏收回麻袋（测试）", false)]
	private void ReloadAllCaptureData1()
	{
		GetAllCaptureData().Clear();
		foreach (NPCData value in Singleton<GDataManager>.Instance.playerData.m_nPCDataDic.Values)
		{
			if (value.IsOnCaptivity())
			{
				SetToBag(value);
			}
		}
	}

	[ContextMenu("将所有俘虏置入地牢（测试）", false)]
	private void ReloadAllCaptureData2()
	{
		PutAllOnBagToCaptivity();
	}

	[ContextMenu("刷新俘获相关配置（测试）", false)]
	private void RefreshAllConfig()
	{
		CaptureConfig.ReLoadAllConf();
	}

	[ContextMenu("初始化npc 的意志（测试）", false)]
	private void RefreshAllWill()
	{
		foreach (NPCData value in Singleton<GDataManager>.Instance.playerData.m_nPCDataDic.Values)
		{
			value.will = UnityEngine.Random.Range(0, 101);
		}
	}

	[ContextMenu("恢复所有俘虏的健康（测试）", false)]
	private void RefreshAllHealth()
	{
		foreach (NPCData value in Singleton<GDataManager>.Instance.playerData.m_nPCDataDic.Values)
		{
			if (value.IsCapture())
			{
				value.health = 100;
			}
		}
	}

	[ContextMenu("重置所有俘虏的服从为0（测试）", false)]
	private void RefreshAllObey()
	{
		foreach (NPCData value in Singleton<GDataManager>.Instance.playerData.m_nPCDataDic.Values)
		{
			if (value.IsCapture())
			{
				value.obey = 0;
			}
		}
	}

	[ContextMenu("给玩家添加一个debuff:10010（测试）", false)]
	private void AddTestDebuff()
	{
		Singleton<PlayerDataManager>.Instance.SetMapBuffer("10010", show: true);
	}

	[ContextMenu("打开麻袋丢弃界面（测试）", false)]
	private void Test_DoBagAbandon()
	{
		DoBagAbandon();
	}

	private void OnEnable()
	{
		StartCoroutine(InitConfParamas());
		EventSystem.Bind<int, int, int>(EventName.OnEndLoadMap, OnEnterMap);
		EventSystem.Bind<bool>(EventName.OnEnterGame, OnEnterGame);
		EventSystem.Bind<int>(EventName.WorldTimeD, OnWorldTimeDayUpdate);
		EventSystem.Bind<int>(EventName.WorldTimeS, OnWorldTimeHourUpdate);
		EventSystem.Bind<int>(EventName.OnAddPlayerMapBuff, OnAddPlayerMapBuff);
	}

	private void OnDisable()
	{
		EventSystem.UnBind<int, int, int>(EventName.OnEndLoadMap, OnEnterMap);
		EventSystem.UnBind<bool>(EventName.OnEnterGame, OnEnterGame);
		EventSystem.UnBind<int>(EventName.WorldTimeD, OnWorldTimeDayUpdate);
		EventSystem.UnBind<int>(EventName.WorldTimeS, OnWorldTimeHourUpdate);
		EventSystem.UnBind<int>(EventName.OnAddPlayerMapBuff, OnAddPlayerMapBuff);
	}

	private IEnumerator InitConfParamas()
	{
		yield return null;
	}

	public void OnEnterGame(bool isFirst)
	{
		RepairAllServantDeedItem();
		RepairErrorCaptureData();
	}

	public void OnEnterMap(int mapId, int x, int y)
	{
	}

	public void OnWorldTimeDayUpdate(int day)
	{
		currFeedTotal = 0L;
		feedLack = false;
		feedHasDie = false;
		for (int i = 0; i < day; i++)
		{
			FeedCaptureOnBag();
		}
		DoFeedCaptureResult();
	}

	public void OnWorldTimeHourUpdate(int shour)
	{
	}

	public void OnAddPlayerMapBuff(int buffId)
	{
		CheckServantRebel(buffId);
	}

	public void FeedCaptureOnBag()
	{
		List<CaptureData> allCaptureOnState = GetAllCaptureOnState(CaptureState.OnBag);
		allCaptureOnState.AddRange(GetAllCaptureOnState(CaptureState.OnCaptivity));
		if (allCaptureOnState.Count != 0)
		{
			int num = CaptureConfig.GetCapturOnBagDailyCost();
			if (WorldTime.IsInstantBoost)
			{
				num /= 5;
			}
			bool flag = m_playerData.sliver < currFeedTotal + num * allCaptureOnState.Count;
			bool flag2 = m_playerData.sliver < currFeedTotal + num * allCaptureOnState.Count * 3;
			if (flag)
			{
				FunTool.GetRandomItemInCollection(allCaptureOnState).DieOfHunger();
			}
			currFeedTotal += num * allCaptureOnState.Count;
			currFeedTotal = Math.Min(m_playerData.sliver, currFeedTotal);
			feedLack |= flag2;
			feedHasDie |= flag;
		}
	}

	private void DoFeedCaptureResult()
	{
		if (currFeedTotal > 0)
		{
			string key = (feedHasDie ? "Capture_DailyCostTip3" : (feedLack ? "Capture_DailyCostTip2" : "Capture_DailyCostTip1"));
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey(key), 0L);
			Singleton<PlayerDataManager>.Instance.AddRoleJq(-currFeedTotal);
		}
	}

	public void CheckServantRebel(int buffId)
	{
		if (!FunTool.Prob(CaptureConfig.GetServantRebelPro(buffId)))
		{
			return;
		}
		List<CaptureData> allCaptureOnState = GetAllCaptureOnState(CaptureState.OnServant, (CaptureData data) => data.npcData.love < 0 && !m_captureGlobalData.allRebelServantId.Contains(data.npcId));
		if (allCaptureOnState.Count == 0)
		{
			return;
		}
		foreach (CaptureData item in allCaptureOnState)
		{
			if (FunTool.Prob(Mathf.Abs(item.npcData.love)))
			{
				m_captureGlobalData.allRebelServantId.Add(item.npcId);
				break;
			}
		}
		if (m_captureGlobalData.allRebelServantId.Count == 1)
		{
			StartCoroutine(WaitDoServantRebel());
		}
	}

	private IEnumerator WaitDoServantRebel()
	{
		while (true)
		{
			MapManager mapManager = MapManager.Instance;
			if ((object)mapManager == null || mapManager.Player?.IsRunning != false)
			{
				break;
			}
			yield return null;
		}
		DoServantRebel();
	}

	public void DoServantRebel()
	{
		if (m_captureGlobalData.allRebelServantId.Count != 0)
		{
			int npcId = m_captureGlobalData.allRebelServantId[0];
			Action action = delegate
			{
				m_captureGlobalData.allRebelServantId.Remove(npcId);
				DoServantRebel();
			};
			NPCData npcData = FunTool.GetNpcData(npcId);
			if (npcData == null)
			{
				action();
				return;
			}
			UIManager.Instance.GetUI<UIMain>().m_npcTalk.PlayerActionDialog(npcData, null, CaptureConfig.servantRebeDialogId);
			UIManager.Instance.GetUI<UIMain>().m_npcTalk.AddTalkCache(action);
		}
	}

	public void OnCaptureDie(NPCData npcData)
	{
		if (npcData.IsOnBag())
		{
			SetToFreeFromBag(npcData);
		}
		else if (npcData.IsOnCaptivity())
		{
			SetToFreeFromCaptivity(npcData);
		}
		else
		{
			SetToFreeFromServant(npcData);
		}
	}

	public void DoBagAbandon()
	{
		TipWinData tipWinData = new TipWinData();
		tipWinData.WinStyle = TipWinStyle.WinStyle_XingLiang;
		tipWinData.PrefabName = "UIXingLiangShow";
		tipWinData.backType = NpcBackType.Abandon;
		tipWinData.defaultItemType = 8;
		tipWinData.CansNum = 3f;
		tipWinData.filter = delegate(object d)
		{
			IStealble stealble = d as IStealble;
			return stealble.GetKidnapInfo() != null && stealble.GetKidnapInfo().kidnapState == 1;
		};
		tipWinData.callback = delegate(object d)
		{
			NPCData npcData = FunTool.GetNpcData((d as IStealble).GetKidnapInfo().npcId);
			if (npcData != null)
			{
				SetToFreeFromBag(npcData);
				npcData.Kill(NpcDeathType.Abandon);
				Singleton<NpcDataManager>.Instance.RemoveNpcData(npcData);
				npcData.PlayerLove(-80);
				npcData.SetLoveAtPlayer(-80);
				npcData.AddPlayerArrestNum(30);
				UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("Capture_BagAbandon", npcData.GetOriginName()), 0L);
			}
		};
		EventSystem.Fire(EventName.OnCommonTipsShowOther, tipWinData);
	}
}
