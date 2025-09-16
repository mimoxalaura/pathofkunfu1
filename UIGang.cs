using System;
using System.Collections.Generic;
using IEvent;
using UnityEngine;
using UnityEngine.UI;

public class UIGang : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("Btn_Bg")]
	private Button Btn_Bg;

	[SerializeField]
	[BindField("Bg/right/tags")]
	private Transform tran_viewTags;

	[SerializeField]
	[BindField("Bg/right/contentRoot/memberView")]
	private GameObject go_memberView;

	[SerializeField]
	[BindField("Bg/right/contentRoot/propertyView")]
	private GameObject go_propertyView;

	[SerializeField]
	[BindField("Bg/right/contentRoot/relationView")]
	private GameObject go_relationView;

	[SerializeField]
	[BindField("Bg/right/contentRoot/memberView/Trans_RankParent")]
	private Transform trans_RankParent;

	[SerializeField]
	[BindField("Bg/right/contentRoot/memberView/totalSalary/num")]
	private Text txt_totalSalary;

	[SerializeField]
	[BindField("Bg/right/contentRoot/memberView/Btn_Recruit")]
	private Button btn_recruit;

	[SerializeField]
	[BindField("Bg/right/contentRoot/propertyView/propertyRoot/ScrollView/Viewport/content")]
	private Transform tran_PropertyRoot;

	[SerializeField]
	[BindField("Bg/right/contentRoot/propertyView/empty")]
	private GameObject go_PropertyEmpty;

	[SerializeField]
	[BindField("Bg/right/contentRoot/relationView/propertyRoot/ScrollView/Viewport/content")]
	private Transform tran_RelationRoot;

	[SerializeField]
	[BindField("Bg/detail/GangName/Txt_GangName")]
	private Text txt_GangName;

	[SerializeField]
	[BindField("Bg/detail/info/GangLv/Txt_GangLv")]
	private Text txt_GangLv;

	[SerializeField]
	[BindField("Bg/detail/info/GangLv/Btn_LvUp")]
	private Button Btn_LvUp;

	[SerializeField]
	[BindField("Bg/detail/info/GangLv/Btn_LvUp/canLvUp")]
	private GameObject go_canLvUp;

	[SerializeField]
	[BindField("Bg/detail/info/GangMoney/Txt_GangMoney")]
	private Text txt_GangMoney;

	[SerializeField]
	[BindField("Bg/detail/info/GangRevenue/Txt_GangRevenue")]
	private Text txt_GangIncome;

	[SerializeField]
	[BindField("Bg/detail/info/GangRevenue/Btn_ShowDetail")]
	private Transform tran_showIncomeDetail;

	[SerializeField]
	[BindField("Bg/detail/info/GangRevenue/Btn_ShowDetail/DetailWin")]
	private Transform tran_incomeDetailWin;

	[SerializeField]
	[BindField("Bg/detail/MyRank/CurGangRank/Txt_CurGangRank")]
	private Text txt_CurGangRank;

	[SerializeField]
	[BindField("Bg/detail/MyRank/TotalGangCoin/Txt_TotalGangCoin")]
	private Text Txt_TotalGangCoin;

	[SerializeField]
	[BindField("Bg/detail/Btn_GetSalary")]
	private Button btn_GetSalary;

	[SerializeField]
	[BindField("Bg/detail/MyRank/Btn_Enroll")]
	private Button btn_Enroll;

	[SerializeField]
	[BindField("Bg/detail/Btn_LookFifthRank")]
	private Button btn_LookFifthRank;

	[SerializeField]
	[BindField("Bg/Btn_Exit")]
	private Button btn_Exit;

	[SerializeField]
	[BindField("Bg/detail/group/main")]
	private GameObject go_groupInfo_main;

	[SerializeField]
	[BindField("Bg/detail/group/main/desc")]
	private Text txt_mainGangName;

	[SerializeField]
	[BindField("Bg/detail/group/sub")]
	private GameObject go_groupInfo_sub;

	[SerializeField]
	[BindField("Bg/detail/group/sub/desc")]
	private Text txt_subGang;

	[SerializeField]
	[BindField("Bg/detail/group/suzer/desc")]
	private Text txt_suzerGangName;

	[SerializeField]
	[BindField("Bg/detail/group/depend/desc")]
	private Text txt_dependGang;

	[SerializeField]
	private UIFifthRank uiFifthRank;

	private RuntimeGangData runtimeGangData;

	private static UIGang Instance;

	private Dictionary<int, GangRankItem> allGangRankItems = new Dictionary<int, GangRankItem>();

	private bool canEntoll;

	private UIGangViewTag currViewTag = UIGangViewTag.None;

	public static void OpenView(int gangId)
	{
		UIManager.Instance.OpenUI("UIGang").GetComponent<UIGang>().RefreshView(gangId);
	}

	public static void CloseView()
	{
		UIManager.Instance.CloseUI("UIGang");
	}

	public static void OnGangLvUp(int gangId)
	{
		if (!(Instance == null) && Instance.isVisible && Instance.runtimeGangData != null && GangGroup.IsSameGangGroup(Instance.runtimeGangData.gangDataId, gangId))
		{
			Instance.RefreshGangInfo();
			Instance.RefreshGangIncome();
		}
	}

	public static void RefreshSingleGangRankItem(int rank)
	{
		if (!(Instance == null) && Instance.isVisible)
		{
			RuntimeGangData cuttViewGangData = GetCuttViewGangData();
			List<int> npcIdList = cuttViewGangData.GroupAllNpc[rank];
			Instance.allGangRankItems[rank].RefreshView(cuttViewGangData.gangDataId, rank, npcIdList);
		}
	}

	public static void OnMemberRankUpdate()
	{
		if (!(Instance == null) && Instance.isVisible)
		{
			Instance.RefreshGangIncome();
			Instance.RefreshGangTotalSalary();
		}
	}

	public static void OnRankMemberUpdate(int rank)
	{
		if (!(Instance == null) && Instance.isVisible)
		{
			if (rank == 1)
			{
				Instance.RefreshGangRankItemList();
				Instance.RefreshGangInfo();
				return;
			}
			RefreshSingleGangRankItem(rank);
			Instance.RefreshGangIncome();
			Instance.RefreshGangLv();
			Instance.RefreshGangTotalSalary();
		}
	}

	public static void OnChangeMainStation(int gangId)
	{
		if (!(Instance == null) && Instance.isVisible)
		{
			Instance.RefreshView(gangId);
		}
	}

	public static RuntimeGangData GetCuttViewGangData()
	{
		return Instance.runtimeGangData;
	}

	private void Start()
	{
		Instance = this;
		Btn_Bg.onClick.AddListener(delegate
		{
			CloseView();
		});
		btn_Enroll.onClick.AddListener(delegate
		{
			if (!canEntoll)
			{
				UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("RankUpLimitTip"), 0L);
			}
			else
			{
				GamePlaySingleton<GangManager>.Instance.GetRankUpTask();
				CloseView();
				UIMain uI = UIManager.Instance.GetUI<UIMain>();
				uI.m_npcTalk.SetUiData(runtimeGangData.adviserNpc, null);
				uI.m_npcTalk.ShowNpcDialog(443);
			}
		});
		btn_LookFifthRank.onClick.AddListener(delegate
		{
			uiFifthRank.gameObject.SetActive(value: true);
			List<int> npcIdList = runtimeGangData.GroupAllNpc[runtimeGangData.GroupAllNpc.Count];
			uiFifthRank.RefreshView(runtimeGangData.gangDataId, runtimeGangData.Style, npcIdList);
		});
		Btn_LvUp.onClick.AddListener(OnClickLvUp);
		btn_recruit.onClick.AddListener(OnClickRecruitNew);
		btn_Exit.onClick.AddListener(delegate
		{
			CloseView();
		});
		tran_incomeDetailWin.gameObject.SetActive(value: false);
		ButtonExtension.Get(tran_showIncomeDetail).RemoveAllEnter().AddEnter(delegate
		{
			tran_incomeDetailWin.gameObject.SetActive(value: true);
			tran_incomeDetailWin.Find("content/shop/income").GetComponent<Text>().text = NumTool.GetGoldShow2(GangGroup.GetPropertyTypeIncome(runtimeGangData.gangDataId, GangPropertyType.Shop));
			tran_incomeDetailWin.Find("content/mine/income").GetComponent<Text>().text = NumTool.GetGoldShow2(GangGroup.GetPropertyTypeIncome(runtimeGangData.gangDataId, GangPropertyType.Mine));
			tran_incomeDetailWin.Find("content/trade/income").GetComponent<Text>().text = NumTool.GetGoldShow2(GangGroup.GetPropertyTypeIncome(runtimeGangData.gangDataId, GangPropertyType.Trade));
			tran_incomeDetailWin.Find("content/tributeIn/income").GetComponent<Text>().text = NumTool.GetGoldShow2(GangGroup.GetGangTributeIn(runtimeGangData.gangDataId));
			tran_incomeDetailWin.Find("content/tributeOut/income").GetComponent<Text>().text = NumTool.GetGoldShow2(-GangGroup.GetGangTributeOut(runtimeGangData.gangDataId));
			tran_incomeDetailWin.Find("content/salary/income").GetComponent<Text>().text = NumTool.GetGoldShow2(-GangGroup.GetGangMemberTotalSalary(runtimeGangData.gangDataId));
		});
		ButtonExtension.Get(tran_showIncomeDetail).RemoveAllExit().AddExit(delegate
		{
			tran_incomeDetailWin.gameObject.SetActive(value: false);
		});
		for (int num = 0; num < tran_viewTags.childCount; num++)
		{
			Toggle component = tran_viewTags.GetChild(num).GetComponent<Toggle>();
			UIGangViewTag tag = (UIGangViewTag)num;
			ButtonExtension.Get(component).RemoveAllClick().AddClick(delegate
			{
				OnClickViewTag(tag);
			});
		}
		OnClickViewTag(UIGangViewTag.Member);
	}

	private void OnEnable()
	{
		EventSystem.Bind<long>(EventName.OnMyGangMoneyChange, OnMyGangMoneyChange);
	}

	private void OnDisable()
	{
		EventSystem.UnBind<long>(EventName.OnMyGangMoneyChange, OnMyGangMoneyChange);
	}

	private void OnMyGangMoneyChange(long delta)
	{
		RefreshGangMomey();
	}

	private void OnClickViewTag(UIGangViewTag clickTag)
	{
		if (currViewTag != clickTag)
		{
			currViewTag = clickTag;
			go_memberView.SetActive(currViewTag == UIGangViewTag.Member);
			go_propertyView.SetActive(currViewTag == UIGangViewTag.Property);
			go_relationView.SetActive(currViewTag == UIGangViewTag.Relation);
			UpdateTagView();
		}
	}

	private void OnClickLvUp()
	{
		if (!Singleton<GDataManager>.Instance.playerData.IsGangRuler)
		{
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("GangRulerLimitTip"), 0L);
			return;
		}
		RuntimeGangData mainGang = GangGroup.Get(runtimeGangData).GetMainGang();
		if (mainGang.gangLv >= GangLvData.GetGangLvMax())
		{
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("GangLvMaxLimitTip"), 0L);
		}
		else
		{
			UIGangLvUp.OpenView(mainGang);
		}
	}

	private void OnClickRecruitNew()
	{
		RuntimeGangData main = GangGroup.Get(runtimeGangData).GetMainGang();
		if (main.Money <= 0)
		{
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("GangMoneyLackTip"), 0L);
			return;
		}
		UISelectNum.OpenView(new UISelectNum.SelectNumInfo
		{
			action_callback = delegate(int num)
			{
				RefreshGangLv();
				main.DoRecruitAhead(num);
			},
			pressStepNum = 10,
			titleStr = Singleton<LanguageManager>.Instance.GetTextByKey("GangRecruitAheadCostTitle"),
			nameStr = Singleton<LanguageManager>.Instance.GetTextByKey("GangRecruitAheadCostDescStr"),
			comfirmStr = Singleton<LanguageManager>.Instance.GetTextByKey("GangRecruitAheadCostConfirmStr"),
			defaultNum = 1,
			maxNum = (int)Math.Min(2147483647L, main.Money)
		});
	}

	public override void HandleEsc()
	{
		if (uiFifthRank.gameObject.activeSelf)
		{
			uiFifthRank.gameObject.SetActive(value: false);
		}
		else
		{
			CloseView();
		}
	}

	public void RefreshView(int gangId)
	{
		runtimeGangData = GamePlaySingleton<GangManager>.Instance.GetRuntimeGangData(gangId);
		if (runtimeGangData == null)
		{
			Debug.LogError($"帮派id不正确:{gangId}");
			return;
		}
		RefreshGangInfo();
		UpdateTagView();
	}

	private void UpdateTagView()
	{
		if (currViewTag == UIGangViewTag.Member)
		{
			RefreshGangRankItemList();
		}
		if (currViewTag == UIGangViewTag.Property)
		{
			RefreshGangPropertyItemList();
		}
		if (currViewTag == UIGangViewTag.Relation)
		{
			RefreshGangRelationItemList();
		}
	}

	private void RefreshGangRankItemList()
	{
		trans_RankParent.SimplePool(6, delegate(Transform transItem, int index)
		{
			int num = index + 1;
			List<int> npcIdList = runtimeGangData.GroupAllNpc[num];
			GangRankItem component = transItem.GetComponent<GangRankItem>();
			component.RefreshView(runtimeGangData.gangDataId, num, npcIdList);
			allGangRankItems[num] = component;
		});
		RefreshGangTotalSalary();
	}

	private void RefreshGangPropertyItemList()
	{
		List<GangPropertyInfo> propertyInfos = GangGroup.GetGangGroupPropetys(runtimeGangData.gangDataId);
		go_PropertyEmpty.SetActive(propertyInfos.Count == 0);
		tran_PropertyRoot.SimplePool(propertyInfos.Count, delegate(Transform transItem, int index)
		{
			transItem.GetComponent<GangPropertyItem>().RefreshView(propertyInfos[index]);
		});
	}

	private void RefreshGangRelationItemList()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		Dictionary<int, RuntimeGangData> runtimeGangDataDict = GamePlaySingleton<GangManager>.Instance.RuntimeGangDataDict;
		List<RuntimeGangData> gangList = FunTool.GetSortItemListInCollection(runtimeGangDataDict.Values, runtimeGangDataDict.Count, (RuntimeGangData g) => !g.isEmpty && !g.isDisuse, delegate(RuntimeGangData g)
		{
			int num = (GangGroup.IsSameGangGroup(playerData.gang, g.gangDataId) ? 100 : 0);
			int num2 = (int)(6 - GangGroup.GetTypeWithGroup(playerData.gang, g.gangDataId));
			return num + num2;
		});
		tran_RelationRoot.SimplePool(gangList.Count, delegate(Transform transItem, int index)
		{
			transItem.GetComponent<GangRelationItem>().RefreshView(gangList[index]);
		});
	}

	private void RefreshGangInfo()
	{
		txt_GangName.text = runtimeGangData.NameWithGroupType;
		btn_recruit.gameObject.SetActive(runtimeGangData.IsPlayOwn);
		RefreshGangMomey();
		RefreshGangIncome();
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		txt_CurGangRank.text = GamePlaySingleton<GangManager>.Instance.GetGangRankName(runtimeGangData.gangDataId, playerData.gangLv);
		RefreshGangLv();
		canEntoll = false;
		if (playerData.gangLv > 1)
		{
			btn_Enroll.gameObject.SetActive(value: true);
			int gxNum = Singleton<GDataManager>.Instance.m_gangOrderDataDic[playerData.gangLv - 1].gxNum;
			Txt_TotalGangCoin.text = $"{playerData.gangCoin}/{gxNum}";
			canEntoll = playerData.gangCoin >= gxNum;
		}
		else
		{
			btn_Enroll.gameObject.SetActive(value: false);
			Txt_TotalGangCoin.text = playerData.gangCoin.ToString();
		}
		btn_Enroll.transform.SetUIGray(!canEntoll);
		GroupGangType typeOnGroup = runtimeGangData.typeOnGroup;
		go_groupInfo_main.SetActive(typeOnGroup != GroupGangType.MainGang);
		go_groupInfo_sub.SetActive(typeOnGroup == GroupGangType.MainGang);
		GangGroup gangGroup = GangGroup.Get(runtimeGangData);
		List<RuntimeGangData> gangs;
		if (typeOnGroup == GroupGangType.MainGang)
		{
			gangs = gangGroup.GetGangs(GroupGangType.SubGang);
			txt_subGang.text = ((gangs.Count == 0) ? "无" : gangs.Count.ToString());
		}
		else
		{
			txt_mainGangName.text = gangGroup.GetMainGang().NameWithCity;
		}
		gangs = gangGroup.GetGangs(GroupGangType.DependcyGang);
		txt_dependGang.text = ((gangs.Count == 0) ? "无" : gangs.Count.ToString());
		gangs = gangGroup.GetGangs(GroupGangType.SuzerainGang);
		txt_suzerGangName.text = ((gangs.Count == 0) ? "无" : gangs[0].NameWithCity);
	}

	private void RefreshGangLv()
	{
		RuntimeGangData mainGang = GangGroup.Get(runtimeGangData).GetMainGang();
		txt_GangLv.text = $"{mainGang.gangLv}";
		bool isGangRuler = Singleton<GDataManager>.Instance.playerData.IsGangRuler;
		bool flag = mainGang.gangLv >= GangLvData.GetGangLvMax();
		Btn_LvUp.gameObject.SetActive(isGangRuler && !flag);
		bool active = GangLvData.IsGangLvUpConditionAllMatch(mainGang);
		go_canLvUp.SetActive(active);
	}

	private void RefreshGangIncome()
	{
		txt_GangIncome.text = NumTool.GetGoldShow(GangGroup.GetTotalNetIncome(runtimeGangData.gangDataId));
	}

	private void RefreshGangMomey()
	{
		txt_GangMoney.text = NumTool.GetGoldShow(GangGroup.GetGroupMoney(runtimeGangData));
	}

	private void RefreshGangTotalSalary()
	{
		long gangMemberTotalSalary = GangGroup.GetGangMemberTotalSalary(runtimeGangData.gangDataId);
		txt_totalSalary.text = NumTool.GetGoldShow2(gangMemberTotalSalary);
	}
}
