using System;
using System.Collections.Generic;
using GProject;

public class ShopData
{
	private List<int> listUpdateTime;

	private bool relatedUpdateCount;

	private int price = -1;

	private ItemUseType priceType;

	public int ID { get; set; }

	public int id { get; set; }

	public string name { get; set; }

	public int type { get; set; }

	public int upDataTime { get; set; }

	public string itemList { get; set; }

	public string itemList_sandBox { get; set; }

	public int areaPrestige { get; set; }

	public string 名称 { get; set; }

	public string 类型 { get; set; }

	public string 进货时间 { get; set; }

	public string 补货费用 { get; set; }

	public List<int> GetItemList()
	{
		if (Singleton<GDataManager>.Instance.playerData.isSandBoxMode)
		{
			return itemList_sandBox.ToIntList(';');
		}
		return itemList.ToIntList(';');
	}

	public List<int> GetListUpdateTime()
	{
		if (listUpdateTime == null)
		{
			listUpdateTime = 进货时间.ToIntList(':');
		}
		return listUpdateTime;
	}

	public (int, ItemUseType, bool) GetUpdatePrice()
	{
		if (price == -1)
		{
			price = 10000;
			补货费用 = 补货费用.ReplaceChineseStr().Replace(";", string.Empty);
			if (!string.IsNullOrEmpty(补货费用))
			{
				string[] array = 补货费用.ToStringArray();
				if (array.Length > 1)
				{
					if (!Enum.TryParse<ItemUseType>(array[0], ignoreCase: true, out priceType))
					{
						priceType = ItemUseType.silver;
					}
					array = array[1].Split('*');
					relatedUpdateCount = array.Length > 1;
					if (array.Length != 0)
					{
						price = array[0].ToInt();
					}
				}
			}
		}
		return (price, priceType, relatedUpdateCount);
	}
}
