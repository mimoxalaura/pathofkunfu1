using System;
using System.Collections.Generic;
using GProject;
using GProject.Data;
using IEvent;
using UnityEngine;

public class RandomBoxManager : Singleton<RandomBoxManager>
{
	private const long refreshTiem = 1440L;

	public void Init()
	{
		InitRandomBox();
		EventSystem.UnBind(EventName.WorldTimeFrame, OnTimeChange);
		EventSystem.Bind(EventName.WorldTimeFrame, OnTimeChange);
	}

	private void OnTimeChange()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData != null && playerData.gameTime - playerData.lastRandomBoxRefreshTime >= 1440)
		{
			playerData.lastRandomBoxRefreshTime = playerData.gameTime;
			RandomSetBoxEmpty();
		}
	}

	public void ForeceSetBoxData()
	{
		RandomSetBoxEmpty();
	}

	private void InitRandomBox()
	{
		Dictionary<int, BoxPointData> dicBoxPointData = Singleton<GDataManager>.Instance.dicBoxPointData;
		if (dicBoxPointData == null)
		{
			return;
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData == null)
		{
			return;
		}
		if (playerData.getMapBoxList == null)
		{
			playerData.getMapBoxList = new List<int>();
		}
		if (playerData.getMapBoxNum == dicBoxPointData.Count)
		{
			return;
		}
		Dictionary<int, List<BoxPointData>> dicMapBoxPointData = playerData.dicMapBoxPointData;
		dicMapBoxPointData = new Dictionary<int, List<BoxPointData>>();
		foreach (BoxPointData value in dicBoxPointData.Values)
		{
			if (!playerData.getMapBoxList.Contains(value.id))
			{
				int num = (value.mapId = MapManager.GetRealMapId(value.mapId));
				int key = num;
				if (!dicMapBoxPointData.ContainsKey(key))
				{
					dicMapBoxPointData[key] = new List<BoxPointData>();
				}
				dicMapBoxPointData[key].Add(value);
			}
		}
		playerData.dicMapBoxPointData = new Dictionary<int, List<BoxPointData>>(dicMapBoxPointData);
		RandomSetBoxEmpty();
		AddRandomBoxToPlayer();
		playerData.getMapBoxNum = dicBoxPointData.Count;
	}

	private void RandomSetBoxEmpty()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData == null)
		{
			return;
		}
		Dictionary<int, List<BoxPointData>> dicMapBoxPointData = playerData.dicMapBoxPointData;
		Dictionary<int, List<BoxPointData>> dictionary = new Dictionary<int, List<BoxPointData>>(dicMapBoxPointData);
		foreach (int key in dictionary.Keys)
		{
			List<BoxPointData> tList = new List<BoxPointData>(dictionary[key]);
			tList = DisorderItems(tList);
			dicMapBoxPointData[key] = new List<BoxPointData>(tList);
		}
	}

	private void AddRandomBoxToPlayer()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData == null)
		{
			return;
		}
		Dictionary<int, List<BoxPointData>> dicMapBoxPointData = playerData.dicMapBoxPointData;
		Dictionary<int, BoxShowStyle> dicBoxShowStyle = Singleton<GDataManager>.Instance.dicBoxShowStyle;
		foreach (int key in dicMapBoxPointData.Keys)
		{
			foreach (BoxPointData item in dicMapBoxPointData[key])
			{
				Vector2 pos = item.GetPos();
				string touchSceneIconName = "";
				string touchIconName = "";
				string touchName = "随机宝箱";
				TsTouchData tsTouchData = new TsTouchData();
				if (dicBoxShowStyle.ContainsKey(item.showStyle))
				{
					touchSceneIconName = dicBoxShowStyle[item.showStyle].icon;
					touchName = dicBoxShowStyle[item.showStyle].宝箱名;
					touchIconName = dicBoxShowStyle[item.showStyle].icon_UI;
					tsTouchData.sortingOrder = ((item.sortingOrder != 0) ? item.sortingOrder : 4);
				}
				Singleton<PlayerDataManager>.Instance.AddTouchData(touchName, touchIconName, AddTouchDataType.AddTouchData_Box, item.id.ToString(), key, (int)pos.x, (int)pos.y, touchSceneIconName, tsTouchData);
			}
		}
	}

	private List<t> DisorderItems<t>(List<t> TList)
	{
		List<t> list = new List<t>();
		System.Random random = new System.Random();
		foreach (t T in TList)
		{
			list.Insert(random.Next(list.Count), T);
		}
		return list;
	}

	public void RandomBoxOperate(string boxpointId)
	{
		if (string.IsNullOrEmpty(boxpointId))
		{
			return;
		}
		int result = 0;
		if (!int.TryParse(boxpointId, out result))
		{
			return;
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData == null || playerData.dicMapBoxPointData == null)
		{
			return;
		}
		foreach (List<BoxPointData> value in playerData.dicMapBoxPointData.Values)
		{
			foreach (BoxPointData item in value)
			{
				if (item.id != result)
				{
					continue;
				}
				List<(int, int)> awards = item.GetAwards();
				if (awards != null)
				{
					foreach (var item2 in awards)
					{
						playerData.AddItem(item2.Item1, item2.Item2);
						string itemName = "未知";
						GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(item2.Item1);
						if (gItemDataById != null)
						{
							itemName = gItemDataById.道具名;
						}
						else
						{
							GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(item2.Item1);
							if (gEquipData != null)
							{
								itemName = gEquipData.道具名;
							}
						}
						GamePlaySingleton<BattleDungeonManager>.Instance.LogMonitorReward(item2.Item1, itemName, item2.Item2, BattleRewardSource.Box, $"宝箱{item.id}");
					}
				}
				TouchData data = playerData.addNewTouchData[item.mapId].Find((TouchData x) => x.specialCs == boxpointId);
				Singleton<PlayerDataManager>.Instance.RemoveTouchData(item.mapId, data, reMoveAll: true);
				playerData.getMapBoxList.Add(result);
			}
		}
	}
}
