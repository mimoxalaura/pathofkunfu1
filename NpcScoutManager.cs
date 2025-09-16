using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using IEvent;
using UnityEngine;

public class NpcScoutManager : GamePlaySingleton<NpcScoutManager>
{
	private static NpcScoutGlobalConf _globalConfDic;

	private List<NPCData> allSrcouters = new List<NPCData>();

	private static PlayerData playerData => Singleton<GDataManager>.Instance.playerData;

	public static NpcScoutGlobalConf globalConfDic
	{
		get
		{
			_globalConfDic = _globalConfDic ?? Singleton<GDataManager>.Instance.dicNpcScoutGlobalConf[1];
			return _globalConfDic;
		}
	}

	private List<NPCData> allScoutNpc => playerData.m_nPCDataDic.Values.Where((NPCData a) => a.isScouting).ToList();

	public List<NPCData> GetAllScoutNpc()
	{
		return allScoutNpc;
	}

	public bool IsScoutNpcAdd(NPCData npc)
	{
		return npc.isScouting;
	}

	public void ScoutNpcAdd(NPCData npc)
	{
		npc.isScouting = true;
	}

	public void ScoutNpcRemove(NPCData npc)
	{
		npc.isScouting = false;
	}

	public bool SetNpcScout(NPCData npc, bool trace)
	{
		if (trace)
		{
			if (allScoutNpc.Count >= globalConfDic.ScoutLimit)
			{
				UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("NPCScout_ToggleLimit", globalConfDic.ScoutLimit), 0L);
				return false;
			}
			ScoutNpcAdd(npc);
		}
		else
		{
			ScoutNpcRemove(npc);
		}
		return true;
	}

	[ContextMenu("刷新配置（测试）", false)]
	private void RefreshAllConfig()
	{
	}

	private void Start()
	{
		CreateSrcouters();
	}

	private void OnEnable()
	{
		EventSystem.Bind<int, int, int>(EventName.OnEndLoadMap, OnEnterMap);
	}

	private void OnDisable()
	{
		EventSystem.UnBind<int, int, int>(EventName.OnEndLoadMap, OnEnterMap);
	}

	public void OnEnterMap(int mapId, int x, int y)
	{
		UpdateNpcEntity();
	}

	private void UpdateNpcEntity()
	{
		int currMapId = MapManager.Instance.GetCurrMapId();
		foreach (NPCData allSrcouter in allSrcouters)
		{
			if (allSrcouter.birthplace == currMapId && allSrcouter.entity == null)
			{
				MakeNpcData data = new MakeNpcData
				{
					MyData = allSrcouter,
					targetTran = MapManager.Instance.tran_npcRoot,
					point = allSrcouter.point,
					myDirection = MyDirection.Down,
					mapId = allSrcouter.birthplace,
					npcId_createType = "Srcout_" + allSrcouter.id,
					touchId = allSrcouter.id
				};
				Singleton<NpcManager>.Instance.MakeNpcEntity(data).SetNpcPtDaiji(b: true);
			}
		}
	}

	private void CreateSrcouters()
	{
		foreach (List<int> item in globalConfDic.ScoutPosOnMap.ToIntList2())
		{
			if (item.Count != 3)
			{
				Debug.LogError("ScoutPosOnMap error :" + globalConfDic.ScoutPosOnMap);
				continue;
			}
			int num = item[0];
			Point point = new Point(item[1], item[2]);
			NpcTempData npcData = new NpcTempData
			{
				id = num * 10,
				name = Singleton<LanguageManager>.Instance.GetTextByKey("NPCScout_ScouterName"),
				sex = 1,
				attribute = 1,
				map = num,
				point = point
			};
			NPCData temporarilyNpcData = Singleton<NpcManager>.Instance.GetTemporarilyNpcData(npcData);
			temporarilyNpcData.dialogTsID = globalConfDic.ScoutDialog;
			temporarilyNpcData.avatarName = globalConfDic.ScoutAvatar;
			allSrcouters.Add(temporarilyNpcData);
		}
	}
}
