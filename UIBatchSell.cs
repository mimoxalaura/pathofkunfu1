using System;
using System.Collections.Generic;
using System.Linq;
using Gamepad.GamepadEventSystem;
using Gamepad.Selectable;
using GProject;
using IEvent;
using PolyAndCode.UI;
using UI.Shop.BatchSell;
using UnityEngine;
using UnityEngine.UI;

public class UIBatchSell : ViewMonoBehaviour, IRecyclableScrollRectDataSource
{
	[SerializeField]
	[BindField("Btn_Bg")]
	private Button btn_Bg;

	[SerializeField]
	[BindField("ScrollViewEquipList/Viewport/Trans_ContentEquipList")]
	private Transform trans_ContentEquipList;

	[SerializeField]
	[BindField("Go_EmptyTips")]
	private GameObject go_EmptyTips;

	[SerializeField]
	[BindField("Go_ItemDetail")]
	private GameObject go_ItemDetail;

	[SerializeField]
	[BindField("Go_DescTip")]
	private GameObject go_DescTip;

	[SerializeField]
	[BindField("Txt_ItemShow")]
	private Text txt_ItemShow;

	[SerializeField]
	[BindField("Btn_QualitySelect")]
	private Button btn_QualitySelect;

	[SerializeField]
	[BindField("Btn_AttributeSelect")]
	private Button btn_AttributeSelect;

	[SerializeField]
	[BindField("Txt_SelectedNum")]
	private Text txt_SelectedNum;

	[SerializeField]
	[BindField("Txt_TotalMoneyNum")]
	private Text txt_TotalMoneyNum;

	[SerializeField]
	[BindField("Btn_Sell")]
	private Button btn_Sell;

	[SerializeField]
	private UIQualitySelect uiQualitySelect;

	[SerializeField]
	private UIAttributeItem uiAttributeSelect;

	private ItemStyle itemStyle;

	private Action onBatchSellCallback;

	private HashSet<int> qualitySet;

	private HashSet<int> attributeSet;

	private List<MyItemData> batchSellItemDataList = new List<MyItemData>();

	private List<MyEuipData> batchSellEquipDataList = new List<MyEuipData>();

	private int itemCount;

	private UIXingLiangShowItem curSeleteItem;

	private IStealble data_currSelect;

	private int totalMoney;

	private int shopId;

	private NPCData bindNpcData;

	private RecyclableScrollRect _recyclableScrollRect;

	private bool initFirstSelect;

