using System.Collections.Generic;
using Manager;
using PolyAndCode.UI;
using UnityEngine;
using UnityEngine.UI;

public class UIJiaoQingSingleList : MonoBehaviour, IRecyclableScrollRectDataSource
{
	private RecyclableScrollRect _recyclableScrollRect;

	private List<int> npcIds;

	private bool inited;

	public void Init()
	{
		_recyclableScrollRect = base.transform.Find("Scroll View").GetComponent<RecyclableScrollRect>();
		_recyclableScrollRect.DataSource = this;
		inited = true;
	}

	public void SetData(JiaoQingInfo info)
	{
		if (!inited)
		{
			Init();
		}
		base.transform.Find("Text_type").GetComponent<Text>().text = info.name;
		npcIds = info.npcIds;
		npcIds.Sort(delegate(int a, int b)
		{
			if (a == b)
			{
				return 0;
			}
			IJiaoQingable jiaoQingableById = Singleton<NpcDataManager>.Instance.GetJiaoQingableById(a);
			IJiaoQingable jiaoQingableById2 = Singleton<NpcDataManager>.Instance.GetJiaoQingableById(b);
			int num = ((jiaoQingableById != null && jiaoQingableById.IsAlive()) ? 1 : 2);
			int num2 = ((jiaoQingableById2 != null && jiaoQingableById2.IsAlive()) ? 1 : 2);
			if (num == num2)
			{
				if (jiaoQingableById.jiaoQingId >= jiaoQingableById2.jiaoQingId)
				{
					return -1;
				}
				return 1;
			}
			return (num > num2) ? 1 : (-1);
		});
		_recyclableScrollRect.ReloadData();
	}

	public int GetItemCount()
	{
		return npcIds.Count;
	}

	public void SetCell(ICell cell, int index)
	{
		UIJiaoQingItem uIJiaoQingItem = cell as UIJiaoQingItem;
		if (!(uIJiaoQingItem == null))
		{
			uIJiaoQingItem.Init(npcIds[index]);
		}
	}
}
