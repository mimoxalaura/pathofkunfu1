using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIUIMiJuanNpc : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("Main/ZsHorizontalScrollView/Horizontal/Content")]
	private Transform m_zsTran;

	[SerializeField]
	[BindField("Main/Zan")]
	private Transform m_wxzCwTran;

	[SerializeField]
	[BindField("Main/WuXingZhi/UIProgressBar")]
	private UIProgressBar m_wxzBar;

	[SerializeField]
	[BindField("Main/WuXingZhi/UIProgressBar/Percent")]
	private Text m_wxzNum;

	[SerializeField]
	[BindField("Main/XlTip")]
	private GameObject m_noMiJuan;

	private bool[] isSkill = new bool[10];

	private int m_maxWxz;

	private int m_nowWxz;

	private int m_mfCaoWeiNum;

	private NPCData m_nPCData = new NPCData();

	private void OnEnable()
	{
	}

	public void SetData(NPCData data)
	{
		m_nPCData = data;
		Singleton<UIRoleAttributeDataManager>.Instance.SetNpcAttributeData(m_nPCData);
		m_maxWxz = m_nPCData.WxNum;
		m_nowWxz = m_nPCData.MiJuanWuXingZhi;
		SetAllSkillData();
		SetMySkillData();
		SetBar();
	}

	private void SetAllSkillData()
	{
		Dictionary<int, MiJuanData> dataList = Singleton<GDataManager>.Instance.m_miJuanDataDic;
		List<int> mjIdList = new List<int>();
		if (m_nPCData.m_allMinJuan == null)
		{
			m_nPCData.m_allMinJuan = new List<int>();
		}
		mjIdList.AddRange(m_nPCData.m_allMinJuan);
		int num = 0;
		m_zsTran.SimplePool(mjIdList.Count, delegate(Transform item, int index)
		{
			num++;
			int key = mjIdList[index];
			item.name = key.ToString();
			item.GetComponent<UIMiJuanIem>().SetUiData(dataList[key]);
			TipsShowContect tipsShowContect = new TipsShowContect();
			if (tipsShowContect != null)
			{
				tipsShowContect.m_title = dataList[key].name;
				tipsShowContect.m_content = dataList[key].textEffect + "\n" + $"悟性值要求：{dataList[key].cost}";
				item.transform.FindChildByName("GoBtn").GetComponent<CommonTips>().SetUiData(tipsShowContect);
			}
		});
		m_noMiJuan.SetActive(num == 0);
	}

	private void SetBar()
	{
		m_wxzBar.Value = (float)m_nowWxz * 1f / (float)m_maxWxz;
		m_wxzNum.text = $"{m_nowWxz}/{m_maxWxz}";
	}

	private void SetMySkillData()
	{
		m_mfCaoWeiNum = 0;
		m_nowWxz = m_nPCData.MiJuanWuXingZhi;
		Dictionary<int, MiJuanCaoData> dataList = Singleton<GDataManager>.Instance.m_miJuanCaoDataDic;
		Dictionary<int, MiJuanData> dataList_m = Singleton<GDataManager>.Instance.m_miJuanDataDic;
		List<int> mjIdList = new List<int>();
		foreach (int key in dataList.Keys)
		{
			mjIdList.Add(key);
		}
		if (m_nPCData.MiJuanDic == null)
		{
			m_nPCData.MiJuanDic = new Dictionary<int, int>();
		}
		bool tfUs = true;
		float move = 110f;
		foreach (int key2 in dataList.Keys)
		{
			if (dataList[key2].tfId != 0)
			{
				_ = dataList[key2].tfId;
			}
		}
		int miJuanCaoWei = m_nPCData.MiJuanCaoWei;
		m_wxzCwTran.SimplePool(mjIdList.Count, delegate(Transform item, int index)
		{
			item.name = index.ToString();
			item.localPosition = new Vector3((float)index * move, 0f, 0f);
			if (dataList[mjIdList[index]].wxz == 0)
			{
				item.transform.FindChildByName("Open").gameObject.SetActive(value: true);
				item.transform.FindChildByName("Close").gameObject.SetActive(value: false);
				m_mfCaoWeiNum++;
			}
			else if (tfUs)
			{
				tfUs = false;
				item.transform.FindChildByName("Open").gameObject.SetActive(value: true);
				item.transform.FindChildByName("Close").gameObject.SetActive(value: false);
			}
			else if (miJuanCaoWei > 0)
			{
				miJuanCaoWei--;
				item.transform.FindChildByName("Open").gameObject.SetActive(value: true);
				item.transform.FindChildByName("Close").gameObject.SetActive(value: false);
			}
			else
			{
				item.transform.FindChildByName("Open").gameObject.SetActive(value: false);
				item.transform.FindChildByName("Close").gameObject.SetActive(value: true);
			}
			if (m_nPCData.MiJuanDic.ContainsKey(index + 1) && m_nPCData.MiJuanDic[index + 1] != 0)
			{
				m_nowWxz += dataList_m[m_nPCData.MiJuanDic[index + 1]].cost;
				item.transform.FindChildByName("Open/Zan_1item").gameObject.SetActive(value: true);
				item.transform.FindChildByName("Open/Zan_1item/name").GetComponent<Text>().text = dataList_m[m_nPCData.MiJuanDic[index + 1]].name;
				item.transform.FindChildByName("Open/Zan_1item/icon").GetComponent<Image>().sprite = MonoSingleton<ResManager>.Instance.GetSpriteByAtlasName("Skill", dataList_m[m_nPCData.MiJuanDic[index + 1]].id.ToString());
			}
			else
			{
				item.transform.FindChildByName("Open/Zan_1item").gameObject.SetActive(value: false);
			}
		});
	}

	public void OnCPointerSkillEnter(GameObject obj)
	{
		int result = 0;
		int.TryParse(obj.name, out result);
		for (int i = 0; i < isSkill.Length; i++)
		{
			isSkill[i] = false;
		}
		isSkill[result] = true;
	}

	public void OnCPointerSkillExit()
	{
		for (int i = 0; i < isSkill.Length; i++)
		{
			isSkill[i] = false;
		}
	}
}
