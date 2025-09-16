using System.Collections.Generic;
using GProject.Data;
using UnityEngine;
using UnityEngine.UI;

public class UIWuXNpc : ViewMonoBehaviour
{
	[SerializeField]
	private Button[] m_wuXStyle_Btn;

	[SerializeField]
	[BindField("Main")]
	private GameObject m_main;

	[SerializeField]
	[BindField("Zi")]
	private GameObject m_zi;

	[SerializeField]
	[BindField("Zi/WxVerticalScrollView/Viewport/Content")]
	private Transform m_wxTran;

	[SerializeField]
	[BindField("Zi/XjHorizontalScrollView/Horizontal/Content")]
	private Transform m_xjTran;

	[SerializeField]
	[BindField("Zi/ZsHorizontalScrollView/Horizontal/Content")]
	private Transform m_zsTran;

	[SerializeField]
	[BindField("Zi/TyHorizontalScrollView/Horizontal/Content")]
	private Transform m_tyTran;

	[SerializeField]
	[BindField("Zi/BackBtn")]
	private Button m_ziCloseBtn;

	[SerializeField]
	[BindField("Zi/Name")]
	private Text m_ziName;

	[SerializeField]
	[BindField("Zi/WxName")]
	private Text m_wxName;

	[SerializeField]
	[BindField("Zi/Tip")]
	private Text m_wxTip;

	[SerializeField]
	[BindField("Main/NowWx/1/Name")]
	private Text m_wgName;

	[SerializeField]
	[BindField("Main/NowWx/2/Name")]
	private Text m_ngName;

	[SerializeField]
	[BindField("Main/NowWx/3/Name")]
	private Text m_qgName;

	[SerializeField]
	[BindField("Main/NowWx/1/icon")]
	private Image m_wgIcon;

	[SerializeField]
	[BindField("Main/NowWx/2/icon")]
	private Image m_ngIcon;

	[SerializeField]
	[BindField("Main/NowWx/3/icon")]
	private Image m_qgIcon;

	[SerializeField]
	[BindField("Zi/Wx/Wx_1")]
	private Button m_buttonYao1;

	[SerializeField]
	[BindField("Zi/Wx/Wx_2")]
	private Button m_buttonYao2;

	[SerializeField]
	[BindField("Zi/Wx/Wx_3")]
	private Button m_buttonYao3;

	[SerializeField]
	[BindField("Zi/Wx/Wx_4")]
	private Button m_buttonYaoR;

	[SerializeField]
	[BindField("Zi/Wx/Wx_5")]
	private Button m_buttonYaoF;

	[SerializeField]
	[BindField("Zi/Wx/Wx_6")]
	private Button m_buttonYaoNg;

	[SerializeField]
	[BindField("Zi/Wx/Wx_7")]
	private Button m_buttonYaoQg;

	[SerializeField]
	[BindField("Zi/Xj/Xj_1")]
	private Button m_buttonXj1;

	[SerializeField]
	[BindField("Zi/Xj/Xj_2")]
	private Button m_buttonXj2;

	[SerializeField]
	[BindField("Zi/Xj/Xj_3")]
	private Button m_buttonXj3;

	[SerializeField]
	[BindField("Zi/Wx/LockBtn")]
	private Button m_buttonLock;

	[SerializeField]
	[BindField("Zi/Wx/Wx_1item")]
	private UIWuZsXIem m_buttonWx_1item;

	[SerializeField]
	[BindField("Zi/Wx/Wx_2item")]
	private UIWuZsXIem m_buttonWx_2item;

	[SerializeField]
	[BindField("Zi/Wx/Wx_3item")]
	private UIWuZsXIem m_buttonWx_3item;

	[SerializeField]
	[BindField("Zi/Wx/Wx_4item")]
	private UIWuZsXIem m_buttonWx_4item;

	[SerializeField]
	[BindField("Zi/Wx/Wx_5item")]
	private UIWuZsXIem m_buttonWx_5item;

	[SerializeField]
	[BindField("Zi/Wx/Wx_6item")]
	private UIWuZsXIem m_buttonWx_6item;

	[SerializeField]
	[BindField("Zi/Wx/Wx_7item")]
	private UIWuZsXIem m_buttonWx_7item;

	[SerializeField]
	[BindField("Zi/Xj/Xj_1item")]
	private GameObject m_buttonXj_1item;

	[SerializeField]
	[BindField("Zi/Xj/Xj_2item")]
	private GameObject m_buttonXj_2item;

