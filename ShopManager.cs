using System.Collections.Generic;
using IEvent;
using UnityEngine;

public class ShopManager : GamePlaySingleton<ShopManager>
{
	private static PlayerData playerData => Singleton<GDataManager>.Instance.playerData;

	private static long nowTime => Singleton<GDataManager>.Instance.playerData.gameTime;

	public static void ResetShopItemSellNum(int shopItemId)
	{
		if (playerData.m_allShopItemData.ContainsKey(shopItemId))
		{
			playerData.m_allShopItemData[shopItemId] = 0;
		}
	}

	[ContextMenu("刷新配置（测试）", false)]
	private void RefreshAllConfig()
	{
	}

	private void OnEnable()
	{
		if (playerData.m_allShopItemData == null)
		{
			playerData.m_allShopItemData = new Dictionary<int, int>();
		}
		EventSystem.Bind<int>(EventName.WorldTimeS, OnWorldTimeHourUpdate);
	}

	private void OnDisable()
	{
		EventSystem.UnBind<int>(EventName.WorldTimeS, OnWorldTimeHourUpdate);
	}

	public void OnWorldTimeHourUpdate(int shour)
	{
		for (int i = 0; i < shour; i++)
		{
			int timeAtTime = WorldTime.GetTimeAtTime(nowTime - (shour - i - 1) * 120, TimeUnit.S);
			CheckShopItemKuCunUpdate(timeAtTime);
		}
	}

	public void CheckShopItemKuCunUpdate(int sT)
	{
		int num = 4;
		if (sT == num)
		{
			foreach (GymsData value in GamePlaySingleton<GymsManager>.Instance.GetAllGymsData().Values)
			{
				foreach (int gymsShopItemId in GamePlaySingleton<GymsManager>.Instance.GetGymsShopItemIds(value.id))
				{
					ResetShopItemSellNum(gymsShopItemId);
				}
			}
		}
		Dictionary<int, ShopData> dicShopData = Singleton<GDataManager>.Instance.m_dicShopData;
		foreach (int key in dicShopData.Keys)
		{
			num = dicShopData[key].upDataTime;
			if (sT != num)
			{
				continue;
			}
			List<int> itemList = dicShopData[key].GetItemList();
			if (key == 21001)
			{
				foreach (RuntimeGangData value2 in GamePlaySingleton<GangManager>.Instance.RuntimeGangDataDict.Values)
				{
					itemList.AddRange(value2.exShopItemIdList);
				}
			}
			foreach (int item in itemList)
			{
				ResetShopItemSellNum(item);
			}
		}
	}
}
