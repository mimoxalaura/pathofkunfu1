using System;
using System.Collections.Generic;
using GProject;
using GProject.Data;
using IEvent;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

public class UICook : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("BgImage/TopRight/btn_Close")]
	private Button btn_Close;

	[SerializeField]
	[BindField("BgImage/MiddleCenter/panel_Anim/tg_Type")]
	private ToggleGroup tg_type;

	[SerializeField]
	[BindField("BgImage/MiddleCenter/panel_Anim/btn_Make")]
	private Button btn_Make;

	[SerializeField]
	[BindField("BgImage/MiddleCenter/panel_Anim/go_Anim")]
	private SkeletonGraphic skAnim;

	[SerializeField]
	[BindField("BgImage/MiddleCenter/panel_Mat/Image/img_Produce")]
	private Image img_Produce;

	[SerializeField]
	[BindField("BgImage/MiddleCenter/panel_Mat/trans_Mat")]
	private Transform trans_Mat;

	[SerializeField]
	[BindField("BgImage/MiddleCenter/panel_Cost/Image/text_Des")]
	private Text text_Des;

	[SerializeField]
	[BindField("BgImage/MiddleCenter/panel_Cost/trans_Cost")]
	private Transform trans_Cost;

	[SerializeField]
	[BindField("BgImage/MiddleCenter/panel_Cost/text_selfTips")]
	private Text text_selfTips;

	[SerializeField]
	[BindField("BgImage/MiddleCenter/panel_Cost/trans_SelfItem")]
	private Transform trans_SelfItem;

	[SerializeField]
	[BindField("BgImage/MiddleCenter/panel_BookList/Scroll View/Viewport/trans_BookList")]
	private Transform trans_BookList;

	[SerializeField]
	[BindField("BgImage/MiddleCenter/panel_Anim/img_chaocai")]
	private Image img_chaocai;

	[SerializeField]
	[BindField("BgImage/MiddleCenter/panel_Anim/img_datie")]
	private Image img_datie;

	[SerializeField]
	[BindField("BgImage/MiddleCenter/panel_Anim/img_liandan")]
	private Image img_liandan;

	[SerializeField]
	[BindField("BgImage/MiddleCenter/panel_Anim/LvTips")]
	private GameObject lvTips;

	[SerializeField]
	[BindField("BgImage/MiddleCenter/panel_Anim/LvTips/Text")]
	private Text lvTipsText;

	[SerializeField]
	[BindField("DownPr/Tip1")]
	private Text DownPrTip1;

	[SerializeField]
	[BindField("DownPr/Tip2")]
	private Text DownPrTip2;

	[SerializeField]
	[BindField("DownPr/UIProgressBar")]
	private UIProgressBar DownUIProgressBar;

	[SerializeField]
	[BindField("DownPr/BtnHelper")]
	private CommonTips commonTips;

	private bool b_isOnCook;

	private ECookType curCookType;

	private List<Transform> listBookObjs = new List<Transform>();

	private int curSelectBookIdx = -1;

	private CookBookData curCookData;

	private List<(int, int)> listCost = new List<(int, int)>();

	public override void HandleEsc()
	{
		if (b_isOnCook)
		{
			Singleton<LanguageManager>.Instance.ShowLanguageTips("CookTip_1");
		}
		else
		{
			UIManager.Instance.CloseUI<UICook>(destroy: true);
		}
	}

	private void Awake()
	{
		b_isOnCook = false;
		trans_Mat.GetChild(0).gameObject.SetActive(value: false);
		trans_Cost.GetChild(0).gameObject.SetActive(value: false);
		trans_BookList.GetChild(0).gameObject.SetActive(value: false);
		text_selfTips.text = "";
		trans_SelfItem.GetChild(0).gameObject.SetActive(value: false);
	}

	private void Start()
	{
		switch (curCookType)
		{
		case ECookType.Cook:
			DownPrTip1.text = "烹饪等级：";
			break;
		case ECookType.Forge:
		{
			DownPrTip1.text = "锻造等级：";
			commonTips.gameObject.SetActive(value: true);
			TipsShowContect tipsShowContect = new TipsShowContect();
			tipsShowContect.isYanChiShow = false;
			tipsShowContect.m_content = Singleton<LanguageManager>.Instance.GetTextByKey("CookTip_2");
			commonTips.SetUiData(tipsShowContect);
			break;
		}
		case ECookType.LianDan:
			DownPrTip1.text = "炼丹等级：";
			break;
		}
		btn_Close.onClick.AddListener(delegate
		{
			if (b_isOnCook)
			{
				Singleton<LanguageManager>.Instance.ShowLanguageTips("CookTip_1");
			}
			else
			{
				UIManager.Instance.CloseUI<UICook>(destroy: true);
			}
		});
		btn_Make.onClick.AddListener(delegate
		{
			if (!b_isOnCook)
			{
				b_isOnCook = true;
				img_chaocai.enabled = false;
				img_datie.enabled = false;
				trans_BookList.gameObject.SetActive(value: false);
				switch (curCookType)
				{
				case ECookType.Cook:
					skAnim.transform.localPosition = new Vector3(180f, -335f, 0f);
					skAnim.enabled = true;
					skAnim.AnimationState.SetAnimation(0, "chaocai", loop: false);
					EventSystem.Fire(EventName.PlaySound, "12061");
					break;
				case ECookType.Forge:
					skAnim.transform.localPosition = new Vector3(180f, -335f, 0f);
					skAnim.enabled = true;
					skAnim.AnimationState.SetAnimation(0, "datie", loop: false);
					EventSystem.Fire(EventName.PlaySound, "12060");
					break;
				case ECookType.LianDan:
					skAnim.transform.localPosition = new Vector3(183f, -233f, 0f);
					skAnim.enabled = true;
					skAnim.AnimationState.SetAnimation(0, "liandanlu", loop: false);
					EventSystem.Fire(EventName.PlaySound, "12063");
					break;
				}
			}
		});
		SetCookLvData();
		skAnim.AnimationState.Complete += delegate
		{
			Dictionary<int, CookLvData> dicCookLvDataAll = Singleton<GDataManager>.Instance.dicCookLvDataAll;
			PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
			CookLvData cookLvData = null;
			foreach (CookLvData value in dicCookLvDataAll.Values)
			{
				if (value.type == (int)curCookType && value.nowLv == playerData.cookLv[(int)curCookType])
				{
					cookLvData = value;
					break;
				}
			}
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			bool flag = false;
			int num4 = 0;
			if (cookLvData != null)
			{
				num4 += cookLvData.addExp;
				num4 += cookLvData.otherExp;
				bool flag2 = playerData.cookLv[(int)curCookType] >= cookLvData.maxLv;
				if (curCookType == ECookType.Forge)
				{
					GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(curCookData.produceId);
					if (gEquipData != null)
					{
						num = Mathf.Max(1, gEquipData.quality);
					}
					if (cookLvData.pzNumGl != 0 && UnityEngine.Random.Range(1, 101) <= cookLvData.pzNumGl)
					{
						List<int> list = cookLvData.pzNumFw.ToIntList_2();
						if (list.Count >= 2)
						{
							num2 = UnityEngine.Random.Range(list[0], list[1] + 1);
							flag = true;
						}
						else
						{
							DeBugHelper.LogError($"这里的品质范围配置有错误==={cookLvData.id}");
						}
					}
					num3 = num + num2;
					num3 = Mathf.Min(num3, 7);
					if (num3 >= cookLvData.pzFwei)
					{
						num4 += cookLvData.pzExp;
					}
					if (!flag2)
					{
						string itemName = string.Format(cookLvData.tip2, num4);
						UIManager.Instance.ShowGetItemAddToList(null, itemName, 0L);
					}
					Singleton<GDataManager>.Instance.playerData.AddItem(curCookData.produceId, 1L, 0, showTip: true, null, null, num3);
					if (flag)
					{
						string itemName2 = string.Format(cookLvData.tip3, num2);
						UIManager.Instance.ShowGetItemAddToList(null, itemName2, 0L);
					}
				}
				else
				{
					if (!flag2)
					{
						string itemName3 = string.Format(cookLvData.tip2, num4);
						UIManager.Instance.ShowGetItemAddToList(null, itemName3, 0L);
					}
					int num5 = 0;
					bool flag3 = false;
					if (cookLvData.otherNumGl != 0 && UnityEngine.Random.Range(1, 101) <= cookLvData.otherNumGl)
					{
						List<int> list2 = cookLvData.otherNumFw.ToIntList_2();
						if (list2.Count >= 2)
						{
							num5 = UnityEngine.Random.Range(list2[0], list2[1] + 1);
							flag3 = true;
						}
						else
						{
							DeBugHelper.LogError($"这里的品质范围配置有错误==={cookLvData.id}");
						}
					}
					Singleton<GDataManager>.Instance.playerData.AddItem(curCookData.produceId, num5 + 1);
					if (flag3)
					{
						string itemName4 = string.Format(cookLvData.tip3, num5);
						UIManager.Instance.ShowGetItemAddToList(null, itemName4, 0L);
					}
				}
				playerData.cookExp[(int)curCookType] += num4;
				if (!flag2 && playerData.cookExp[(int)curCookType] >= cookLvData.nowExp)
				{
					int num6 = playerData.cookLv[(int)curCookType];
					LiftSkillLvData myData = new LiftSkillLvData
					{
						type = curCookType,
						nowLv = num6,
						next = num6 + 1
					};
					playerData.cookLv[(int)curCookType]++;
					playerData.cookExp[(int)curCookType] -= cookLvData.nowExp;
					UIManager.Instance.OpenPopWin(new TipsShowContect
					{
						isShow = true,
						m_pathName = "Prefab/PopWin/",
						m_prefabName = "UILiftSkillLv",
						m_myData = myData
					});
				}
				SetCookLvData();
			}
			if (curCookData != null)
			{
				foreach (var item in listCost)
				{
					Singleton<GDataManager>.Instance.playerData.AddItem(item.Item1, -1 * item.Item2);
				}
			}
			UpdateProduce();
			trans_BookList.gameObject.SetActive(value: true);
			b_isOnCook = false;
			img_chaocai.enabled = curCookType == ECookType.Cook;
			img_datie.enabled = curCookType == ECookType.Forge;
			skAnim.enabled = false;
		};
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
		listBookObjs.Clear();
		curSelectBookIdx = -1;
		curCookData = null;
		listCost.Clear();
	}

	public void ShowCookPanel(ECookType cType)
	{
		curCookType = cType;
		tg_type.SetAllTogglesOff();
		tg_type.transform.GetChild((int)(curCookType - 1)).GetComponent<Toggle>().isOn = true;
		img_chaocai.enabled = curCookType == ECookType.Cook;
		img_datie.enabled = curCookType == ECookType.Forge;
		img_liandan.enabled = curCookType == ECookType.LianDan;
		skAnim.enabled = false;
		UpdateBookList();
	}

	private void UpdateBookList()
	{
		Dictionary<ECookType, List<int>> dicCookBook = Singleton<GDataManager>.Instance.playerData.dicCookBook;
		Dictionary<int, CookBookData> dicCookBookData = Singleton<GDataManager>.Instance.dicCookBookData;
		if (dicCookBook != null && dicCookBook.ContainsKey(curCookType))
		{
			List<int> list = dicCookBook[curCookType];
			listBookObjs.Clear();
			trans_BookList.SimplePool(list.Count, delegate(Transform item, int idx)
			{
				listBookObjs.Add(item);
				int index = idx;
				if (dicCookBookData.ContainsKey(list[index]))
				{
					CookBookData data = dicCookBookData[list[index]];
					item.FindChildByName("txt_Name").GetComponent<Text>().text = data.name;
					item.FindChildByName("go_Select/txt_Name").GetComponent<Text>().text = data.name;
					item.FindChildByName("go_Select").gameObject.SetActive(value: false);
					if (index == 0)
					{
						SelectCookBook(0, data);
					}
					Button component = item.GetComponent<Button>();
					component.onClick.RemoveAllListeners();
					component.onClick.AddListener(delegate
					{
						SelectCookBook(index, data);
					});
				}
			});
		}
		else
		{
			SelectCookBook(0, null);
			trans_BookList.SimplePool(0, null);
		}
	}

	private void SelectCookBook(int bookIdx, CookBookData data)
	{
		if (!b_isOnCook && bookIdx != curSelectBookIdx)
		{
			if (curSelectBookIdx != -1)
			{
				listBookObjs[curSelectBookIdx].FindChildByName("go_Select").gameObject.SetActive(value: false);
			}
			curSelectBookIdx = bookIdx;
			if (listBookObjs != null && listBookObjs.Count > curSelectBookIdx)
			{
				listBookObjs[curSelectBookIdx].FindChildByName("go_Select").gameObject.SetActive(value: true);
			}
			curCookData = data;
			UpdateProduce();
			text_Des.text = ((curCookData != null) ? curCookData.des : "");
		}
	}

	private void UpdateProduce()
	{
		if (curCookData == null)
		{
			img_Produce.gameObject.SetActive(value: false);
			img_Produce.GetComponent<CommonTips>().ClearUiData();
		}
		else
		{
			img_Produce.gameObject.SetActive(value: true);
			GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(curCookData.produceId);
			if (gEquipData != null)
			{
				Singleton<GDataManager>.Instance.LoadIcon(img_Produce, gEquipData.icon);
				TipsShowContect tipsShowContect = new TipsShowContect();
				tipsShowContect.m_itemStyle = 1;
				tipsShowContect.m_itemId = gEquipData.id;
				tipsShowContect.m_triger = img_Produce.transform;
				img_Produce.GetComponent<CommonTips>().SetUiData(tipsShowContect);
			}
			else
			{
				GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(curCookData.produceId);
				if (gItemDataById != null)
				{
					Singleton<GDataManager>.Instance.LoadIcon(img_Produce, gItemDataById.icon);
					TipsShowContect tipsShowContect2 = new TipsShowContect();
					tipsShowContect2.m_itemStyle = 8;
					tipsShowContect2.m_itemId = gItemDataById.id;
					tipsShowContect2.m_triger = img_Produce.transform;
					img_Produce.GetComponent<CommonTips>().SetUiData(tipsShowContect2);
				}
			}
		}
		bool flag = UpdateMats();
		bool flag2 = UpdateCost();
		bool flag3 = false;
		if (curCookData != null)
		{
			flag3 = Singleton<GDataManager>.Instance.playerData.cookLv[(int)curCookType] >= curCookData.lvLimit;
			if (!flag3)
			{
				Dictionary<int, CookLvData> dicCookLvDataAll = Singleton<GDataManager>.Instance.dicCookLvDataAll;
				lvTips.SetActive(value: true);
				lvTipsText.text = string.Empty;
				foreach (CookLvData value in dicCookLvDataAll.Values)
				{
					if (value.type == (int)curCookType && value.nowLv == curCookData.lvLimit)
					{
						lvTipsText.text = "制作该物品需境界达到“" + value.name + "”";
					}
				}
			}
			else
			{
				lvTips.SetActive(value: false);
			}
		}
		if (flag && flag2 && flag3 && curCookData != null)
		{
			btn_Make.interactable = true;
			Singleton<NpcManager>.Instance.AllImageNoHui(btn_Make.transform);
			btn_Make.transform.GetChild(0).GetComponent<Text>().color = new Color(84f / 85f, 0.95686275f, 0.7647059f, 1f);
		}
		else
		{
			btn_Make.interactable = false;
			Singleton<NpcManager>.Instance.AllImageHui(btn_Make.transform);
			btn_Make.transform.GetChild(0).GetComponent<Text>().color = Color.gray;
		}
	}

	private bool UpdateMats()
	{
		List<(int, int)> mats = new List<(int, int)>();
		bool enoughMat = false;
		if (curCookData != null)
		{
			mats = curCookData.GetMaterials();
			enoughMat = true;
		}
		listCost.Clear();
		trans_Mat.SimplePool(5, delegate(Transform item, int idx)
		{
			Image component = item.FindChildByName("img_Icon").GetComponent<Image>();
			Text component2 = item.FindChildByName("txt_Num").GetComponent<Text>();
			Text component3 = item.FindChildByName("txt_Name").GetComponent<Text>();
			component3.text = "";
			component2.color = Color.red;
			component2.text = "";
			component.gameObject.SetActive(value: false);
			CommonTips component4 = item.GetComponent<CommonTips>();
			component4.ClearUiData();
			if (idx < mats.Count)
			{
				GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(mats[idx].Item1);
				if (gItemDataById != null)
				{
					component3.text = gItemDataById.道具名;
					component.gameObject.SetActive(value: true);
					Singleton<GDataManager>.Instance.LoadIcon(component, gItemDataById.icon);
					int item2 = mats[idx].Item2;
					MyItemData myItemData = Singleton<GDataManager>.Instance.playerData.GetMyItemData(gItemDataById.id);
					int num = 0;
					if (myItemData != null)
					{
						num = Singleton<GDataManager>.Instance.playerData.GetCountMyItemData(gItemDataById.id);
					}
					component2.color = ((num >= item2) ? Color.green : Color.red);
					component2.text = $"{num}/{item2}";
					if (num >= item2)
					{
						Singleton<NpcManager>.Instance.AllImageNoHui(component.transform);
					}
					else
					{
						enoughMat = false;
						Singleton<NpcManager>.Instance.AllImageHui(component.transform);
					}
					listCost.Add((gItemDataById.id, item2));
					component4.SetUiData(new TipsShowContect
					{
						m_itemStyle = (int)gItemDataById.GetItemStyle(),
						m_itemId = gItemDataById.id,
						m_myItemData = myItemData,
						m_triger = item.transform
					});
				}
			}
		});
		return enoughMat;
	}

	private bool UpdateCost()
	{
		List<(int, int)> cost = new List<(int, int)>();
		bool enoughCost = false;
		if (curCookData != null)
		{
			cost = curCookData.GetCost();
			enoughCost = true;
		}
		trans_Cost.SimplePool(cost.Count, delegate(Transform item, int idx)
		{
			int item2 = cost[idx].Item1;
			int item3 = cost[idx].Item2;
			Image component = item.FindChildByName("img_Icon").GetComponent<Image>();
			Text component2 = item.FindChildByName("txt_Num").GetComponent<Text>();
			CommonTips component3 = item.GetComponent<CommonTips>();
			component3.ClearUiData();
			TipsShowContect tipsShowContect = new TipsShowContect();
			CurrencyData currencyById = Singleton<GDataManager>.Instance.GetCurrencyById(item2);
			if (currencyById != null)
			{
				Singleton<GDataManager>.Instance.LoadIcon(component, currencyById.icon);
				long playerCurrency = Singleton<PlayerDataManager>.Instance.GetPlayerCurrency((CurrencyStyle)currencyById.货币类型);
				if (playerCurrency < item3)
				{
					enoughCost = false;
					component2.text = $"<color=red>{playerCurrency}</color>/{item3}";
				}
				else
				{
					component2.text = $"<color=green>{playerCurrency}</color>/{item3}";
				}
				listCost.Add((item2, item3));
				tipsShowContect.m_itemStyle = 0;
				tipsShowContect.m_title = currencyById.货币名;
				tipsShowContect.m_content = currencyById.货币名;
				component3.SetUiData(tipsShowContect);
			}
			else
			{
				GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(item2);
				if (gItemDataById != null)
				{
					Singleton<GDataManager>.Instance.LoadIcon(component, gItemDataById.icon);
					component2.text = item3.ToString();
					MyItemData myItemData = Singleton<GDataManager>.Instance.playerData.GetMyItemData(item2);
					if (myItemData == null)
					{
						enoughCost = false;
						component2.text = $"<color=red>0</color>/{item3}";
					}
					else if (myItemData != null && Singleton<GDataManager>.Instance.playerData.GetCountMyItemData(myItemData.itemId) < item3)
					{
						enoughCost = false;
						component2.text = $"<color=red>{Singleton<GDataManager>.Instance.playerData.GetCountMyItemData(myItemData.itemId)}</color>/{item3}";
					}
					else
					{
						component2.text = $"<color=green>{Singleton<GDataManager>.Instance.playerData.GetCountMyItemData(myItemData.itemId)}</color>/{item3}";
					}
					listCost.Add((item2, item3));
					tipsShowContect.m_itemId = gItemDataById.id;
					tipsShowContect.m_myItemData = myItemData;
					tipsShowContect.m_triger = item;
					tipsShowContect.m_itemStyle = (int)gItemDataById.GetItemStyle();
					component3.SetUiData(tipsShowContect);
				}
			}
		});
		if (cost.Count > 0)
		{
			text_selfTips.text = "当前拥有";
		}
		else
		{
			text_selfTips.text = "";
		}
		trans_SelfItem.SimplePool(cost.Count, delegate(Transform item, int idx)
		{
			int item2 = cost[idx].Item1;
			_ = cost[idx];
			Image component = item.FindChildByName("img_Icon").GetComponent<Image>();
			Text component2 = item.FindChildByName("txt_Num").GetComponent<Text>();
			CommonTips component3 = item.GetComponent<CommonTips>();
			component3.ClearUiData();
			TipsShowContect tipsShowContect = new TipsShowContect();
			CurrencyData currencyById = Singleton<GDataManager>.Instance.GetCurrencyById(item2);
			if (currencyById != null)
			{
				Singleton<GDataManager>.Instance.LoadIcon(component, currencyById.icon);
				component2.text = Singleton<PlayerDataManager>.Instance.GetPlayerCurrency((CurrencyStyle)currencyById.货币类型).ToString();
				if (currencyById.货币类型 == 2)
				{
					component2.text += "文";
				}
				tipsShowContect.m_itemStyle = 0;
				tipsShowContect.m_title = currencyById.货币名;
				tipsShowContect.m_content = currencyById.货币名;
				component3.SetUiData(tipsShowContect);
			}
			else
			{
				GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(item2);
				if (gItemDataById != null)
				{
					Singleton<GDataManager>.Instance.LoadIcon(component, gItemDataById.icon);
					MyItemData myItemData = Singleton<GDataManager>.Instance.playerData.GetMyItemData(item2);
					component2.text = Singleton<GDataManager>.Instance.playerData.GetCountMyItemData(myItemData.itemId).ToString();
					tipsShowContect.m_itemId = gItemDataById.id;
					tipsShowContect.m_myItemData = myItemData;
					tipsShowContect.m_triger = item;
					tipsShowContect.m_itemStyle = (int)gItemDataById.GetItemStyle();
					component3.SetUiData(tipsShowContect);
				}
			}
		});
		return enoughCost;
	}

	private void SetCookLvData()
	{
		Dictionary<int, CookLvData> dicCookLvDataAll = Singleton<GDataManager>.Instance.dicCookLvDataAll;
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		int num = (int)curCookType;
		foreach (CookLvData value in dicCookLvDataAll.Values)
		{
			if (value.type == num && value.nowLv == playerData.cookLv[num])
			{
				DownPrTip2.text = value.name;
				if (playerData.cookLv[num] == value.maxLv)
				{
					DownUIProgressBar.Value = 1f;
					DownUIProgressBar.Percent.GetComponent<Text>().text = "已达最大等级";
					break;
				}
				int num2 = playerData.cookExp[num];
				float val = (float)num2 * 1f / (float)value.nowExp;
				DownUIProgressBar.Value = Math.Min(val, 1f);
				DownUIProgressBar.Percent.GetComponent<Text>().text = $"{num2}/{value.nowExp}";
				break;
			}
		}
	}
}
