using System;
using System.Collections.Generic;
using System.Linq;
using GProject;
using IEvent;
using UnityEngine;
using UnityEngine.UI;

[Obsolete("已被 UIShopShow 替代")]
public class UIGameShop : MonoBehaviour
{
	public Transform[] transforms;

	public GameObject[] objs;

	public Text[] texts;

	public Button[] buttons;

	public Image[] images;

	[SerializeField]
	private Image ImageSliver;

	[SerializeField]
	private Image ImageGold;

	[SerializeField]
	private Image[] ImagePrice;

	[SerializeField]
	private Text[] textsPrice;

	[SerializeField]
	private Text[] textsPrice2;

	[SerializeField]
	private GameObject objPrice;

	[SerializeField]
	private GameObject objPrice2;

	private Transform _transform;

	private GProject.ItemType[] itemTypes = new GProject.ItemType[6]
	{
		GProject.ItemType.装备,
		GProject.ItemType.药品,
		GProject.ItemType.食物,
		GProject.ItemType.秘籍,
		GProject.ItemType.材料,
		GProject.ItemType.其他
	};

	private PlayerData playerData;

	private int shopId;

	private int selectTapIndex;

	private int showItemIndex;

	private ShopData shopData;

	private SaveShopData saveShopData;

	private int totalPrice;

	private GProject.ItemType selectItemType;

	private List<object> listBackSellItems;

	private int selectBuyCount = 1;

	private GameObject objSelect;

	private void Awake()
	{
		_transform = base.transform;
		InitButtons();
	}

	private void OnDestroy()
	{
	}

	private void ShowTapSelect()
	{
		transforms[2].SimplePool(3, delegate(Transform trans, int index)
		{
			if (index == selectTapIndex)
			{
				trans.localScale = Vector3.one * 1.1f;
			}
			else
			{
				trans.localScale = Vector3.one;
			}
		});
		objs[0].SetActive(selectTapIndex == 1);
		objs[1].SetActive(selectTapIndex != 1);
		objs[2].SetActive(selectTapIndex == 2);
		objs[3].SetActive(selectTapIndex == 0);
	}

	private void InitButtons()
	{
		ShowTapSelect();
		transforms[2].SimplePool(3, delegate(Transform trans, int index)
		{
			Button.ButtonClickedEvent onClick = trans.GetComponent<Button>().onClick;
			onClick.RemoveAllListeners();
			onClick.AddListener(delegate
			{
				selectTapIndex = index;
				showItemIndex = 0;
				ShowTapSelect();
				if (selectTapIndex == 0)
				{
					OpenShop(shopId);
				}
				else if (selectTapIndex == 1)
				{
					selectItemType = GProject.ItemType.装备;
				}
				else
				{
					_ = selectTapIndex;
					_ = 2;
				}
				SecondUpdate();
			});
		});
		buttons[0].onClick.AddListener(delegate
		{
			buttons[0].enabled = false;
			if (shopData != null && saveShopData != null)
			{
				Transform transform = UIManager.Instance.OpenUI("UITip");
				if (transform == null)
				{
					return;
				}
				(int, ItemUseType, bool) updatePrice = shopData.GetUpdatePrice();
				int price = updatePrice.Item1;
				if (updatePrice.Item3)
				{
					price *= saveShopData.updateCount + 1;
				}
				string text = null;
				switch (updatePrice.Item2)
				{
				case ItemUseType.silver:
					text = $"{price / 1000}两{price % 1000}文";
					break;
				case ItemUseType.Sectcoin:
					text = $"{price}门派贡献";
					break;
				case ItemUseType.Gold:
					text = $"{price}元宝";
					break;
				}
				transform.GetComponent<UITip>().ShowTip("提示", "确认花费<color=green>" + text + "</color>补货？", delegate
				{
					switch (updatePrice.Item2)
					{
					case ItemUseType.silver:
						if (playerData.sliver < price)
						{
							UIManager.Instance.ShowGetItemAddToList(null, "<color=red>银两不足</color>", 0L);
							return;
						}
						playerData.sliver -= price;
						break;
					case ItemUseType.Sectcoin:
						if (playerData.sectcoin < price)
						{
							UIManager.Instance.ShowGetItemAddToList(null, "<color=red>门派贡献不足</color>", 0L);
							return;
						}
						playerData.sectcoin -= price;
						break;
					case ItemUseType.Gold:
						if (playerData.gold < price)
						{
							UIManager.Instance.ShowGetItemAddToList(null, "<color=red>元宝不足</color>", 0L);
							return;
						}
						playerData.gold -= price;
						break;
					}
					saveShopData.UpdateShop();
					OpenShop(shopId);
					UIManager.Instance.ShowGetItemAddToList(null, "<color=yellow>补货</color>成功", 0L);
				}, null);
			}
			buttons[0].enabled = true;
		});
		transforms[1].SimplePool(itemTypes.Length, delegate(Transform trans, int index)
		{
			Button btn = trans.GetComponent<Button>();
			btn.onClick.RemoveAllListeners();
			btn.onClick.AddListener(delegate
			{
				UIManager.Instance.EnableButtonFalse(btn);
				GProject.ItemType itemType = itemTypes[index];
				ShowItem(itemType);
			});
		});
	}