	[SerializeField]
	[BindField("Zi/Xj/Xj_3item")]
	private GameObject m_buttonXj_3item;

	private string[] m_myTips = new string[8] { "拳脚", "轻刃", "重刃", "长兵", "奇门", "扇法", "内功", "轻功" };

	private List<GameObject> m_allObjListWx = new List<GameObject>();

	private List<GameObject> m_allObjListZs = new List<GameObject>();

	private List<GameObject> m_allObjListXj = new List<GameObject>();

	private bool[] isSkill = new bool[10];

	private List<string> m_tySkillId = new List<string>();

	private List<int> m_nowXjIdList = new List<int>();

	private NPCData m_nPCData = new NPCData();

	private void Start()
	{
		m_wuXStyle_Btn[0].onClick.AddListener(delegate
		{
			m_main.SetActive(value: false);
			m_zi.SetActive(value: true);
			SetZiData(0);
		});
		m_wuXStyle_Btn[1].onClick.AddListener(delegate
		{
			m_main.SetActive(value: false);
			m_zi.SetActive(value: true);
			SetZiData(1);
		});
		m_wuXStyle_Btn[2].onClick.AddListener(delegate
		{
			m_main.SetActive(value: false);
			m_zi.SetActive(value: true);
			SetZiData(2);
		});
		m_wuXStyle_Btn[3].onClick.AddListener(delegate
		{
			m_main.SetActive(value: false);
			m_zi.SetActive(value: true);
			SetZiData(3);
		});
		m_wuXStyle_Btn[4].onClick.AddListener(delegate
		{
			m_main.SetActive(value: false);
			m_zi.SetActive(value: true);
			SetZiData(4);
		});
		m_wuXStyle_Btn[5].onClick.AddListener(delegate
		{
			m_main.SetActive(value: false);
			m_zi.SetActive(value: true);
			SetZiData(5);
		});
		m_wuXStyle_Btn[6].onClick.AddListener(delegate
		{
			m_main.SetActive(value: false);
			m_zi.SetActive(value: true);
			SetZiData(6);
		});
		m_wuXStyle_Btn[7].onClick.AddListener(delegate
		{
			m_main.SetActive(value: false);
			m_zi.SetActive(value: true);
			SetZiData(7);
		});
		m_ziCloseBtn.onClick.AddListener(delegate
		{
			SetMySkillShow();
			m_main.SetActive(value: true);
			m_zi.SetActive(value: false);
		});
		SetSkillData();
		SetMySkillShow();
	}

	public void SetData(NPCData data)
	{
		m_nPCData = data;
		Singleton<UIRoleAttributeDataManager>.Instance.SetNpcAttributeData(m_nPCData);
		SetSkillData();
		SetMySkillShow();
	}

