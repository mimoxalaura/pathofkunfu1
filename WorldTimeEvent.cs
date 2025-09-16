using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using GProject.Data;
using IEvent;
using Spine;
using Spine.Unity;
using UnityEngine;

public class WorldTimeEvent : MonoBehaviour
{
	private PlayerData playerData;

	private List<int> actionEvolutIntervalConf;

	private GameObject weatherRoot;

	private List<int> randomActionOnMapFire = new List<int> { 19, 20, 21, 22 };

	private int curNpcIndex;

	public UnitySerializedDictionary<GProject.Data.WeatherType, GameObject> weatherObj;

	private float durationTime;

	private int lastTimeFrameCS = -1;

	private WorldTimeData worldTimeConfig => NpcActionUtil.worldTimeConfig;

	private long nowTime => Singleton<GDataManager>.Instance.playerData.gameTime;

	private void Start()
	{
		playerData = Singleton<GDataManager>.Instance.playerData;
		actionEvolutIntervalConf = worldTimeConfig.interval.ToIntList('_');
		weatherRoot = base.transform.Find("WeatherRoot").gameObject;
		EventSystem.Bind<int, int, int>(EventName.OnBeginLoadMap, OnBeginLoadMap);
		EventSystem.Bind<int, int, int>(EventName.OnEndLoadMap, EndLoadMap);
		EventSystem.Bind(EventName.OnEndLoadMapAndWorldLightUp, OnEndLoadMapAndWorldLightUp);
		EventSystem.Bind<NPCData>(EventName.NpcDestroy, NpcDestroy);
		EventSystem.Bind<int>(EventName.ReleaseKidnap, PutNpc);
		EventSystem.Bind<int>(EventName.OnMapFire, OnMapFire);
		EventSystem.Bind<GProject.Data.WeatherType>(EventName.UpdateWeather, UpdateWeather);
	}

	private void OnDestroy()
	{
		UnBindWorldEvolveEvent();
		EventSystem.UnBind<int, int, int>(EventName.OnBeginLoadMap, OnBeginLoadMap);
		EventSystem.UnBind<int, int, int>(EventName.OnEndLoadMap, EndLoadMap);
		EventSystem.UnBind(EventName.OnEndLoadMapAndWorldLightUp, OnEndLoadMapAndWorldLightUp);
		EventSystem.UnBind<NPCData>(EventName.NpcDestroy, NpcDestroy);
		EventSystem.UnBind<int>(EventName.ReleaseKidnap, PutNpc);
		EventSystem.UnBind<int>(EventName.OnMapFire, OnMapFire);
		EventSystem.UnBind<GProject.Data.WeatherType>(EventName.UpdateWeather, UpdateWeather);
	}

	private void OnMapFire(int mapId)
	{
		foreach (NPCData value in Singleton<GDataManager>.Instance.playerData.m_nPCDataDic.Values)
		{
			int num = value.birthplace;
			if (!value.IsFollowRole() && value.IsAlive() && !value.IsCapture() && !value.isGymsGuarder)
			{
				if (mapId == value.birthplace || mapId == MapManager.GetParentMapId(value.birthplace))
				{
					value.StopAction(finish: false);
					value.DoAction(FunTool.GetRandomItemInCollection(randomActionOnMapFire), NpcActionType.ActionSelfPro).SetMoveType(NpcMoveType.Run);
					dynamic actionConf = value.currAction.GetActionConf();
					if (actionConf.map == mapId)
					{
						Debug.LogError("着火撤离目标地图异常");
					}
					if (mapId == value.hometownId)
					{
						num = actionConf.map;
					}
				}
				else if (value.currAction != null && value.currAction.DestMapId == mapId)
				{
					value.StopAction(finish: false);
				}
			}
			if (mapId == value.hometownId)
			{
				value.hometownId = num;
				value.hometownPoint = MapManager.GetMapDefaultPoint(num);
			}
		}
	}

	private void BindWorldEvolveEvent()
	{
		EventSystem.Bind<int>(EventName.WorldTimeS, OnWorldTimeSEvent);
		EventSystem.Bind(EventName.WorldTimeFrame, OnWorldTimeFrameEvent);
	}

	private void UnBindWorldEvolveEvent()
	{
		EventSystem.UnBind<int>(EventName.WorldTimeS, OnWorldTimeSEvent);
		EventSystem.UnBind(EventName.WorldTimeFrame, OnWorldTimeFrameEvent);
	}