	private void OnEnable()
	{
		if (selectTapIndex != 0)
		{
			selectTapIndex = 0;
			SecondUpdate();
		}
		EventSystem.Bind(EventName.SecondUpdate, SecondUpdate);
	}

	private void OnDisable()
	{
		shopId = 0;
		EventSystem.UnBind(EventName.SecondUpdate, SecondUpdate);
	}

	public void SecondUpdate()
	{
		UpdateShopData();
		GameManager.Instance.GetCurrentServerTime();
		DateTime currentServerDateTime = GameManager.Instance.GetCurrentServerDateTime();
		if (selectTapIndex == 0)
		{
			TimeSpan timeSpan = TimeUtil.GetDateTimeByMilliseconds(saveShopData.updateTime) - currentServerDateTime;
			texts[3].text = $"{timeSpan.Hours:D2}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}";
		}
		else if (selectTapIndex == 1)
		{
			ShowItem(selectItemType);
		}
		else if (selectTapIndex == 2)
		{
			ShowBackSellItems();
		}
	}

	private void UpdateShopData()
	{
		if (playerData != null && shopId != 0)
		{
			playerData.UpdateShopData(shopId);
		}
	}

	public void OpenShop(int _shopId)
	{
		Singleton<GDataManager>.Instance.LoadShopData();
		shopId = _shopId;
		playerData = Singleton<GDataManager>.Instance.playerData;
		shopData = Singleton<GDataManager>.Instance.GetShopDataById(shopId);
		if (shopData == null)
		{
			return;
		}
		saveShopData = playerData.GetSaveShopDataById(shopId);
		UpdateShopData();
		texts[0].text = shopData.名称;
		List<ShopItemData> listShopItemDatas = Singleton<GDataManager>.Instance.GetListShopItem(shopId);
		if (listShopItemDatas.Count <= showItemIndex)
		{
			showItemIndex = 0;
		}
		transforms[0].SimplePool(listShopItemDatas.Count, delegate(Transform trans, int index)
		{
			ShopItemData shopItemData2 = listShopItemDatas[index];
			int inventoryCount = saveShopData.GetInventoryCount(shopItemData2.商品ID);
			if (inventoryCount < 0)
			{
				saveShopData.AddShopItem(shopItemData2.商品ID, shopItemData2.库存);
				inventoryCount = saveShopData.GetInventoryCount(shopItemData2.商品ID);
			}
			GameObject select = trans.Find("Select").gameObject;
			if (index == showItemIndex)
			{
				objSelect = select;
				objSelect.SetActive(value: true);
			}
			else
			{
				select.SetActive(value: false);
			}
			Button button = trans.GetComponent<Button>();
			trans.FindChildByName("Text1").GetComponent<Text>().text = "库存:";
			trans.FindChildByName("TextNum").GetComponent<Text>().text = inventoryCount.ToString();
			trans.FindChildByName("BgPrice/TextPrice").GetComponent<Text>().text = shopItemData2.GetPrice().ToString();
			ItemUseType priceType = shopItemData2.GetPriceType();
			GameObject gameObject = trans.FindChildByName("ImageCurrency").gameObject;
			Image component = trans.FindChildByName("ImageCurrency/ImageCurrencyIcon").GetComponent<Image>();
			switch (priceType)
			{
			case ItemUseType.silver:
				gameObject.SetActive(value: true);
				component.sprite = ImageSliver.sprite;
				break;
			case ItemUseType.Gold:
				gameObject.SetActive(value: true);
				component.sprite = ImageGold.sprite;
				break;
			default:
				gameObject.SetActive(value: false);
				break;
			}
			string text = null;
			if (shopItemData2.道具ID < 910000)
			{
				GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(shopItemData2.道具ID);
				trans.FindChildByName("TextName").GetComponent<Text>().text = gEquipData.道具名;
				text = gEquipData.icon;
			}
			else
			{
				GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(shopItemData2.道具ID);
				trans.FindChildByName("TextName").GetComponent<Text>().text = gItemDataById.道具名;
				text = gItemDataById.icon;
			}
			Image component2 = trans.FindChildByName("Item").GetComponent<Image>();
			Singleton<GDataManager>.Instance.LoadIcon(component2, text);
			Button.ButtonClickedEvent onClick = button.onClick;
			onClick.RemoveAllListeners();
			onClick.AddListener(delegate
			{
				button.enabled = false;
				if (objSelect != null)
				{
					objSelect.SetActive(value: false);
				}
				objSelect = select;
				objSelect.SetActive(value: true);
				showItemIndex = index;
				ShowBg2(shopItemData2);
				button.enabled = true;
			});
		});
		ShopItemData shopItemData = null;
		if (listShopItemDatas.Count > showItemIndex)
		{
			shopItemData = listShopItemDatas[showItemIndex];
		}
		ShowBg2(shopItemData);
	}

