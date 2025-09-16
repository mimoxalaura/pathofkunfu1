using GProject;
using IEvent;
using PolyAndCode.UI;
using UnityEngine;
using UnityEngine.UI;

public class UIXingLiangShowItem : ViewMonoBehaviour, ICell
{
	[SerializeField]
	[BindField("Image")]
	private Image m_icon;

	[SerializeField]
	[BindField("Image")]
	private GameObject m_iconObj;

	[SerializeField]
	[BindField("ObjEquip")]
	private GameObject m_equip;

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
	[BindField("numBtn")]
	private GameObject go_numBtnRoot;

	[SerializeField]
	[BindField("numBtn/Button_add")]
	private Transform tran_numAddBtn;

	[SerializeField]
	[BindField("numBtn/Button_sub")]
	private Transform tran_numSubBtn;

	[SerializeField]
	[BindField("GoFinish")]
	private GameObject goFinish;

	[SerializeField]
	private Sprite[] qualitySprites;

	private MyEuipData myEuipData;

	private IStealble stealble;

	public void SetUiData<T>(T item, int itemStyle, bool isAbandon = false)
	{
		OnInit();
		if ((bool)goFinish)
		{
			goFinish.SetActive(value: false);
		}
		switch (itemStyle)
		{
		case 1:
		{
			MyEuipData myEuipData = (this.myEuipData = (MyEuipData)(stealble = item as MyEuipData));
			GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(myEuipData.quipId);
			if (gEquipData != null)
			{
				m_text.text = gEquipData.道具名;
				Singleton<GDataManager>.Instance.LoadIcon(m_icon, gEquipData.icon);
				m_iconObj.SetActive(value: true);
				img_Quality.gameObject.SetActive(value: true);
				int num2 = Mathf.Clamp(myEuipData.quality - 1, 0, 6);
				img_Quality.sprite = qualitySprites[num2];
				m_num.text = "1";
				TipsShowContect tipsShowContect2 = new TipsShowContect();
				if (tipsShowContect2 == null)
				{
					break;
				}
				tipsShowContect2.m_isZb = true;
				tipsShowContect2.m_itemStyle = itemStyle;
				tipsShowContect2.m_itemId = myEuipData.quipId;
				tipsShowContect2.m_myEquipData = myEuipData;
				string text = "";
				if (myEuipData.addAtributeZhu != null && myEuipData.addAtributeZhu.Count >= 1)
				{
					foreach (QuipAttributeBaseDataType key in myEuipData.addAtributeZhu.Keys)
					{
						string text2 = "";
						switch (key)
						{
						case QuipAttributeBaseDataType.内劲增长:
						case QuipAttributeBaseDataType.吸血:
						case QuipAttributeBaseDataType.反伤:
							text2 = ListExtend.GetEnumName<QuipAttributeBaseDataType>((int)key) + "+" + myEuipData.addAtributeZhu[key] + "%\n";
							break;
						case QuipAttributeBaseDataType.暴击:
						case QuipAttributeBaseDataType.免暴:
							text2 = ListExtend.GetEnumName<QuipAttributeBaseDataType>((int)key) + "+" + (float)myEuipData.addAtributeZhu[key] * 0.01f + "%\n";
							break;
						default:
							text2 = ListExtend.GetEnumName<QuipAttributeBaseDataType>((int)key) + "+" + myEuipData.addAtributeZhu[key] + "\n";
							break;
						}
						text += text2;
					}
				}
				string text3 = "";
				if (myEuipData.addAtributeFu != null && myEuipData.addAtributeFu.Count >= 1 && myEuipData.addAtributeFuShow != null)
				{
					foreach (QuipAttributeBaseDataType key2 in myEuipData.addAtributeFu.Keys)
					{
						string[] array = myEuipData.addAtributeFuShow[key2].Split(";");
						for (int num3 = 0; num3 < array.Length; num3++)
						{
							string text4 = "";
							switch (key2)
							{
							case QuipAttributeBaseDataType.内劲增长:
							case QuipAttributeBaseDataType.吸血:
							case QuipAttributeBaseDataType.反伤:
								text4 = ListExtend.GetEnumName<QuipAttributeBaseDataType>((int)key2) + "+" + array[num3] + "%\n";
								break;
							case QuipAttributeBaseDataType.暴击:
							case QuipAttributeBaseDataType.免暴:
								text4 = ListExtend.GetEnumName<QuipAttributeBaseDataType>((int)key2) + "+" + ((float)int.Parse(array[num3]) * 0.01f).ToString("N2") + "%\n";
								break;
							default:
								text4 = ListExtend.GetEnumName<QuipAttributeBaseDataType>((int)key2) + "+" + array[num3] + "\n";
								break;
							}
							text3 += text4;
						}
					}
				}
				tipsShowContect2.m_content += "\n";
				tipsShowContect2.m_content += $"{gEquipData.道具名}\n\n";
				tipsShowContect2.m_content1Color = Singleton<UIRoleAttributeDataManager>.Instance.GetItemColor(myEuipData.quality);
				tipsShowContect2.m_content1 = tipsShowContect2.m_content1 + "装备位置: " + gEquipData.类别 + "\n\n";
				tipsShowContect2.m_content1 += "主属性:";
				text.TranslateAttribute();
				tipsShowContect2.m_content2 += text;
				tipsShowContect2.m_content1Color2 = new Color(0f, 255f, 0f, 255f);
				tipsShowContect2.m_content2 += "\n";
				if (!string.IsNullOrEmpty(text3))
				{
					tipsShowContect2.m_content3 += (WordManager.Singleton.Open ? "Add Att" : "附加属性:");
					tipsShowContect2.m_content4 += text3;
					tipsShowContect2.m_content1Color4 = new Color(0f, 255f, 0f, 255f);
					tipsShowContect2.m_content4 += "\n";
				}
				tipsShowContect2.m_content5 += gEquipData.text;
				tipsShowContect2.m_content5 += "\n";
				tipsShowContect2.m_content5 += "\n";
				AttributeData jingjieData = Singleton<UIRoleAttributeDataManager>.Instance.GetJingjieData(gEquipData.等级限制);
				if (jingjieData != null)
				{
					tipsShowContect2.m_content5 += $"境界要求:{jingjieData.name}";
				}
				tipsShowContect2.m_content5 += "\n";
				tipsShowContect2.m_content5 += "\n";
				tipsShowContect2.m_content5 += "\n";
				m_button.GetComponent<CommonTips>().SetUiData(tipsShowContect2);
			}
			else
			{
				UIManager.Instance.ShowGetItemAddToList(null, $"物品表中不存在 id:{myEuipData.quipId}", 0L);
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
			MyItemData myItemData = (MyItemData)(stealble = item as MyItemData);
			GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(myItemData.itemId);
			if (gItemDataById == null)
			{
				break;
			}
			m_text.text = gItemDataById.道具名;
			Singleton<GDataManager>.Instance.LoadIcon(m_icon, gItemDataById.icon, delegate
			{
				if (m_iconObj != null)
				{
					m_iconObj.SetActive(value: true);
				}
			});
			img_Quality.gameObject.SetActive(value: true);
			int num = Mathf.Clamp(gItemDataById.quality - 1, 0, 6);
			img_Quality.sprite = qualitySprites[num];
			m_num.text = myItemData.count.ToString();
			if ((bool)goFinish && gItemDataById.GetItemStyle() == ItemStyle.Item_Mj && gItemDataById.类型.Contains("心诀") && (bool)goFinish)
			{
				goFinish.SetActive(!Singleton<PlayerDataManager>.Instance.CanUseMiji(myItemData));
			}
			TipsShowContect tipsShowContect = new TipsShowContect();
			if (tipsShowContect != null)
			{
				tipsShowContect.m_itemStyle = itemStyle;
				tipsShowContect.m_itemId = gItemDataById.id;
				tipsShowContect.m_myItemData = myItemData;
				tipsShowContect.m_title = gItemDataById.道具名;
				tipsShowContect.m_content = gItemDataById.text;
				tipsShowContect.kidnapInfo = myItemData.kidnapInfo;
				tipsShowContect.isAbandon = isAbandon;
				m_button.GetComponent<CommonTips>().SetUiData(tipsShowContect);
			}
			break;
		}
		}
	}

	public void SetUiData2(MyItemData data, int quality = 0)
	{
		OnInit();
		if ((bool)goFinish)
		{
			goFinish.SetActive(value: false);
		}
		GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(data.itemId);
		if (gItemDataById != null)
		{
			m_text.text = gItemDataById.道具名;
			Singleton<GDataManager>.Instance.LoadIcon(m_icon, gItemDataById.icon, delegate
			{
				if (m_iconObj != null)
				{
					m_iconObj.SetActive(value: true);
				}
			});
			img_Quality.gameObject.SetActive(value: true);
			quality = Mathf.Clamp(((quality != 0) ? quality : gItemDataById.quality) - 1, 0, 6);
			img_Quality.sprite = qualitySprites[quality];
			m_num.text = data.count.ToString();
			if ((bool)goFinish && gItemDataById.GetItemStyle() == ItemStyle.Item_Mj && gItemDataById.类型.Contains("心诀") && (bool)goFinish)
			{
				goFinish.SetActive(!Singleton<PlayerDataManager>.Instance.CanUseMiji(data));
			}
			TipsShowContect tipsShowContect = new TipsShowContect();
			if (tipsShowContect != null)
			{
				tipsShowContect.m_itemStyle = (int)gItemDataById.GetItemStyle();
				tipsShowContect.m_itemId = data.itemId;
				tipsShowContect.m_myItemData = data;
				tipsShowContect.m_title = gItemDataById.道具名;
				tipsShowContect.m_content = gItemDataById.text;
				tipsShowContect.kidnapInfo = data.kidnapInfo;
				m_button.GetComponent<CommonTips>().SetUiData(tipsShowContect);
			}
			return;
		}
		GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(data.itemId);
		if (gEquipData == null)
		{
			return;
		}
		m_text.text = gEquipData.道具名;
		Singleton<GDataManager>.Instance.LoadIcon(m_icon, gEquipData.icon, delegate
		{
			if (m_iconObj != null)
			{
				m_iconObj.SetActive(value: true);
			}
		});
		img_Quality.gameObject.SetActive(value: true);
		quality = Mathf.Clamp(((quality != 0) ? quality : gEquipData.品质) - 1, 0, 6);
		img_Quality.sprite = qualitySprites[quality];
		m_num.text = data.count.ToString();
		TipsShowContect tipsShowContect2 = new TipsShowContect();
		if (tipsShowContect2 != null)
		{
			tipsShowContect2.m_itemStyle = 1;
			tipsShowContect2.m_itemId = gEquipData.id;
			tipsShowContect2.m_title = gEquipData.道具名;
			tipsShowContect2.m_content = gEquipData.text;
			m_button.GetComponent<CommonTips>().SetUiData(tipsShowContect2);
		}
	}

	private void OnInit()
	{
		if (go_numBtnRoot != null)
		{
			go_numBtnRoot.SetActive(value: false);
		}
	}

	public void SetCommonTipDelay(float delay)
	{
		m_button.GetComponent<CommonTips>().SetTriggerDelay(delay);
	}

	public void SetSelectState(bool state)
	{
		m_equip.SetActive(state);
	}

	public string GetNum()
	{
		return m_num.text;
	}

	public void SetNum(int num)
	{
		m_num.text = num.ToString();
	}

	public MyEuipData GetEuipData()
	{
		return myEuipData;
	}

	public IStealble GetIStealbleData()
	{
		return stealble;
	}

	public void UpdateHateAndLike(NPCData npcData)
	{
		base.transform.Find("img_like")?.gameObject.SetActive(npcData.IsLikeItem(stealble));
		base.transform.Find("img_hate")?.gameObject.SetActive(npcData.IsHateItem(stealble));
	}

	public void SetActiveNumBtnRoot()
	{
		go_numBtnRoot.SetActive(value: true);
		SetTempNum(stealble.tempCount);
		ButtonExtension.Get(tran_numAddBtn).RemoveAllClick().AddClick(OnClickNumAdd)
			.AddPress(OnPressAdd)
			.SetPressStep(0.1f);
		ButtonExtension.Get(tran_numSubBtn).RemoveAllClick().AddClick(OnClickNumSub)
			.AddPress(OnPressSub)
			.SetPressStep(0.1f);
	}

	private void SetTempNum(int num)
	{
		int num2 = 1;
		int count = stealble.GetCount();
		num = Mathf.Clamp(num, num2, count);
		bool num3 = stealble.tempCount != num;
		stealble.tempCount = num;
		SetNum(num);
		tran_numSubBtn.gameObject.SetActive(num > num2);
		if (num3)
		{
			EventSystem.Fire(EventName.OnGiveItemNumChange);
		}
	}

	private void OnClickNumAdd()
	{
		SetTempNum(stealble.tempCount + 1);
	}

	private void OnClickNumSub()
	{
		SetTempNum(stealble.tempCount - 1);
	}

	private void OnPressAdd()
	{
		OnClickNumAdd();
	}

	private void OnPressSub()
	{
		OnClickNumSub();
	}
}