	private void OnBeginLoadMap(int arg1, int x, int y)
	{
		weatherRoot.SetActive(value: false);
	}

	private void EndLoadMap(int arg1, int x, int y)
	{
		UnBindWorldEvolveEvent();
		BindWorldEvolveEvent();
		weatherRoot.SetActive(value: true);
		TimeFrame();
		Weather();
	}

	private void OnEndLoadMapAndWorldLightUp()
	{
	}

	private void OnWorldTimeFrameEvent()
	{
		ActionEvolve();
		OtherWorldEvent();
		NpcAction.CheckExitCD();
	}

	private void OnWorldTimeSEvent(int shiCheng)
	{
		RecoverTiLi(shiCheng);
		TimeFrame(shiCheng);
		Weather();
	}

	private void OtherWorldEvent()
	{
	}

	private void NpcDestroy(NPCData data)
	{
		if (data.touchId != 0 && !data.isModNpc)
		{
			Singleton<NpcManager>.Instance.DeleteNpcEntity(data);
		}
	}

	private int GetEvoluveInterval(NpcActionType actionType)
	{
		return actionEvolutIntervalConf[(int)actionType];
	}

	private bool CanEvoluve(NpcActionType actionType)
	{
		return nowTime % GetEvoluveInterval(actionType) == 0;
	}

	private void ActionEvolve()
	{
		try
		{
			if (CanEvoluve(NpcActionType.ActionAB))
			{
				Evolve_ABAction(GetNextActionNpcData());
			}
			if (CanEvoluve(NpcActionType.ActionAP))
			{
				Evolve_APAction(GetNextActionNpcData());
			}
			if (CanEvoluve(NpcActionType.ActionABCP))
			{
				Evolve_ABCPAction();
			}
			if (CanEvoluve(NpcActionType.ActionSelf))
			{
				StartCoroutine(SelfActionLoop());
			}
		}
		catch (Exception ex)
		{
			Debug.Log("<color=#EDAC5C>事件轮询异常</color>. stackTrace:\n" + ex.StackTrace + "; \nmsg:" + ex.Message + " ");
		}
	}

	private IEnumerator SelfActionLoop()
	{
		for (int i = 0; i < NpcActionUtil.worldTimeConfig.loopCount; i++)
		{
			NPCData nextActionNpcData = GetNextActionNpcData();
			if (nextActionNpcData == null)
			{
				break;
			}
			if (Evolve_SelfAction(nextActionNpcData, isProAction: true))
			{
				yield return null;
			}
			else if (Evolve_SelfAction(nextActionNpcData, isProAction: false))
			{
				yield return null;
			}
			else
			{
				yield return null;
			}
		}
	}

	private bool Evolve_ABCPAction()
	{
		NpcActionType actionType = NpcActionType.ActionABCP;
		List<NPCData> list = RandomGetNpcs(3);
		if (list.Count != 3)
		{
			return false;
		}
		NPCData nPCData = list[0];
		NPCData nPCData2 = list[1];
		NPCData nPCData3 = list[2];
		foreach (MultiActionConf value in FunTool.UnorderedDictionary(Singleton<GDataManager>.Instance.dicMultiAction).Values)
		{
			if (FunTool.Prob(value.prob) && WorldTime.TimeTerm(value.time) && (value.place == 0 || GetPlace(nPCData.birthplace, nPCData.point) == value.place) && NpcActionUtil.IsMatchMapReq(value.mapReq, nPCData2.birthplace) && FunTool.WeightProb(actionType, ref Singleton<GDataManager>.Instance.dicMultiAction, value.weight, value.weightGroup))
			{
				bool flag = value.joinTime != 0;
				if ((!flag || FunTool.ParamCompare(value.caParam, value.caTerm, value.acParam, nPCData3, nPCData)) && (!flag || FunTool.ParamCompare(value.cbParam, value.cbTerm, value.bcParam, nPCData3, nPCData2)) && FunTool.ParamCompare(value.abParam, value.abTerm, value.baParam, nPCData, nPCData2))
				{
					LogTool.lsm_log((object)"~~成功触发 Evolve_ABCPAction");
					((NpcAction_ABCP)nPCData.DoAction(value.id, actionType)).SetGuestNpc(nPCData2, nPCData3);
					return true;
				}
			}
		}
		return false;
	}

