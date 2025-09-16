using System.Collections.Generic;
using GProject;
using UnityEngine;
using UnityEngine.UI;

public class UIShopItem : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("Item")]
	private UIXingLiangShowItem m_buyShopItem;

	[SerializeField]
	[BindField("Select")]
	private GameObject m_selectObj;

	[SerializeField]
	[BindField("Item/TextTitle")]
	private Text m_name;

	[SerializeField]
	[BindField("num")]
	private Text m_num;

	[SerializeField]
	[BindField("sell")]
	private Text m_sell;

	[SerializeField]
	[BindField("Go_Limit")]
	private GameObject go_Limit;

	private ShopItemData m_myShopItem;

	private int kuCunNum;

	public void SetUiData(ShopItemData data, bool b_free)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		m_myShopItem = data;
		MyItemData myItemData = new MyItemData();
		myItemData.itemId = m_myShopItem.itemId;
		myItemData.count = m_myShopItem.num;
		if (m_myShopItem == null)
		{
			return;
		}
		List<(int, string)> skillList = data.GetSkillList();
		if (skillList != null)
		{
			myItemData.AddSkillList(skillList);
		}
		m_buyShopItem.SetUiData2(myItemData, m_myShopItem.quality);
		m_name.text = m_myShopItem.name;
		int num = (kuCunNum = m_myShopItem.GetMaxWithPurchaseLimit());
		if (playerData.m_allShopItemData == null)
		{
			playerData.m_allShopItemData = new Dictionary<int, int>();
			m_num.text = num.ToString();
		}
		else if (playerData.m_allShopItemData.ContainsKey(m_myShopItem.id))
		{
			if (num <= playerData.m_allShopItemData[m_myShopItem.id])
			{
				m_num.text = "0";
				kuCunNum = 0;
			}
			else
			{
				int num2 = num - playerData.m_allShopItemData[m_myShopItem.id];
				m_num.text = num2.ToString();
				kuCunNum = num2;
			}
		}
		else
		{
			m_num.text = num.ToString();
		}
		m_sell.text = (b_free ? "0" : m_myShopItem.hbNum.ToString());
		go_Limit.SetActive(m_myShopItem.purchaseLimit > 0);
	}

	public ShopItemData GetMyData()
	{
		return m_myShopItem;
	}

	public int GetKuCun()
	{
		return kuCunNum;
	}

	public void SetNowKuCun(int num)
	{
		kuCunNum -= num;
		kuCunNum = ((kuCunNum >= 0) ? kuCunNum : 0);
		m_num.text = kuCunNum.ToString();
	}

	public void SetMaxKuCun()
	{
		kuCunNum = m_myShopItem.GetMaxWithPurchaseLimit();
		m_num.text = kuCunNum.ToString();
	}

	public void SetmSelect(bool show)
	{
		m_selectObj.SetActive(show);
	}

	public bool GetSelectItemActive()
	{
		return m_selectObj.activeSelf;
	}
}
