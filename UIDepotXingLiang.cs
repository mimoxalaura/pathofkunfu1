using System.Collections.Generic;
using System.Linq;
using GProject;
using IEvent;
using PolyAndCode.UI;
using UnityEngine;
using UnityEngine.UI;

public class UIDepotXingLiang : ViewMonoBehaviour, IRecyclableScrollRectDataSource
{
	public UIDepotMain parent;

	public List<Toggle> m_myAllToggle;

	[SerializeField]
	[BindField("Item/Zb/ObjCharEquip/ImageEquipFrame/ScrollViewEquipList/Viewport/ContentEquipList/Item")]
	private GameObject m_listItem;

	[SerializeField]
	[BindField("XlTip")]
	private GameObject m_kongTip;

	[SerializeField]
	[BindField("ScrollViewEquipList")]
	private RecyclableScrollRect _recyclableScrollRect;

	[SerializeField]
	private GameObject HitArea;

	private int sellSelectIndex;

	private int m_xlindex;

	private List<object> allData = new List<object>();

	private List<MyItemData> myOtherItemList;

	private List<MyEuipData> listEquip;

	private HashSet<int> attributeSet;

	private bool isMove;

	private void Awake()
	{
		_recyclableScrollRect.DataSource = this;
		attributeSet = new HashSet<int>();
	}

	private void OnEnable()
	{
		GoPage(0);
		HitArea.SetActive(value: false);
		EventSystem.Bind<string>(EventName.DragGridBegin, OnDragGridBegin);
		EventSystem.Bind<string, UIXingLiangItem>(EventName.DragGrid, OnDragGrid);
		EventSystem.Bind<string, UIXingLiangItem>(EventName.DragGridEnd, OnDragGridEnd);
		EventSystem.Bind(EventName.UpdateBagItem, OnUpdateBagItem);
		EventSystem.Bind(EventName.OnRefreshDepotXlData, OnRefreshDepotData);
		EventSystem.Bind<int>(EventName.OnUpdateScrollViewIndex, SetIndex);
	}

	private void Start()
	{
		for (int i = 0; i < m_myAllToggle.Count; i++)
		{
			int index = i;
			m_myAllToggle[i].onValueChanged.RemoveAllListeners();
			m_myAllToggle[i].onValueChanged.AddListener(delegate(bool isOn)
			{
				OnToggleClick(isOn, index);
			});
		}
	}

	private void OnDisable()
	{
		EventSystem.UnBind<string>(EventName.DragGridBegin, OnDragGridBegin);
		EventSystem.UnBind<string, UIXingLiangItem>(EventName.DragGrid, OnDragGrid);
		EventSystem.UnBind<string, UIXingLiangItem>(EventName.DragGridEnd, OnDragGridEnd);
		EventSystem.UnBind(EventName.UpdateBagItem, OnUpdateBagItem);
		EventSystem.UnBind(EventName.OnRefreshDepotXlData, OnRefreshDepotData);
		EventSystem.UnBind<int>(EventName.OnUpdateScrollViewIndex, SetIndex);
	}

	private void OnDragGridBegin(string id)
	{
		HitArea.SetActive(value: true);
	}

	private void OnDragGrid(string ponitEnterName, UIXingLiangItem item)
	{
		if (!(item == null) && ponitEnterName == "HitArea_XL" && item.isDepotUse && item.isDepot)
		{
			int itemStyle = item.m_itemStyle;
			if (!m_myAllToggle[0].isOn)
			{
				m_myAllToggle[itemStyle].isOn = true;
			}
		}
	}

	private void OnDragGridEnd(string ponitEnterName, UIXingLiangItem item)
	{
		if (!(item == null))
		{
			if (ponitEnterName == "HitArea_XL" && item.isDepotUse && item.isDepot && AcceptGridData(item))
			{
				OnRefreshDepotView();
				EventSystem.Fire(EventName.OnRefreshDepotItemTypeData, arg1: true);
			}
			HitArea.SetActive(value: false);
		}
	}

	private bool AcceptGridData(UIXingLiangItem item)
	{
		if (item.m_itemStyle == 1)
		{
			if (item.data is MyEuipData myEuipData)
			{
				Singleton<GDataManager>.Instance.playerData.RemoveDepotItem(myEuipData);
				List<MyEuipData> equipListW = new List<MyEuipData> { myEuipData };
				Singleton<NpcManager>.Instance.AddEuipItemByNpc(equipListW, null, null);
				return true;
			}
		}
		else if (item.data is MyItemData myItemData)
		{
			Singleton<GDataManager>.Instance.playerData.RemoveDepotItem(myItemData, myItemData.count);
			List<MyItemData> miJiListW = new List<MyItemData> { myItemData };
			Singleton<NpcManager>.Instance.AddEuipItemByNpc(null, miJiListW, null);
			return true;
		}
		return false;
	}

