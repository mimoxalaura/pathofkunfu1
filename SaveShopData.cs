using System;
using System.Collections.Generic;
using GProject;

[Serializable]
public class SaveShopData
{
	private List<object> listObj;

	public int shopId { get; set; }

	public int updateCount { get; set; }

	public long updateTime { get; set; }

	public List<MyEuipData> listEuipData { get; set; }

	public List<long> listEndTimeEuipData { get; set; }

	public List<MyItemData> listItemData { get; set; }

	public List<long> listEndTimeItemData { get; set; }

	public List<int> listShopItems { get; set; }

	public List<int> listInventory { get; set; }

	public void RemoveItemData(MyEuipData data)
	{
		if (listEuipData != null)
		{
			int num = listEuipData.IndexOf(data);
			if (num > -1)
			{
				listEuipData.RemoveAt(num);
				listEndTimeEuipData.RemoveAt(num);
			}
		}
	}

	public void AddItemData(MyEuipData data)
	{
		if (listEuipData == null)
		{
			listEuipData = new List<MyEuipData>();
			listEndTimeEuipData = new List<long>();
		}
		long item = GameManager.Instance.GetCurrentServerTime() + 86400000;
		listEndTimeEuipData.Add(item);
		listEuipData.Add(data);
	}

	public void AddItemData(MyItemData data)
	{
		if (listItemData == null)
		{
			listItemData = new List<MyItemData>();
			listEndTimeItemData = new List<long>();
		}
		long item = GameManager.Instance.GetCurrentServerTime() + 86400000;
		listEndTimeItemData.Add(item);
		listItemData.Add(data);
	}

	public void RemoveItemData(MyItemData data)
	{
		if (listItemData != null)
		{
			int num = listItemData.IndexOf(data);
			if (num > -1)
			{
				listItemData.RemoveAt(num);
				listEndTimeItemData.RemoveAt(num);
			}
		}
	}

	public void updateShopItem(int itemId, int count)
	{
		if (listShopItems == null)
		{
			listShopItems = new List<int>();
			listInventory = new List<int>();
			listShopItems.Add(itemId);
			listInventory.Add(count);
			return;
		}
		int num = listShopItems.IndexOf(itemId);
		if (num > -1)
		{
			listInventory[num] = count;
			return;
		}
		listShopItems.Add(itemId);
		listInventory.Add(count);
	}

	public int GetInventoryCount(int itemId)
	{
		int num = listShopItems.IndexOf(itemId);
		if (num > -1)
		{
			return listInventory[num];
		}
		return num;
	}

	public void AddShopItem(int itemId, int count)
	{
		if (listShopItems == null)
		{
			listShopItems = new List<int>();
			listInventory = new List<int>();
		}
		listShopItems.Add(itemId);
		listInventory.Add(count);
	}

	public void UpdateShop()
	{
		updateCount++;
		InitShop();
	}

	public void TimeToUpdateShop()
	{
		ShopData shopDataById = Singleton<GDataManager>.Instance.GetShopDataById(shopId);
		if (shopDataById == null)
		{
			return;
		}
		List<int> listUpdateTime = shopDataById.GetListUpdateTime();
		if (listUpdateTime != null && listUpdateTime.Count >= 3)
		{
			updateCount = 0;
			InitShop();
			DateTime dateTime = TimeUtil.GetDateTimeByMilliseconds(GameManager.Instance.GetCurrentServerTime());
			if (dateTime.Hour >= listUpdateTime[0] || dateTime.Minute >= listUpdateTime[1] || dateTime.Second >= listUpdateTime[2])
			{
				dateTime = TimeUtil.GetDateTimeNextDay(dateTime);
			}
			dateTime = TimeUtil.GetDateTimeByHourMinuteSecond(dateTime, listUpdateTime[0], listUpdateTime[1], listUpdateTime[2]);
			updateTime = TimeUtil.GetTotalMillisecondsByDateTime(dateTime);
		}
	}

	private void InitShop()
	{
		if (listShopItems != null)
		{
			listShopItems.Clear();
			listInventory.Clear();
		}
		if (Singleton<GDataManager>.Instance.GetShopDataById(shopId) == null)
		{
			return;
		}
		List<ShopItemData> listShopItem = Singleton<GDataManager>.Instance.GetListShopItem(shopId);
		if (listShopItem != null && listShopItem.Count > 0)
		{
			ShopItemData shopItemData = null;
			for (int i = 0; i < listShopItem.Count; i++)
			{
				shopItemData = listShopItem[i];
				AddShopItem(shopItemData.商品ID, shopItemData.库存);
			}
		}
	}

	public bool UpdateServerTime(long serverTime)
	{
		bool flag = true;
		int num = 0;
		if (listEndTimeEuipData != null && (num = listEndTimeEuipData.Count) > 0)
		{
			for (int num2 = num - 1; num2 >= 0; num2--)
			{
				if (listEndTimeEuipData[num2] <= serverTime)
				{
					listEndTimeEuipData.RemoveAt(num2);
					listEuipData.RemoveAt(num2);
				}
			}
			if (listEndTimeEuipData.Count > 0)
			{
				flag = false;
			}
		}
		if (listEndTimeItemData != null && (num = listEndTimeItemData.Count) > 0)
		{
			for (int num3 = num - 1; num3 >= 0; num3--)
			{
				if (listEndTimeItemData[num3] <= serverTime)
				{
					listEndTimeItemData.RemoveAt(num3);
					listItemData.RemoveAt(num3);
				}
			}
			if (listEndTimeItemData.Count > 0)
			{
				flag = false;
			}
		}
		if (flag)
		{
			flag = serverTime >= updateTime;
		}
		return flag;
	}

	public List<object> GetItemsBackSell()
	{
		if (listObj == null)
		{
			listObj = new List<object>();
		}
		else
		{
			listObj.Clear();
		}
		if (listEuipData != null && listEuipData.Count > 0)
		{
			listObj.AddRange(listEuipData);
		}
		if (listItemData != null && listItemData.Count > 0)
		{
			listObj.AddRange(listItemData);
		}
		return listObj;
	}

	public long GetUpdateTimeItemBackSell(int index)
	{
		int num = 0;
		if (listEndTimeEuipData != null && (num = listEndTimeEuipData.Count) > index)
		{
			return listEndTimeEuipData[index];
		}
		index -= num;
		if (listEndTimeItemData != null && listEndTimeItemData.Count > index)
		{
			return listEndTimeItemData[index];
		}
		return 0L;
	}
}
