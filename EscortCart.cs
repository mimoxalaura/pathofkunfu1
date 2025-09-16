using System;
using System.Collections.Generic;
using System.Drawing;
using Newtonsoft.Json;
using UnityEngine;

[Serializable]
public class EscortCart
{
	public const int maxNPCRobCartTriggerCount = 3;

	public int id;

	public int agencyId;

	public int taskId;

	public int taskLvId;

	public List<int> mapPathList;

	public int inMapPathIndex;

	public Point endPoint;

	public float inMapProgress;

	public NPCData escortNpcData;

	public bool isDoingEscortTask;

	public NPCData robNpcData;

	public int npcRobTriggeredCount;

	[JsonIgnore]
	public int InMapId => mapPathList[inMapPathIndex];

	public bool IsArrived { get; private set; }

	[JsonIgnore]
	public EscortAgencyData AgencyData
	{
		get
		{
			Singleton<GDataManager>.Instance.escortAgencyDataDict.TryGetValue(agencyId, out var value);
			return value;
		}
	}

	[JsonIgnore]
	public EscortTaskData TaskData
	{
		get
		{
			Singleton<GDataManager>.Instance.escortTaskDataDict.TryGetValue(taskId, out var value);
			return value;
		}
	}

	[JsonIgnore]
	public EscortTaskLvData TaskLvData
	{
		get
		{
			Singleton<GDataManager>.Instance.escortTaskLvDataDict.TryGetValue(taskLvId, out var value);
			return value;
		}
	}

	[JsonIgnore]
	public int escortTaskDays
	{
		get
		{
			if (mapPathList.Count <= 1)
			{
				return 1;
			}
			int num = 0;
			for (int i = 0; i < mapPathList.Count - 1; i++)
			{
				int map_src = mapPathList[i];
				int map_desc = mapPathList[i + 1];
				int item = MapManager.GetTravelTimeBetweenMaps(map_src, map_desc).Item1;
				num += item;
			}
			return num;
		}
	}

	public void CalPath(int startMapId)
	{
		mapPathList = new List<int>();
		HashSet<int> lookedSet = new HashSet<int>();
		CalPath(startMapId, TaskData.endMapId, mapPathList, lookedSet);
	}

	private bool CalPath(int mapId, int targetMapId, List<int> resultList, HashSet<int> lookedSet)
	{
		if (!lookedSet.Add(mapId))
		{
			return false;
		}
		if (mapId == targetMapId)
		{
			resultList.Add(targetMapId);
			return true;
		}
		if (!GamePlaySingleton<EscortAgencyManager>.Instance.PortalInfoDict.TryGetValue(mapId, out var value))
		{
			Debug.LogError($"地图表没有{mapId}的传送点配置");
			return false;
		}
		resultList.Add(mapId);
		foreach (KeyValuePair<int, EscortAgencyManager.PortalInfo> item in value)
		{
			if (CalPath(item.Key, targetMapId, resultList, lookedSet))
			{
				return true;
			}
		}
		resultList.Remove(mapId);
		return false;
	}

	public void OnUpdateProgress(float value)
	{
		inMapProgress += value;
		if (inMapProgress >= 1f)
		{
			if (mapPathList == null)
			{
				Debug.LogWarning("mapPathList为空");
				return;
			}
			robNpcData = null;
			if (inMapPathIndex >= mapPathList.Count - 1)
			{
				IsArrived = true;
				GamePlaySingleton<EscortAgencyManager>.Instance.RemoveCart(id);
			}
		}
		EscortCartEntity cartEntity = GamePlaySingleton<EscortAgencyManager>.Instance.GetCartEntity(id);
		if ((bool)cartEntity)
		{
			cartEntity.SetPosWithProgress();
		}
		if (inMapProgress >= 1f && inMapPathIndex < mapPathList.Count - 1)
		{
			inMapPathIndex++;
			inMapProgress = 0f;
			if (!(MapManager.Instance == null) && MapManager.Instance.GetCurrMapId() == InMapId)
			{
				GamePlaySingleton<EscortAgencyManager>.Instance.GenCartEntity(id);
			}
		}
	}
}
