using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using IEvent;
using UnityEngine;

public class MTaskManager : GamePlaySingleton<MTaskManager>
{
	public static bool blockNormalNpcClick;

	public TaskStartNode evolutingStartNode;

	private List<TaskStartNode> allMTaskStartTriggerNode;

	private List<MTaskTriggerHandle> allMTaskStartTriggerHandle;

	private GameObject g_touchTipPrefab;

	private Dictionary<string, GameObject> currMapMTaskTriggerTips = new Dictionary<string, GameObject>();

	private static PlayerData playerData => Singleton<GDataManager>.Instance.playerData;

	private static long nowTime => Singleton<GDataManager>.Instance.playerData.gameTime;

	private static List<NPCData> NPCDataList => playerData.mTaskData.NPCDataList;

	private static Dictionary<string, MTaskNodeData> MTaskNodeDataDic => playerData.mTaskData.MTaskNodeDataDic;

	public static bool IsOnMTaskTrigger()
	{
		return GamePlaySingleton<MTaskManager>.Instance.evolutingStartNode != null;
	}

	public static void ClearMTaskTriggerState()
	{
		GamePlaySingleton<MTaskManager>.Instance.evolutingStartNode = null;
	}

	public static void SetMTaskNodeActive(string guid, bool state)
	{
		if (MTaskNodeDataDic.TryGetValue(guid, out var value))
		{
			value.isActive = state;
			if (state)
			{
				value.isFinish = false;
			}
			EventSystem.Fire(EventName.MTask_OnMTaskSwitchActive, guid, state);
		}
	}

	public static bool IsMTaskNodeActive(string guid)
	{
		if (MTaskNodeDataDic.TryGetValue(guid, out var value))
		{
			return value.isActive;
		}
		return false;
	}

	public static void FinishMTaskNode(string guid)
	{
		if (MTaskNodeDataDic.TryGetValue(guid, out var value))
		{
			value.isFinish = true;
			EventSystem.Fire(EventName.MTask_OnMTaskFinish, guid);
		}
	}

	public static bool IsFinishMTaskNode(string guid)
	{
		if (MTaskNodeDataDic.TryGetValue(guid, out var value))
		{
			return value.isFinish;
		}
		return true;
	}

	public static void EndMTask(string guid)
	{
		if (!MTaskNodeDataDic.TryGetValue(guid, out var value))
		{
			return;
		}
		value.isFinish = true;
		EventSystem.Fire(EventName.MTask_OnMTaskFinish, value.startNodeGuid);
		foreach (MTaskNodeData item in GetAllStartNodeOnTask(value.taskGuid))
		{
			item.isTaskEnd = true;
			EventSystem.Fire(EventName.MTask_OnMTaskEnd, item.startNodeGuid);
		}
	}

	public static bool IsEndMTask(string guid)
	{
		if (MTaskNodeDataDic.TryGetValue(guid, out var value))
		{
			return value.isTaskEnd;
		}
		return false;
	}

	public bool NeedShowMTaskTriggerTip(MTaskTriggerHandle handle)
	{
		if (!handle.NeedShowMTaskTriggerTip())
		{
			return false;
		}
		string guid = handle.guid;
		if (IsMTaskNodeActive(guid) && !IsFinishMTaskNode(guid))
		{
			return !IsEndMTask(guid);
		}
		return false;
	}

	public static List<MTaskNodeData> GetAllStartNodeOnTask(string taskGuid)
	{
		return MTaskNodeDataDic.Values.ToList().FindAll((MTaskNodeData d) => d.taskGuid == taskGuid);
	}

	public static NPCData GetNpcDataByIndex(int npcIndex)
	{
		if (npcIndex == 0)
		{
			return null;
		}
		npcIndex--;
		if (NPCDataList.Count <= npcIndex)
		{
			return null;
		}
		return NPCDataList[npcIndex];
	}

