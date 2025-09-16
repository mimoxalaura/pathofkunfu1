using System;
using System.Collections.Generic;
using System.Linq;
using Gamepad.GamepadEventSystem;
using GProject;
using GProject.Data;
using IEvent;
using Manager;
using UI.UIRoleAttribute.Data;
using UnityEngine;
using UnityEngine.UI;

public class UIAttribute : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("Avatar/avatar")]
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
	[BindField("JbAttribute/gangCoin/show")]
	private Text m_gangCoin;

	[SerializeField]
	[BindField("JbAttribute/arrest")]
	private GameObject arrestObj;

	[SerializeField]
	[BindField("JbAttribute/arrest/show")]
	private Text txtArrest;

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
	[BindField("JbAttribute/will/show")]
	private Text m_will;

	[SerializeField]
	[BindField("JbAttribute/obey/show")]
	private Text m_obey;

	[SerializeField]
	[BindField("JbAttribute/jingli/UIProgressBar/Percent")]
	private Text m_jingli;

	[SerializeField]
	[BindField("JbAttribute/baoShi/UIProgressBar/Percent")]
	private Text m_baoShi;

	[SerializeField]
	[BindField("JbAttribute/ZhiLi/show")]
	private Text m_zhiLi;

	[SerializeField]
	[BindField("AddAttribute/gjshow")]
	private Text m_gj;

	[SerializeField]
	[BindField("AddAttribute/gjshowN")]
	private Text m_gjN;

	[SerializeField]
	[BindField("AddAttribute/fyshow")]
	private Text m_fy;

	[SerializeField]
	[BindField("AddAttribute/fyshowN")]
	private Text m_fyN;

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
	[BindField("AddAttribute/qjzy/show")]
	private Text m_qjzy;

	[SerializeField]
	[BindField("AddAttribute/bjshshow")]
	private Text m_bjshshow;

	[SerializeField]
	[BindField("AddAttribute/bjjmshow")]
	private Text m_bjjmshow;

	[SerializeField]
	[BindField("AddAttribute/qxhfshow")]
	private Text m_qxhfshow;

	[SerializeField]
	[BindField("AddAttribute/zqsxshow")]
	private Text m_zqsxshow;

	[SerializeField]
	[BindField("AddAttribute/xixuebaojishow")]
	private Text m_xixuebaojishow;

	[SerializeField]
	[BindField("AddAttribute/fanshangshow")]
	private Text m_fanshangshow;

	[SerializeField]
	[BindField("AddAttribute/baojishow")]
	private Text m_baoj;

	[SerializeField]
	[BindField("AddAttribute/mianbaoshow")]
	private Text m_mbaoj;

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
	[BindField("JbAttribute/bg/tip1")]
	private Text txt_Gift;

	[SerializeField]
	[BindField("JbAttribute/List")]
	private Transform m_list;

	[SerializeField]
	[BindField("JbAttribute/List/Item")]
	private GameObject m_listItem;

	[SerializeField]
	[BindField("JbAttribute/jingli/UIProgressBar")]
	private UIProgressBar m_jingliBar;

	[SerializeField]
	[BindField("JbAttribute/baoShi/UIProgressBar")]
	private UIProgressBar m_baoShiBar;

	[SerializeField]
	[BindField("JbAttribute/Zz/tran")]
	private Transform m_zzTran;

	[SerializeField]
	[BindField("JbAttribute/jingli/AddBtn")]
	private Button m_jingLiBtn;

	private List<GameObject> m_allObjList = new List<GameObject>();

	public List<CommonTips> m_allSxTip = new List<CommonTips>();

	public List<CommonTips> m_allZyTip = new List<CommonTips>();

	[SerializeField]
	[BindField("UIAttribute/JbAttribute/bg/tip2")]
	private GameObject go_LikesAndDis;

	[SerializeField]
	[BindField("UIAttribute/JbAttribute/HaoList")]
	private Transform trans_LikesAndDis;

	[SerializeField]
	[BindField("UIAttribute/AddAttribute/Sx")]
	private Transform trans_Prop;

	private int m_wlNums;

	private int m_jgNums;

	private int m_sfNums;

	private int m_nxNums;

	private int m_wxNums;

	private int m_maxNum;

	private int m_mySxNum;

	private bool isRestAttribute = true;

	public bool isPlayerChild;

	private PageContentViewData _pageContentViewData;

	private string[] m_myTips
	{
		get
		{
			if (WordManager.Singleton != null && WordManager.Singleton.Open)
			{
				return new string[14]
				{
					"None", "Force: {0}\n", "Bones: {0}\n", "Agility: {0}\n", "Breath: {0}\n", "Talent: {0}\n", "Equipment: {0}\n", "Martial: {0}\n", "Book: {0}\n", "Gift: {0}\n",
					"Initial: {0}\n", "Realm: {0}\n", "Meridian: {0}\n", "Attainment: {0}\n"
				};
			}
			return new string[14]
			{
				"无", "武力:{0}\n", "筋骨:{0}\n", "身法:{0}\n", "内息:{0}\n", "悟性:{0}\n", "装备:{0}\n", "武学:{0}\n", "三才书:{0}\n", "天赋:{0}\n",
				"初始:{0}\n", "境界:{0}\n", "经络:{0}\n", "造诣:{0}\n"
			};
		}
	}

	public override void OnAwake()
	{
		m_jingLiBtn.onClick.AddListener(delegate
		{
		});
		m_czBtn.onClick.AddListener(ResetAttributeData);
		m_yesBtn.onClick.AddListener(YesSxData);
		m_wlLeftBtn.GetComponent<ButtonExtension>().RemoveAllListener().AddPress(WlLeftOnClick)
			.AddClick(WlLeftOnClick)
			.SetPressStep(0.05f);
		m_wlRightBtn.GetComponent<ButtonExtension>().RemoveAllListener().AddPress(WlRightOnClick)
			.AddClick(WlRightOnClick)
			.SetPressStep(0.05f);
		m_jgLeftBtn.GetComponent<ButtonExtension>().RemoveAllListener().AddPress(JgLeftOnClick)
			.AddClick(JgLeftOnClick)
			.SetPressStep(0.05f);
		m_jgRightBtn.GetComponent<ButtonExtension>().RemoveAllListener().AddPress(JgRightOnClick)
			.AddClick(JgRightOnClick)
			.SetPressStep(0.05f);
		m_sfLeftBtn.GetComponent<ButtonExtension>().RemoveAllListener().AddPress(SfLeftOnClick)
			.AddClick(SfLeftOnClick)
			.SetPressStep(0.05f);
		m_sfRightBtn.GetComponent<ButtonExtension>().RemoveAllListener().AddPress(SfRightOnClick)
			.AddClick(SfRightOnClick)
			.SetPressStep(0.05f);
		m_nxLeftBtn.GetComponent<ButtonExtension>().RemoveAllListener().AddPress(NxLeftOnClick)
			.AddClick(NxLeftOnClick)
			.SetPressStep(0.05f);
		m_nxRightBtn.GetComponent<ButtonExtension>().RemoveAllListener().AddPress(NxRightOnClick)
			.AddClick(NxRightOnClick)
			.SetPressStep(0.05f);
		m_wxLeftBtn.GetComponent<ButtonExtension>().RemoveAllListener().AddPress(WxLeftOnClick)
			.AddClick(WxLeftOnClick)
			.SetPressStep(0.05f);
		m_wxRightBtn.GetComponent<ButtonExtension>().RemoveAllListener().AddPress(WxRightOnClick)
			.AddClick(WxRightOnClick)
			.SetPressStep(0.05f);
	}

	public override void OnShow(ViewData data = null)
	{
		if (data != null)
		{
			_pageContentViewData = (PageContentViewData)data;
		}
		isPlayerChild = _pageContentViewData.NpcData != null && _pageContentViewData.NpcData.IsDescendant(Singleton<GDataManager>.Instance.playerData);
		isRestAttribute = true;
		InitUiData();
		SetZzData();
		SetAttributeTipData();
		base.gameObject.SetActive(value: true);
	}

	public override void OnHide()
	{
		ClearSxNum();
		base.gameObject.SetActive(value: false);
	}

	private void SetAttributeTipData()
	{
		TipsShowContect tipsShowContect = new TipsShowContect();
		TipsData tipsDes = Singleton<UIRoleAttributeDataManager>.Instance.GetTipsDes(TipsStyle.Tip_Wl);
		if (tipsDes != null)
		{
			tipsShowContect.m_title = tipsDes.name;
			tipsShowContect.m_content = tipsDes.tip;
			tipsShowContect.isYanChiShow = false;
			m_wlShowTips.SetUiData(tipsShowContect);
		}
		TipsShowContect tipsShowContect2 = new TipsShowContect();
		tipsDes = Singleton<UIRoleAttributeDataManager>.Instance.GetTipsDes(TipsStyle.Tip_Jg);
		if (tipsDes != null)
		{
			tipsShowContect2.m_title = tipsDes.name;
			tipsShowContect2.m_content = tipsDes.tip;
			tipsShowContect2.isYanChiShow = false;
			m_jgShowTips.SetUiData(tipsShowContect2);
		}
		TipsShowContect tipsShowContect3 = new TipsShowContect();
		tipsDes = Singleton<UIRoleAttributeDataManager>.Instance.GetTipsDes(TipsStyle.Tip_Sf);
		if (tipsDes != null)
		{
			tipsShowContect3.m_title = tipsDes.name;
			tipsShowContect3.m_content = tipsDes.tip;
			tipsShowContect3.isYanChiShow = false;
			m_sfShowTips.SetUiData(tipsShowContect3);
		}
		TipsShowContect tipsShowContect4 = new TipsShowContect();
		tipsDes = Singleton<UIRoleAttributeDataManager>.Instance.GetTipsDes(TipsStyle.Tip_Nx);
		if (tipsDes != null)
		{
			tipsShowContect4.m_title = tipsDes.name;
			tipsShowContect4.m_content = tipsDes.tip;
			tipsShowContect4.isYanChiShow = false;
			m_nxShowTips.SetUiData(tipsShowContect4);
		}
		TipsShowContect tipsShowContect5 = new TipsShowContect();
		tipsDes = Singleton<UIRoleAttributeDataManager>.Instance.GetTipsDes(TipsStyle.Tip_Wx);
		if (tipsDes != null)
		{
			tipsShowContect5.m_title = tipsDes.name;
			tipsShowContect5.m_content = tipsDes.tip;
			tipsShowContect5.isYanChiShow = false;
			m_wxShowTips.SetUiData(tipsShowContect5);
		}
	}

	private void InitUiData()
	{
		if (_pageContentViewData.NpcData == null)
		{
			Singleton<UIRoleAttributeDataManager>.Instance.SetRoleAttributeData(Singleton<GDataManager>.Instance.playerData);
		}
		else
		{
			Singleton<UIRoleAttributeDataManager>.Instance.SetNpcAttributeData(_pageContentViewData.NpcData);
		}
		SetBaseData();
		SetAttributeData();
		UpdatePropAllot();
		UpdateLikesAndDislikes();
	}

	private void SetZzData()
	{
		List<float> mAptitudeData = null;
		List<string> mAptitudeNameData = null;
		List<string> mChengWeiNowData = null;
		List<string> mColorNowData = null;
		if (_pageContentViewData.NpcData == null)
		{
			PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
			mAptitudeData = playerData.m_aptitudeData;
			mAptitudeNameData = playerData.m_aptitudeNameData;
			mChengWeiNowData = playerData.m_chengWeiNowData;
			mColorNowData = playerData.m_colorNowData;
		}
		else
		{
			mAptitudeData = _pageContentViewData.NpcData.m_aptitudeData;
			mAptitudeNameData = _pageContentViewData.NpcData.m_aptitudeNameData;
			mChengWeiNowData = _pageContentViewData.NpcData.m_chengWeiNowData;
			mColorNowData = _pageContentViewData.NpcData.m_colorNowData;
		}
		string zhanweiStr = string.Empty;
		if (mAptitudeData == null || mAptitudeNameData == null || mChengWeiNowData == null || mColorNowData == null)
		{
			return;
		}
		m_zzTran.SimplePool(mAptitudeData.Count, delegate(Transform item, int index)
		{
			if (!WordManager.Singleton.Open)
			{
				Text component = item.transform.FindChildByName("tip").GetComponent<Text>();
				component.transform.parent.transform.name = index.ToString();
				Text component2 = item.transform.FindChildByName("num").GetComponent<Text>();
				if ((bool)component && (bool)component2 && mAptitudeNameData.Count > index && mAptitudeData.Count > index && mChengWeiNowData.Count > index && mColorNowData.Count > index)
				{
					if (WordManager.Singleton.Open)
					{
						if (mChengWeiNowData[index].IsNullOrZero())
						{
							if (mAptitudeData[index] >= 2.5f)
							{
								component.text = "<color=#FF0000>" + WordManager.Singleton.GetWord(40 + index) + zhanweiStr + "</color>";
								component2.text = $"<color=#FF0000>{mAptitudeData[index]}(天才)</color>";
							}
							else if (mAptitudeData[index] >= 1.5f && (double)mAptitudeData[index] < 2.5)
							{
								component.text = "<color=#FF6500>" + WordManager.Singleton.GetWord(40 + index) + zhanweiStr + "</color>";
								component2.text = $"<color=#FF6500>{mAptitudeData[index]}(奇才)</color>";
							}
							else
							{
								component.text = mAptitudeNameData[index] + zhanweiStr;
								component2.text = mAptitudeData[index].ToString();
							}
						}
						else if (!mColorNowData[index].IsNullOrZero())
						{
							component.text = "<color=" + mColorNowData[index] + ">" + WordManager.Singleton.GetWord(40 + index) + zhanweiStr + "</color>";
							component2.text = $"<color={mColorNowData[index]}>{mAptitudeData[index]}({mChengWeiNowData[index]})</color>";
						}
						else
						{
							component.text = WordManager.Singleton.GetWord(40 + index) + zhanweiStr;
							component2.text = $"{mAptitudeData[index]}({mChengWeiNowData[index]})";
						}
					}
					else if (mChengWeiNowData[index].IsNullOrZero())
					{
						if (mAptitudeData[index] >= 2.5f)
						{
							component.text = "<color=#FF0000>" + mAptitudeNameData[index] + zhanweiStr + "</color>";
							component2.text = $"<color=#FF0000>{mAptitudeData[index]}(天才)</color>";
						}
						else if (mAptitudeData[index] >= 1.5f && (double)mAptitudeData[index] < 2.5)
						{
							component.text = "<color=#FF6500>" + mAptitudeNameData[index] + zhanweiStr + "</color>";
							component2.text = $"<color=#FF6500>{mAptitudeData[index]}(奇才)</color>";
						}
						else
						{
							component.text = mAptitudeNameData[index] + zhanweiStr;
							component2.text = mAptitudeData[index].ToString();
						}
					}
					else if (!mColorNowData[index].IsNullOrZero())
					{
						component.text = "<color=" + mColorNowData[index] + ">" + mAptitudeNameData[index] + zhanweiStr + "</color>";
						component2.text = $"<color={mColorNowData[index]}>{mAptitudeData[index]}({mChengWeiNowData[index]})</color>";
					}
					else
					{
						component.text = mAptitudeNameData[index] + zhanweiStr;
						component2.text = $"{mAptitudeData[index]}({mChengWeiNowData[index]})";
					}
				}
			}
			else
			{
				Text component3 = item.transform.FindChildByName("tip").GetComponent<Text>();
				component3.transform.parent.transform.name = index.ToString();
				Text component4 = item.transform.FindChildByName("num").GetComponent<Text>();
				if ((bool)component3 && (bool)component4 && mAptitudeNameData.Count > index && mAptitudeData.Count > index && mChengWeiNowData.Count > index && mColorNowData.Count > index)
				{
					if (mChengWeiNowData[index].IsNullOrZero())
					{
						if (mAptitudeData[index] >= 2.5f)
						{
							component3.text = "<color=#FF0000>" + WordManager.Singleton.GetWord(40 + index) + zhanweiStr + "</color>";
							component4.text = $"<color=#FF0000>{mAptitudeData[index]}(Top)</color>";
						}
						else if (mAptitudeData[index] >= 1.5f && (double)mAptitudeData[index] < 2.5)
						{
							component3.text = "<color=#FF6500>" + WordManager.Singleton.GetWord(40 + index) + zhanweiStr + "</color>";
							component4.text = $"<color=#FF6500>{mAptitudeData[index]}(Ace)</color>";
						}
						else
						{
							component3.text = WordManager.Singleton.GetWord(40 + index) + zhanweiStr;
							component4.text = mAptitudeData[index].ToString();
						}
					}
					else if (!mColorNowData[index].IsNullOrZero())
					{
						component3.text = "<color=" + mColorNowData[index] + ">" + WordManager.Singleton.GetWord(40 + index) + zhanweiStr + "</color>";
						component4.text = $"<color={mColorNowData[index]}>{mAptitudeData[index]}({mChengWeiNowData[index]})</color>";
					}
					else
					{
						component3.text = WordManager.Singleton.GetWord(40 + index) + zhanweiStr;
						component4.text = $"{mAptitudeData[index]}({mChengWeiNowData[index]})";
					}
				}
			}
			item.gameObject.SetActive(value: true);
		});
	}

	private void SetBaseData()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		List<int> list = new List<int>();
		if (_pageContentViewData.NpcData == null)
		{
			PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
			_ = playerData.ager;
			_ = playerData.span;
			num = playerData.baoShi;
			num2 = playerData.sect;
			_ = playerData.sectLv;
			num3 = playerData.gang;
			num4 = playerData.gangLv;
			num6 = playerData.friends;
			list = playerData.m_myTfList;
		}
		else
		{
			_ = _pageContentViewData.NpcData.age;
			_ = _pageContentViewData.NpcData.lifeSpan;
			num = _pageContentViewData.NpcData.satiety;
			num2 = _pageContentViewData.NpcData.sect;
			_ = _pageContentViewData.NpcData.sectLv;
			num3 = _pageContentViewData.NpcData.gang;
			num4 = _pageContentViewData.NpcData.gangLv;
			num6 = _pageContentViewData.NpcData.friends;
		}
		SetJbDataJc();
		num = ((num > 100) ? 100 : num);
		m_baoShi.text = $"{num}/{100}";
		m_baoShiBar.Value = num / 100;
		bool flag = _pageContentViewData.NpcData?.IsCapture() ?? false;
		m_will.transform.parent.gameObject.SetActive(flag);
		m_obey.transform.parent.gameObject.SetActive(flag);
		if (flag)
		{
			m_will.text = _pageContentViewData.NpcData.will.ToString();
			m_obey.text = _pageContentViewData.NpcData.obey.ToString();
		}
		if (num2 == 0)
		{
			m_sect.text = m_myTips[0];
			m_sectLv.text = m_myTips[0];
		}
		else
		{
			PartyData partyDataById = Singleton<GDataManager>.Instance.GetPartyDataById(num2);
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
		if (num3 == 0)
		{
			m_gang.text = m_myTips[0];
			m_gangLv.text = m_myTips[0];
		}
		else
		{
			RuntimeGangData runtimeGangData = GamePlaySingleton<GangManager>.Instance.GetRuntimeGangData(num3);
			if (runtimeGangData != null)
			{
				m_gang.text = runtimeGangData.GangName;
				string gangRankName = GamePlaySingleton<GangManager>.Instance.GetGangRankName(runtimeGangData.gangDataId, num4);
				m_gangLv.text = gangRankName;
			}
			else
			{
				m_gang.text = m_myTips[0];
				m_gangLv.text = m_myTips[0];
				Debug.LogError("为什么找不到帮派数据?==" + num3);
			}
		}
		m_gangCoin.transform.parent.gameObject.SetActive(_pageContentViewData.NpcData == null);
		if (_pageContentViewData.NpcData == null)
		{
			m_gangCoin.text = Singleton<GDataManager>.Instance.playerData.gangCoin.ToString();
		}
		if (_pageContentViewData.NpcData == null)
		{
			m_prestige.text = Singleton<PlayerDataManager>.Instance.GetFameTitle();
		}
		else
		{
			m_prestige.text = Singleton<PlayerDataManager>.Instance.GetFameTitle(_pageContentViewData.NpcData.good, _pageContentViewData.NpcData.evil);
		}
		TipsShowContect tipsShowContect = new TipsShowContect();
		tipsShowContect.tipsType = 3;
		tipsShowContect.m_title = Singleton<LanguageManager>.Instance.GetTextByKey("PrestigeTipTxtTitle");
		tipsShowContect.m_content = m_prestige.text;
		tipsShowContect.m_myData = _pageContentViewData.NpcData;
		m_prestige.GetComponent<CommonTips>().SetUiData(tipsShowContect);
		LichangData lichangDataByNum = Singleton<UIRoleAttributeDataManager>.Instance.GetLichangDataByNum(num5);
		if (lichangDataByNum != null)
		{
			m_lichang.text = lichangDataByNum.name;
		}
		FriendsData friendsDataData = Singleton<UIRoleAttributeDataManager>.Instance.GetFriendsDataData(num6);
		if (friendsDataData != null)
		{
			m_friends.text = friendsDataData.name;
		}
		m_allObjList.ClearObjList();
		if (_pageContentViewData.NpcData == null)
		{
			txt_Gift.text = ((WordManager.Singleton != null && WordManager.Singleton.Open) ? "[Gift]" : "[天赋]");
			for (int i = 0; i < list.Count; i++)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(m_listItem, m_list, worldPositionStays: false);
				UIGameInbornItem component = gameObject.GetComponent<UIGameInbornItem>();
				InbornData inbornDataData = Singleton<UIRoleAttributeDataManager>.Instance.GetInbornDataData(list[i]);
				if ((bool)component && inbornDataData != null)
				{
					component.SetUiData(inbornDataData.name, inbornDataData.cons, inbornDataData, isBtnLive: false);
				}
				gameObject.SetActive(value: true);
				if (inbornDataData != null)
				{
					gameObject.name = inbornDataData.id.ToString();
				}
				m_allObjList.Add(gameObject);
			}
		}
		else
		{
			txt_Gift.text = ((WordManager.Singleton != null && WordManager.Singleton.Open) ? "[Attribute]" : "[特质]");
			Dictionary<int, CharacteristicData> characteristicDataDic = Singleton<GDataManager>.Instance.m_characteristicDataDic;
			if (_pageContentViewData.NpcData.characteristicNew != null)
			{
				foreach (int item in _pageContentViewData.NpcData.characteristicNew)
				{
					if (characteristicDataDic.ContainsKey(item))
					{
						GameObject gameObject2 = UnityEngine.Object.Instantiate(m_listItem, m_list, worldPositionStays: false);
						gameObject2.transform.FindChildByName("Text").GetComponent<Text>().text = characteristicDataDic[item].name;
						gameObject2.SetActive(value: true);
						m_allObjList.Add(gameObject2);
						UIGameInbornItem component2 = gameObject2.GetComponent<UIGameInbornItem>();
						if (component2 != null)
						{
							component2.characteristicData = characteristicDataDic[item];
						}
					}
				}
			}
		}
		arrestObj.SetActive(_pageContentViewData.NpcData == null);
		txtArrest.text = ((_pageContentViewData.NpcData == null) ? Singleton<GDataManager>.Instance.playerData.ArrestNum : 0).ToString();
		(arrestObj.GetComponent<CommonTips>() ?? arrestObj.AddComponent<CommonTips>()).SetUiData(new TipsShowContect
		{
			m_title = Singleton<LanguageManager>.Instance.GetTextByKey("ArrestTipWinTitle"),
			m_content = Singleton<LanguageManager>.Instance.GetTextByKey("ArrestTipWinDesc")
		});
	}

	private void SetJbDataJc()
	{
		int num = 0;
		bool flag = false;
		int num2 = 0;
		string attributeName;
		if (_pageContentViewData.NpcData == null)
		{
			num = Singleton<GDataManager>.Instance.playerData.attribute;
			attributeName = Singleton<GDataManager>.Instance.playerData.GetAttributeName();
			num2 = Singleton<GDataManager>.Instance.playerData.SP;
		}
		else
		{
			num = _pageContentViewData.NpcData.attribute;
			attributeName = _pageContentViewData.NpcData.GetAttributeName();
			flag = _pageContentViewData.NpcData.IsHideAttribute();
			num2 = _pageContentViewData.NpcData.energy;
		}
		AttributeData jingjieData = Singleton<UIRoleAttributeDataManager>.Instance.GetJingjieData(num);
		if (jingjieData != null)
		{
			m_attribute.text = attributeName;
			if (!flag)
			{
				TipsShowContect tipsShowContect = new TipsShowContect();
				tipsShowContect.tipsType = 2;
				tipsShowContect.m_myData = _pageContentViewData.NpcData;
				tipsShowContect.m_title = Singleton<LanguageManager>.Instance.GetTextByKey("AttributeTipTxtTitle");
				tipsShowContect.m_content = (_pageContentViewData.NpcData?.attribute ?? Singleton<GDataManager>.Instance.playerData.attribute).ToString();
				m_attribute.GetComponent<CommonTips>().SetUiData(tipsShowContect);
			}
			if (_pageContentViewData.NpcData == null)
			{
				m_jingli.text = $"{num2}/{jingjieData.energy + Singleton<PlayerDataManager>.Instance.GetOtherSp()}";
				m_jingliBar.Value = (float)num2 * 1f / (float)(jingjieData.energy + Singleton<PlayerDataManager>.Instance.GetOtherSp());
			}
			else
			{
				m_jingli.text = $"{num2}/{jingjieData.energy}";
				m_jingliBar.Value = (float)num2 * 1f / (float)jingjieData.energy;
			}
		}
	}

	private void SetAttributeData()
	{
		SetZaoyiData();
		SetAttributeSxData();
		m_yesBtn.gameObject.SetActive(value: false);
		m_yesBtn_H.gameObject.SetActive(value: true);
		InitSxData();
	}

	private void SetZaoyiData()
	{
		Dictionary<int, int> dictionary = null;
		if (_pageContentViewData.NpcData == null)
		{
			if (Singleton<GDataManager>.Instance.playerData.wqzy == null)
			{
				Singleton<GDataManager>.Instance.playerData.wqzy = new Dictionary<int, int>();
				for (int i = 0; i < 15; i++)
				{
					Singleton<GDataManager>.Instance.playerData.wqzy[i + 1] = 0;
				}
			}
			dictionary = Singleton<GDataManager>.Instance.playerData.wqzy;
		}
		else
		{
			if (_pageContentViewData.NpcData.wqzy == null)
			{
				_pageContentViewData.NpcData.wqzy = new Dictionary<int, int>();
				for (int j = 0; j < 15; j++)
				{
					_pageContentViewData.NpcData.wqzy[j + 1] = 0;
				}
			}
			if (_pageContentViewData.NpcData.wqzyOther == null)
			{
				_pageContentViewData.NpcData.wqzyOther = new Dictionary<int, int>();
				for (int k = 0; k < 15; k++)
				{
					_pageContentViewData.NpcData.wqzyOther[k + 1] = 0;
				}
			}
			dictionary = new Dictionary<int, int>();
			foreach (KeyValuePair<int, int> item in _pageContentViewData.NpcData.wqzyOther)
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
			foreach (KeyValuePair<int, int> item2 in _pageContentViewData.NpcData.wqzy)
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
		}
		Transform parent = m_qjzy.transform.parent.parent;
		for (int l = 0; l < 15; l++)
		{
			if (dictionary.ContainsKey(l + 1))
			{
				string arg = (Singleton<PlayerDataManager>.Instance.CheckZaoyiFull(l + 1, _pageContentViewData.NpcData) ? "(满)" : string.Empty);
				parent.GetChild(l).GetChild(0).GetComponent<Text>()
					.text = $"{dictionary[l + 1]}{arg}";
			}
			else
			{
				parent.GetChild(l).GetChild(0).GetComponent<Text>()
					.text = "0";
			}
		}
	}

	private void SetAttributeSxData()
	{
		RoleAttributeData roleAttributeData = null;
		roleAttributeData = ((_pageContentViewData.NpcData != null) ? _pageContentViewData.NpcData.roleAttribute : Singleton<GDataManager>.Instance.playerData.roleAttribute);
		if (roleAttributeData != null)
		{
			m_gj.text = roleAttributeData.attack.ToString();
			m_gjN.text = roleAttributeData.attackNei.ToString();
			m_fy.text = roleAttributeData.defensive.ToString();
			m_fyN.text = roleAttributeData.defensiveNei.ToString();
			m_qxsx.text = roleAttributeData.blood.ToString();
			m_mz.text = roleAttributeData.hit.ToString();
			m_sb.text = roleAttributeData.dodge.ToString();
			m_sd.text = roleAttributeData.move.ToString();
			m_tlsx.text = roleAttributeData.strength.ToString();
			m_tlhf.text = roleAttributeData.strengthRecovery.ToString();
			m_njzz.text = $"{Math.Round(((float)roleAttributeData.njgrowth + roleAttributeData.njgrowthWai) * 1f, 2)}%";
			m_cszq.text = roleAttributeData.zhenQ.ToString();
			m_baoj.text = $"{Math.Round(((float)roleAttributeData.baoJ + roleAttributeData.baoJWai) * 1f, 2)}%";
			m_mbaoj.text = $"{Math.Round(((float)roleAttributeData.mBaoJ + roleAttributeData.mBaoJWai) * 1f, 2)}%";
			m_bjshshow.text = $"{Math.Round(roleAttributeData.mBaoShang * 1f, 2)}%";
			m_bjjmshow.text = $"{Math.Round(roleAttributeData.mJianBao * 1f, 2)}%";
			m_qxhfshow.text = roleAttributeData.bloodRecovery.ToString();
			m_zqsxshow.text = roleAttributeData.zhenQSx.ToString();
			m_xixuebaojishow.text = $"{Math.Round(((float)roleAttributeData.xiXue + roleAttributeData.xiXueWai) * 1f, 2)}%";
			m_fanshangshow.text = $"{Math.Round(((float)roleAttributeData.fanShang + roleAttributeData.fanShangWai) * 1f, 2)}%";
		}
	}

	private void InitSxData()
	{
		RoleAttributeData roleAttributeData = null;
		roleAttributeData = ((_pageContentViewData.NpcData != null) ? _pageContentViewData.NpcData.roleAttribute : Singleton<GDataManager>.Instance.playerData.roleAttribute);
		if (roleAttributeData != null)
		{
			if (_pageContentViewData.NpcData == null)
			{
				PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
				m_wlNum.text = (roleAttributeData.attributeWl + playerData.attributeWl_Other).ToString();
				m_jgNum.text = (roleAttributeData.attributeJg + playerData.attributeJg_Other).ToString();
				m_sfNum.text = (roleAttributeData.attributeSf + playerData.attributeSf_Other).ToString();
				m_nxNum.text = (roleAttributeData.attributeNx + playerData.attributeNx_Other).ToString();
				m_wxNum.text = (roleAttributeData.attributeWx + playerData.attributeWx_Other).ToString();
				m_mySxNum = playerData.surplusAttributeNum;
			}
			else
			{
				m_wlNum.text = (roleAttributeData.attributeWl + _pageContentViewData.NpcData.attributeWl_Other).ToString();
				m_jgNum.text = (roleAttributeData.attributeJg + _pageContentViewData.NpcData.attributeJg_Other).ToString();
				m_sfNum.text = (roleAttributeData.attributeSf + _pageContentViewData.NpcData.attributeSf_Other).ToString();
				m_nxNum.text = (roleAttributeData.attributeNx + _pageContentViewData.NpcData.attributeNx_Other).ToString();
				m_wxNum.text = (roleAttributeData.attributeWx + _pageContentViewData.NpcData.attributeWx_Other).ToString();
				m_mySxNum = _pageContentViewData.NpcData.surplusAttributeNum;
			}
			m_xsNum.text = m_mySxNum.ToString();
		}
	}

	private void SetRoleData()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		AttributeData jingjieData = Singleton<UIRoleAttributeDataManager>.Instance.GetJingjieData(_pageContentViewData.NpcData?.attribute ?? playerData.attribute);
		int num = _pageContentViewData.NpcData?.energy ?? playerData.SP;
		if (jingjieData != null)
		{
			m_attribute.text = jingjieData.name;
			string text = ((_pageContentViewData.NpcData == null) ? $"{num}/{jingjieData.energy + Singleton<PlayerDataManager>.Instance.GetOtherSp()}" : $"{num}/{jingjieData.energy}");
			m_jingli.text = text;
			m_jingliBar.Value = ((_pageContentViewData.NpcData == null) ? ((float)num * 1f / (float)(jingjieData.energy + Singleton<PlayerDataManager>.Instance.GetOtherSp())) : ((float)num * 1f / (float)jingjieData.energy));
		}
		m_ager.text = (_pageContentViewData.NpcData?.age ?? playerData.ager).ToString();
		m_live.text = (_pageContentViewData.NpcData?.lifeSpan ?? playerData.span).ToString();
		_ = _pageContentViewData.NpcData?.sect ?? playerData.sect;
		m_sect.text = (_pageContentViewData.NpcData?.sect ?? playerData.sect).ToString();
		m_sectLv.text = (_pageContentViewData.NpcData?.sectLv ?? playerData.sectLv).ToString();
	}

	private void UpdatePropAllot()
	{
		bool flag = _pageContentViewData.NpcData != null && _pageContentViewData.NpcData.inTeam != PlayerTeamType.Player;
		for (int i = 0; i < 5; i++)
		{
			Transform child = trans_Prop.GetChild(i);
			child.FindChildByName("Left (1)").gameObject.SetActive(!flag);
			child.FindChildByName("Right (1)").gameObject.SetActive(!flag);
			child.FindChildByName("Left").gameObject.SetActive(!flag);
			child.FindChildByName("Right").gameObject.SetActive(!flag);
		}
		trans_Prop.FindChildByName("num").gameObject.SetActive(!flag);
		trans_Prop.FindChildByName("tip2").gameObject.SetActive(!flag);
		m_czBtn.gameObject.SetActive(!flag);
		m_yesBtn_H.gameObject.SetActive(!flag);
	}

	public void WlLeftOnClick()
	{
		if (m_wlNums > 0)
		{
			m_wlNums--;
			m_mySxNum++;
			int num = _pageContentViewData.NpcData?.attributeWl_Other ?? Singleton<GDataManager>.Instance.playerData.attributeWl_Other;
			int num2 = _pageContentViewData.NpcData?.roleAttribute.attributeWl ?? Singleton<GDataManager>.Instance.playerData.roleAttribute.attributeWl;
			m_wlNum.text = (m_wlNums + num + num2).ToString();
			m_xsNum.text = m_mySxNum.ToString();
			m_yesBtn.gameObject.SetActive(value: true);
			m_yesBtn_H.gameObject.SetActive(value: false);
		}
	}

	public void WlRightOnClick()
	{
		if (m_mySxNum > 0)
		{
			m_wlNums++;
			m_mySxNum--;
			int num = _pageContentViewData.NpcData?.attributeWl_Other ?? Singleton<GDataManager>.Instance.playerData.attributeWl_Other;
			int num2 = _pageContentViewData.NpcData?.roleAttribute.attributeWl ?? Singleton<GDataManager>.Instance.playerData.roleAttribute.attributeWl;
			m_wlNum.text = (m_wlNums + num + num2).ToString();
			m_xsNum.text = m_mySxNum.ToString();
			m_yesBtn.gameObject.SetActive(value: true);
			m_yesBtn_H.gameObject.SetActive(value: false);
		}
	}

	public void JgLeftOnClick()
	{
		if (m_jgNums > 0)
		{
			m_jgNums--;
			m_mySxNum++;
			int num = _pageContentViewData.NpcData?.attributeJg_Other ?? Singleton<GDataManager>.Instance.playerData.attributeJg_Other;
			int num2 = _pageContentViewData.NpcData?.roleAttribute.attributeJg ?? Singleton<GDataManager>.Instance.playerData.roleAttribute.attributeJg;
			m_jgNum.text = (m_jgNums + num + num2).ToString();
			m_xsNum.text = m_mySxNum.ToString();
			m_yesBtn.gameObject.SetActive(value: true);
			m_yesBtn_H.gameObject.SetActive(value: false);
		}
	}

	public void JgRightOnClick()
	{
		if (m_mySxNum > 0)
		{
			m_jgNums++;
			m_mySxNum--;
			int num = _pageContentViewData.NpcData?.attributeJg_Other ?? Singleton<GDataManager>.Instance.playerData.attributeJg_Other;
			int num2 = _pageContentViewData.NpcData?.roleAttribute.attributeJg ?? Singleton<GDataManager>.Instance.playerData.roleAttribute.attributeJg;
			m_jgNum.text = (m_jgNums + num + num2).ToString();
			m_xsNum.text = m_mySxNum.ToString();
			m_yesBtn.gameObject.SetActive(value: true);
			m_yesBtn_H.gameObject.SetActive(value: false);
		}
	}

	public void SfLeftOnClick()
	{
		if (m_sfNums > 0)
		{
			m_sfNums--;
			m_mySxNum++;
			int num = _pageContentViewData.NpcData?.attributeSf_Other ?? Singleton<GDataManager>.Instance.playerData.attributeSf_Other;
			int num2 = _pageContentViewData.NpcData?.roleAttribute.attributeSf ?? Singleton<GDataManager>.Instance.playerData.roleAttribute.attributeSf;
			m_sfNum.text = (m_sfNums + num + num2).ToString();
			m_xsNum.text = m_mySxNum.ToString();
			m_yesBtn.gameObject.SetActive(value: true);
			m_yesBtn_H.gameObject.SetActive(value: false);
		}
	}

	public void SfRightOnClick()
	{
		if (m_mySxNum > 0)
		{
			m_sfNums++;
			m_mySxNum--;
			int num = _pageContentViewData.NpcData?.attributeSf_Other ?? Singleton<GDataManager>.Instance.playerData.attributeSf_Other;
			int num2 = _pageContentViewData.NpcData?.roleAttribute.attributeSf ?? Singleton<GDataManager>.Instance.playerData.roleAttribute.attributeSf;
			m_sfNum.text = (m_sfNums + num + num2).ToString();
			m_xsNum.text = m_mySxNum.ToString();
			m_yesBtn.gameObject.SetActive(value: true);
			m_yesBtn_H.gameObject.SetActive(value: false);
		}
	}

	public void NxLeftOnClick()
	{
		if (m_nxNums > 0)
		{
			m_nxNums--;
			m_mySxNum++;
			int num = _pageContentViewData.NpcData?.attributeNx_Other ?? Singleton<GDataManager>.Instance.playerData.attributeNx_Other;
			int num2 = _pageContentViewData.NpcData?.roleAttribute.attributeNx ?? Singleton<GDataManager>.Instance.playerData.roleAttribute.attributeNx;
			m_nxNum.text = (m_nxNums + num + num2).ToString();
			m_xsNum.text = m_mySxNum.ToString();
			m_yesBtn.gameObject.SetActive(value: true);
			m_yesBtn_H.gameObject.SetActive(value: false);
		}
	}

	public void NxRightOnClick()
	{
		if (m_mySxNum > 0)
		{
			m_nxNums++;
			m_mySxNum--;
			int num = _pageContentViewData.NpcData?.attributeNx_Other ?? Singleton<GDataManager>.Instance.playerData.attributeNx_Other;
			int num2 = _pageContentViewData.NpcData?.roleAttribute.attributeNx ?? Singleton<GDataManager>.Instance.playerData.roleAttribute.attributeNx;
			m_nxNum.text = (m_nxNums + num + num2).ToString();
			m_xsNum.text = m_mySxNum.ToString();
			m_yesBtn.gameObject.SetActive(value: true);
			m_yesBtn_H.gameObject.SetActive(value: false);
		}
	}

	public void WxLeftOnClick()
	{
		if (m_wxNums > 0)
		{
			m_wxNums--;
			m_mySxNum++;
			int num = _pageContentViewData.NpcData?.attributeWx_Other ?? Singleton<GDataManager>.Instance.playerData.attributeWx_Other;
			int num2 = _pageContentViewData.NpcData?.roleAttribute.attributeWx ?? Singleton<GDataManager>.Instance.playerData.roleAttribute.attributeWx;
			m_wxNum.text = (m_wxNums + num + num2).ToString();
			m_xsNum.text = m_mySxNum.ToString();
			m_yesBtn.gameObject.SetActive(value: true);
			m_yesBtn_H.gameObject.SetActive(value: false);
		}
	}

	public void WxRightOnClick()
	{
		if (m_mySxNum > 0)
		{
			m_wxNums++;
			m_mySxNum--;
			int num = _pageContentViewData.NpcData?.attributeWx_Other ?? Singleton<GDataManager>.Instance.playerData.attributeWx_Other;
			int num2 = _pageContentViewData.NpcData?.roleAttribute.attributeWx ?? Singleton<GDataManager>.Instance.playerData.roleAttribute.attributeWx;
			m_wxNum.text = (m_wxNums + num + num2).ToString();
			m_xsNum.text = m_mySxNum.ToString();
			m_yesBtn.gameObject.SetActive(value: true);
			m_yesBtn_H.gameObject.SetActive(value: false);
		}
	}

	private void ResetAttributeData()
	{
		if (!isRestAttribute)
		{
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("RestAttributeTipTxt"), 0L);
			return;
		}
		MyItemData myItemData = Singleton<GDataManager>.Instance.playerData.listMyItemData.Find((MyItemData data) => data.itemId == 908218);
		if (myItemData == null)
		{
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("ItemRestAttributeTipTxt"), 0L);
		}
		else
		{
			if (_pageContentViewData.NpcData != null && _pageContentViewData.NpcData.AgeState != NpcAgeState.Adult)
			{
				return;
			}
			PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
			RoleAttributeData roleAttribute = playerData.roleAttribute;
			int num = _pageContentViewData.NpcData?.roleAttribute.attributeWl ?? roleAttribute.attributeWl;
			int num2 = _pageContentViewData.NpcData?.roleAttribute.attributeJg ?? roleAttribute.attributeJg;
			int num3 = _pageContentViewData.NpcData?.roleAttribute.attributeSf ?? roleAttribute.attributeSf;
			int num4 = _pageContentViewData.NpcData?.roleAttribute.attributeNx ?? roleAttribute.attributeNx;
			int num5 = _pageContentViewData.NpcData?.roleAttribute.attributeWx ?? roleAttribute.attributeWx;
			m_wlNum.text = (_pageContentViewData.NpcData?.attributeWl_Other ?? playerData.attributeWl_Other).ToString();
			m_jgNum.text = (_pageContentViewData.NpcData?.attributeJg_Other ?? playerData.attributeJg_Other).ToString();
			m_sfNum.text = (_pageContentViewData.NpcData?.attributeSf_Other ?? playerData.attributeSf_Other).ToString();
			m_nxNum.text = (_pageContentViewData.NpcData?.attributeNx_Other ?? playerData.attributeNx_Other).ToString();
			m_wxNum.text = (_pageContentViewData.NpcData?.attributeWx_Other ?? playerData.attributeWx_Other).ToString();
			int num6 = num + num2 + num3 + num4 + num5;
			if (_pageContentViewData.NpcData == null)
			{
				Singleton<GDataManager>.Instance.playerData.surplusAttributeNum += num6;
				m_mySxNum = Singleton<GDataManager>.Instance.playerData.surplusAttributeNum;
			}
			else
			{
				_pageContentViewData.NpcData.surplusAttributeNum += num6;
				m_mySxNum = _pageContentViewData.NpcData.surplusAttributeNum;
			}
			m_xsNum.text = m_mySxNum.ToString();
			Dictionary<int, Dictionary<int, int>> dictionary = ((_pageContentViewData.NpcData == null) ? Singleton<GDataManager>.Instance.playerData.m_sanCaiBookData : _pageContentViewData.NpcData.m_sanCaiBookData);
			Dictionary<int, Dictionary<int, bool>> dictionary2 = ((_pageContentViewData.NpcData == null) ? Singleton<GDataManager>.Instance.playerData.m_sanCaiBookPosLockState : _pageContentViewData.NpcData.m_sanCaiBookPosLockState);
			if (dictionary != null)
			{
				foreach (Dictionary<int, int> value in dictionary.Values)
				{
					AddItem(value.Values.ToList());
				}
				dictionary.Clear();
			}
			if (dictionary2 != null)
			{
				dictionary2.Clear();
				if (_pageContentViewData.NpcData == null)
				{
					Singleton<PlayerDataManager>.Instance.SetSanCaiBookState(playerData);
				}
				else
				{
					Singleton<PlayerDataManager>.Instance.SetSanCaiBookState(dictionary2);
				}
			}
			playerData.RemoveItem(myItemData);
			isRestAttribute = false;
			RestSxAttribute();
		}
	}

	private void AddItem(List<int> allItemID)
	{
		List<MiJuanData> list = Singleton<GDataManager>.Instance.m_miJuanDataDic.Values.ToList();
		int i;
		for (i = 0; i < allItemID.Count; i++)
		{
			MiJuanData miJuanData = list.Find((MiJuanData data) => data.id == allItemID[i]);
			if (miJuanData != null)
			{
				MyItemData myItemData = new MyItemData();
				myItemData.itemId = miJuanData.ItemID;
				myItemData.count = 1;
				Singleton<GDataManager>.Instance.playerData.listMyItemData.Add(myItemData);
			}
		}
	}

	private void RestSxAttribute()
	{
		if (_pageContentViewData.NpcData == null)
		{
			RoleAttributeData roleAttribute = Singleton<GDataManager>.Instance.playerData.roleAttribute;
			roleAttribute.attributeWx = 0;
			roleAttribute.attributeWl = 0;
			roleAttribute.attributeJg = 0;
			roleAttribute.attributeSf = 0;
			roleAttribute.attributeNx = 0;
			Singleton<GDataManager>.Instance.playerData.MiJuanWuXingZhi = 0;
			Singleton<UIRoleAttributeDataManager>.Instance.SetRoleAttributeData(Singleton<GDataManager>.Instance.playerData);
		}
		else
		{
			_pageContentViewData.NpcData.roleAttribute.attributeWl = 0;
			_pageContentViewData.NpcData.roleAttribute.attributeSf = 0;
			_pageContentViewData.NpcData.roleAttribute.attributeNx = 0;
			_pageContentViewData.NpcData.roleAttribute.attributeJg = 0;
			_pageContentViewData.NpcData.roleAttribute.attributeWx = 0;
			_pageContentViewData.NpcData.MiJuanWuXingZhi = 0;
			Singleton<UIRoleAttributeDataManager>.Instance.SetNpcAttributeData(_pageContentViewData.NpcData);
		}
		ClearSxNum();
		SetAttributeSxData();
		m_yesBtn.gameObject.SetActive(value: false);
		m_yesBtn_H.gameObject.SetActive(value: true);
	}

	private void ClearSxNum()
	{
		m_wlNums = 0;
		m_jgNums = 0;
		m_sfNums = 0;
		m_nxNums = 0;
		m_wxNums = 0;
	}

	private void YesSxData()
	{
		if (_pageContentViewData.NpcData == null)
		{
			PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
			playerData.roleAttribute.attributeWl = m_wlNums + playerData.roleAttribute.attributeWl;
			playerData.roleAttribute.attributeJg = m_jgNums + playerData.roleAttribute.attributeJg;
			playerData.roleAttribute.attributeSf = m_sfNums + playerData.roleAttribute.attributeSf;
			playerData.roleAttribute.attributeNx = m_nxNums + playerData.roleAttribute.attributeNx;
			playerData.roleAttribute.attributeWx = m_wxNums + playerData.roleAttribute.attributeWx;
			playerData.surplusAttributeNum = m_mySxNum;
		}
		else if (_pageContentViewData.NpcData.IsOnPlayerTeam())
		{
			RoleAttributeData roleAttribute = _pageContentViewData.NpcData.roleAttribute;
			roleAttribute.attributeWl = m_wlNums + roleAttribute.attributeWl;
			roleAttribute.attributeJg = m_jgNums + roleAttribute.attributeJg;
			roleAttribute.attributeSf = m_sfNums + roleAttribute.attributeSf;
			roleAttribute.attributeNx = m_nxNums + roleAttribute.attributeNx;
			roleAttribute.attributeWx = m_wxNums + roleAttribute.attributeWx;
			_pageContentViewData.NpcData.surplusAttributeNum = m_mySxNum;
		}
		if (_pageContentViewData.NpcData == null)
		{
			Singleton<UIRoleAttributeDataManager>.Instance.SetRoleAttributeData(Singleton<GDataManager>.Instance.playerData);
		}
		else
		{
			Singleton<UIRoleAttributeDataManager>.Instance.SetNpcAttributeData(_pageContentViewData.NpcData);
		}
		ClearSxNum();
		SetAttributeSxData();
		isRestAttribute = true;
		m_yesBtn.gameObject.SetActive(value: false);
		m_yesBtn_H.gameObject.SetActive(value: true);
		GameEventManager.Instance.SetSelectGameObject(m_czBtn.gameObject);
	}

	private void UpdateLikesAndDislikes()
	{
		go_LikesAndDis.SetActive(_pageContentViewData.NpcData != null);
		trans_LikesAndDis.gameObject.SetActive(_pageContentViewData.NpcData != null);
		if (_pageContentViewData.NpcData == null)
		{
			return;
		}
		Dictionary<int, LikeData> likeDataDic = Singleton<GDataManager>.Instance.m_likeDataDic;
		GameObject original = trans_LikesAndDis.GetChild(0).gameObject;
		if (_pageContentViewData.NpcData.like != null)
		{
			for (int i = 0; i < _pageContentViewData.NpcData.like.Count; i++)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(original);
				gameObject.transform.SetParent(trans_LikesAndDis, worldPositionStays: false);
				gameObject.transform.FindChildByName("show/style_1").gameObject.SetActive(value: true);
				gameObject.transform.FindChildByName("show/Text").GetComponent<Text>().text = likeDataDic[_pageContentViewData.NpcData.like[i]].like;
				gameObject.SetActive(value: true);
				m_allObjList.Add(gameObject);
			}
		}
		if (_pageContentViewData.NpcData.hate != null)
		{
			for (int j = 0; j < _pageContentViewData.NpcData.hate.Count; j++)
			{
				GameObject gameObject2 = UnityEngine.Object.Instantiate(original);
				gameObject2.transform.SetParent(trans_LikesAndDis, worldPositionStays: false);
				gameObject2.transform.FindChildByName("show/style_2").gameObject.SetActive(value: true);
				gameObject2.transform.FindChildByName("show/Text").GetComponent<Text>().text = likeDataDic[_pageContentViewData.NpcData.hate[j]].like;
				gameObject2.transform.FindChildByName("show/Text").GetComponent<Text>().color = Color.red;
				gameObject2.SetActive(value: true);
				m_allObjList.Add(gameObject2);
			}
		}
	}

	public void OnGjPointerEnter(int index)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (_pageContentViewData.NpcData == null)
		{
			switch (index)
			{
			case 1:
				SetLaiYTip(index, playerData.m_gjOutList);
				break;
			case 2:
				SetLaiYTip(index, playerData.m_fyOutList);
				break;
			case 3:
				SetLaiYTip(index, playerData.m_qxsxList);
				break;
			case 4:
				SetLaiYTip(index, playerData.m_mzList);
				break;
			case 5:
				SetLaiYTip(index, playerData.m_sdList);
				break;
			case 6:
				SetLaiYTip(index, playerData.m_sbList);
				break;
			case 7:
				SetLaiYTip(index, playerData.m_tizzList);
				break;
			case 8:
				SetLaiYTip(index, playerData.m_tihfList);
				break;
			case 9:
				SetLaiYTip(index, playerData.m_njzzList);
				break;
			case 10:
				SetLaiYTip(index, playerData.m_cszqList);
				break;
			case 11:
				SetLaiYTip(index, playerData.m_baojiList);
				break;
			case 12:
				SetLaiYTip(index, playerData.m_mbaoList);
				break;
			case 13:
				SetLaiYTip(index, playerData.m_mqxhfList);
				break;
			case 14:
				SetLaiYTip(index, playerData.m_zqsxfList);
				break;
			case 15:
				SetLaiYTip(index, playerData.m_bjshfList);
				break;
			case 16:
				SetLaiYTip(index, playerData.m_bjjmfList);
				break;
			case 17:
				SetLaiYTip(index, playerData.m_xixuefList);
				break;
			case 18:
				SetLaiYTip(index, playerData.m_fanshangfList);
				break;
			case 19:
				SetLaiYTip(index, playerData.m_gjOutNeiList);
				break;
			case 20:
				SetLaiYTip(index, playerData.m_fyOutNeiList);
				break;
			}
		}
		else if (_pageContentViewData.NpcData != null)
		{
			NPCData npcData = _pageContentViewData.NpcData;
			switch (index)
			{
			case 1:
				SetLaiYTip(index, npcData.m_gjOutList);
				break;
			case 2:
				SetLaiYTip(index, npcData.m_fyOutList);
				break;
			case 3:
				SetLaiYTip(index, npcData.m_qxsxList);
				break;
			case 4:
				SetLaiYTip(index, npcData.m_mzList);
				break;
			case 5:
				SetLaiYTip(index, npcData.m_sdList);
				break;
			case 6:
				SetLaiYTip(index, npcData.m_sbList);
				break;
			case 7:
				SetLaiYTip(index, npcData.m_tizzList);
				break;
			case 8:
				SetLaiYTip(index, npcData.m_tihfList);
				break;
			case 9:
				SetLaiYTip(index, npcData.m_njzzList);
				break;
			case 10:
				SetLaiYTip(index, npcData.m_cszqList);
				break;
			case 11:
				SetLaiYTip(index, npcData.m_baojiList);
				break;
			case 12:
				SetLaiYTip(index, npcData.m_mbaoList);
				break;
			case 13:
				SetLaiYTip(index, npcData.m_mqxhfList);
				break;
			case 14:
				SetLaiYTip(index, npcData.m_zqsxfList);
				break;
			case 15:
				SetLaiYTip(index, npcData.m_bjshfList);
				break;
			case 16:
				SetLaiYTip(index, npcData.m_bjjmfList);
				break;
			case 17:
				SetLaiYTip(index, npcData.m_xixuefList);
				break;
			case 18:
				SetLaiYTip(index, npcData.m_fanshangfList);
				break;
			case 19:
				SetLaiYTip(index, npcData.m_gjOutNeiList);
				break;
			case 20:
				SetLaiYTip(index, npcData.m_fyOutNeiList);
				break;
			}
		}
	}

	private void SetLaiYTip(int index, Dictionary<int, int> data)
	{
		if (data == null)
		{
			return;
		}
		TipsShowContect tipsShowContect = new TipsShowContect();
		tipsShowContect.isYanChiShow = false;
		_ = Singleton<GDataManager>.Instance.playerData;
		tipsShowContect.m_title = "";
		string text = "";
		for (int i = 1; i < 6; i++)
		{
			if (data[i] != 0)
			{
				text = (((uint)(index - 11) > 1u && (uint)(index - 15) > 1u) ? (text + string.Format(m_myTips[i], data[i])) : (text + string.Format(m_myTips[i], (float)data[i] * 0.001f)));
			}
		}
		for (int j = 6; j < 14; j++)
		{
			text = ((!data.ContainsKey(j)) ? (text + string.Format(m_myTips[j], 0)) : ((j == 6 && (index == 11 || index == 12 || index == 9 || index == 17 || index == 18)) ? (text + string.Format(m_myTips[j], (float)data[j] * 0.01f)) : ((index != 15 && index != 16) ? (text + string.Format(m_myTips[j], data[j])) : (text + string.Format(m_myTips[j], (float)data[j] * 0.1f)))));
		}
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("ShuXing_1");
		string textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey("ShuXing_2");
		textByKey = textByKey.Replace("/r", "").Replace("\r", "");
		if (_pageContentViewData.NpcData != null && text.Contains(textByKey))
		{
			text = text.Replace(textByKey, textByKey2);
		}
		tipsShowContect.m_content = text;
		m_allSxTip[index - 1].SetUiData(tipsShowContect).ShowTip();
	}

	public void OnGjPointerExit(int index)
	{
		TipsShowContect tipsShowContect = new TipsShowContect();
		tipsShowContect.isYanChiShow = false;
		tipsShowContect.isShow = false;
		EventSystem.Fire(EventName.OnCommonTipsShow, tipsShowContect);
	}

	public void OnZyPointerEnter(int index)
	{
		Dictionary<int, AptitudeData> dicAptitudeData = Singleton<GDataManager>.Instance.dicAptitudeData;
		TipsShowContect tipsShowContect = new TipsShowContect();
		tipsShowContect.isYanChiShow = false;
		tipsShowContect.m_title = "";
		tipsShowContect.m_content = dicAptitudeData[index + 1].zyTip;
		if (m_allZyTip.Count > index)
		{
			m_allZyTip[index].SetUiData(tipsShowContect).ShowTip();
		}
	}

	public void OnZzPointerEnter(CommonTips tipWin)
	{
		Dictionary<int, AptitudeData> dicAptitudeData = Singleton<GDataManager>.Instance.dicAptitudeData;
		int result = 0;
		int.TryParse(tipWin.transform.parent.transform.name, out result);
		TipsShowContect tipsShowContect = new TipsShowContect();
		tipsShowContect.isYanChiShow = false;
		tipsShowContect.m_title = "";
		foreach (int key in dicAptitudeData.Keys)
		{
			if (result + 1 == key)
			{
				tipsShowContect.m_content = dicAptitudeData[key].zzTip;
				break;
			}
		}
		tipWin.SetUiData(tipsShowContect).ShowTip();
	}
}
