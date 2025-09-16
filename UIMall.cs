using System.Collections.Generic;
using GProject;
using GProject.Data;
using UnityEngine;
using UnityEngine.UI;

public class UIMall : MonoBehaviour
{
	public Transform[] transforms;

	public GameObject[] objs;

	public Text[] texts;

	public Button[] buttons;

	public Image[] images;

	public Dropdown[] dropdowns;

	public InputField[] inputFields;

	private Transform _transform;

	private GameObject _gameObject;

	private List<(int money, int gold, int addGold)> listGold = new List<(int, int, int)>
	{
		(6, 60, 0),
		(30, 300, 50),
		(98, 980, 196),
		(198, 1980, 495),
		(328, 3280, 1093),
		(648, 6480, 3240)
	};

	private List<MallData> listMallData;

	private int butyNum = 1;

	private int totalPrice;

	private void Awake()
	{
		_transform = base.transform;
		_gameObject = base.gameObject;
		InitEvent();
	}

	private void OnDestroy()
	{
		listMallData = null;
		_transform = null;
		_gameObject = null;
	}

	public void OnClose()
	{
		_gameObject.SetActive(value: false);
	}

	private void InitEvent()
	{
		buttons[0].onClick.RemoveAllListeners();
		buttons[0].enabled = true;
		buttons[0].onClick.AddListener(delegate
		{
			buttons[0].enabled = false;
			ShowMall();
			buttons[0].enabled = true;
		});
		buttons[1].onClick.RemoveAllListeners();
		buttons[1].enabled = true;
		buttons[1].onClick.AddListener(delegate
		{
			buttons[1].enabled = false;
			ShowBuyGold();
			buttons[1].enabled = true;
		});
		buttons[2].onClick.RemoveAllListeners();
		buttons[2].enabled = true;
		buttons[2].onClick.AddListener(delegate
		{
			buttons[2].enabled = false;
			if (Singleton<GDataManager>.Instance.playerData.IsMoonthCardValid())
			{
				UIManager.Instance.ShowGetItemAddToList(null, "你的月卡在有效期内，无需再次购买!", 0L);
				buttons[2].enabled = true;
			}
			else
			{
				UITip uITip = UIManager.Instance.ShowUI<UITip>();
				if (uITip != null)
				{
					string content = $"是否花费<color=#FF00FF><b>￥{30}</b></color>购买<color=#FF00FF><b>月卡</b></color>？\n本次购买仅供审核期间测试使用,不会产生真实付费。";
					uITip.ShowTip("提示", content, delegate
					{
						UIManager.Instance.ShowGetItemAddToList(null, "购买成功", 0L);
						Singleton<GDataManager>.Instance.playerData.AddGold(300);
						Singleton<GDataManager>.Instance.playerData.GetMoonthCard();
						ShowGold();
					}, null);
				}
				buttons[2].enabled = true;
			}
		});
		transforms[0].SimplePool(listGold.Count, delegate(Transform trans, int index)
		{
			Button button = trans.GetComponent<Button>();
			button.onClick.RemoveAllListeners();
			button.onClick.AddListener(delegate
			{
				button.enabled = false;
				UITip uITip = UIManager.Instance.ShowUI<UITip>();
				if (uITip != null)
				{
					(int money, int gold, int addGold) item = listGold[index];
					string text = null;
					text = ((item.addGold != 0) ? $"是否花费<color=#FF00FF><b>￥{item.money}</b></color>购买<color=#FF00FF><b>{item.gold}元宝</b></color>(赠送<color=#FF00FF>{item.addGold}元宝</color>)？\n本次购买仅供审核期间测试使用,不会产生真实付费。" : $"是否花费<color=#FF00FF><b>￥{item.money}</b></color>购买<color=#FF00FF><b>{item.gold}元宝</b></color>？\n本次购买仅供审核期间测试使用,不会产生真实付费。");
					uITip.ShowTip("提示", text, delegate
					{
						UIManager.Instance.ShowGetItemAddToList(null, "购买成功", 0L);
						Singleton<GDataManager>.Instance.playerData.AddGold(item.gold + item.addGold);
						ShowGold();
					}, null);
				}
				button.enabled = true;
			});
		});
	}

	private void OnEnable()
	{
		ShowGold();
	}

