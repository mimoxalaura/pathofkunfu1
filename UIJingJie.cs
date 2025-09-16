using Manager;
using UI.UIRoleAttribute.Data;
using UnityEngine;

public class UIJingJie : ViewMonoBehaviour
{
	private GameObject m_jingJieObj;

	private bool m_hasPlayer;

	private NPCData m_npcData;

	public override void OnShow(ViewData data = null)
	{
		base.gameObject.SetActive(value: true);
		if (data != null)
		{
			PageContentViewData pageContentViewData = (PageContentViewData)data;
			m_hasPlayer = pageContentViewData.NpcData == null;
			m_npcData = pageContentViewData.NpcData;
		}
		if (!m_jingJieObj)
		{
			m_jingJieObj = MonoSingleton<ResManager>.Instance.InstantiateObjByName(base.transform, "jingjieAttribute");
			m_jingJieObj.GetComponent<UIJingJieNew>().SetNpcData(m_hasPlayer, m_npcData);
		}
		else
		{
			m_jingJieObj.GetComponent<UIJingJieNew>().SetNpcData(m_hasPlayer, m_npcData);
		}
	}

	public override void OnHide()
	{
		base.gameObject.SetActive(value: false);
	}
}
