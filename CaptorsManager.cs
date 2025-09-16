using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using IEvent;
using UnityEngine;

public class CaptorsManager : GamePlaySingleton<CaptorsManager>
{
	public Action<CaptorsData> ArrestEndEvent;

	private Dictionary<int, GoOnPatrolData> allMapGoOnPatrolData => Singleton<GDataManager>.Instance.playerData.m_allMapGoOnPatrolData;

	public bool isAgainst { get; set; }

	private void OnEnable()
	{
		EventSystem.Bind<int, int, int>(EventName.OnEndLoadMap, OnLoadMap);
		EventSystem.Bind<int>(EventName.WorldTimeS, OnUpdateWorldTimeHour);
		EventSystem.Bind<int>(EventName.WorldTimeD, OnUpdateWorldTimeDay);
	}

	private void OnDisable()
	{
		EventSystem.UnBind<int, int, int>(EventName.OnEndLoadMap, OnLoadMap);
		EventSystem.UnBind<int>(EventName.WorldTimeS, OnUpdateWorldTimeHour);
		EventSystem.UnBind<int>(EventName.WorldTimeD, OnUpdateWorldTimeDay);
	}

	private void OnLoadMap(int mapId, int x, int y)
	{
		GeneratorCurrentMapAllGoOnPatrolCaptors();
	}

	private void OnUpdateWorldTimeHour(int timer)
	{
		List<GoOnPatrolData> curMapAllGoOnPatrolData = GetCurMapAllGoOnPatrolData();
		if (curMapAllGoOnPatrolData == null)
		{
			return;
		}
		for (int i = 0; i < curMapAllGoOnPatrolData.Count; i++)
		{
			GoOnPatrolConfig goOnPatrolConfig = GoOnPatrolConfigController.GetGoOnPatrolConfig(curMapAllGoOnPatrolData[i].id);
			if (goOnPatrolConfig != null)
			{
				List<int> list = goOnPatrolConfig.TimeFrame.ToIntList();
				if (ConditionTimeHour(list[0], list[1]))
				{
					Singleton<CaptorsEntityGenerator>.Instance.UpdateGoOnPatrolAllCaptorsEntity(curMapAllGoOnPatrolData[i], isGenerator: true, isRest: true);
					continue;
				}
				List<CaptorsData> allCaptorsData = curMapAllGoOnPatrolData[i].allCaptors.Values.ToList();
				Singleton<CaptorsEntityGenerator>.Instance.ClearCaptorsEntity(allCaptorsData);
			}
		}
	}

	private void OnUpdateWorldTimeDay(int time)
	{
		List<GoOnPatrolData> curMapAllGoOnPatrolData = GetCurMapAllGoOnPatrolData();
		if (curMapAllGoOnPatrolData == null)
		{
			return;
		}
		for (int i = 0; i < curMapAllGoOnPatrolData.Count; i++)
		{
			List<CaptorsData> list = curMapAllGoOnPatrolData[i].allCaptors.Values.ToList();
			for (int j = 0; j < list.Count; j++)
			{
				if (list[j].npcData.alive == 2)
				{
					Singleton<CaptorsEntityGenerator>.Instance.DeleteCaptorsEntity(list[j].guid);
				}
			}
		}
	}

	public IEnumerator GeneratorMapAllLineCaptors()
	{
		if (allMapGoOnPatrolData == null)
		{
			Singleton<GDataManager>.Instance.playerData.m_allMapGoOnPatrolData = new Dictionary<int, GoOnPatrolData>();
		}
		List<GoOnPatrolConfig> allConfig = GoOnPatrolConfigController.allGoOnPatrolConfig.Values.ToList();
		for (int i = 0; i < allConfig.Count; i++)
		{
			if (!Singleton<GDataManager>.Instance.playerData.m_allMapGoOnPatrolData.ContainsKey(allConfig[i].ID))
			{
				GoOnPatrolData value = GeneratorGoOnPatrolData(allConfig[i]);
				Singleton<GDataManager>.Instance.playerData.m_allMapGoOnPatrolData.TryAdd(allConfig[i].ID, value);
				yield return null;
			}
		}
	}

	public GoOnPatrolData GeneratorGoOnPatrolData(GoOnPatrolConfig config)
	{
		GoOnPatrolData goOnPatrolData = new GoOnPatrolData
		{
			id = config.ID,
			mapID = config.MapID,
			gotoLinePoint = GoOnPatrolConfigController.GetCaptorsGoOnPatrolPoint(config.ID)
		};
		for (int i = 0; i < config.CaptorsNum; i++)
		{
			CaptorsData captorsData = GeneratorCaptorsData(config);
			goOnPatrolData.allCaptors.TryAdd(captorsData.guid, captorsData);
		}
		return goOnPatrolData;
	}

	private CaptorsData GeneratorCaptorsData(GoOnPatrolConfig config)
	{
		CaptorsData captorsData = new CaptorsData();
		captorsData.guid = Guid.NewGuid().ToString();
		captorsData.type = config.GeneratorType;
		captorsData.goOnPatrolID = config.ID;
		captorsData.againstPoint = config.GetCaptorsAgainstPoint();
		captorsData.followUpPoint = config.GetCaptorsFollowUpPoint();
		captorsData.UpdateNpcData(config);
		return captorsData;
	}

