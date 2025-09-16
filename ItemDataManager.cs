using System.Collections.Generic;
using GProject;
using UnityEngine;

public class ItemDataManager : Singleton<ItemDataManager>
{
	public MyItemData GetMyItemData(int itemId, int count = 1)
	{
		GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(itemId);
		if (gItemDataById == null)
		{
			return null;
		}
		MyItemData myItemData = new MyItemData();
		myItemData.itemId = itemId;
		myItemData.count = count;
		if (gItemDataById.GetItemStyle() == ItemStyle.Item_Mj)
		{
			if (gItemDataById.使用效果.IsNullOrZero())
			{
				Debug.LogError($"秘籍使用效果错误: {itemId}");
				return null;
			}
			List<int> list = gItemDataById.使用效果.ToIntList(';');
			if (list != null && list.Count == 2 && list[0] == 1)
			{
				myItemData.AddSkillList();
			}
		}
		return myItemData;
	}
}
