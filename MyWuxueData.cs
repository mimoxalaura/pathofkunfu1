using System;
using System.Collections.Generic;

[Serializable]
public class MyWuxueData
{
	private List<WuxueItemData> listOpenWuxueItem;

	private static Dictionary<int, int> dicWuxueItemOpen;

	public int id { get; set; }

	public int level { get; set; }

	public void UpLevel()
	{
		level++;
		GetOpenWuxueItem(needReset: true);
	}

	public List<WuxueItemData> GetOpenWuxueItem(bool needReset = false)
	{
		if (dicWuxueItemOpen == null)
		{
			dicWuxueItemOpen = new Dictionary<int, int>();
		}
		if (listOpenWuxueItem == null)
		{
			listOpenWuxueItem = new List<WuxueItemData>(10);
		}
		else
		{
			if (!needReset)
			{
				return listOpenWuxueItem;
			}
			listOpenWuxueItem.Clear();
		}
		WuxueLevelData wuxueLevelData = null;
		WuxueItemData wuxueItemData = null;
		int num = id * 100;
		int num2 = 10;
		for (int i = 1; i <= num2; i++)
		{
			wuxueLevelData = Singleton<GDataManager>.Instance.GetWuxueLevelData(num + i);
			if (wuxueLevelData.open <= 0)
			{
				continue;
			}
			wuxueItemData = Singleton<GDataManager>.Instance.GetWuxueItemData(wuxueLevelData.open);
			if (wuxueItemData != null)
			{
				if (i <= level && !listOpenWuxueItem.Contains(wuxueItemData))
				{
					listOpenWuxueItem.Add(wuxueItemData);
				}
				dicWuxueItemOpen[wuxueItemData.id] = i;
			}
		}
		return listOpenWuxueItem;
	}

	public int GetOpenLevel(int id)
	{
		int value = 1;
		if (dicWuxueItemOpen != null)
		{
			dicWuxueItemOpen.TryGetValue(id, out value);
		}
		return value;
	}

	public bool IsOpenWuxueItem(WuxueItemData wuxueItemData)
	{
		GetOpenWuxueItem();
		return listOpenWuxueItem.Contains(wuxueItemData);
	}
}
