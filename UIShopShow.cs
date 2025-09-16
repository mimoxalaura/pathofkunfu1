using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Gamepad;
using Gamepad.GamepadEventSystem;
using Gamepad.Selectable;
using GProject;
using IEvent;
using PolyAndCode.UI;
using Rewired;
using UnityEngine;
using UnityEngine.UI;

public class UIShopShow : ViewMonoBehaviour, IRecyclableScrollRectDataSource
{
	[SerializeField]
	[BindField("bgImage/Xl/Buy")]
	private GameObject m_buy;

	[SerializeField]
	[BindField("bgImage/Xl/Sell")]
	private GameObject m_sell;

	[SerializeField]
	[BindField("bgImage/Xl/Buy/ScrollViewEquipList/Viewport/ContentEquipList")]
	private Transform m_buyShopItemTran;

	[SerializeField]
	[BindField("bgImage/Xl/Buy/ScrollViewEquipList/Viewport/ContentEquipList/shopItem")]
	private UIShopItem m_buyShopItem;

	[SerializeField]
	[BindField("bgImage/Xl/Buy/Item")]
	private UIXingLiangShowItem m_nowItemShow;

	[SerializeField]
	[BindField("bgImage/Xl/Buy/ItemShow")]
	private Text m_nowItemTextShow;

	[SerializeField]
	[BindField("bgImage/Xl/Buy/BuyNum/Num")]
	private InputField m_nowItemNumTextShow;

	[SerializeField]
	[BindField("bgImage/Xl/Buy/BuyNum/Left")]
	private Button m_buyNumLeftBtn;

	[SerializeField]
	[BindField("bgImage/Xl/Buy/BuyNum/Right")]
	private Button m_buyNumRightBtn;

	[SerializeField]
	[BindField("bgImage/Xl/Buy/BuyNum/Up")]
	private Button m_buyNumUpBtn;

	[SerializeField]
	[BindField("bgImage/Xl/Buy/BuyNum/Down")]
	private Button m_buyNumDownBtn;

	[SerializeField]
	[BindField("bgImage/Xl/BuyBtn")]
	private Button m_buyBtn;

	[SerializeField]
	[BindField("bgImage/Xl/Buy/MyYinzI")]
	private Text m_myYinzITip;

	[SerializeField]
	[BindField("bgImage/Xl/Buy/MyYinzI/show")]
	private Text m_myYinzINum;

	[SerializeField]
	[BindField("bgImage/Xl/Buy/GetYinzI")]
	private Text m_getYinzITip;

	[SerializeField]
	[BindField("bgImage/Xl/Buy/GetYinzI/show")]
	private Text m_etYinzINum;

	[SerializeField]
	[BindField("Avatar/avatar/CommonRoleAvatar")]
	private SetRoleAvatar m_setRoleAvatar;

	[SerializeField]
	[BindField("Avatar/name")]
	private Text m_name;

	[SerializeField]
	[BindField("bgImage/Xl/Buy/Time/show")]
	private Text m_timeNum;

	[SerializeField]
	[BindField("bgImage/Xl/Buy/TimeShiCheng/show")]
	private Text m_timeNumShiCheng;

	[SerializeField]
	[BindField("bgImage/Xl/Buy/TimeShiCheng/Btn_Helper")]
	private Button btn_Helper;

	public List<Toggle> m_myBuySellToggle;

	public List<Toggle> m_myAllToggle;

	[SerializeField]
	[BindField("bgImage/Xl/Sell/ScrollViewEquipList/Viewport/ContentEquipList")]
	private Transform m_sellShopItemTran;

	[SerializeField]
	[BindField("bgImage/Xl/Sell/Item")]
	private UIXingLiangShowItem m_sellItemShow;

	[SerializeField]
	[BindField("bgImage/Xl/Sell/ItemShow")]
	private Text m_sellItemTextShow;

	[SerializeField]
	[BindField("bgImage/Xl/Sell/SellNum/Num")]
	private InputField m_sellItemNumTextShow;

	[SerializeField]
	[BindField("bgImage/Xl/Sell/MyYinzI")]
	private Text m_sellMyYinzITextShow;

	[SerializeField]
	[BindField("bgImage/Xl/Sell/MySell")]
	private Text m_sellSellTextShow;

	[SerializeField]
	[BindField("bgImage/Xl/Sell/SellBtn")]
	private Button m_sellBtn;

	[SerializeField]
	[BindField("bgImage/Xl/Sell/BatchSellBtn")]
	private Button m_batchSellBtn;

	[SerializeField]
	[BindField("bgImage/Xl/Sell/Left")]
	private Button m_sellumLeftBtn;

	[SerializeField]
	[BindField("bgImage/Xl/Sell/Right")]
	private Button m_selNumRightBtn;

	[SerializeField]
	[BindField("bgImage/Xl/Sell/SellNum/Up")]
	private Button m_sellumUpBtn;

	[SerializeField]
	[BindField("bgImage/Xl/Sell/SellNum/Down")]
	private Button m_selNumDownBtn;

	[SerializeField]
	[BindField("bgImage/Xl/Sell/MyYinzI/show")]
	private Text m_myYzShow;

	[SerializeField]
	[BindField("bgImage/Xl/Sell/MySell/show")]
	private Text m_sellNUm;

	[SerializeField]
	[BindField("bgImage/CloseBtn")]
	private Button m_closeBtn;

	[SerializeField]
	[BindField("bgImage/Xl/Sell/XlTip")]
	private GameObject m_kongTip;

	[SerializeField]
	[BindField("bgImage/Xl/Sell/tip")]
	private GameObject descTip;

	private List<UIShopItem> m_allObjList = new List<UIShopItem>();

