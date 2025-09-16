using System.Collections.Generic;
using GProject;
using Manager;
using PolyAndCode.UI;
using UnityEngine;
using UnityEngine.UI;

public class UIBetShopItemList : ViewMonoBehaviour, IRecyclableScrollRectDataSource
{
	[SerializeField]
	[BindField("Connect/Btn/CloseBtn")]
	private Button m_closeBtn;

	[SerializeField]
	[BindField("Connect/JiShou/LoopScrollViewPai")]
	private GameObject obj_LoopScrollView;

	[SerializeField]
	[BindField("Connect/JiShou/LoopScrollViewTran")]
	private Transform tran_LoopScrollViewTranPl;

	[SerializeField]
	[BindField("Connect/JiShou/item")]
	private UIPaiMaiHangItem item_paiMaiHangItem;

	[SerializeField]
	[BindField("Connect/RightItem/Tip")]
	private Text text_Tip;

	[SerializeField]
	[BindField("Connect/RightItem/LoopScrollViewTran")]
	private Transform tran_LoopScrollViewLeft;

	public Toggle[] wuToggles;

	private ItemStyle currectItemStyle = ItemStyle.Item_Zb;

	private RecyclableScrollRect nowLoopScrollRect;

	private List<PaiMaiHang> needList = new List<PaiMaiHang>();

	private int selectIndex;

	private TipsShowContect myData;

	private BetShopItemListData myBetShopItemListData;

	private List<PaiMaiHang> myItemList = new List<PaiMaiHang>();

	public int GetSelectIndex => selectIndex;

	private void Start()
	{
		m_closeBtn.onClick.AddListener(OnBtnClose);
		SetUIData();
		for (int i = 0; i < wuToggles.Length; i++)
		{
			int index = i;
			wuToggles[i].onValueChanged.RemoveAllListeners();
			wuToggles[i].onValueChanged.AddListener(delegate(bool isOn)
			{
				OnToggleWuClick(isOn, index);
			});
		}
	}

	public override void OnShow(ViewData viewData = null)
	{
		base.OnShow(viewData);
		if (viewData != null)
		{
			myData = viewData as TipsShowContect;
		}
		myBetShopItemListData = myData.m_myData as BetShopItemListData;
		myItemList = myBetShopItemListData.selectItem;
		SetUIData();
		ShowJiShouItemList();
	}

	private void OnToggleWuClick(bool isOn, int index)
	{
		for (int i = 0; i < wuToggles.Length; i++)
		{
			wuToggles[i].GetComponent<ToggleItem>().SetTextShow(isShow: false);
		}
		if (isOn)
		{
			wuToggles[index].GetComponent<ToggleItem>().SetTextShow(isShow: true);
		}
		switch (index)
		{
		case 0:
			currectItemStyle = ItemStyle.Item_Zb;
			break;
		case 1:
			currectItemStyle = ItemStyle.Item_Yp;
			break;
		case 2:
			currectItemStyle = ItemStyle.Item_Sw;
			break;
		case 3:
			currectItemStyle = ItemStyle.ITem_Yn;
			break;
		case 4:
			currectItemStyle = ItemStyle.Item_Mj;
			break;
		case 5:
			currectItemStyle = ItemStyle.Item_Cl;
			break;
		case 6:
			currectItemStyle = ItemStyle.Item_Rw;
			break;
		case 7:
			currectItemStyle = ItemStyle.Item_Qt;
			break;
		}
		SetUIData();
	}