	public void ShowBg2(ShopItemData shopItemData)
	{
		if (shopItemData == null)
		{
			transforms[3].gameObject.SetActive(value: false);
			return;
		}
		texts[7].text = "购买";
		transforms[3].gameObject.SetActive(value: true);
		Transform trans = transforms[3];
		string text = null;
		string text2 = null;
		if (shopItemData.道具ID < 910000)
		{
			GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(shopItemData.道具ID);
			text2 = gEquipData.道具名;
			texts[1].text = gEquipData.text;
			text = gEquipData.icon;
		}
		else
		{
			GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(shopItemData.道具ID);
			texts[1].text = gItemDataById.text;
			text = gItemDataById.icon;
			text2 = gItemDataById.道具名;
		}
		trans.FindChildByName("TextName").GetComponent<Text>().text = text2;
		Singleton<GDataManager>.Instance.LoadIcon(images[0], text);
		int price = shopItemData.GetPrice();
		ItemUseType priceType = shopItemData.GetPriceType();
		switch (priceType)
		{
		case ItemUseType.silver:
			objPrice.SetActive(value: true);
			objPrice2.SetActive(value: false);
			ImagePrice[0].sprite = ImageSliver.sprite;
			ImagePrice[1].sprite = ImageSliver.sprite;
			textsPrice[1].text = $"{playerData.sliver / 1000}两{playerData.sliver % 1000}文";
			break;
		case ItemUseType.Gold:
			objPrice.SetActive(value: true);
			objPrice2.SetActive(value: false);
			ImagePrice[0].sprite = ImageGold.sprite;
			ImagePrice[1].sprite = ImageGold.sprite;
			textsPrice[1].text = playerData.gold.ToString();
			break;
		default:
			objPrice.SetActive(value: false);
			objPrice2.SetActive(value: true);
			textsPrice2[1].text = playerData.sectcoin.ToString();
			break;
		}
		int count = saveShopData.GetInventoryCount(shopItemData.商品ID);
		int buyNum = selectBuyCount;
		if (buyNum > count)
		{
			buyNum = 1;
			selectBuyCount = 1;
		}
		Action showPrice = delegate
		{
			totalPrice = price * buyNum;
			switch (priceType)
			{
			case ItemUseType.silver:
				textsPrice[0].text = $"{totalPrice / 1000}两{totalPrice % 1000}文";
				break;
			case ItemUseType.Gold:
				textsPrice[0].text = totalPrice.ToString();
				objPrice.SetActive(value: true);
				objPrice2.SetActive(value: false);
				ImagePrice[0].sprite = ImageGold.sprite;
				ImagePrice[1].sprite = ImageGold.sprite;
				break;
			default:
				objPrice.SetActive(value: false);
				objPrice2.SetActive(value: true);
				textsPrice2[0].text = totalPrice.ToString();
				break;
			}
			trans.FindChildByName("bgBuy/TexBuyCount").GetComponent<Text>().text = $"{buyNum}/{count}";
		};
		showPrice();
		Button.ButtonClickedEvent onClick = trans.FindChildByName("bgBuy/BtnLeft").GetComponent<Button>().onClick;
		onClick.RemoveAllListeners();
		onClick.AddListener(delegate
		{
			if (buyNum > 1)
			{
				buyNum--;
				selectBuyCount = buyNum;
				showPrice();
			}
		});
		Button.ButtonClickedEvent onClick2 = trans.FindChildByName("bgBuy/BtnRight").GetComponent<Button>().onClick;
		onClick2.RemoveAllListeners();
		onClick2.AddListener(delegate
		{
			if (buyNum < count)
			{
				buyNum++;
				selectBuyCount = buyNum;
				showPrice();
			}
		});
		Button btnBuy = trans.FindChildByName("BtnBuy").GetComponent<Button>();
		Button.ButtonClickedEvent onClick3 = btnBuy.onClick;
		onClick3.RemoveAllListeners();
		onClick3.AddListener(delegate
		{
			UIManager.Instance.EnableButtonFalse(btnBuy);
			if (count < buyNum)
			{
				UIManager.Instance.ShowGetItemAddToList(null, "<color=red>库存不足</color>", 0L);
			}
			else
			{
				switch (priceType)
				{
				case ItemUseType.silver:
					if (totalPrice > playerData.sliver)
					{
						UIManager.Instance.ShowGetItemAddToList(null, "<color=red>银两不足</color>", 0L);
						return;
					}
					playerData.sliver -= totalPrice;
					textsPrice[1].text = $"{playerData.sliver / 1000}两{playerData.sliver % 1000}文";
					break;
				case ItemUseType.Gold:
					if (totalPrice > playerData.gold)
					{
						UIManager.Instance.ShowGetItemAddToList(null, "<color=red>黄金不足</color>", 0L);
						return;
					}
					playerData.gold -= totalPrice;
					textsPrice[1].text = $"{playerData.gold}";
					break;
				case ItemUseType.Sectcoin:
					if (totalPrice > playerData.sectcoin)
					{
						UIManager.Instance.ShowGetItemAddToList(null, "<color=red>门派贡献不足</color>", 0L);
						return;
					}
					playerData.sectcoin -= totalPrice;
					textsPrice2[1].text = $"{playerData.sectcoin}";
					break;
				}
				count -= buyNum;
				playerData.AddItem(shopItemData.道具ID, buyNum);
				saveShopData.updateShopItem(shopItemData.商品ID, count);
				if (shopItemData.唯一)
				{
					playerData.AddOnlyShopItem(shopItemData.商品ID);
				}
				OpenShop(shopId);
			}
		});
	}