	private int m_shopId;

	private int m_gymsId;

	private int gangId;

	private int buyKuCun;

	private int nowBuy;

	private int sellKuCun;

	private int sellNowBuy;

	private int sellobjIndex = -1;

	private UIShopItem m_nowbuyShopItem;

	private UIXingLiangShowItem m_nowsellShopItem;

	private ShopType shopType = ShopType.ShopType_Aqwg;

	private List<IStealble> currIStealableList = new List<IStealble>();

	private IStealble data_currSelect;

	private int itemIndex;

	[SerializeField]
	[BindField("bgImage/Xl/ShopName")]
	private Text m_shopName;

	private string m_npcAvatarName = "";

	private string m_npcName = "";

	private ShopData m_shopData;

	[SerializeField]
	private bool isClick;

	[SerializeField]
	private float tempTime;

	private UIBatchSell uiBatchSell;

	[SerializeField]
	[BindField("Txt_AreaPrestigeCond")]
	private Text txt_AreaPrestigeCond;

	[SerializeField]
	private bool b_free;

	private NPCData bindNpcData;

	[SerializeField]
	private GamepadUI _gamepadUI;

	[SerializeField]
	[BindField("Go_CostItem")]
	private GameObject go_CostItem;

	private RecyclableScrollRect _recyclableScrollRect;

	private static TipWinData currViewData;

	public static UIShopShow OpenView(TipWinData data)
	{
		currViewData = data;
		return UIManager.Instance.OpenUI<UIShopShow>();
	}

	public static void CloseView()
	{
		currViewData = null;
		UIManager.Instance.CloseUI<UIShopShow>(destroy: true);
	}

	private void OnEnable()
	{
		if (currViewData == null)
		{
			Debug.LogError("UIShopShow 界面数据异常");
			return;
		}
		SetUiData(currViewData);
		EventSystem.Fire(EventName.CloseTaskAvatar, arg1: false);
		GameEventManager.Instance.AddButtonDownInputEvent(ChangeToggleLeft, GameEventManager.Instance.UIEvents[7]);
		GameEventManager.Instance.AddButtonDownInputEvent(ChangeToggleRight, GameEventManager.Instance.UIEvents[8]);
		GameEventManager.Instance.AddButtonDownInputEvent(ChangeLeft, GameEventManager.Instance.UIEvents[11]);
		GameEventManager.Instance.AddButtonDownInputEvent(ChangeRight, GameEventManager.Instance.UIEvents[12]);
	}

	private void OnDestroy()
	{
		EventSystem.Fire(EventName.CloseTaskAvatar, arg1: true);
		GameEventManager.Instance.RemoveInputEvent(ChangeToggleLeft);
		GameEventManager.Instance.RemoveInputEvent(ChangeToggleRight);
		GameEventManager.Instance.RemoveInputEvent(ChangeLeft);
		GameEventManager.Instance.RemoveInputEvent(ChangeRight);
	}

	private void ChangeToggleLeft(InputActionEventData eventData)
	{
		if (!GameEventManager.Instance.isHoldDown && !(uiBatchSell != null))
		{
			m_myBuySellToggle[0].onValueChanged?.Invoke(arg0: true);
		}
	}

	private void ChangeToggleRight(InputActionEventData eventData)
	{
		if (!GameEventManager.Instance.isHoldDown && !(uiBatchSell != null))
		{
			m_myBuySellToggle[1].onValueChanged?.Invoke(arg0: true);
		}
	}

	private void ChangeLeft(InputActionEventData eventData)
	{
		if (!GameEventManager.Instance.isHoldDown)
		{
			if (m_buy.activeInHierarchy)
			{
				m_buyNumLeftBtn.onClick?.Invoke();
			}
			else if (m_sell.activeInHierarchy)
			{
				m_sellumLeftBtn.onClick?.Invoke();
			}
		}
	}

	private void ChangeRight(InputActionEventData eventData)
	{
		if (!GameEventManager.Instance.isHoldDown)
		{
			if (m_buy.activeInHierarchy)
			{
				m_buyNumRightBtn.onClick?.Invoke();
			}
			else if (m_sell.activeInHierarchy)
			{
				m_selNumRightBtn.onClick?.Invoke();
			}
		}
	}

	public void XEventClick()
	{
		if (m_buy.activeInHierarchy)
		{
			m_buyBtn.onClick?.Invoke();
		}
	}

	public void SetUiData(TipWinData data)
	{
		shopType = (ShopType)data.CansNum_1;
		m_npcAvatarName = data.CansName;
		m_npcName = data.CansName_1;
		bindNpcData = data.NpcData;
		if (shopType == ShopType.ShopType_gyms)
		{
			m_shopId = 0;
			m_gymsId = (int)data.CansNum;
			m_shopData = null;
			b_free = GamePlaySingleton<GymsManager>.Instance.IsMyOwnGyms(m_gymsId);
		}
		else if (shopType == ShopType.ShopType_gang)
		{
			m_shopId = 21001;
			gangId = (int)data.CansNum;
			b_free = false;
			if (!Singleton<GDataManager>.Instance.m_dicShopData.TryGetValue(m_shopId, out m_shopData))
			{
				Debug.LogError($"找不到商店配置：{m_shopId}");
				OnBtnClose();
				return;
			}
		}
		else
		{
			m_shopId = (int)data.CansNum;
			m_gymsId = 0;
			b_free = false;
			if (!Singleton<GDataManager>.Instance.m_dicShopData.TryGetValue(m_shopId, out m_shopData))
			{
				Debug.LogError($"找不到商店配置：{m_shopId}");
				OnBtnClose();
				return;
			}
		}
		InitUiData();
		SetShopName();
	}

