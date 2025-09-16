using System.Collections.Generic;
using GProject.Data;
using IEvent;
using UnityEngine;
using UnityEngine.Pool;

public class KillerOrgManager : MonoSingleton<KillerOrgManager>
{
	public KillerOrgInfo OrgInfo
	{
		get
		{
			PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
			return playerData.killerOrgInfo ?? (playerData.killerOrgInfo = new KillerOrgInfo());
		}
	}

	public void Init()
	{
	}

	private void OnEnable()
	{
		EventSystem.Bind<int, int, int>(EventName.OnEndLoadMap, OnEndLoadMap);
		EventSystem.Bind<int>(EventName.WorldTimeS, OnWorldTimeS);
		EventSystem.Bind<int>(EventName.OnAddItem, OnAddItem);
		EventSystem.Bind<NPCData>(EventName.NpcDestroy, OnKillNpc);
	}

	private void OnDisable()
	{
		EventSystem.UnBind<int, int, int>(EventName.OnEndLoadMap, OnEndLoadMap);
		EventSystem.UnBind<int>(EventName.WorldTimeS, OnWorldTimeS);
		EventSystem.UnBind<int>(EventName.OnAddItem, OnAddItem);
		EventSystem.UnBind<NPCData>(EventName.NpcDestroy, OnKillNpc);
	}

	private void OnEndLoadMap(int mapId, int x, int y)
	{
		if (OrgInfo.npcDict.TryGetValue(mapId, out var value))
		{
			value.SetPoint(value.point, value.birthplace, warpEntity: true);
		}
	}

	private void OnWorldTimeS(int sNum)
	{
		HandleFindNpc();
		HandleKillNpc();
	}

	private void OnAddItem(int itemId)
	{
		OrgInfo.task?.OnAddItem(itemId);
	}

	private void OnKillNpc(NPCData npcData)
	{
		OrgInfo.task?.OnKillNpc(npcData);
	}

	private void HandleKillNpc()
	{
		long gameTime = Singleton<GDataManager>.Instance.playerData.gameTime;
		List<int> list = CollectionPool<List<int>, int>.Get();
		foreach (KeyValuePair<int, KillerOrgInfo.KillNpcInfo> item in OrgInfo.killNpcDict)
		{
			if (gameTime >= item.Value.timeStamp)
			{
				list.Add(item.Key);
			}
		}
		foreach (int item2 in list)
		{
			OrgInfo.killNpcDict.Remove(item2);
			NPCData npcData = FunTool.GetNpcData(item2);
			MapConfig mapConfig = Singleton<GDataManager>.Instance.dicMapConfig[npcData.birthplace];
			PigeonMsgHelper.SendPigeonMsg(PigeonMsg.Type.Default, npcData.name + "已被杀", $"{npcData.name}已于{mapConfig.地图名称}({npcData.point.X},{npcData.point.Y})被击杀，钱货两讫。", GetRandomKillOrgNpc());
			npcData.Kill();
		}
		CollectionPool<List<int>, int>.Release(list);
	}

	private void HandleFindNpc()
	{
		long gameTime = Singleton<GDataManager>.Instance.playerData.gameTime;
		List<int> list = CollectionPool<List<int>, int>.Get();
		foreach (KeyValuePair<int, KillerOrgInfo.FindNpcInfo> item in OrgInfo.findNpcDict)
		{
			if (gameTime >= item.Value.timeStamp)
			{
				list.Add(item.Key);
			}
		}
		foreach (int item2 in list)
		{
			OrgInfo.findNpcDict.Remove(item2);
		}
		CollectionPool<List<int>, int>.Release(list);
	}

	public NPCData GetRandomKillOrgNpc()
	{
		List<int> list = CollectionPool<List<int>, int>.Get();
		foreach (KeyValuePair<int, NPCData> item in OrgInfo.npcDict)
		{
			list.Add(item.Key);
		}
		int index = Random.Range(0, list.Count);
		int key = list[index];
		NPCData result = OrgInfo.npcDict[key];
		CollectionPool<List<int>, int>.Release(list);
		return result;
	}

	public void GenNpc()
	{
		Singleton<GDataManager>.Instance.LoadListNameData();
		foreach (KeyValuePair<int, KillerOrgNpcData> item in Singleton<GDataManager>.Instance.killerOrgNpcDataDict)
		{
			KillerOrgNpcData value = item.Value;
			int num = Random.Range(1, 2);
			(string, string) aRangeName = Singleton<GDataManager>.Instance.GetARangeName(num == 1);
			NpcTempData npcData = new NpcTempData
			{
				id = value.id,
				name = aRangeName.Item1 + aRangeName.Item2 + "\n【探花接头人】",
				sex = num,
				attribute = 6,
				map = value.mapId,
				point = value.pos
			};
			NPCData temporarilyNpcData = Singleton<NpcManager>.Instance.GetTemporarilyNpcData(npcData);
			temporarilyNpcData.dialogTsID = 500;
			OrgInfo.npcDict.Add(value.mapId, temporarilyNpcData);
			DeBugHelper.Log($"生成杀手组织Npc数据,{temporarilyNpcData.birthplace},{temporarilyNpcData.point},{temporarilyNpcData.name}", "red");
		}
	}

