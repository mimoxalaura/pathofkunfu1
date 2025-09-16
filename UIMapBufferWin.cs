using System.Collections.Generic;
using IEvent;
using UnityEngine;

public class UIMapBufferWin : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("bufferList")]
	private Transform m_bufferListTran;

	[SerializeField]
	[BindField("bufferListM")]
	private Transform m_bufferListTran_M;

	[SerializeField]
	[BindField("bufferListN")]
	private Transform m_bufferListTran_N;

	private Dictionary<string, UIMapBufferItem> m_bufferlist = new Dictionary<string, UIMapBufferItem>();

	private List<Transform> allTrans = new List<Transform>();

	private Transform m_itemTran;

	private int m_myIndex;

	private bool isMainView;

	private void Awake()
	{
		EventSystem.Bind(EventName.UpDateMapBuff, UpdateBufferList);
	}

	private void OnDestroy()
	{
		EventSystem.UnBind(EventName.UpDateMapBuff, UpdateBufferList);
	}

	private void OnEnable()
	{
		UpdateBufferList();
	}

	public void SetUIData(int index, bool isMainView = false)
	{
		m_myIndex = index;
		this.isMainView = isMainView;
		UpdateBufferList();
	}

	private void UpdateBufferList()
	{
		if (m_myIndex == 0 || !base.gameObject.activeInHierarchy)
		{
			return;
		}
		m_bufferListTran_N.gameObject.SetActive(value: false);
		Transform transform = (isMainView ? m_bufferListTran_M : m_bufferListTran);
		m_bufferlist.Clear();
		List<string> idList = new List<string>();
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.mapBufferList != null && playerData.mapBufferList.Count > 0)
		{
			foreach (string key in playerData.mapBufferList.Keys)
			{
				idList.Add(key);
			}
		}
		transform.gameObject.SetActive(idList.Count > 0);
		transform.SimplePool(idList.Count, delegate(Transform tran, int index)
		{
			tran.GetComponent<UIMapBufferItem>().SetBufferData(idList[index], playerData.mapBufferList[idList[index]], m_myIndex != 1);
			m_bufferlist[idList[index]] = tran.GetComponent<UIMapBufferItem>();
		});
	}

	public void SetUIData(int index, NPCData data)
	{
		m_myIndex = index;
		UpdateBufferListAtNpc(data);
	}

	public void UpdateBufferByNpc(int index, NPCData npcData)
	{
		m_myIndex = index;
		if (index == 0 || (!UIManager.Instance.HaveOpenUI("UIRoleAttribute") && !UIManager.Instance.HaveOpenUI("UIRoleAttributeNpc")))
		{
			return;
		}
		m_itemTran = m_bufferListTran_N;
		m_bufferlist.Clear();
		m_bufferListTran_M.gameObject.SetActive(value: false);
		m_bufferListTran.gameObject.SetActive(value: false);
		m_itemTran.gameObject.gameObject.SetActive(value: false);
		if (npcData.mapBufferList == null || npcData.mapBufferList.Count <= 0)
		{
			return;
		}
		List<string> idList = new List<string>();
		foreach (string key in npcData.mapBufferList.Keys)
		{
			idList.Add(key);
		}
		m_itemTran.gameObject.SetActive(idList.Count > 0);
		if (idList.Count > 0)
		{
			m_itemTran.SimplePool(idList.Count, delegate(Transform tran, int index2)
			{
				tran.GetComponent<UIMapBufferItem>().SetBufferData(idList[index2], npcData.mapBufferList[idList[index2]], m_myIndex != 1);
				m_bufferlist[idList[index2]] = tran.GetComponent<UIMapBufferItem>();
			});
		}
	}

	private void UpdateBufferListAtNpc(NPCData data)
	{
		if (m_myIndex == 0 || !UIManager.Instance.GetUI<UIMain>().GetIsTalkIng())
		{
			return;
		}
		m_itemTran = m_bufferListTran_N;
		m_bufferlist.Clear();
		m_itemTran.gameObject.SetActive(value: false);
		if (data.mapBufferList == null || data.mapBufferList.Count <= 0)
		{
			return;
		}
		List<string> idList = new List<string>();
		foreach (string key in data.mapBufferList.Keys)
		{
			idList.Add(key);
		}
		if (idList.Count > 0)
		{
			m_itemTran.gameObject.SetActive(value: true);
			m_itemTran.SimplePool(idList.Count, delegate(Transform tran, int index)
			{
				tran.GetComponent<UIMapBufferItem>().SetBufferData(idList[index], data.mapBufferList[idList[index]], m_myIndex != 1);
				m_bufferlist[idList[index]] = tran.GetComponent<UIMapBufferItem>();
			});
		}
	}
}