	private void OnUpdateBagItem()
	{
		MakeItemList(m_xlindex, SetScrollViewIndex());
	}

	private void OnRefreshDepotData()
	{
		MakeItemList(m_xlindex, SetScrollViewIndex());
	}

	public void OnRefreshDepotView()
	{
		MakeItemList(m_xlindex);
	}

	public void GoPage(int index)
	{
		for (int i = 0; i < m_myAllToggle.Count; i++)
		{
			m_myAllToggle[i].GetComponent<ToggleItem>().SetTextShow(i == index);
		}
		MakeItemList(index);
	}

	private void OnToggleClick(bool isOn, int index)
	{
		if (isOn)
		{
			GoPage(index);
			parent.GoPage(index, isDepotXingLiang: false);
		}
	}

	private void GetAllData()
	{
		allData.Clear();
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		List<MyEuipData> allMyEuip = playerData.GetAllMyEuip();
		FunTool.SortListEquip(allMyEuip);
		List<MyItemData> listMyItemData = playerData.GetListMyItemData();
		for (int num = listMyItemData.Count - 1; num >= 0; num--)
		{
			if (Singleton<GDataManager>.Instance.GetGItemDataById(listMyItemData[num].itemId) == null)
			{
				listMyItemData.RemoveAt(num);
			}
		}
		FunTool.SortListItem(listMyItemData);
		allData.AddRange(listMyItemData);
		allData.AddRange(allMyEuip);
	}

	public void UpdateAttributeEquipItemData(HashSet<int> list)
	{
		if (m_xlindex == 1)
		{
			attributeSet = list;
			MakeItemList(m_xlindex);
		}
	}

	private void MakeItemList(int index, int viewSelect = 0)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		sellSelectIndex = viewSelect;
		m_xlindex = index;
		switch (index)
		{
		case 0:
			GetAllData();
			break;
		case 1:
		{
			List<MyEuipData> allMyEuip = playerData.GetAllMyEuip();
			listEquip = ((attributeSet.Count == 0) ? allMyEuip : allMyEuip.Where((MyEuipData equip) => attributeSet.Contains(equip.itemConf.等级限制)).ToList());
			break;
		}
		default:
			myOtherItemList = Singleton<PlayerDataManager>.Instance.GetListMyItemDataByType((ItemStyle)index);
			break;
		}
		_recyclableScrollRect.ReloadData();
		_recyclableScrollRect.ScrollToIndex(SetScrollViewIndex());
		m_kongTip.gameObject.SetActive(allData.Count == 0);
	}

	public int GetItemCount()
	{
		return m_xlindex switch
		{
			0 => allData.Count, 
			1 => listEquip.Count, 
			_ => myOtherItemList.Count, 
		};
	}

	private void SetIndex(int index)
	{
		sellSelectIndex = index;
	}

	private int SetScrollViewIndex()
	{
		int result = sellSelectIndex;
		if (sellSelectIndex == GetItemCount() - 1)
		{
			result = ((GetItemCount() != 0) ? (sellSelectIndex - 1) : 0);
		}
		return result;
	}

	public void SetCell(ICell cell, int index)
	{
		UIXingLiangItem uIXingLiangItem = cell as UIXingLiangItem;
		if (!uIXingLiangItem)
		{
			return;
		}
		object obj = m_xlindex switch
		{
			0 => allData[index], 
			1 => listEquip[index], 
			_ => myOtherItemList[index], 
		};
		if (obj is MyEuipData myEuipData)
		{
			int attributeOnUpEquip = FunTool.GetAttributeOnUpEquip();
			uIXingLiangItem.SetSellIndex = index;
			uIXingLiangItem.SetUiData(obj, 1, _isXingLiang: true, ETipsOpenSource.MyBag, attributeOnUpEquip, null, isUse: true, delegate
			{
				sellSelectIndex = index;
			}, isDepotXl: true);
			if (!string.IsNullOrEmpty(myEuipData.guid))
			{
				uIXingLiangItem.gameObject.name = myEuipData.guid;
			}
		}
		else
		{
			if (!(obj is MyItemData myItemData))
			{
				return;
			}
			GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(myItemData.itemId);
			if (gItemDataById != null)
			{
				uIXingLiangItem.SetSellIndex = index;
				uIXingLiangItem.SetUiData(obj, (int)gItemDataById.GetItemStyle(), _isXingLiang: true, ETipsOpenSource.MyBag, Singleton<GDataManager>.Instance.playerData.attribute, null, isUse: true, delegate
				{
					sellSelectIndex = index;
				}, isDepotXl: true);
			}
			uIXingLiangItem.gameObject.name = myItemData.itemId.ToString();
		}
	}
}
