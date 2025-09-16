using GProject;
using PolyAndCode.UI;
using UnityEngine;
using UnityEngine.UI;

public class LoopItem : ViewMonoBehaviour, ICell
{
	[SerializeField]
	[BindField("UIXingliangItem")]
	private UIXingLiangItem xingliangItem;

	[SerializeField]
	[BindField("UIXingliangItem/Button")]
	private Button btn_JiChunBtn;

	[SerializeField]
	[BindField("name")]
	private Text text_name;

	private PaiMaiHang myPaiMaiHang;

	private UIBetShopItemList myUiBetShopItemList;

	private int myIndex;

	public void SetUIData(UIBetShopItemList uiBetShopItemList, PaiMaiHang paiMaiHang, int index)
	{
		base.gameObject.SetActive(value: true);
		myPaiMaiHang = paiMaiHang;
		myIndex = index;
		myUiBetShopItemList = uiBetShopItemList;
		if (myPaiMaiHang.myEuip != null)
		{
			xingliangItem.SetUiData(myPaiMaiHang.myEuip, 1);
			GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(myPaiMaiHang.myEuip.quipId);
			if (gEquipData != null)
			{
				text_name.text = gEquipData.道具名;
			}
		}
		else if (myPaiMaiHang.myItem != null)
		{
			GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(myPaiMaiHang.myItem.itemId);
			if (gItemDataById != null)
			{
				xingliangItem.SetUiData(myPaiMaiHang.myItem, (int)gItemDataById.GetItemStyle(), _isXingLiang: true);
				text_name.text = gItemDataById.道具名;
			}
		}
		btn_JiChunBtn.onClick.RemoveAllListeners();
		btn_JiChunBtn.onClick.AddListener(delegate
		{
			if (myIndex == 1)
			{
				myUiBetShopItemList?.SetSelectPaiMaiItem2(myPaiMaiHang);
			}
			else
			{
				myUiBetShopItemList?.SetSelectPaiMaiItem(myPaiMaiHang);
			}
		});
	}
}
