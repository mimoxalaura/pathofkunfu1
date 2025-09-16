using System;
using System.Collections.Generic;
using Gamepad;
using Gamepad.Selectable;
using GProject;
using IEvent;
using PolyAndCode.UI;
using Rewired;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UIXingLiangItem : ViewMonoBehaviour, ICell
{
	[SerializeField]
	[BindField("Image")]
	private Image m_icon;

	[SerializeField]
	[BindField("ObjEquip")]
	private GameObject m_equip;

	[SerializeField]
	[BindField("ObjEquip/TextColor")]
	private Text m_itemText;

	[SerializeField]
	[BindField("TextTitle")]
	private Text m_text;

	[SerializeField]
	[BindField("Num")]
	private Text m_num;

	[SerializeField]
	[BindField("Button")]
	private Button m_button;

	[SerializeField]
	[BindField("img_Quality")]
	private Image img_Quality;

	[SerializeField]
	[BindField("go_New")]
	private GameObject go_New;

	[SerializeField]
	[BindField("UIBagItemEffect")]
	private GameObject uiBagItemEffect;

	[SerializeField]
	private Sprite[] qualitySprites;

	[SerializeField]
	public XLItemUse xlItemUse;

	[SerializeField]
	[BindField("go_Lock")]
	private GameObject go_Lock;

	[SerializeField]
	[BindField("GoFinish")]
	private GameObject goFinish;

	private ETipsOpenSource m_tipSource;

	public int itemId;

	public int m_itemStyle;

	public object data;

	private NPCData mNpcData;

	private int sellIndex = -1;

	public bool isDepotUse
	{
		get
		{
			if (xlItemUse != XLItemUse.UI_DepotXingLiang)
			{
				return xlItemUse == XLItemUse.UI_Depot;
			}
			return true;
		}
	}

	public bool isDepot => xlItemUse == XLItemUse.UI_Depot;

	public int SetSellIndex
	{
		get
		{
			return sellIndex;
		}
		set
		{
			sellIndex = value;
		}
	}

	private void Start()
	{
		EventSystem.Bind(EventName.UpdateItemNewTag, UpdateNewTag);
		ButtonExtension.Get(m_button).AddEnter(OnPointEnter);
	}

	private void OnDestroy()
	{
		EventSystem.UnBind(EventName.UpdateItemNewTag, UpdateNewTag);
		ButtonExtension.Get(m_button).RemoveEnter(OnPointEnter);
	}

	private void OnPointEnter()
	{
		if (mNpcData == null)
		{
			string itemGuid = ((m_itemStyle != 1) ? ((MyItemData)data)._guid : ((MyEuipData)data).guid);
			Singleton<PlayerDataManager>.Instance.RemoveItemRed(itemGuid);
			UpdateNewTag();
		}
	}

	public void SetUiData<T>(T item, int itemStyle, bool _isXingLiang = false, ETipsOpenSource source = ETipsOpenSource.None, int myLv = 0, NPCData npcData = null, bool isUse = true, Action onClick = null, bool isDepotXl = false)
	{
		this.data = item;
		m_tipSource = source;
		m_itemStyle = itemStyle;
		m_icon.enabled = true;
		mNpcData = npcData;
		bool flag = _isXingLiang;
		if (m_equip != null)
		{
			m_equip.SetActive(value: false);
		}
		if ((bool)go_New)
		{
			go_New.SetActive(value: false);
		}
		if ((bool)go_Lock)
		{
			RefreshLock();
		}
		if ((bool)goFinish)
		{
			goFinish.SetActive(value: false);
		}
		ItemDrag component = m_button.GetComponent<ItemDrag>();
		if (!component.enabled)
		{
			component.enabled = true;
		}
		if (isDepotUse)
		{
			component.canDrag = itemStyle != 7;
		}
		else
		{
			component.canDrag = itemStyle == 2;
		}
		Controller controller = MonoSingleton<GameInputManager>.Instance.Controller;
		SubmitBySelectable componentInChildren = GetComponentInChildren<SubmitBySelectable>();
		if (componentInChildren != null)
		{
			componentInChildren.ChageItemRed = UpdateNewTag;
		}
		switch (itemStyle)
		{
		case 1:
		{
			MyEuipData data = item as MyEuipData;
			GEquipData data_zb = null;
			if (data != null)
			{
				MyEuipData myEuipData = data;
				if (myEuipData.guid == null)
				{
					string text = (myEuipData.guid = MyEuipData.GetNewGuid());
				}
				data_zb = Singleton<GDataManager>.Instance.GetGEquipData(data.quipId);
			}
			else
			{
				GEquipData gEquipData = item as GEquipData;
				itemId = gEquipData.id;
				m_text.text = gEquipData.道具名;
				Singleton<GDataManager>.Instance.LoadIcon(m_icon, gEquipData.icon);
				int num2 = Mathf.Clamp(gEquipData.品质 - 1, 0, 6);
				if ((bool)img_Quality)
				{
					img_Quality.gameObject.SetActive(value: true);
					img_Quality.sprite = qualitySprites[num2];
				}
				m_num.text = "1";
				TipsShowContect tipsShowContect2 = new TipsShowContect();
				tipsShowContect2.m_itemStyle = itemStyle;
				tipsShowContect2.m_itemId = gEquipData.id;
				tipsShowContect2.m_myItemData = null;
				tipsShowContect2.m_xingliangItem = base.gameObject;
				tipsShowContect2.m_source = m_tipSource;
				tipsShowContect2.m_isXingLiang = flag;
				tipsShowContect2.m_myData = npcData;
				tipsShowContect2.m_isDepotUse = isDepotUse;
				tipsShowContect2.isDepot = isDepot;
				tipsShowContect2.sellIndex = sellIndex;
				tipsShowContect2.isDepotXl = isDepotXl;
				if (tipsShowContect2 != null)
				{
					tipsShowContect2.m_itemId = gEquipData.id;
					tipsShowContect2.m_title += gEquipData.道具名;
					tipsShowContect2.m_content += gEquipData.text;
					tipsShowContect2.m_content += "\n";
					tipsShowContect2.m_content1Color = Singleton<UIRoleAttributeDataManager>.Instance.GetItemColor(gEquipData.品质);
					m_button.GetComponent<CommonTips>().SetUiData(tipsShowContect2);
				}
			}
			if (data_zb != null)
			{
				itemId = data_zb.id;
				m_text.text = data_zb.道具名;
				Transform transform2 = base.transform.FindChildByName("noLv");
				if ((bool)transform2)
				{
					transform2.gameObject.SetActive(myLv != 0 && myLv < data_zb.等级限制 && (bool)transform2);
				}
				Singleton<GDataManager>.Instance.LoadIcon(m_icon, data_zb.icon);
				int num3 = Mathf.Clamp(data.quality - 1, 0, 6);
				if ((bool)img_Quality)
				{
					img_Quality.gameObject.SetActive(value: true);
					img_Quality.sprite = qualitySprites[num3];
				}
				m_num.text = "1";
				TipsShowContect tips = new TipsShowContect();
				tips.m_itemStyle = itemStyle;
				tips.m_itemId = data.quipId;
				tips.m_myEquipData = data;
				tips.m_xingliangItem = base.gameObject;
				tips.m_source = m_tipSource;
				tips.m_isXingLiang = flag;
				tips.m_myData = npcData;
				tips.m_isDepotUse = isDepotUse;
				tips.sellIndex = sellIndex;
				tips.isDepotXl = isDepotXl;
				tips.isDepot = isDepot;
				if (tips != null)
				{
					tips.m_isZb = true;
					string text2 = "";
					if (data.addAtributeZhu != null && data.addAtributeZhu.Count >= 1)
					{
						foreach (QuipAttributeBaseDataType key in data.addAtributeZhu.Keys)
						{
							string text3 = "";
							switch (key)
							{
							case QuipAttributeBaseDataType.内劲增长:
							case QuipAttributeBaseDataType.吸血:
							case QuipAttributeBaseDataType.反伤:
								text3 = ((!WordManager.Singleton.Open) ? (ListExtend.GetEnumName<QuipAttributeBaseDataType>((int)key) + "+" + data.addAtributeZhu[key] + "%\n") : (ListExtend.GetEnumName<QuipAttributeBaseDataType>((int)key) + "+" + data.addAtributeZhu[key] + "%\n"));
								break;
							case QuipAttributeBaseDataType.暴击:
							case QuipAttributeBaseDataType.免暴:
								text3 = ListExtend.GetEnumName<QuipAttributeBaseDataType>((int)key) + "+" + ((float)data.addAtributeZhu[key] * 0.01f).ToString("N2") + "%\n";
								break;
							default:
								text3 = ListExtend.GetEnumName<QuipAttributeBaseDataType>((int)key) + "+" + data.addAtributeZhu[key] + "\n";
								break;
							}
							text2 += text3;
						}
					}
					string text4 = "";
					if (data.addAtributeFu != null && data.addAtributeFu.Count >= 1 && data.addAtributeFuShow != null)
					{
						foreach (QuipAttributeBaseDataType key2 in data.addAtributeFu.Keys)
						{
							string[] array = data.addAtributeFuShow[key2].Split(";");
							for (int num4 = 0; num4 < array.Length; num4++)
							{
								string text5 = "";
								switch (key2)
								{
								case QuipAttributeBaseDataType.内劲增长:
								case QuipAttributeBaseDataType.吸血:
								case QuipAttributeBaseDataType.反伤:
									text5 = ListExtend.GetEnumName<QuipAttributeBaseDataType>((int)key2) + "+" + array[num4] + "%\n";
									break;
								case QuipAttributeBaseDataType.暴击:
								case QuipAttributeBaseDataType.免暴:
									text5 = ListExtend.GetEnumName<QuipAttributeBaseDataType>((int)key2) + "+" + ((float)int.Parse(array[num4]) * 0.01f).ToString("N2") + "%\n";
									break;
								default:
									text5 = ListExtend.GetEnumName<QuipAttributeBaseDataType>((int)key2) + "+" + array[num4] + "\n";
									break;
								}
								text4 += text5;
							}
						}
					}
					tips.m_content += "\n";
					tips.m_content += $"{data_zb.道具名}\n\n";
					tips.m_content1Color = Singleton<UIRoleAttributeDataManager>.Instance.GetItemColor(data.quality);
					TipsShowContect tipsShowContect3 = tips;
					tipsShowContect3.m_content1 = tipsShowContect3.m_content1 + "装备位置: " + data_zb.类别 + "\n\n";
					tips.m_content1 += "主属性:";
					string text6 = text2.TranslateAttribute();
					tips.m_content2 += text6;
					tips.m_content1Color2 = new Color(0f, 255f, 0f, 255f);
					tips.m_content2 += "\n";
					if (!string.IsNullOrEmpty(text4))
					{
						tips.m_content3 += (WordManager.Singleton.Open ? "Add Att" : "附加属性:");
						tips.m_content4 += text4;
						tips.m_content1Color4 = new Color(0f, 255f, 0f, 255f);
						tips.m_content4 += "\n";
					}
					tips.m_content5 += data_zb.text;
					tips.m_content5 += "\n";
					tips.m_content5 += "\n";
					AttributeData jingjieData = Singleton<UIRoleAttributeDataManager>.Instance.GetJingjieData(data_zb.等级限制);
					if (jingjieData != null)
					{
						tips.m_content5 += $"境界要求:{jingjieData.name}";
					}
					tips.m_content5 += "\n";
					tips.m_content5 += "\n";
					tips.m_content5 += "\n";
					m_button.GetComponent<CommonTips>().SetUiData(tips);
				}
				Action action = delegate
				{
					if (isDepotUse)
					{
						OnDepot(data_zb, data, onClick, isDepotXl);
					}
					else if (isUse && (npcData == null || npcData.IsOnPlayerTeam()))
					{
						if (data_zb.GetEquipType() == GProject.EquipType.武器 && !Singleton<PlayerDataManager>.Instance.CheckLearnQingjiByWeapon((WeaponTypeSmall)data_zb.GetWeaponId(), (NPCData)tips.m_myData) && Singleton<GDataManager>.Instance.playerData.GuideEquipWeapon && Singleton<GDataManager>.Instance.playerData.GuideEquipWuxue)
						{
							UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Can not do it" : "需学习武器对应的江湖散学，方可装配此武器。", 0L);
						}
						else
						{
							_ = Singleton<GDataManager>.Instance.playerData;
							if (FunTool.GetAttributeOnUpEquip(npcData) < data_zb.等级限制)
							{
								UIManager.Instance.ShowGetItemAddToList(null, "穿戴此装备需要境界：" + Singleton<UIRoleAttributeDataManager>.Instance.GetAttributeName(data_zb.等级限制), 0L);
							}
							else
							{
								onClick?.Invoke();
								EventSystem.Fire(EventName.OnUpEuipData, data.guid);
								if (data_zb.GetEquipType() == GProject.EquipType.武器)
								{
									EventSystem.Fire(EventName.PlaySound, "12010");
								}
								else
								{
									EventSystem.Fire(EventName.PlaySound, "12011");
								}
							}
						}
					}
				};
				if (flag)
				{
					DoubleClick orAddComponent = m_button.gameObject.GetOrAddComponent<DoubleClick>();
					if (controller != null)
					{
						orAddComponent.SetAction(action);
					}
					m_button.onClick.RemoveAllListeners();
					m_button.onClick.AddListener(orAddComponent.OnSubmit);
				}
			}
			else if (data != null)
			{
				UIManager.Instance.ShowGetItemAddToList(null, $"物品表中不存在 id:{data.quipId}", 0L);
			}
			break;
		}
		case 2:
		case 3:
		case 4:
		case 5:
		case 6:
		case 7:
		case 8:
		{
			MyItemData data_other = item as MyItemData;
			GItemData itemData = Singleton<GDataManager>.Instance.GetGItemDataById(data_other.itemId);
			_ = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
			_ = Singleton<GDataManager>.Instance.playerData;
			if (itemData == null)
			{
				break;
			}
			MyItemData myItemData = data_other;
			if (myItemData._guid == null)
			{
				string text = (myItemData._guid = MyItemData.GetItemGuid());
			}
			itemId = data_other.itemId;
			m_text.text = itemData.道具名;
			Transform transform = base.transform.FindChildByName("noLv");
			if ((bool)transform)
			{
				if (myLv != 0 && !string.IsNullOrEmpty(itemData.使用限制) && myLv < itemData.GetUseLimit())
				{
					transform.gameObject.SetActive(value: true);
				}
				else
				{
					transform.gameObject.SetActive(value: false);
				}
			}
			Singleton<GDataManager>.Instance.LoadIcon(m_icon, itemData.icon);
			int num = Mathf.Clamp(itemData.品质 - 1, 0, 6);
			if ((bool)img_Quality)
			{
				img_Quality.gameObject.SetActive(value: true);
				img_Quality.sprite = qualitySprites[num];
			}
			m_num.text = data_other.count.ToString();
			TipsShowContect tipsShowContect = new TipsShowContect();
			tipsShowContect.m_itemStyle = itemStyle;
			tipsShowContect.m_itemId = itemData.id;
			tipsShowContect.m_myItemData = data_other;
			tipsShowContect.m_xingliangItem = base.gameObject;
			tipsShowContect.m_source = m_tipSource;
			tipsShowContect.m_isXingLiang = flag;
			tipsShowContect.kidnapInfo = data_other.kidnapInfo;
			tipsShowContect.m_myData = npcData;
			tipsShowContect.m_isDepotUse = isDepotUse;
			tipsShowContect.isDepot = isDepot;
			tipsShowContect.sellIndex = sellIndex;
			tipsShowContect.isDepotXl = isDepotXl;
			if (tipsShowContect != null)
			{
				tipsShowContect.m_itemId = data_other.itemId;
				tipsShowContect.m_title += itemData.道具名;
				tipsShowContect.m_content += itemData.text;
				tipsShowContect.m_content += "\n";
				tipsShowContect.m_content1Color = Singleton<UIRoleAttributeDataManager>.Instance.GetItemColor(itemData.quality);
				m_button.GetComponent<CommonTips>().SetUiData(tipsShowContect);
			}
			if (m_itemText != null)
			{
				m_itemText.text = "点击" + itemData.按钮文本;
			}
			if (flag && itemStyle == 5 && itemData.类型.Contains("心诀") && (bool)goFinish)
			{
				goFinish.SetActive(!Singleton<PlayerDataManager>.Instance.CanUseMiji(data_other, npcData));
			}
			if (flag && itemStyle == 4 && (bool)goFinish)
			{
				goFinish.SetActive(Singleton<PlayerDataManager>.Instance.CanUseYn(data_other));
			}
			if (isDepotUse && (itemStyle == 6 || itemStyle == 8 || itemStyle == 7))
			{
				m_button.onClick.RemoveAllListeners();
				m_button.onClick.AddListener(delegate
				{
					OnDepot(itemData, data_other, onClick, isDepotXl);
				});
			}
			if ((itemStyle == 5 || itemStyle == 4) && flag)
			{
				m_button.onClick.RemoveAllListeners();
				m_button.onClick.AddListener(delegate
				{
					if (!Singleton<GDataManager>.Instance.playerData.GuideEquipWeapon && !Singleton<GDataManager>.Instance.playerData.GuideEquipWuxue)
					{
						UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("ItemUseTipTxt"), 0L);
					}
					else if (isDepotUse)
					{
						OnDepot(itemData, data_other, onClick, isDepotXl);
					}
					else if (!goFinish.activeInHierarchy)
					{
						if (controller.type == ControllerType.Joystick)
						{
							List<int> list = itemData.使用效果.ToIntList(';');
							string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("SanCaiBookTxtTag");
							if (data_other.itemConf.类型 == null || (!textByKey.Contains(data_other.itemConf.类型) && list[0] != 3))
							{
								if (npcData == null)
								{
									onClick?.Invoke();
									Singleton<PlayerDataManager>.Instance.UseItem(data_other);
								}
								else
								{
									UITip uITip = UIManager.Instance.ShowUI<UITip>();
									Dictionary<int, GItemData> dicItemDataAll = Singleton<GDataManager>.Instance.dicItemDataAll;
									if (dicItemDataAll.ContainsKey(data_other.itemId))
									{
										GItemData gItemData = dicItemDataAll[data_other.itemId];
										string textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey("key4");
										string textByKey3 = Singleton<LanguageManager>.Instance.GetTextByKey("key5");
										uITip.ShowTip(textByKey2, string.Format(textByKey3, npcData.name, gItemData.道具名), delegate
										{
											onClick?.Invoke();
											Singleton<PlayerDataManager>.Instance.UseItem(data_other, null, null, npcData);
										}, null, hideCancelBtn: false, isUp: false, null, base.gameObject);
									}
								}
							}
						}
						else if (IsEuipObjActive())
						{
							List<int> list2 = itemData.使用效果.ToIntList(';');
							string textByKey4 = Singleton<LanguageManager>.Instance.GetTextByKey("SanCaiBookTxtTag");
							if (data_other.itemConf.类型 == null || (!textByKey4.Contains(data_other.itemConf.类型) && list2[0] != 3))
							{
								if (npcData == null)
								{
									onClick?.Invoke();
									Singleton<PlayerDataManager>.Instance.UseItem(data_other);
								}
								else
								{
									UITip uITip2 = UIManager.Instance.ShowUI<UITip>();
									Dictionary<int, GItemData> dicItemDataAll2 = Singleton<GDataManager>.Instance.dicItemDataAll;
									if (dicItemDataAll2.ContainsKey(data_other.itemId))
									{
										GItemData gItemData2 = dicItemDataAll2[data_other.itemId];
										string textByKey5 = Singleton<LanguageManager>.Instance.GetTextByKey("key4");
										string textByKey6 = Singleton<LanguageManager>.Instance.GetTextByKey("key5");
										uITip2.ShowTip(textByKey5, string.Format(textByKey6, npcData.name, gItemData2.道具名), delegate
										{
											onClick?.Invoke();
											Singleton<PlayerDataManager>.Instance.UseItem(data_other, null, null, npcData);
										}, null, hideCancelBtn: false, isUp: false, null, base.gameObject);
									}
								}
							}
						}
						else
						{
							EventSystem.Fire(EventName.OnXingLiangZbShow, this);
						}
					}
				});
			}
			if (!flag)
			{
				break;
			}
			switch (itemStyle)
			{
			case 3:
				m_button.onClick.RemoveAllListeners();
				m_button.onClick.AddListener(delegate
				{
					if (!Singleton<GDataManager>.Instance.playerData.GuideEquipWeapon && !Singleton<GDataManager>.Instance.playerData.GuideEquipWuxue)
					{
						UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("ItemUseTipTxt"), 0L);
					}
					else if (isDepotUse)
					{
						OnDepot(itemData, data_other, onClick, isDepotXl);
					}
					else if (controller.type == ControllerType.Joystick)
					{
						onClick?.Invoke();
						Singleton<PlayerDataManager>.Instance.UseItemFood(data_other, 1, this, npcData);
					}
					else if (IsEuipObjActive())
					{
						onClick?.Invoke();
						Singleton<PlayerDataManager>.Instance.UseItemFood(data_other, 1, this, npcData);
					}
					else
					{
						EventSystem.Fire(EventName.OnXingLiangZbShow, this);
					}
				});
				break;
			case 8:
				SetQtItemBtnData(itemData, data_other, controller);
				break;
			case 2:
				m_button.onClick.RemoveAllListeners();
				m_button.onClick.AddListener(delegate
				{
					if (isDepotUse)
					{
						OnDepot(itemData, data_other, onClick, isDepotXl);
					}
					else if (controller.type == ControllerType.Joystick)
					{
						UIXingLiang.cvItemObj = base.gameObject;
					}
				});
				break;
			}
			break;
		}
		}
		UpdateNewTag();
	}

	public void OnDropItem()
	{
		if (data == null)
		{
			return;
		}
		UITip uITip = UIManager.Instance.ShowUI<UITip>();
		if (m_itemStyle == 1)
		{
			MyEuipData eData = (MyEuipData)data;
			uITip.ShowTip("提示", "是否将" + eData.itemConf.道具名 + "丢弃?", delegate
			{
				Singleton<GDataManager>.Instance.playerData.RemoveItemNew(eData);
				EventSystem.Fire(EventName.UpdateBagItem);
			}, null, hideCancelBtn: false, isUp: false, null, base.gameObject);
		}
		else
		{
			MyItemData iData = (MyItemData)data;
			uITip.ShowTip("提示", "是否将" + iData.itemConf.道具名 + "丢弃?", delegate
			{
				Singleton<GDataManager>.Instance.playerData.RemoveItemNew(iData, iData.count);
				EventSystem.Fire(EventName.UpdateBagItem);
			}, null, hideCancelBtn: false, isUp: false, null, base.gameObject);
		}
	}

	private void OnDepot(GItemData gItemData, MyItemData myIData, Action onClick = null, bool isDepotXl = false)
	{
		if (!isDepot && gItemData.banDepot == 1)
		{
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("BanDepotTips"), 0L);
			return;
		}
		if (!isDepot && gItemData.GetItemType() == GProject.ItemType.任务)
		{
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("BanDepotTaskItemTips"), 0L);
			return;
		}
		if (isDepot)
		{
			Singleton<GDataManager>.Instance.playerData.RemoveDepotItem(data);
			if (myIData.kidnapInfo == null)
			{
				Singleton<GDataManager>.Instance.playerData.AddItem(myIData.itemId, 1L, 0, showTip: false);
			}
			else
			{
				List<MyItemData> miJiListW = new List<MyItemData> { myIData };
				Singleton<NpcManager>.Instance.AddEuipItemByNpc(null, miJiListW, null);
			}
		}
		else
		{
			Singleton<GDataManager>.Instance.playerData.AddDepotItem(data);
			Singleton<GDataManager>.Instance.playerData.RemoveItemNew(data, 1, toDepot: true);
		}
		onClick?.Invoke();
		if (isDepotXl)
		{
			EventSystem.Fire(EventName.OnRefreshDepotXlData);
		}
		else
		{
			EventSystem.Fire(EventName.RefreshDepotData);
		}
		EventSystem.Fire(EventName.OnRefreshDepotItemTypeData, isDepotXl);
	}

	private void OnDepot(GEquipData equipData, MyEuipData myIData, Action onClick = null, bool isDepotXl = false)
	{
		if (equipData.banDepot == 1)
		{
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("BanDepotTips"), 0L);
			return;
		}
		if (isDepot)
		{
			Singleton<GDataManager>.Instance.playerData.RemoveDepotItem(data);
			List<MyEuipData> equipListW = new List<MyEuipData> { myIData };
			Singleton<NpcManager>.Instance.AddEuipItemByNpc(equipListW, null, null);
		}
		else
		{
			Singleton<GDataManager>.Instance.playerData.AddDepotItem(data);
			Singleton<GDataManager>.Instance.playerData.RemoveItem(data);
		}
		onClick?.Invoke();
		if (isDepotXl)
		{
			EventSystem.Fire(EventName.OnRefreshDepotXlData);
		}
		else
		{
			EventSystem.Fire(EventName.RefreshDepotData);
		}
		EventSystem.Fire(EventName.OnRefreshDepotItemTypeData, isDepotXl);
	}

	public void SetNum(long num)
	{
		m_num.text = num.ToString();
	}

	public void SetName(string name)
	{
		m_text.text = name;
	}

	public void SetImage(string icon)
	{
		if (!string.IsNullOrWhiteSpace(icon))
		{
			m_icon.enabled = true;
			Singleton<GDataManager>.Instance.LoadIcon(m_icon, icon);
		}
	}

	public void HideNameAndNum()
	{
		m_icon.enabled = false;
		m_text.text = string.Empty;
		m_num.text = string.Empty;
		img_Quality.sprite = qualitySprites[1];
		m_button.GetComponent<CommonTips>().ClearUiData();
	}

	private void SetQtItemBtnData(GItemData itemData, MyItemData mIData, Controller controller = null, UnityAction onClick = null, bool isDepotXl = false)
	{
		m_button.onClick.RemoveAllListeners();
		m_button.onClick.AddListener(delegate
		{
			if (isDepotUse)
			{
				OnDepot(itemData, mIData, delegate
				{
					onClick?.Invoke();
				}, isDepotXl);
			}
			else if (controller != null && controller.type == ControllerType.Joystick)
			{
				if (mIData.kidnapInfo != null)
				{
					if (CaptureConfig.CheckCanReleaseCapture(mIData.kidnapInfo))
					{
						UIManager.Instance.CloseUI<TipShowWinKidnap>(destroy: true);
						EventSystem.Fire(EventName.ReleaseKidnap, mIData.kidnapInfo.npcId);
					}
				}
				else
				{
					onClick?.Invoke();
					Singleton<PlayerDataManager>.Instance.UseItemOther(mIData, delegate
					{
					}, base.gameObject, mNpcData);
				}
			}
			else if (IsEuipObjActive())
			{
				onClick?.Invoke();
				Singleton<PlayerDataManager>.Instance.UseItemOther(mIData, delegate
				{
				}, base.gameObject, mNpcData);
			}
			else
			{
				EventSystem.Fire(EventName.OnXingLiangZbShow, this);
			}
		});
	}

	public bool IsEuipObjActive()
	{
		if (m_equip == null)
		{
			return false;
		}
		return m_equip.activeSelf;
	}

	public void SetEquipData(bool isShow)
	{
		if (!(m_equip == null))
		{
			m_equip.SetActive(isShow);
		}
	}

	private void UpdateNewTag()
	{
		if (mNpcData != null || m_tipSource != ETipsOpenSource.MyBag)
		{
			return;
		}
		string text = ((m_itemStyle == 1) ? ((MyEuipData)data).guid : ((MyItemData)data)._guid);
		if (!string.IsNullOrEmpty(text))
		{
			if (!Singleton<PlayerDataManager>.Instance.CheckItemRedTip(text))
			{
				if (go_New.activeInHierarchy)
				{
					go_New.SetActive(value: false);
					Singleton<PlayerDataManager>.Instance.UpdateItemTypeRed(m_itemStyle);
				}
				return;
			}
			go_New.SetActive(value: true);
		}
		Singleton<PlayerDataManager>.Instance.UpdateItemTypeRed(m_itemStyle);
	}

	public void RefreshLock()
	{
		if ((bool)go_Lock)
		{
			if (data is MyEuipData myEuipData)
			{
				go_Lock.SetActive(myEuipData.IsLock);
			}
			else
			{
				go_Lock.SetActive(value: false);
			}
		}
	}
}
