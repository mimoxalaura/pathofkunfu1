using System;
using System.Collections.Generic;
using GProject;
using GProject.Data;
using Manager;
using PolyAndCode.UI;
using UnityEngine;
using UnityEngine.UI;

public class UILiftSkill : ViewMonoBehaviour, IRecyclableScrollRectDataSource
{
	[SerializeField]
	[BindField("Connect/BtnClose")]
	private Button btn_closeBtn;

	[SerializeField]
	[BindField("Connect/LoopScrollView")]
	private GameObject obj_LoopScrollView;

	[SerializeField]
	[BindField("Connect/Pr")]
	private GameObject obj_Pr;

	[SerializeField]
	[BindField("Connect/Dz")]
	private GameObject obj_Dz;

	[SerializeField]
	[BindField("Connect/Ld")]
	private GameObject obj_Ld;

	[SerializeField]
	[BindField("Connect/Dy")]
	private GameObject obj_Dy;

	[SerializeField]
	[BindField("Connect/dyTip")]
	private Text text_DyTip;

	[SerializeField]
	[BindField("Connect/LoopScrollViewTran")]
	private Transform tran_LoopScrollViewTranPl;

	[SerializeField]
	[BindField("Connect/LoopScrollViewTran2")]
	private Transform tran_LoopScrollViewTranDz;

	[SerializeField]
	[BindField("Connect/LoopScrollViewTran3")]
	private Transform tran_LoopScrollViewTranLd;

	[SerializeField]
	[BindField("Connect/LoopScrollViewTran4")]
	private Transform tran_LoopScrollViewTranDy;

	[SerializeField]
	[BindField("Connect/RightItem")]
	private GameObject RightItem;

	[SerializeField]
	[BindField("Connect/RightItem/NoShow")]
	private GameObject NoShow;

	[SerializeField]
	[BindField("Connect/RightItem/NeedLv")]
	private GameObject NeedLv;

	[SerializeField]
	[BindField("Connect/RightItem/NeedLv/Tip")]
	private Text NeedLvTip;

	[SerializeField]
	[BindField("Connect/RightItem/Icon")]
	private LiftSkillIcon liftSkillIcon;

	[SerializeField]
	[BindField("Connect/RightItem/TipW1")]
	private Text TipW1;

	[SerializeField]
	[BindField("Connect/RightItem/TipW2")]
	private Text TipW2;

	[SerializeField]
	[BindField("Connect/RightItem/Tip1")]
	private Text Tip1;

	[SerializeField]
	[BindField("Connect/RightItem/Tip2")]
	private Text Tip2;

	[SerializeField]
	[BindField("Connect/RightItem/ItemList")]
	private Transform tran_itemList;

	[SerializeField]
	[BindField("Connect/DownPr")]
	private GameObject DownPr;

	[SerializeField]
	[BindField("Connect/DownPr/Tip2")]
	private Text DownPrTip2;

	[SerializeField]
	[BindField("Connect/DownPr/Tip3")]
	private Text DownPrTip3;

	[SerializeField]
	[BindField("Connect/DownPr/UIProgressBar")]
	private UIProgressBar DownPrUIProgressBar;

	[SerializeField]
	[BindField("Connect/DownDz")]
	private GameObject DownDz;

	[SerializeField]
	[BindField("Connect/DownDz/Tip2")]
	private Text DownDzTip2;

	[SerializeField]
	[BindField("Connect/DownDz/Tip3")]
	private Text DownDzTip3;

	[SerializeField]
	[BindField("Connect/DownDz/UIProgressBar")]
	private UIProgressBar DownDzUIProgressBar;

	[SerializeField]
	[BindField("Connect/DownLd")]
	private GameObject DownLd;

	[SerializeField]
	[BindField("Connect/DownLd/Tip2")]
	private Text DownLdTip2;

	[SerializeField]
	[BindField("Connect/DownLd/Tip3")]
	private Text DownLdTip3;

	[SerializeField]
	[BindField("Connect/DownLd/UIProgressBar")]
	private UIProgressBar DownLdUIProgressBar;

	[SerializeField]
	[BindField("Connect/DownDy")]
	private GameObject DownDy;