	private void GeneratorCurrentMapAllGoOnPatrolCaptors()
	{
		Singleton<CaptorsEntityGenerator>.Instance.ClearCaptorsEntity();
		Singleton<CaptorsEntityGenerator>.Instance.UpdateCurrentMapAllGoOnPatrolCaptorsEntity();
	}

	public void RefreshCurrentMapAllCaptor()
	{
		Singleton<CaptorsEntityGenerator>.Instance.ClearCaptorsEntity();
		Dictionary<int, GoOnPatrolData> dictionary = Singleton<GDataManager>.Instance.playerData.m_allMapGoOnPatrolData;
		if (dictionary != null)
		{
			int mapID = MapManager.Instance.GetCurrMapId();
			List<GoOnPatrolData> list = (from v in dictionary.Values.ToList()
				where v.mapID == mapID
				select v).ToList();
			for (int num = 0; num < list.Count; num++)
			{
				int id = list[num].id;
				list[num].Clear();
				dictionary.Remove(id);
			}
			List<GoOnPatrolConfig> list2 = GoOnPatrolConfigController.allGoOnPatrolConfig.Values.ToList().FindAll((GoOnPatrolConfig v) => v.MapID == mapID);
			for (int num2 = 0; num2 < list2.Count; num2++)
			{
				GoOnPatrolData value = GeneratorGoOnPatrolData(list2[num2]);
				dictionary.TryAdd(list2[num2].ID, value);
			}
			List<GoOnPatrolData> list3 = Singleton<GDataManager>.Instance.playerData.m_allMapGoOnPatrolData.Values.ToList().FindAll((GoOnPatrolData v) => v.mapID == mapID);
			for (int num3 = 0; num3 < list3.Count; num3++)
			{
				Singleton<CaptorsEntityGenerator>.Instance.UpdateGoOnPatrolAllCaptorsEntity(list3[num3], isGenerator: true);
			}
		}
	}

	public bool ConditionTimeHour(int startHour, int endHour)
	{
		int time = WorldTime.GetTime(TimeUnit.S);
		if (time >= startHour && time < endHour)
		{
			return true;
		}
		return false;
	}

	public List<GoOnPatrolData> GetCurMapAllGoOnPatrolData()
	{
		if (allMapGoOnPatrolData == null)
		{
			return null;
		}
		if (allMapGoOnPatrolData.Count == 0)
		{
			return null;
		}
		int mapID = MapManager.Instance.GetCurrMapId();
		if (mapID == 0)
		{
			return null;
		}
		return allMapGoOnPatrolData.Values.Where((GoOnPatrolData d) => d.mapID == mapID).ToList();
	}

	public List<GoOnPatrolData> GetCurMapAllGoOnPatrolData(int mapID)
	{
		if (allMapGoOnPatrolData == null)
		{
			return null;
		}
		return allMapGoOnPatrolData.Values.Where((GoOnPatrolData d) => d.mapID == mapID).ToList();
	}

	public GoOnPatrolData GetGoOnPatrolData(int lineID)
	{
		allMapGoOnPatrolData.TryGetValue(lineID, out var value);
		return value ?? value;
	}

	private GoOnPatrolData GetGoOnPatrolData(CaptorsData captorsData)
	{
		return GetGoOnPatrolData(captorsData.goOnPatrolID);
	}

	public CaptorsData GetCaptorsData(NPCData npcData)
	{
		if (allMapGoOnPatrolData != null && allMapGoOnPatrolData.Count != 0)
		{
			foreach (GoOnPatrolData value in allMapGoOnPatrolData.Values)
			{
				CaptorsData captorsData = value.allCaptors.Values.FirstOrDefault((CaptorsData data) => data.npcData.id == npcData.id);
				if (captorsData != null)
				{
					return captorsData;
				}
			}
		}
		return null;
	}

	[ContextMenu("重新生成地图所有巡逻点捕快数据--测试", false)]
	private void RefreshAllGoOnPatrolData()
	{
	}

	[ContextMenu("重新生成地图所有巡逻点捕快实体--测试", false)]
	private void RefreshAllGoOnPatrolCaptorsData()
	{
	}

	[ContextMenu("重新加载配置", false)]
	private void RefreshLoadConfig()
	{
	}

	[ContextMenu("清除生成的所有巡逻点数据体", false)]
	private void ClearCurrentMapAllGoOnPatrolData()
	{
		Singleton<GDataManager>.Instance.playerData.m_allMapGoOnPatrolData.Clear();
	}

	[ContextMenu("无限制条件下生成捕快实体", false)]
	private void TestGm()
	{
		RefreshCurrentMapAllCaptor();
	}

