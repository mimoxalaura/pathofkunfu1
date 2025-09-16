using System.Collections.Generic;
using GProject;
using PolyAndCode.UI;
using UnityEngine;
using UnityEngine.UI;

public class UIPaiMaiHang : ViewMonoBehaviour, IRecyclableScrollRectDataSource
{
	[SerializeField]
	[BindField("Connect/Btn/CloseBtn")]
	private Button m_closeBtn;

	[SerializeField]
	[BindField("Connect/JiShou/BtnHelper")]
	private Button btn_helpBtn1;

	[SerializeField]
	[BindField("Connect/Btn/YaoBtn")]
	private Button btn_yao;

	[SerializeField]
	[BindField("Connect/RightItem/Buy/BuyBtn")]
	private Button btn_BuyBtn;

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
	[BindField("Connect/Shop/paimaiTran")]
	private Transform tran_paiMaiList;

	[SerializeField]
	[BindField("Connect/JiShou")]
	private GameObject JiShou;

	[SerializeField]
	[BindField("Connect/Shop")]
	private GameObject Shop;

	[SerializeField]
	[BindField("Connect/RightItem")]
	private GameObject RightItem;

	[SerializeField]
	[BindField("Connect/RightItem/Buy/tip")]
	private Text text_RightTip;

	[SerializeField]
	[BindField("Connect/RightItem/Buy/UIXingliangItem")]
	private UIXingLiangItem xingliangRightItem;

	[SerializeField]
	[BindField("Connect/RightItem/Buy/MyNumYinzI/show")]
	private Text text_MyNumYinzI;

	[SerializeField]
	[BindField("Connect/RightItem/Buy/TuiYinzI/show")]
	private Text text_TuiYinzI;

	[SerializeField]
	[BindField("Connect/RightItem/Buy/name")]
	private Text text_Name;

	[SerializeField]
	[BindField("Connect/RightItem/Buy/qian")]
	private Text text_Qian;

	[SerializeField]
	[BindField("Connect/RightItem/Buy/GetYinzI/show")]
	private Text text_GetYinzI;

	[SerializeField]
	[BindField("Connect/RightItem/Buy/GetYinzI/show")]
	private Button btn_GetYinzI;

	[SerializeField]
	[BindField("Connect/Avatar/avatar/CommonRoleAvatar")]
	private SetRoleAvatar m_setRoleAvatar;

	[SerializeField]
	[BindField("Connect/Avatar/RoleName")]
	private Text m_name;

	public Toggle[] toggles;

	public Toggle[] wuToggles;

	private ItemStyle currectItemStyle = ItemStyle.Item_Zb;

	private RecyclableScrollRect nowLoopScrollRect;

	private List<PaiMaiHang> needList = new List<PaiMaiHang>();

	private PaiMaiHang mySelectUIPaiMaiHang;

	private GameObject obj_upSelect;

	private int selectIndex;

	private NPCData _mMyNpcData;

	public int GetSelectIndex => selectIndex;