	[SerializeField]
	[BindField("Connect/DownDy/Tip2")]
	private Text DownDyTip2;

	[SerializeField]
	[BindField("Connect/DownDy/Tip3")]
	private Text DownDyTip3;

	[SerializeField]
	[BindField("Connect/DownDy/UIProgressBar")]
	private UIProgressBar DownDyUIProgressBar;

	private bool isFirstGoDz = true;

	private bool isFirstGoLd = true;

	private int nowSelectIndex;

	private int nowSelectIndexPl_1;

	private int nowSelectIndexDz_1;

	private int nowSelectIndexDz_2;

	private int nowSelectIndexLd_1;

	private int nowSelectIndexLd_2;

	private int nowSelectIndexDy_1;

	private int lvLimitNow = 1;

	private ECookType nowECookType = ECookType.Cook;

	private int nowSelectIndexItemId;

	public Toggle[] ToggleBtnList;

	public Toggle[] ToggleBtnPlList_1;

	public Toggle[] ToggleBtnDzList_1;

	public Toggle[] ToggleBtnDzList_2;

	public Toggle[] ToggleBtnLdList_1;

	public Toggle[] ToggleBtnLdList_2;

	public Toggle[] ToggleBtnDyList_1;

	private List<GItemData> needList = new List<GItemData>();

	private RecyclableScrollRect nowLoopScrollRect;

	public override void OnShow(ViewData data = null)
	{
		base.gameObject.SetActive(value: true);
	}

	public override void OnHide()
	{
		base.gameObject.SetActive(value: false);
	}

	private void Start()
	{
		btn_closeBtn.onClick.AddListener(OnBtnClose);
		for (int i = 0; i < ToggleBtnList.Length; i++)
		{
			int nowIndex = i;
			ToggleBtnList[nowIndex].onValueChanged.AddListener(delegate(bool isOn)
			{
				OnToggleClick(ToggleBtnList[nowIndex], isOn, nowIndex, 1);
			});
		}
		for (int num = 0; num < ToggleBtnPlList_1.Length; num++)
		{
			int nowIndex2 = num;
			ToggleBtnPlList_1[nowIndex2].onValueChanged.AddListener(delegate(bool isOn)
			{
				OnToggleClick(ToggleBtnPlList_1[nowIndex2], isOn, nowIndex2, 2);
			});
		}
		for (int num2 = 0; num2 < ToggleBtnDzList_1.Length; num2++)
		{
			int nowIndex3 = num2;
			ToggleBtnDzList_1[nowIndex3].onValueChanged.AddListener(delegate(bool isOn)
			{
				OnToggleClick(ToggleBtnDzList_1[nowIndex3], isOn, nowIndex3, 3);
			});
		}
		for (int num3 = 0; num3 < ToggleBtnDzList_2.Length; num3++)
		{
			int nowIndex4 = num3;
			ToggleBtnDzList_2[nowIndex4].onValueChanged.AddListener(delegate(bool isOn)
			{
				OnToggleClick(ToggleBtnDzList_2[nowIndex4], isOn, nowIndex4, 4);
			});
		}
		for (int num4 = 0; num4 < ToggleBtnLdList_1.Length; num4++)
		{
			int nowIndex5 = num4;
			ToggleBtnLdList_1[nowIndex5].onValueChanged.AddListener(delegate(bool isOn)
			{
				OnToggleClick(ToggleBtnLdList_1[nowIndex5], isOn, nowIndex5, 5);
			});
		}
		for (int num5 = 0; num5 < ToggleBtnLdList_2.Length; num5++)
		{
			int nowIndex6 = num5;
			ToggleBtnLdList_2[nowIndex6].onValueChanged.AddListener(delegate(bool isOn)
			{
				OnToggleClick(ToggleBtnLdList_2[nowIndex6], isOn, nowIndex6, 6);
			});
		}
		for (int num6 = 0; num6 < ToggleBtnDyList_1.Length; num6++)
		{
			int nowIndex7 = num6;
			ToggleBtnDyList_1[nowIndex7].onValueChanged.AddListener(delegate(bool isOn)
			{
				OnToggleClick(ToggleBtnDyList_1[nowIndex7], isOn, nowIndex7, 7);
			});
		}
		text_DyTip.text = Singleton<LanguageManager>.Instance.GetTextByKey("CookTip_3");
		SelectCurrectPage();
	}

