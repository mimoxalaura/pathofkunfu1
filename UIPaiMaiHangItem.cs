using GProject;
using PolyAndCode.UI;
using UnityEngine;
using UnityEngine.UI;

public class UIPaiMaiHangItem : ViewMonoBehaviour, ICell
{
	[SerializeField]
	[BindField("UIXingliangItem")]
	private UIXingLiangItem xingliangItem;

	[SerializeField]
	[BindField("UIXingliangItem/Button")]
	private Button btn_JiChunBtn;

	[SerializeField]
	[BindField("YaoBtn/select")]
	private GameObject obj_Select;

	[SerializeField]
	[BindField("name")]
	private Text text_name;

	private PaiMaiHang myPaiMaiHang;

	private UIPaiMaiHang myUIPaiMaiHang;

	private int myIndex;

	private void OnEnable()
	{
	}

	public void SetUIData(UIPaiMaiHang uIPaiMaiHang, PaiMaiHang paiMaiHang, int index)
	{
		base.gameObject.SetActive(value: true);
		myUIPaiMaiHang = uIPaiMaiHang;
		myPaiMaiHang = paiMaiHang;
		myIndex = index;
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
		obj_Select.SetActive(myUIPaiMaiHang.GetSelectIndex == index);
		if (myUIPaiMaiHang.GetSelectIndex == index)
		{
			myUIPaiMaiHang.SetSelectPaiMaiItem(myPaiMaiHang, obj_Select, myIndex);
		}
		btn_JiChunBtn.onClick.RemoveAllListeners();
		btn_JiChunBtn.onClick.AddListener(delegate
		{
			obj_Select.SetActive(value: true);
			myUIPaiMaiHang.SetSelectPaiMaiItem(myPaiMaiHang, obj_Select, myIndex);
		});
	}

	private void OnBtnClose()
	{
		UIManager.Instance.CloseUI<UIFinshing>(destroy: true);
	}
}