	public void ShowGold()
	{
		texts[1].text = Singleton<GDataManager>.Instance.playerData.gold.ToString();
	}

	public void ShowMall()
	{
		texts[0].text = "金鲤商会";
		objs[1].SetActive(value: false);
		objs[0].SetActive(value: true);
		if (listMallData != null)
		{
			return;
		}
		listMallData = Singleton<GDataManager>.Instance.listMallData;
		transforms[1].SimplePool(listMallData.Count, delegate(Transform trans, int index)
		{
			MallData mallData = listMallData[index];
			Image image = trans.Find("ImageGoodsIconBase/ImageGoodsIcon").GetComponent<Image>();
			GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(mallData.itemId);
			if (gItemDataById != null)
			{
				Singleton<GDataManager>.Instance.LoadIcon(image, gItemDataById.icon);
			}
			else
			{
				GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(mallData.itemId);
				if (gEquipData != null)
				{
					Singleton<GDataManager>.Instance.LoadIcon(image, gEquipData.icon);
				}
			}
			trans.Find("ImageSpecial").gameObject.SetActive(value: false);
			trans.Find("TextSpecial").GetComponent<Text>().text = string.Empty;
			trans.Find("ImageGoodsNameBase/TextColorGoodsName").GetComponent<Text>().text = mallData.name;
			trans.Find("ImageGoodsText/TextGoods").GetComponent<Text>().text = mallData.text;
			trans.Find("ImagePrice/TextPrice").GetComponent<Text>().text = mallData.price.ToString();
			Button button = trans.GetComponent<Button>();
			button.onClick.RemoveAllListeners();
			button.onClick.AddListener(delegate
			{
				button.enabled = false;
				ShowPanelGoods(mallData, image.sprite);
				button.enabled = true;
			});
		});
	}

	public void ShowBuyGold()
	{
		texts[0].text = "金鲤票号";
		objs[0].SetActive(value: false);
		objs[1].SetActive(value: true);
	}

	public void SetActivePanelGoods(bool active)
	{
		objs[2].SetActive(active);
	}

	public void ShowPanelGoods(MallData mallData, Sprite sprite)
	{
		SetActivePanelGoods(active: true);
		butyNum = 1;
		Transform obj = transforms[2];
		obj.Find("ImageGoodsIconBase/ImageGoodsIcon").GetComponent<Image>().sprite = sprite;
		obj.Find("ImageGoodsNameBase/TextColorGoodsName").GetComponent<Text>().text = mallData.name;
		obj.Find("ImageGoodsText/TextGoods").GetComponent<Text>().text = mallData.text;
		obj.Find("ImagePrice/TextPrice").GetComponent<Text>().text = mallData.price.ToString();
		texts[2].text = butyNum.ToString();
		buttons[3].onClick.RemoveAllListeners();
		buttons[3].enabled = true;
		buttons[3].onClick.AddListener(delegate
		{
			buttons[3].enabled = false;
			if (butyNum > 1)
			{
				butyNum--;
				texts[2].text = butyNum.ToString();
			}
			buttons[3].enabled = true;
		});
		buttons[4].onClick.RemoveAllListeners();
		buttons[4].enabled = true;
		buttons[4].onClick.AddListener(delegate
		{
			buttons[4].enabled = false;
			butyNum++;
			texts[2].text = butyNum.ToString();
			buttons[4].enabled = true;
		});
		buttons[5].onClick.RemoveAllListeners();
		buttons[5].enabled = true;
		buttons[5].onClick.AddListener(delegate
		{
			buttons[5].enabled = false;
			totalPrice = mallData.price * butyNum;
			if (Singleton<GDataManager>.Instance.playerData.gold < totalPrice)
			{
				UIManager.Instance.ShowGetItemAddToList(null, $"元宝不足<color=#yellow>{totalPrice}</color>", 0L);
				buttons[5].enabled = true;
			}
			else
			{
				SetActivePanelGoods(active: false);
				Singleton<GDataManager>.Instance.playerData.AddGold(-totalPrice);
				Singleton<GDataManager>.Instance.playerData.AddItem(mallData.itemId, butyNum);
				ShowGold();
				buttons[5].enabled = true;
			}
		});
	}
}
