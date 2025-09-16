using System.Collections.Generic;
using System.Linq;
using ActionFrame.Runtime;
using UnityEngine;
using UnityEngine.UI;

public class UIGameLiChangSelect : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("bgImage/BackBtn")]
	private Button m_backBtn;

	[SerializeField]
	[BindField("bgImage/nextBtn")]
	private Button m_nextBtn;

	[SerializeField]
	[BindField("bgImage/CzBtn")]
	private Button m_czBtn;

	[SerializeField]
	[BindField("bgImage/YesBtn")]
	private Button m_yesBtn;

	[SerializeField]
	[BindField("bgImage/Wl/Left")]
	private Button m_wlLeftBtn;

	[SerializeField]
	[BindField("bgImage/Wl/Right")]
	private Button m_wlRightBtn;

	[SerializeField]
	[BindField("bgImage/Jg/Left")]
	private Button m_jgLeftBtn;

	[SerializeField]
	[BindField("bgImage/Jg/Right")]
	private Button m_jgRightBtn;

	[SerializeField]
	[BindField("bgImage/Sf/Left")]
	private Button m_sfLeftBtn;

	[SerializeField]
	[BindField("bgImage/Sf/Right")]
	private Button m_sfRightBtn;

	[SerializeField]
	[BindField("bgImage/Nx/Left")]
	private Button m_nxLeftBtn;

	[SerializeField]
	[BindField("bgImage/Nx/Right")]
	private Button m_nxRightBtn;

	[SerializeField]
	[BindField("bgImage/Wx/Left")]
	private Button m_wxLeftBtn;

	[SerializeField]
	[BindField("bgImage/Wx/Right")]
	private Button m_wxRightBtn;

	[SerializeField]
	[BindField("bgImage/List")]
	private Transform m_list;

	[SerializeField]
	[BindField("bgImage/List/Item")]
	private GameObject m_listItem;

	[SerializeField]
	[BindField("bgImage/Sx/num")]
	private Text m_xsNum;

	[SerializeField]
	[BindField("bgImage/Sx/Wl/Num")]
	private Text m_wlNum;

	[SerializeField]
	[BindField("bgImage/Sx/Jg/Num")]
	private Text m_jgNum;

	[SerializeField]
	[BindField("bgImage/Sx/Sf/Num")]
	private Text m_sfNum;

	[SerializeField]
	[BindField("bgImage/Sx/Nx/Num")]
	private Text m_nxNum;

	[SerializeField]
	[BindField("bgImage/Sx/Wx/Num")]
	private Text m_wxNum;

	[SerializeField]
	[BindField("bgImage/Sx/Wl/Name")]
	private CommonTips ct_Wl;

	[SerializeField]
	[BindField("bgImage/Sx/Jg/Name")]
	private CommonTips ct_Jg;

	[SerializeField]
	[BindField("bgImage/Sx/Sf/Name")]
	private CommonTips ct_Sf;

	[SerializeField]
	[BindField("bgImage/Sx/Nx/Name")]
	private CommonTips ct_Nx;

	[SerializeField]
	[BindField("bgImage/Sx/Wx/Name")]
	private CommonTips ct_Wx;

	[SerializeField]
	[BindField("bgImage/Sx/Wl/tip")]
	private Text m_tip1;

	[SerializeField]
	[BindField("bgImage/Sx/Jg/tip")]
	private Text m_tip2;

	[SerializeField]
	[BindField("bgImage/Sx/Sf/tip")]
	private Text m_tip3;

	[SerializeField]
	[BindField("bgImage/Sx/Nx/tip")]
	private Text m_tip4;

	[SerializeField]
	[BindField("bgImage/Sx/Wx/tip")]
	private Text m_tip5;

	[SerializeField]
	[BindField("bgImage/Zz")]
	private UIZzReset ZzReset;

	private int m_mySxNum;

	public Dictionary<int, LichangData> m_sxDataList;

	private int m_wlNums;

	private int m_jgNums;

	private int m_sfNums;

	private int m_nxNums;

	private int m_wxNums;

	private int m_maxNum;

	private void Awake()
	{
		m_mySxNum = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[25].c1;
		m_maxNum = m_mySxNum;
		m_sxDataList = Singleton<GDataManager>.Instance.m_lichangDataDic;
	}

	private void Start()
	{
		InitUiData();
	}

	private void InitUiData()
	{
		InitSxData();
		Toggle toggle = null;
		foreach (int key in m_sxDataList.Keys)
		{
			GameObject gameObject = Object.Instantiate(m_listItem);
			gameObject.transform.SetParent(m_list, worldPositionStays: false);
			Transform spineEffect = gameObject.transform.Find("img_Normal/img_Select/UILiChangSelect");
			if (spineEffect != null)
			{
				spineEffect.gameObject.SetActive(value: false);
			}
			UIGameLiChangItem component = gameObject.GetComponent<UIGameLiChangItem>();
			if ((bool)component)
			{
				component.SetUiData(m_sxDataList[key]);
			}
			gameObject.SetActive(value: true);
			gameObject.name = m_sxDataList[key].id.ToString();
			Toggle myToggle = gameObject.GetComponent<Toggle>();
			int curKey = key;
			myToggle.onValueChanged.AddListener(delegate(bool isOn)
			{
				if (spineEffect != null)
				{
					spineEffect.gameObject.SetActive(isOn);
				}
				OnToggleClick(myToggle, isOn, curKey);
			});
			if (key == 4)
			{
				toggle = myToggle;
			}
		}
		if (toggle != null)
		{
			toggle.isOn = true;
			toggle.onValueChanged.Invoke(arg0: true);
		}
		m_czBtn.onClick.AddListener(InitSxData);
		m_backBtn.onClick.AddListener(delegate
		{
			UIManager.Instance.CloseUI<UIGameLiChangSelect>();
			UIManager.Instance.OpenUI<UIGameInbornSelect>();
		});
		m_nextBtn.onClick.AddListener(delegate
		{
			if (m_mySxNum > 0)
			{
				if (WordManager.Singleton.Open)
				{
					UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.GetWord(633), 0L);
				}
				else
				{
					UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("AttributeMaxNumTipTxt"), 0L);
				}
			}
			else if (ZzReset.Confirm(Singleton<CreateRoleDataManager>.Instance.CreateRolePlayer))
			{
				Singleton<GDataManager>.Instance.dicAptitudeData.Values.ToList();
				PlayerData createRolePlayer = Singleton<CreateRoleDataManager>.Instance.CreateRolePlayer;
				createRolePlayer.attributeWl_Start = m_wlNums;
				createRolePlayer.attributeSf_Start = m_sfNums;
				createRolePlayer.attributeJg_Start = m_jgNums;
				createRolePlayer.attributeNx_Start = m_nxNums;
				createRolePlayer.attributeWx_Start = m_wxNums;
				UIManager.Instance.CloseUI<UIGameLiChangSelect>();
				UIManager.Instance.OpenUI<UIGameLvSelect>();
			}
		});
		InitSxBtnData();
		Dictionary<int, TipsData> tipsDataDic = Singleton<GDataManager>.Instance.m_tipsDataDic;
		m_tip1.text = tipsDataDic[1].tip;
		m_tip2.text = tipsDataDic[2].tip;
		m_tip3.text = tipsDataDic[3].tip;
		m_tip4.text = tipsDataDic[4].tip;
		m_tip5.text = tipsDataDic[5].tip;
	}

	private void InitSxBtnData()
	{
		m_wlLeftBtn.onClick.AddListener(delegate
		{
			if (m_wlNums > 0)
			{
				m_wlNums--;
				m_mySxNum++;
				m_wlNum.text = m_wlNums.ToString();
				m_xsNum.text = m_mySxNum.ToString();
			}
		});
		m_wlRightBtn.onClick.AddListener(delegate
		{
			if (m_wlNums < m_maxNum && m_mySxNum > 0)
			{
				m_wlNums++;
				m_mySxNum--;
				m_wlNum.text = m_wlNums.ToString();
				m_xsNum.text = m_mySxNum.ToString();
			}
		});
		m_jgLeftBtn.onClick.AddListener(delegate
		{
			if (m_jgNums > 0)
			{
				m_jgNums--;
				m_mySxNum++;
				m_jgNum.text = m_jgNums.ToString();
				m_xsNum.text = m_mySxNum.ToString();
			}
		});
		m_jgRightBtn.onClick.AddListener(delegate
		{
			if (m_jgNums < m_maxNum && m_mySxNum > 0)
			{
				m_jgNums++;
				m_mySxNum--;
				m_jgNum.text = m_jgNums.ToString();
				m_xsNum.text = m_mySxNum.ToString();
			}
		});
		m_sfLeftBtn.onClick.AddListener(delegate
		{
			if (m_sfNums > 0)
			{
				m_sfNums--;
				m_mySxNum++;
				m_sfNum.text = m_sfNums.ToString();
				m_xsNum.text = m_mySxNum.ToString();
			}
		});
		m_sfRightBtn.onClick.AddListener(delegate
		{
			if (m_sfNums < m_maxNum && m_mySxNum > 0)
			{
				m_sfNums++;
				m_mySxNum--;
				m_sfNum.text = m_sfNums.ToString();
				m_xsNum.text = m_mySxNum.ToString();
			}
		});
		m_nxLeftBtn.onClick.AddListener(delegate
		{
			if (m_nxNums > 0)
			{
				m_nxNums--;
				m_mySxNum++;
				m_nxNum.text = m_nxNums.ToString();
				m_xsNum.text = m_mySxNum.ToString();
			}
		});
		m_nxRightBtn.onClick.AddListener(delegate
		{
			if (m_nxNums < m_maxNum && m_mySxNum > 0)
			{
				m_nxNums++;
				m_mySxNum--;
				m_nxNum.text = m_nxNums.ToString();
				m_xsNum.text = m_mySxNum.ToString();
			}
		});
		m_wxLeftBtn.onClick.AddListener(delegate
		{
			if (m_wxNums > 0)
			{
				m_wxNums--;
				m_mySxNum++;
				m_wxNum.text = m_wxNums.ToString();
				m_xsNum.text = m_mySxNum.ToString();
			}
		});
		m_wxRightBtn.onClick.AddListener(delegate
		{
			if (m_wxNums < m_maxNum && m_mySxNum > 0)
			{
				m_wxNums++;
				m_mySxNum--;
				m_wxNum.text = m_wxNums.ToString();
				m_xsNum.text = m_mySxNum.ToString();
			}
		});
		if (WordManager.Singleton.Open)
		{
			TipsShowContect tipsShowContect = new TipsShowContect();
			tipsShowContect.m_title = WordManager.Singleton.GetWord(58);
			tipsShowContect.m_content = GetTipsContent("武力");
			ct_Wl.SetUiData(tipsShowContect);
			tipsShowContect = new TipsShowContect();
			tipsShowContect.m_title = WordManager.Singleton.GetWord(59);
			tipsShowContect.m_content = GetTipsContent("筋骨");
			ct_Jg.SetUiData(tipsShowContect);
			tipsShowContect = new TipsShowContect();
			tipsShowContect.m_title = WordManager.Singleton.GetWord(60);
			tipsShowContect.m_content = GetTipsContent("身法");
			ct_Sf.SetUiData(tipsShowContect);
			tipsShowContect = new TipsShowContect();
			tipsShowContect.m_title = WordManager.Singleton.GetWord(61);
			tipsShowContect.m_content = GetTipsContent("内息");
			ct_Nx.SetUiData(tipsShowContect);
			tipsShowContect = new TipsShowContect();
			tipsShowContect.m_title = WordManager.Singleton.GetWord(62);
			tipsShowContect.m_content = GetTipsContent("悟性");
			ct_Wx.SetUiData(tipsShowContect);
		}
		else
		{
			TipsShowContect tipsShowContect2 = new TipsShowContect();
			tipsShowContect2.m_title = "武力";
			tipsShowContect2.m_content = GetTipsContent("武力");
			ct_Wl.SetUiData(tipsShowContect2);
			tipsShowContect2 = new TipsShowContect();
			tipsShowContect2.m_title = "筋骨";
			tipsShowContect2.m_content = GetTipsContent("筋骨");
			ct_Jg.SetUiData(tipsShowContect2);
			tipsShowContect2 = new TipsShowContect();
			tipsShowContect2.m_title = "身法";
			tipsShowContect2.m_content = GetTipsContent("身法");
			ct_Sf.SetUiData(tipsShowContect2);
			tipsShowContect2 = new TipsShowContect();
			tipsShowContect2.m_title = "内息";
			tipsShowContect2.m_content = GetTipsContent("内息");
			ct_Nx.SetUiData(tipsShowContect2);
			tipsShowContect2 = new TipsShowContect();
			tipsShowContect2.m_title = "悟性";
			tipsShowContect2.m_content = GetTipsContent("悟性");
			ct_Wx.SetUiData(tipsShowContect2);
		}
	}

	private string GetTipsContent(string sx)
	{
		string text = string.Empty;
		if (!WordManager.Singleton.Open)
		{
			foreach (KeyValuePair<string, BattleMethod> item in Singleton<GDataManager>.Instance.dicBattleMethod)
			{
				if (item.Value.method != null && item.Value.method.Contains(sx))
				{
					text = text + item.Key + "=" + item.Value.method + "\n";
				}
			}
		}
		else
		{
			switch (sx)
			{
			case "武力":
				text = WordManager.Singleton.GetWord(847);
				break;
			case "筋骨":
				text = WordManager.Singleton.GetWord(848);
				break;
			case "身法":
				text = WordManager.Singleton.GetWord(849);
				break;
			case "内息":
				text = WordManager.Singleton.GetWord(850);
				break;
			case "悟性":
				text = WordManager.Singleton.GetWord(851);
				break;
			}
		}
		return text;
	}

	private void InitSxData()
	{
		m_wlNums = (m_jgNums = (m_sfNums = (m_nxNums = (m_wxNums = 0))));
		Text wlNum = m_wlNum;
		Text jgNum = m_jgNum;
		Text sfNum = m_sfNum;
		Text nxNum = m_nxNum;
		string text = (m_wxNum.text = "0");
		string text3 = (nxNum.text = text);
		string text5 = (sfNum.text = text3);
		string text7 = (jgNum.text = text5);
		wlNum.text = text7;
		m_mySxNum = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[25].c1;
		m_xsNum.text = m_mySxNum.ToString();
	}

	private void OnToggleClick(Toggle toggle, bool isOn, int index)
	{
		ToggleItem component = toggle.transform.GetComponent<ToggleItem>();
		if ((bool)component)
		{
			component.SetTextShow(isOn);
		}
	}
}