	public void BattleCaptors(CaptorsData captorsData, Action<bool> callBack)
	{
		GoOnPatrolData goOnPatrolData = GetGoOnPatrolData(captorsData);
		if (goOnPatrolData == null)
		{
			callBack?.Invoke(obj: false);
			return;
		}
		GoOnPatrolConfig goOnPatrolConfig = GoOnPatrolConfigController.GetGoOnPatrolConfig(goOnPatrolData.id);
		if (goOnPatrolConfig == null)
		{
			callBack?.Invoke(obj: false);
			return;
		}
		List<int> list = goOnPatrolConfig.BattleGroup.ToIntList();
		int num = list[UnityEngine.Random.Range(0, list.Count - 1)];
		MonsterTeamData monsterTeamDataById = Singleton<GDataManager>.Instance.GetMonsterTeamDataById(num);
		if (monsterTeamDataById == null)
		{
			callBack?.Invoke(obj: false);
			return;
		}
		List<NPCData> npcList = new List<NPCData> { captorsData.npcData };
		Singleton<NpcManager>.Instance.GoToBattleGeDou(monsterTeamDataById, callBack, jqNpc: false, num, 0, isNoPartner: false, npcList);
	}

	public void KillCaptors(CaptorsData captorsData)
	{
		if (captorsData != null)
		{
			captorsData.SetDieState();
			captorsData.isCatch = false;
			CaptorsEntity captorsEntity = Singleton<CaptorsEntityGenerator>.Instance.GetCaptorsEntity(captorsData.guid);
			if (captorsEntity != null && captorsEntity.npcEntity != null)
			{
				captorsEntity.npcEntity.OnDie();
				captorsEntity.npcEntity.SetAgainstActive(isShow: false);
			}
			GetGoOnPatrolData(captorsData)?.UpdateCaptorsDieTime(captorsData.guid, isDie: true);
		}
	}

	public void ShowCaptorsDialog(Action<CaptorsData> callBack)
	{
		ArrestEndEvent = callBack;
	}

	public void RestDialog()
	{
		ArrestEndEvent = null;
	}

	public void RestPlayerArrestNum()
	{
		isAgainst = false;
		Singleton<GDataManager>.Instance.playerData.ArrestNum = 0;
		ShowCaptorsAgainst(isShow: false);
	}

	public void AddPlayerArrestNum(int num, NPCData npcData = null)
	{
		Singleton<PlayerDataManager>.Instance.AddArrestNum(num, npcData);
		if (SatisfyArrest())
		{
			if (!isAgainst)
			{
				isAgainst = true;
				string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("ArrestTips");
				UIManager.Instance.ShowGetItemAddToList(null, textByKey, 0L);
				ShowCaptorsAgainst(isShow: true);
			}
		}
		else
		{
			isAgainst = false;
			ShowCaptorsAgainst(isShow: false);
		}
	}

	public bool SatisfyArrest()
	{
		int arrestNum = Singleton<GDataManager>.Instance.playerData.ArrestNum;
		List<ArrestData> list = Singleton<GDataManager>.Instance.dicArrestConfig.Values.Where((ArrestData v) => v.ArrestLevel != 1).ToList();
		if (list.Count != 0)
		{
			int maxLevel = list.Count;
			ArrestData arrestData = list.Find((ArrestData v) => v.ArrestLevel == maxLevel);
			if (arrestNum >= arrestData.ArrestNum.ToIntList()[0])
			{
				return true;
			}
			return (from t in list
				let allNum = t.ArrestNum.ToIntList()
				where t.ArrestLevel != 1
				select allNum).Any((List<int> allNum) => arrestNum >= allNum[0] && arrestNum <= allNum[1]);
		}
		return false;
	}

	public void ShowCaptorsAgainst(bool isShow)
	{
		int currMapId = MapManager.Instance.GetCurrMapId();
		List<GoOnPatrolData> curMapAllGoOnPatrolData = GamePlaySingleton<CaptorsManager>.Instance.GetCurMapAllGoOnPatrolData(currMapId);
		for (int i = 0; i < curMapAllGoOnPatrolData.Count; i++)
		{
			List<CaptorsData> list = curMapAllGoOnPatrolData[i].allCaptors.Values.ToList();
			for (int j = 0; j < list.Count; j++)
			{
				CaptorsEntity captorsEntity = Singleton<CaptorsEntityGenerator>.Instance.GetCaptorsEntity(list[j].guid);
				if (captorsEntity != null)
				{
					if (list[j].npcData.deathType == NpcDeathType.Killed)
					{
						captorsEntity.npcEntity.SetAgainstActive(isShow: false);
					}
					else
					{
						captorsEntity.npcEntity.SetAgainstActive(isShow);
					}
				}
			}
		}
	}

	public Point GetFindBirthPointPath(List<Point> allPoint)
	{
		List<Point> list = new List<Point>();
		for (int i = 0; i < allPoint.Count; i++)
		{
			int index = ((i + 1 < allPoint.Count) ? (i + 1) : (allPoint.Count - 1));
			Point[] array = MapManager.Instance.RunToTileViewNpcEntity(allPoint[i], allPoint[index]);
			for (int j = 0; j < array.Length; j++)
			{
				if (!list.Contains(array[j]))
				{
					list.Add(array[j]);
				}
			}
		}
		int index2 = UnityEngine.Random.Range(0, list.Count - 1);
		return list[index2];
	}
}
