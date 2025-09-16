using System.Collections.Generic;
using GProject.Data;
using IEvent;
using UnityEngine;
using UnityEngine.UI;

public class UIAttributeNpc : ViewMonoBehaviour
{
	[SerializeField]
	private Transform m_avatarTran;

	[SerializeField]
	[BindField("JbAttribute/ager/show")]
	private Text m_ager;

	[SerializeField]
	[BindField("JbAttribute/live/show")]
	private Text m_live;

	[SerializeField]
	[BindField("JbAttribute/attribute/show")]
	private Text m_attribute;

	[SerializeField]
	[BindField("JbAttribute/sect/show")]
	private Text m_sect;

	[SerializeField]
	[BindField("JbAttribute/sectLv/show")]
	private Text m_sectLv;

	[SerializeField]
	[BindField("JbAttribute/gang/show")]
	private Text m_gang;

	[SerializeField]
	[BindField("JbAttribute/gangLv/show")]
	private Text m_gangLv;

	[SerializeField]
	[BindField("JbAttribute/prestige/show")]
	private Text m_prestige;

	[SerializeField]
	[BindField("JbAttribute/lichang/show")]
	private Text m_lichang;

	[SerializeField]
	[BindField("JbAttribute/friends/show")]
	private Text m_friends;

	[SerializeField]
	[BindField("JbAttribute/jingli/UIProgressBar/Percent")]
	private Text m_jingli;

	[SerializeField]
	[BindField("JbAttribute/baoShi/UIProgressBar/Percent")]
	private Text m_baoShi;

	[SerializeField]
	[BindField("AddAttribute/gjshow")]
	private Text m_gj;

	[SerializeField]
	[BindField("AddAttribute/fyshow")]
	private Text m_fy;

	[SerializeField]
	[BindField("AddAttribute/qxsxshow")]
	private Text m_qxsx;

	[SerializeField]
	[BindField("AddAttribute/mzshow")]
	private Text m_mz;

	[SerializeField]
	[BindField("AddAttribute/sbshow")]
	private Text m_sb;

	[SerializeField]
	[BindField("AddAttribute/sdshow")]
	private Text m_sd;

	[SerializeField]
	[BindField("AddAttribute/tlsxshow")]
	private Text m_tlsx;

	[SerializeField]
	[BindField("AddAttribute/tlhfshow")]
	private Text m_tlhf;

	[SerializeField]
	[BindField("AddAttribute/njzzshow")]
	private Text m_njzz;

	[SerializeField]
	[BindField("AddAttribute/cszqshow")]
	private Text m_cszq;

	[SerializeField]
	[BindField("AddAttribute/WuxueZaoyi/qjzy/show")]
	private Text m_qjzy;

	[SerializeField]
	[BindField("AddAttribute/WuxueZaoyi/jszy/show")]
	private Text m_jszy;

	[SerializeField]
	[BindField("AddAttribute/WuxueZaoyi/dfzy/show")]
	private Text m_dfzy;

	[SerializeField]
	[BindField("AddAttribute/WuxueZaoyi/qmzy/show")]
	private Text m_qmzy;

	[SerializeField]
	[BindField("AddAttribute/WuxueZaoyi/ngzy/show")]
	private Text m_ngzy;

	[SerializeField]
	[BindField("AddAttribute/WuxueZaoyi/cbzy/show")]
	private Text m_cbzy;

	[SerializeField]
	[BindField("AddAttribute/WuxueZaoyi/hqzy/show")]
	private Text m_hqzy;

	[SerializeField]
	[BindField("AddAttribute/WuxueZaoyi/qgzy/show")]
	private Text m_qgzy;

	[SerializeField]
	[BindField("AddAttribute/WuxueZaoyi/tjzy/show")]
	private Text m_tjzy;

	[SerializeField]
	[BindField("AddAttribute/WuxueZaoyi/sszy/show")]
	private Text m_sszy;

	[SerializeField]
	[BindField("AddAttribute/baojishow")]
	private Text m_baoj;

	[SerializeField]
	[BindField("AddAttribute/mianbaoshow")]
	private Text m_mbaoj;

	[SerializeField]
	[BindField("AddAttribute/trans_Wxzy")]
	private Transform trans_Wxzy;

	[SerializeField]
	[BindField("AddAttribute/Sx/CzBtn")]
	private Button m_czBtn;