	public void OnClose()
	{
		UIManager.Instance.CloseUI("UIGameShop");
	}

	private void InitEquipList()
	{
		List<MyEuipData> listEquip = playerData.GetAllMyEuip().Where(delegate(MyEuipData myEuipData2)
		{
			GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(myEuipData2.quipId);
			return gEquipData != null && gEquipData.GetSellPrice() > 0;
		}).ToList();
		transforms[0].SimplePool(listEquip.Count, delegate(Transform trans, int index)
		{
			MyEuipData myEuipData2 = listEquip[index];
			GEquipData data = Singleton<GDataManager>.Instance.GetGEquipData(myEuipData2.quipId);
			if (data == null)
			{
				trans.gameObject.SetActive(value: false);
			}
			else
			{
				GameObject select = trans.Find("Select").gameObject;
				if (index == showItemIndex)
				{
					objSelect = select;
					objSelect.SetActive(value: true);
				}
				else
				{
					select.SetActive(value: false);
				}
				Button button = trans.GetComponent<Button>();
				trans.FindChildByName("BgPrice/TextPrice").GetComponent<Text>().text = data.GetSellPrice().ToString();
				Image component = trans.FindChildByName("Item").GetComponent<Image>();
				Singleton<GDataManager>.Instance.LoadIcon(component, data.icon);
				trans.FindChildByName("ImageCurrency").gameObject.SetActive(value: true);
				Button.ButtonClickedEvent onClick = button.onClick;
				trans.FindChildByName("Text1").GetComponent<Text>().text = "拥有:";
				trans.Find("TextNum").GetComponent<Text>().text = "1";
				trans.FindChildByName("TextName").GetComponent<Text>().text = data.道具名;
				onClick.RemoveAllListeners();
				onClick.AddListener(delegate
				{
					button.enabled = false;
					if (objSelect != null)
					{
						objSelect.SetActive(value: false);
					}
					objSelect = select;
					objSelect.SetActive(value: true);
					showItemIndex = index;
					ShowSelectData(data, myEuipData2);
					button.enabled = true;
				});
			}
		});
		GEquipData equipData = null;
		MyEuipData myEuipData = null;
		if (showItemIndex >= listEquip.Count)
		{
			showItemIndex = 0;
		}
		if (listEquip.Count > showItemIndex)
		{
			myEuipData = listEquip[showItemIndex];
			equipData = Singleton<GDataManager>.Instance.GetGEquipData(myEuipData.quipId);
		}
		ShowSelectData(equipData, myEuipData);
	}

