using System.Collections;
using System.Collections.Generic;
using Gamepad.GamepadEventSystem;
using GProject;
using UnityEngine;
using UnityEngine.UI;

public class UIBetShop : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("Connect/CloseBtn")]
	private Button m_closeBtn;

	[SerializeField]
	[BindField("Connect/BtnHelper")]
	private Button btn_helpBtn1;

	[SerializeField]
	[BindField("Connect/Btn/1/YaoBtn")]
	private Button btn_yao;

	[SerializeField]
	[BindField("Connect/Btn/2/ChongZhiBtn")]
	private Button btn_chongZhi;

	[SerializeField]
	[BindField("Connect/Btn/2/StartBtn")]
	private Button btn_start;

	[SerializeField]
	[BindField("Connect/Btn/1")]
	private GameObject btn_jieDuan1;

	[SerializeField]
	[BindField("Connect/Btn/2")]
	private GameObject btn_jieDuan2;

	[SerializeField]
	[BindField("Connect/BetShop")]
	private GameObject btn_yaoEffect;

	[SerializeField]
	[BindField("Connect/Btn/2/StartBtn/UICommonBtnEffect")]
	private GameObject btn_kaiEffect;

	[SerializeField]
	[BindField("Connect/show")]
	private Text text_sliveShow;

	public List<UIBetShopItem> allUIBetShopItem;

	private int nowJieDuanNum = 1;

	private long mySlive;

	private BetShopConfigData betShopLipsData;

	public override void HandleEsc()
	{
		if (nowJieDuanNum == 2)
		{
			UIManager.Instance.OpenTwoTipWin(null, Singleton<LanguageManager>.Instance.GetTextByKey("betShopTip10"), delegate
			{
				OnBtnClose();
			}, null);
		}
		else
		{
			OnBtnClose();
		}
	}

	private void Awake()
	{
		mySlive = Singleton<GDataManager>.Instance.playerData.sliver;
	}

	private void Start()
	{
		if (betShopLipsData == null)
		{
			betShopLipsData = GameManager.Instance.betShopConfigData;
		}
		nowJieDuanNum = 1;
		m_closeBtn.onClick.AddListener(OnBtnClose);
		btn_yao.onClick.AddListener(delegate
		{
			btn_jieDuan1.SetActive(value: false);
			btn_yaoEffect.SetActive(value: true);
			GameEventManager.Instance.SetSelectGameObject(allUIBetShopItem[9].gameObject);
			StartCoroutine(YaoSaiLater());
		});
		btn_chongZhi.onClick.AddListener(delegate
		{
			mySlive = Singleton<GDataManager>.Instance.playerData.sliver;
			UpdateSliveData();
			foreach (UIBetShopItem item in allUIBetShopItem)
			{
				item.ChongZhiXiaZhu();
			}
		});
		btn_start.onClick.AddListener(delegate
		{
			int num = Random.Range(1, 7);
			int num2 = Random.Range(1, 7);
			int num3 = Random.Range(1, 7);
			bool flag = false;
			long num4 = 0L;
			long num5 = 0L;
			for (int i = 0; i < allUIBetShopItem.Count; i++)
			{
				num4 = allUIBetShopItem[i].GetNowXiaZhuNum();
				flag = true;
				long yingNum = GetYingNum(i + 1, num, num2, num3, num4, allUIBetShopItem[i].MySelectItemList());
				num5 = ((yingNum != 0L) ? (num5 + yingNum) : (num5 - num4));
			}
			if (!flag && GetAllSelectItemList().Count == 0)
			{
				Singleton<LanguageManager>.Instance.ShowLanguageTips("betShopTip16");
			}
			else
			{
				Singleton<GDataManager>.Instance.playerData.sliver += num5;
				mySlive = Singleton<GDataManager>.Instance.playerData.sliver;
				UpdateSliveData();
				btn_yaoEffect.SetActive(value: false);
				BetShopRewardData myData = new BetShopRewardData
				{
					sai_1 = num,
					sai_2 = num2,
					sai_3 = num3,
					daXiao = (num + num2 + num3 >= 11),
					IsShuYing = (num5 > 0),
					shuYingNum = num5,
					IsOutUI = (Singleton<GDataManager>.Instance.playerData.sliver < betShopLipsData.minNum)
				};
				UIManager.Instance.OpenPopWin(new TipsShowContect
				{
					isShow = true,
					m_pathName = "Prefab/PopWin/",
					m_prefabName = "BetShopRewardPopWin",
					m_myData = myData
				});
			}
		});
		TipsShowContect tipsShowContect = new TipsShowContect();
		tipsShowContect.isYanChiShow = false;
		tipsShowContect.m_content = Singleton<LanguageManager>.Instance.GetTextByKey("betShopTip17");
		btn_helpBtn1.GetComponent<CommonTips>().SetUiData(tipsShowContect);
		InitUIData();
		UpdateJieDuanData();
		UpdateSliveData();
	}

	private void OnDestroy()
	{
	}

	public long GetYingNum(int key, int num1, int num2, int num3, long myNum, List<PaiMaiHang> itemList)
	{
		long num4 = 0L;
		Singleton<GDataManager>.Instance.dicBetShopBetData.TryGetValue(key, out var value);
		bool flag = false;
		if (value != null)
		{
			int item = num1 + num2 + num3;
			if (StringTool.IsNoNullOrEmptyOrZero(value.num))
			{
				if (value.num.ToIntList_2().Contains(item))
				{
					num4 += (int)(value.plNum * (float)myNum);
					flag = true;
				}
			}
			else if (StringTool.IsNoNullOrEmptyOrZero(value.zNum))
			{
				foreach (string item2 in value.zNum.ToStringList_2())
				{
					List<int> list = item2.ToIntList_1();
					if (list.Count >= 3 && num1 == list[0] && num2 == list[1] && num3 == list[2])
					{
						num4 += (int)(value.plNum * (float)myNum);
						flag = true;
						break;
					}
				}
			}
		}
		if (!flag)
		{
			PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
			foreach (PaiMaiHang item3 in itemList)
			{
				if (item3.myEuip != null)
				{
					foreach (MyEuipData listMyEuipDatum in playerData.listMyEuipData)
					{
						if (listMyEuipDatum.guid == item3.myEuip.guid)
						{
							playerData.listMyEuipData.Remove(listMyEuipDatum);
							break;
						}
					}
				}
				if (item3.myItem == null)
				{
					continue;
				}
				foreach (MyItemData listMyItemDatum in playerData.listMyItemData)
				{
					if (listMyItemDatum._guid == item3.myItem._guid)
					{
						playerData.listMyItemData.Remove(listMyItemDatum);
						break;
					}
				}
			}
		}
		return num4;
	}

	public void SetUIData(BetShopConfigData data)
	{
		betShopLipsData = data;
	}

	public long GetMySliver()
	{
		return mySlive;
	}

	public void SetSliver(long num)
	{
		mySlive += num;
		if (mySlive < 0)
		{
			mySlive = 0L;
		}
		if (mySlive > Singleton<GDataManager>.Instance.playerData.sliver)
		{
			mySlive = Singleton<GDataManager>.Instance.playerData.sliver;
		}
		UpdateSliveData();
		btn_kaiEffect.SetActive(mySlive != Singleton<GDataManager>.Instance.playerData.sliver);
	}

	public long GetMaxSliver()
	{
		return betShopLipsData.maxNum;
	}

	private IEnumerator YaoSaiLater()
	{
		yield return new WaitForSeconds(2f);
		nowJieDuanNum = 2;
		UpdateJieDuanData();
	}

	private void InitUIData()
	{
		if (allUIBetShopItem == null)
		{
			return;
		}
		foreach (BetShopBetData value in Singleton<GDataManager>.Instance.dicBetShopBetData.Values)
		{
			if (allUIBetShopItem.Count > value.id - 1)
			{
				allUIBetShopItem[value.id - 1].SetUIData(value, this);
			}
		}
		btn_kaiEffect.SetActive(value: false);
	}

	private void UpdateSliveData()
	{
		text_sliveShow.text = NumTool.GetGoldShow2(mySlive);
	}

	private void UpdateJieDuanData()
	{
		switch (nowJieDuanNum)
		{
		case 1:
			btn_jieDuan1.SetActive(value: true);
			break;
		case 2:
			btn_jieDuan1.SetActive(value: false);
			btn_jieDuan2.SetActive(value: true);
			{
				foreach (UIBetShopItem item in allUIBetShopItem)
				{
					item.CanXiaZhu(can: true);
				}
				break;
			}
		case 3:
			btn_jieDuan1.SetActive(value: false);
			btn_jieDuan2.SetActive(value: false);
			btn_kaiEffect.SetActive(value: false);
			{
				foreach (UIBetShopItem item2 in allUIBetShopItem)
				{
					item2.CanXiaZhu(can: false);
				}
				break;
			}
		}
	}

	private void OnBtnClose()
	{
		UIManager.Instance.CloseUI<UIBetShop>(destroy: true);
	}

	public List<PaiMaiHang> GetAllSelectItemList()
	{
		List<PaiMaiHang> list = new List<PaiMaiHang>();
		foreach (UIBetShopItem item in allUIBetShopItem)
		{
			list.AddRange(item.MySelectItemList());
		}
		return list;
	}
}