	[SerializeField]
	[BindField("AddAttribute/Sx/YesBtn")]
	private Button m_yesBtn;

	[SerializeField]
	[BindField("AddAttribute/Sx/YesBtn_H")]
	private GameObject m_yesBtn_H;

	[SerializeField]
	[BindField("AddAttribute/Sx/CesBtn")]
	private Button m_cesBtn;

	[SerializeField]
	[BindField("AddAttribute/Sx/Wl/Left")]
	private Button m_wlLeftBtn;

	[SerializeField]
	[BindField("AddAttribute/Sx/Wl/Right")]
	private Button m_wlRightBtn;

	[SerializeField]
	[BindField("AddAttribute/Sx/Jg/Left")]
	private Button m_jgLeftBtn;

	[SerializeField]
	[BindField("AddAttribute/Sx/Jg/Right")]
	private Button m_jgRightBtn;

	[SerializeField]
	[BindField("AddAttribute/Sx/Sf/Left")]
	private Button m_sfLeftBtn;

	[SerializeField]
	[BindField("AddAttribute/Sx/Sf/Right")]
	private Button m_sfRightBtn;

	[SerializeField]
	[BindField("AddAttribute/Sx/Nx/Left")]
	private Button m_nxLeftBtn;

	[SerializeField]
	[BindField("AddAttribute/Sx/Nx/Right")]
	private Button m_nxRightBtn;

	[SerializeField]
	[BindField("AddAttribute/Sx/Wx/Left")]
	private Button m_wxLeftBtn;

	[SerializeField]
	[BindField("AddAttribute/Sx/Wx/Right")]
	private Button m_wxRightBtn;

	[SerializeField]
	[BindField("AddAttribute/Sx/num")]
	private Text m_xsNum;

	[SerializeField]
	[BindField("AddAttribute/Sx/Wl/Num")]
	private Text m_wlNum;

	[SerializeField]
	[BindField("AddAttribute/Sx/Jg/Num")]
	private Text m_jgNum;

	[SerializeField]
	[BindField("AddAttribute/Sx/Sf/Num")]
	private Text m_sfNum;

	[SerializeField]
	[BindField("AddAttribute/Sx/Nx/Num")]
	private Text m_nxNum;

	[SerializeField]
	[BindField("AddAttribute/Sx/Wx/Num")]
	private Text m_wxNum;

	[SerializeField]
	[BindField("AddAttribute/Sx/Wl/Name")]
	private CommonTips m_wlShowTips;

	[SerializeField]
	[BindField("AddAttribute/Sx/Jg/Name")]
	private CommonTips m_jgShowTips;

	[SerializeField]
	[BindField("AddAttribute/Sx/Sf/Name")]
	private CommonTips m_sfShowTips;

	[SerializeField]
	[BindField("AddAttribute/Sx/Nx/Name")]
	private CommonTips m_nxShowTips;

	[SerializeField]
	[BindField("AddAttribute/Sx/Wx/Name")]
	private CommonTips m_wxShowTips;

	[SerializeField]
	[BindField("JbAttribute/List")]
	private Transform m_list;

	[SerializeField]
	[BindField("JbAttribute/List/Item")]
	private GameObject m_listItem;

	[SerializeField]
	[BindField("JbAttribute/HaoList")]
	private Transform m_listXe;

	[SerializeField]
	[BindField("JbAttribute/HaoList/Item")]
	private GameObject m_listXeItem;

	[SerializeField]
	[BindField("JbAttribute/jingli/UIProgressBar")]
	private UIProgressBar m_jingliBar;

	[SerializeField]
	[BindField("JbAttribute/baoShi/UIProgressBar")]
	private UIProgressBar m_baoShiBar;

	[SerializeField]
	[BindField("JbAttribute/jingli/AddBtn")]
	private Button m_jingLiBtn;

	private int m_wlNums;

	private int m_jgNums;

	private int m_sfNums;

	private int m_nxNums;

	private int m_wxNums;

	private int m_maxNum;

	private int m_mySxNum;

	private int m_wlNums_old;

	private int m_jgNums_old;

	private int m_sfNums_old;

	private int m_nxNums_old;

	private int m_wxNums_old;

	private int m_mySxNum_old;

	private string[] m_myTips = new string[13]
	{
		"无", "武力:{0}\n", "筋骨:{0}\n", "身法:{0}\n", "内息:{0}\n", "悟性:{0}\n", "装备:{0}\n", "武学:{0}\n", "河图洛书:{0}\n", "天赋:{0}\n",
		"初始:{0}\n", "境界:{0}\n", "经络:{0}\n"
	};

