using System;
using System.Collections.Generic;
using GProject;
using UnityEngine;
using UnityEngine.UI;

public class UIBetShopItem : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("tip01")]
	private Text text_tip01;

	[SerializeField]
	[BindField("tip02")]
	private Text text_tip02;

	[SerializeField]
	[BindField("touZhu")]
	private GameObject tran_touZhu;

	[SerializeField]
	[BindField("touZhu1")]
	private GameObject tran_touZhu1;

	[SerializeField]
	[BindField("touZhu/tip03")]
	private Text text_tip03;

	[SerializeField]
	[BindField("touZhu1/tip03")]
	private Text text_tip03Wu;

	[SerializeField]
	[BindField("btnWu/text")]
	private Text text_tip;

	[SerializeField]
	[BindField("btnWu/bg")]
	private Image image_bg;

	[SerializeField]
	[BindField("btn")]
	private Button btn_xiaZhu;

	[SerializeField]
	[BindField("btnWu")]
	private Button btn_yaWu;

	private BetShopBetData myBetShopBetData;

	private bool startXiaZhu;

	private UIBetShop myBetShop;

	private long nowXiaZhu;

	private BetShopItemListData betShopItemListData = new BetShopItemListData();

	private string tips1 = string.Empty;

	private string tips2 = string.Empty;

	private long[] maDaiJiaGeNum = new long[10] { 100L, 300L, 500L, 700L, 1000L, 2000L, 3000L, 5000L, 10000L, 20000L };

	private void Start()
	{
		tips1 = Singleton<LanguageManager>.Instance.GetTextByKey("betShopTip19");
		tips2 = Singleton<LanguageManager>.Instance.GetTextByKey("betShopTip20");
		betShopItemListData.selectItem = new List<PaiMaiHang>();
		betShopItemListData.uiBetShopItem = this;
		if (btn_xiaZhu == null)
		{
			LogTool.lsm_log((object)("为空的obj名称==" + base.gameObject.transform.parent.name));
			return;
		}
		btn_xiaZhu.onClick.AddListener(delegate
		{
			if (!startXiaZhu)
			{
				Singleton<LanguageManager>.Instance.ShowLanguageTips("betShopTip8");
			}
			else if (myBetShop.GetMySliver() == 0L && nowXiaZhu == 0L)
			{
				Singleton<LanguageManager>.Instance.ShowLanguageTips("betShopTip9");
			}
			else
			{
				UISelectNum.OpenView(new UISelectNum.SelectNumInfo
				{
					action_callback = delegate(int num)
					{
						myBetShop.SetSliver(Math.Abs(nowXiaZhu));
						tran_touZhu.SetActive(value: false);
						if (num == 0)
						{
							nowXiaZhu = 0L;
						}
						else if (num >= myBetShop.GetMySliver() && num <= myBetShop.GetMaxSliver())
						{
							nowXiaZhu = myBetShop.GetMySliver();
							myBetShop.SetSliver(-nowXiaZhu);
							tran_touZhu.SetActive(value: true);
							text_tip03.text = Singleton<LanguageManager>.Instance.GetTextByKey("betShopTip5", NumTool.GetGoldShow2(Math.Abs(nowXiaZhu)));
							Singleton<LanguageManager>.Instance.ShowLanguageTips("betShopTip6");
						}
						else if (num >= myBetShop.GetMaxSliver() && num <= myBetShop.GetMySliver())
						{
							nowXiaZhu = myBetShop.GetMaxSliver();
							myBetShop.SetSliver(-nowXiaZhu);
							tran_touZhu.SetActive(value: true);
							text_tip03.text = Singleton<LanguageManager>.Instance.GetTextByKey("betShopTip5", NumTool.GetGoldShow2(nowXiaZhu));
							Singleton<LanguageManager>.Instance.ShowLanguageTips("betShopTip7");
						}
						else if (myBetShop.GetMySliver() < myBetShop.GetMaxSliver() && num >= myBetShop.GetMaxSliver())
						{
							nowXiaZhu = myBetShop.GetMySliver();
							myBetShop.SetSliver(-nowXiaZhu);
							tran_touZhu.SetActive(value: true);
							text_tip03.text = Singleton<LanguageManager>.Instance.GetTextByKey("betShopTip5", NumTool.GetGoldShow2(nowXiaZhu));
							Singleton<LanguageManager>.Instance.ShowLanguageTips("betShopTip6");
						}
						else if (myBetShop.GetMaxSliver() < myBetShop.GetMySliver() && num >= myBetShop.GetMySliver())
						{
							nowXiaZhu = myBetShop.GetMaxSliver();
							myBetShop.SetSliver(-nowXiaZhu);
							tran_touZhu.SetActive(value: true);
							text_tip03.text = Singleton<LanguageManager>.Instance.GetTextByKey("betShopTip5", NumTool.GetGoldShow2(nowXiaZhu));
							Singleton<LanguageManager>.Instance.ShowLanguageTips("betShopTip7");
						}
						else if (num <= myBetShop.GetMaxSliver() && num <= myBetShop.GetMySliver())
						{
							nowXiaZhu = num;
							myBetShop.SetSliver(-nowXiaZhu);
							tran_touZhu.SetActive(value: true);
							text_tip03.text = Singleton<LanguageManager>.Instance.GetTextByKey("betShopTip5", NumTool.GetGoldShow2(nowXiaZhu));
						}
						else
						{
							LogTool.lsm_log((object)"下注的金额==", (object)num);
						}
					},
					pressStepNum = 10,
					titleStr = Singleton<LanguageManager>.Instance.GetTextByKey("betShopTip2"),
					nameStr = Singleton<LanguageManager>.Instance.GetTextByKey("betShopTip3"),
					comfirmStr = Singleton<LanguageManager>.Instance.GetTextByKey("betShopTip4"),
					defaultNum = (int)nowXiaZhu,
					go = base.gameObject
				}, 20010);
			}
		});
		btn_yaWu.onClick.AddListener(delegate
		{
			if (!startXiaZhu)
			{
				Singleton<LanguageManager>.Instance.ShowLanguageTips("betShopTip8");
			}
			else
			{
				UIManager.Instance.OpenPopWin(new TipsShowContect
				{
					isShow = true,
					m_pathName = "Prefab/PopWin/",
					m_prefabName = "UIBetShopItemList",
					m_myData = betShopItemListData
				});
			}
		});
	}

	public void SetUIData(BetShopBetData data, UIBetShop uIBetShop)
	{
		myBetShop = uIBetShop;
		myBetShopBetData = data;
		if (myBetShopBetData != null)
		{
			text_tip01.text = data.tips1;
			text_tip02.text = data.tips2;
		}
	}

	public void CanXiaZhu(bool can)
	{
		startXiaZhu = can;
	}

	public void ChongZhiXiaZhu()
	{
		nowXiaZhu = 0L;
		betShopItemListData.selectItem = new List<PaiMaiHang>();
		text_tip.text = tips1;
		tran_touZhu.SetActive(value: false);
		image_bg.gameObject.SetActive(value: false);
		tran_touZhu1.SetActive(value: false);
	}

	public long GetNowXiaZhuNum()
	{
		return nowXiaZhu + MySelectItemListPize();
	}

	public void SetSelectItem(List<PaiMaiHang> ItemList)
	{
		betShopItemListData.selectItem = ItemList;
		text_tip.text = ((ItemList.Count > 0) ? tips2 : tips1);
		image_bg.gameObject.SetActive(ItemList.Count > 0);
		tran_touZhu1.SetActive(ItemList.Count > 0);
		if (ItemList.Count > 0)
		{
			text_tip03Wu.text = Singleton<LanguageManager>.Instance.GetTextByKey("betShopTip501", NumTool.GetGoldShow2(MySelectItemListPize()));
		}
	}

	public List<PaiMaiHang> MySelectItemList()
	{
		return betShopItemListData.selectItem;
	}

	public long MySelectItemListPize()
	{
		long num = 0L;
		foreach (PaiMaiHang item in betShopItemListData.selectItem)
		{
			if (item.myEuip != null)
			{
				num += item.myEuip.GetSellPrice();
			}
			else
			{
				if (item.myItem == null)
				{
					continue;
				}
				MyKidnapInfo kidnapInfo = item.myItem.GetKidnapInfo();
				if (kidnapInfo != null)
				{
					NPCData npcData = FunTool.GetNpcData(kidnapInfo.npcId);
					if (npcData != null)
					{
						num += maDaiJiaGeNum[npcData.attribute - 1];
					}
				}
				else
				{
					num += item.myItem.GetSellPrice();
				}
			}
		}
		return num;
	}

	public List<PaiMaiHang> GetAllSelectItemList()
	{
		return myBetShop.GetAllSelectItemList();
	}
}