	private void SetZiData(int k)
	{
		m_ziName.text = m_myTips[k];
		m_allObjListWx.Clear();
		Dictionary<int, BattleWuxueToSkillData> dataList = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
		if (m_nPCData.m_allSkillList == null)
		{
			m_nPCData.m_allSkillList = new Dictionary<int, List<string>>();
		}
		if (m_nPCData.m_myWxSkillList != null)
		{
			foreach (int key2 in m_nPCData.m_myWxSkillList.Keys)
			{
				if (dataList.ContainsKey(key2))
				{
					m_nPCData.m_allSkillList[key2] = dataList[key2].GetListSkill();
				}
			}
		}
		SetSkillData();
		List<int> WxList = new List<int>();
		foreach (int key3 in m_nPCData.m_allSkillList.Keys)
		{
			if (dataList.ContainsKey(key3) && dataList[key3].weapon == (k + 1).ToString())
			{
				WxList.Add(key3);
			}
		}
		m_wxTran.SimplePool(WxList.Count, delegate(Transform item, int index)
		{
			item.transform.FindChildByName("name").GetComponent<Text>().text = dataList[WxList[index]].name;
			if (index == 0)
			{
				item.transform.FindChildByName("Select").gameObject.SetActive(value: true);
				GoBtnWxZs(WxList[index]);
				m_wxName.text = dataList[WxList[index]].name;
				m_wxTip.text = dataList[WxList[index]].des;
			}
			else
			{
				item.transform.FindChildByName("Select").gameObject.SetActive(value: false);
			}
			item.transform.FindChildByName("GoBtn").GetComponent<Button>().onClick.AddListener(delegate
			{
				for (int i = 0; i < m_allObjListWx.Count; i++)
				{
					m_allObjListWx[i].transform.FindChildByName("Select").gameObject.SetActive(value: false);
				}
				item.transform.FindChildByName("Select").gameObject.SetActive(value: true);
				GoBtnWxZs(WxList[index]);
				m_wxName.text = dataList[WxList[index]].name;
				m_wxTip.text = dataList[WxList[index]].des;
			});
			m_allObjListWx.Add(item.gameObject);
		});
		m_zsTran.gameObject.SetActive(WxList.Count != 0);
		m_tySkillId.Clear();
		List<string> TyList = new List<string>();
		Dictionary<string, BattleSkillData> dataList_zs = Singleton<GDataManager>.Instance.dicBattleSkillData;
		if (m_nPCData.m_tongYongZhaoShi == null)
		{
			m_nPCData.m_tongYongZhaoShi = new List<string>();
			if (!string.IsNullOrEmpty(m_nPCData.m_tongyongR))
			{
				m_nPCData.m_tongYongZhaoShi.Add(m_nPCData.m_tongyongR);
			}
			if (!string.IsNullOrEmpty(m_nPCData.m_tongyongF))
			{
				m_nPCData.m_tongYongZhaoShi.Add(m_nPCData.m_tongyongF);
			}
		}
		foreach (int key4 in dataList.Keys)
		{
			if (!(dataList[key4].weapon == (k + 1).ToString()))
			{
				continue;
			}
			if (string.IsNullOrEmpty(dataList[key4].NomalSkill))
			{
				break;
			}
			string[] array = dataList[key4].NomalSkill.Split(";");
			for (int num = 0; num < array.Length; num++)
			{
				if (m_nPCData.m_tongYongZhaoShi.Contains(array[num]))
				{
					TyList.Add(array[num]);
				}
			}
			break;
		}
		m_tySkillId = new List<string>(TyList);
		m_tyTran.SimplePool(TyList.Count, delegate(Transform item, int index)
		{
			if (dataList_zs.ContainsKey(TyList[index].ToString()))
			{
				string key = (item.name = TyList[index]);
				if (dataList_zs.ContainsKey(key))
				{
					item.GetComponent<UIWuZsXIem>().SetUiData(dataList_zs[key]);
				}
				m_allObjListZs.Add(item.gameObject);
				TipsShowContect tipsShowContect = new TipsShowContect();
				if (tipsShowContect != null)
				{
					tipsShowContect.m_title = dataList_zs[key].SkillName;
					tipsShowContect.m_content = dataList_zs[key].Des;
					item.transform.FindChildByName("GoBtn").GetComponent<CommonTips>().SetUiData(tipsShowContect);
				}
			}
		});
		SetXinJueOtherData();
	}