	private List<GameObject> m_allObjList = new List<GameObject>();

	public List<CommonTips> m_allSxTip = new List<CommonTips>();

	private NPCData m_nPCData = new NPCData();

	private void Awake()
	{
		EventSystem.Bind<bool>(EventName.OnUpDataRoleShow, OnSelectTf);
	}

	private void Start()
	{
		TipsShowContect tipsShowContect = new TipsShowContect();
		TipsData tipsDes = Singleton<UIRoleAttributeDataManager>.Instance.GetTipsDes(TipsStyle.Tip_Wl);
		if (tipsDes != null)
		{
			tipsShowContect.m_title = tipsDes.name;
			tipsShowContect.m_content = tipsDes.tip;
			m_wlShowTips.SetUiData(tipsShowContect);
		}
		TipsShowContect tipsShowContect2 = new TipsShowContect();
		tipsDes = Singleton<UIRoleAttributeDataManager>.Instance.GetTipsDes(TipsStyle.Tip_Jg);
		if (tipsDes != null)
		{
			tipsShowContect2.m_title = tipsDes.name;
			tipsShowContect2.m_content = tipsDes.tip;
			m_jgShowTips.SetUiData(tipsShowContect2);
		}
		TipsShowContect tipsShowContect3 = new TipsShowContect();
		tipsDes = Singleton<UIRoleAttributeDataManager>.Instance.GetTipsDes(TipsStyle.Tip_Sf);
		if (tipsDes != null)
		{
			tipsShowContect3.m_title = tipsDes.name;
			tipsShowContect3.m_content = tipsDes.tip;
			m_sfShowTips.SetUiData(tipsShowContect3);
		}
		TipsShowContect tipsShowContect4 = new TipsShowContect();
		tipsDes = Singleton<UIRoleAttributeDataManager>.Instance.GetTipsDes(TipsStyle.Tip_Nx);
		if (tipsDes != null)
		{
			tipsShowContect4.m_title = tipsDes.name;
			tipsShowContect4.m_content = tipsDes.tip;
			m_nxShowTips.SetUiData(tipsShowContect4);
		}
		TipsShowContect tipsShowContect5 = new TipsShowContect();
		tipsDes = Singleton<UIRoleAttributeDataManager>.Instance.GetTipsDes(TipsStyle.Tip_Wx);
		if (tipsDes != null)
		{
			tipsShowContect5.m_title = tipsDes.name;
			tipsShowContect5.m_content = tipsDes.tip;
			m_wxShowTips.SetUiData(tipsShowContect5);
		}
	}

	private void OnDestroy()
	{
		EventSystem.UnBind<bool>(EventName.OnUpDataRoleShow, OnSelectTf);
	}

	private void OnSelectTf(bool isSelect)
	{
		InitUiData();
	}

	public void SetData(NPCData data)
	{
		m_nPCData = data;
		Singleton<UIRoleAttributeDataManager>.Instance.SetNpcAttributeData(m_nPCData);
		InitUiData();
	}

	private void InitUiData()
	{
		SetJbData();
		SetAttributeData();
	}

