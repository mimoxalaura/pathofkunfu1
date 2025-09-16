using System.Collections.Generic;
using GameFramework;
using GProject;
using IEvent;
using UnityEngine;
using UnityEngine.UI;

public class TipShowWinNewPanel : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("panel_Base/Item/img_quality")]
	private Image img_quality;

	[SerializeField]
	[BindField("panel_Base/Item/img_Icon")]
	private Image img_icon;

	[SerializeField]
	[BindField("panel_Base/txt_Name")]
	private Text txt_Name;

	[SerializeField]
	[BindField("panel_Base/GameObject/go_Name2")]
	private GameObject go_Name2;

	[SerializeField]
	[BindField("panel_Base/GameObject/go_Name2/txt_Name2")]
	private Text txt_Name2;

	[SerializeField]
	[BindField("panel_Base/GameObject/go_quality")]
	private GameObject go_quality;

	[SerializeField]
	[BindField("panel_Base/GameObject/go_quality/txt_quality")]
	private Text txt_quality;

	[SerializeField]
	[BindField("panel_Base/GameObject/go_type")]
	private GameObject go_type;

	[SerializeField]
	[BindField("panel_Base/GameObject/go_type/txt_type")]
	private Text txt_type;

	[SerializeField]
	[BindField("panel_Base/GameObject/go_jingjie")]
	private GameObject go_jingjie;

	[SerializeField]
	[BindField("panel_Base/GameObject/go_jingjie/txt_jingjie")]
	private Text txt_jingjie;

	[SerializeField]
	[BindField("panel_Base/GameObject/go_learn")]
	private GameObject go_learn;

	[SerializeField]
	[BindField("panel_Base/GameObject/go_learn/txt_learn")]
	private Text txt_learn;

	[SerializeField]
	[BindField("panel_BaseDes")]
	private GameObject panel_BaseDes;

	[SerializeField]
	[BindField("panel_BaseDes/txt_BaseDesTittle")]
	private Text txt_BaseDesTittle;

	[SerializeField]
	[BindField("panel_BaseDes/trans_Base")]
	private Transform trans_Base;

	[SerializeField]
	[BindField("panel_Attribute")]
	private GameObject panel_Attribute;

	[SerializeField]
	[BindField("panel_Attribute/trans_Attribute")]
	private Transform trans_Attribute;

	[SerializeField]
	[BindField("panel_Des")]
	private GameObject panel_Des;

	[SerializeField]
	[BindField("panel_Des/txt_Des")]
	private Text txt_Des;

	[SerializeField]
	[BindField("panel_Op")]
	private GameObject panel_zbOp;

	[SerializeField]
	[BindField("panel_Op/btn_Use")]
	private Button btn_Use;

	[SerializeField]
	[BindField("panel_Op/btn_Use/txt_Use")]
	private Text txt_Use;

	[SerializeField]
	[BindField("panel_Op/btn_Unload")]
	private Button btn_Unload;

	[SerializeField]
	[BindField("panel_Op/btn_Discard")]
	private Button btn_Discard;

	[SerializeField]
	[BindField("panel_Op/btn_Discompose")]
	private Button btn_Discompose;

	[SerializeField]
	[BindField("panel_Op/btn_Lock")]
	private Button btn_Lock;

	[SerializeField]
	[BindField("panel_My")]
	private GameObject panel_My;

	[SerializeField]
	private Sprite[] qualityImgs;

	private TipsShowContect m_myData;

	private MyEuipData myEData;

	private GEquipData eData;

	private GItemData iData;

	private MyItemData myIData;

	private void Start()
	{
		btn_Unload.onClick.AddListener(delegate
		{
			if (myEData != null)
			{
				UIManager.Instance.CloseUI<TipShowWinNewPanel>(destroy: true);
				Singleton<PlayerDataManager>.Instance.DownEquip(myEData, (NPCData)m_myData.m_myData);
			}
		});
		btn_Use.onClick.AddListener(delegate
		{
			if (m_myData != null)
			{
				if (!Singleton<GDataManager>.Instance.playerData.GuideEquipWeapon && !Singleton<GDataManager>.Instance.playerData.GuideEquipWuxue)
				{
					UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("ItemUseTipTxt"), 0L);
				}
				else
				{
					if (m_myData.m_itemStyle == 1)
					{
						if (m_myData.m_isDepotUse)
						{
							if (m_myData.isDepot)
							{
								Singleton<GDataManager>.Instance.playerData.RemoveDepotItem(myEData);
								List<MyEuipData> equipListW = new List<MyEuipData> { myEData };
								Singleton<NpcManager>.Instance.AddEuipItemByNpc(equipListW, null, null);
							}
							else
							{
								Singleton<GDataManager>.Instance.playerData.AddDepotItem(myEData);
								Singleton<GDataManager>.Instance.playerData.RemoveItem(myEData);
							}
							base.transform.parent.GetComponent<TipShowWinNew>().OnClose(isForce: true);
							UIManager.Instance.CloseUI<TipShowWinNewPanel>(destroy: true);
							if (m_myData.isDepotXl)
							{
								EventSystem.Fire(EventName.OnUpdateScrollViewIndex, m_myData.sellIndex);
								EventSystem.Fire(EventName.OnRefreshDepotXlData);
							}
							else
							{
								EventSystem.Fire(EventName.OnUpDateDepotViewIndex, m_myData.sellIndex);
								EventSystem.Fire(EventName.RefreshDepotData);
							}
							EventSystem.Fire(EventName.OnRefreshDepotItemTypeData, m_myData.isDepotXl);
							return;
						}
					}
					else if (m_myData.m_isDepotUse)
					{
						if (m_myData.isDepot)
						{
							Singleton<GDataManager>.Instance.playerData.RemoveDepotItem(myIData);
							List<MyItemData> miJiListW = new List<MyItemData> { myIData };
							Singleton<NpcManager>.Instance.AddEuipItemByNpc(null, miJiListW, null);
						}
						else
						{
							Singleton<GDataManager>.Instance.playerData.AddDepotItem(myIData);
							Singleton<GDataManager>.Instance.playerData.RemoveItem(myIData);
						}
						base.transform.parent.GetComponent<TipShowWinNew>().OnClose(isForce: true);
						UIManager.Instance.CloseUI<TipShowWinNewPanel>(destroy: true);
						if (m_myData.isDepotXl)
						{
							EventSystem.Fire(EventName.OnUpdateScrollViewIndex, m_myData.sellIndex);
							EventSystem.Fire(EventName.OnRefreshDepotXlData);
						}
						else
						{
							EventSystem.Fire(EventName.OnUpDateDepotViewIndex, m_myData.sellIndex);
							EventSystem.Fire(EventName.RefreshDepotData);
						}
						EventSystem.Fire(EventName.OnRefreshDepotItemTypeData, m_myData.isDepotXl);
						return;
					}
					if (m_myData.m_itemStyle == 1)
					{
						EventSystem.Fire(EventName.OnUpdateScrollViewIndex, m_myData.sellIndex);
						if (Singleton<PlayerDataManager>.Instance.UpEquip(myEData, (NPCData)m_myData.m_myData))
						{
							base.transform.parent.GetComponent<TipShowWinNew>().OnClose();
						}
					}
					else if (m_myData.m_itemStyle == 5 || m_myData.m_itemStyle == 4)
					{
						if ((NPCData)m_myData.m_myData != null)
						{
							UITip uITip = UIManager.Instance.ShowUI<UITip>();
							NPCData nPCData = (NPCData)m_myData.m_myData;
							Dictionary<int, GItemData> dicItemDataAll = Singleton<GDataManager>.Instance.dicItemDataAll;
							if (dicItemDataAll.ContainsKey(myIData.itemId))
							{
								GItemData gItemData = dicItemDataAll[myIData.itemId];
								string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("key4");
								string textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey("key5");
								uITip.ShowTip(textByKey, string.Format(textByKey2, nPCData.name, gItemData.道具名), delegate
								{
									EventSystem.Fire(EventName.OnUpdateScrollViewIndex, m_myData.sellIndex);
									Singleton<PlayerDataManager>.Instance.UseItem(myIData, null, null, (NPCData)m_myData.m_myData);
								}, null);
							}
						}
						else
						{
							EventSystem.Fire(EventName.OnUpdateScrollViewIndex, m_myData.sellIndex);
							Singleton<PlayerDataManager>.Instance.UseItem(myIData, null, null, (NPCData)m_myData.m_myData);
							UIManager.Instance.ClosePopWin("TipShowWinNew");
						}
					}
					else if (m_myData.m_itemStyle == 3 || m_myData.m_itemStyle == 2)
					{
						UIManager.Instance.CloseUI<TipShowWinNewPanel>(destroy: true);
						EventSystem.Fire(EventName.OnUpdateScrollViewIndex, m_myData.sellIndex);
						Singleton<PlayerDataManager>.Instance.UseItemFood(myIData, 1, m_myData.m_xingliangItem.GetComponent<UIXingLiangItem>(), (NPCData)m_myData.m_myData);
					}
					else
					{
						EventSystem.Fire(EventName.OnUpdateScrollViewIndex, m_myData.sellIndex);
						Singleton<PlayerDataManager>.Instance.UseItemOther(myIData, delegate
						{
							UIManager.Instance.CloseUI<TipShowWinNewPanel>(destroy: true);
						}, m_myData.m_xingliangItem, (NPCData)m_myData.m_myData);
					}
				}
			}
		});
		btn_Discard.onClick.AddListener(delegate
		{
			if (m_myData != null)
			{
				switch (m_myData.m_itemStyle)
				{
				case 1:
					UIManager.Instance.ShowUI<UITip>().ShowTip("提示", $"是否将{eData.道具名}丢弃?", delegate
					{
						if (m_myData.isDepot)
						{
							Singleton<GDataManager>.Instance.playerData.RemoveDepotItem(myEData);
							if (m_myData.isDepotXl)
							{
								EventSystem.Fire(EventName.OnUpdateScrollViewIndex, m_myData.sellIndex);
								EventSystem.Fire(EventName.OnRefreshDepotXlData);
							}
							else
							{
								EventSystem.Fire(EventName.OnUpDateDepotViewIndex, m_myData.sellIndex);
								EventSystem.Fire(EventName.RefreshDepotData);
							}
						}
						else
						{
							Singleton<GDataManager>.Instance.playerData.RemoveItemNew(myEData);
							EventSystem.Fire(EventName.OnUpdateScrollViewIndex, m_myData.sellIndex);
							EventSystem.Fire(EventName.UpdateBagItem);
						}
					}, null);
					break;
				case 2:
				case 3:
				case 4:
				case 5:
				case 6:
				case 7:
				case 8:
					UIManager.Instance.ShowUI<UITip>().ShowTip("提示", $"是否将{iData.道具名}丢弃?", delegate
					{
						if (m_myData.isDepot)
						{
							Singleton<GDataManager>.Instance.playerData.RemoveDepotItem(myIData, myIData.count);
							if (m_myData.isDepotXl)
							{
								EventSystem.Fire(EventName.OnUpdateScrollViewIndex, m_myData.sellIndex);
								EventSystem.Fire(EventName.OnRefreshDepotXlData);
							}
							else
							{
								EventSystem.Fire(EventName.OnUpDateDepotViewIndex, m_myData.sellIndex);
								EventSystem.Fire(EventName.RefreshDepotData);
							}
						}
						else
						{
							Singleton<GDataManager>.Instance.playerData.RemoveItemNew(myIData, myIData.count);
							EventSystem.Fire(EventName.OnUpdateScrollViewIndex, m_myData.sellIndex);
							EventSystem.Fire(EventName.UpdateBagItem);
						}
					}, null);
					break;
				}
			}
		});
		btn_Discompose.onClick.AddListener(delegate
		{
		});
		btn_Lock.onClick.AddListener(delegate
		{
			if (myEData != null)
			{
				myEData.IsLock = !myEData.IsLock;
				RefreshBtnLock();
				m_myData.m_xingliangItem.GetComponent<UIXingLiangItem>().RefreshLock();
			}
		});
	}

	public void SetUiData(TipsShowContect data)
	{
		m_myData = data;
		go_Name2.SetActive(value: false);
		go_quality.SetActive(value: false);
		go_type.SetActive(value: false);
		go_jingjie.SetActive(value: false);
		go_learn.SetActive(value: false);
		panel_BaseDes.SetActive(value: false);
		panel_Attribute.SetActive(value: false);
		panel_Des.SetActive(value: false);
		panel_Des.SetActive(value: false);
		panel_zbOp.SetActive(value: false);
		btn_Use.gameObject.SetActive(value: false);
		btn_Unload.gameObject.SetActive(value: false);
		btn_Discard.gameObject.SetActive(value: false);
		btn_Discompose.gameObject.SetActive(value: false);
		btn_Lock.gameObject.SetActive(value: false);
		if (data.m_itemStyle == 1)
		{
			eData = Singleton<GDataManager>.Instance.GetGEquipData(data.m_itemId);
			myEData = data.m_myEquipData;
			Singleton<GDataManager>.Instance.LoadIcon(img_icon, eData.icon);
			if (myEData != null)
			{
				txt_Name.text = Utility.Text.Format("<color=#{1}>{0}</color>", eData.道具名 + Singleton<GDataManager>.Instance.GetWqHouZhui(myEData, eData.等级限制), Singleton<GDataManager>.Instance.GetQualityColorDataById(myEData.quality).color);
				img_quality.sprite = qualityImgs[myEData.quality];
				txt_quality.text = GItemData.GetQualityDes(myEData.quality);
			}
			else
			{
				txt_Name.text = Utility.Text.Format("<color=#{1}>{0}</color>", eData.道具名, Singleton<GDataManager>.Instance.GetQualityColorDataById(eData.品质).color);
				img_quality.sprite = qualityImgs[eData.品质];
				txt_quality.text = GItemData.GetQualityDes(eData.品质);
			}
		}
		else
		{
			iData = Singleton<GDataManager>.Instance.GetGItemDataById(data.m_itemId);
			if (iData == null)
			{
				UIManager.Instance.CloseUI<TipShowWinNewPanel>(destroy: true);
				return;
			}
			myIData = data.m_myItemData;
			txt_Name.text = iData.GetName();
			if (data.m_itemId == 1001)
			{
				Singleton<GDataManager>.Instance.LoadIcon(img_icon, "item/1001");
			}
			else if (data.m_itemId == 1002)
			{
				Singleton<GDataManager>.Instance.LoadIcon(img_icon, "item/silver");
			}
			else
			{
				Singleton<GDataManager>.Instance.LoadIcon(img_icon, iData.icon);
			}
			img_quality.sprite = qualityImgs[iData.品质];
			img_quality.gameObject.SetActive(iData.品质 != 0);
			txt_quality.text = iData.GetQualityDes();
		}
		switch ((ItemStyle)data.m_itemStyle)
		{
		case ItemStyle.Item_Sw:
			go_quality.SetActive(value: true);
			go_type.SetActive(value: true);
			if (WordManager.Singleton.Open)
			{
				txt_type.text = iData.GetItemType().ToString().Replace("其他", "Other")
					.Replace("未知", "UnKnown");
			}
			else
			{
				txt_type.text = iData.GetItemType().ToString();
			}
			panel_BaseDes.SetActive(value: true);
			txt_BaseDesTittle.text = (WordManager.Singleton.Open ? "Effect" : "【食用效果】");
			SetItemUse(iData);
			panel_Des.SetActive(!string.IsNullOrEmpty(iData.text));
			txt_Des.text = iData.text;
			panel_zbOp.SetActive(value: true);
			if (data.m_isDepotUse)
			{
				btn_Use.gameObject.SetActive(iData.banDepot == 0);
				if (WordManager.Singleton.Open)
				{
					txt_Use.text = (data.isDepot ? "Get" : "Set");
				}
				else
				{
					txt_Use.text = (data.isDepot ? "取出" : "存储");
				}
			}
			else
			{
				btn_Use.gameObject.SetActive(value: true);
				txt_Use.text = iData.按钮文本;
			}
			btn_Discard.gameObject.SetActive(iData.可丢弃);
			go_jingjie.SetActive(value: true);
			if (WordManager.Singleton.Open)
			{
				txt_jingjie.text = "None";
			}
			else
			{
				txt_jingjie.text = "无";
			}
			break;
		case ItemStyle.Item_Yp:
			go_quality.SetActive(value: true);
			go_type.SetActive(value: true);
			txt_type.text = iData.GetItemType().ToString().Replace("其他", "Other")
				.Replace("未知", "UnKnown")
				.Replace("药品", "Drug");
			go_jingjie.SetActive(value: true);
			SetJingjieText(iData.GetUseLimit(), isEquip: false);
			txt_BaseDesTittle.text = (WordManager.Singleton.Open ? "Effect" : "【服用效果】");
			SetItemUse(iData);
			panel_Des.SetActive(!string.IsNullOrEmpty(iData.text));
			txt_Des.text = iData.text;
			panel_zbOp.SetActive(value: true);
			if (data.m_isDepotUse)
			{
				btn_Use.gameObject.SetActive(iData.banDepot == 0);
			}
			else
			{
				btn_Use.gameObject.SetActive(iData.使用条件.Equals(99.ToString()));
				txt_Use.text = iData.按钮文本;
			}
			if (data.m_isDepotUse)
			{
				if (!WordManager.Singleton.Open)
				{
					txt_Use.text = (data.isDepot ? "Get" : "Set");
				}
				else
				{
					txt_Use.text = (data.isDepot ? "取出" : "存储");
				}
			}
			btn_Discard.gameObject.SetActive(iData.可丢弃);
			break;
		case ItemStyle.Item_Mj:
			go_quality.SetActive(value: true);
			go_type.SetActive(value: true);
			if (!WordManager.Singleton.Open)
			{
				txt_type.text = iData.类型 + "·" + iData.附属名;
			}
			else
			{
				txt_type.text = iData.附属名 ?? "";
			}
			go_learn.SetActive(value: true);
			txt_learn.text = (WordManager.Singleton.Open ? "None" : "无");
			if (iData.类型.Contains("心诀"))
			{
				List<int> list = iData.使用效果.ToIntList(';');
				if (Singleton<GDataManager>.Instance.dicBattleXinJueData.TryGetValue(list[1], out var value) && Singleton<GDataManager>.Instance.dicBattleSkillData.TryGetValue(value.skill, out var value2))
				{
					txt_learn.text = value2.SkillName;
				}
			}
			panel_BaseDes.SetActive(value: true);
			txt_BaseDesTittle.text = (WordManager.Singleton.Open ? "Content" : "【所载内容】");
			SetItemUse(iData, myIData);
			panel_Des.SetActive(!string.IsNullOrEmpty(iData.text));
			txt_Des.text = iData.text;
			panel_zbOp.SetActive(value: true);
			if (data.m_isDepotUse)
			{
				btn_Use.gameObject.SetActive(iData.banDepot == 0);
				if (!WordManager.Singleton.Open)
				{
					txt_Use.text = (data.isDepot ? "取出" : "存储");
				}
				else
				{
					txt_Use.text = (data.isDepot ? "Get" : "Set");
				}
			}
			else
			{
				btn_Use.gameObject.SetActive(Singleton<PlayerDataManager>.Instance.CanUseMiji(myIData, (NPCData)data.m_myData));
				txt_Use.text = iData.按钮文本;
			}
			btn_Discard.gameObject.SetActive(iData.可丢弃);
			break;
		case ItemStyle.Item_Zb:
			go_quality.SetActive(value: true);
			go_type.SetActive(value: true);
			go_jingjie.SetActive(value: true);
			txt_type.text = (WordManager.Singleton.Open ? eData.GetEquipType().ToString().Replace("项链", "Necklace")
				.Replace("戒指", "Ring")
				.Replace("武器", "Weapon")
				.Replace("护甲", "Armor")
				.Replace("护臂", "Bracers")
				.Replace("护腰", "Waistguard")
				.Replace("坠饰", "Pendant")
				.Replace("护腿", "Legguards")
				.Replace("手镯", "Bracelet")
				.Replace("时装", "Costume")
				.Replace("未知", "Unknown")
				.Replace("未知2", "Unknown II") : eData.GetEquipType().ToString());
			if (eData.GetEquipType() == GProject.EquipType.武器 && !WordManager.Singleton.Open)
			{
				Text text = txt_type;
				text.text = text.text + "(" + eData.武器类型 + ")";
			}
			SetJingjieText(eData.等级限制, isEquip: true);
			panel_BaseDes.SetActive(value: true);
			txt_BaseDesTittle.text = (WordManager.Singleton.Open ? "【Attribute】" : "【基础属性】");
			SetMainProperty(eData, (myEData != null) ? myEData.addAtributeZhu : null);
			panel_Attribute.SetActive(value: true);
			if (myEData != null)
			{
				SetExtraProperty(myEData);
			}
			panel_Des.SetActive(!string.IsNullOrEmpty(eData.text));
			txt_Des.text = eData.text;
			panel_zbOp.SetActive(value: true);
			if (data.isEquiped)
			{
				btn_Discard.gameObject.SetActive(value: false);
				btn_Unload.gameObject.SetActive(value: true);
			}
			else
			{
				if (data.m_isDepotUse)
				{
					btn_Use.gameObject.SetActive(eData.banDepot == 0);
					txt_Use.text = (data.isDepot ? "取出" : "存储");
				}
				else
				{
					btn_Use.gameObject.SetActive(value: true);
					txt_Use.text = eData.按钮文本;
				}
				btn_Discard.gameObject.SetActive(eData.可丢弃);
			}
			if (myEData != null && !data.isEquiped)
			{
				RefreshBtnLock();
				btn_Lock.gameObject.SetActive(value: true);
			}
			break;
		case ItemStyle.Item_Cl:
			go_quality.SetActive(value: true);
			go_type.SetActive(value: true);
			txt_type.text = iData.GetItemType().ToString();
			panel_Des.SetActive(!string.IsNullOrEmpty(iData.text));
			txt_Des.text = iData.text;
			panel_zbOp.SetActive(iData.可丢弃);
			btn_Discard.gameObject.SetActive(iData.可丢弃);
			go_jingjie.SetActive(value: true);
			if (!WordManager.Singleton.Open)
			{
				txt_jingjie.text = "无";
			}
			else
			{
				txt_jingjie.text = "None";
			}
			if (data.m_isDepotUse)
			{
				btn_Use.gameObject.SetActive(iData.banDepot == 0);
				if (!WordManager.Singleton.Open)
				{
					txt_Use.text = (data.isDepot ? "取出" : "存储");
				}
				else
				{
					txt_Use.text = (data.isDepot ? "Get" : "Set");
				}
			}
			else
			{
				btn_Use.gameObject.SetActive(value: false);
			}
			break;
		case ItemStyle.ITem_Yn:
			go_quality.SetActive(value: true);
			go_type.SetActive(value: true);
			txt_type.text = iData.GetItemType().ToString();
			panel_Des.SetActive(!string.IsNullOrEmpty(iData.text));
			txt_Des.text = iData.text;
			panel_zbOp.SetActive(value: true);
			if (data.m_isDepotUse)
			{
				btn_Use.gameObject.SetActive(iData.banDepot == 0);
				if (!WordManager.Singleton.Open)
				{
					txt_Use.text = (data.isDepot ? "取出" : "存储");
				}
				else
				{
					txt_Use.text = (data.isDepot ? "Get" : "Set");
				}
			}
			else
			{
				btn_Use.gameObject.SetActive(value: true);
				txt_Use.text = iData.按钮文本;
			}
			btn_Discard.gameObject.SetActive(iData.可丢弃);
			go_jingjie.SetActive(value: true);
			if (!WordManager.Singleton.Open)
			{
				txt_jingjie.text = "无";
			}
			else
			{
				txt_jingjie.text = "None";
			}
			break;
		default:
			go_quality.SetActive(value: true);
			go_type.SetActive(value: true);
			txt_type.text = iData.GetItemType().ToString();
			panel_Des.SetActive(!string.IsNullOrEmpty(iData.text));
			txt_Des.text = iData.text;
			panel_zbOp.SetActive(iData.可丢弃 || ShowOtherUseBtn(iData));
			if (data.m_isDepotUse)
			{
				btn_Use.gameObject.SetActive(iData.banDepot == 0);
				if (!WordManager.Singleton.Open)
				{
					txt_Use.text = (data.isDepot ? "取出" : "存储");
				}
				else
				{
					txt_Use.text = (data.isDepot ? "Get" : "Set");
				}
			}
			else
			{
				btn_Use.gameObject.SetActive(ShowOtherUseBtn(iData));
				NPCData nPCData = (NPCData)m_myData.m_myData;
				if (nPCData != null && nPCData.AgeState != NpcAgeState.Adult)
				{
					btn_Use.gameObject.SetActive(value: false);
				}
				txt_Use.text = iData.按钮文本;
			}
			btn_Discard.gameObject.SetActive(iData.可丢弃);
			go_jingjie.SetActive(value: true);
			if (!WordManager.Singleton.Open)
			{
				txt_jingjie.text = "无";
			}
			else
			{
				txt_jingjie.text = "None";
			}
			break;
		}
		if (data.m_source != ETipsOpenSource.MyBag || !data.m_isXingLiang)
		{
			panel_zbOp.SetActive(value: false);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(base.transform.GetComponent<RectTransform>());
	}

	private bool ShowOtherUseBtn(GItemData iData)
	{
		if (string.IsNullOrEmpty(iData.按钮文本) || iData.按钮文本 == "0")
		{
			return false;
		}
		return true;
	}

	private string GetQualityDes(int quality, string qualityTitle)
	{
		return Utility.Text.Format("<color=#{0}>{1}</color>", Singleton<GDataManager>.Instance.GetQualityColorDataById(quality).color, qualityTitle);
	}

	private void SetJingjieText(int jingjie, bool isEquip)
	{
		AttributeData jingjieData = Singleton<UIRoleAttributeDataManager>.Instance.GetJingjieData(jingjie);
		NPCData nPCData = (NPCData)m_myData.m_myData;
		int num = ((!isEquip) ? ((m_myData.m_myData == null) ? Singleton<GDataManager>.Instance.playerData.attribute : nPCData.attribute) : FunTool.GetAttributeOnUpEquip(nPCData));
		if (jingjie > num)
		{
			txt_jingjie.color = Color.red;
		}
		else
		{
			txt_jingjie.color = Color.black;
		}
		if (jingjieData != null)
		{
			txt_jingjie.text = jingjieData.name;
		}
	}

	private void SetItemUse(GItemData iData, MyItemData myIData = null)
	{
		List<(string, string)> list = iData.GetItemUseDes(myIData, (NPCData)m_myData.m_myData);
		if (list != null && list.Count > 0)
		{
			trans_Base.SimplePool(list.Count, delegate(Transform item, int index)
			{
				item.FindChildByName("txt_Title").GetComponent<Text>().text = list[index].Item1;
				item.FindChildByName("txt_Content").GetComponent<Text>().text = list[index].Item2;
			});
		}
	}

	private void SetMainProperty(GEquipData eData, Dictionary<QuipAttributeBaseDataType, int> addAtributeZhu)
	{
		List<(string, string)> list = eData.GetMainProperty(addAtributeZhu);
		if (list != null && list.Count > 0)
		{
			trans_Base.SimplePool(list.Count, delegate(Transform item, int index)
			{
				Text component = item.FindChildByName("txt_Title").GetComponent<Text>();
				string item2 = list[index].Item1;
				component.text = item2.TranslateAttribute();
				item.FindChildByName("txt_Content").GetComponent<Text>().text = list[index].Item2;
			});
		}
	}

	private void SetExtraProperty(MyEuipData myEData)
	{
		List<(string, string)> list = myEData.GetExtraProperty();
		if (list != null && list.Count > 0)
		{
			trans_Attribute.SimplePool(list.Count, delegate(Transform item, int index)
			{
				item.FindChildByName("txt_Title").GetComponent<Text>().text = list[index].Item1.TranslateAttribute();
				item.FindChildByName("txt_Content").GetComponent<Text>().text = list[index].Item2;
			});
		}
	}

	private void RefreshBtnLock()
	{
		Text componentInChildren = btn_Lock.GetComponentInChildren<Text>();
		if (myEData.IsLock)
		{
			componentInChildren.text = Singleton<LanguageManager>.Instance.GetTextByKey("Unlock");
		}
		else
		{
			componentInChildren.text = Singleton<LanguageManager>.Instance.GetTextByKey("Lock");
		}
		btn_Discard.gameObject.SetActive(!myEData.IsLock);
	}
}