	private bool Evolve_APAction(NPCData npcData)
	{
		if (npcData == null)
		{
			return false;
		}
		if (NpcAction.isPlayerActionOnGlobalCD)
		{
			return false;
		}
		if (GamePlaySingleton<PrisonManager>.Instance.IsExecutingPlayerDeathPenalty)
		{
			return false;
		}
		if (GamePlaySingleton<EscortAgencyManager>.Instance.IsDoingEscortTask)
		{
			return false;
		}
		int curMapId = NpcActionUtil.GetCurMapId();
		if (!MapManager.IsOpenWorldMapForNpc(curMapId))
		{
			return false;
		}
		NpcActionType actionType = NpcActionType.ActionAP;
		foreach (PlayerActionConf value in FunTool.UnorderedDictionary(Singleton<GDataManager>.Instance.dicPlayerAction).Values)
		{
			if (FunTool.Prob(value.prob) && value.dialogID != 0 && (value.weather == 0 || MapManager.Instance.GetWeatherType() == (GProject.Data.WeatherType)(value.weather - 1)) && (WorldTime.accelType == AccelType.Null || WorldTime.accelType == AccelType.Meditation) && NpcActionUtil.IsMatchMapReq(value.mapReq, npcData.birthplace) && FunTool.WeightProb(actionType, ref Singleton<GDataManager>.Instance.dicPlayerAction, value.weight, value.weightGroup) && !NpcAction.IsOnCD(value.id, actionType, 1) && (value.place == 0 || GetPlace(curMapId, MapManager.Instance.Player.currentPoint) == value.place) && WorldTime.TimeTerm(value.time) && FunTool.ParamCompare(value.selfParam, value.term, value.sideParam, npcData, playerData))
			{
				LogTool.lsm_log((object)("~~成功触发 Evolve_APAction " + npcData.name));
				_ = (NpcAction_AP)npcData.DoAction(value.id, actionType);
				return true;
			}
		}
		return false;
	}

	private bool Evolve_ABAction(NPCData npcData)
	{
		if (npcData == null)
		{
			return false;
		}
		NPCData nPCData = RandomGetNpc((NPCData data) => data.name != npcData.name);
		if (nPCData == null)
		{
			return false;
		}
		NpcActionType actionType = NpcActionType.ActionAB;
		foreach (NpcActionConf value in FunTool.UnorderedDictionary(Singleton<GDataManager>.Instance.dicNpcAction, worldTimeConfig.npcLimit).Values)
		{
			if (!FunTool.Prob(value.prob) || (value.place != 0 && GetPlace(npcData.birthplace, npcData.point) != value.place) || NpcAction.IsOnCD(value.id, actionType, npcData.id) || !WorldTime.TimeTerm(value.time) || !NpcActionUtil.IsMatchMapReq(value.mapReq, npcData.birthplace))
			{
				continue;
			}
			int num = ((npcData.birthplace != nPCData.birthplace) ? 1 : 2);
			if (FunTool.WeightProb(actionType, ref Singleton<GDataManager>.Instance.dicNpcAction, value.weight * (float)num, value.weightGroup) && FunTool.ParamCompare(value.selfParam, value.term, value.sideParam, npcData, nPCData))
			{
				if (DebugConfig.b_npcActionLog)
				{
					LogTool.lsm_log((object)$"~~成功触发 Evolve_ABAction {npcData.name}({npcData.birthplace})-{nPCData.name}({nPCData.birthplace})");
				}
				((NpcAction_AB)npcData.DoAction(value.id, actionType)).SetGuestNpc(nPCData);
				return true;
			}
		}
		return false;
	}