	private void OnEnable()
	{
		SetCookLvData();
	}

	private void OnToggleClick(Toggle toggle, bool isOn, int index, int page)
	{
		if (isOn)
		{
			toggle.GetComponent<ToggleItem>().SetTextShow(isShow: true);
			switch (page)
			{
			case 1:
				nowSelectIndex = index;
				SelectCurrectPage();
				break;
			case 2:
				nowSelectIndexPl_1 = index;
				SelectCurrectPagePl();
				break;
			case 3:
				nowSelectIndexDz_1 = index;
				SelectCurrectPageDz();
				break;
			case 4:
				nowSelectIndexDz_2 = index;
				SelectCurrectPageDz();
				break;
			case 5:
				nowSelectIndexLd_1 = index;
				SelectCurrectPageLd();
				break;
			case 6:
				nowSelectIndexLd_2 = index;
				SelectCurrectPageLd();
				break;
			case 7:
				nowSelectIndexDy_1 = index;
				SelectCurrectPageDy();
				break;
			}
		}
		else
		{
			toggle.GetComponent<ToggleItem>().SetTextShow(isShow: false);
		}
	}

	private void SelectCurrectPage()
	{
		tran_LoopScrollViewTranPl.gameObject.SetActive(nowSelectIndex == 0);
		tran_LoopScrollViewTranDz.gameObject.SetActive(nowSelectIndex == 1);
		tran_LoopScrollViewTranLd.gameObject.SetActive(nowSelectIndex == 2);
		tran_LoopScrollViewTranDy.gameObject.SetActive(nowSelectIndex == 3);
		obj_Pr.SetActive(nowSelectIndex == 0);
		obj_Dz.SetActive(nowSelectIndex == 1);
		obj_Ld.SetActive(nowSelectIndex == 2);
		obj_Dy.SetActive(nowSelectIndex == 3);
		text_DyTip.gameObject.SetActive(nowSelectIndex == 3);
		DownPr.SetActive(nowSelectIndex == 0);
		DownDz.SetActive(nowSelectIndex == 1);
		DownLd.SetActive(nowSelectIndex == 2);
		DownDy.SetActive(nowSelectIndex == 3);
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		switch (nowSelectIndex)
		{
		case 0:
			nowECookType = ECookType.Cook;
			lvLimitNow = playerData.cookLv[1];
			SelectCurrectPagePl();
			break;
		case 1:
			nowECookType = ECookType.Forge;
			lvLimitNow = playerData.cookLv[2];
			SelectCurrectPageDz();
			break;
		case 2:
			nowECookType = ECookType.LianDan;
			lvLimitNow = playerData.cookLv[3];
			SelectCurrectPageLd();
			break;
		case 3:
			nowECookType = ECookType.DiaoYu;
			lvLimitNow = playerData.cookLv[4];
			SelectCurrectPageDy();
			break;
		}
	}

	private void SelectCurrectPagePl()
	{
		UpDataLoopScrollViewPl();
		ShowItem();
	}