	public static int GetNpcIndexByData(NPCData npc)
	{
		if (npc == null)
		{
			return 0;
		}
		for (int i = 0; i < NPCDataList.Count; i++)
		{
			if (npc.guid == NPCDataList[i].guid)
			{
				return i + 1;
			}
		}
		return 0;
	}

	[ContextMenu("刷新配置（测试）", false)]
	private void RefreshAllConfig()
	{
	}

	public List<TaskStartNode> GetAllMTaskTriggerNode()
	{
		List<TaskStartNode> list = new List<TaskStartNode>();
		foreach (MTaskNodeData value in MTaskNodeDataDic.Values)
		{
			if (!value.isFinish)
			{
				TaskStartNode taskStartNode = value.GetTaskStartNode();
				if (taskStartNode != null)
				{
					list.Add(taskStartNode);
				}
			}
		}
		return list;
	}

	private void InitAllMTaskTrigger()
	{
		allMTaskStartTriggerNode = GetAllMTaskTriggerNode();
		allMTaskStartTriggerHandle = new List<MTaskTriggerHandle>();
		foreach (TaskStartNode item in allMTaskStartTriggerNode)
		{
			MTaskTriggerHandle mTaskTriggerHandle = new MTaskTriggerHandle(item);
			mTaskTriggerHandle.AddListener();
			allMTaskStartTriggerHandle.Add(mTaskTriggerHandle);
		}
	}

	private void ReleaseAllMTaskTrigger()
	{
		foreach (MTaskTriggerHandle item in allMTaskStartTriggerHandle)
		{
			item.RemoveListener();
		}
	}

	private void OnEnable()
	{
		g_touchTipPrefab = Resources.Load<GameObject>("Prefab/Common/TouchTip");
		InitAllMTaskTrigger();
		EventSystem.Bind(EventName.OnWorldGenEnd, OnWorldGenEnd);
		EventSystem.Bind<int>(EventName.WorldTimeS, OnWorldTimeHourUpdate);
		EventSystem.Bind<int, int, int>(EventName.OnEndLoadMap, OnEndLoadMap);
		EventSystem.Bind<string, bool>(EventName.MTask_OnMTaskSwitchActive, OnMTaskSwitchActive);
		EventSystem.Bind<string>(EventName.MTask_OnMTaskFinish, OnMTaskFinish);
		EventSystem.Bind<string>(EventName.MTask_OnMTaskEnd, OnMTaskEnd);
	}

	private void OnDisable()
	{
		ReleaseAllMTaskTrigger();
		EventSystem.UnBind(EventName.OnWorldGenEnd, OnWorldGenEnd);
		EventSystem.UnBind<int>(EventName.WorldTimeS, OnWorldTimeHourUpdate);
		EventSystem.UnBind<int, int, int>(EventName.OnEndLoadMap, OnEndLoadMap);
		EventSystem.UnBind<string, bool>(EventName.MTask_OnMTaskSwitchActive, OnMTaskSwitchActive);
		EventSystem.UnBind<string>(EventName.MTask_OnMTaskFinish, OnMTaskFinish);
		EventSystem.UnBind<string>(EventName.MTask_OnMTaskEnd, OnMTaskEnd);
	}

	private void OnMTaskSwitchActive(string guid, bool state)
	{
		if (state)
		{
			CreateTriggerTip(guid);
		}
		else
		{
			DelteTriggerTip(guid);
		}
	}

	private void OnMTaskFinish(string guid)
	{
		DelteTriggerTip(guid);
	}

	private void OnMTaskEnd(string guid)
	{
		DelteTriggerTip(guid);
	}

	private void OnWorldGenEnd()
	{
		playerData.InitPlayerModDataOnWorldGenEnd();
	}

	private void OnEndLoadMap(int mapId, int x, int y)
	{
		StartCoroutine(WaitWorldGenEndAndLoadMapEnd());
		UpdateMTaskTriggerTips();
	}