	private void ShowItem(GProject.ItemType itemType)
	{
		selectItemType = itemType;
		if (itemType == GProject.ItemType.装备)
		{
			InitEquipList();
		}
		else
		{
			ShowItemType(itemType);
		}
	}

	public void ShowItemType(GProject.ItemType itemType)
	{
		List<MyItemData> listItemData = playerData.GetListMyItemDataByType(itemType).Where(delegate(MyItemData myItemData2)
		{
			GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(myItemData2.itemId);
			return gItemDataById != null && gItemDataById.GetSellPrice() > 0;
		}).ToList();
		if (showItemIndex >= listItemData.Count)
		{
			showItemIndex = 0;
		}
		transforms[0].SimplePool(listItemData.Count, delegate(Transform trans, int index)
		{
			MyItemData myItemData2 = listItemData[index];
			GItemData data = Singleton<GDataManager>.Instance.GetGItemDataById(myItemData2.itemId);
			if (data == null)
			{
				trans.gameObject.SetActive(value: false);
			}
			else
			{
				GameObject gameObject = trans.Find("Select").gameObject;
				if (index == showItemIndex)
				{
					objSelect = gameObject;
					objSelect.SetActive(value: true);
				}
				else
				{
					gameObject.SetActive(value: false);
				}
				trans.FindChildByName("BgPrice/TextPrice").GetComponent<Text>().text = data.GetSellPrice().ToString();
				Image component = trans.FindChildByName("Item").GetComponent<Image>();
				Singleton<GDataManager>.Instance.LoadIcon(component, data.icon);
				trans.FindChildByName("ImageCurrency").gameObject.SetActive(value: true);
				Button.ButtonClickedEvent onClick = trans.GetComponent<Button>().onClick;
				trans.Find("TextNum").GetComponent<Text>().text = myItemData2.count.ToString();
				trans.FindChildByName("Text1").GetComponent<Text>().text = "拥有:";
				trans.FindChildByName("TextName").GetComponent<Text>().text = data.道具名;
				onClick.RemoveAllListeners();
				onClick.AddListener(delegate
				{
					showItemIndex = index;
					ShowSelectData(data, myItemData2);
				});
			}
		});
		MyItemData myItemData = null;
		GItemData itemData = null;
		if (listItemData.Count > showItemIndex)
		{
			myItemData = listItemData[showItemIndex];
			itemData = Singleton<GDataManager>.Instance.GetGItemDataById(myItemData.itemId);
		}
		ShowSelectData(itemData, myItemData);
	}