	private void UpDataLoopScrollViewPl()
	{
		Dictionary<int, GItemData> dicGItemData = Singleton<GDataManager>.Instance.dicGItemData4;
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		needList.Clear();
		foreach (KeyValuePair<int, GItemData> item in dicGItemData)
		{
			if (!StringTool.IsNoNullOrEmptyOrZero(item.Value.使用效果))
			{
				continue;
			}
			List<int> list = item.Value.使用效果.ToIntList();
			if (list.Count < 2 || list[0] != 1)
			{
				continue;
			}
			if (nowSelectIndexPl_1 == 1)
			{
				if (playerData.dicCookBook != null && playerData.dicCookBook.ContainsKey(ECookType.Cook) && playerData.dicCookBook[ECookType.Cook] != null && playerData.dicCookBook[ECookType.Cook].Contains(list[1]))
				{
					needList.Add(item.Value);
				}
			}
			else if (nowSelectIndexPl_1 == 2)
			{
				if (playerData.dicCookBook == null || !playerData.dicCookBook.ContainsKey(ECookType.Cook) || playerData.dicCookBook[ECookType.Cook] == null || !playerData.dicCookBook[ECookType.Cook].Contains(list[1]))
				{
					needList.Add(item.Value);
				}
			}
			else
			{
				needList.Add(item.Value);
			}
		}
		tran_LoopScrollViewTranPl.DestroyAllChild();
		if (needList.Count > 0)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(obj_LoopScrollView, tran_LoopScrollViewTranPl);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.SetActive(value: true);
			nowLoopScrollRect = gameObject.GetComponent<RecyclableScrollRect>();
			nowLoopScrollRect.DataSource = this;
			nowLoopScrollRect.ReloadData();
			nowLoopScrollRect.ScrollToIndex(0);
			SetItemIndex(needList[0].id);
			RightItem.SetActive(value: true);
		}
		else
		{
			RightItem.SetActive(value: false);
		}
	}

	private void SelectCurrectPageDz()
	{
		UpDataLoopScrollViewDz();
		ShowItem();
	}

	private void UpDataLoopScrollViewDz()
	{
		Dictionary<int, GItemData> dicGItemData = Singleton<GDataManager>.Instance.dicGItemData4;
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		needList.Clear();
		foreach (KeyValuePair<int, GItemData> item in dicGItemData)
		{
			if (!StringTool.IsNoNullOrEmptyOrZero(item.Value.使用效果))
			{
				continue;
			}
			List<int> list = item.Value.使用效果.ToIntList();
			if (list.Count < 2 || list[0] != 2)
			{
				continue;
			}
			if (nowSelectIndexDz_1 == 1)
			{
				if (playerData.dicCookBook != null && playerData.dicCookBook.ContainsKey(ECookType.Forge) && playerData.dicCookBook[ECookType.Forge] != null && playerData.dicCookBook[ECookType.Forge].Contains(list[1]))
				{
					if (nowSelectIndexDz_2 == 0)
					{
						needList.Add(item.Value);
					}
					else if (nowSelectIndexDz_2 == item.Value.sort)
					{
						needList.Add(item.Value);
					}
				}
			}
			else if (nowSelectIndexDz_1 == 2)
			{
				if (playerData.dicCookBook == null || !playerData.dicCookBook.ContainsKey(ECookType.Forge) || playerData.dicCookBook[ECookType.Forge] == null || !playerData.dicCookBook[ECookType.Forge].Contains(list[1]))
				{
					if (nowSelectIndexDz_2 == 0)
					{
						needList.Add(item.Value);
					}
					else if (nowSelectIndexDz_2 == item.Value.sort)
					{
						needList.Add(item.Value);
					}
				}
			}
			else if (nowSelectIndexDz_2 == 0)
			{
				needList.Add(item.Value);
			}
			else if (nowSelectIndexDz_2 == item.Value.sort)
			{
				needList.Add(item.Value);
			}
		}
		tran_LoopScrollViewTranDz.DestroyAllChild();
		if (needList.Count > 0)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(obj_LoopScrollView, tran_LoopScrollViewTranDz);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.SetActive(value: true);
			nowLoopScrollRect = gameObject.GetComponent<RecyclableScrollRect>();
			nowLoopScrollRect.DataSource = this;
			nowLoopScrollRect.ReloadData();
			nowLoopScrollRect.ScrollToIndex(0);
			SetItemIndex(needList[0].id);
			RightItem.SetActive(value: true);
		}
		else
		{
			RightItem.SetActive(value: false);
		}
	}

	private void SelectCurrectPageLd()
	{
		UpDataLoopScrollViewLd();
		ShowItem();
	}

	private void UpDataLoopScrollViewLd()
	{
		Dictionary<int, GItemData> dicGItemData = Singleton<GDataManager>.Instance.dicGItemData4;
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		needList.Clear();
		foreach (KeyValuePair<int, GItemData> item in dicGItemData)
		{
			if (!StringTool.IsNoNullOrEmptyOrZero(item.Value.使用效果))
			{
				continue;
			}
			List<int> list = item.Value.使用效果.ToIntList();
			if (list.Count < 2 || list[0] != 3)
			{
				continue;
			}
			if (nowSelectIndexLd_1 == 1)
			{
				if (playerData.dicCookBook != null && playerData.dicCookBook.ContainsKey(ECookType.LianDan) && playerData.dicCookBook[ECookType.LianDan] != null && playerData.dicCookBook[ECookType.LianDan].Contains(list[1]))
				{
					if (nowSelectIndexLd_2 == 0)
					{
						needList.Add(item.Value);
					}
					else if (nowSelectIndexLd_2 == item.Value.sort)
					{
						needList.Add(item.Value);
					}
				}
			}
			else if (nowSelectIndexLd_1 == 2)
			{
				if (playerData.dicCookBook == null || !playerData.dicCookBook.ContainsKey(ECookType.LianDan) || playerData.dicCookBook[ECookType.LianDan] == null || !playerData.dicCookBook[ECookType.LianDan].Contains(list[1]))
				{
					if (nowSelectIndexLd_2 == 0)
					{
						needList.Add(item.Value);
					}
					else if (nowSelectIndexLd_2 == item.Value.sort)
					{
						needList.Add(item.Value);
					}
				}
			}
			else if (nowSelectIndexLd_2 == 0)
			{
				needList.Add(item.Value);
			}
			else if (nowSelectIndexLd_2 == item.Value.sort)
			{
				needList.Add(item.Value);
			}
		}
		tran_LoopScrollViewTranLd.DestroyAllChild();
		if (needList.Count > 0)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(obj_LoopScrollView, tran_LoopScrollViewTranLd);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.SetActive(value: true);
			nowLoopScrollRect = gameObject.GetComponent<RecyclableScrollRect>();
			nowLoopScrollRect.DataSource = this;
			nowLoopScrollRect.ReloadData();
			nowLoopScrollRect.ScrollToIndex(0);
			SetItemIndex(needList[0].id);
			RightItem.SetActive(value: true);
		}
		else
		{
			RightItem.SetActive(value: false);
		}
	}

	private void SelectCurrectPageDy()
	{
		UpDataLoopScrollViewDy();
		ShowItem();
	}

	private void UpDataLoopScrollViewDy()
	{
		Dictionary<int, GItemData> dicGItemData = Singleton<GDataManager>.Instance.dicGItemData4;
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		needList.Clear();
		foreach (KeyValuePair<int, GItemData> item in dicGItemData)
		{
			if (!StringTool.IsNoNullOrEmptyOrZero(item.Value.使用效果))
			{
				continue;
			}
			List<int> list = item.Value.使用效果.ToIntList();
			if (list.Count < 2 || list[0] != 4)
			{
				continue;
			}
			if (nowSelectIndexDy_1 == 1)
			{
				if (playerData.dicCookBook != null && playerData.dicCookBook.ContainsKey(ECookType.DiaoYu) && playerData.dicCookBook[ECookType.DiaoYu] != null && playerData.dicCookBook[ECookType.DiaoYu].Contains(list[1]))
				{
					needList.Add(item.Value);
				}
			}
			else if (nowSelectIndexDy_1 == 2)
			{
				if (playerData.dicCookBook == null || !playerData.dicCookBook.ContainsKey(ECookType.DiaoYu) || playerData.dicCookBook[ECookType.DiaoYu] == null || !playerData.dicCookBook[ECookType.DiaoYu].Contains(list[1]))
				{
					needList.Add(item.Value);
				}
			}
			else
			{
				needList.Add(item.Value);
			}
		}
		tran_LoopScrollViewTranDy.DestroyAllChild();
		if (needList.Count > 0)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(obj_LoopScrollView, tran_LoopScrollViewTranDy);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.SetActive(value: true);
			nowLoopScrollRect = gameObject.GetComponent<RecyclableScrollRect>();
			nowLoopScrollRect.DataSource = this;
			nowLoopScrollRect.ReloadData();
			nowLoopScrollRect.ScrollToIndex(0);
			SetItemIndex(needList[0].id);
			RightItem.SetActive(value: true);
		}
		else
		{
			RightItem.SetActive(value: false);
		}
	}

	private void ShowItem()
	{
		GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(nowSelectIndexItemId);
		if (gItemDataById == null)
		{
			RightItem.SetActive(value: false);
			DeBugHelper.LogError($"1111找不到物品=={nowSelectIndexItemId}");
			return;
		}
		if (!StringTool.IsNoNullOrEmptyOrZero(gItemDataById.使用效果))
		{
			RightItem.SetActive(value: false);
			DeBugHelper.LogError($"使用效果为空=={nowSelectIndexItemId}");
			return;
		}
		List<int> list = gItemDataById.使用效果.ToIntList();
		if (list.Count < 2 || list[0] == 0 || list[0] > 4)
		{
			RightItem.SetActive(value: false);
			DeBugHelper.LogError($"使用效果配的不对=={nowSelectIndexItemId}");
			return;
		}
		TipW1.gameObject.SetActive(value: true);
		TipW2.gameObject.SetActive(value: true);
		liftSkillIcon.gameObject.SetActive(value: true);
		if (nowECookType == ECookType.DiaoYu)
		{
			Tip1.text = string.Empty;
			Tip2.text = string.Empty;
			NoShow.SetActive(value: false);
			NeedLv.SetActive(value: false);
			TipW1.gameObject.SetActive(value: false);
			TipW2.gameObject.SetActive(value: false);
			tran_itemList.SimplePool(0, null);
			liftSkillIcon.gameObject.SetActive(value: false);
			return;
		}
		Dictionary<int, CookBookData> dicCookBookData = Singleton<GDataManager>.Instance.dicCookBookData;
		if (!dicCookBookData.ContainsKey(list[1]))
		{
			RightItem.SetActive(value: false);
			DeBugHelper.LogError($"找不到异能id=={list[1]}");
			return;
		}
		GItemData gItemDataById2 = Singleton<GDataManager>.Instance.GetGItemDataById(dicCookBookData[list[1]].produceId);
		GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(dicCookBookData[list[1]].produceId);
		if (gItemDataById2 == null && gEquipData == null)
		{
			RightItem.SetActive(value: false);
			DeBugHelper.LogError($"异能产出的物品id不对=={dicCookBookData[list[1]].produceId}");
			return;
		}
		liftSkillIcon.SetData(this, gItemDataById2, gEquipData, btn: false);
		ItemStyle itemStyle = ((gEquipData != null) ? ItemStyle.Item_Zb : gItemDataById2.GetItemStyle());
		int id = gEquipData?.id ?? gItemDataById2.id;
		string text = ((gEquipData == null) ? gItemDataById2.text : gEquipData.text);
		string text2 = ((gEquipData == null) ? gItemDataById2.道具说明 : "");
		string text3 = ((gEquipData == null) ? gItemDataById2.使用效果 : "");
		switch (itemStyle)
		{
		case ItemStyle.Item_Zb:
		{
			GEquipData gEquipData2 = Singleton<GDataManager>.Instance.GetGEquipData(id);
			if (gEquipData2 != null)
			{
				string text4 = gEquipData2.主属性.Replace(";", "\n");
				Tip1.text = text4;
			}
			Tip2.text = text;
			break;
		}
		case ItemStyle.Item_Yp:
			Tip1.text = text;
			Tip2.text = text2;
			break;
		case ItemStyle.Item_Sw:
			Tip1.text = text3;
			Tip2.text = text;
			break;
		case ItemStyle.Item_Cl:
			Tip1.text = text;
			Tip2.text = text2;
			break;
		}
		NeedLv.SetActive(value: false);
		tran_itemList.SimplePool(0, null);
		if (!isXueXi(gItemDataById))
		{
			NoShow.SetActive(value: true);
			Tip1.text = string.Empty;
			return;
		}
		NoShow.SetActive(value: false);
		Dictionary<int, CookLvData> dicCookLvDataAll = Singleton<GDataManager>.Instance.dicCookLvDataAll;
		if (gItemDataById.lvLimit > lvLimitNow)
		{
			NeedLv.SetActive(value: true);
			switch (nowECookType)
			{
			case ECookType.Cook:
				foreach (CookLvData value in dicCookLvDataAll.Values)
				{
					if (value.type == 1 && value.nowLv == gItemDataById.lvLimit)
					{
						if (WordManager.Singleton.Open)
						{
							NeedLvTip.text = "Need Level：" + value.name;
						}
						else
						{
							NeedLvTip.text = "需要烹饪境界达到：" + value.name;
						}
						break;
					}
				}
				break;
			case ECookType.Forge:
				foreach (CookLvData value2 in dicCookLvDataAll.Values)
				{
					if (value2.type == 2 && value2.nowLv == gItemDataById.lvLimit)
					{
						if (WordManager.Singleton.Open)
						{
							NeedLvTip.text = "Need Level：" + value2.name;
						}
						else
						{
							NeedLvTip.text = "需要锻造境界达到：" + value2.name;
						}
						break;
					}
				}
				break;
			case ECookType.LianDan:
				foreach (CookLvData value3 in dicCookLvDataAll.Values)
				{
					if (value3.type == 3 && value3.nowLv == gItemDataById.lvLimit)
					{
						if (WordManager.Singleton.Open)
						{
							NeedLvTip.text = "Need Level：" + value3.name;
						}
						else
						{
							NeedLvTip.text = "需要炼丹境界达到：" + value3.name;
						}
						break;
					}
				}
				break;
			case ECookType.DiaoYu:
				foreach (CookLvData value4 in dicCookLvDataAll.Values)
				{
					if (value4.type == 4 && value4.nowLv == gItemDataById.lvLimit)
					{
						if (WordManager.Singleton.Open)
						{
							NeedLvTip.text = "Need Level：" + value4.name;
						}
						else
						{
							NeedLvTip.text = "需要钓鱼境界达到：" + value4.name;
						}
						break;
					}
				}
				break;
			}
		}
		List<string> heIdList = dicCookBookData[list[1]].mats.ToStringList_1();
		tran_itemList.SimplePool(heIdList.Count, delegate(Transform tran, int index)
		{
			List<int> list2 = heIdList[index].ToIntList();
			if (list2.Count >= 2)
			{
				GItemData gItemDataById3 = Singleton<GDataManager>.Instance.GetGItemDataById(list2[0]);
				if (gItemDataById3 != null)
				{
					tran.GetComponent<UIXingLiangShowItem>().SetUiData2(new MyItemData
					{
						itemId = gItemDataById3.id,
						count = list2[1]
					});
				}
			}
		});
	}

	public void SetItemIndex(int id)
	{
		nowSelectIndexItemId = id;
		ShowItem();
		CheckIconSlectState();
	}

	private void OnBtnClose()
	{
		UIManager.Instance.CloseUI<UILiftSkill>(destroy: true);
	}

	public int GetItemCount()
	{
		return needList.Count;
	}

	public void SetCell(ICell cell, int index)
	{
		LiftSkillIcon liftSkillIcon = cell as LiftSkillIcon;
		if ((bool)liftSkillIcon)
		{
			liftSkillIcon.SetData(this, needList[index]);
		}
		CheckIconSlectState();
	}

	private void CheckIconSlectState()
	{
		LiftSkillIcon[] componentsInChildren = nowLoopScrollRect.GetComponentsInChildren<LiftSkillIcon>();
		foreach (LiftSkillIcon liftSkillIcon in componentsInChildren)
		{
			if (liftSkillIcon.GetItemData().id == nowSelectIndexItemId)
			{
				liftSkillIcon.SetSelectState(isActive: true);
			}
			else
			{
				liftSkillIcon.SetSelectState(isActive: false);
			}
		}
	}

	public bool isXueXi(GItemData itemData)
	{
		if (!StringTool.IsNoNullOrEmptyOrZero(itemData.使用效果))
		{
			return false;
		}
		List<int> list = itemData.使用效果.ToIntList();
		if (list.Count < 2)
		{
			return false;
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		switch (list[0])
		{
		case 1:
			if (playerData.dicCookBook != null && playerData.dicCookBook.ContainsKey(ECookType.Cook) && playerData.dicCookBook[ECookType.Cook] != null && playerData.dicCookBook[ECookType.Cook].Contains(list[1]))
			{
				return true;
			}
			break;
		case 2:
			if (playerData.dicCookBook != null && playerData.dicCookBook.ContainsKey(ECookType.Forge) && playerData.dicCookBook[ECookType.Forge] != null && playerData.dicCookBook[ECookType.Forge].Contains(list[1]))
			{
				return true;
			}
			break;
		case 3:
			if (playerData.dicCookBook != null && playerData.dicCookBook.ContainsKey(ECookType.LianDan) && playerData.dicCookBook[ECookType.LianDan] != null && playerData.dicCookBook[ECookType.LianDan].Contains(list[1]))
			{
				return true;
			}
			break;
		case 4:
			if (playerData.dicCookBook != null && playerData.dicCookBook.ContainsKey(ECookType.DiaoYu) && playerData.dicCookBook[ECookType.DiaoYu] != null && playerData.dicCookBook[ECookType.DiaoYu].Contains(list[1]))
			{
				return true;
			}
			break;
		}
		return false;
	}

	private void SetCookLvData()
	{
		Dictionary<int, CookLvData> dicCookLvDataAll = Singleton<GDataManager>.Instance.dicCookLvDataAll;
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		foreach (CookLvData value in dicCookLvDataAll.Values)
		{
			if (value.type == 1 && value.nowLv == playerData.cookLv[1])
			{
				DownPrTip2.text = value.name;
				DownPrTip3.text = value.tip;
				if (playerData.cookLv[1] == value.maxLv)
				{
					DownPrUIProgressBar.Value = 1f;
					DownPrUIProgressBar.Percent.GetComponent<Text>().text = (WordManager.Singleton.Open ? "MAX" : "已达最大等级");
				}
				else
				{
					int num = playerData.cookExp[1];
					float val = (float)num * 1f / (float)value.nowExp;
					DownPrUIProgressBar.Value = Math.Min(val, 1f);
					DownPrUIProgressBar.Percent.GetComponent<Text>().text = $"{num}/{value.nowExp}";
				}
			}
			if (value.type == 2 && value.nowLv == playerData.cookLv[2])
			{
				DownDzTip2.text = value.name;
				DownDzTip3.text = value.tip;
				if (playerData.cookLv[2] == value.maxLv)
				{
					DownDzUIProgressBar.Value = 1f;
					DownDzUIProgressBar.Percent.GetComponent<Text>().text = (WordManager.Singleton.Open ? "MAX" : "已达最大等级");
				}
				else
				{
					int num2 = playerData.cookExp[2];
					float val2 = (float)num2 * 1f / (float)value.nowExp;
					DownDzUIProgressBar.Value = Math.Min(val2, 1f);
					DownDzUIProgressBar.Percent.GetComponent<Text>().text = $"{num2}/{value.nowExp}";
				}
			}
			if (value.type == 3 && value.nowLv == playerData.cookLv[3])
			{
				DownLdTip2.text = value.name;
				DownLdTip3.text = value.tip;
				if (playerData.cookLv[3] == value.maxLv)
				{
					DownLdUIProgressBar.Value = 1f;
					DownLdUIProgressBar.Percent.GetComponent<Text>().text = (WordManager.Singleton.Open ? "MAX" : "已达最大等级");
				}
				else
				{
					int num3 = playerData.cookExp[3];
					float val3 = (float)num3 * 1f / (float)value.nowExp;
					DownLdUIProgressBar.Value = Math.Min(val3, 1f);
					DownLdUIProgressBar.Percent.GetComponent<Text>().text = $"{num3}/{value.nowExp}";
				}
			}
			if (value.type == 4 && value.nowLv == playerData.cookLv[4])
			{
				DownDyTip2.text = value.name;
				DownDyTip3.text = value.tip;
				if (playerData.cookLv[4] == value.maxLv)
				{
					DownDyUIProgressBar.Value = 1f;
					DownDyUIProgressBar.Percent.GetComponent<Text>().text = (WordManager.Singleton.Open ? "MAX" : "已达最大等级");
					continue;
				}
				int num4 = playerData.cookExp[4];
				float val4 = (float)num4 * 1f / (float)value.nowExp;
				DownDyUIProgressBar.Value = Math.Min(val4, 1f);
				DownDyUIProgressBar.Percent.GetComponent<Text>().text = $"{num4}/{value.nowExp}";
			}
		}
	}
}
