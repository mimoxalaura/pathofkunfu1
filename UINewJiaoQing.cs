using System.Collections.Generic;
using System.Linq;
using Gamepad.GamepadEventSystem;
using IEvent;
using Manager;
using UI.UIRoleAttribute.Data;
using UnityEngine;
using UnityEngine.UI;

public class UINewJiaoQing : ViewMonoBehaviour
{
	public SetRoleAvatar m_myRole;

	public Transform tran_listGrid;

	public IJiaoQingable selfData;

	public static List<JiaoQingInfo> GeJiaoQingInfoList(IJiaoQingable data)
	{
		List<JiaoQingInfo> list = new List<JiaoQingInfo>();
		foreach (KeyValuePair<string, FriendshipData> item2 in Singleton<GDataManager>.Instance.dicFriendship)
		{
			if (item2.Value.Show == 1)
			{
				JiaoQingInfo item = new JiaoQingInfo
				{
					name = (WordManager.Singleton.Open ? item2.Value.txtEnglish : item2.Value.txt),
					sortOrder = item2.Value.array,
					npcIds = Singleton<NpcDataManager>.Instance.GetJiaoQingIdList_Show(data, item2.Value.property)
				};
				list.Add(item);
			}
		}
		return list.OrderBy((JiaoQingInfo d) => d.sortOrder).ToList();
	}

	public override void OnShow(ViewData data = null)
	{
		if (data != null)
		{
			PageContentViewData pageContentViewData = (PageContentViewData)data;
			IJiaoQingable jiaoQingable;
			if (pageContentViewData.NpcData != null)
			{
				IJiaoQingable npcData = pageContentViewData.NpcData;
				jiaoQingable = npcData;
			}
			else
			{
				IJiaoQingable npcData = Singleton<GDataManager>.Instance.playerData;
				jiaoQingable = npcData;
			}
			selfData = jiaoQingable;
		}
		SetSelfData();
		base.gameObject.SetActive(value: true);
		InitAllJiaoQingList();
		EventSystem.Bind<NPCData>(EventName.OnNpcReName, OnNpcReName);
	}

	public override void OnHide()
	{
		base.gameObject.SetActive(value: false);
		EventSystem.UnBind<NPCData>(EventName.OnNpcReName, OnNpcReName);
	}

	private void SetSelfData()
	{
		m_myRole.SetData(selfData.avatarName, RoleAvatarShowStrle.HeadFrame_5);
		m_myRole.transform.FindChildByName("name").GetComponent<Text>().text = selfData.GetOriginName();
	}

	private void OnNpcReName(NPCData npcData)
	{
		if (npcData == selfData)
		{
			m_myRole.transform.FindChildByName("name").GetComponent<Text>().text = selfData.GetOriginName();
		}
	}

	private void InitAllJiaoQingList()
	{
		List<JiaoQingInfo> list_all = GeJiaoQingInfoList(selfData);
		tran_listGrid.SimplePool(list_all.Count, delegate(Transform tran, int index)
		{
			tran.GetComponent<UIJiaoQingSingleList>().SetData(list_all[index]);
		});
		if (tran_listGrid.childCount > 1)
		{
			GameEventManager.Instance.SetSelectGameObject(tran_listGrid.GetChild(0).gameObject);
		}
	}
}