	private void Start()
	{
		if (_mMyNpcData != null)
		{
			m_setRoleAvatar.SetData(_mMyNpcData.avatarName, RoleAvatarShowStrle.WholeBody);
			m_name.text = _mMyNpcData.name;
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		text_Qian.text = NumTool.GetGoldShow(playerData.sliver);
		m_closeBtn.onClick.AddListener(OnBtnClose);
		JiShou.SetActive(value: true);
		RightItem.SetActive(value: true);
		Shop.SetActive(value: false);
		SetUIData();
		for (int i = 0; i < toggles.Length; i++)
		{
			int index = i;
			toggles[i].onValueChanged.RemoveAllListeners();
			toggles[i].onValueChanged.AddListener(delegate(bool isOn)
			{
				OnToggleClick(isOn, index);
			});
		}
		for (int num = 0; num < wuToggles.Length; num++)
		{
			int index2 = num;
			wuToggles[num].onValueChanged.RemoveAllListeners();
			wuToggles[num].onValueChanged.AddListener(delegate(bool isOn)
			{
				OnToggleWuClick(isOn, index2);
			});
		}
		btn_BuyBtn.onClick.AddListener(delegate
		{
			JiShouBtn();
		});
	}

	public void SetAvatarData(NPCData nPC)
	{
		_mMyNpcData = nPC;
		if (_mMyNpcData != null)
		{
			m_setRoleAvatar.SetData(_mMyNpcData.avatarName, RoleAvatarShowStrle.WholeBody);
			m_name.text = _mMyNpcData.name;
		}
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

	private void OnToggleClick(bool isOn, int index)
	{
		for (int i = 0; i < toggles.Length; i++)
		{
			toggles[i].GetComponent<ToggleItem>().SetTextShow(isShow: false);
		}
		if (isOn)
		{
			toggles[index].GetComponent<ToggleItem>().SetTextShow(isShow: true);
		}
		if (index == 0)
		{
			JiShou.SetActive(value: true);
			RightItem.SetActive(value: true);
			Shop.SetActive(value: false);
			SetUIData();
		}
		else
		{
			JiShou.SetActive(value: false);
			RightItem.SetActive(value: false);
			Shop.SetActive(value: true);
			ShowJiShouItemList();
		}
	}

	public void SetUIData()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		needList.Clear();
		if (currectItemStyle == ItemStyle.Item_Zb)
		{
			foreach (MyEuipData listMyEuipDatum in playerData.listMyEuipData)
			{
				if (Singleton<GDataManager>.Instance.GetGEquipData(listMyEuipDatum.quipId) != null && listMyEuipDatum.GetSellPrice() >= 0)
				{
					PaiMaiHang paiMaiHang = new PaiMaiHang();
					paiMaiHang.myEuip = listMyEuipDatum;
					paiMaiHang.NPC = _mMyNpcData;
					needList.Add(paiMaiHang);
				}
			}
		}
		else
		{
			foreach (MyItemData listMyItemDatum in playerData.listMyItemData)
			{
				GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(listMyItemDatum.itemId);
				if (gItemDataById != null && currectItemStyle == gItemDataById.GetItemStyle() && listMyItemDatum.GetSellPrice() >= 0)
				{
					PaiMaiHang paiMaiHang2 = new PaiMaiHang();
					paiMaiHang2.myItem = listMyItemDatum;
					paiMaiHang2.NPC = _mMyNpcData;
					needList.Add(paiMaiHang2);
				}
			}
		}
		tran_LoopScrollViewTranPl.DestroyAllChild();
		if (needList.Count == 0)
		{
			RightItem.SetActive(value: false);
			mySelectUIPaiMaiHang = null;
			return;
		}
		RightItem.SetActive(value: true);
		if (needList.Count > 0)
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
		PlayerData player = Singleton<GDataManager>.Instance.playerData;
		tran_paiMaiList.SimplePool(5, delegate(Transform trans, int index)
		{
			trans.name = $"{index}";
			UIPaiMaiHangItem2 component = trans.GetComponent<UIPaiMaiHangItem2>();
			if (!(component == null))
			{
				component.SetUIData(this, index + 1, player.jiShowItemList.ContainsKey(index + 1) ? player.jiShowItemList[index + 1] : null);
			}
		});
	}

	private void OnBtnClose()
	{
		UIManager.Instance.CloseUI<UIPaiMaiHang>(destroy: true);
	}

	public int GetItemCount()
	{
		return needList.Count;
	}

	public void SetCell(ICell cell, int index)
	{
		UIPaiMaiHangItem uIPaiMaiHangItem = cell as UIPaiMaiHangItem;
		if ((bool)uIPaiMaiHangItem)
		{
			uIPaiMaiHangItem.SetUIData(this, needList[index], index);
		}
	}

	public void SetSelectPaiMaiItem(PaiMaiHang uIPaiMaiHang, GameObject select, int index)
	{
		mySelectUIPaiMaiHang = uIPaiMaiHang;
		if (null != obj_upSelect && select != obj_upSelect)
		{
			obj_upSelect.SetActive(value: false);
		}
		obj_upSelect = select;
		selectIndex = index;
		if (uIPaiMaiHang.myEuip != null)
		{
			GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(uIPaiMaiHang.myEuip.quipId);
			if (gEquipData != null)
			{
				text_MyNumYinzI.text = "1";
				text_TuiYinzI.text = ((gEquipData.suitablePrice == 0) ? "10" : gEquipData.suitablePrice.ToString());
				text_Name.text = gEquipData.道具名;
				text_GetYinzI.text = text_TuiYinzI.text;
				text_RightTip.text = gEquipData.text;
				xingliangRightItem.SetUiData(uIPaiMaiHang.myEuip, 1);
			}
		}
		else if (uIPaiMaiHang.myItem != null)
		{
			GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(uIPaiMaiHang.myItem.itemId);
			if (gItemDataById != null)
			{
				text_MyNumYinzI.text = uIPaiMaiHang.myItem.count.ToString();
				text_TuiYinzI.text = ((gItemDataById.suitablePrice == 0) ? "10" : gItemDataById.suitablePrice.ToString());
				text_Name.text = gItemDataById.道具名;
				text_GetYinzI.text = text_TuiYinzI.text;
				text_RightTip.text = gItemDataById.text;
				xingliangRightItem.SetUiData(uIPaiMaiHang.myItem, (int)gItemDataById.GetItemStyle(), _isXingLiang: true);
			}
		}
		btn_GetYinzI.onClick.RemoveAllListeners();
		btn_GetYinzI.onClick.AddListener(delegate
		{
			UISelectNum.OpenView(new UISelectNum.SelectNumInfo
			{
				action_callback = delegate(int num)
				{
					text_GetYinzI.text = ((num == 0) ? "1" : num.ToString());
				},
				pressStepNum = 10,
				titleStr = Singleton<LanguageManager>.Instance.GetTextByKey("UIPaiMaiHangTip_5"),
				nameStr = Singleton<LanguageManager>.Instance.GetTextByKey("betShopTip3"),
				comfirmStr = Singleton<LanguageManager>.Instance.GetTextByKey("betShopTip4"),
				go = base.gameObject
			}, 20010);
		});
	}

	public void JiShouBtn()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		int num = 0;
		for (int i = 1; i < 6; i++)
		{
			if (playerData.jiShowItemList.ContainsKey(i) && playerData.jiShowItemList[i] != null)
			{
				num++;
			}
		}
		if (num < 5)
		{
			if (mySelectUIPaiMaiHang.myEuip != null)
			{
				mySelectUIPaiMaiHang.myEuip.paiNum = 1L;
				mySelectUIPaiMaiHang.myEuip.paiTime = playerData.gameTime;
				mySelectUIPaiMaiHang.myEuip.paiPlayerNum = text_GetYinzI.text;
				if (playerData.listMyEuipData.Contains(mySelectUIPaiMaiHang.myEuip))
				{
					playerData.listMyEuipData.Remove(mySelectUIPaiMaiHang.myEuip);
				}
				GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(mySelectUIPaiMaiHang.myEuip.quipId);
				if (gEquipData != null)
				{
					if (gEquipData.suitablePrice == 0)
					{
						gEquipData.suitablePrice = 10;
					}
					if (gEquipData.maxPrice == 0)
					{
						gEquipData.maxPrice = 1000;
					}
				}
				long.TryParse(mySelectUIPaiMaiHang.myEuip.paiPlayerNum, out var result);
				if (result > 0 && result <= gEquipData.suitablePrice / 2)
				{
					mySelectUIPaiMaiHang.myEuip.paiSuccessTime = WorldTime.Standard_day;
				}
				else if (result > gEquipData.suitablePrice / 2 && result <= gEquipData.suitablePrice)
				{
					int num2 = Random.Range(1, 4);
					mySelectUIPaiMaiHang.myEuip.paiSuccessTime = WorldTime.Standard_day * num2;
				}
				else if (result > gEquipData.suitablePrice && result <= gEquipData.maxPrice)
				{
					int num3 = Random.Range(4, 6);
					mySelectUIPaiMaiHang.myEuip.paiSuccessTime = WorldTime.Standard_day * num3;
				}
				else
				{
					mySelectUIPaiMaiHang.myEuip.paiSuccessTime = -1L;
				}
			}
			else
			{
				if (mySelectUIPaiMaiHang.myItem != null)
				{
					mySelectUIPaiMaiHang.myItem.paiNum = mySelectUIPaiMaiHang.myItem.count;
					mySelectUIPaiMaiHang.myItem.paiTime = playerData.gameTime;
					mySelectUIPaiMaiHang.myItem.paiPlayerNum = text_GetYinzI.text;
					if (playerData.listMyItemData.Contains(mySelectUIPaiMaiHang.myItem))
					{
						playerData.listMyItemData.Remove(mySelectUIPaiMaiHang.myItem);
					}
				}
				GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(mySelectUIPaiMaiHang.myItem.itemId);
				if (gItemDataById != null)
				{
					if (gItemDataById.suitablePrice == 0)
					{
						gItemDataById.suitablePrice = 10;
					}
					if (gItemDataById.maxPrice == 0)
					{
						gItemDataById.maxPrice = 1000;
					}
				}
				long.TryParse(mySelectUIPaiMaiHang.myItem.paiPlayerNum, out var result2);
				if (result2 > 0 && result2 <= gItemDataById.suitablePrice / 2)
				{
					mySelectUIPaiMaiHang.myItem.paiSuccessTime = WorldTime.Standard_day;
				}
				else if (result2 > gItemDataById.suitablePrice / 2 && result2 <= gItemDataById.suitablePrice)
				{
					int num4 = Random.Range(1, 4);
					mySelectUIPaiMaiHang.myItem.paiSuccessTime = WorldTime.Standard_day * num4;
				}
				else if (result2 > gItemDataById.suitablePrice && result2 <= gItemDataById.maxPrice)
				{
					int num5 = Random.Range(4, 6);
					mySelectUIPaiMaiHang.myItem.paiSuccessTime = WorldTime.Standard_day * num5;
				}
				else
				{
					mySelectUIPaiMaiHang.myItem.paiSuccessTime = -1L;
				}
			}
			for (int j = 1; j < 6; j++)
			{
				if (playerData.jiShowItemList.ContainsKey(j))
				{
					if (playerData.jiShowItemList[j] == null)
					{
						playerData.jiShowItemList[j] = mySelectUIPaiMaiHang;
						break;
					}
					continue;
				}
				playerData.jiShowItemList[j] = mySelectUIPaiMaiHang;
				break;
			}
			SetUIData();
			Singleton<LanguageManager>.Instance.ShowTipsByLanguage("UIPaiMaiHangTip_2");
		}
		else
		{
			Singleton<LanguageManager>.Instance.ShowTipsByLanguage("UIPaiMaiHangTip_1");
		}
	}
}
