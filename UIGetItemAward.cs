using System.Collections.Generic;
using GProject;
using UnityEngine;

public class UIGetItemAward : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("Bg/ScrollViewContent/Viewport/Content")]
	public Transform contentList;

	public GameObject obj;

	private void Awake()
	{
		obj = base.gameObject;
	}

	internal void OnShow(List<(MyItemData, long)> listAward, List<(MyEuipData, int)> listEuipData)
	{
		if (!(contentList != null))
		{
			return;
		}
		int countAward = listAward.Count;
		int countEuip = listEuipData.Count;
		int num = countAward + countEuip;
		int itemId = 0;
		if (num < 18)
		{
			num = 18;
		}
		Vector3 localPosition = contentList.localPosition;
		contentList.localPosition = new Vector3(localPosition.x, 0f);
		contentList.SimplePool(num, delegate(Transform item, int index)
		{
			int num2 = ((index < countAward) ? (-1) : (index - countAward));
			MyItemData myItemData = ((index < countAward) ? listAward[index].Item1 : null);
			MyEuipData myEuipData = ((num2 > -1 && num2 < countEuip) ? listEuipData[num2].Item1 : null);
			UIXingLiangItem component = item.GetComponent<UIXingLiangItem>();
			if (myItemData != null && (myItemData.itemId == 1001 || myItemData.itemId == 1002))
			{
				if (component != null)
				{
					component.enabled = true;
					if (myItemData.itemId == 1001)
					{
						component.SetName("修为");
						component.SetImage("item/1001");
					}
					else if (myItemData.itemId == 1002)
					{
						component.SetName("银两(文)");
						component.SetImage("item/silver");
					}
					component.SetNum(myItemData.number);
					component.SetNum(listAward[index].Item2);
				}
			}
			else
			{
				if ((bool)component)
				{
					if (myItemData == null && myEuipData == null)
					{
						component.HideNameAndNum();
						component.enabled = false;
						return;
					}
					component.enabled = true;
					if (myItemData != null)
					{
						itemId = myItemData.itemId;
						GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(itemId);
						if (gItemDataById != null)
						{
							component.SetUiData(myItemData, (int)gItemDataById.GetItemStyle(), _isXingLiang: true, ETipsOpenSource.None, 0, null, isUse: false);
						}
						else
						{
							item.gameObject.SetActive(value: false);
						}
					}
					else
					{
						itemId = listEuipData[num2].Item1.quipId;
						component.SetUiData(listEuipData[num2].Item1, 1, _isXingLiang: false, ETipsOpenSource.None, 0, null, isUse: false);
					}
					if (myItemData != null)
					{
						component.SetNum(listAward[index].Item2);
					}
					else
					{
						component.SetNum(listEuipData[num2].Item2);
					}
				}
				item.gameObject.name = itemId.ToString();
			}
		});
	}

	public void CloseUI()
	{
		UIManager.Instance.CloseUI<UIGetItemAward>();
	}
}