	private void Awake()
	{
		qualitySet = new HashSet<int>();
		attributeSet = new HashSet<int>();
		qualitySet.Add(1);
		qualitySet.Add(2);
		qualitySet.Add(3);
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData != null)
		{
			for (int i = 1; i <= playerData.attribute; i++)
			{
				attributeSet.Add(i);
			}
		}
		_recyclableScrollRect = base.transform.Find("ScrollViewEquipList").GetComponent<RecyclableScrollRect>();
		_recyclableScrollRect.Initialize(this);
	}

	private void Start()
	{
		btn_Bg.onClick.AddListener(Close);
		btn_QualitySelect.onClick.AddListener(delegate
		{
			GameEventManager.Instance.CopySelectToTempList();
			uiQualitySelect.gameObject.SetActive(value: true);
			uiQualitySelect.RefreshView(qualitySet, delegate
			{
				GetAllSelectable();
				StartRefreshSellItemList();
				GameEventManager.Instance.SetSelectGameObject(btn_QualitySelect.gameObject);
			});
		});
		btn_AttributeSelect.onClick.AddListener(delegate
		{
			GameEventManager.Instance.CopySelectToTempList();
			uiAttributeSelect.gameObject.SetActive(value: true);
			uiAttributeSelect.RefreshUI(attributeSet, delegate
			{
				GetAllSelectable();
				StartRefreshSellItemList();
				GameEventManager.Instance.SetSelectGameObject(btn_AttributeSelect.gameObject);
			});
		});
		btn_Sell.onClick.AddListener(OnBtnSellClick);
	}

	private void GetAllSelectable()
	{
		SelectableItem[] componentsInChildren = base.transform.GetComponentsInChildren<SelectableItem>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i].gameObject.activeInHierarchy)
			{
				GameEventManager.Instance.allSelectableItem.Add(componentsInChildren[i]);
			}
		}
	}

	public void Close()
	{
		onBatchSellCallback?.Invoke();
		UIManager.Instance.CloseUI("UIBatchSell");
		UnityEngine.Object.Destroy(base.gameObject);
	}

	public void RefreshView(ItemStyle itemStyle, int shopId, NPCData bindNpcData, Action onBatchSellCallback)
	{
		this.itemStyle = itemStyle;
		this.shopId = shopId;
		this.bindNpcData = bindNpcData;
		this.onBatchSellCallback = onBatchSellCallback;
		StartRefreshSellItemList();
	}

	private void StartRefreshSellItemList()
	{
		initFirstSelect = false;
		RefreshSellItemList();
		_recyclableScrollRect.ReloadData();
	}

	private void RefreshSellItemList()
	{
		batchSellItemDataList.Clear();
		batchSellEquipDataList.Clear();
		curSeleteItem = null;
		itemCount = 0;
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (itemStyle == ItemStyle.Item_Zb)
		{
			foreach (MyEuipData item in (from d in playerData.GetAllMyEuip()
				where d.CanSellOnShop(shopId) && d.CanBatchSell()
				select d).ToList())
			{
				if (attributeSet.Count != 0)
				{
					if (!attributeSet.Contains(item.itemConf.等级限制))
					{
						continue;
					}
					if (qualitySet.Count != 0)
					{
						if (qualitySet.Contains(item.quality))
						{
							batchSellEquipDataList.Add(item);
						}
					}
					else
					{
						batchSellEquipDataList.Add(item);
					}
				}
				else if (qualitySet.Count != 0 && qualitySet.Contains(item.quality))
				{
					batchSellEquipDataList.Add(item);
				}
			}
			itemCount = batchSellEquipDataList.Count;
		}
		else
		{
			foreach (MyItemData item2 in Singleton<PlayerDataManager>.Instance.GetListMyItemDataByType(itemStyle, (MyItemData d) => d.CanSellOnShop(shopId) && d.CanBatchSell()))
			{
				GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(item2.itemId);
				if (attributeSet.Contains(item2.itemConf.等级限制) && qualitySet.Contains(gItemDataById.quality))
				{
					batchSellItemDataList.Add(item2);
				}
			}
			itemCount = batchSellItemDataList.Count;
		}
		RefreshTotalNumNew(batchSellEquipDataList);
		bool flag = itemCount == 0;
		go_ItemDetail.SetActive(!flag);
		txt_ItemShow.gameObject.SetActive(!flag);
		go_EmptyTips.SetActive(flag);
		go_DescTip.SetActive(!flag);
		RefreshTotalNum();
	}

	public int GetItemCount()
	{
		if (itemStyle == ItemStyle.Item_Zb)
		{
			return batchSellEquipDataList.Count;
		}
		return batchSellItemDataList.Count;
	}

	public void SetCell(ICell cell, int index)
	{
		UIXingLiangShowItem item = cell as UIXingLiangShowItem;
		if (itemStyle == ItemStyle.Item_Zb)
		{
			MyEuipData myEuipData = batchSellEquipDataList[index];
			item.SetUiData(myEuipData, (int)itemStyle);
			item.name = myEuipData.guid;
		}
		else
		{
			MyItemData myItemData = batchSellItemDataList[index];
			item.SetUiData(myItemData, (int)itemStyle);
			item.name = myItemData.itemId.ToString();
		}
		item.SetSelectState(data_currSelect == item.GetIStealbleData());
		Button component = item.transform.FindChildByName("Button").GetComponent<Button>();
		component.onClick.RemoveAllListeners();
		component.onClick.AddListener(delegate
		{
			SelectItem(item);
		});
		if (!initFirstSelect)
		{
			initFirstSelect = true;
			SelectItem(item);
		}
	}

	private void SelectItem(UIXingLiangShowItem item)
	{
		if (!(curSeleteItem == item))
		{
			if (curSeleteItem != null)
			{
				curSeleteItem.SetSelectState(state: false);
			}
			curSeleteItem = item;
			data_currSelect = item.GetIStealbleData();
			curSeleteItem.SetSelectState(state: true);
			RefreshItemDesc();
		}
	}

	private void RefreshItemDesc()
	{
		UIXingLiangShowItem component = go_ItemDetail.GetComponent<UIXingLiangShowItem>();
		if (itemStyle == ItemStyle.Item_Zb)
		{
			MyEuipData euipData = curSeleteItem.GetEuipData();
			component.SetUiData(euipData, (int)itemStyle);
			GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(euipData.quipId);
			txt_ItemShow.text = gEquipData.text;
		}
		else
		{
			MyItemData myItemData = (MyItemData)curSeleteItem.GetIStealbleData();
			component.SetUiData(myItemData, (int)itemStyle);
			GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(myItemData.itemId);
			txt_ItemShow.text = gItemDataById.text;
		}
	}

	private void RefreshTotalNumNew(List<MyEuipData> euipList)
	{
		int num = 0;
		totalMoney = 0;
		if (itemStyle == ItemStyle.Item_Zb)
		{
			foreach (MyEuipData euip in euipList)
			{
				Singleton<GDataManager>.Instance.GetGEquipData(euip.quipId);
				num++;
				totalMoney += euip.GetSellPrice();
			}
		}
		else
		{
			foreach (MyItemData batchSellItemData in batchSellItemDataList)
			{
				Singleton<GDataManager>.Instance.GetGItemDataById(batchSellItemData.itemId);
				num += batchSellItemData.count;
				totalMoney += batchSellItemData.GetSellPrice() * batchSellItemData.count;
			}
		}
		txt_SelectedNum.text = num.ToString();
		txt_TotalMoneyNum.text = totalMoney.ToString();
	}

	private void RefreshTotalNum()
	{
		int num = 0;
		totalMoney = 0;
		if (itemStyle == ItemStyle.Item_Zb)
		{
			foreach (MyEuipData batchSellEquipData in batchSellEquipDataList)
			{
				Singleton<GDataManager>.Instance.GetGEquipData(batchSellEquipData.quipId);
				num++;
				totalMoney += batchSellEquipData.GetSellPrice();
			}
		}
		else
		{
			foreach (MyItemData batchSellItemData in batchSellItemDataList)
			{
				Singleton<GDataManager>.Instance.GetGItemDataById(batchSellItemData.itemId);
				num += batchSellItemData.count;
				totalMoney += batchSellItemData.GetSellPrice() * batchSellItemData.count;
			}
		}
		txt_SelectedNum.text = num.ToString();
		txt_TotalMoneyNum.text = totalMoney.ToString();
	}

	public void OnBtnSellClick()
	{
		if (GetItemCount() == 0)
		{
			if (totalMoney == 0)
			{
				Singleton<LanguageManager>.Instance.ShowLanguageTips("notSellTips2");
			}
			else
			{
				Singleton<LanguageManager>.Instance.ShowLanguageTips("notSellTips");
			}
			return;
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (itemStyle == ItemStyle.Item_Zb)
		{
			foreach (MyEuipData batchSellEquipData in batchSellEquipDataList)
			{
				playerData.RemoveItemNew(batchSellEquipData);
			}
		}
		else
		{
			foreach (MyItemData batchSellItemData in batchSellItemDataList)
			{
				playerData.RemoveItemNew(batchSellItemData, batchSellItemData.count);
			}
		}
		Singleton<PlayerDataManager>.Instance.ChangeCurrency(CurrencyStyle.CurrencyStyle_Sliver, totalMoney);
		if (bindNpcData != null && totalMoney != 0)
		{
			bindNpcData.goldCoin = Mathf.Max(0, bindNpcData.goldCoin - totalMoney);
		}
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("SellSuccess");
		UIManager.Instance.ShowGetItemAddToList(null, textByKey, 0L);
		EventSystem.Fire(EventName.PlaySound, textByKey);
		StartRefreshSellItemList();
		Close();
	}
}