	public void SetUIData()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		needList.Clear();
		List<string> list = new List<string>();
		foreach (PaiMaiHang allSelectItem in myBetShopItemListData.uiBetShopItem.GetAllSelectItemList())
		{
			if (allSelectItem.myEuip != null)
			{
				if (list.Contains(allSelectItem.myEuip.guid))
				{
					continue;
				}
				list.Add(allSelectItem.myEuip.guid);
			}
			if (allSelectItem.myItem != null && !list.Contains(allSelectItem.myItem._guid))
			{
				list.Add(allSelectItem.myItem._guid);
			}
		}
		foreach (PaiMaiHang myItem in myItemList)
		{
			if (myItem.myEuip != null)
			{
				if (list.Contains(myItem.myEuip.guid))
				{
					continue;
				}
				list.Add(myItem.myEuip.guid);
			}
			if (myItem.myItem != null && !list.Contains(myItem.myItem._guid))
			{
				list.Add(myItem.myItem._guid);
			}
		}
		if (currectItemStyle == ItemStyle.Item_Zb)
		{
			foreach (MyEuipData listMyEuipDatum in playerData.listMyEuipData)
			{
				if (!list.Contains(listMyEuipDatum.guid) && Singleton<GDataManager>.Instance.GetGEquipData(listMyEuipDatum.quipId) != null && listMyEuipDatum.GetSellPrice() >= 0)
				{
					PaiMaiHang paiMaiHang = new PaiMaiHang();
					paiMaiHang.myEuip = listMyEuipDatum;
					needList.Add(paiMaiHang);
				}
			}
		}
		else
		{
			foreach (MyItemData listMyItemDatum in playerData.listMyItemData)
			{
				if (list.Contains(listMyItemDatum._guid))
				{
					continue;
				}
				GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(listMyItemDatum.itemId);
				if (gItemDataById != null && currectItemStyle == gItemDataById.GetItemStyle() && (listMyItemDatum.GetSellPrice() >= 0 || listMyItemDatum.itemId == 908091))
				{
					PaiMaiHang paiMaiHang2 = new PaiMaiHang();
					paiMaiHang2.myItem = listMyItemDatum;
					if (!myItemList.Contains(paiMaiHang2))
					{
						needList.Add(paiMaiHang2);
					}
				}
			}
		}
		tran_LoopScrollViewTranPl.DestroyAllChild();
		if (needList.Count != 0 && needList.Count > 0)
		{
			selectIndex = 0;
			GameObject gameObject = Object.Instantiate(obj_LoopScrollView, tran_LoopScrollViewTranPl);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.SetActive(value: true);
			nowLoopScrollRect = gameObject.GetComponent<RecyclableScrollRect>();
			nowLoopScrollRect.DataSource = this;
			nowLoopScrollRect.ReloadData();
			nowLoopScrollRect.ScrollToIndex(0);
		}
	}

	private void ShowJiShouItemList()
	{
		tran_LoopScrollViewLeft.SimplePool(myItemList.Count, delegate(Transform trans, int index)
		{
			trans.name = $"{index}";
			LoopItem component = trans.GetComponent<LoopItem>();
			if (!(component == null))
			{
				component.SetUIData(this, myItemList[index], 2);
			}
		});
		text_Tip.text = $"（{myItemList.Count}/15）";
	}

	private void OnBtnClose()
	{
		myBetShopItemListData.uiBetShopItem?.SetSelectItem(myItemList);
		UIManager.Instance.CloseUI<UIBetShopItemList>(destroy: true);
	}

	public int GetItemCount()
	{
		return needList.Count;
	}

	public void SetCell(ICell cell, int index)
	{
		LoopItem loopItem = cell as LoopItem;
		if ((bool)loopItem)
		{
			loopItem.SetUIData(this, needList[index], 1);
		}
	}

	public void SetSelectPaiMaiItem2(PaiMaiHang uIPaiMaiHang)
	{
		if (myItemList.Count >= 15)
		{
			Singleton<LanguageManager>.Instance.ShowLanguageTips("betShopTip18");
			return;
		}
		myItemList.Add(uIPaiMaiHang);
		SetUIData();
		ShowJiShouItemList();
	}

	public void SetSelectPaiMaiItem(PaiMaiHang uIPaiMaiHang)
	{
		if (myItemList.Contains(uIPaiMaiHang))
		{
			myItemList.Remove(uIPaiMaiHang);
		}
		SetUIData();
		ShowJiShouItemList();
	}
}
