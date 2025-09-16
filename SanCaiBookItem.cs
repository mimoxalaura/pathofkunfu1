using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class SanCaiBookItem : MonoBehaviour
{
	[SerializeField]
	[BindField("txtDes")]
	private Text m_txtDes;

	[SerializeField]
	[BindField("NodeList")]
	private Transform m_nodeListTrans;

	[SerializeField]
	[BindField("BtnClick")]
	private Button m_btnClick;

	[SerializeField]
	[BindField("imgTips")]
	private Button m_imgTips;

	private List<MiJuanNewData> m_allMiJuanNewConfig;

	public UnityAction<int> m_BtnClickAction;

	public void InitUIData(int index, bool isplayer, NPCData nPCData = null)
	{
		Dictionary<int, Dictionary<int, int>> dictionary = (isplayer ? Singleton<GDataManager>.Instance.playerData.m_sanCaiBookData : nPCData.m_sanCaiBookData);
		Dictionary<int, Dictionary<int, bool>> obj = (isplayer ? Singleton<GDataManager>.Instance.playerData.m_sanCaiBookPosLockState : nPCData.m_sanCaiBookPosLockState);
		Dictionary<int, int> value;
		bool flag = dictionary.TryGetValue(index, out value);
		Dictionary<int, bool> value2;
		bool flag2 = obj.TryGetValue(index, out value2);
		for (int i = 0; i < m_nodeListTrans.childCount; i++)
		{
			Transform child = m_nodeListTrans.GetChild(i);
			Transform transform = child.Find("State_1");
			Transform transform2 = child.Find("State_2");
			Transform transform3 = child.Find("State_3");
			transform.gameObject.SetActive(value: false);
			transform2.gameObject.SetActive(value: false);
			transform3.gameObject.SetActive(value: false);
			int value4;
			if (i == 0)
			{
				transform2.gameObject.SetActive(value: true);
				if (flag && value.TryGetValue(i, out var value3))
				{
					transform2.gameObject.SetActive(value3 == 0);
					transform3.gameObject.SetActive(value3 != 0);
				}
			}
			else if (flag && value.TryGetValue(i, out value4) && value4 > 0)
			{
				transform3.gameObject.SetActive(value: true);
				CommonTips component = transform3.Find("imgIcon").GetComponent<CommonTips>();
				if (component != null)
				{
					TipsShowContect tipsShowContect = new TipsShowContect();
					tipsShowContect.m_title = Singleton<GDataManager>.Instance.m_miJuanDataDic[value4].name;
					tipsShowContect.m_content = Singleton<GDataManager>.Instance.m_miJuanDataDic[value4].textEffect;
					component.SetUiData(tipsShowContect);
				}
			}
			else
			{
				transform.gameObject.SetActive(value: true);
				if (flag2 && value2.TryGetValue(i, out var value5))
				{
					transform.gameObject.SetActive(!value5);
					transform2.gameObject.SetActive(value5);
				}
			}
		}
		ShowSanCaiBookTips(index, nPCData);
		m_btnClick.onClick.RemoveAllListeners();
		m_btnClick.onClick.AddListener(delegate
		{
			if (m_BtnClickAction != null)
			{
				m_BtnClickAction(index);
			}
		});
	}

	private void ShowSanCaiBookTips(int index, NPCData npcData = null)
	{
		List<int> allID = GetAllHasMiJuanData(index, npcData);
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("SanCaiBookTipTxt");
		m_imgTips.transform.Find("txtDes").GetComponent<Text>().text = string.Format(textByKey, allID.Count);
		if (allID.Count == 0)
		{
			return;
		}
		m_imgTips.onClick.RemoveAllListeners();
		m_imgTips.onClick.AddListener(delegate
		{
			for (int i = 0; i < allID.Count; i++)
			{
				UIManager.Instance.OnGetAward(allID[i], 1L);
			}
		});
	}

	private List<int> GetAllHasMiJuanData(int index, NPCData npcData)
	{
		List<int> list = new List<int>();
		List<MiJuanData> list2 = Singleton<GDataManager>.Instance.m_miJuanDataDic.Values.ToList().FindAll((MiJuanData data) => Convert.ToInt32(data.SanCaiBookType) == index);
		List<int> list3 = new List<int>();
		for (int num = 0; num < list2.Count; num++)
		{
			if (list.Contains(list2[num].id))
			{
				list3.Add(list2[num].ItemID);
			}
		}
		return list3;
	}

	private List<MiJuanNewData> GetAllMiJuanNewConfig(int index)
	{
		return Singleton<GDataManager>.Instance.m_miJuanDataNewDic.Values.ToList().FindAll((MiJuanNewData config) => config.type == index);
	}
}
