using System;
using System.Collections.Generic;
using GProject;
using Manager;
using UI.UIComVideoContent;
using UI.UIRoleAttribute.Data;
using UnityEngine;
using UnityEngine.UI;

public class UISanCaiBook : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("ViewContent")]
	private Transform m_viewContentTrans;

	[SerializeField]
	[BindField("NodeContent")]
	private SanCaiBookNodeContent m_sancaiBookNodeContentTrans;

	[SerializeField]
	[BindField("NodeContent/BtnBack")]
	private Button m_btnBack;

	[SerializeField]
	[BindField("ViewContent/BtnHelper")]
	private Button btnHelper;

	private bool m_hasPlayer;

	private NPCData m_npcData;

	private int bookIndex;

	private List<int> allSanCaiBookData = new List<int>();

	public override void OnShow(ViewData data = null)
	{
		if (data != null)
		{
			PageContentViewData pageContentViewData = (PageContentViewData)data;
			m_hasPlayer = pageContentViewData.NpcData == null;
			m_npcData = pageContentViewData.NpcData;
		}
		bookIndex = 0;
		allSanCaiBookData.Clear();
		InitData();
		SetViewContent(isShow: true);
		InitViewContent();
		base.gameObject.SetActive(value: true);
	}

	public override void OnHide()
	{
		base.gameObject.SetActive(value: false);
	}

	private void SetViewContent(bool isShow)
	{
		m_viewContentTrans.gameObject.SetActive(isShow);
		m_sancaiBookNodeContentTrans.gameObject.SetActive(!isShow);
	}

	private void InitViewContent()
	{
		for (int i = 0; i < m_viewContentTrans.childCount; i++)
		{
			SanCaiBookItem component = m_viewContentTrans.GetChild(i).GetComponent<SanCaiBookItem>();
			if (component == null)
			{
				break;
			}
			component.m_BtnClickAction = SetButtonClick;
			component.InitUIData(i + 1, m_hasPlayer, m_npcData);
		}
		m_btnBack.onClick.RemoveAllListeners();
		m_btnBack.onClick.AddListener(delegate
		{
			SanCaiBookItem component2 = m_viewContentTrans.GetChild(bookIndex - 1).GetComponent<SanCaiBookItem>();
			if (!(component2 == null))
			{
				component2.InitUIData(bookIndex, m_hasPlayer, m_npcData);
				SetViewContent(isShow: true);
			}
		});
		btnHelper.GetComponent<CommonTips>().onPointEnter = delegate
		{
			UIVideoContent component2 = UIManager.Instance.OpenUI("UIComVideoContent").GetComponent<UIVideoContent>();
			if (component2 != null)
			{
				component2.Play("SanCaiBook");
			}
		};
	}

	public void BackToMain(Action action = null)
	{
		if (!m_sancaiBookNodeContentTrans.SetSelectable())
		{
			if (m_sancaiBookNodeContentTrans.gameObject.activeInHierarchy)
			{
				SetViewContent(isShow: true);
			}
			else
			{
				action?.Invoke();
			}
		}
	}

	private void SetButtonClick(int index)
	{
		if (m_npcData == null || m_npcData.IsOnPlayerTeam())
		{
			bookIndex = index;
			SetViewContent(isShow: false);
			m_sancaiBookNodeContentTrans.InitUIData(index, m_hasPlayer, m_npcData, allSanCaiBookData);
		}
	}

	private void InitData()
	{
		if (m_hasPlayer)
		{
			PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
			if (playerData.m_sanCaiBookPosLockState == null)
			{
				Singleton<GDataManager>.Instance.playerData.m_sanCaiBookPosLockState = new Dictionary<int, Dictionary<int, bool>>();
			}
			if (playerData.m_sanCaiBookData == null)
			{
				playerData.m_sanCaiBookData = new Dictionary<int, Dictionary<int, int>>();
			}
		}
		else
		{
			if (m_npcData.m_sanCaiBookPosLockState == null)
			{
				m_npcData.m_sanCaiBookPosLockState = new Dictionary<int, Dictionary<int, bool>>();
			}
			if (m_npcData.m_sanCaiBookData == null)
			{
				m_npcData.m_sanCaiBookData = new Dictionary<int, Dictionary<int, int>>();
			}
		}
		List<MyItemData> list = null;
		if (m_npcData != null)
		{
			if (m_npcData.IsOnPlayerTeam())
			{
				list = Singleton<GDataManager>.Instance.playerData.listMyItemData;
			}
			else if (m_npcData.itemList != null)
			{
				list = new List<MyItemData>();
				foreach (int key in m_npcData.itemList.Keys)
				{
					list.Add(new MyItemData
					{
						itemId = key,
						count = m_npcData.itemList[key]
					});
				}
			}
		}
		else
		{
			list = Singleton<GDataManager>.Instance.playerData.listMyItemData;
		}
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				GItemData gItemData = list[i].itemConf;
				if (gItemData == null)
				{
					gItemData = Singleton<GDataManager>.Instance.GetGItemDataById(list[i].itemId);
				}
				if (gItemData == null)
				{
					Debug.LogError(list[i].itemId);
				}
				else if (gItemData.GetItemType() == GProject.ItemType.秘籍)
				{
					List<int> list2 = gItemData.使用效果.ToIntList(';');
					if ((Singleton<LanguageManager>.Instance.GetTextByKey("SanCaiBookTxtTag").Contains(gItemData.类型) || list2[0] == 3) && Singleton<GDataManager>.Instance.m_miJuanDataDic.ContainsKey(list2[1]) && !allSanCaiBookData.Contains(list2[1]))
					{
						allSanCaiBookData.Add(list2[1]);
					}
				}
			}
		}
		foreach (Dictionary<int, int> value in (m_npcData?.m_sanCaiBookData ?? Singleton<GDataManager>.Instance.playerData.m_sanCaiBookData).Values)
		{
			foreach (int value2 in value.Values)
			{
				if (!allSanCaiBookData.Contains(value2))
				{
					allSanCaiBookData.Add(value2);
				}
			}
		}
	}
}