	private bool Evolve_SelfAction(NPCData npcData, bool isProAction)
	{
		if (npcData == null)
		{
			return false;
		}
		NpcActionType actionType = (isProAction ? NpcActionType.ActionSelfPro : NpcActionType.ActionSelf);
		Dictionary<int, SelfActionConf> dic = (isProAction ? Singleton<GDataManager>.Instance.dicProAction : Singleton<GDataManager>.Instance.selfConfByMap[npcData.birthplace]);
		int num = (isProAction ? dic.Count : worldTimeConfig.selfLimit);
		List<SelfActionConf> list = ((!isProAction) ? FunTool.UnorderedDicToList(dic, num) : FunTool.GetRandomItemListInCollection(dic.Values, num, (SelfActionConf conf) => NpcActionUtil.IsMatchMapReq(conf.mapReq, npcData.birthplace) ? true : false));
		foreach (SelfActionConf item in list)
		{
			if (FunTool.Prob(item.prob) && (item.place == 0 || GetPlace(npcData.birthplace, npcData.point) == item.place) && !NpcAction.IsOnCD(item.id, actionType) && (npcData.birthplace == item.map || item.minNum == 0 || item.minNum <= GetCureentMapNum(item.numMap)) && (npcData.birthplace == item.map || item.maxNum == 0 || item.maxNum >= GetCureentMapNum(item.numMap)) && WorldTime.TimeTerm(item.time) && FunTool.WeightProb(actionType, ref dic, item.weight, item.weightGroup) && FunTool.ParamCompare(item.param, item.term, item.value, npcData, playerData))
			{
				if (DebugConfig.b_npcActionLog)
				{
					LogTool.lsm_log((object)$"time:{WorldTime.CurrTime}~~成功触发 Evolve_SelfAction {npcData.birthplace} - {npcData.name}, id:{item.id} ", (object)FunTool.ConvertText(item.explain, npcData));
				}
				npcData.DoAction(item.id, actionType);
				return true;
			}
		}
		return false;
	}

	private NPCData GetNextActionNpcData(Func<NPCData, bool> checkFunc = null)
	{
		int currMapId = NpcActionUtil.GetCurMapId();
		bool flag = FunTool.Prob(worldTimeConfig.mapProb);
		NPCData nPCData = ((worldTimeConfig.order != 1) ? (flag ? RandomGetNpc((NPCData data) => (data.birthplace == currMapId || MapManager.GetParentMapId(currMapId) == data.birthplace || MapManager.GetParentMapId(data.birthplace) == currMapId) && (checkFunc?.Invoke(data) ?? true)) : RandomGetNpc(checkFunc)) : (flag ? RandomGetNpc((NPCData data) => (data.birthplace == currMapId || MapManager.GetParentMapId(currMapId) == data.birthplace || MapManager.GetParentMapId(data.birthplace) == currMapId) && (checkFunc?.Invoke(data) ?? true)) : OrderGetNpc(checkFunc)));
		if (nPCData != null && nPCData.birthplace == 0)
		{
			nPCData.ResetPoint(isReset: true);
			LogTool.lsm_log((object)$"~~修正npc位置,{nPCData.id} {nPCData.name}： {nPCData.birthplace}-{nPCData.point.X}，{nPCData.point.Y}");
		}
		return nPCData;
	}

	private NPCData OrderGetNpc(Func<NPCData, bool> checkFunc = null)
	{
		Dictionary<int, NPCData> nPCDataDic = Singleton<GDataManager>.Instance.playerData.m_nPCDataDic;
		NPCData nPCData = null;
		int count = nPCDataDic.Count;
		for (int i = 0; i < count; i++)
		{
			curNpcIndex = ++curNpcIndex % count;
			nPCData = nPCDataDic.ElementAt(curNpcIndex).Value;
			if (!nPCData.IsOnAction() && nPCData.tsNpc == 0 && nPCData.dialogID == 0 && nPCData.CanMotion() && !nPCData.IsOnPlayerTeam() && (checkFunc == null || checkFunc(nPCData)))
			{
				return nPCData;
			}
		}
		return null;
	}

	private NPCData RandomGetNpc(Func<NPCData, bool> checkFunc = null)
	{
		List<NPCData> list = RandomGetNpcs(1, checkFunc);
		if (list.Count == 0)
		{
			return null;
		}
		return list[0];
	}

	private List<NPCData> RandomGetNpcs(int num, Func<NPCData, bool> checkFunc = null)
	{
		return FunTool.GetRandomItemListInCollection(Singleton<GDataManager>.Instance.playerData.m_nPCDataDic.Values, num, (NPCData data) => !data.IsOnAction() && data.tsNpc == 0 && data.dialogID == 0 && !data.IsOnPlayerTeam() && data.CanMotion() && (checkFunc?.Invoke(data) ?? true));
	}

	private int GetPlace(int mapId, Point point)
	{
		if (MapManager.Instance == null)
		{
			return 0;
		}
		string mapTileCustomAttributeByKey = MapManager.Instance.GetMapTileCustomAttributeByKey(mapId, point, "Citytype");
		if (mapTileCustomAttributeByKey == null)
		{
			return 0;
		}
		return int.Parse(mapTileCustomAttributeByKey);
	}

