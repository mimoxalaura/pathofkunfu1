using GProject;
using IEvent;
using UnityEngine;
using UnityEngine.UI;

public class UIEquipItem : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("Image")]
	private Image m_itemShow;

	[SerializeField]
	[BindField("ButtonEquip")]
	private GameObject m_equip;

	[SerializeField]
	[BindField("ButtonEquip/TextColor")]
	private Text m_itemText;

	[SerializeField]
	[BindField("Text")]
	private Text m_text;

	[SerializeField]
	[BindField("img_Quality")]
	private Image img_Quality;

	[SerializeField]
	private Sprite[] qualitySprites;

	private int m_myIndex;

	private MyEuipData m_equipData = new MyEuipData();

	private ETipsOpenSource m_tipSource;

	private NPCData m_npcData;

	private void Start()
	{
		EventSystem.Bind<string>(EventName.OnDownEuipData, OnDownEquipData);
	}

	private void OnDestroy()
	{
		EventSystem.UnBind<string>(EventName.OnDownEuipData, OnDownEquipData);
	}

	public void SetUiData(int index, MyEuipData data, ETipsOpenSource source = ETipsOpenSource.None, NPCData npcData = null, string specialName = "")
	{
		m_myIndex = index;
		m_equipData = data;
		m_tipSource = source;
		m_npcData = npcData;
		m_equip.SetActive(value: false);
		if (data != null && data.quipId != 0)
		{
			UpEquip(null, specialName);
			return;
		}
		GProject.EquipType equipType = (GProject.EquipType)index;
		if (!WordManager.Singleton.Open)
		{
			m_text.text = equipType.ToString();
		}
		else
		{
			m_text.text = equipType.ToString().Replace("项链", "Necklace").Replace("戒指", "Ring")
				.Replace("武器", "Weapon")
				.Replace("护甲", "Armor")
				.Replace("护臂", "Bracer")
				.Replace("护腰", "WaistGuard")
				.Replace("坠饰", "Pendant")
				.Replace("护腿", "LegGuard")
				.Replace("手镯", "Bracelet")
				.Replace("时装", "Fashion")
				.Replace("未知2", "Unknown2")
				.Replace("未知", "Unknown");
		}
		m_text.gameObject.SetActive(value: true);
		m_itemShow.gameObject.SetActive(value: false);
		img_Quality.gameObject.SetActive(value: false);
	}

	public void DownEquip()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		m_equip.SetActive(value: false);
		GProject.EquipType myIndex = (GProject.EquipType)m_myIndex;
		m_text.text = myIndex.ToString();
		m_text.gameObject.SetActive(value: true);
		m_itemShow.gameObject.SetActive(value: false);
		img_Quality.gameObject.SetActive(value: false);
		if (((m_npcData == null) ? playerData.myEuipList : m_npcData.listEquip).ContainsKey(m_myIndex))
		{
			if (playerData.listMyEuipData.Find((MyEuipData data) => data.guid.Contains(m_equipData.guid)) == null)
			{
				playerData.listMyEuipData.Add(m_equipData);
			}
			if (m_npcData == null)
			{
				playerData.myEuipList[m_myIndex] = null;
			}
			else
			{
				m_npcData.listEquip[m_myIndex] = null;
			}
			EventSystem.Fire(EventName.OnDownEuipData, m_equipData.guid);
		}
		if (m_npcData == null && myIndex == GProject.EquipType.武器)
		{
			EventSystem.Fire(EventName.OnChangeWeaponType, WeaponType.拳);
		}
		EventSystem.Fire(EventName.OnChangeEquip, arg1: true);
	}

	public void UpEquip(MyEuipData data = null, string specialName = "")
	{
		if (data == null)
		{
			if (m_equipData == null)
			{
				return;
			}
			GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(m_equipData.quipId);
			if (gEquipData != null)
			{
				Singleton<GDataManager>.Instance.LoadIcon(m_itemShow, gEquipData.icon);
				m_itemShow.gameObject.SetActive(value: true);
				img_Quality.gameObject.SetActive(value: true);
				int num = Mathf.Clamp(m_equipData.quality - 1, 0, 6);
				img_Quality.sprite = qualitySprites[num];
				SetZbTip(gEquipData, specialName);
			}
		}
		else
		{
			GEquipData gEquipData2 = Singleton<GDataManager>.Instance.GetGEquipData(data.quipId);
			if (gEquipData2 != null)
			{
				Singleton<GDataManager>.Instance.LoadIcon(m_itemShow, gEquipData2.icon);
				m_equipData = data;
				m_itemShow.gameObject.SetActive(value: true);
				img_Quality.gameObject.SetActive(value: true);
				int num2 = Mathf.Clamp(m_equipData.quality - 1, 0, 6);
				img_Quality.sprite = qualitySprites[num2];
				SetZbTip(gEquipData2, specialName);
			}
		}
		m_equip.gameObject.SetActive(value: true);
		GProject.EquipType equipType = (GProject.EquipType)int.Parse(base.gameObject.name);
		if (WordManager.Singleton.Open)
		{
			m_text.text = equipType.ToString().Replace("项链", "Necklace").Replace("戒指", "Ring")
				.Replace("武器", "Weapon")
				.Replace("护甲", "Armor")
				.Replace("护臂", "Bracer")
				.Replace("护腰", "WaistGuard")
				.Replace("坠饰", "Pendant")
				.Replace("护腿", "LegGuard")
				.Replace("手镯", "Bracelet")
				.Replace("时装", "Fashion")
				.Replace("未知2", "Unknown2")
				.Replace("未知", "Unknown");
		}
		else
		{
			m_text.text = equipType.ToString();
		}
		if (m_equip.GetComponent<Button>() != null && m_tipSource == ETipsOpenSource.MyBag)
		{
			m_equip.GetComponent<Button>().onClick.RemoveAllListeners();
			m_equip.GetComponent<Button>().onClick.AddListener(delegate
			{
				DownEquip();
			});
		}
	}

	private void SetZbTip(GEquipData data_zb, string specialName = "")
	{
		TipsShowContect tipsShowContect = new TipsShowContect();
		tipsShowContect.m_isZb = true;
		tipsShowContect.m_itemStyle = 1;
		tipsShowContect.m_itemId = data_zb.id;
		tipsShowContect.m_myEquipData = m_equipData;
		tipsShowContect.m_source = m_tipSource;
		tipsShowContect.m_isXingLiang = true;
		tipsShowContect.isEquiped = true;
		tipsShowContect.m_myData = m_npcData;
		string text = "";
		if (m_equipData.addAtributeZhu != null && m_equipData.addAtributeZhu.Count >= 1)
		{
			foreach (QuipAttributeBaseDataType key in m_equipData.addAtributeZhu.Keys)
			{
				string text2 = "";
				switch (key)
				{
				case QuipAttributeBaseDataType.内劲增长:
				case QuipAttributeBaseDataType.吸血:
				case QuipAttributeBaseDataType.反伤:
					text2 = ListExtend.GetEnumName<QuipAttributeBaseDataType>((int)key) + "+" + m_equipData.addAtributeZhu[key] + "%\n";
					break;
				case QuipAttributeBaseDataType.暴击:
				case QuipAttributeBaseDataType.免暴:
					text2 = ListExtend.GetEnumName<QuipAttributeBaseDataType>((int)key) + "+" + ((float)m_equipData.addAtributeZhu[key] * 0.01f).ToString("N2") + "%\n";
					break;
				default:
					text2 = ListExtend.GetEnumName<QuipAttributeBaseDataType>((int)key) + "+" + m_equipData.addAtributeZhu[key] + "\n";
					break;
				}
				text += text2;
			}
		}
		string text3 = "";
		if (m_equipData.addAtributeFu != null && m_equipData.addAtributeFu.Count >= 1 && m_equipData.addAtributeFuShow != null)
		{
			foreach (QuipAttributeBaseDataType key2 in m_equipData.addAtributeFu.Keys)
			{
				string[] array = m_equipData.addAtributeFuShow[key2].Split(";");
				for (int i = 0; i < array.Length; i++)
				{
					string text4 = "";
					switch (key2)
					{
					case QuipAttributeBaseDataType.内劲增长:
					case QuipAttributeBaseDataType.吸血:
					case QuipAttributeBaseDataType.反伤:
						text4 = ListExtend.GetEnumName<QuipAttributeBaseDataType>((int)key2) + "+" + array[i] + "%\n";
						break;
					case QuipAttributeBaseDataType.暴击:
					case QuipAttributeBaseDataType.免暴:
						text4 = ListExtend.GetEnumName<QuipAttributeBaseDataType>((int)key2) + "+" + ((float)int.Parse(array[i]) * 0.01f).ToString("N2") + "%\n";
						break;
					default:
						text4 = ListExtend.GetEnumName<QuipAttributeBaseDataType>((int)key2) + "+" + array[i] + "\n";
						break;
					}
					text3 += text4;
				}
			}
		}
		tipsShowContect.m_content += "\n";
		tipsShowContect.m_content += $"{data_zb.道具名}\n\n";
		tipsShowContect.m_content1Color = Singleton<UIRoleAttributeDataManager>.Instance.GetItemColor(m_equipData.quality);
		tipsShowContect.m_content1 = tipsShowContect.m_content1 + "装备位置: " + data_zb.类别 + "\n\n";
		tipsShowContect.m_content1 += "主属性:";
		tipsShowContect.m_content2 += text;
		tipsShowContect.m_content1Color2 = new Color(0f, 255f, 0f, 255f);
		tipsShowContect.m_content2 += "\n";
		if (!string.IsNullOrEmpty(text3))
		{
			tipsShowContect.m_content3 += (WordManager.Singleton.Open ? "Add Att" : "附加属性:");
			tipsShowContect.m_content4 += text3;
			tipsShowContect.m_content1Color4 = new Color(0f, 255f, 0f, 255f);
			tipsShowContect.m_content4 += "\n";
		}
		tipsShowContect.m_content5 += data_zb.text;
		tipsShowContect.m_content5 += "\n";
		tipsShowContect.m_content5 += "\n";
		AttributeData jingjieData = Singleton<UIRoleAttributeDataManager>.Instance.GetJingjieData(data_zb.等级限制);
		if (jingjieData != null)
		{
			tipsShowContect.m_content5 += $"境界要求:{jingjieData.name}";
		}
		tipsShowContect.m_content5 += "\n";
		tipsShowContect.m_content5 += "\n";
		tipsShowContect.m_content5 += "\n";
		tipsShowContect.m_pathName = specialName;
		m_equip.GetComponent<CommonTips>().SetUiData(tipsShowContect);
	}

	private void OnDownEquipData(string guid)
	{
		if (m_equipData != null && m_equipData.guid == guid)
		{
			m_equip.SetActive(value: false);
			m_itemShow.gameObject.SetActive(value: false);
			img_Quality.gameObject.SetActive(value: false);
		}
	}
}