	public void OnWorldTimeHourUpdate(int shour)
	{
		for (int i = 0; i < shour; i++)
		{
			WorldTime.GetTimeAtTime(nowTime - (shour - i - 1) * 120, TimeUnit.S);
		}
	}

	private IEnumerator WaitWorldGenEndAndLoadMapEnd()
	{
		while (!Singleton<GDataManager>.Instance.playerData.mTaskData.finishNpcDataInit)
		{
			yield return null;
		}
		UpdateModNpcEntity();
		yield return null;
	}

	private void UpdateModNpcEntity()
	{
		int mapId = MapManager.Instance.GetCurrMapId();
		List<NPCData> list = NPCDataList.FindAll((NPCData d) => d.birthplace == mapId);
		if (list.Count == 0)
		{
			return;
		}
		foreach (NPCData item in list)
		{
			MakeNpcData data = new MakeNpcData
			{
				MyData = item,
				targetTran = MapManager.Instance.tran_npcRoot,
				point = item.point,
				myDirection = MyDirection.Down,
				mapId = item.birthplace,
				npcId_createType = "jq_" + item.touchId,
				touchId = item.touchId
			};
			Singleton<NpcManager>.Instance.MakeNpcEntity(data);
		}
	}

	private void UpdateMTaskTriggerTips()
	{
		foreach (KeyValuePair<string, GameObject> currMapMTaskTriggerTip in currMapMTaskTriggerTips)
		{
			Object.Destroy(currMapMTaskTriggerTip.Value);
		}
		currMapMTaskTriggerTips.Clear();
		foreach (MTaskTriggerHandle item in allMTaskStartTriggerHandle)
		{
			CreateTriggerTip(item.guid);
		}
	}

	private MTaskTriggerHandle GetTriggerHandle(string guid)
	{
		foreach (MTaskTriggerHandle item in allMTaskStartTriggerHandle)
		{
			if (item.guid == guid)
			{
				return item;
			}
		}
		return null;
	}

	private void CreateTriggerTip(string guid)
	{
		if (currMapMTaskTriggerTips.ContainsKey(guid))
		{
			return;
		}
		MTaskTriggerHandle triggerHandle = GetTriggerHandle(guid);
		if (triggerHandle == null || !NeedShowMTaskTriggerTip(triggerHandle))
		{
			return;
		}
		int currMapId = MapManager.Instance.GetCurrMapId();
		int triggerMap = triggerHandle.GetTriggerMap();
		if (currMapId != triggerMap)
		{
			return;
		}
		Point triggerPos = triggerHandle.GetTriggerPos();
		NPCData triggerNpc = triggerHandle.GetTriggerNpc();
		GameObject gameObject;
		if (triggerNpc != null && triggerNpc.entity != null)
		{
			gameObject = Object.Instantiate(g_touchTipPrefab);
			gameObject.transform.SetParent(triggerNpc.entity.transform);
			gameObject.transform.localPosition = new Vector3(0f, 0.55f, 0f);
			gameObject.transform.localScale = Vector3.one * 0.16f;
		}
		else
		{
			MapView curretMapView = MapManager.Instance.curretMapView;
			TileView tileView = curretMapView.GetTileView(triggerPos);
			if (tileView == null)
			{
				return;
			}
			gameObject = Object.Instantiate(g_touchTipPrefab);
			gameObject.transform.SetParent(curretMapView._transform);
			gameObject.transform.position = tileView.Postion + new Vector3(0f, 0.1f, 0f);
			gameObject.transform.localScale = Vector3.one * 0.16f;
		}
		currMapMTaskTriggerTips.Add(guid, gameObject);
	}

	private void DelteTriggerTip(string guid)
	{
		if (currMapMTaskTriggerTips.TryGetValue(guid, out var value))
		{
			Object.Destroy(value);
			currMapMTaskTriggerTips.Remove(guid);
		}
	}
}
