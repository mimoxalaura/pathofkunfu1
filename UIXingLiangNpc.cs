using System.Collections.Generic;
using GProject;
using Manager;
using UI.UIRoleAttribute.Data;
using UnityEngine;
using UnityEngine.UI;

public class UIXingLiangNpc : ViewMonoBehaviour
{
	public List<Toggle> m_myAllToggle;

	public List<GameObject> m_myAllObj;

	public List<UIEquipItem> m_myZbItemList;

	private List<GameObject> m_allObjList = new List<GameObject>();

	[SerializeField]
	[BindField("Item/Zb/ObjCharEquip/ImageEquipFrame/ScrollViewEquipList/Viewport/ContentEquipList/Item")]
	private GameObject m_listItem;

	[SerializeField]
	[BindField("Item/Zb/ObjCharEquip/ImageEquipFrame/ScrollViewEquipList/Viewport/ContentEquipList")]
	private Transform m_list;

	[SerializeField]
	[BindField("XlTip")]
	private GameObject m_kongTip;

	[SerializeField]
	[BindField("YinzI/show")]
	private Text m_yinZiText;

	[SerializeField]
	[BindField("Item/Yp/YaoC_btn")]
	private Button m_buttonYaoC;

	[SerializeField]
	[BindField("Item/Yp/YaoV_btn")]
	private Button m_buttonYaoV;

	[SerializeField]
	[BindField("Item/Yp/YaoCItem")]
	private UIXingLiangItem m_buttonYaoCItem;

	[SerializeField]
	[BindField("Item/Yp/YaoVItem")]
	private UIXingLiangItem m_buttonYaoVItem;

	[SerializeField]
	[BindField("UsderBtn")]
	private Button m_usderBtn;

	[SerializeField]
	[BindField("UsderBtnY")]
	private Button m_usderBtnY;

	private NPCData m_nPCData = new NPCData();

	public GameObject m_mySkinItem;

	public override void OnAwake()
	{
		for (int i = 0; i < m_myAllToggle.Count; i++)
		{
			int index = i;
			m_myAllToggle[i].onValueChanged.AddListener(delegate(bool isOn)
			{
				OnToggleClick(m_myAllToggle[index], isOn, index);
			});
		}
	}

	public override void OnShow(ViewData data = null)
	{
		m_listItem.SetActive(value: false);
		base.gameObject.SetActive(value: true);
		if (data != null)
		{
			PageContentViewData pageContentViewData = (PageContentViewData)data;
			m_nPCData = pageContentViewData.NpcData;
			Singleton<UIRoleAttributeDataManager>.Instance.SetNpcAttributeData(m_nPCData);
			GoPage(0);
			InitMyEquipData();
			UpdateSkinEquipData();
			SetYinZiShow();
		}
	}

	public override void OnHide()
	{
		base.gameObject.SetActive(value: false);
	}

	private void GoPage(int index)
	{
		for (int i = 0; i < m_myAllToggle.Count; i++)
		{
			m_myAllToggle[i].GetComponent<ToggleItem>().SetTextShow(isShow: false);
			m_myAllObj[i].SetActive(value: false);
			if (index == i)
			{
				m_myAllObj[i].SetActive(value: true);
				m_myAllToggle[i].GetComponent<ToggleItem>().SetTextShow(isShow: true);
				MakeItemList(i + 1);
			}
		}
	}

	private void InitMyEquipData()
	{
		for (int i = 0; i < 8; i++)
		{
			if (m_nPCData.listEquip != null)
			{
				if (m_nPCData.listEquip.ContainsKey(i))
				{
					m_myZbItemList[i].SetUiData(i, m_nPCData.listEquip[i], ETipsOpenSource.None, m_nPCData, "upZb");
					m_myZbItemList[i].UpEquip(m_nPCData.listEquip[i], "upZb");
				}
				else
				{
					m_myZbItemList[i].SetUiData(i, null);
				}
			}
			else
			{
				m_myZbItemList[i].SetUiData(i, null);
			}
		}
	}

	private void UpdateSkinEquipData()
	{
		UISkinEquipItem component = m_mySkinItem.GetComponent<UISkinEquipItem>();
		int mSkinEquipID = m_nPCData.MSkinEquipID;
		component.InitSkinData(mSkinEquipID, m_nPCData);
	}