	public void ShowSelectData(GItemData itemData, MyItemData myItemData)
	{
		if (itemData == null)
		{
			transforms[3].gameObject.SetActive(value: false);
			return;
		}
		objPrice.SetActive(value: true);
		objPrice2.SetActive(value: false);
		texts[7].text = "出售";
		transforms[3].gameObject.SetActive(value: true);
		Transform trans = transforms[3];
		string text = null;
		string text2 = null;
		text2 = itemData.道具名;
		texts[1].text = itemData.text;
		text = itemData.icon;
		trans.FindChildByName("TextName").GetComponent<Text>().text = text2;
		texts[2].text = $"{playerData.sliver / 1000}两{playerData.sliver % 1000}文";
		Singleton<GDataManager>.Instance.LoadIcon(images[0], text);
		int price = itemData.GetSellPrice();
		int count = myItemData.count;
		int buyNum = selectBuyCount;
		if (buyNum > count)
		{
			buyNum = 1;
			selectBuyCount = 1;
		}
		Action showPrice = delegate
		{
			totalPrice = price * buyNum;
			textsPrice[0].text = $"{totalPrice / 1000}两{totalPrice % 1000}文";
			trans.FindChildByName("bgBuy/TexBuyCount").GetComponent<Text>().text = $"{buyNum}/{count}";
		};
		showPrice();
		Button.ButtonClickedEvent onClick = trans.FindChildByName("bgBuy/BtnLeft").GetComponent<Button>().onClick;
		onClick.RemoveAllListeners();
		onClick.AddListener(delegate
		{
			if (buyNum > 1)
			{
				buyNum--;
				selectBuyCount = buyNum;
				showPrice();
			}
		});
		Button.ButtonClickedEvent onClick2 = trans.FindChildByName("bgBuy/BtnRight").GetComponent<Button>().onClick;
		onClick2.RemoveAllListeners();
		onClick2.AddListener(delegate
		{
			if (buyNum < count)
			{
				buyNum++;
				selectBuyCount = buyNum;
				showPrice();
			}
		});
		Button btnBuy = trans.FindChildByName("BtnBuy").GetComponent<Button>();
		Button.ButtonClickedEvent onClick3 = btnBuy.onClick;
		onClick3.RemoveAllListeners();
		onClick3.AddListener(delegate
		{
			UIManager.Instance.EnableButtonFalse(btnBuy);
			if (count < buyNum)
			{
				UIManager.Instance.ShowGetItemAddToList(null, "<color=red>数量不足</color>", 0L);
			}
			else
			{
				count -= buyNum;
				if (itemData.IsGoldSellPrice())
				{
					playerData.gold += totalPrice;
					UIManager.Instance.ShowGetItemAddToList(null, "<color=yellow>元宝</color>", totalPrice);
				}
				else
				{
					playerData.sliver += totalPrice;
					UIManager.Instance.ShowGetItemAddToList(null, $"<color=yellow>银两: +{totalPrice}文</color>", 0L);
				}
				playerData.RemoveItem(myItemData, buyNum);
				if (buyNum == myItemData.count)
				{
					saveShopData.AddItemData(myItemData);
				}
				else
				{
					MyItemData myItemData2 = myItemData.Copy();
					myItemData2.count = buyNum;
					saveShopData.AddItemData(myItemData2);
				}
				texts[2].text = $"{playerData.sliver / 1000}两{playerData.sliver % 1000}文";
				ShowItem(selectItemType);
			}
		});
	}

	public void ShowSelectData(GEquipData equipData, MyEuipData myEquipData)
	{
		if (equipData == null)
		{
			transforms[3].gameObject.SetActive(value: false);
			return;
		}
		objPrice.SetActive(value: true);
		objPrice2.SetActive(value: false);
		texts[7].text = "出售";
		transforms[3].gameObject.SetActive(value: true);
		Transform trans = transforms[3];
		string text = null;
		string text2 = null;
		text2 = equipData.道具名;
		texts[1].text = equipData.text;
		text = equipData.icon;
		trans.FindChildByName("TextName").GetComponent<Text>().text = text2;
		texts[2].text = $"{playerData.sliver / 1000}两{playerData.sliver % 1000}文";
		Singleton<GDataManager>.Instance.LoadIcon(images[0], text);
		int price = equipData.GetSellPrice();
		int count = 1;
		selectBuyCount = 1;
		int buyNum = selectBuyCount;
		Action showPrice = delegate
		{
			totalPrice = price * buyNum;
			textsPrice[0].text = $"{totalPrice / 1000}两{totalPrice % 1000}文";
			trans.FindChildByName("bgBuy/TexBuyCount").GetComponent<Text>().text = $"{buyNum}/{count}";
		};
		showPrice();
		Button.ButtonClickedEvent onClick = trans.FindChildByName("bgBuy/BtnLeft").GetComponent<Button>().onClick;
		onClick.RemoveAllListeners();
		onClick.AddListener(delegate
		{
			if (buyNum > 1)
			{
				buyNum--;
				showPrice();
			}
		});
		Button.ButtonClickedEvent onClick2 = trans.FindChildByName("bgBuy/BtnRight").GetComponent<Button>().onClick;
		onClick2.RemoveAllListeners();
		onClick2.AddListener(delegate
		{
			if (buyNum < count)
			{
				buyNum++;
				showPrice();
			}
		});
		Button btnBuy = trans.FindChildByName("BtnBuy").GetComponent<Button>();
		Button.ButtonClickedEvent onClick3 = btnBuy.onClick;
		onClick3.RemoveAllListeners();
		onClick3.AddListener(delegate
		{
			UIManager.Instance.EnableButtonFalse(btnBuy);
			if (count < buyNum)
			{
				UIManager.Instance.ShowGetItemAddToList(null, "<color=red>数量不足</color>", 0L);
			}
			else
			{
				count -= buyNum;
				if (equipData.IsGoldSellPrice())
				{
					playerData.gold += totalPrice;
					UIManager.Instance.ShowGetItemAddToList(null, "<color=yellow>元宝</color>", totalPrice);
				}
				else
				{
					playerData.sliver += totalPrice;
					UIManager.Instance.ShowGetItemAddToList(null, $"<color=yellow>银两: +{totalPrice}文</color>", 0L);
				}
				playerData.RemoveItem(myEquipData);
				saveShopData.AddItemData(myEquipData);
				texts[2].text = $"{playerData.sliver / 1000}两{playerData.sliver % 1000}文";
				ShowItem(selectItemType);
			}
		});
	}

