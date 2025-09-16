using System.Collections.Generic;
using System.Linq;
using GProject;
using IEvent;
using PolyAndCode.UI;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.UI;

public class UIDepot : ViewMonoBehaviour, IRecyclableScrollRectDataSource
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

	private int m_xlindex;

	private int sellSelectIndex;

	[SerializeField]
	private Button btn_OneKeyTakeOut;

	private List<object> allData = new List<object>();

	private List<MyItemData> myOtherItemList;

	private List<MyEuipData> listEquip;

	private HashSet<int> attributeSet;

	private void Awake()
	{
		_recyclableScrollRect.DataSource = this;
		attributeSet = new HashSet<int>();
		btn_OneKeyTakeOut.onClick.AddListener(delegate
		{
			List<object> list = m_xlindex switch
			{
				0 => allData, 
				1 => listEquip.Cast<object>().ToList(), 
				_ => myOtherItemList.Cast<object>().ToList(), 
			};
			if (list.Count != 0)
			{
				List<MyEuipData> list2 = CollectionPool<List<MyEuipData>, MyEuipData>.Get();
				for (int num = list.Count - 1; num >= 0; num--)
				{
					object obj = list[num];
					if (obj is MyItemData myItemData)
					{
						Singleton<GDataManager>.Instance.playerData.RemoveDepotItem(myItemData, myItemData.count);
						Singleton<PlayerDataManager>.Instance.AddItem(myItemData.itemId, myItemData.count, 0, showTip: false, null, myItemData);
					}
					else if (obj is MyEuipData myEuipData)
					{
						list2.Add(myEuipData);
						Singleton<GDataManager>.Instance.playerData.RemoveDepotItem(myEuipData);
					}
				}
				Singleton<NpcManager>.Instance.AddEuipItemByNpc(list2, null, null);
				CollectionPool<List<MyEuipData>, MyEuipData>.Release(list2);
				sellSelectIndex = 0;
				OnRefreshDepotView();
				EventSystem.Fire(EventName.OnRefreshDepotItemTypeData, arg1: false);
			}
		});
	}

	private void OnEnable()
	{
		GoPage(0);
		HitArea.SetActive(value: false);
		EventSystem.Bind<string>(EventName.DragGridBegin, OnDragGridBegin);
		EventSystem.Bind<string, UIXingLiangItem>(EventName.DragGrid, OnDragGrid);
		EventSystem.Bind<string, UIXingLiangItem>(EventName.DragGridEnd, OnDragGridEnd);
		EventSystem.Bind(EventName.RefreshDepotData, OnRefreshDepotData);
		EventSystem.Bind<int>(EventName.OnUpDateDepotViewIndex, SetIndex);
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
		EventSystem.UnBind(EventName.RefreshDepotData, OnRefreshDepotData);
		EventSystem.UnBind<int>(EventName.OnUpDateDepotViewIndex, SetIndex);
	}

	private void OnDragGridBegin(string id)
	{
		HitArea.SetActive(value: true);
	}

	private void OnDragGridEnd(string ponitEnterName, UIXingLiangItem item)
	{
		if (!(item == null))
		{
			if (ponitEnterName == "HitArea_Depot" && item.isDepotUse && !item.isDepot && AcceptGridData(item))
			{
				OnRefreshDepotView();
				EventSystem.Fire(EventName.OnRefreshDepotItemTypeData, arg1: false);
			}
			HitArea.SetActive(value: false);
		}
	}

	private void OnDragGrid(string ponitEnterName, UIXingLiangItem item)
	{
		if (!(item == null) && ponitEnterName == "HitArea_Depot" && item.isDepotUse && !item.isDepot)
		{
			int itemStyle = item.m_itemStyle;
			if (!m_myAllToggle[0].isOn)
			{
				m_myAllToggle[itemStyle].isOn = true;
			}
		}
	}

	private bool AcceptGridData(UIXingLiangItem item)
	{
		if (item.m_itemStyle == 1)
		{
			if (item.data is MyEuipData myEuipData)
			{
				if (Singleton<GDataManager>.Instance.GetGEquipData(myEuipData.quipId).banDepot == 1)
				{
					UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("BanDepotTips"), 0L);
					return false;
				}
				Singleton<GDataManager>.Instance.playerData.AddDepotItem(myEuipData);
				Singleton<GDataManager>.Instance.playerData.RemoveItem(myEuipData);
				return true;
			}
		}
		else if (item.data is MyItemData myItemData)
		{
			GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(myItemData.itemId);
			if (gItemDataById.banDepot == 1)
			{
				UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("BanDepotTips"), 0L);
				return false;
			}
			if (gItemDataById.GetItemType() == GProject.ItemType.任务)
			{
				UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("BanDepotTaskItemTips"), 0L);
				return false;
			}
			Singleton<GDataManager>.Instance.playerData.AddDepotItem(myItemData, myItemData.count);
			Singleton<GDataManager>.Instance.playerData.RemoveItem(myItemData, myItemData.count);
			return true;
		}
		return false;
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
			parent.GoPage(index, isDepotXingLiang: true);
		}
	}

	public void UpdateAttributeEquipItemData(HashSet<int> list)
	{
		if (m_xlindex == 1)
		{
			attributeSet = list;
			MakeItemList(m_xlindex);
		}
	}

	private void MakeItemList(int index, int viewCount = 0)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		int depotId = Singleton<GDataManager>.Instance.playerData.depotId;
		sellSelectIndex = viewCount;
		m_xlindex = index;
		switch (index)
		{
		case 0:
			GetAllData();
			break;
		case 1:
		{
			List<MyEuipData> depotEuipDataList = playerData.GetDepotEuipDataList(depotId);
			listEquip = ((attributeSet.Count == 0) ? depotEuipDataList : depotEuipDataList.Where((MyEuipData equip) => attributeSet.Contains(equip.itemConf.等级限制)).ToList());
			break;
		}
		default:
			myOtherItemList = Singleton<PlayerDataManager>.Instance.GetListMyDepotItemDataByType(depotId, (ItemStyle)m_xlindex);
			break;
		}
		_recyclableScrollRect.ReloadData();
		_recyclableScrollRect.ScrollToIndex(viewCount);
		m_kongTip.gameObject.SetActive(GetItemCount() == 0);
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

	private void GetAllData()
	{
		allData.Clear();
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		int depotId = playerData.depotId;
		List<MyEuipData> depotEuipDataList = playerData.GetDepotEuipDataList(depotId);
		FunTool.SortListEquip(depotEuipDataList);
		List<MyItemData> depotItemDataList = playerData.GetDepotItemDataList(depotId);
		FunTool.SortListItem(depotItemDataList);
		allData.AddRange(depotItemDataList);
		allData.AddRange(depotEuipDataList);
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
			});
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
				});
			}
			uIXingLiangItem.gameObject.name = myItemData.itemId.ToString();
		}
	}
}
