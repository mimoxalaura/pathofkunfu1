using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class AcupointItem : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("State_1")]
	private GameObject m_state_1;

	[SerializeField]
	[BindField("State_2")]
	private GameObject m_state_2;

	[SerializeField]
	[BindField("State_3")]
	private GameObject m_state_3;

	[SerializeField]
	[BindField("LineItem/State_1")]
	private GameObject m_lineState_1;

	[SerializeField]
	[BindField("LineItem/State_2")]
	private GameObject m_lineState_2;

	[SerializeField]
	[BindField("BtnClick")]
	private Button m_btnClick;

	private NPCData m_npcData;

	public UnityAction<int> m_AcupointClickCallBack;

	public void InitUIData(bool onClick = true, NPCData npcData = null)
	{
		m_npcData = npcData;
		m_btnClick.onClick.RemoveAllListeners();
		m_btnClick.onClick.AddListener(delegate
		{
			if (onClick && (npcData == null || npcData.IsOnPlayerTeam()))
			{
				UIAcupoint._selectableItem = base.gameObject;
				m_AcupointClickCallBack(base.transform.GetSiblingIndex());
			}
		});
	}

	public void SetNodePosition(string pos)
	{
		if (!string.IsNullOrEmpty(pos))
		{
			string[] array = pos.Split(";");
			int.TryParse(array[0], out var result);
			int.TryParse(array[1], out var result2);
			base.transform.localPosition = new Vector3(result, result2, 0f);
		}
	}

	public void LineState(bool isShow)
	{
		m_lineState_1.gameObject.SetActive(!isShow);
		m_lineState_2.gameObject.SetActive(isShow);
	}

	public void SetUIInfo(int nodeState, bool isShowTips = true, AcupointData acupointData = null)
	{
		m_state_1.gameObject.SetActive(nodeState == 0);
		m_state_2.gameObject.SetActive(nodeState == 1);
		m_state_3.gameObject.SetActive(nodeState == 2);
		if (m_npcData == null)
		{
			if (Singleton<GDataManager>.Instance.playerData.m_auxiliaryState == null)
			{
				Singleton<GDataManager>.Instance.playerData.m_auxiliaryState = new Dictionary<int, bool>();
			}
		}
		else if (m_npcData.m_auxiliaryState == null)
		{
			m_npcData.m_auxiliaryState = new Dictionary<int, bool>();
		}
		if (!isShowTips)
		{
			return;
		}
		TipsShowContect tipsShowContect = new TipsShowContect();
		string content = ((nodeState == 2) ? Singleton<LanguageManager>.Instance.GetTextByKey("Acupoint_Finish") : Singleton<LanguageManager>.Instance.GetTextByKey("Acupoint_UnFinish"));
		tipsShowContect.tipsType = 1;
		if (acupointData == null)
		{
			return;
		}
		tipsShowContect.m_title = acupointData.name;
		tipsShowContect.m_content = content;
		tipsShowContect.m_content1Color = ((nodeState == 2) ? new Color(0.67f, 0.59f, 0.1f, 1f) : Color.red);
		if (WordManager.Singleton.Open)
		{
			tipsShowContect.m_content1 = acupointData.tip1.Replace("内功攻击", "ATTACK").Replace("外功攻击", "ATTACK").Replace("气血上限", "Max HP")
				.Replace("内劲增长", "Inner Power Growth")
				.Replace("体力上限", "Max Stamina")
				.Replace("体力回复", "Stamina Recovery")
				.Replace("反伤", "Damage Reflection");
		}
		else
		{
			tipsShowContect.m_content1 = acupointData.tip1;
		}
		if (acupointData.auxiliary != null)
		{
			string[] array = acupointData.auxiliary.Split(";");
			tipsShowContect.m_content2 = SetAuxiliaryDes(int.Parse(array[0]), nodeState);
			tipsShowContect.m_content3 = string.Empty;
			if (array.Length > 1 && !string.IsNullOrEmpty(array[1]))
			{
				tipsShowContect.m_content3 = SetAuxiliaryDes(int.Parse(array[1]), nodeState);
			}
			m_btnClick.GetComponent<CommonTips>().SetUiData(tipsShowContect);
		}
	}

	public int GetNodeState()
	{
		if (m_state_1.activeInHierarchy)
		{
			return 0;
		}
		if (m_state_2.activeInHierarchy)
		{
			return 1;
		}
		if (m_state_3.activeInHierarchy)
		{
			return 2;
		}
		return 0;
	}

	private string SetAuxiliaryDes(int auxiliaryID, int state)
	{
		AuxiliaryData auxiliaryData = Singleton<GDataManager>.Instance.m_auxiliaryDataDic[auxiliaryID];
		if (state == 2)
		{
			if (!(((m_npcData == null) ? Singleton<GDataManager>.Instance.playerData.m_auxiliaryState : m_npcData.m_auxiliaryState).TryGetValue(auxiliaryID, out var value) && value))
			{
				return string.Empty;
			}
			return auxiliaryData.tip;
		}
		return auxiliaryData.tip;
	}
}