	private void SetShopName()
	{
		if (shopType == ShopType.ShopType_gyms)
		{
			m_shopName.text = GymsConfig.GetGymsName(m_gymsId);
		}
		else
		{
			m_shopName.text = m_shopData.name;
		}
	}

	private List<int> GetShopItemIdList()
	{
		if (shopType == ShopType.ShopType_gyms)
		{
			return GamePlaySingleton<GymsManager>.Instance.GetGymsShopItemIds(m_gymsId);
		}
		if (shopType == ShopType.ShopType_gang)
		{
			return GamePlaySingleton<GangManager>.Instance.GetShopItemList(gangId);
		}
		return m_shopData.GetItemList();
	}

	private void Start()
	{
		_recyclableScrollRect = base.transform.Find("bgImage/Xl/Sell/ScrollViewEquipList").GetComponent<RecyclableScrollRect>();
		_recyclableScrollRect.DataSource = this;
		sellobjIndex = -1;
		for (int i = 0; i < m_myAllToggle.Count; i++)
		{
			int index = i;
			m_myAllToggle[index].onValueChanged.AddListener(delegate(bool isOn)
			{
				OnToggleClick(m_myAllToggle[index], isOn, index);
			});
		}
		for (int num = 0; num < m_myBuySellToggle.Count; num++)
		{
			int index2 = num;
			m_myBuySellToggle[index2].onValueChanged.AddListener(delegate(bool isOn)
			{
				OnToggleBuySellClick(m_myBuySellToggle[index2], isOn, index2);
			});
		}
		if (!string.IsNullOrEmpty(m_npcAvatarName))
		{
			m_setRoleAvatar.SetData(m_npcAvatarName, RoleAvatarShowStrle.WholeBody);
			m_name.text = m_npcName;
		}
		else
		{
			PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
			m_setRoleAvatar.SetData(playerData.avatarData, RoleAvatarShowStrle.WholeBody);
			m_name.text = playerData.firstName + playerData.lastName;
		}
		m_closeBtn.onClick.AddListener(OnBtnClose);
		m_buyNumLeftBtn.onClick.AddListener(delegate
		{
			if (nowBuy > 1)
			{
				nowBuy--;
				m_nowItemNumTextShow.SetTextWithoutNotify(nowBuy.ToString());
				SetBuyNUmShow(m_nowbuyShopItem.GetMyData().hbType);
				EventSystem.Fire(EventName.PlaySound, "12033");
			}
			else
			{
				UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "at least 1" : "购买数量不能少于1", 0L);
				EventSystem.Fire(EventName.PlaySound, "12036");
			}
		});
		m_buyNumRightBtn.onClick.AddListener(delegate
		{
			if (nowBuy < buyKuCun)
			{
				nowBuy++;
				m_nowItemNumTextShow.SetTextWithoutNotify(nowBuy.ToString());
				SetBuyNUmShow(m_nowbuyShopItem.GetMyData().hbType);
				EventSystem.Fire(EventName.PlaySound, "12033");
			}
			else
			{
				UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "it is max" : "已达库存最大值", 0L);
				EventSystem.Fire(EventName.PlaySound, "12037");
			}
		});
		m_buyNumUpBtn.onClick.AddListener(delegate
		{
			int num2 = ((!b_free) ? m_nowbuyShopItem.GetMyData().hbNum : 0);
			long num3 = ((num2 == 0) ? int.MaxValue : (Singleton<PlayerDataManager>.Instance.GetPlayerCurrency((CurrencyStyle)m_nowbuyShopItem.GetMyData().hbType) / num2));
			if (buyKuCun > 0)
			{
				nowBuy = Math.Max(1, Math.Min((int)num3, buyKuCun));
			}
			m_nowItemNumTextShow.SetTextWithoutNotify(nowBuy.ToString());
			SetBuyNUmShow(m_nowbuyShopItem.GetMyData().hbType);
			EventSystem.Fire(EventName.PlaySound, "12033");
		});
		m_buyNumDownBtn.onClick.AddListener(delegate
		{
			if (buyKuCun > 0)
			{
				nowBuy = 1;
			}
			m_nowItemNumTextShow.SetTextWithoutNotify(nowBuy.ToString());
			SetBuyNUmShow(m_nowbuyShopItem.GetMyData().hbType);
			EventSystem.Fire(EventName.PlaySound, "12033");
		});
		m_nowItemNumTextShow.onValueChanged.AddListener(delegate(string str)
		{
			if (int.TryParse(str, out var result))
			{
				result = Math.Clamp(result, (buyKuCun > 0) ? 1 : 0, buyKuCun);
				m_nowItemNumTextShow.SetTextWithoutNotify(result.ToString());
				if (nowBuy != result)
				{
					nowBuy = result;
					SetBuyNUmShow(m_nowbuyShopItem.GetMyData().hbType);
				}
			}
		});
		m_sellumLeftBtn.onClick.AddListener(delegate
		{
			if (sellNowBuy > 1)
			{
				sellNowBuy--;
				m_sellItemNumTextShow.SetTextWithoutNotify(sellNowBuy.ToString());
				SetSellNUmShow();
			}
			else
			{
				UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "at least 1" : "出售数量不能少于1", 0L);
				EventSystem.Fire(EventName.PlaySound, "12036");
			}
		});
		m_selNumRightBtn.onClick.AddListener(delegate
		{
			if (sellNowBuy < sellKuCun)
			{
				sellNowBuy++;
				m_sellItemNumTextShow.SetTextWithoutNotify(sellNowBuy.ToString());
				SetSellNUmShow();
			}
			else
			{
				UIManager.Instance.ShowGetItemAddToList(null, "已达库存最大值", 0L);
				EventSystem.Fire(EventName.PlaySound, "12037");
			}
		});
		m_sellumUpBtn.onClick.AddListener(delegate
		{
			if (sellKuCun > 0)
			{
				sellNowBuy = Math.Max(1, sellKuCun);
			}
			m_sellItemNumTextShow.SetTextWithoutNotify(sellNowBuy.ToString());
			SetSellNUmShow();
			EventSystem.Fire(EventName.PlaySound, "12037");
		});
		m_selNumDownBtn.onClick.AddListener(delegate
		{
			if (sellKuCun > 0)
			{
				sellNowBuy = 1;
			}
			m_sellItemNumTextShow.SetTextWithoutNotify(sellNowBuy.ToString());
			SetSellNUmShow();
			EventSystem.Fire(EventName.PlaySound, "12037");
		});
		m_sellItemNumTextShow.onValueChanged.AddListener(delegate(string str)
		{
			if (int.TryParse(str, out var result))
			{
				result = Math.Clamp(result, (sellKuCun > 0) ? 1 : 0, sellKuCun);
				m_sellItemNumTextShow.SetTextWithoutNotify(result.ToString());
				if (sellNowBuy != result)
				{
					sellNowBuy = result;
					SetSellNUmShow();
				}
			}
		});
		MakeRoleItemList(1);
		m_timeNum.text = string.Empty;
		if (m_shopData != null)
		{
			m_timeNumShiCheng.text = StringTool.NumChangeShiChengChinese(m_shopData.upDataTime.ToString(), showShi: true);
		}
	}

	public override void HandleEsc()
	{
		if (uiBatchSell != null)
		{
			uiBatchSell.Close();
		}
		uiBatchSell = null;
		OnBtnClose();
	}

	private void OnBtnClose()
	{
		CloseView();
	}

	private void InitUiData()
	{
		Dictionary<int, ShopItemData> listShopItemData = Singleton<GDataManager>.Instance.m_listShopItemData;
		List<int> shopItemIdList = GetShopItemIdList();
		for (int i = 0; i < shopItemIdList.Count; i++)
		{
			if (!listShopItemData.ContainsKey(shopItemIdList[i]))
			{
				continue;
			}
			ShopItemData shopItemData = listShopItemData[shopItemIdList[i]];
			GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(shopItemData.itemId);
			GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(shopItemData.itemId);
			if (gItemDataById == null && gEquipData == null)
			{
				continue;
			}
			GameObject gameObject = UnityEngine.Object.Instantiate(m_buyShopItem.gameObject);
			gameObject.transform.SetParent(m_buyShopItemTran, worldPositionStays: false);
			UIShopItem component = gameObject.GetComponent<UIShopItem>();
			if ((bool)component)
			{
				gameObject.name = shopItemData.id.ToString();
				component.SetUiData(shopItemData, b_free);
				m_allObjList.Add(component);
				int id = shopItemData.id;
				gameObject.transform.FindChildByName("Button").GetComponent<Button>().onClick.AddListener(delegate
				{
					ClickSHopItem(id);
				});
				gameObject.transform.FindChildByName("Item/Button").GetComponent<Button>().onClick.AddListener(delegate
				{
					ClickSHopItem(id);
				});
				if (i == 0)
				{
					ClickSHopItem(id);
				}
			}
			gameObject.SetActive(value: true);
		}
		if (m_allObjList.Count > 0)
		{
			UIShopItem uIShopItem = m_allObjList[0];
			uIShopItem.SetmSelect(show: true);
			UpRightBuyData(uIShopItem);
		}
		TipsShowContect tipsShowContect = new TipsShowContect();
		tipsShowContect.isYanChiShow = false;
		tipsShowContect.m_content = Singleton<LanguageManager>.Instance.GetTextByKey("ShopHelper");
		btn_Helper.GetComponent<CommonTips>().SetUiData(tipsShowContect);
	}

	private IEnumerator UpdataShopTime()
	{
		if (m_shopData != null)
		{
			while (true)
			{
				_ = Singleton<GDataManager>.Instance.playerData;
				long time = TimeUtil.GetMiaoNextShiCheng(m_shopData.upDataTime);
				m_timeNum.text = TimeUtil.GetCountdown(time);
				yield return new WaitForSeconds(1f);
				if (time <= 1)
				{
					UpDataShopKuChunData();
				}
			}
		}
		yield return null;
	}

	private void ClickSHopItem(int id)
	{
		for (int i = 0; i < m_allObjList.Count; i++)
		{
			m_allObjList[i].SetmSelect(show: false);
			if (m_allObjList[i].GetMyData().id == id)
			{
				m_allObjList[i].SetmSelect(show: true);
				UpRightBuyData(m_allObjList[i]);
			}
		}
	}

	private void UpDataShopKuChunData()
	{
		_ = Singleton<GDataManager>.Instance.playerData;
		for (int i = 0; i < m_allObjList.Count; i++)
		{
			m_allObjList[i].SetMaxKuCun();
			if (m_allObjList[i].GetSelectItemActive())
			{
				ClickSHopItem(m_allObjList[i].GetMyData().id);
			}
		}
		if (bindNpcData != null)
		{
			bindNpcData.goldCoin += 1000;
		}
	}

	private void UpRightBuyData(UIShopItem data)
	{
		m_nowbuyShopItem = data;
		ShopItemData shopItemData = data.GetMyData();
		MyItemData itemData = new MyItemData();
		itemData.itemId = shopItemData.itemId;
		itemData.count = shopItemData.num;
		m_nowItemShow.SetUiData2(itemData, shopItemData.quality);
		GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(shopItemData.itemId);
		if (gItemDataById != null)
		{
			m_nowItemTextShow.text = gItemDataById.text;
		}
		else
		{
			GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(shopItemData.itemId);
			if (gEquipData != null)
			{
				m_nowItemTextShow.text = gEquipData.text;
			}
		}
		string text = null;
		if (shopItemData.sect > 1000)
		{
			text = Singleton<LanguageManager>.Instance.GetTextByKey("Shop_SectCond", shopItemData.GetShopItemSectName());
		}
		if (shopItemData.areaPrestige >= 0)
		{
			if (!string.IsNullOrEmpty(text))
			{
				text += "\n";
			}
			text += Singleton<LanguageManager>.Instance.GetTextByKey("AreaPrestigeCond", shopItemData.areaPrestige);
		}
		if (string.IsNullOrEmpty(text))
		{
			text = Singleton<LanguageManager>.Instance.GetTextByKey("NoBuyLimit");
		}
		txt_AreaPrestigeCond.text = text;
		buyKuCun = data.GetKuCun();
		nowBuy = Math.Clamp(nowBuy, (buyKuCun > 0) ? 1 : 0, buyKuCun);
		m_nowItemNumTextShow.SetTextWithoutNotify(nowBuy.ToString());
		int hbType = shopItemData.hbType;
		SetBuyNUmShow(hbType);
		m_buyBtn.onClick.RemoveAllListeners();
		m_buyBtn.onClick.AddListener(delegate
		{
			if (nowBuy <= 0)
			{
				UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Can not do it" : "库存不足", 0L);
			}
			else
			{
				PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
				long currentAreaPrestige = AreaPrestigeHelper.GetCurrentAreaPrestige();
				bool flag = shopItemData.areaPrestige >= 0 && currentAreaPrestige < shopItemData.areaPrestige;
				bool flag2 = shopItemData.sect != 0 && shopItemData.sect != playerData.sect;
				if (flag || flag2)
				{
					if (flag2)
					{
						UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("Shop_SectLimit"), 0L);
					}
					if (flag)
					{
						string itemName = Singleton<LanguageManager>.Instance.GetTextByKey("AreaPrestige") + Singleton<LanguageManager>.Instance.GetTextByKey("NotEnough");
						UIManager.Instance.ShowGetItemAddToList(null, itemName, 0L);
					}
				}
				else
				{
					int num = shopItemData.hbNum * nowBuy;
					if (hbType < 7)
					{
						switch ((CurrencyStyle)hbType)
						{
						case CurrencyStyle.CurrencyStyle_Sliver:
							if (shopType == ShopType.ShopType_gyms)
							{
								int num2 = ((!b_free) ? num : 0);
								if (playerData.sliver < num2)
								{
									UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Not money" : "银两不足", 0L);
									EventSystem.Fire(EventName.PlaySound, "12035");
									return;
								}
							}
							else if (playerData.sliver < num)
							{
								UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "No money" : "银两不足", 0L);
								EventSystem.Fire(EventName.PlaySound, "12035");
								return;
							}
							break;
						case CurrencyStyle.CurrencyStyle_BangGx:
						{
							int gangRank = shopItemData.gangRank;
							if (gangRank > 0 && playerData.gangLv > gangRank)
							{
								string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("GangShopRankTips");
								UIManager.Instance.ShowGetItemAddToList(null, string.Format(textByKey, playerData.gangLv, gangRank), 0L);
								return;
							}
							if (gangId != 0 && !GangGroup.IsSameGangGroup(gangId, playerData.gang))
							{
								UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("GangShopNotJoinLimit"), 0L);
								return;
							}
							if (playerData.gangCoin < num)
							{
								UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("GangCoinNotEnough"), 0L);
								return;
							}
							break;
						}
						case CurrencyStyle.CurrencyStyle_SeartGx:
							if (playerData.sectcoin < num)
							{
								UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Can not do it" : "门派功勋不足", 0L);
								return;
							}
							break;
						case CurrencyStyle.CurrencyStyle_AreaPrestige:
							if (AreaPrestigeHelper.GetCurrentAreaPrestige() - num < 0)
							{
								string itemName2 = Singleton<LanguageManager>.Instance.GetTextByKey("AreaPrestige") + Singleton<LanguageManager>.Instance.GetTextByKey("NotEnough");
								UIManager.Instance.ShowGetItemAddToList(null, itemName2, 0L);
								return;
							}
							break;
						case CurrencyStyle.Skill_AreaPrestige:
							if (playerData.SkillerShengWang < num)
							{
								UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Can not do it" : "杀手声望不足", 0L);
								return;
							}
							break;
						}
					}
					else
					{
						GItemData gItemData = Singleton<GDataManager>.Instance.dicItemDataAll[hbType];
						if (!playerData.HaveItem(hbType, num))
						{
							string itemName3 = gItemData.道具名 + Singleton<LanguageManager>.Instance.GetTextByKey("NotEnough");
							UIManager.Instance.ShowGetItemAddToList(gItemData.icon, itemName3, 0L);
							return;
						}
					}
					List<(int, string)> skillList = shopItemData.GetSkillList();
					if (skillList != null)
					{
						itemData.AddSkillList(skillList);
						itemData.count = nowBuy;
						playerData.AddItem(shopItemData.itemId, nowBuy * shopItemData.num, 0, showTip: true, null, itemData, shopItemData.quality);
					}
					else
					{
						playerData.AddItem(shopItemData.itemId, nowBuy * shopItemData.num, 0, showTip: true, null, null, shopItemData.quality);
					}
					EventSystem.Fire(EventName.PlaySound, "12034");
					if (playerData.m_allShopItemData == null)
					{
						playerData.m_allShopItemData = new Dictionary<int, int>();
					}
					if (playerData.purchaseLimitRecordDict == null)
					{
						playerData.purchaseLimitRecordDict = new Dictionary<int, int>();
					}
					int num3 = 0;
					if (hbType < 7)
					{
						switch ((CurrencyStyle)hbType)
						{
						case CurrencyStyle.CurrencyStyle_Sliver:
							num3 = ((!b_free) ? num : 0);
							Singleton<PlayerDataManager>.Instance.ChangeCurrency(CurrencyStyle.CurrencyStyle_Sliver, num3 * -1);
							break;
						case CurrencyStyle.CurrencyStyle_BangGx:
							Singleton<PlayerDataManager>.Instance.ChangeCurrency(CurrencyStyle.CurrencyStyle_BangGx, num * -1);
							break;
						case CurrencyStyle.CurrencyStyle_SeartGx:
							Singleton<PlayerDataManager>.Instance.ChangeCurrency(CurrencyStyle.CurrencyStyle_SeartGx, num * -1);
							break;
						case CurrencyStyle.CurrencyStyle_AreaPrestige:
							Singleton<PlayerDataManager>.Instance.ChangeCurrency(CurrencyStyle.CurrencyStyle_AreaPrestige, num * -1);
							break;
						case CurrencyStyle.Skill_AreaPrestige:
							Singleton<PlayerDataManager>.Instance.ChangeCurrency(CurrencyStyle.Skill_AreaPrestige, num * -1);
							break;
						}
					}
					else
					{
						MyItemData myItemData = playerData.GetMyItemData(hbType);
						playerData.RemoveItem(myItemData, num);
						UIManager.Instance.ShowGetItemAddToList(myItemData.itemConf.icon, $"{myItemData.itemConf.道具名}-{num}", 0L);
					}
					if (bindNpcData != null && num3 != 0)
					{
						bindNpcData.goldCoin += num3;
					}
					int id = shopItemData.id;
					if (playerData.m_allShopItemData.ContainsKey(id))
					{
						playerData.m_allShopItemData[shopItemData.id] += nowBuy;
					}
					else
					{
						playerData.m_allShopItemData[shopItemData.id] = nowBuy;
					}
					if (shopItemData.purchaseLimit > 0)
					{
						if (playerData.purchaseLimitRecordDict.ContainsKey(id))
						{
							playerData.purchaseLimitRecordDict[shopItemData.id] += nowBuy;
						}
						else
						{
							playerData.purchaseLimitRecordDict[shopItemData.id] = nowBuy;
						}
					}
					m_nowbuyShopItem.SetNowKuCun(nowBuy);
					UpRightBuyData(m_nowbuyShopItem);
				}
			}
		});
	}

	private void SetBuyNUmShow(int hbType)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		string text = "文";
		if (hbType < 7)
		{
			go_CostItem.SetActive(value: false);
			switch ((CurrencyStyle)hbType)
			{
			case CurrencyStyle.CurrencyStyle_Sliver:
				m_getYinzITip.text = (WordManager.Singleton.Open ? "Need Money" : "所需银两:");
				m_myYinzITip.text = (WordManager.Singleton.Open ? "My Money" : "我的银两:");
				text = "文";
				m_myYinzINum.text = NumTool.GetGoldShow(playerData.sliver);
				break;
			case CurrencyStyle.CurrencyStyle_BangGx:
				m_getYinzITip.text = Singleton<LanguageManager>.Instance.GetTextByKey("NeedGangCoin");
				m_myYinzITip.text = Singleton<LanguageManager>.Instance.GetTextByKey("MyGangCoin");
				text = string.Empty;
				m_myYinzINum.text = playerData.gangCoin.ToString();
				break;
			case CurrencyStyle.CurrencyStyle_SeartGx:
				m_getYinzITip.text = (WordManager.Singleton.Open ? "Need gongxun" : "所需功勋:");
				m_myYinzITip.text = (WordManager.Singleton.Open ? "My gongxun" : "我的功勋:");
				text = string.Empty;
				m_myYinzINum.text = playerData.sectcoin.ToString();
				break;
			case CurrencyStyle.CurrencyStyle_AreaPrestige:
			{
				string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("AreaPrestige");
				m_getYinzITip.text = Singleton<LanguageManager>.Instance.GetTextByKey("NeedCost", textByKey);
				m_myYinzITip.text = Singleton<LanguageManager>.Instance.GetTextByKey("MyCost", textByKey);
				text = string.Empty;
				m_myYinzINum.text = AreaPrestigeHelper.GetCurrentAreaPrestige().ToString();
				break;
			}
			case CurrencyStyle.Skill_AreaPrestige:
				m_getYinzITip.text = (WordManager.Singleton.Open ? "Need Repu" : "所需声望:");
				m_myYinzITip.text = (WordManager.Singleton.Open ? "My Repu" : "我的声望:");
				text = string.Empty;
				m_myYinzINum.text = playerData.SkillerShengWang.ToString();
				break;
			}
		}
		else
		{
			go_CostItem.SetActive(value: true);
			GItemData gItemData = Singleton<GDataManager>.Instance.dicItemDataAll[hbType];
			m_getYinzITip.text = Singleton<LanguageManager>.Instance.GetTextByKey("NeedCost", gItemData.道具名);
			m_myYinzITip.text = Singleton<LanguageManager>.Instance.GetTextByKey("MyCost", gItemData.道具名);
			text = string.Empty;
			int countMyItemData = playerData.GetCountMyItemData(gItemData.id);
			m_myYinzINum.text = countMyItemData.ToString();
			go_CostItem.GetComponent<UIXingLiangShowItem>().SetUiData2(new MyItemData
			{
				itemId = gItemData.id,
				count = 1
			});
		}
		int num = ((!b_free) ? (m_nowbuyShopItem.GetMyData().hbNum * Mathf.Max(nowBuy, 1)) : 0);
		if (text.Contains("文") && num >= 1000)
		{
			m_etYinzINum.text = NumTool.GetGoldShow(num);
		}
		else
		{
			m_etYinzINum.text = num + text;
		}
	}

	private void SetSellNUmShow()
	{
		int sellPrice = data_currSelect.GetSellPrice();
		if (sellNowBuy > 0)
		{
			m_sellNUm.text = sellPrice * sellNowBuy + (WordManager.Singleton.Open ? "" : "文");
		}
		else
		{
			m_sellNUm.text = sellPrice + (WordManager.Singleton.Open ? "" : "文");
		}
		m_myYzShow.text = NumTool.GetGoldShow(Singleton<GDataManager>.Instance.playerData.sliver);
	}

	private void OnToggleClick(Toggle toggle, bool isOn, int index)
	{
		for (int i = 0; i < m_myAllToggle.Count; i++)
		{
			m_myAllToggle[i].GetComponent<ToggleItem>().SetTextShow(isShow: false);
			if (isOn && index == i)
			{
				m_myAllToggle[i].GetComponent<ToggleItem>().SetTextShow(isShow: true);
				MakeRoleItemList(i + 1);
			}
		}
	}

	private void MakeRoleItemList(int index, int defalutSelect = 0)
	{
		if (shopType == ShopType.ShopType_Aqwg)
		{
			m_sellSellTextShow.text = (WordManager.Singleton.Open ? "Sell Gold" : "出售银两:");
			m_sellMyYinzITextShow.text = (WordManager.Singleton.Open ? "My Gold" : "我的银两:");
		}
		m_nowsellShopItem = null;
		sellobjIndex = defalutSelect;
		itemIndex = index;
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		List<MyItemData> list = new List<MyItemData>();
		if (index == 1)
		{
			List<MyEuipData> source = (from d in playerData.GetAllMyEuip()
				where d.CanSellOnShop(m_shopId)
				select d).ToList();
			currIStealableList = ((IEnumerable<MyEuipData>)source).Select((Func<MyEuipData, IStealble>)((MyEuipData d) => d)).ToList();
		}
		else
		{
			list = Singleton<PlayerDataManager>.Instance.GetListMyItemDataByType((ItemStyle)index, (MyItemData d) => d.GetSellPrice() > 0);
			List<MyItemData> list2 = new List<MyItemData>();
			for (int num = 0; num < list.Count; num++)
			{
				if (Singleton<GDataManager>.Instance.GetGItemDataById(list[num].itemId) != null)
				{
					list2.Add(list[num]);
				}
			}
			currIStealableList = ((IEnumerable<MyItemData>)list2).Select((Func<MyItemData, IStealble>)((MyItemData d) => d)).ToList();
		}
		SetKongTips();
		m_kongTip.gameObject.SetActive(currIStealableList.Count == 0);
		descTip.gameObject.SetActive(currIStealableList.Count != 0);
		_recyclableScrollRect.ReloadData();
		_recyclableScrollRect.ScrollToIndex(defalutSelect);
	}

	public int GetItemCount()
	{
		return currIStealableList.Count;
	}

	public void SetCell(ICell cell, int index)
	{
		UIXingLiangShowItem item = cell as UIXingLiangShowItem;
		if (itemIndex == 1)
		{
			MyEuipData myEuipData = (MyEuipData)currIStealableList[index];
			item.SetUiData(myEuipData, itemIndex);
			item.name = myEuipData.guid;
		}
		else
		{
			MyItemData myItemData = (MyItemData)currIStealableList[index];
			item.SetUiData(myItemData, itemIndex);
			item.name = myItemData.itemId.ToString();
		}
		item.SetSelectState(data_currSelect == item.GetIStealbleData());
		Button component = item.transform.FindChildByName("Button").GetComponent<Button>();
		component.onClick.RemoveAllListeners();
		component.onClick.AddListener(delegate
		{
			SetSelectObj(index, item);
		});
		if (sellobjIndex == index)
		{
			SetSelectObj(index, item);
		}
	}

	private void SetSelectObj(int index, UIXingLiangShowItem item)
	{
		if (!(m_nowsellShopItem == item))
		{
			SetKongTips();
			if (m_nowsellShopItem != null)
			{
				m_nowsellShopItem.SetSelectState(state: false);
			}
			sellobjIndex = index;
			m_nowsellShopItem = item;
			data_currSelect = item.GetIStealbleData();
			m_nowsellShopItem.SetSelectState(state: true);
			UpRightSellData();
		}
	}

	private void Update()
	{
		if (isClick)
		{
			tempTime += Time.deltaTime;
			if (tempTime > 0.5f)
			{
				tempTime = 0f;
				isClick = false;
			}
		}
	}

	private void UpRightSellData()
	{
		bool flag = data_currSelect is MyEuipData;
		int isWq = (flag ? 1 : 0);
		MyItemData itemData = null;
		MyEuipData data = null;
		if (flag)
		{
			data = (MyEuipData)data_currSelect;
			sellKuCun = 1;
			sellNowBuy = 1;
			m_sellItemShow.SetUiData(data_currSelect, 1);
		}
		else
		{
			itemData = (MyItemData)data_currSelect;
			sellKuCun = data_currSelect.GetCount();
			sellNowBuy = Math.Clamp(sellNowBuy, (sellKuCun > 0) ? 1 : 0, sellKuCun);
			m_sellItemShow.SetUiData2(itemData);
		}
		int confId = data_currSelect.GetConfId();
		GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(confId);
		if (gItemDataById != null)
		{
			m_sellItemTextShow.text = gItemDataById.text;
		}
		else
		{
			GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(confId);
			if (gEquipData != null)
			{
				m_sellItemTextShow.text = gEquipData.text;
			}
		}
		int price = data_currSelect.GetSellPrice();
		m_sellItemShow.gameObject.SetActive(value: true);
		m_sellItemNumTextShow.SetTextWithoutNotify(sellNowBuy.ToString());
		SetSellNUmShow();
		m_sellBtn.onClick.RemoveAllListeners();
		m_sellBtn.onClick.AddListener(delegate
		{
			if (!isClick)
			{
				isClick = true;
				if (sellKuCun <= 0)
				{
					UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Can not do it" : "库存不足", 0L);
				}
				else
				{
					PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
					int num = price * sellNowBuy;
					if (isWq == 1)
					{
						if (!playerData.listMyEuipData.Contains(data))
						{
							UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "has destroyed" : "物品已销毁", 0L);
							return;
						}
						playerData.listMyEuipData.Remove(data);
					}
					else
					{
						if (!CaptureConfig.CheckCanShopSellServant(itemData, m_shopId))
						{
							return;
						}
						bool flag2 = true;
						bool flag3 = true;
						for (int i = 0; i < playerData.listMyItemData.Count; i++)
						{
							if (playerData.listMyItemData[i].itemId == itemData.itemId)
							{
								if (playerData.listMyItemData[i].count >= sellNowBuy)
								{
									flag2 = true;
								}
								else
								{
									flag3 = false;
								}
								break;
							}
						}
						if (!flag2)
						{
							UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "has destroyed" : "物品已销毁", 0L);
							return;
						}
						if (!flag3)
						{
							UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Can not do it" : "物品剩余数量不足", 0L);
							return;
						}
						playerData.RemoveItemNew(itemData, sellNowBuy);
					}
					Singleton<PlayerDataManager>.Instance.ChangeCurrency(CurrencyStyle.CurrencyStyle_Sliver, num);
					if (bindNpcData != null && num != 0)
					{
						bindNpcData.goldCoin = Mathf.Max(0, bindNpcData.goldCoin - num);
					}
					if (sellNowBuy >= sellKuCun)
					{
						if ((bool)m_nowsellShopItem)
						{
							int defalutSelect = sellobjIndex;
							if (sellobjIndex == GetItemCount() - 1)
							{
								defalutSelect = ((GetItemCount() != 0) ? (sellobjIndex - 1) : 0);
							}
							MakeRoleItemList(itemIndex, defalutSelect);
						}
					}
					else
					{
						sellKuCun -= sellNowBuy;
						if (sellNowBuy > sellKuCun)
						{
							sellNowBuy = sellKuCun;
						}
						m_nowsellShopItem.SetNum(sellKuCun);
						UpRightSellData();
					}
					UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "ok" : "出售成功", 0L);
					EventSystem.Fire(EventName.PlaySound, WordManager.Singleton.Open ? "ok" : "出售成功");
				}
			}
		});
		m_batchSellBtn.onClick.RemoveAllListeners();
		m_batchSellBtn.onClick.AddListener(delegate
		{
			GameEventManager.Instance.CopySelectToTempList();
			string text = "UIBatchSell";
			GameObject gameObject = UnityEngine.Object.Instantiate(MonoSingleton<ResManager>.Instance.GetObjByName(text), base.transform.parent, worldPositionStays: false);
			gameObject.name = text;
			UIManager.Instance.OpenUI(text);
			uiBatchSell = gameObject.GetComponent<UIBatchSell>();
			uiBatchSell.RefreshView((ItemStyle)itemIndex, m_shopId, bindNpcData, delegate
			{
				GetAllSelectable();
				MakeRoleItemList(itemIndex);
				GameEventManager.Instance.SetSelectGameObject(m_batchSellBtn.gameObject);
			});
		});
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

	private void SetKongTips()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		m_myYzShow.text = NumTool.GetGoldShow(playerData.sliver);
		m_sellBtn.onClick.RemoveAllListeners();
		m_sellItemNumTextShow.text = "1";
		m_sellNUm.text = 0 + (WordManager.Singleton.Open ? "" : "文");
		m_sellItemTextShow.text = "";
		m_sellItemShow.gameObject.SetActive(value: false);
	}

	private void OnToggleBuySellClick(Toggle toggle, bool isOn, int index)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		for (int i = 0; i < m_myBuySellToggle.Count; i++)
		{
			if (index == i && isOn)
			{
				m_myBuySellToggle[i].GetComponent<ToggleItem>().SetTextShow(isShow: true);
				m_buy.SetActive(value: false);
				m_sell.SetActive(value: true);
				_gamepadUI.SetShowSellActive(isShow: false);
				m_myYzShow.text = NumTool.GetGoldShow(playerData.sliver);
				OnToggleClick(null, isOn: true, 0);
			}
			else
			{
				m_myBuySellToggle[i].GetComponent<ToggleItem>().SetTextShow(isShow: false);
				m_buy.SetActive(value: true);
				m_sell.SetActive(value: false);
				_gamepadUI.SetShowSellActive(isShow: true);
				StopCoroutine("UpdataShopTime");
				StartCoroutine("UpdataShopTime");
				SetSellData();
				m_myYzShow.text = NumTool.GetGoldShow(playerData.sliver);
			}
		}
	}

	private void SetSellData()
	{
	}
}