	private int GetCureentMapNum(int mapId)
	{
		int num = 0;
		foreach (NPCData value in Singleton<GDataManager>.Instance.playerData.m_nPCDataDic.Values)
		{
			if (value.currAction == null)
			{
				if (mapId == value.birthplace)
				{
					num++;
				}
			}
			else if (value.currAction.DestMapId == mapId)
			{
				num++;
			}
		}
		return num;
	}

	private void UpdateWeather(GProject.Data.WeatherType type)
	{
		foreach (KeyValuePair<GProject.Data.WeatherType, GameObject> item in weatherObj)
		{
			item.Value.SetActive(item.Key == type);
			if (item.Key != type || item.Key != GProject.Data.WeatherType.雷雨天)
			{
				continue;
			}
			KeyValuePair<GProject.Data.WeatherType, GameObject> keyValuePair = item;
			Transform transform = keyValuePair.Value.transform.FindChildByName("shanbai");
			if (transform != null)
			{
				SkeletonAnimation component = transform.GetComponent<SkeletonAnimation>();
				if (component != null && component.state != null)
				{
					component.state.Complete -= HandleThunder;
					component.state.Complete += HandleThunder;
				}
			}
		}
	}

	private void HandleThunder(TrackEntry entry)
	{
		this.DelayDoSomething(0.6f, delegate
		{
			SoundManager.Instance.PlaySound("11003");
		});
	}

	private void Weather()
	{
		int curMapId = NpcActionUtil.GetCurMapId();
		bool flag = MapManager.IsFfixedWeatherMap(curMapId);
		if (flag || Singleton<GDataManager>.Instance.playerData.weatherEndTime <= WorldTime.CurrTime)
		{
			foreach (KeyValuePair<int, WeatherData> item in Singleton<GDataManager>.Instance.dicWeather)
			{
				if (item.Value.mapId == curMapId)
				{
					int time = WorldTime.GetTime(TimeUnit.M);
					string text = item.Value.GetType().GetProperty("month" + time).GetValue(item.Value, null)
						.ToString()
						.Replace("\n", string.Empty);
					text = text.ToString().Replace("\\n", string.Empty);
					List<string> numList = new List<string>().GetNumList(text, ';');
					List<FunTool.RandomConfig> list = new List<FunTool.RandomConfig>();
					List<int> list2 = new List<int>();
					foreach (string item2 in numList)
					{
						if (item2.Length > 0)
						{
							string[] array = item2.Split(",");
							list.Add(new FunTool.RandomConfig(int.Parse(array[0]), int.Parse(array[1])));
							list2.Add(UnityEngine.Random.Range(int.Parse(array[2]), int.Parse(array[3]) + 1));
						}
					}
					FunTool.RandomConfig randomValue = FunTool.GetRandomValue(list);
					GProject.Data.WeatherType weatherType = (GProject.Data.WeatherType)(randomValue.value - 1);
					if (flag)
					{
						MapManager.Instance.UpdateWeatherShow(weatherType);
					}
					else
					{
						MapManager.Instance.SetWeatherType(weatherType, WorldTime.CurrTime + list2[randomValue.value - 1] * 120);
					}
					break;
				}
			}
			return;
		}
		MapManager.Instance.UpdateWeatherShow(Singleton<GDataManager>.Instance.playerData.weather);
	}

	private bool IsHotelMapId(int mapId)
	{
		return mapId == 12014;
	}

	private void TimeFrame(int shiCheng = 0)
	{
		int time = WorldTime.GetTime(TimeUnit.S);
		if (time != lastTimeFrameCS)
		{
			lastTimeFrameCS = time;
			if (!(MapManager.Instance == null))
			{
				MapManager.Instance.UpdateLightState(3f);
			}
		}
	}

	private void RecoverTiLi(int shiCheng)
	{
	}

	private void PutNpc(int npcId)
	{
		NPCData npcData = FunTool.GetNpcData(npcId);
		if (npcData.IsServant())
		{
			GamePlaySingleton<CaptureManager>.Instance.SetToFreeFromServant(npcData);
		}
		else
		{
			GamePlaySingleton<CaptureManager>.Instance.SetToFreeFromBag(npcData);
		}
		UIManager.Instance.ShowGetItemAddToList(null, Singleton<GDataManager>.Instance.m_explainDataDic["release"].txt, 0L);
	}
}
