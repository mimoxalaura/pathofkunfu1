using GProject;
using IEvent;
using UnityEngine;

public class UIGetAwardPigeonMsgContent : ViewMonoBehaviour
{
	[SerializeField]
	private Transform trans_AwardItemParent;

	private UIDefaultPigeonMsgContent defaultContent;

	private PigeonMsg msg;

	private void Awake()
	{
		defaultContent = GetComponentInChildren<UIDefaultPigeonMsgContent>();
		EventSystem.Bind<PigeonMsg>(EventName.OnReadPigeonMsg, OnReadPigeonMsg);
	}

	private void OnDestroy()
	{
		EventSystem.UnBind<PigeonMsg>(EventName.OnReadPigeonMsg, OnReadPigeonMsg);
	}

	private void OnReadPigeonMsg(PigeonMsg msg)
	{
		if (msg != this.msg)
		{
			return;
		}
		foreach (GetAwardPigeonMsgParams.ItemPair award in msg.getAwardParam.awardList)
		{
			Singleton<GDataManager>.Instance.playerData.AddItem(award.itemId, award.num);
		}
	}

	public void RefreshView(PigeonMsg msg, UIPigeonMsg uiPigeonMsg)
	{
		this.msg = msg;
		defaultContent.RefreshView(msg, uiPigeonMsg, base.gameObject);
		RefreshAwardItemList();
	}

	private void RefreshAwardItemList()
	{
		trans_AwardItemParent.SimplePool(msg.getAwardParam.awardList.Count, delegate(Transform transItem, int index)
		{
			GetAwardPigeonMsgParams.ItemPair itemPair = msg.getAwardParam.awardList[index];
			GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(itemPair.itemId);
			UIXingLiangItem component = transItem.GetComponent<UIXingLiangItem>();
			if (gItemDataById != null)
			{
				MyItemData myItemData = new MyItemData
				{
					itemId = itemPair.itemId,
					count = itemPair.num
				};
				ItemStyle itemStyle = gItemDataById.GetItemStyle();
				component.SetUiData(myItemData, (int)itemStyle);
				if (myItemData.itemId == 1001)
				{
					component.SetImage("item/1001");
				}
				else if (myItemData.itemId == 1002)
				{
					component.SetImage("item/silver");
				}
			}
			else
			{
				GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(itemPair.itemId);
				if (gEquipData != null)
				{
					component.SetUiData(gEquipData, 1);
				}
			}
		});
	}
}
