using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using UnityEngine;

public class CaptorsEntityGenerator : Singleton<CaptorsEntityGenerator>
{
	private Dictionary<string, CaptorsEntity> allCaptorsEntity;

	public void UpdateCurrentMapAllGoOnPatrolCaptorsEntity()
	{
		ClearCaptorsEntity();
		if (allCaptorsEntity == null)
		{
			allCaptorsEntity = new Dictionary<string, CaptorsEntity>();
		}
		int mapID = MapManager.Instance.GetCurrMapId();
		List<GoOnPatrolData> curMapAllGoOnPatrolData = GamePlaySingleton<CaptorsManager>.Instance.GetCurMapAllGoOnPatrolData(mapID);
		if (curMapAllGoOnPatrolData != null && curMapAllGoOnPatrolData.Count != 0)
		{
			for (int i = 0; i < curMapAllGoOnPatrolData.Count; i++)
			{
				List<int> list = GoOnPatrolConfigController.GetGoOnPatrolConfig(curMapAllGoOnPatrolData[i].id).TimeFrame.ToIntList();
				bool isGenerator = GamePlaySingleton<CaptorsManager>.Instance.ConditionTimeHour(list[0], list[1]);
				UpdateGoOnPatrolAllCaptorsEntity(curMapAllGoOnPatrolData[i], isGenerator, isRest: true);
			}
			return;
		}
		List<GoOnPatrolConfig> list2 = GoOnPatrolConfigController.allGoOnPatrolConfig.Values.ToList().FindAll((GoOnPatrolConfig data) => data.MapID == mapID);
		for (int num = 0; num < list2.Count; num++)
		{
			GoOnPatrolData goOnPatrolData = GamePlaySingleton<CaptorsManager>.Instance.GeneratorGoOnPatrolData(list2[num]);
			Singleton<GDataManager>.Instance.playerData.m_allMapGoOnPatrolData.TryAdd(list2[num].ID, goOnPatrolData);
			List<int> list3 = list2[num].TimeFrame.ToIntList();
			bool isGenerator2 = GamePlaySingleton<CaptorsManager>.Instance.ConditionTimeHour(list3[0], list3[1]);
			UpdateGoOnPatrolAllCaptorsEntity(goOnPatrolData, isGenerator2, isRest: true);
		}
	}

	public void UpdateGoOnPatrolAllCaptorsEntity(GoOnPatrolData goOnPatrolData, bool isGenerator = false, bool isRest = false)
	{
		if (!Singleton<GDataManager>.Instance.playerData.GuideEquipWeapon || !Singleton<GDataManager>.Instance.playerData.GuideEquipWuxue || goOnPatrolData == null)
		{
			return;
		}
		List<CaptorsData> list = goOnPatrolData.allCaptors.Values.ToList();
		if (isGenerator)
		{
			for (int i = 0; i < list.Count; i++)
			{
				UpdateCaptorsEntity(goOnPatrolData, list[i], isRest);
			}
		}
	}

	private void UpdateCaptorsEntity(GoOnPatrolData goOnPatrolData, CaptorsData captorsData, bool isRest = false)
	{
		if (MapManager.Instance.GetCurrMapId() == goOnPatrolData.mapID && captorsData != null && GetCaptorsEntity(captorsData.guid) == null)
		{
			if (isRest)
			{
				GoOnPatrolConfig goOnPatrolConfig = GoOnPatrolConfigController.GetGoOnPatrolConfig(captorsData.goOnPatrolID);
				captorsData.UpdateNpcData(goOnPatrolConfig);
			}
			captorsData.isCatch = true;
			CaptorsEntity captorsEntity = GeneratorCaptorsEntity(captorsData);
			if (captorsEntity != null)
			{
				allCaptorsEntity.TryAdd(captorsData.guid, captorsEntity);
				captorsEntity.npcEntity.SetPoint(GoOnPatrolConfigController.GetCaptorsBirthPoint(captorsData.goOnPatrolID));
				captorsEntity.npcEntity.SetAgainstActive(GamePlaySingleton<CaptorsManager>.Instance.SatisfyArrest());
				captorsEntity.npcEntity.ChangeAgainst(captorsData.againstPoint);
				captorsEntity.npcEntity.StartGoOnPatrol(captorsData);
			}
		}
	}

