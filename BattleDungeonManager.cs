using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using ActionFrame.Runtime;
using BattleScene;
using GProject;
using UI.UIBattleReady;
using UnityEngine;
using UnityEngine.Pool;

public class BattleDungeonManager : GamePlaySingleton<BattleDungeonManager>
{
	public BattleDungeonInitParams initParams;

	public int? testTargetBattleGroupId;

	public List<int?> testSkillIdList;

	public HashSet<int> monitorBattleRewardItemSet;

	private StreamWriter logSW;

	private Dictionary<int, long> LastBeatDungeonTimeStampDict
	{
		get
		{
			if (Singleton<GDataManager>.Instance.playerData.lastBeatDungeonTimeStampDict == null)
			{
				Singleton<GDataManager>.Instance.playerData.lastBeatDungeonTimeStampDict = new Dictionary<int, long>();
			}
			return Singleton<GDataManager>.Instance.playerData.lastBeatDungeonTimeStampDict;
		}
	}

	public long GetLastBeatDungeonTimeStamp(int dungeonId)
	{
		LastBeatDungeonTimeStampDict.TryGetValue(dungeonId, out var value);
		return value;
	}

	public void Init()
	{
		monitorBattleRewardItemSet = new HashSet<int>();
		string[] array = Resources.Load<TextAsset>("Config/MonitorRewardItemList").text.Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('\t');
			monitorBattleRewardItemSet.Add(array2[0].ToInt());
		}
		string path = Path.Combine(Application.persistentDataPath, "RewardLog.txt");
		logSW = new StreamWriter(path, append: true);
		GenMapDungeonEntry();
	}

	protected override void OnDestroy()
	{
		logSW.Close();
		logSW.Dispose();
	}

	public void GenMapDungeonEntry()
	{
		foreach (KeyValuePair<int, MapDungeonEntryData> dictMapDungeonEntryDatum in Singleton<GDataManager>.Instance.dictMapDungeonEntryData)
		{
			MapDungeonEntryData value = dictMapDungeonEntryDatum.Value;
			if (Singleton<PlayerDataManager>.Instance.GetSpecialTouchData(value.mapId, AddTouchDataType.AddTouchData_Dungeon, new Point((int)value.mapPos.x, (int)value.mapPos.y), value.id.ToString()) == null)
			{
				Singleton<PlayerDataManager>.Instance.AddTouchData(value.touchName, value.touchIconId, AddTouchDataType.AddTouchData_Dungeon, value.id.ToString(), value.mapId, (int)value.mapPos.x, (int)value.mapPos.y);
			}
		}
		foreach (KeyValuePair<int, MapPracticeRoomEntryData> dictMapPracticeRoomEntryDatum in Singleton<GDataManager>.Instance.dictMapPracticeRoomEntryData)
		{
			MapPracticeRoomEntryData value2 = dictMapPracticeRoomEntryDatum.Value;
			TsTouchData tsdata = new TsTouchData
			{
				sortingOrder = value2.touchSceneOrder,
				touchScenePosX = value2.touchScenePos.x,
				touchScenePosY = value2.touchScenePos.y
			};
			if (Singleton<PlayerDataManager>.Instance.GetSpecialTouchData(value2.mapId, AddTouchDataType.AddTouchData_PracticeRoom, new Point((int)value2.mapPos.x, (int)value2.mapPos.y), value2.id.ToString()) == null)
			{
				Singleton<PlayerDataManager>.Instance.AddTouchData(value2.touchName, value2.touchIconId, AddTouchDataType.AddTouchData_PracticeRoom, value2.id.ToString(), value2.mapId, (int)value2.mapPos.x, (int)value2.mapPos.y, value2.touchSceneId, tsdata);
			}
		}
	}

	public void EnterDungeon(int enterBattleDungeonId, Action<bool> onEndCallback = null)
	{
		initParams = default(BattleDungeonInitParams);
		List<int> allBattleGroupId = GetAllBattleGroupId(enterBattleDungeonId);
		List<NPCData> list = new List<NPCData>();
		List<BattleData> list2 = new List<BattleData>();
		foreach (int item in allBattleGroupId)
		{
			MonsterTeamData monsterTeamDataById = Singleton<GDataManager>.Instance.GetMonsterTeamDataById(item);
			if (monsterTeamDataById != null)
			{
				(List<BattleData>, List<NPCData>) tuple = BattleDataHelper.GenBattleDataListByMonsterTeam(monsterTeamDataById, jqNpc: true, item);
				Singleton<NpcManager>.Instance.RemoveHelpNpcData(monsterTeamDataById, tuple.Item2);
				list.AddRange(tuple.Item2);
				list2.AddRange(tuple.Item1);
			}
		}
		foreach (BattleData item2 in list2)
		{
			if (!item2.IsEnemy)
			{
				continue;
			}
			using (Dictionary<int, MonsterOtherRewardData>.Enumerator enumerator3 = Singleton<GDataManager>.Instance.dicMonsterOtherRewardData.GetEnumerator())
			{
				if (enumerator3.MoveNext())
				{
					KeyValuePair<int, MonsterOtherRewardData> current3 = enumerator3.Current;
					if (current3.Value.level == item2.境界等级 && current3.Value.type == item2._boss)
					{
						initParams.xiuweiReward += current3.Value.value;
					}
				}
			}
			if (item2.IsBoss)
			{
				initParams.otherZbReward = 1;
				if (initParams.otherZbJingJieList == null)
				{
					initParams.otherZbJingJieList = new List<int>();
				}
				initParams.otherZbJingJieList.Add(item2.境界等级);
			}
		}
		BattleReadyViewData data = new BattleReadyViewData
		{
			MBattleMonsterNpcData = list,
			CallBackAction = delegate
			{
				initParams.mode = BattleDungeonInitParams.Mode.Dungeon;
				initParams.dungeonId = enterBattleDungeonId;
				UIManager.Instance.GetUI<UIMain>().LoadBattleArpgScene(delegate(bool isWin)
				{
					long localTimeStamp = TimeUtil.GetLocalTimeStamp();
					LastBeatDungeonTimeStampDict[enterBattleDungeonId] = localTimeStamp;
					onEndCallback?.Invoke(isWin);
				}, sjNpc: true);
			}
		};
		UIManager.Instance.OpenUI<UIBattleReady>(data);
	}

	public void EnterBattle(int monsterTeamId, int battleSceneId, List<BattleData> battleDataList, bool randomNpc, Action<bool> onEndCallback = null)
	{
		initParams = default(BattleDungeonInitParams);
		GameManager.Instance.IsOnEndBattle = true;
		GameManager.Instance.SetListBattleData(battleDataList, monsterTeamId, battleSceneId);
		initParams.mode = BattleDungeonInitParams.Mode.SingeBattleRoom;
		initParams.monsterTeamId = monsterTeamId;
		initParams.battleSceneId = battleSceneId;
		initParams.battleDataList = battleDataList;
		Debug.LogError("进入战斗的ID：" + battleSceneId);
		UIManager.Instance.GetUI<UIMain>().LoadBattleArpgScene(onEndCallback, randomNpc);
	}

	public void EnterPracticeRoom(int id)
	{
		initParams = default(BattleDungeonInitParams);
		initParams.mode = BattleDungeonInitParams.Mode.PracticeRoom;
		List<BattleData> item = BattleDataHelper.GenBattleDataListByMonsterTeam(Singleton<GDataManager>.Instance.GetMonsterTeamDataById(1), jqNpc: false).Item1;
		for (int num = item.Count - 1; num >= 1; num--)
		{
			item.RemoveAt(num);
		}
		initParams.battleDataList = item;
		PracticeRoomSettingData practiceRoomSettingData = Singleton<GDataManager>.Instance.practiceRoomSettingData;
		initParams.battleSceneId = practiceRoomSettingData.battleSceneId;
		UIManager.Instance.GetUI<UIMain>().LoadBattleArpgScene(null, sjNpc: true);
	}

	public List<int> GetAllBattleGroupId(int battleDungeonId)
	{
		HashSet<int> hashSet = CollectionPool<HashSet<int>, int>.Get();
		List<int> result = new List<int>();
		int firstBattleGroupId = Singleton<GDataManager>.Instance.dictBattleDungeonData[battleDungeonId].firstBattleGroupId;
		GetLinkBattleGroupId(firstBattleGroupId, result, hashSet);
		CollectionPool<HashSet<int>, int>.Release(hashSet);
		return result;
	}

	private void GetLinkBattleGroupId(int battleGroupId, List<int> result, HashSet<int> lookedSet)
	{
		if (!lookedSet.Add(battleGroupId))
		{
			return;
		}
		lookedSet.Add(battleGroupId);
		result.Add(battleGroupId);
		foreach (BattleTouchData item in Singleton<GDataManager>.Instance.GetListBattleTouchDataById(battleGroupId, 0))
		{
			if (item.mapPortData.targetBattleGroupId != 0)
			{
				GetLinkBattleGroupId(item.mapPortData.targetBattleGroupId, result, lookedSet);
			}
		}
	}

	public void LogMonitorReward(IEnumerable<IStealble> list, BattleRewardSource source)
	{
		int num = 0;
		BattleGroupData battleGroup = BattleARPG.Instance.Dungeon.DungeonRuntimeData.battleGroup;
		if (battleGroup != null)
		{
			num = battleGroup.id;
		}
		string sourceInfo = $"战斗组{num}";
		foreach (IStealble item in list)
		{
			LogMonitorReward(item.GetConfId(), item.GetConfName(), item.GetCount(), source, sourceInfo);
		}
	}

	public void LogMonitorReward(int itemId, string itemName, int count, BattleRewardSource source, string sourceInfo)
	{
		if (monitorBattleRewardItemSet.Contains(itemId))
		{
			string text = string.Empty;
			switch (source)
			{
			case BattleRewardSource.None:
				text = "未知";
				break;
			case BattleRewardSource.Random:
				text = "随机掉落";
				break;
			case BattleRewardSource.Fixed:
				text = "固定掉落";
				break;
			case BattleRewardSource.Task:
				text = "任务奖励";
				break;
			case BattleRewardSource.Box:
				text = "随机宝箱";
				break;
			}
			string text2 = $"【{DateTime.Now}】 {sourceInfo} 监控到物品掉落  id:{itemId}   名称:{itemName}   数量:{count}   来源:{text}";
			DeBugHelper.Log(text2, "red");
			logSW.WriteLine(text2);
			logSW.Flush();
		}
	}
}