	private void SetXinJueOtherData()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.m_allXinJue == null)
		{
			playerData.m_allXinJue = new List<int>();
		}
		m_nowXjIdList = new List<int>(playerData.m_allXinJue);
		Dictionary<int, BattleXinJueData> xinJueList = Singleton<GDataManager>.Instance.dicBattleXinJueData;
		m_xjTran.SimplePool(playerData.m_allXinJue.Count, delegate(Transform item, int index)
		{
			item.transform.localScale = new Vector3(0.85f, 0.85f, 0.85f);
			BattleXinJueData battleXinJueData = xinJueList[m_nowXjIdList[index]];
			item.name = battleXinJueData.ID.ToString();
			item.GetComponent<CommoneIconShow>().SetUiData("Skill", battleXinJueData.ID.ToString(), battleXinJueData.name);
			TipsShowContect tipsShowContect = new TipsShowContect();
			if (tipsShowContect != null)
			{
				tipsShowContect.m_title = battleXinJueData.name;
				tipsShowContect.m_content = battleXinJueData.des;
				item.transform.FindChildByName("GoBtn").GetComponent<CommonTips>().SetUiData(tipsShowContect);
			}
		});
	}

	private void GoBtnWxZs(int id)
	{
		m_allObjListZs.Clear();
		if (m_nPCData.m_allSkillList == null)
		{
			m_nPCData.m_allSkillList = new Dictionary<int, List<string>>();
		}
		Dictionary<string, BattleSkillData> dataList = Singleton<GDataManager>.Instance.dicBattleSkillData;
		Dictionary<int, BattleWuxueToSkillData> dicBattleWuxueToSkillData = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
		if (m_nPCData.m_myWxSkillList.ContainsKey(id))
		{
			m_nPCData.m_myWxSkillList = new Dictionary<int, Dictionary<int, string>>(m_nPCData.m_myWxSkillList);
		}
		else
		{
			m_nPCData.m_myWxSkillList = new Dictionary<int, Dictionary<int, string>>();
		}
		SetSkillData();
		foreach (int key in m_nPCData.m_allSkillList.Keys)
		{
			if (key != id)
			{
				continue;
			}
			string[] array = dicBattleWuxueToSkillData[id].Skill.Split(';');
			List<string> zsList = new List<string>();
			new List<string>();
			for (int i = 0; i < array.Length; i++)
			{
				if (!m_nPCData.m_allSkillList[key].Contains(array[i]))
				{
					zsList.Add(array[i]);
				}
			}
			int itemNum = m_nPCData.m_allSkillList[key].Count;
			m_zsTran.SimplePool(itemNum + zsList.Count, delegate(Transform item, int index)
			{
				if (index <= itemNum - 1)
				{
					string text = m_nPCData.m_allSkillList[key][index].ToString();
					item.name = text.ToString();
					if (dataList.ContainsKey(text))
					{
						item.GetComponent<UIWuZsXIem>().SetUiData(dataList[text]);
					}
					m_allObjListZs.Add(item.gameObject);
					TipsShowContect tipsShowContect = new TipsShowContect();
					if (tipsShowContect != null)
					{
						AttributeData jingjieData = Singleton<UIRoleAttributeDataManager>.Instance.GetJingjieData(dataList[text].attribute);
						if (jingjieData != null)
						{
							tipsShowContect.m_content = dataList[text].Des + "\n\n" + $"境界要求:{jingjieData.name}";
						}
						tipsShowContect.m_title = dataList[text].SkillName;
						item.transform.FindChildByName("GoBtn").GetComponent<CommonTips>().SetUiData(tipsShowContect);
					}
				}
				else
				{
					if (dataList.ContainsKey(zsList[index - itemNum]))
					{
						item.transform.FindChildByName("name").GetComponent<Text>().text = dataList[zsList[index - itemNum]].SkillName;
					}
					item.transform.FindChildByName("lock").gameObject.SetActive(value: true);
				}
			});
			break;
		}
	}

	private void SetSkillData()
	{
		Dictionary<string, BattleSkillData> dicBattleSkillData = Singleton<GDataManager>.Instance.dicBattleSkillData;
		if (m_nPCData.m_tongyongR == null)
		{
			m_nPCData.m_tongyongR = "0";
		}
		if (m_nPCData.m_tongyongF == null)
		{
			m_nPCData.m_tongyongF = "0";
		}
		m_buttonWx_1item.gameObject.SetActive(value: false);
		m_buttonWx_2item.gameObject.SetActive(value: false);
		m_buttonWx_3item.gameObject.SetActive(value: false);
		m_buttonWx_4item.gameObject.SetActive(value: false);
		m_buttonWx_5item.gameObject.SetActive(value: false);
		m_buttonWx_6item.gameObject.SetActive(value: false);
		m_buttonWx_7item.gameObject.SetActive(value: false);
		if (m_nPCData.m_myWxSkillList == null)
		{
			m_nPCData.m_myWxSkillList = new Dictionary<int, Dictionary<int, string>>();
		}
		else
		{
			foreach (int key4 in m_nPCData.m_myWxSkillList.Keys)
			{
				foreach (int key5 in m_nPCData.m_myWxSkillList[key4].Keys)
				{
					if (key5 == 1 && m_nPCData.m_myWxSkillList[key4][key5] != "0")
					{
						string key = m_nPCData.m_myWxSkillList[key4][key5].ToString();
						if (dicBattleSkillData.ContainsKey(key))
						{
							m_buttonWx_1item.GetComponent<UIWuZsXIem>().SetUiData(dicBattleSkillData[key]);
							m_buttonWx_1item.gameObject.SetActive(value: true);
						}
					}
					if (key5 == 2 && m_nPCData.m_myWxSkillList[key4][key5] != "0")
					{
						string key2 = m_nPCData.m_myWxSkillList[key4][key5].ToString();
						if (dicBattleSkillData.ContainsKey(key2))
						{
							m_buttonWx_2item.GetComponent<UIWuZsXIem>().SetUiData(dicBattleSkillData[key2]);
							m_buttonWx_2item.gameObject.SetActive(value: true);
						}
					}
					if (key5 == 3 && m_nPCData.m_myWxSkillList[key4][key5] != "0")
					{
						string key3 = m_nPCData.m_myWxSkillList[key4][key5].ToString();
						if (dicBattleSkillData.ContainsKey(key3))
						{
							m_buttonWx_3item.GetComponent<UIWuZsXIem>().SetUiData(dicBattleSkillData[key3]);
							m_buttonWx_3item.gameObject.SetActive(value: true);
						}
					}
				}
			}
		}
		if (m_nPCData.m_tongyongR != "0" && dicBattleSkillData.ContainsKey(m_nPCData.m_tongyongR.ToString()))
		{
			m_buttonWx_4item.GetComponent<UIWuZsXIem>().SetUiData(dicBattleSkillData[m_nPCData.m_tongyongR.ToString()]);
			m_buttonWx_4item.gameObject.SetActive(value: true);
		}
		if (m_nPCData.m_tongyongF != "0" && dicBattleSkillData.ContainsKey(m_nPCData.m_tongyongF.ToString()))
		{
			m_buttonWx_5item.GetComponent<UIWuZsXIem>().SetUiData(dicBattleSkillData[m_nPCData.m_tongyongF.ToString()]);
			m_buttonWx_5item.gameObject.SetActive(value: true);
		}
		if (m_nPCData.m_myNxSkillList != null && m_nPCData.m_myNxSkillList.Count != 0)
		{
			foreach (int key6 in m_nPCData.m_myNxSkillList.Keys)
			{
				if (dicBattleSkillData.ContainsKey(m_nPCData.m_myNxSkillList[key6].ToString()))
				{
					m_buttonWx_6item.GetComponent<UIWuZsXIem>().SetUiData(dicBattleSkillData[m_nPCData.m_myNxSkillList[key6].ToString()]);
					m_buttonWx_6item.gameObject.SetActive(value: true);
				}
			}
		}
		if (m_nPCData.m_myQgSkillList == null || m_nPCData.m_myQgSkillList.Count == 0)
		{
			return;
		}
		foreach (int key7 in m_nPCData.m_myQgSkillList.Keys)
		{
			if (dicBattleSkillData.ContainsKey(m_nPCData.m_myQgSkillList[key7].ToString()))
			{
				m_buttonWx_7item.GetComponent<UIWuZsXIem>().SetUiData(dicBattleSkillData[m_nPCData.m_myQgSkillList[key7].ToString()]);
				m_buttonWx_7item.gameObject.SetActive(value: true);
			}
		}
	}

	private void SetMySkillShow()
	{
		Dictionary<int, BattleWuxueToSkillData> dicBattleWuxueToSkillData = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
		if (m_nPCData.m_myNxSkillList != null && m_nPCData.m_myNxSkillList.Count > 0)
		{
			foreach (int key in m_nPCData.m_myNxSkillList.Keys)
			{
				m_ngName.text = dicBattleWuxueToSkillData[key].name;
				Singleton<GDataManager>.Instance.LoadIcon(m_ngIcon, dicBattleWuxueToSkillData[key].icon);
				m_ngIcon.gameObject.SetActive(value: true);
			}
		}
		else
		{
			m_ngName.text = "";
			m_ngIcon.gameObject.SetActive(value: false);
		}
		if (m_nPCData.m_myQgSkillList != null && m_nPCData.m_myQgSkillList.Count > 0)
		{
			foreach (int key2 in m_nPCData.m_myQgSkillList.Keys)
			{
				m_qgName.text = dicBattleWuxueToSkillData[key2].name;
				Singleton<GDataManager>.Instance.LoadIcon(m_qgIcon, dicBattleWuxueToSkillData[key2].icon);
				m_qgIcon.gameObject.SetActive(value: true);
			}
		}
		else
		{
			m_qgName.text = "";
			m_qgIcon.gameObject.SetActive(value: false);
		}
		if (m_nPCData.m_myWxSkillList != null && m_nPCData.m_myWxSkillList.Count > 0)
		{
			foreach (int key3 in m_nPCData.m_myWxSkillList.Keys)
			{
				m_wgName.text = dicBattleWuxueToSkillData[key3].name;
				Singleton<GDataManager>.Instance.LoadIcon(m_wgIcon, dicBattleWuxueToSkillData[key3].icon);
				m_wgIcon.gameObject.SetActive(value: true);
			}
			return;
		}
		m_wgName.text = "";
		m_wgIcon.gameObject.SetActive(value: false);
	}

	public void OnCPointerSkillEnter(int id)
	{
		for (int i = 0; i < isSkill.Length; i++)
		{
			isSkill[i] = false;
		}
		isSkill[id] = true;
	}

	public void OnCPointerSkillExit()
	{
		for (int i = 0; i < isSkill.Length; i++)
		{
			isSkill[i] = false;
		}
	}
}