	private void SetJbData()
	{
		m_nPCData.age = ((m_nPCData.age == 0) ? 20 : m_nPCData.age);
		m_nPCData.lifeSpan = ((m_nPCData.lifeSpan == 0) ? 100 : m_nPCData.lifeSpan);
		m_ager.text = m_nPCData.age.ToString();
		m_live.text = m_nPCData.lifeSpan.ToString();
		SetJbDataJc();
		m_baoShi.text = $"{100}/{100}";
		m_baoShiBar.Value = 1f;
		if (m_nPCData.sect == 0)
		{
			m_sect.text = m_myTips[0];
			m_sectLv.text = m_myTips[0];
		}
		else
		{
			PartyData partyDataById = Singleton<GDataManager>.Instance.GetPartyDataById(m_nPCData.sect);
			if (partyDataById != null)
			{
				m_sect.text = partyDataById.name;
				m_sectLv.text = m_myTips[0];
			}
			else
			{
				m_sect.text = m_myTips[0];
				m_sectLv.text = m_myTips[0];
			}
		}
		if (m_nPCData.gang == 0)
		{
			m_gang.text = m_myTips[0];
			m_gangLv.text = m_myTips[0];
		}
		else
		{
			RuntimeGangData runtimeGangData = GamePlaySingleton<GangManager>.Instance.GetRuntimeGangData(m_nPCData.gang);
			if (runtimeGangData != null)
			{
				m_gang.text = runtimeGangData.GangName;
				string gangRankName = GamePlaySingleton<GangManager>.Instance.GetGangRankName(runtimeGangData.gangDataId, m_nPCData.gangLv);
				m_gangLv.text = gangRankName;
			}
			else
			{
				m_gang.text = m_myTips[0];
				m_gangLv.text = m_myTips[0];
				Debug.LogError("为什么找不到帮派数据?==" + m_nPCData.gang);
			}
		}
		m_prestige.text = Singleton<PlayerDataManager>.Instance.GetFameTitle(m_nPCData.good, m_nPCData.evil);
		LichangData lichangDataByNum = Singleton<UIRoleAttributeDataManager>.Instance.GetLichangDataByNum(m_nPCData.lichang);
		if (lichangDataByNum != null)
		{
			m_lichang.text = lichangDataByNum.name;
		}
		FriendsData friendsDataData = Singleton<UIRoleAttributeDataManager>.Instance.GetFriendsDataData(m_nPCData.friends);
		if (friendsDataData != null)
		{
			m_friends.text = friendsDataData.name;
		}
		Dictionary<int, LikeData> likeDataDic = Singleton<GDataManager>.Instance.m_likeDataDic;
		if (m_nPCData.like != null)
		{
			for (int i = 0; i < m_nPCData.like.Count; i++)
			{
				GameObject gameObject = Object.Instantiate(m_listXeItem);
				gameObject.transform.SetParent(m_listXe, worldPositionStays: false);
				gameObject.transform.FindChildByName("show/style_1").gameObject.SetActive(value: true);
				gameObject.transform.FindChildByName("show/Text").GetComponent<Text>().text = likeDataDic[m_nPCData.like[i]].like;
				gameObject.SetActive(value: true);
				m_allObjList.Add(gameObject);
			}
		}
		if (m_nPCData.hate != null)
		{
			for (int j = 0; j < m_nPCData.hate.Count; j++)
			{
				GameObject gameObject2 = Object.Instantiate(m_listXeItem);
				gameObject2.transform.SetParent(m_listXe, worldPositionStays: false);
				gameObject2.transform.FindChildByName("show/style_2").gameObject.SetActive(value: true);
				gameObject2.transform.FindChildByName("show/Text").GetComponent<Text>().text = likeDataDic[m_nPCData.hate[j]].like;
				gameObject2.SetActive(value: true);
				m_allObjList.Add(gameObject2);
			}
		}
	}

	private void SetJbDataJc()
	{
		AttributeData jingjieData = Singleton<UIRoleAttributeDataManager>.Instance.GetJingjieData(m_nPCData.attribute);
		if (jingjieData != null)
		{
			m_attribute.text = m_nPCData.GetAttributeName();
			m_jingli.text = $"{100}/{jingjieData.energy}";
			m_jingliBar.Value = 100 / jingjieData.energy;
		}
	}