	public void FindNpc(int npcId, int dayNum)
	{
		if (!OrgInfo.findNpcDict.TryGetValue(npcId, out var value))
		{
			long gameTimeStampByAddTime = WorldTime.GetGameTimeStampByAddTime(0, 0, dayNum, 0);
			value = new KillerOrgInfo.FindNpcInfo
			{
				npcId = npcId,
				timeStamp = gameTimeStampByAddTime
			};
			OrgInfo.findNpcDict.Add(npcId, value);
			DeBugHelper.Log($"追索寻人:{npcId}", "red");
		}
	}

	public void KillNpc(int npcId)
	{
		if (!OrgInfo.killNpcDict.TryGetValue(npcId, out var value))
		{
			int num = Random.Range(1, 4);
			num = 1;
			long gameTimeStampByAddTime = WorldTime.GetGameTimeStampByAddTime(0, 0, num, 0);
			value = new KillerOrgInfo.KillNpcInfo
			{
				npcId = npcId,
				timeStamp = gameTimeStampByAddTime
			};
			OrgInfo.killNpcDict.Add(npcId, value);
			DeBugHelper.Log($"买凶杀人:{npcId}", "red");
		}
	}

	public void ChangePrestige(int num)
	{
		OrgInfo.prestige += num;
		OrgInfo.prestige = Mathf.Clamp(OrgInfo.prestige, 0, int.MaxValue);
		OrgInfo.prestigeLv = GetPrestigeLv(OrgInfo.prestige);
		if (num >= 0)
		{
			UIManager.Instance.ShowGetItemAddToList(null, $"探花声望+ {num}", 0L);
		}
		else
		{
			UIManager.Instance.ShowGetItemAddToList(null, $"探花声望- {Mathf.Abs(num)}", 0L);
		}
	}

	public int GetPrestigeLv(int prestige)
	{
		return 0;
	}

	public void GenRandomTask()
	{
		Dictionary<int, KillerOrgTaskData> killerOrgTaskDataDict = Singleton<GDataManager>.Instance.killerOrgTaskDataDict;
		List<int> list = CollectionPool<List<int>, int>.Get();
		foreach (KeyValuePair<int, KillerOrgTaskData> item in killerOrgTaskDataDict)
		{
			list.Add(item.Key);
		}
		int id = list[Random.Range(0, list.Count)];
		KillerOrgTask killerOrgTask = new KillerOrgTask();
		killerOrgTask.OnCreate(id);
		OrgInfo.task = killerOrgTask;
		CollectionPool<List<int>, int>.Release(list);
	}

	public void GenFixedTask()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.JiaoQing == null)
		{
			return;
		}
		Dictionary<int, NPCData> dictionary = CollectionPool<Dictionary<int, NPCData>, KeyValuePair<int, NPCData>>.Get();
		foreach (KeyValuePair<string, List<int>> item in playerData.JiaoQing)
		{
			foreach (int item2 in item.Value)
			{
				NPCData npcData = FunTool.GetNpcData(item2);
				dictionary.Add(item2, npcData);
			}
		}
		if (dictionary.Count != 0)
		{
			foreach (KeyValuePair<int, KillerOrgTaskData> item3 in Singleton<GDataManager>.Instance.killerOrgTaskDataDict)
			{
				KillerOrgTaskData value = item3.Value;
				if (value.GetParamList()[0] == 1)
				{
					KillerOrgTask killerOrgTask = new KillerOrgTask();
					killerOrgTask.OnCreate(value.id, dictionary);
					OrgInfo.task = killerOrgTask;
					break;
				}
			}
		}
		CollectionPool<Dictionary<int, NPCData>, KeyValuePair<int, NPCData>>.Release(dictionary);
	}

	public int GetValidNpc(Dictionary<int, NPCData> npcDict = null)
	{
		List<int> list = CollectionPool<List<int>, int>.Get();
		HashSet<int> hashSet = CollectionPool<HashSet<int>, int>.Get();
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (npcDict == null)
		{
			npcDict = playerData.m_nPCDataDic;
		}
		foreach (NPCData item in playerData.m_TeamNpc)
		{
			hashSet.Add(item.id);
		}
		foreach (KeyValuePair<int, NPCData> item2 in npcDict)
		{
			NPCData value = item2.Value;
			if (value.IsAlive() && value.dialogTsID == 0 && !hashSet.Contains(value.id))
			{
				list.Add(item2.Key);
			}
		}
		if (list.Count == 0)
		{
			Debug.LogError("不存在合法npc id可获取");
			return 0;
		}
		int index = Random.Range(0, list.Count);
		int result = list[index];
		CollectionPool<List<int>, int>.Release(list);
		CollectionPool<HashSet<int>, int>.Release(hashSet);
		return result;
	}
}