	private CaptorsEntity GeneratorCaptorsEntity(CaptorsData captorsData)
	{
		NPCData npcData = captorsData.npcData;
		MakeNpcData data = new MakeNpcData
		{
			MyData = npcData,
			targetTran = MapManager.Instance.tran_npcRoot,
			point = npcData.point,
			myDirection = MyDirection.Down,
			mapId = GoOnPatrolConfigController.GetGoOnPatrolConfig(captorsData.goOnPatrolID).MapID,
			npcId_createType = "Captors_" + npcData.id
		};
		NpcEntity npcEntity = Singleton<NpcManager>.Instance.MakeNpcEntity(data);
		if (npcEntity == null)
		{
			return null;
		}
		return new CaptorsEntity
		{
			guid = captorsData.guid,
			npcEntity = npcEntity
		};
	}

	private CaptorsEntity GetCaptorsEntity(CaptorsData captorsData)
	{
		if (allCaptorsEntity != null)
		{
			if (!allCaptorsEntity.TryGetValue(captorsData.guid, out var value))
			{
				return null;
			}
			return value;
		}
		allCaptorsEntity = new Dictionary<string, CaptorsEntity>();
		return null;
	}

	public CaptorsEntity GetCaptorsEntity(string guid)
	{
		if (allCaptorsEntity != null)
		{
			if (!allCaptorsEntity.TryGetValue(guid, out var value))
			{
				return null;
			}
			return value;
		}
		return null;
	}

	public void ClearCaptorsEntity()
	{
		if (allCaptorsEntity == null)
		{
			return;
		}
		List<string> list = allCaptorsEntity.Keys.ToList();
		for (int i = 0; i < list.Count; i++)
		{
			if (!DeleteCaptorsEntity(list[i]))
			{
				Debug.LogError("实体对象未找到--" + list[i]);
			}
		}
		allCaptorsEntity.Clear();
	}

	public void ClearCaptorsEntity(List<CaptorsData> allCaptorsData, Action callBack = null)
	{
		if (allCaptorsEntity == null || allCaptorsData == null || allCaptorsData.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < allCaptorsData.Count; i++)
		{
			if (!allCaptorsEntity.ContainsKey(allCaptorsData[i].guid))
			{
				continue;
			}
			if (allCaptorsData[i].type == 1)
			{
				if (allCaptorsData[i].npcData.alive == 1)
				{
					CaptorsEntity entity = allCaptorsEntity[allCaptorsData[i].guid];
					List<Point> list = GoOnPatrolConfigController.GetCaptorsGoOnPatrolPoint(allCaptorsData[i].goOnPatrolID).Values.ToList();
					int currMapId = MapManager.Instance.GetCurrMapId();
					entity.npcEntity.StopMove();
					int index = i;
					entity.npcEntity.MoveTo(currMapId, list[0], NpcMoveType.Walk, delegate
					{
						allCaptorsData[index].isCatch = false;
						allCaptorsEntity.Remove(allCaptorsData[index].guid);
						Singleton<NpcManager>.Instance.DeleteNpcEntity(entity.npcEntity);
					});
				}
			}
			else
			{
				allCaptorsData[i].isCatch = false;
				DeleteCaptorsEntity(allCaptorsData[i].guid);
			}
		}
	}

	public bool DeleteCaptorsEntity(string guid)
	{
		if (allCaptorsEntity.TryGetValue(guid, out var value))
		{
			value.npcEntity.StopMove();
			DeleteCaptorEntity(guid);
			return true;
		}
		return false;
	}

	public void DeleteCaptorEntity(string guid)
	{
		if (allCaptorsEntity.TryGetValue(guid, out var value))
		{
			allCaptorsEntity.Remove(guid);
			Singleton<NpcManager>.Instance.DeleteNpcEntity(value.npcEntity);
		}
	}
}