	public void ShowBackSellItems()
	{
		listBackSellItems = saveShopData.GetItemsBackSell();
		if (showItemIndex >= listBackSellItems.Count)
		{
			showItemIndex = 0;
		}
		transforms[0].SimplePool(listBackSellItems.Count, delegate(Transform trans, int index)
		{
			object obj2 = listBackSellItems[index];
			string text = null;
			string text2 = null;
			int num = 1;
			int num2 = 1;
			if (obj2 is MyEuipData)
			{
				MyEuipData myEuipData = (MyEuipData)obj2;
				num = 1;
				GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(myEuipData.quipId);
				text = gEquipData.道具名;
				num2 = gEquipData.GetSellPrice();
				text2 = gEquipData.icon;
				if (gEquipData == null)
				{
					trans.gameObject.SetActive(value: false);
					return;
				}
			}
			else
			{
				MyItemData myItemData = (MyItemData)obj2;
				num = myItemData.count;
				GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(myItemData.itemId);
				text = gItemDataById.道具名;
				num2 = gItemDataById.GetSellPrice();
				text2 = gItemDataById.icon;
				if (gItemDataById == null)
				{
					trans.gameObject.SetActive(value: false);
					return;
				}
			}
			GameObject select = trans.Find("Select").gameObject;
			if (index == showItemIndex)
			{
				objSelect = select;
				objSelect.SetActive(value: true);
			}
			else
			{
				select.SetActive(value: false);
			}
			Button button = trans.GetComponent<Button>();
			trans.FindChildByName("BgPrice/TextPrice").GetComponent<Text>().text = num2.ToString();
			Image component = trans.FindChildByName("Item").GetComponent<Image>();
			Singleton<GDataManager>.Instance.LoadIcon(component, text2);
			Button.ButtonClickedEvent onClick = button.onClick;
			trans.Find("TextNum").GetComponent<Text>().text = num.ToString();
			trans.FindChildByName("Text1").GetComponent<Text>().text = "数量:";
			trans.FindChildByName("TextName").GetComponent<Text>().text = text;
			onClick.RemoveAllListeners();
			onClick.AddListener(delegate
			{
				button.enabled = false;
				if (objSelect != null)
				{
					objSelect.SetActive(value: false);
				}
				objSelect = select;
				objSelect.SetActive(value: true);
				showItemIndex = index;
				ShowBackSellItems();
				button.enabled = true;
			});
		});
		object obj = null;
		bool flag = listBackSellItems.Count > showItemIndex;
		texts[4].gameObject.SetActive(flag);
		texts[5].gameObject.SetActive(flag);
		texts[6].gameObject.SetActive(!flag);
		if (flag)
		{
			obj = listBackSellItems[showItemIndex];
			long updateTimeItemBackSell = saveShopData.GetUpdateTimeItemBackSell(showItemIndex);
			DateTime currentServerDateTime = GameManager.Instance.GetCurrentServerDateTime();
			TimeSpan timeSpan = TimeUtil.GetDateTimeByMilliseconds(updateTimeItemBackSell) - currentServerDateTime;
			texts[4].text = $"{timeSpan.Hours:D2}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}";
		}
		ShowSelectBackSellItem(obj);
	}