	private void SetAttributeData()
	{
		SetAttributeSxData();
		if (m_nPCData.wqzy == null)
		{
			m_nPCData.wqzy = new Dictionary<int, int>();
			for (int i = 0; i < 15; i++)
			{
				m_nPCData.wqzy[i + 1] = 0;
			}
		}
		if (m_nPCData.wqzyOther == null)
		{
			m_nPCData.wqzyOther = new Dictionary<int, int>();
			for (int j = 0; j < 15; j++)
			{
				m_nPCData.wqzyOther[j + 1] = 0;
			}
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (KeyValuePair<int, int> item in m_nPCData.wqzyOther)
		{
			if (dictionary.ContainsKey(item.Key))
			{
				dictionary[item.Key] += item.Value;
			}
			else
			{
				dictionary[item.Key] = item.Value;
			}
		}
		foreach (KeyValuePair<int, int> item2 in m_nPCData.wqzy)
		{
			if (dictionary.ContainsKey(item2.Key))
			{
				dictionary[item2.Key] += item2.Value;
			}
			else
			{
				dictionary[item2.Key] = item2.Value;
			}
		}
		for (int k = 0; k < trans_Wxzy.childCount; k++)
		{
			Text component = trans_Wxzy.GetChild(k).GetChild(0).GetComponent<Text>();
			if (component != null)
			{
				string arg = (Singleton<PlayerDataManager>.Instance.CheckZaoyiFull(k + 1, m_nPCData) ? "(满)" : string.Empty);
				component.text = $"{dictionary[k + 1]}{arg}";
			}
		}
		InitSxData();
	}

	private void SetAttributeSxData()
	{
		m_gj.text = m_nPCData.roleAttribute.attack.ToString();
		m_fy.text = m_nPCData.roleAttribute.defensive.ToString();
		m_qxsx.text = m_nPCData.roleAttribute.blood.ToString();
		m_mz.text = m_nPCData.roleAttribute.hit.ToString();
		m_sb.text = m_nPCData.roleAttribute.dodge.ToString();
		m_sd.text = m_nPCData.roleAttribute.move.ToString();
		m_tlsx.text = m_nPCData.roleAttribute.strength.ToString();
		m_tlhf.text = m_nPCData.roleAttribute.strengthRecovery.ToString();
		m_njzz.text = m_nPCData.roleAttribute.njgrowth.ToString();
		m_cszq.text = m_nPCData.roleAttribute.zhenQ.ToString();
		m_baoj.text = m_nPCData.roleAttribute.baoJ.ToString();
		m_mbaoj.text = m_nPCData.roleAttribute.mBaoJ.ToString();
	}

	private void InitSxData()
	{
		m_wlNums = m_nPCData.roleAttribute.attributeWl;
		m_jgNums = m_nPCData.roleAttribute.attributeJg;
		m_sfNums = m_nPCData.roleAttribute.attributeSf;
		m_nxNums = m_nPCData.roleAttribute.attributeNx;
		m_wxNums = m_nPCData.roleAttribute.attributeWx;
		m_wlNum.text = m_wlNums.ToString();
		m_jgNum.text = m_jgNums.ToString();
		m_sfNum.text = m_sfNums.ToString();
		m_nxNum.text = m_nxNums.ToString();
		m_wxNum.text = m_wxNums.ToString();
	}

	private void InitNpcData(NPCData data)
	{
	}

	public void OnGjPointerEnter(int index)
	{
		switch (index)
		{
		case 1:
			SetLaiYTip(index, m_nPCData.m_gjOutList);
			break;
		case 2:
			SetLaiYTip(index, m_nPCData.m_fyOutList);
			break;
		case 3:
			SetLaiYTip(index, m_nPCData.m_qxsxList);
			break;
		case 4:
			SetLaiYTip(index, m_nPCData.m_mzList);
			break;
		case 5:
			SetLaiYTip(index, m_nPCData.m_sdList);
			break;
		case 6:
			SetLaiYTip(index, m_nPCData.m_sbList);
			break;
		case 7:
			SetLaiYTip(index, m_nPCData.m_tizzList);
			break;
		case 8:
			SetLaiYTip(index, m_nPCData.m_tihfList);
			break;
		case 9:
			SetLaiYTip(index, m_nPCData.m_njzzList);
			break;
		case 10:
			SetLaiYTip(index, m_nPCData.m_cszqList);
			break;
		case 11:
			SetLaiYTip(index, m_nPCData.m_baojiList);
			break;
		case 12:
			SetLaiYTip(index, m_nPCData.m_mbaoList);
			break;
		}
	}

	private void SetLaiYTip(int index, Dictionary<int, int> data)
	{
		TipsShowContect tipsShowContect = new TipsShowContect();
		_ = Singleton<GDataManager>.Instance.playerData;
		tipsShowContect.m_title = "";
		string text = "";
		for (int i = 1; i < 6; i++)
		{
			if (data[i] != 0)
			{
				text += string.Format(m_myTips[i], data[i]);
			}
		}
		for (int j = 6; j < 13; j++)
		{
			text = ((!data.ContainsKey(j)) ? (text + string.Format(m_myTips[j], 0)) : (text + string.Format(m_myTips[j], data[j])));
		}
		tipsShowContect.m_content = text;
		m_allSxTip[index - 1].SetUiData(tipsShowContect).ShowTip();
	}

	public void OnGjPointerExit(int index)
	{
		TipsShowContect tipsShowContect = new TipsShowContect();
		tipsShowContect.isShow = false;
		EventSystem.Fire(EventName.OnCommonTipsShow, tipsShowContect);
	}
}
