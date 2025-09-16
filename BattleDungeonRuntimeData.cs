using System.Collections.Generic;
using ActionFrame.Runtime;
using BattleScene;
using Loxodon.Framework.Bundles;
using UnityEngine;
using UnityEngine.Pool;

public class BattleDungeonRuntimeData
{
	public BattleSceneData battleScene;

	public MonsterTeamData monsterTeam;

	public BattleGroupData battleGroup;

	public List<BattleData> battleDataList;

	public ESkeletonAnimation player;

	public List<ESkeletonAnimation> actors;

	public HashSet<GameObject> touchResGoSet = new HashSet<GameObject>();

	public List<GameObject> objTouchGoList = new List<GameObject>();

	public List<BattleMapPort> mapPorts = new List<BattleMapPort>();

	private Dictionary<string, (IBundle bundle, GameObject prefab)> touchResPrefabCahceDict = new Dictionary<string, (IBundle, GameObject)>();

	private Dictionary<int, BattleRoomRuntimeData> battleRoomRuntimeDataDict = new Dictionary<int, BattleRoomRuntimeData>();

	public BattleDungeonData DungeonData { get; private set; }

	public BattleRoomRuntimeData CurrentRoom => GetBattleRoom(GetCurBattleRoomId());

	public int GetCurBattleRoomId()
	{
		int result = 0;
		if (battleGroup != null)
		{
			result = battleGroup.id;
		}
		else if (monsterTeam != null)
		{
			result = monsterTeam.id;
		}
		return result;
	}

	public void InitBattleRooms(int firstBattleGroupId, BattleDungeonData dungeonData)
	{
		DungeonData = dungeonData;
		HashSet<int> hashSet = CollectionPool<HashSet<int>, int>.Get();
		InitBattleRoom(firstBattleGroupId, hashSet);
		CollectionPool<HashSet<int>, int>.Release(hashSet);
	}

	private void InitBattleRoom(int battleRoomId, HashSet<int> lookedSet)
	{
		if (!lookedSet.Add(battleRoomId))
		{
			return;
		}
		lookedSet.Add(battleRoomId);
		BattleRoomRuntimeData battleRoomRuntimeData = new BattleRoomRuntimeData();
		bool isBossRoom = true;
		if (DungeonData != null)
		{
			isBossRoom = DungeonData.finalBattleGroupId == battleRoomId;
		}
		Dictionary<int, MapPortData> dictionary = new Dictionary<int, MapPortData>();
		battleRoomRuntimeData.Init(battleRoomId, isBossRoom, dictionary);
		battleRoomRuntimeDataDict.Add(battleRoomId, battleRoomRuntimeData);
		foreach (BattleTouchData item in Singleton<GDataManager>.Instance.GetListBattleTouchDataById(battleRoomId, 0))
		{
			if (item.mapPortData.targetBattleGroupId != 0)
			{
				dictionary.Add(item.id, item.mapPortData);
				InitBattleRoom(item.mapPortData.targetBattleGroupId, lookedSet);
			}
		}
	}

	public BattleRoomRuntimeData GetBattleRoom(int battleRoomId)
	{
		battleRoomRuntimeDataDict.TryGetValue(battleRoomId, out var value);
		return value;
	}

	public Dictionary<int, BattleRoomRuntimeData> GetAllBattleRoom()
	{
		return battleRoomRuntimeDataDict;
	}

	public GameObject GetTouchPrefab(string name)
	{
		if (!touchResPrefabCahceDict.TryGetValue(name, out (IBundle, GameObject) value))
		{
			return null;
		}
		return value.Item2;
	}

	public void AddTouchPrefabCache(string path, IBundle bundle, GameObject prefab)
	{
		touchResPrefabCahceDict[path] = (bundle, prefab);
	}

	public Dictionary<string, (IBundle bundle, GameObject prefab)> GetAllTouchPrefabCache()
	{
		return touchResPrefabCahceDict;
	}
}