	private void OnToggleClick(Toggle toggle, bool isOn, int index)
	{
		for (int i = 0; i < m_myAllToggle.Count; i++)
		{
			m_myAllObj[i].SetActive(value: false);
			m_myAllToggle[i].GetComponent<ToggleItem>().SetTextShow(isShow: false);
			if (isOn && index == i)
			{
				m_myAllObj[0].SetActive(value: true);
				if (i == 1)
				{
					m_myAllObj[1].SetActive(value: true);
				}
				m_myAllToggle[i].GetComponent<ToggleItem>().SetTextShow(isShow: true);
				MakeItemList(i + 1);
			}
		}
	}

	private void MakeItemList(int index)
	{
		m_allObjList.ClearObjList();
		List<MyItemData> list = new List<MyItemData>();
		int num = 0;
		switch (index)
		{
		case 1:
		{
			List<MyEuipData> listMyEuipData = m_nPCData.listMyEuipData;
			m_kongTip.gameObject.SetActive(listMyEuipData == null || listMyEuipData.Count == 0);
			if (listMyEuipData == null || listMyEuipData.Count <= 0)
			{
				return;
			}
			{
				foreach (MyEuipData item in listMyEuipData)
				{
					GameObject gameObject = Object.Instantiate(m_listItem);
					gameObject.transform.SetParent(m_list, worldPositionStays: false);
					UIXingLiangItem component = gameObject.GetComponent<UIXingLiangItem>();
					if ((bool)component)
					{
						component.SetUiData(item, index, _isXingLiang: true, ETipsOpenSource.None, 0, m_nPCData);
					}
					gameObject.SetActive(value: true);
					gameObject.name = item.quipId.ToString();
					m_allObjList.Add(gameObject);
				}
				return;
			}
		}
		case 2:
			list = GetNpcItem(m_nPCData, GProject.ItemType.药品);
			break;
		case 3:
			list = GetNpcItem(m_nPCData, GProject.ItemType.食物);
			break;
		case 5:
			list = GetNpcItem(m_nPCData, GProject.ItemType.秘籍);
			break;
		case 6:
			list = GetNpcItem(m_nPCData, GProject.ItemType.材料);
			break;
		case 7:
			list = GetNpcItem(m_nPCData, GProject.ItemType.任务);
			break;
		case 8:
			list = GetNpcItem(m_nPCData, GProject.ItemType.其他);
			break;
		case 4:
			list = GetNpcItem(m_nPCData, GProject.ItemType.艺能);
			break;
		}
		for (int i = 0; i < list.Count; i++)
		{
			GameObject gameObject2 = Object.Instantiate(m_listItem);
			gameObject2.transform.SetParent(m_list, worldPositionStays: false);
			UIXingLiangItem component2 = gameObject2.GetComponent<UIXingLiangItem>();
			if ((bool)component2)
			{
				component2.SetUiData(list[i], index, _isXingLiang: true, ETipsOpenSource.None, 0, m_nPCData);
			}
			gameObject2.SetActive(value: true);
			gameObject2.name = list[i].itemId.ToString();
			m_allObjList.Add(gameObject2);
			num = 1;
		}
		m_kongTip.gameObject.SetActive(num == 0);
	}

	private void SetYinZiShow()
	{
		m_yinZiText.text = NumTool.GetGoldShow(m_nPCData.goldCoin);
	}

	private List<MyItemData> GetNpcItem(NPCData npcData, GProject.ItemType itemType)
	{
		List<MyItemData> list = new List<MyItemData>();
		if (itemType == GProject.ItemType.秘籍 && npcData.miJiitemList != null)
		{
			for (int i = 0; i < npcData.miJiitemList.Count; i++)
			{
				list.Add(npcData.miJiitemList[i]);
			}
		}
		if (npcData.itemList != null)
		{
			foreach (int key in npcData.itemList.Keys)
			{
				GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(key);
				if (gItemDataById != null && gItemDataById.GetItemType() == itemType)
				{
					MyItemData myItemData = new MyItemData();
					myItemData.itemId = key;
					myItemData.count = npcData.itemList[key];
					list.Add(myItemData);
				}
			}
		}
		return list;
	}
}