	private void ShowSelectBackSellItem(object obj)
	{
		if (obj == null)
		{
			transforms[3].gameObject.SetActive(value: false);
			return;
		}
		objPrice.SetActive(value: true);
		objPrice2.SetActive(value: false);
		transforms[3].gameObject.SetActive(value: true);
		Transform trans = transforms[3];
		texts[7].text = "回购";
		bool IsGoldSellPrice = false;
		string text = null;
		string text2 = null;
		string text3 = null;
		int count = 1;
		int price = 1;
		if (obj is MyEuipData)
		{
			MyEuipData myEuipData = (MyEuipData)obj;
			count = 1;
			GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(myEuipData.quipId);
			text = gEquipData.道具名;
			price = gEquipData.GetSellPrice();
			text2 = gEquipData.icon;
			text3 = gEquipData.text;
			IsGoldSellPrice = gEquipData.IsGoldSellPrice();
			if (gEquipData == null)
			{
				trans.gameObject.SetActive(value: false);
				return;
			}
		}
		else
		{
			MyItemData myItemData = (MyItemData)obj;
			count = myItemData.count;
			GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(myItemData.itemId);
			text = gItemDataById.道具名;
			price = gItemDataById.GetSellPrice();
			text2 = gItemDataById.icon;
			text3 = gItemDataById.text;
			IsGoldSellPrice = gItemDataById.IsGoldSellPrice();
			if (gItemDataById == null)
			{
				trans.gameObject.SetActive(value: false);
				return;
			}
		}
		texts[1].text = text3;
		trans.FindChildByName("TextName").GetComponent<Text>().text = text;
		texts[2].text = $"{playerData.sliver / 1000}两{playerData.sliver % 1000}文";
		Singleton<GDataManager>.Instance.LoadIcon(images[0], text2);
		int buyNum = selectBuyCount;
		if (buyNum > count)
		{
			buyNum = 1;
			selectBuyCount = 1;
		}
		Action showPrice = delegate
		{
			totalPrice = price * buyNum;
			textsPrice[0].text = $"{totalPrice / 1000}两{totalPrice % 1000}文";
			trans.FindChildByName("bgBuy/TexBuyCount").GetComponent<Text>().text = $"{buyNum}/{count}";
		};
		showPrice();
		Button.ButtonClickedEvent onClick = trans.FindChildByName("bgBuy/BtnLeft").GetComponent<Button>().onClick;
		onClick.RemoveAllListeners();
		onClick.AddListener(delegate
		{
			if (buyNum > 1)
			{
				buyNum--;
				selectBuyCount = buyNum;
				showPrice();
			}
		});
		Button.ButtonClickedEvent onClick2 = trans.FindChildByName("bgBuy/BtnRight").GetComponent<Button>().onClick;
		onClick2.RemoveAllListeners();
		onClick2.AddListener(delegate
		{
			if (buyNum < count)
			{
				buyNum++;
				selectBuyCount = buyNum;
				showPrice();
			}
		});
		Button btnBuy = trans.FindChildByName("BtnBuy").GetComponent<Button>();
		Button.ButtonClickedEvent onClick3 = btnBuy.onClick;
		onClick3.RemoveAllListeners();
		onClick3.AddListener(delegate
		{
			UIManager.Instance.EnableButtonFalse(btnBuy);
			if (count < buyNum)
			{
				UIManager.Instance.ShowGetItemAddToList(null, "<color=red>数量不足</color>", 0L);
			}
			else
			{
				count -= buyNum;
				if (IsGoldSellPrice)
				{
					if (playerData.gold < totalPrice)
					{
						UIManager.Instance.ShowGetItemAddToList(null, "<color=red>元宝不足</color>", 0L);
						return;
					}
					playerData.gold -= totalPrice;
					UIManager.Instance.ShowGetItemAddToList(null, "<color=yellow>元宝</color>", -totalPrice);
				}
				else
				{
					if (playerData.sliver < totalPrice)
					{
						UIManager.Instance.ShowGetItemAddToList(null, "<color=red>银两不足</color>", 0L);
						return;
					}
					playerData.sliver -= totalPrice;
					UIManager.Instance.ShowGetItemAddToList(null, $"<color=yellow>银两: -{totalPrice}文</color>", 0L);
				}
				if (obj is MyEuipData)
				{
					MyEuipData myEuipData2 = (MyEuipData)obj;
					playerData.GetListMyEuipData().Add(myEuipData2);
					saveShopData.RemoveItemData(myEuipData2);
				}
				else
				{
					MyItemData myItemData2 = (MyItemData)obj;
					playerData.AddItem(myItemData2.itemId, buyNum);
					if (buyNum == myItemData2.count)
					{
						saveShopData.RemoveItemData(myItemData2);
					}
					else
					{
						myItemData2.count -= buyNum;
					}
				}
				texts[2].text = $"{playerData.sliver / 1000}两{playerData.sliver % 1000}文";
				ShowBackSellItems();
			}
		});
	}
}
