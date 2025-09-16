using System;
using System.Collections.Generic;
using GProject;
using UnityEngine;

public class ShopItemData
{
	private ItemUseType priceType;

	private int myPrice = -1;

	public int 商品ID { get; set; }

	public int id { get; set; }

	public int type { get; set; }

	public string name { get; set; }

	public int itemId { get; set; }

	public int num { get; set; }

	public int quality { get; set; }

	public int max { get; set; }

	public int purchaseLimit { get; set; }

	public int weiYi { get; set; }

	public int hbType { get; set; }

	public int hbNum { get; set; }

	public int gangRank { get; set; }

	public int areaPrestige { get; set; }

	public string skillListStr { get; set; }

	public List<(int index, string skillId)> skillList { get; set; }

	public int 所属商店 { get; set; }

	public string 商品名 { get; set; }

	public int 道具ID { get; set; }

	public int 数量 { get; set; }

	public int 库存 { get; set; }

	public bool 唯一 { get; set; }

	public string 售价 { get; set; }

	public int sect { get; set; }

	public int GetPrice()
	{
		if (myPrice != -1)
		{
			return myPrice;
		}
		string[] array = 售价.ReplaceChineseStr().ToStringArray(';');
		if (array.Length != 0)
		{
			string[] array2 = array[0].ToStringArray();
			if (array2.Length > 1)
			{
				if (!Enum.TryParse<ItemUseType>(array2[0], ignoreCase: true, out priceType))
				{
					priceType = ItemUseType.silver;
				}
				myPrice = array2[1].ToInt();
				return myPrice;
			}
		}
		myPrice = 0;
		return myPrice;
	}

	public ItemUseType GetPriceType()
	{
		return priceType;
	}

	public int GetMaxWithPurchaseLimit()
	{
		if (purchaseLimit <= 0)
		{
			return max;
		}
		PlayerData playerData2;
		PlayerData playerData = (playerData2 = Singleton<GDataManager>.Instance.playerData);
		if (playerData2.purchaseLimitRecordDict == null)
		{
			Dictionary<int, int> dictionary = (playerData2.purchaseLimitRecordDict = new Dictionary<int, int>());
		}
		playerData.purchaseLimitRecordDict.TryGetValue(id, out var value);
		return Mathf.Clamp(purchaseLimit - value, 0, max);
	}

	public List<(int index, string skillId)> GetSkillList()
	{
		if (string.IsNullOrEmpty(skillListStr))
		{
			return null;
		}
		if (skillList == null)
		{
			skillList = new List<(int, string)>();
			foreach (string item in skillListStr.ToStringList(';'))
			{
				List<string> list = item.ToStringList();
				skillList.Add((list[0].ToInt(), list[1]));
			}
		}
		return skillList;
	}

	public string GetShopItemSectName()
	{
		return GamePlaySingleton<WorldEvolutionManager>.Instance.GetSectName(sect);
	}
}
