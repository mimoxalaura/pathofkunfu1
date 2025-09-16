using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using GProject;
using GProject.Data;
using UnityEngine;

public class StorageBoxManager : GamePlaySingleton<StorageBoxManager>
{
	private const int houseDepotId = int.MaxValue;

	public void Init()
	{
		if (Singleton<GDataManager>.Instance.playerData.depotItemDataDic != null && Singleton<GDataManager>.Instance.playerData.depotEuipDataDic != null && Singleton<GDataManager>.Instance.playerData.addNewTouchData != null)
		{
			ReGenBoxTouchTest();
			if (Singleton<GDataManager>.Instance.playerData.depotItemDataDic == null)
			{
				Singleton<GDataManager>.Instance.playerData.depotItemDataDic = new Dictionary<int, List<MyItemData>>();
			}
			if (Singleton<GDataManager>.Instance.playerData.depotEuipDataDic == null)
			{
				Singleton<GDataManager>.Instance.playerData.depotEuipDataDic = new Dictionary<int, List<MyEuipData>>();
			}
			ProcessDepot(GetNeedProcessDepotId(Singleton<GDataManager>.Instance.playerData.depotItemDataDic), isEquip: false);
			ProcessDepot(GetNeedProcessDepotId(Singleton<GDataManager>.Instance.playerData.depotEuipDataDic), isEquip: true);
		}
		static List<int> GetNeedProcessDepotId(IDictionary depotDataDict)
		{
			List<int> list = new List<int>();
			foreach (int key in depotDataDict.Keys)
			{
				if (!Singleton<GDataManager>.Instance.prisonDataDict.ContainsKey(key) && key != int.MaxValue)
				{
					list.Add(key);
				}
			}
			return list;
		}
		static void ProcessDepot(List<int> needProcessDepotId, bool isEquip)
		{
			foreach (int item in needProcessDepotId)
			{
				IList list = (isEquip ? ((IList)Singleton<GDataManager>.Instance.playerData.depotEuipDataDic[item]) : ((IList)Singleton<GDataManager>.Instance.playerData.depotItemDataDic[item]));
				for (int num = list.Count - 1; num >= 0; num--)
				{
					object data = list[num];
					Singleton<GDataManager>.Instance.playerData.depotId = item;
					Singleton<GDataManager>.Instance.playerData.RemoveDepotItem(data);
					Singleton<GDataManager>.Instance.playerData.depotId = int.MaxValue;
					Singleton<GDataManager>.Instance.playerData.AddDepotItem(data);
				}
			}
		}
	}

	public void GenBoxTouch()
	{
		foreach (KeyValuePair<int, StorageBoxData> item in Singleton<GDataManager>.Instance.storageBoxDataDict)
		{
			Point point = FunTool.GetPoint(item.Value.posStr);
			string specialCs = $"{int.MaxValue},{item.Value.mapId}";
			Singleton<PlayerDataManager>.Instance.AddTouchData(item.Value.touchName, item.Value.touchId, AddTouchDataType.AddTouchData_HouseBox, specialCs, item.Value.mapId, point.X, point.Y);
		}
	}

	[ContextMenu("重新生成储物箱交互物", false)]
	private void ReGenBoxTouchTest()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.addNewTouchData == null)
		{
			playerData.addNewTouchData = new Dictionary<int, List<TouchData>>();
		}
		Dictionary<int, List<TouchData>> dictionary = new Dictionary<int, List<TouchData>>();
		foreach (KeyValuePair<int, List<TouchData>> addNewTouchDatum in playerData.addNewTouchData)
		{
			foreach (TouchData item in addNewTouchDatum.Value)
			{
				if (item.addTouchDataType == 6)
				{
					if (!dictionary.TryGetValue(addNewTouchDatum.Key, out var value))
					{
						value = new List<TouchData>();
						dictionary.Add(addNewTouchDatum.Key, value);
					}
					value.Add(item);
				}
			}
		}
		foreach (KeyValuePair<int, List<TouchData>> item2 in dictionary)
		{
			foreach (TouchData item3 in item2.Value)
			{
				Singleton<PlayerDataManager>.Instance.RemoveTouchData(item2.Key, item3);
			}
		}
		GenBoxTouch();
	}
}
