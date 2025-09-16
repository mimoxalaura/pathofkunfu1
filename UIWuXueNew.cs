using System;
using System.Collections.Generic;
using System.Linq;
using Gamepad.GamepadEventSystem;
using Gamepad.Selectable;
using GProject;
using GProject.Data;
using IEvent;
using Manager;
using Rewired;
using UI.UIRoleAttribute.Data;
using UnityEngine;
using UnityEngine.UI;

public class UIWuXueNew : ViewMonoBehaviour
{
	private enum EWXYanben
	{
		拳掌,
		单手轻刃,
		重刃,
		长兵,
		扇法,
		暗器,
		内功,
		轻功,
		腿脚,
		双手轻刃,
		绳镖,
		弓箭,
		软鞭,
		火器,
		短兵,
		Max
	}

	private enum EWXYanbenEnglish
	{
		FistAndPalm,
		Blade,
		HeavyBlade,
		Polearm,
		Fan,
		Throwing,
		Internal,
		Lightness,
		Kicks,
		TwoBlade,
		RopeDart,
		Archery,
		SoftWhip,
		Firearms,
		Short,
		Max
	}

	private enum ETongshi
	{
		拳掌 = 0,
		单手轻刃 = 1,
		重刃 = 2,
		长兵 = 3,
		扇法 = 4,
		暗器 = 5,
		腿脚 = 8,
		双手轻刃 = 9,
		绳镖 = 10,
		弓箭 = 11,
		软鞭 = 12,
		火器 = 13,
		短兵 = 14
	}

	private enum ETongshiEnglish
	{
		FistAndPalm = 0,
		Blade = 1,
		HeavyBlade = 2,
		Polearm = 3,
		Fan = 4,
		Throwing = 5,
		Kicks = 8,
		TwoBlade = 9,
		RopeDart = 10,
		Archery = 11,
		SoftWhip = 12,
		Firearms = 13,
		Short = 14
	}

	private enum ESanXue
	{
		格挡,
		闪躲,
		纵跃,
		轻击,
		重击,
		Max
	}

	private enum ESanXueEnglish
	{
		Block,
		Dodge,
		Leap,
		LightAttack,
		HeavyAttack,
		Max
	}

	private enum ETSType
	{
		散学,
		轻击,
		重击,
		通用技能,
		Max
	}

	[SerializeField]
	[BindField("WuXue")]
	private GameObject go_Main;

	[SerializeField]
	[BindField("WuXue/Text_SanXue/BtnHelper")]
	private Button btn_helpBtn1;

	[SerializeField]
	[BindField("WuXue/Text_TongShi/BtnHelper")]
	private Button btn_helpBtn2;

	[SerializeField]
	[BindField("WuXue/Text_YanBen/BtnHelper")]
	private Button btn_helpBtn3;

	[SerializeField]
	[BindField("WuQi/Image")]
	private Image img_wqIcon;

	[SerializeField]
	[BindField("WuXue/Content_SanXue")]
	private Transform content_sanxue;

	[SerializeField]
	[BindField("WuXue/Content_TongShi")]
	private Transform content_tongshi;

	[SerializeField]
	[BindField("WuXue/Content_YanBen")]
	public Transform content_wuxue;

	[SerializeField]
	[BindField("WuXue/BtnQingGong")]
	private Button btnQinGong_YanBen;

	[SerializeField]
	[BindField("WuXue/BtnNeiGong")]
	private Button btnNeiGong_YanBen;

	[SerializeField]
	[BindField("WuXue/obj_wugong/ItemSkill/Text_btn")]
	private Text txt_wxKey1;

	[SerializeField]
	[BindField("WuXue/obj_wugong/ItemSkill2/Text_btn")]
	private Text txt_wxKey2;

	[SerializeField]
	[BindField("WuXue/obj_wugong/ItemSkill3/Text_btn")]
	private Text txt_wxKey3;

	[SerializeField]
	[BindField("WuXue/obj_tongshi/ItemSkill/Text_btn")]
	private Text txt_wxKey4;

	[SerializeField]
	[BindField("WuXue/obj_tongshi/ItemSkill2/Text_btn")]
	private Text txt_wxKey5;

	[SerializeField]
	[BindField("WuXue/obj_neijing_qinggong/ItemSkill/Text_btn")]
	private Text txt_wxKeyR;

	[SerializeField]
	[BindField("WuXue/obj_neijing_qinggong/ItemSkill2/Text_btn")]
	private Text txt_wxKeyF;

	[SerializeField]
	[BindField("WuXue/objSanXue/ItemSkill/Text_btn")]
	private Text txt_sxqj;

	[SerializeField]
	[BindField("WuXue/objSanXue/ItemSkill2/Text_btn")]
	private Text txt_sxzj;

	[SerializeField]
	[BindField("WuXue/objSanXue/ItemSkill3/Text_btn")]
	private Text txt_sxjz;

	[SerializeField]
	[BindField("WuXue/objSanXue/ItemSkill4/Text_btn")]
	private Text txt_sxsd;

	[SerializeField]
	[BindField("WuXue/objSanXue/ItemSkill5/Text_btn")]
	private Text txt_sxzy;

	[SerializeField]
	[BindField("WuXue/objSanXue/ItemSkill/Icon")]
	private Image img_sxqj;

	[SerializeField]
	[BindField("WuXue/objSanXue/ItemSkill2/Icon")]
	private Image img_sxzj;

	[SerializeField]
	[BindField("WuXue/objSanXue/ItemSkill3/Icon")]
	private Image img_sxjz;

	[SerializeField]
	[BindField("WuXue/objSanXue/ItemSkill4/Icon")]
	private Image img_sxsd;

	[SerializeField]
	[BindField("WuXue/objSanXue/ItemSkill5/Icon")]
	private Image img_sxzy;

	[SerializeField]
	[BindField("WuXue/Btn_WuGong")]
	private Button btn_wxLeft;

	[SerializeField]
	[BindField("WuXue/Btn_WuGong/Icon")]
	private Image img_wxLeft;

	[SerializeField]
	[BindField("WuXue/obj_wugong/ItemSkill/Icon")]
	private Image img_wxL1;

	[SerializeField]
	[BindField("WuXue/obj_wugong/ItemSkill2/Icon")]
	private Image img_wxL2;

	[SerializeField]
	[BindField("WuXue/obj_wugong/ItemSkill3/Icon")]
	private Image img_wxL3;

	[SerializeField]
	[BindField("WuXue/Btn_TongShi")]
	private Button btn_wxRight;

	[SerializeField]
	[BindField("WuXue/Btn_TongShi/Icon")]
	private Image img_wxRight;

	[SerializeField]
	[BindField("WuXue/obj_tongshi/ItemSkill/Icon")]
	private Image img_wxR1;

	[SerializeField]
	[BindField("WuXue/obj_tongshi/ItemSkill2/Icon")]
	private Image img_wxR2;

	[SerializeField]
	[BindField("WuXue/Btn_NeiGong")]
	private Button btn_ng;

	[SerializeField]
	[BindField("WuXue/Btn_NeiGong/Icon")]
	private Image img_neigong;

	[SerializeField]
	[BindField("WuXue/obj_neijing_qinggong/ItemSkill/Icon")]
	private Image img_ngSmall;

	[SerializeField]
	[BindField("WuXue/Btn_QingGong")]
	private Button btn_qg;

	[SerializeField]
	[BindField("WuXue/Btn_QingGong/Icon")]
	private Image img_qinggong;

	[SerializeField]
	[BindField("WuXue/obj_neijing_qinggong/ItemSkill2/Icon")]
	private Image img_qgSmall;

	[SerializeField]
	[BindField("go_tongshi")]
	private GameObject go_tongshi;

	[SerializeField]
	[BindField("go_tongshi/panel_tsDesc/txt_tsDesName")]
	private Text txt_tsDesName;

	[SerializeField]
	[BindField("go_tongshi/panel_tsDesc/txt_tsDes")]
	private Text txt_tsDes;

	[SerializeField]
	[BindField("go_tongshi/panel_tsJiacheng/Tip2/txt_tsXiuwei")]
	private Text txt_tsXiuwei;

	[SerializeField]
	[BindField("go_tongshi/panel_tsRightList/Viewport/Content")]
	private Transform content_tsRightList;

	[SerializeField]
	[BindField("go_tongshi/panel_tsZhujie/trans_wxZhujie/Horizontal/Content1/Content")]
	private Transform content_tsList;

	[SerializeField]
	[BindField("go_tongshi/btn_tsBack")]
	private Button btn_tsBack;

	[SerializeField]
	[BindField("go_tongshi/btn_tsUse")]
	private Button btn_tsUse;

	[SerializeField]
	[BindField("go_tongshi/go_tsEmpty")]
	private GameObject go_tsEmpty;

	[SerializeField]
	[BindField("go_tongshi/panel_tsDesc")]
	private GameObject panel_tsDesc;

	[SerializeField]
	[BindField("go_tongshi/panel_tsJiacheng")]
	private GameObject panel_tsJiacheng;

	[SerializeField]
	[BindField("go_tongshi/panel_tsZhujie")]
	private GameObject panel_tsZhujie;

	[SerializeField]
	[BindField("go_tongshi/panel_tsZhujie/go_tsLeft")]
	private GameObject go_tsLeft;

	[SerializeField]
	[BindField("go_tongshi/panel_tsZhujie/go_tsRight")]
	private GameObject go_tsRight;

	[SerializeField]
	[BindField("go_tongshi/panel_tsZhujie/go_tsLeft/btn_tsLeft")]
	private Button btn_tsLeft;

	[SerializeField]
	[BindField("go_tongshi/panel_tsZhujie/go_tsRight/btn_tsRight")]
	private Button btn_tsRight;

	[SerializeField]
	[BindField("go_tongshi/panel_tsZhujie/go_tsSanxue")]
	private GameObject go_tsSanxue;

	[SerializeField]
	[BindField("go_tongshi/panel_tsZhujie/go_tsSanxue/btn_tsSanxue")]
	private Button btn_tsSanxue;

	[SerializeField]
	[BindField("go_tongshi/label_WxName")]
	private Text txt_wxTitleName;

	[SerializeField]
	[BindField("go_tongshi/PanelSkill/ContentSkill")]
	private Transform ContentSkill;

	[SerializeField]
	[BindField("go_wuxue")]
	private GameObject go_Wuxue;

	[SerializeField]
	[BindField("go_wuxue/btn_wxBack")]
	private Button btn_wxBack;

	[SerializeField]
	[BindField("go_wuxue/btn_wxUse")]
	public Button btn_wxUse;

	[SerializeField]
	[BindField("go_wuxue/txt_WxName")]
	private Text txt_WxName;

	[SerializeField]
	[BindField("go_wuxue/txt_wxDes")]
	private Text txt_WxDes;

	[SerializeField]
	[BindField("go_wuxue/txt_WuXueAdd/txt_Add")]
	private Text txt_wxJiacheng;

	[SerializeField]
	[BindField("go_wuxue/panel_WxXiuWei/Tip2/txt_wxXiuwei")]
	private Text txt_wxXiuwei;

	[SerializeField]
	[BindField("go_wuxue/panel_WxXiuWei")]
	private GameObject obj_wxXiuwei;

	[SerializeField]
	[BindField("go_wuxue/panel_wxRightList/Viewport/Content")]
	private Transform trans_wxRightList;

	[SerializeField]
	[BindField("go_wuxue/PanelSkill/ContentSkill")]
	private Transform ContentSkill_WX;

	[SerializeField]
	[BindField("go_wuxue/PanelSkillZong/ContentSkill")]
	private Transform ContentSkillZong;

	[SerializeField]
	[BindField("go_wuxue/ScrollView_XinJue/Viewport/Content")]
	private Transform ContentXinJue;

	[SerializeField]
	[BindField("go_wuxue/ScrollView_XinJue/XinJBg")]
	private Transform ContentXinJueBg;

	[SerializeField]
	[BindField("go_wuxue/txt_wxDes")]
	private GameObject panelDesc;

	[SerializeField]
	[BindField("go_wuxue/txt_WuXueAdd")]
	private GameObject panelJiacheng;

	[SerializeField]
	[BindField("go_wuxue/ScrollView_XinJue")]
	private GameObject panel_Xinjue;

	[SerializeField]
	[BindField("go_wuxue/PanelSkillZong")]
	private GameObject Panel_Zhaoshi;

	[SerializeField]
	[BindField("go_wuxue/PanelSkill")]
	private GameObject Panel_Zhujie;

	public bool isPlayer = true;

	private PlayerData playerData;

	public NPCData npcData;

	private int m_nowCheckWxId;

	private UIWuXueNew2 m_uIWuX2;

	private int m_getNowSkillId;

	public SubmitBySelectable _selectableItem;

	private int tglIndex;

	private int selectTsIdx;

	private GameObject selectTsGo;

	private ESanXue selectSXType;

	private string curTSF;

	private string curTSR;

	private EWXYanben curWXYanben = EWXYanben.Max;

	private Dictionary<int, BattleXinJueData> xjConfs;

	private Dictionary<string, Text> mainSxTxt = new Dictionary<string, Text>();

	private Dictionary<string, Image> mainSxImg = new Dictionary<string, Image>();

	private const int tongshiLength = 13;

	private int[] tsSkillIds = new int[13]
	{
		101000, 102000, 103000, 104000, 105000, 106000, 109000, 110000, 111000, 112000,
		113000, 114000, 115000
	};

	private List<GameObject> m_allObjListWx = new List<GameObject>();

	private int m_nowSkillId;

	public override void OnAwake()
	{
		InitHelpInfo();
		m_uIWuX2 = base.transform.GetComponent<UIWuXueNew2>();
	}

	private void OnEnable()
	{
		GameEventManager.Instance.AddButtonDownInputEvent(ChangeWuXueToggleUp, GameEventManager.Instance.UIEvents[9]);
		GameEventManager.Instance.AddButtonDownInputEvent(ChangeWuXueToggleDown, GameEventManager.Instance.UIEvents[10]);
	}

	private void OnDisable()
	{
		GameEventManager.Instance.RemoveInputEvent(ChangeWuXueToggleUp);
		GameEventManager.Instance.RemoveInputEvent(ChangeWuXueToggleDown);
	}

	public override void OnShow(ViewData data = null)
	{
		if (data != null)
		{
			PageContentViewData pageContentViewData = (PageContentViewData)data;
			isPlayer = pageContentViewData.NpcData == null;
			npcData = pageContentViewData.NpcData;
		}
		if (base.transform.localScale.x < float.Epsilon)
		{
			base.transform.localScale = Vector3.one;
		}
		InitData();
		InitWuQiImage();
		InitMain();
		RedPointItem[] componentsInChildren = base.transform.GetComponentsInChildren<RedPointItem>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].gameObject.SetActive(isPlayer);
		}
		_selectableItem = null;
		base.gameObject.SetActive(value: true);
		EventSystem.Bind(EventName.UpDataWuXueXiuWei, RefreshWxXiuwei);
	}

	public override void OnHide()
	{
		base.gameObject.SetActive(value: false);
		EventSystem.UnBind(EventName.UpDataWuXueXiuWei, RefreshWxXiuwei);
	}

	private void ChangeWuXueToggleUp(InputActionEventData eventData)
	{
		Button button = null;
		if (go_Wuxue.gameObject.activeInHierarchy)
		{
			if (tglIndex - 1 < 0)
			{
				return;
			}
			tglIndex--;
			if (trans_wxRightList.GetChild(tglIndex).gameObject.activeInHierarchy)
			{
				button = trans_wxRightList.GetChild(tglIndex).FindChildByName("GoBtn").GetComponent<Button>();
			}
		}
		else if (go_tongshi.activeInHierarchy)
		{
			if (tglIndex - 1 < 0)
			{
				return;
			}
			tglIndex--;
			if (content_tsRightList.GetChild(tglIndex).gameObject.activeInHierarchy)
			{
				button = content_tsRightList.GetChild(tglIndex).FindChildByName("GoBtn").GetComponent<Button>();
			}
		}
		if (button != null)
		{
			button.onClick?.Invoke();
		}
	}

	private void ChangeWuXueToggleDown(InputActionEventData eventData)
	{
		Button button = null;
		if (go_Wuxue.gameObject.activeInHierarchy)
		{
			if (tglIndex + 1 >= trans_wxRightList.childCount)
			{
				return;
			}
			tglIndex++;
			if (trans_wxRightList.GetChild(tglIndex).gameObject.activeInHierarchy)
			{
				button = trans_wxRightList.GetChild(tglIndex).FindChildByName("GoBtn").GetComponent<Button>();
			}
		}
		else if (go_tongshi.activeInHierarchy)
		{
			if (tglIndex + 1 >= content_tsRightList.childCount)
			{
				return;
			}
			tglIndex++;
			if (content_tsRightList.GetChild(tglIndex).gameObject.activeInHierarchy)
			{
				button = content_tsRightList.GetChild(tglIndex).FindChildByName("GoBtn").GetComponent<Button>();
			}
		}
		if (button != null)
		{
			button.onClick?.Invoke();
		}
	}

	private void RefreshWxXiuwei()
	{
		long xiuwei = GetXiuwei();
		txt_tsXiuwei.text = xiuwei.ToString();
		Dictionary<int, List<string>> allSkillList = GetAllSkillList();
		txt_tsXiuwei.text = xiuwei.ToString();
		txt_wxXiuwei.text = xiuwei.ToString();
		if (allSkillList == null)
		{
			return;
		}
		Dictionary<string, SkillGrowData> dicSkillGrowData = Singleton<GDataManager>.Instance.dicSkillGrowData;
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		foreach (int key in allSkillList.Keys)
		{
			if (key != m_nowCheckWxId)
			{
				continue;
			}
			for (int i = 0; i < allSkillList[key].Count; i++)
			{
				string text = allSkillList[key][i];
				List<string> list3 = GetOpenedSkillList();
				if (list3 == null)
				{
					list3 = new List<string>();
				}
				if (!list3.Contains(text) || !dicSkillGrowData.ContainsKey(text))
				{
					continue;
				}
				List<string> list4 = new List<string>();
				list4 = list4.GetNumList(dicSkillGrowData[text].effect, ';');
				for (int j = 0; j < list4.Count; j++)
				{
					List<string> list5 = new List<string>();
					list5 = list5.GetNumList(list4[j], '+');
					if (list5.Count >= 2)
					{
						list.Add(list5[0]);
						list2.Add(list5[1]);
					}
				}
			}
			break;
		}
		List<string> list6 = new List<string>();
		List<int> list7 = new List<int>();
		for (int k = 0; k < list.Count; k++)
		{
			int result = 0;
			int.TryParse(list2[k], out result);
			if (result == 0)
			{
				Debug.LogError("????????????0===" + k);
			}
			else if (list6.Contains(list[k]))
			{
				for (int l = 0; l < list6.Count; l++)
				{
					if (list6[l] == list[k])
					{
						list7[l] += result;
					}
				}
			}
			else
			{
				list6.Add(list[k]);
				list7.Add(result);
			}
		}
		txt_wxJiacheng.text = "";
		for (int m = 0; m < list6.Count; m++)
		{
			if (m == list6.Count - 1)
			{
				txt_wxJiacheng.text += $"{list6[m]}+{list7[m]}";
			}
			else
			{
				txt_wxJiacheng.text += $"{list6[m]}+{list7[m]};";
			}
		}
	}

	private void InitData()
	{
		curWXYanben = EWXYanben.Max;
		if (!isPlayer)
		{
			return;
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		this.playerData = new PlayerData();
		this.playerData.m_allSkillList = new Dictionary<int, List<string>>(playerData.m_allSkillList);
		this.playerData.m_tongyongWuXue = new Dictionary<int, List<string>>(playerData.m_tongyongWuXue);
		this.playerData.m_myNxSkillList = new Dictionary<int, string>(playerData.m_myNxSkillList);
		this.playerData.m_myQgSkillList = new Dictionary<int, string>(playerData.m_myQgSkillList);
		if (UIAttributeExtra.Instance != null && UIAttributeExtra.Instance.SkillList != null && UIAttributeExtra.Instance.SkillList.Count != 0)
		{
			foreach (KeyValuePair<int, Dictionary<int, string>> skill in UIAttributeExtra.Instance.SkillList)
			{
				Singleton<GDataManager>.Instance.playerData.m_myWxSkillList[skill.Key] = new Dictionary<int, string>(skill.Value);
			}
		}
		this.playerData.m_myWxSkillList = new Dictionary<int, Dictionary<int, string>>(Singleton<GDataManager>.Instance.playerData.m_myWxSkillList);
		if (!string.IsNullOrEmpty(playerData.m_tongyongR))
		{
			playerData.AutoEquipTongshi(playerData.m_tongyongR);
		}
		if (!string.IsNullOrEmpty(playerData.m_tongyongF))
		{
			playerData.AutoEquipTongshi(playerData.m_tongyongF);
		}
		playerData.AutoLearnDefaultSkill();
		this.playerData.m_allQingji = playerData.m_allQingji;
		this.playerData.m_myQingji = playerData.m_myQingji;
		if (playerData.m_myXinJue == null)
		{
			this.playerData.m_myXinJue = new Dictionary<int, int>();
		}
		else
		{
			this.playerData.m_myXinJue = new Dictionary<int, int>(playerData.m_myXinJue);
		}
		if (playerData.m_equipXJOfWuxue == null)
		{
			playerData.m_equipXJOfWuxue = new Dictionary<int, Dictionary<int, int>>();
		}
	}

	private void InitMain()
	{
		BackToMain();
		InitTongshiBtns();
		InitMainList_Yanben();
		InitPanelWuxue();
	}

	private void InitPanelWuxue()
	{
		btn_wxBack.onClick.RemoveAllListeners();
		btn_wxBack.onClick.AddListener(delegate
		{
			BackToMain();
		});
		btn_wxUse.gameObject.SetActive(isPlayer || npcData.IsOnPlayerTeam());
		btn_wxUse.onClick.RemoveAllListeners();
		btn_wxUse.onClick.AddListener(delegate
		{
			Dictionary<int, BattleWuxueToSkillData> dicBattleWuxueToSkillData = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
			Dictionary<string, BattleSkillData> dicBattleSkillData = Singleton<GDataManager>.Instance.dicBattleSkillData;
			if (curWXYanben == EWXYanben.轻功)
			{
				List<string> listSkill = dicBattleWuxueToSkillData[m_nowSkillId].GetListSkill();
				string value = "";
				foreach (string item in listSkill)
				{
					if (dicBattleSkillData[item].ActiveType == BattleSkillActiveType.主动)
					{
						value = item;
					}
				}
				if (isPlayer)
				{
					playerData.m_myQgSkillList = new Dictionary<int, string>();
					playerData.m_myQgSkillList[m_nowSkillId] = value;
				}
				else
				{
					npcData.m_myQgSkillList = new Dictionary<int, string>();
					npcData.m_myQgSkillList[m_nowSkillId] = value;
				}
				SaveWxData(initXinjue: false);
			}
			else if (curWXYanben == EWXYanben.内功)
			{
				List<string> listSkill2 = dicBattleWuxueToSkillData[m_nowSkillId].GetListSkill();
				string value2 = "";
				foreach (string item2 in listSkill2)
				{
					if (dicBattleSkillData[item2].ActiveType == BattleSkillActiveType.主动)
					{
						value2 = item2;
					}
				}
				if (isPlayer)
				{
					playerData.m_myNxSkillList = new Dictionary<int, string>();
					playerData.m_myNxSkillList[m_nowSkillId] = value2;
				}
				else
				{
					npcData.m_myNxSkillList = new Dictionary<int, string>();
					npcData.m_myNxSkillList[m_nowSkillId] = value2;
				}
				SaveWxData(initXinjue: false);
			}
			else
			{
				if (isPlayer)
				{
					UIAttributeExtra.Instance.SkillList = new Dictionary<int, Dictionary<int, string>>();
					foreach (KeyValuePair<int, Dictionary<int, string>> myWxSkill in Singleton<GDataManager>.Instance.playerData.m_myWxSkillList)
					{
						UIAttributeExtra.Instance.SkillList[myWxSkill.Key] = new Dictionary<int, string>(myWxSkill.Value);
					}
					playerData.m_myWxSkillList.Clear();
					playerData.m_myWxSkillList[m_nowSkillId] = new Dictionary<int, string>();
				}
				else if (!npcData.m_myWxSkillList.ContainsKey(m_nowSkillId))
				{
					npcData.m_myWxSkillList.Clear();
					npcData.m_myWxSkillList[m_nowSkillId] = new Dictionary<int, string>();
				}
				int num = 1;
				if (dicBattleWuxueToSkillData.ContainsKey(m_nowSkillId))
				{
					foreach (string item3 in dicBattleWuxueToSkillData[m_nowSkillId].GetListSkill())
					{
						if (dicBattleSkillData.ContainsKey(item3) && dicBattleSkillData[item3].ActiveType == BattleSkillActiveType.主动)
						{
							if (isPlayer)
							{
								UIAttributeExtra.Instance.SkillList = new Dictionary<int, Dictionary<int, string>>();
								foreach (KeyValuePair<int, Dictionary<int, string>> myWxSkill2 in Singleton<GDataManager>.Instance.playerData.m_myWxSkillList)
								{
									UIAttributeExtra.Instance.SkillList[myWxSkill2.Key] = new Dictionary<int, string>(myWxSkill2.Value);
								}
								playerData.m_myWxSkillList[m_nowSkillId][num] = item3;
							}
							else
							{
								npcData.m_myWxSkillList[m_nowSkillId][num] = item3;
							}
							num++;
						}
					}
				}
				SaveWxData(initXinjue: true);
			}
			UpdateWxUseBtn(m_nowSkillId);
		});
	}

	private void UnEquipXinjue(int key)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.m_equipXJOfWuxue == null || !playerData.m_equipXJOfWuxue.ContainsKey(m_nowCheckWxId) || !playerData.m_equipXJOfWuxue[m_nowCheckWxId].ContainsKey(key))
		{
			return;
		}
		int num = playerData.m_equipXJOfWuxue[m_nowCheckWxId][key];
		if (playerData.m_myXinJue != null)
		{
			int num2 = 0;
			foreach (KeyValuePair<int, int> item in playerData.m_myXinJue)
			{
				if (item.Value == num)
				{
					num2 = item.Key;
					break;
				}
			}
			if (num2 != 0)
			{
				playerData.m_myXinJue[num2] = 0;
			}
		}
		playerData.m_equipXJOfWuxue[m_nowCheckWxId][key] = 0;
	}

	private void SaveWxData(bool initXinjue)
	{
		if (isPlayer)
		{
			PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
			playerData.m_allSkillList = new Dictionary<int, List<string>>(this.playerData.m_allSkillList);
			playerData.m_tongyongWuXue = new Dictionary<int, List<string>>(this.playerData.m_tongyongWuXue);
			playerData.m_myNxSkillList = new Dictionary<int, string>(this.playerData.m_myNxSkillList);
			playerData.m_myQgSkillList = new Dictionary<int, string>(this.playerData.m_myQgSkillList);
			if (this.playerData.m_myWxSkillList.Count > 0)
			{
				if (UIAttributeExtra.Instance != null && UIAttributeExtra.Instance.SkillList != null && UIAttributeExtra.Instance.SkillList.Count != 0)
				{
					foreach (KeyValuePair<int, Dictionary<int, string>> skill in UIAttributeExtra.Instance.SkillList)
					{
						Singleton<GDataManager>.Instance.playerData.m_myWxSkillList[skill.Key] = new Dictionary<int, string>(skill.Value);
					}
				}
				playerData.m_myWxSkillList = new Dictionary<int, Dictionary<int, string>>(this.playerData.m_myWxSkillList);
			}
			if (initXinjue)
			{
				playerData.m_myXinJue = new Dictionary<int, int>();
				if (playerData.m_equipXJOfWuxue.ContainsKey(m_nowCheckWxId))
				{
					foreach (int key in playerData.m_equipXJOfWuxue[m_nowCheckWxId].Keys)
					{
						playerData.m_myXinJue[key] = playerData.m_equipXJOfWuxue[m_nowCheckWxId][key];
					}
				}
			}
			UIAttributeExtra.Instance.SkillList = new Dictionary<int, Dictionary<int, string>>();
			foreach (KeyValuePair<int, Dictionary<int, string>> myWxSkill in Singleton<GDataManager>.Instance.playerData.m_myWxSkillList)
			{
				UIAttributeExtra.Instance.SkillList[myWxSkill.Key] = new Dictionary<int, string>(myWxSkill.Value);
			}
		}
		else
		{
			npcData.m_allSkillList = new Dictionary<int, List<string>>(npcData.m_allSkillList);
			npcData.m_myNxSkillList = new Dictionary<int, string>(npcData.m_myNxSkillList);
			npcData.m_myQgSkillList = new Dictionary<int, string>(npcData.m_myQgSkillList);
			if (npcData.m_myWxSkillList.Count > 0)
			{
				npcData.m_myWxSkillList = new Dictionary<int, Dictionary<int, string>>(npcData.m_myWxSkillList);
			}
			npcData.m_myXinJue = new Dictionary<int, int>();
			if (npcData.m_equipXJOfWuxue == null)
			{
				npcData.m_equipXJOfWuxue = new Dictionary<int, Dictionary<int, int>>();
			}
			if (npcData.m_equipXJOfWuxue.ContainsKey(m_nowCheckWxId))
			{
				foreach (int key2 in npcData.m_equipXJOfWuxue[m_nowCheckWxId].Keys)
				{
					npcData.m_myXinJue[key2] = npcData.m_equipXJOfWuxue[m_nowCheckWxId][key2];
				}
			}
		}
		UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Success" : "技能保存成功", 0L);
	}

	private void InitTongshiBtns()
	{
		btn_tsBack.onClick.RemoveAllListeners();
		btn_tsBack.onClick.AddListener(delegate
		{
			BackToMain();
		});
	}

	public void BackToMain(Action callBack = null)
	{
		if (base.transform.FindChildByName("MixSkillPanel").gameObject.activeInHierarchy)
		{
			base.transform.FindChildByName("MixSkillPanel").gameObject.SetActive(value: false);
			go_Main.SetActive(value: true);
		}
		else if (!go_Main.activeInHierarchy)
		{
			go_Main.SetActive(value: true);
			go_Wuxue.SetActive(value: false);
			go_tongshi.SetActive(value: false);
			InitMainDown();
			InitMainList_Sanxue();
			InitMainList_Tongshi();
			if (_selectableItem != null)
			{
				GameEventManager.Instance.SetSelectGameObject(_selectableItem);
			}
		}
		else
		{
			callBack?.Invoke();
		}
	}

	private void InitWuQiImage()
	{
		if (isPlayer)
		{
			PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
			Singleton<GDataManager>.Instance.LoadAvatarPath(img_wqIcon, $"wuxue/{playerData.GetWeaponId()}", delegate
			{
				img_wqIcon.SetNativeSize();
			});
		}
		else if (npcData != null)
		{
			Singleton<GDataManager>.Instance.LoadAvatarPath(img_wqIcon, $"wuxue/{(int)npcData.GetWeaponTypeSmall()}", delegate
			{
				img_wqIcon.SetNativeSize();
			});
		}
	}

	private void InitHelpInfo()
	{
		if (WordManager.Singleton.Open)
		{
			TipsShowContect tipsShowContect = new TipsShowContect();
			tipsShowContect.isYanChiShow = false;
			tipsShowContect.m_content = WordManager.Singleton.GetWord(729);
			btn_helpBtn1.GetComponent<CommonTips>().SetUiData(tipsShowContect);
			TipsShowContect tipsShowContect2 = new TipsShowContect();
			tipsShowContect2.isYanChiShow = false;
			tipsShowContect2.m_content = WordManager.Singleton.GetWord(730);
			btn_helpBtn2.GetComponent<CommonTips>().SetUiData(tipsShowContect2);
			TipsShowContect tipsShowContect3 = new TipsShowContect();
			tipsShowContect3.isYanChiShow = false;
			tipsShowContect3.m_content = WordManager.Singleton.GetWord(731);
			btn_helpBtn3.GetComponent<CommonTips>().SetUiData(tipsShowContect3);
		}
		else
		{
			TipsShowContect tipsShowContect4 = new TipsShowContect();
			tipsShowContect4.isYanChiShow = false;
			tipsShowContect4.m_content = "江湖散学是各类武器的普通攻击，重击，格挡，跳跃，弹反等等。\n\n当你切换武器类型的时候，会自动切换到对应武器种类的江湖散学。\n\n可以在各地武馆购买学习。";
			btn_helpBtn1.GetComponent<CommonTips>().SetUiData(tipsShowContect4);
			TipsShowContect tipsShowContect5 = new TipsShowContect();
			tipsShowContect5.isYanChiShow = false;
			tipsShowContect5.m_content = "江湖通式是各类武器的通用技能，不消耗真气而是消耗体力使用的技能，一般是浮空技或者位移技，可以强制中断当前的普通攻击释放。\n\n当你切换武器类型的时候，会自动切换到对应武器种类的江湖通式。\n\n可以在各地武馆购买学习。";
			btn_helpBtn2.GetComponent<CommonTips>().SetUiData(tipsShowContect5);
			TipsShowContect tipsShowContect6 = new TipsShowContect();
			tipsShowContect6.isYanChiShow = false;
			tipsShowContect6.m_content = "武学研本是各类武器的高级技能以及内功轻功，需要消耗真气使用的技能，可以强制中断当前的普通攻击释放。\n\n当你切换武器类型的时候，需要手动切换武学研本的技能（点击当前武学的书本图标切换）。\n\n通过任务获取，或者从NPC身上获取。";
			btn_helpBtn3.GetComponent<CommonTips>().SetUiData(tipsShowContect6);
		}
	}

	private void InitMainList_Sanxue()
	{
		content_sanxue.SimplePool(5, delegate(Transform item, int index)
		{
			if (WordManager.Singleton.Open)
			{
				Transform obj = item;
				ESanXueEnglish eSanXueEnglish = (ESanXueEnglish)index;
				obj.name = eSanXueEnglish.ToString();
			}
			else
			{
				Transform obj2 = item;
				ESanXue eSanXue = (ESanXue)index;
				obj2.name = eSanXue.ToString().Replace("闪躲", "闪避");
			}
			item.GetComponentInChildren<Text>().text = item.name;
			if (isPlayer)
			{
				ERedPointID eRedPointID = (ERedPointID)(100000 + index * 1000);
				GamePlaySingleton<RedPointManager>.Instance.ClearRedNew(item.transform);
				if (GamePlaySingleton<RedPointManager>.Instance.CheckShowRed(eRedPointID))
				{
					GamePlaySingleton<RedPointManager>.Instance.AddRedPointNew(new RedData
					{
						myId = eRedPointID,
						parentId = ERedPointID.MainWuxue,
						target = item.transform,
						xOffset = 70f,
						yOffset = 0f
					});
				}
			}
			Button orAddComponent = item.GetOrAddComponent<Button>();
			int idx = index;
			orAddComponent.onClick.RemoveAllListeners();
			orAddComponent.onClick.AddListener(delegate
			{
				if (idx == 3)
				{
					ShowTongshi(ETSType.轻击, idx);
				}
				else if (idx == 4)
				{
					ShowTongshi(ETSType.重击, idx);
				}
				else
				{
					ShowTongshi(ETSType.散学, idx);
				}
				_selectableItem = item.GetComponentInChildren<SubmitBySelectable>();
			});
		});
	}

	private void ShowTongshi(ETSType curTsType, int selectIdx)
	{
		go_Main.SetActive(value: false);
		go_Wuxue.SetActive(value: false);
		go_tongshi.SetActive(value: true);
		selectTsIdx = selectIdx;
		selectTsGo = null;
		string text = (WordManager.Singleton.Open ? "【Skill】" : "【散学】");
		string text2 = (WordManager.Singleton.Open ? "【Skill】" : "【通用】");
		switch (curTsType)
		{
		case ETSType.轻击:
		{
			selectTsIdx = GetQingjiZhongjiIdx();
			go_tsSanxue.SetActive(value: false);
			go_tsLeft.SetActive(value: false);
			go_tsRight.SetActive(value: false);
			btn_tsUse.gameObject.SetActive(value: false);
			panel_tsJiacheng.SetActive(value: false);
			txt_wxTitleName.text = text;
			Dictionary<int, BattleQingjiSkillData> qjConfs = Singleton<GDataManager>.Instance.dicBattleQingjiData;
			content_tsRightList.SimplePool(qjConfs.Count, delegate(Transform item, int idx)
			{
				string text3 = "";
				int num = ((idx + 1 < 7) ? (idx + 1) : (idx + 1 + 2));
				foreach (BattleQingjiSkillData value in qjConfs.Values)
				{
					if (value.type == num)
					{
						text3 = value.name;
					}
				}
				if (isPlayer)
				{
					ERedPointID eRedPointID = (ERedPointID)(103001 + idx * 10);
					GamePlaySingleton<RedPointManager>.Instance.ClearRedNew(item);
					if (GamePlaySingleton<RedPointManager>.Instance.CheckShowRed(eRedPointID))
					{
						GamePlaySingleton<RedPointManager>.Instance.AddRedPointNew(new RedData
						{
							myId = eRedPointID,
							parentId = ERedPointID.WX_SX_Qingji,
							target = item,
							xOffset = 70f,
							yOffset = 20f
						});
					}
				}
				SXAndTSRightListCallback(item, idx, text3, SelectQingjiRightItem);
			});
			SelectQingjiRightItem(selectTsIdx);
			break;
		}
		case ETSType.重击:
		{
			selectTsIdx = GetQingjiZhongjiIdx();
			go_tsLeft.SetActive(value: false);
			go_tsRight.SetActive(value: false);
			panel_tsJiacheng.SetActive(value: false);
			panel_tsZhujie.transform.FindChildByName("bg").gameObject.SetActive(value: false);
			btn_tsUse.gameObject.SetActive(value: false);
			txt_wxTitleName.text = text;
			go_tsSanxue.SetActive(value: true);
			Dictionary<int, BattleZhongjiSkillData> zjCfgs = Singleton<GDataManager>.Instance.dicBattleZhongjiData;
			content_tsRightList.SimplePool(zjCfgs.Count, delegate(Transform item, int idx)
			{
				string text3 = "";
				int num = ((idx + 1 < 7) ? (idx + 1) : (idx + 1 + 2));
				foreach (BattleZhongjiSkillData value2 in zjCfgs.Values)
				{
					if (value2.type == num)
					{
						text3 = value2.name;
					}
				}
				if (isPlayer)
				{
					ERedPointID eRedPointID = (ERedPointID)(104001 + idx * 10);
					GamePlaySingleton<RedPointManager>.Instance.ClearRedNew(item);
					if (GamePlaySingleton<RedPointManager>.Instance.CheckShowRed(eRedPointID))
					{
						GamePlaySingleton<RedPointManager>.Instance.AddRedPointNew(new RedData
						{
							myId = eRedPointID,
							parentId = ERedPointID.WX_SX_Zhongji,
							target = item,
							xOffset = 70f,
							yOffset = 20f
						});
					}
				}
				SXAndTSRightListCallback(item, idx, text3, SelectZhongjiRightItem);
			});
			SelectZhongjiRightItem(selectTsIdx);
			break;
		}
		case ETSType.散学:
			selectSXType = ESanXue.格挡;
			go_tsSanxue.SetActive(value: true);
			go_tsLeft.SetActive(value: false);
			go_tsRight.SetActive(value: false);
			panel_tsJiacheng.SetActive(value: false);
			panel_tsZhujie.transform.FindChildByName("bg").gameObject.SetActive(value: false);
			btn_tsUse.gameObject.SetActive(value: false);
			txt_wxTitleName.text = text;
			content_tsRightList.SimplePool(3, delegate(Transform item, int idx)
			{
				string text3;
				if (!WordManager.Singleton.Open)
				{
					ESanXue eSanXue = (ESanXue)idx;
					text3 = eSanXue.ToString().Replace("闪躲", "闪避");
				}
				else
				{
					ESanXue eSanXue = (ESanXue)idx;
					text3 = eSanXue.ToString().Replace("闪躲", "闪避").Replace("格挡", "Block")
						.Replace("闪避", "Evasion")
						.Replace("纵跃", "Leap")
						.Replace("轻击", "LightHit")
						.Replace("重击", "HeavyHit");
				}
				string text4 = text3;
				if (isPlayer)
				{
					ERedPointID eRedPointID = (ERedPointID)(100000 + idx * 1000);
					GamePlaySingleton<RedPointManager>.Instance.ClearRedNew(item);
					if (GamePlaySingleton<RedPointManager>.Instance.CheckShowRed(eRedPointID))
					{
						GamePlaySingleton<RedPointManager>.Instance.AddRedPointNew(new RedData
						{
							myId = eRedPointID,
							parentId = ERedPointID.MainWuxue,
							target = item,
							xOffset = 70f,
							yOffset = 20f
						});
					}
				}
				SXAndTSRightListCallback(item, idx, text4, SelectSanxueRightItem);
			});
			SelectSanxueRightItem(selectIdx);
			break;
		case ETSType.通用技能:
			go_tsSanxue.SetActive(value: false);
			go_tsLeft.SetActive(value: false);
			go_tsRight.SetActive(value: false);
			panel_tsJiacheng.SetActive(value: true);
			RefreshWxXiuwei();
			panel_tsZhujie.transform.FindChildByName("bg").gameObject.SetActive(value: true);
			txt_wxTitleName.text = text2;
			content_tsRightList.SimplePool(13, delegate(Transform item, int idx)
			{
				if (isPlayer)
				{
					ERedPointID eRedPointID = (ERedPointID)(200000 + idx * 1000);
					GamePlaySingleton<RedPointManager>.Instance.ClearRedNew(item);
					if (GamePlaySingleton<RedPointManager>.Instance.CheckShowRed(eRedPointID))
					{
						GamePlaySingleton<RedPointManager>.Instance.AddRedPointNew(new RedData
						{
							myId = eRedPointID,
							parentId = ERedPointID.MainWuxue,
							target = item,
							xOffset = 70f,
							yOffset = 20f
						});
					}
				}
				SXAndTSRightListCallback(item, idx, GetTongshiItemName(idx), SelectTSRightListItem);
			});
			SelectTSRightListItem(selectIdx);
			break;
		}
	}

	private void SXAndTSRightListCallback(Transform item, int idx, string name, Action<int> btnClick)
	{
		GameObject gameObject = item.FindChildByName("Select").gameObject;
		gameObject.SetActive(selectTsIdx == idx);
		if (selectTsIdx == idx)
		{
			selectTsGo = gameObject;
		}
		item.FindChildByName("name").GetComponent<Text>().text = name;
		Transform transform = gameObject.transform.Find("name");
		if (transform != null)
		{
			transform.GetComponent<Text>().text = name;
		}
		Button _btn = item.FindChildByName("GoBtn").GetComponent<Button>();
		_btn.onClick.RemoveAllListeners();
		int _tsIdx = idx;
		_btn.onClick.AddListener(delegate
		{
			selectTsIdx = _tsIdx;
			if (selectTsGo != null)
			{
				selectTsGo.SetActive(value: false);
			}
			selectTsGo = _btn.transform.parent.FindChildByName("Select").gameObject;
			selectTsGo.SetActive(value: true);
			btnClick(selectTsIdx);
		});
	}

	private int GetQingjiZhongjiIdx()
	{
		WeaponTypeSmall weaponTypeSmall = Singleton<PlayerDataManager>.Instance.GetWeaponTypeSmall();
		if (weaponTypeSmall < WeaponTypeSmall.内功)
		{
			return (int)(weaponTypeSmall - 1);
		}
		return (int)(weaponTypeSmall - 3);
	}

	private void SelectQingjiRightItem(int idx)
	{
		int num = ((idx + 1 < 7) ? (idx + 1) : (idx + 3));
		Dictionary<int, BattleQingjiSkillData> dicBattleQingjiData = Singleton<GDataManager>.Instance.dicBattleQingjiData;
		foreach (BattleQingjiSkillData value in dicBattleQingjiData.Values)
		{
			if (value.type == num)
			{
				txt_tsDesName.text = value.name;
				txt_tsDes.text = value.des;
			}
		}
		List<string> qjByWeapon = new List<string>();
		Dictionary<int, Dictionary<int, string>> allQingji = GetAllQingji();
		if (allQingji != null && allQingji.ContainsKey(num))
		{
			foreach (KeyValuePair<int, string> item in allQingji[num])
			{
				if (item.Value != "0")
				{
					qjByWeapon.Add(item.Value);
				}
			}
		}
		Dictionary<string, BattleSkillData> zsConf = Singleton<GDataManager>.Instance.dicBattleSkillData;
		panel_tsDesc.SetActive(value: true);
		go_tsEmpty.SetActive(value: false);
		panel_tsZhujie.SetActive(value: false);
		string[] zsList = null;
		foreach (BattleQingjiSkillData value2 in dicBattleQingjiData.Values)
		{
			if (value2.type == num)
			{
				zsList = value2.GetAllZhaoshi();
				break;
			}
		}
		ERedPointID rpBase = (ERedPointID)(103001 + idx * 10);
		if (zsList == null)
		{
			zsList = new string[0];
		}
		ContentSkill.SimplePool(zsList.Length, delegate(Transform item, int index)
		{
			GameObject gameObject = item.Find("UnLearned").gameObject;
			Transform transform = item.Find("Icon");
			GameObject gameObject2 = item.Find("GoBtn").gameObject;
			GameObject gameObject3 = transform.gameObject;
			string text = zsList[index];
			if (isPlayer)
			{
				GamePlaySingleton<RedPointManager>.Instance.ClearRedNew(item);
			}
			if (text != null && zsConf.ContainsKey(text) && qjByWeapon.Contains(text))
			{
				gameObject3.SetActive(value: true);
				gameObject.SetActive(value: false);
				gameObject2.SetActive(value: true);
				BattleSkillData battleSkillData = zsConf[text];
				Image component = transform.GetComponent<Image>();
				Singleton<GDataManager>.Instance.LoadIcon(component, battleSkillData.Icon);
				transform.Find("Hav/Name").GetComponent<Text>().text = battleSkillData.SkillName;
				TipsShowContect tipZhaoshi = GetTipZhaoshi(ESkillTipType.轻击, text);
				ERedPointID eRedPointID = ERedPointID.None;
				if (isPlayer)
				{
					eRedPointID = rpBase + index + 1;
					GamePlaySingleton<RedPointManager>.Instance.ClearRedNew(item);
					if (GamePlaySingleton<RedPointManager>.Instance.CheckShowRed(eRedPointID))
					{
						GamePlaySingleton<RedPointManager>.Instance.AddRedPointNew(new RedData
						{
							myId = eRedPointID,
							parentId = rpBase,
							target = item,
							xOffset = 50f,
							yOffset = 50f,
							strId = text
						});
					}
				}
				tipZhaoshi.m_zsId = text;
				tipZhaoshi.m_rpId = (int)eRedPointID;
				CommonTips orAddComponent = gameObject2.GetOrAddComponent<CommonTips>();
				orAddComponent.AddEventTrigger = true;
				orAddComponent.ClearUiData();
				orAddComponent.SetUiData(tipZhaoshi);
			}
			else
			{
				gameObject3.SetActive(value: false);
				gameObject.SetActive(value: true);
				gameObject2.SetActive(value: false);
			}
		});
		Transform child = ContentSkill.GetChild(0);
		if (child.FindChildByName("GoBtn").gameObject.activeInHierarchy)
		{
			GameEventManager.Instance.SetSelectGameObject(child.FindChildByName("GoBtn").gameObject);
		}
	}

	private void SelectZhongjiRightItem(int idx)
	{
		int num = ((idx + 1 < 7) ? (idx + 1) : (idx + 3));
		Dictionary<int, BattleZhongjiSkillData> dicBattleZhongjiData = Singleton<GDataManager>.Instance.dicBattleZhongjiData;
		BattleZhongjiSkillData battleZhongjiSkillData = null;
		foreach (BattleZhongjiSkillData value in dicBattleZhongjiData.Values)
		{
			if (value.type == num)
			{
				txt_tsDesName.text = value.name;
				txt_tsDes.text = value.des;
				battleZhongjiSkillData = value;
			}
		}
		List<string> list = new List<string>();
		Dictionary<int, List<string>> learendZhongji = GetLearendZhongji();
		if (learendZhongji != null && learendZhongji.ContainsKey(num))
		{
			list = learendZhongji[num];
		}
		panel_tsZhujie.SetActive(value: false);
		go_tsEmpty.SetActive(value: false);
		panel_tsDesc.SetActive(value: true);
		Dictionary<string, BattleSkillData> zsConf = Singleton<GDataManager>.Instance.dicBattleSkillData;
		string[] listZhaoShi = null;
		if (battleZhongjiSkillData != null)
		{
			listZhaoShi = battleZhongjiSkillData.GetAllZhaoshi();
		}
		else
		{
			listZhaoShi = list.ToArray();
		}
		bool hasZhongji = list.Count > 0;
		ContentSkill.SimplePool(1, delegate(Transform item, int index)
		{
			GameObject gameObject = item.Find("UnLearned").gameObject;
			Transform transform = item.Find("Icon");
			GameObject gameObject2 = item.Find("GoBtn").gameObject;
			GameObject gameObject3 = transform.gameObject;
			if (hasZhongji)
			{
				string text = listZhaoShi[index];
				gameObject3.SetActive(value: true);
				gameObject.SetActive(value: false);
				gameObject2.SetActive(value: true);
				BattleSkillData battleSkillData = zsConf[text];
				Image component = transform.GetComponent<Image>();
				Singleton<GDataManager>.Instance.LoadIcon(component, battleSkillData.Icon);
				transform.Find("Hav/Name").GetComponent<Text>().text = battleSkillData.SkillName;
				ERedPointID eRedPointID = ERedPointID.None;
				if (isPlayer)
				{
					ERedPointID eRedPointID2 = (ERedPointID)(104001 + idx * 10);
					eRedPointID = eRedPointID2 + index + 1;
					GamePlaySingleton<RedPointManager>.Instance.ClearRedNew(item);
					if (GamePlaySingleton<RedPointManager>.Instance.CheckShowRed(eRedPointID))
					{
						GamePlaySingleton<RedPointManager>.Instance.AddRedPointNew(new RedData
						{
							myId = eRedPointID,
							parentId = eRedPointID2,
							target = item,
							xOffset = 50f,
							yOffset = 50f,
							strId = text
						});
					}
				}
				TipsShowContect tipZhaoshi = GetTipZhaoshi(ESkillTipType.重击, text);
				tipZhaoshi.m_rpId = (int)eRedPointID;
				tipZhaoshi.m_zsId = text;
				CommonTips orAddComponent = gameObject2.GetOrAddComponent<CommonTips>();
				orAddComponent.AddEventTrigger = true;
				orAddComponent.ClearUiData();
				orAddComponent.SetUiData(tipZhaoshi);
			}
			else
			{
				gameObject3.SetActive(value: false);
				gameObject.SetActive(value: true);
				gameObject2.SetActive(value: false);
			}
		});
		Transform child = ContentSkill.GetChild(0);
		if (child.FindChildByName("GoBtn").gameObject.activeInHierarchy)
		{
			GameEventManager.Instance.SetSelectGameObject(child.FindChildByName("GoBtn").gameObject);
		}
	}

	private void RefreshZhongjiEquips(int weaponSmallType)
	{
		Image component = go_tsSanxue.transform.FindChildByName("Icon").GetComponent<Image>();
		component.gameObject.SetActive(value: false);
		Text component2 = go_tsSanxue.transform.FindChildByName("Text").GetComponent<Text>();
		component2.text = "";
		btn_tsSanxue.GetComponent<CommonTips>().ClearUiData();
		Dictionary<int, string> dictionary = GetZhongjiEquiped();
		if (dictionary == null)
		{
			dictionary = new Dictionary<int, string>();
		}
		if (dictionary.ContainsKey(weaponSmallType))
		{
			string text = dictionary[weaponSmallType];
			Dictionary<string, BattleSkillData> dicBattleSkillData = Singleton<GDataManager>.Instance.dicBattleSkillData;
			component.gameObject.SetActive(value: true);
			Singleton<GDataManager>.Instance.LoadIcon(component, dicBattleSkillData[text].Icon);
			component2.text = dicBattleSkillData[text].SkillName;
			TipsShowContect tipZhaoshi = GetTipZhaoshi(ESkillTipType.重击, text);
			btn_tsSanxue.GetComponent<CommonTips>().SetUiData(tipZhaoshi);
		}
	}

	private void SelectSanxueRightItem(int idx)
	{
		if (idx < 3)
		{
			selectSXType = (ESanXue)idx;
		}
		else
		{
			selectSXType = (ESanXue)(idx + 1);
		}
		ESanXue eSanXue = selectSXType;
		string text = eSanXue.ToString().Replace("闪躲", "闪避");
		txt_tsDesName.text = text;
		foreach (BattleSanxueSkillData value in Singleton<GDataManager>.Instance.dicBattleSanxueData.Values)
		{
			if (text == value.name)
			{
				txt_tsDes.text = value.des;
				break;
			}
		}
		List<string> sanxueList = new List<string>();
		Dictionary<string, BattleSkillData> dicBattleSkillData = Singleton<GDataManager>.Instance.dicBattleSkillData;
		List<string> list = GetSanxueLearned();
		if (list == null)
		{
			list = new List<string>();
		}
		foreach (string item in list)
		{
			if (dicBattleSkillData.ContainsKey(item) && dicBattleSkillData[item].SanxueName == selectSXType.ToString())
			{
				sanxueList.Add(item);
			}
		}
		go_tsEmpty.SetActive(value: false);
		panel_tsZhujie.SetActive(value: false);
		if (sanxueList.Count == 0)
		{
			panel_tsDesc.SetActive(value: false);
		}
		else
		{
			panel_tsDesc.SetActive(value: true);
		}
		Dictionary<string, BattleSkillData> zsConf = Singleton<GDataManager>.Instance.dicBattleSkillData;
		ContentSkill.SimplePool(1, delegate(Transform item, int index)
		{
			GameObject gameObject = item.Find("UnLearned").gameObject;
			Transform transform = item.Find("Icon");
			GameObject gameObject2 = item.Find("GoBtn").gameObject;
			GameObject gameObject3 = transform.gameObject;
			string text2 = sanxueList[index];
			if (isPlayer)
			{
				GamePlaySingleton<RedPointManager>.Instance.ClearRedNew(item);
			}
			if (text2 != null && zsConf.ContainsKey(text2))
			{
				gameObject3.SetActive(value: true);
				gameObject.SetActive(value: false);
				gameObject2.SetActive(value: true);
				BattleSkillData battleSkillData = zsConf[text2];
				Image component = transform.GetComponent<Image>();
				Singleton<GDataManager>.Instance.LoadIcon(component, battleSkillData.Icon);
				transform.Find("Hav/Name").GetComponent<Text>().text = battleSkillData.SkillName;
				ERedPointID eRedPointID = ERedPointID.None;
				ERedPointID eRedPointID2 = ERedPointID.WX_SX_Gedang;
				if (isPlayer)
				{
					switch (selectSXType)
					{
					case ESanXue.格挡:
						eRedPointID2 = ERedPointID.WX_SX_Gedang;
						break;
					case ESanXue.纵跃:
						eRedPointID2 = ERedPointID.WX_SX_Zongyue;
						break;
					case ESanXue.闪躲:
						eRedPointID2 = ERedPointID.WX_SX_Shanduo;
						break;
					}
					eRedPointID = eRedPointID2 + index + 1;
					GamePlaySingleton<RedPointManager>.Instance.ClearRedNew(item);
					if (GamePlaySingleton<RedPointManager>.Instance.CheckShowRed(eRedPointID))
					{
						GamePlaySingleton<RedPointManager>.Instance.AddRedPointNew(new RedData
						{
							myId = eRedPointID,
							parentId = eRedPointID2,
							target = item,
							xOffset = 50f,
							yOffset = 50f,
							strId = text2
						});
					}
				}
				TipsShowContect tipZhaoshi = GetTipZhaoshi(GetSanxueEst(selectSXType), text2);
				tipZhaoshi.m_rpId = (int)eRedPointID;
				tipZhaoshi.m_zsId = text2;
				CommonTips orAddComponent = gameObject2.GetOrAddComponent<CommonTips>();
				orAddComponent.AddEventTrigger = true;
				orAddComponent.ClearUiData();
				orAddComponent.SetUiData(tipZhaoshi);
			}
			else
			{
				gameObject3.SetActive(value: false);
				gameObject.SetActive(value: true);
				gameObject2.SetActive(value: false);
			}
		});
		Transform child = ContentSkill.GetChild(0);
		if (child.FindChildByName("GoBtn").gameObject.activeInHierarchy)
		{
			GameEventManager.Instance.SetSelectGameObject(child.FindChildByName("GoBtn").gameObject);
		}
	}

	private void RefreshSanXueEquips()
	{
		Dictionary<string, BattleSkillData> dicBattleSkillData = Singleton<GDataManager>.Instance.dicBattleSkillData;
		Image component = go_tsSanxue.transform.FindChildByName("Icon").GetComponent<Image>();
		component.gameObject.SetActive(value: false);
		Text component2 = go_tsSanxue.transform.FindChildByName("Text").GetComponent<Text>();
		component2.text = "";
		btn_tsSanxue.GetComponent<CommonTips>().ClearUiData();
		foreach (string item in GetSanxueEquip())
		{
			if (dicBattleSkillData.ContainsKey(item) && dicBattleSkillData[item].SanxueName == selectSXType.ToString())
			{
				component.gameObject.SetActive(value: true);
				Singleton<GDataManager>.Instance.LoadIcon(component, dicBattleSkillData[item].Icon);
				component2.text = dicBattleSkillData[item].SkillName;
				TipsShowContect tipZhaoshi = GetTipZhaoshi(GetSanxueEst(selectSXType), item);
				btn_tsSanxue.GetComponent<CommonTips>().SetUiData(tipZhaoshi);
			}
		}
	}

	private ESkillTipType GetSanxueEst(ESanXue selectSXType)
	{
		ESkillTipType result = ESkillTipType.格挡;
		switch (selectSXType)
		{
		case ESanXue.格挡:
			result = ESkillTipType.格挡;
			break;
		case ESanXue.闪躲:
			result = ESkillTipType.闪避;
			break;
		case ESanXue.纵跃:
			result = ESkillTipType.纵跃;
			break;
		}
		return result;
	}

	private void SelectTSRightListItem(int idx)
	{
		int num = idx;
		num = ((selectTsIdx > 5) ? (selectTsIdx + 3) : (selectTsIdx + 1));
		Text text = txt_tsDesName;
		ETongshi eTongshi = (ETongshi)num;
		text.text = eTongshi.ToString();
		_ = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
		List<string> TyList = new List<string>();
		Dictionary<string, BattleSkillData> zsConfs = Singleton<GDataManager>.Instance.dicBattleSkillData;
		Dictionary<int, Dictionary<int, string>> equipedTongshiByWeapon = GetEquipedTongshiByWeapon();
		if (equipedTongshiByWeapon.ContainsKey(num))
		{
			foreach (KeyValuePair<int, string> item in equipedTongshiByWeapon[num])
			{
				if (item.Key == 4 && !string.IsNullOrEmpty(item.Value))
				{
					TyList.Add(item.Value);
				}
				if (item.Key == 5 && !string.IsNullOrEmpty(item.Value))
				{
					TyList.Add(item.Value);
				}
			}
		}
		panel_tsDesc.SetActive(value: true);
		panel_tsJiacheng.SetActive(value: true);
		panel_tsZhujie.SetActive(value: false);
		RefreshTSEquips();
		int countTongShi = TyList.Count;
		int count = ((countTongShi > 2) ? countTongShi : 2);
		ContentSkill.SimplePool(count, delegate(Transform item, int index)
		{
			GameObject gameObject = item.Find("UnLearned").gameObject;
			Transform transform = item.Find("Icon");
			GameObject gameObject2 = item.Find("GoBtn").gameObject;
			GameObject gameObject3 = transform.gameObject;
			string text2 = ((index < countTongShi) ? TyList[index] : null);
			if (isPlayer)
			{
				GamePlaySingleton<RedPointManager>.Instance.ClearRedNew(item);
			}
			if (text2 != null && zsConfs.ContainsKey(text2))
			{
				gameObject3.SetActive(value: true);
				gameObject.SetActive(value: false);
				gameObject2.SetActive(value: true);
				BattleSkillData battleSkillData = zsConfs[text2];
				Image component = transform.GetComponent<Image>();
				Singleton<GDataManager>.Instance.LoadIcon(component, battleSkillData.Icon);
				transform.Find("Hav/Name").GetComponent<Text>().text = battleSkillData.SkillName;
				ERedPointID eRedPointID = ERedPointID.None;
				if (isPlayer)
				{
					ERedPointID eRedPointID2 = (ERedPointID)(200000 + idx * 1000);
					eRedPointID = eRedPointID2 + index + 1;
					if (GamePlaySingleton<RedPointManager>.Instance.CheckRedStatetWuXue(text2))
					{
						GamePlaySingleton<RedPointManager>.Instance.AddRedPointNew(new RedData
						{
							myId = eRedPointID,
							parentId = eRedPointID2,
							target = item,
							xOffset = 50f,
							yOffset = 50f,
							strId = text2
						});
					}
				}
				TipsShowContect tipZhaoshi = GetTipZhaoshi(ESkillTipType.通式, text2);
				tipZhaoshi.m_rpId = (int)eRedPointID;
				tipZhaoshi.m_zsId = text2;
				CommonTips orAddComponent = gameObject2.GetOrAddComponent<CommonTips>();
				orAddComponent.AddEventTrigger = true;
				orAddComponent.ClearUiData();
				orAddComponent.SetUiData(tipZhaoshi);
			}
			else
			{
				gameObject3.SetActive(value: false);
				gameObject.SetActive(value: true);
				gameObject2.SetActive(value: false);
			}
		});
		Transform child = ContentSkill.GetChild(0);
		if (child.FindChildByName("GoBtn").gameObject.activeInHierarchy)
		{
			GameEventManager.Instance.SetSelectGameObject(child.FindChildByName("GoBtn").gameObject);
		}
		RefreshTsDesc(idx);
	}

	private void RefreshTsDesc(int index)
	{
		txt_tsDesName.text = (WordManager.Singleton.Open ? "Skill" : "通式");
		txt_tsDes.text = (WordManager.Singleton.Open ? "Skill" : "江湖通式");
		Dictionary<int, BattleWuxueToSkillData> dicBattleWuxueToSkillData = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
		if (tsSkillIds.Length > index && dicBattleWuxueToSkillData.ContainsKey(tsSkillIds[index]))
		{
			txt_tsDesName.text = dicBattleWuxueToSkillData[tsSkillIds[index]].name;
			txt_tsDes.text = dicBattleWuxueToSkillData[tsSkillIds[index]].des;
		}
	}

	private void RefreshTSEquips()
	{
	}

	private string GetTongshiItemName(int idx)
	{
		if (WordManager.Singleton.Open)
		{
			if (idx <= 5)
			{
				ETongshiEnglish eTongshiEnglish = (ETongshiEnglish)idx;
				return eTongshiEnglish.ToString();
			}
			return ((ETongshiEnglish)(idx + 2)/*cast due to .constrained prefix*/).ToString();
		}
		if (idx <= 5)
		{
			ETongshi eTongshi = (ETongshi)idx;
			return eTongshi.ToString();
		}
		return ((ETongshi)(idx + 2)/*cast due to .constrained prefix*/).ToString();
	}

	private void InitMainList_Tongshi()
	{
		content_tongshi.SimplePool(13, delegate(Transform go, int i)
		{
			go.name = GetTongshiItemName(i);
			go.GetComponentInChildren<Text>().text = go.name;
			Button orAddComponent = go.GetOrAddComponent<Button>();
			int idx = i;
			orAddComponent.onClick.RemoveAllListeners();
			orAddComponent.onClick.AddListener(delegate
			{
				ShowTongshi(ETSType.通用技能, idx);
				_selectableItem = go.GetComponentInChildren<SubmitBySelectable>();
			});
			if (isPlayer)
			{
				ERedPointID eRedPointID = (ERedPointID)(200000 + i * 1000);
				GamePlaySingleton<RedPointManager>.Instance.ClearRedNew(go.transform);
				if (GamePlaySingleton<RedPointManager>.Instance.CheckShowRed(eRedPointID))
				{
					GamePlaySingleton<RedPointManager>.Instance.AddRedPointNew(new RedData
					{
						myId = eRedPointID,
						parentId = ERedPointID.MainWuxue,
						target = go.transform,
						xOffset = 70f,
						yOffset = 0f
					});
				}
			}
		});
	}

	private void InitMainList_Yanben()
	{
		content_wuxue.SimplePool(15, delegate(Transform go, int i)
		{
			if (i == 6 || i == 7)
			{
				go.gameObject.SetActive(value: false);
				if (isPlayer)
				{
					go = ((i != 6) ? btnQinGong_YanBen.transform : btnNeiGong_YanBen.transform);
					ERedPointID eRedPointID = (ERedPointID)(300000 + i * 1000);
					GamePlaySingleton<RedPointManager>.Instance.ClearRedNew(go.transform);
					if (GamePlaySingleton<RedPointManager>.Instance.CheckShowRed(eRedPointID))
					{
						GamePlaySingleton<RedPointManager>.Instance.AddRedPointNew(new RedData
						{
							myId = eRedPointID,
							parentId = ERedPointID.MainWuxue,
							target = go.transform,
							xOffset = 70f,
							yOffset = 20f
						});
					}
				}
			}
			else
			{
				InitItem_YanBen(go, i);
			}
		});
		InitItem_YanBen(btnQinGong_YanBen.transform, 7);
		InitItem_YanBen(btnNeiGong_YanBen.transform, 6);
	}

	private void InitItem_YanBen(Transform go, int i)
	{
		if (WordManager.Singleton.Open)
		{
			Transform obj = go;
			EWXYanbenEnglish eWXYanbenEnglish = (EWXYanbenEnglish)i;
			obj.name = eWXYanbenEnglish.ToString();
		}
		else
		{
			Transform obj2 = go;
			EWXYanben eWXYanben = (EWXYanben)i;
			obj2.name = eWXYanben.ToString();
		}
		go.GetComponentInChildren<Text>().text = go.name;
		Button orAddComponent = go.GetOrAddComponent<Button>();
		int idx = i;
		orAddComponent.onClick.RemoveAllListeners();
		orAddComponent.onClick.AddListener(delegate
		{
			ShowWuxuepanel(idx);
			_selectableItem = go.GetComponentInChildren<SubmitBySelectable>();
		});
		if (!isPlayer || i >= 15)
		{
			return;
		}
		ERedPointID eRedPointID = (ERedPointID)(300000 + i * 1000);
		if (i != 6 && i != 7)
		{
			GamePlaySingleton<RedPointManager>.Instance.ClearRedNew(go.transform);
			if (GamePlaySingleton<RedPointManager>.Instance.CheckShowRed(eRedPointID))
			{
				GamePlaySingleton<RedPointManager>.Instance.AddRedPointNew(new RedData
				{
					myId = eRedPointID,
					parentId = ERedPointID.MainWuxue,
					target = go.transform,
					xOffset = 70f,
					yOffset = 0f
				});
			}
		}
	}

	public void ShowWuxuepanel(int idx)
	{
		curWXYanben = (EWXYanben)idx;
		go_Main.SetActive(value: false);
		go_Wuxue.SetActive(value: true);
		go_tongshi.SetActive(value: false);
		if (WordManager.Singleton.Open)
		{
			txt_WxName.text = "Skill";
			txt_WxDes.text = "SkillRemark";
		}
		else
		{
			txt_WxName.text = "武学";
			txt_WxDes.text = "武学描述";
		}
		txt_wxJiacheng.text = string.Empty;
		if (!InitWxRightList(idx))
		{
			btn_wxUse.gameObject.SetActive(value: false);
			panelDesc.SetActive(value: false);
			panelJiacheng.SetActive(value: false);
			panel_Xinjue.SetActive(value: false);
			Panel_Zhaoshi.SetActive(value: false);
			Panel_Zhujie.SetActive(value: false);
		}
		else
		{
			btn_wxUse.gameObject.SetActive(isPlayer || npcData.IsOnPlayerTeam());
			panelDesc.SetActive(value: true);
			panelJiacheng.SetActive(value: true);
			panel_Xinjue.SetActive(value: true);
			Panel_Zhaoshi.SetActive(value: true);
			Panel_Zhujie.SetActive(value: true);
		}
	}

	private bool InitWxRightList(int k)
	{
		Dictionary<int, BattleWuxueToSkillData> dataList = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
		List<int> WxList = new List<int>();
		Dictionary<int, List<string>> allSkillList = GetAllSkillList();
		string value = (WordManager.Singleton.Open ? "Skill" : "通式");
		foreach (int key in allSkillList.Keys)
		{
			if (dataList.ContainsKey(key) && dataList[key].weapon == (k + 1).ToString() && !dataList[key].name.Contains(value))
			{
				WxList.Add(key);
			}
		}
		if (WxList.Count == 0)
		{
			trans_wxRightList.gameObject.SetActive(value: false);
			obj_wxXiuwei.SetActive(value: false);
			return false;
		}
		obj_wxXiuwei.SetActive(value: true);
		txt_WxName.text = "";
		txt_WxDes.text = "";
		_ = k;
		int wxIndex = 0;
		Dictionary<int, Dictionary<int, string>> myWxSkillList = Singleton<GDataManager>.Instance.playerData.m_myWxSkillList;
		Dictionary<int, string> myQgSkillList = Singleton<GDataManager>.Instance.playerData.m_myQgSkillList;
		Dictionary<int, string> myNxSkillList = Singleton<GDataManager>.Instance.playerData.m_myNxSkillList;
		for (int i = 0; i < WxList.Count; i++)
		{
			if (k == 6)
			{
				if (myNxSkillList.ContainsKey(WxList[i]))
				{
					wxIndex = i;
					break;
				}
			}
			else if (k == 7)
			{
				if (myQgSkillList.ContainsKey(WxList[i]))
				{
					wxIndex = i;
					break;
				}
			}
			else if (myWxSkillList.ContainsKey(WxList[i]))
			{
				wxIndex = i;
				break;
			}
		}
		trans_wxRightList.SimplePool(WxList.Count, delegate(Transform item, int index)
		{
			ERedPointID rpid = ERedPointID.None;
			if (isPlayer)
			{
				ERedPointID eRedPointID = (ERedPointID)(300000 + k * 1000);
				rpid = eRedPointID + index * 50 + 1;
				GamePlaySingleton<RedPointManager>.Instance.ClearRedNew(item.transform);
				BattleWuxueToSkillData battleWuxueToSkillData = dataList[WxList[index]];
				List<string> listZhaoshiNew = Singleton<GDataManager>.Instance.playerData.m_listZhaoshiNew;
				List<string> listSkill = battleWuxueToSkillData.GetListSkill();
				List<int> xinJueList = GetXinJueList(WxList[index]);
				List<string> list = new List<string>();
				list.AddRange(listSkill);
				foreach (int item in xinJueList)
				{
					list.Add(item.ToString());
				}
				foreach (string item2 in list)
				{
					if (listZhaoshiNew.Contains(item2))
					{
						GamePlaySingleton<RedPointManager>.Instance.AddRedPointNew(new RedData
						{
							myId = rpid,
							parentId = eRedPointID,
							target = item.transform,
							xOffset = 70f,
							yOffset = 20f
						});
						break;
					}
				}
			}
			string text = dataList[WxList[index]].name;
			item.Find("name").GetComponent<Text>().text = text;
			GameObject gameObject = item.Find("Select").gameObject;
			Transform transform = gameObject.transform.Find("name");
			if (transform != null)
			{
				transform.GetComponent<Text>().text = text;
			}
			if (index == wxIndex)
			{
				tglIndex = index;
				gameObject.SetActive(value: true);
				RefreshZhaoShiList(WxList[index], rpid);
				m_nowCheckWxId = WxList[index];
				RefreshWxXiuwei();
				txt_WxName.text = "【" + dataList[WxList[index]].name + "】";
				txt_WxDes.text = dataList[WxList[index]].des;
				RefreshAllXinjueList(rpid);
			}
			else
			{
				gameObject.SetActive(value: false);
			}
			item.transform.FindChildByName("GoBtn").GetComponent<Button>().onClick.AddListener(delegate
			{
				for (int j = 0; j < m_allObjListWx.Count; j++)
				{
					m_allObjListWx[j].transform.FindChildByName("Select").gameObject.SetActive(value: false);
				}
				item.transform.FindChildByName("Select").gameObject.SetActive(value: true);
				RefreshZhaoShiList(WxList[index], rpid);
				m_nowCheckWxId = WxList[index];
				RefreshWxXiuwei();
				txt_WxName.text = "【" + dataList[WxList[index]].name + "】";
				txt_WxDes.text = dataList[WxList[index]].des;
				RefreshAllXinjueList(rpid);
			});
			m_allObjListWx.Add(item.gameObject);
		});
		trans_wxRightList.gameObject.SetActive(value: true);
		return true;
	}

	private void RefreshZhudongList(int skillId, List<string> allList, List<string> zdList, ERedPointID rpBase)
	{
		Dictionary<string, BattleSkillData> dataList = Singleton<GDataManager>.Instance.dicBattleSkillData;
		if (GetEquipSkillList() == null)
		{
			new Dictionary<int, Dictionary<int, string>>();
		}
		int countZhuDong = zdList.Count;
		ContentSkillZong.SimplePool(3, delegate(Transform item, int i)
		{
			GameObject gameObject = item.Find("UnLearned").gameObject;
			Transform transform = item.Find("Icon");
			GameObject gameObject2 = item.Find("GoBtn").gameObject;
			GameObject gameObject3 = transform.gameObject;
			GamePlaySingleton<RedPointManager>.Instance.ClearRedNew(item);
			if (countZhuDong > i && allList.Contains(zdList[i]))
			{
				string text = zdList[i];
				gameObject3.SetActive(value: true);
				gameObject.SetActive(value: false);
				gameObject2.SetActive(value: true);
				BattleSkillData battleSkillData = dataList[zdList[i]];
				Image component = transform.GetComponent<Image>();
				Singleton<GDataManager>.Instance.LoadIcon(component, battleSkillData.Icon);
				transform.Find("Hav/Name").GetComponent<Text>().text = battleSkillData.SkillName;
				ERedPointID eRedPointID = ERedPointID.None;
				if (isPlayer)
				{
					eRedPointID = rpBase + i + 1;
					if (GamePlaySingleton<RedPointManager>.Instance.CheckRedStatetWuXue(text))
					{
						GamePlaySingleton<RedPointManager>.Instance.AddRedPointNew(new RedData
						{
							myId = eRedPointID,
							parentId = rpBase,
							target = item,
							xOffset = 50f,
							yOffset = 50f,
							strId = zdList[i]
						});
					}
				}
				TipsShowContect tipZhaoshi = GetTipZhaoshi(ESkillTipType.主动, text);
				tipZhaoshi.m_rpId = (int)eRedPointID;
				tipZhaoshi.m_zsId = text;
				CommonTips orAddComponent = gameObject2.GetOrAddComponent<CommonTips>();
				orAddComponent.AddEventTrigger = true;
				orAddComponent.ClearUiData();
				orAddComponent.SetUiData(tipZhaoshi);
			}
			else
			{
				gameObject3.SetActive(value: false);
				gameObject.SetActive(value: true);
				gameObject2.SetActive(value: false);
			}
		});
		GameEventManager.Instance.SetSelectGameObject(ContentSkillZong.GetChild(0).gameObject);
		UpdateWxUseBtn(skillId);
	}

	private void UpdateWxUseBtn(int skillId)
	{
		string text = (WordManager.Singleton.Open ? "Used" : "已使用");
		string text2 = (WordManager.Singleton.Open ? "Use This" : "使用当前武学");
		if (isPlayer)
		{
			if (Singleton<PlayerDataManager>.Instance.CheckEquipSkill(skillId))
			{
				btn_wxUse.transform.GetChild(0).GetComponent<Text>().text = text;
				btn_wxUse.interactable = false;
			}
			else
			{
				btn_wxUse.transform.GetChild(0).GetComponent<Text>().text = text2;
				btn_wxUse.interactable = true;
			}
		}
		else if (npcData.IsOnPlayerTeam())
		{
			if (Singleton<PlayerDataManager>.Instance.CheckEquipSkill(skillId, npcData))
			{
				btn_wxUse.transform.GetChild(0).GetComponent<Text>().text = text;
				btn_wxUse.interactable = false;
			}
			else
			{
				btn_wxUse.transform.GetChild(0).GetComponent<Text>().text = text2;
				btn_wxUse.interactable = true;
			}
		}
	}

	private List<int> GetXinJueList(int wxId)
	{
		List<int> list = new List<int>();
		List<int> allXinjueList = GetAllXinjueList();
		if (allXinjueList == null || allXinjueList.Count == 0)
		{
			return list;
		}
		Dictionary<int, BattleXinJueData> dicBattleXinJueData = Singleton<GDataManager>.Instance.dicBattleXinJueData;
		foreach (int item in allXinjueList)
		{
			BattleXinJueData battleXinJueData = dicBattleXinJueData[item];
			if (battleXinJueData.belong != wxId)
			{
				continue;
			}
			if (battleXinJueData.skill.IsNullOrZero())
			{
				if (!list.Contains(item))
				{
					list.Add(item);
				}
				continue;
			}
			List<string> list2 = battleXinJueData.skill.ToStringList();
			if (list2 == null)
			{
				continue;
			}
			foreach (string item2 in list2)
			{
				if (isPlayer)
				{
					if (playerData.m_allSkillList[wxId].Contains(item2))
					{
						if (!list.Contains(item))
						{
							list.Add(item);
						}
						break;
					}
				}
				else if (npcData.m_allSkillList[wxId].Contains(item2))
				{
					if (!list.Contains(item))
					{
						list.Add(item);
					}
					break;
				}
			}
		}
		return list;
	}

	private void RefreshAllXinjueList(ERedPointID rpBase)
	{
		xjConfs = Singleton<GDataManager>.Instance.dicBattleXinJueData;
		ContentXinJueBg.gameObject.SetActive(value: false);
		List<int> allXinjueList = GetAllXinjueList();
		if (allXinjueList == null || allXinjueList.Count == 0)
		{
			ContentXinJueBg.gameObject.SetActive(value: true);
			ContentXinJue.SimplePool(0, null);
		}
		else
		{
			PefreshXinJue(rpBase);
		}
	}

	private void PefreshXinJue(ERedPointID rpBase)
	{
		List<int> xjList = GetXinJueList(m_nowCheckWxId);
		if (xjList.Count <= 0)
		{
			ContentXinJueBg.gameObject.SetActive(value: true);
		}
		ContentXinJue.SimplePool(xjList.Count, delegate(Transform item, int index)
		{
			InitItemXinJue(item, index, xjList, rpBase);
		});
	}

	private void InitItemXinJue(Transform item, int index, List<int> xjList, ERedPointID rpBase)
	{
		BattleXinJueData data = xjConfs[xjList[index]];
		item.name = data.ID.ToString();
		GameObject gameObject = item.Find("UnLearned").gameObject;
		Transform transform = item.Find("Icon");
		GameObject gameObject2 = item.Find("GoBtn").gameObject;
		GameObject gameObject3 = transform.gameObject;
		Text component = item.Find("TextBg/Value").GetComponent<Text>();
		GameObject gameObject4 = item.Find("Active").gameObject;
		if (IsEquipedXinJue(data.ID))
		{
			component.text = "点击卸载";
			gameObject4.SetActive(value: true);
		}
		else
		{
			component.text = "点击激活";
			gameObject4.SetActive(value: false);
		}
		if (xjList[index] != 0)
		{
			gameObject3.SetActive(value: true);
			gameObject.SetActive(value: false);
			gameObject2.SetActive(value: true);
			Image component2 = transform.GetComponent<Image>();
			Singleton<GDataManager>.Instance.LoadIcon(component2, data.Icon);
			transform.Find("Name").GetComponent<Text>().text = data.name;
			GamePlaySingleton<RedPointManager>.Instance.ClearRedNew(item);
			TipsShowContect tipZhaoshi = GetTipZhaoshi(ESkillTipType.心决, data.ID.ToString());
			if (isPlayer)
			{
				ERedPointID eRedPointID = 1000000 + rpBase + index;
				if (GamePlaySingleton<RedPointManager>.Instance.CheckRedStatetWuXue(data.ID.ToString()))
				{
					GamePlaySingleton<RedPointManager>.Instance.AddRedPointNew(new RedData
					{
						myId = eRedPointID,
						parentId = rpBase,
						target = item.transform,
						xOffset = 60f,
						yOffset = 70f,
						strId = data.ID.ToString()
					});
				}
				tipZhaoshi.m_rpId = (int)eRedPointID;
				tipZhaoshi.m_zsId = data.ID.ToString();
			}
			CommonTips orAddComponent = gameObject2.GetOrAddComponent<CommonTips>();
			orAddComponent.AddEventTrigger = true;
			orAddComponent.ClearUiData();
			orAddComponent.SetUiData(tipZhaoshi);
			Button btn = item.FindChildByName("GoBtn").GetOrAddComponent<Button>();
			btn.onClick.RemoveAllListeners();
			btn.enabled = true;
			btn.onClick.AddListener(delegate
			{
				btn.enabled = false;
				Dictionary<int, Dictionary<int, int>> equipXinjueOfWuxue = GetEquipXinjueOfWuxue();
				if (!equipXinjueOfWuxue.ContainsKey(m_nowCheckWxId))
				{
					equipXinjueOfWuxue[m_nowCheckWxId] = new Dictionary<int, int>();
				}
				Dictionary<int, int> dictionary = equipXinjueOfWuxue[m_nowCheckWxId];
				if (IsEquipedXinJue(data.ID))
				{
					PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
					Dictionary<int, int> dictionary2 = (isPlayer ? playerData.m_myXinJue : npcData.m_myXinJue);
					int iD = data.ID;
					if (dictionary2 != null)
					{
						int num = 0;
						foreach (KeyValuePair<int, int> item2 in dictionary2)
						{
							if (item2.Value == iD)
							{
								num = item2.Key;
								break;
							}
						}
						if (num != 0)
						{
							dictionary2[num] = 0;
						}
					}
					int num2 = -1;
					foreach (KeyValuePair<int, int> item3 in dictionary)
					{
						if (item3.Value == iD)
						{
							num2 = item3.Key;
							break;
						}
					}
					if (num2 != -1)
					{
						dictionary[num2] = 0;
					}
				}
				else
				{
					int num3 = 1;
					foreach (int value in dictionary.Values)
					{
						if (value == data.ID)
						{
							UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Can not do it" : "已装备该心决", 0L);
							return;
						}
						if (value == 0)
						{
							break;
						}
						num3++;
					}
					if (num3 > 3)
					{
						UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Can not do it" : "心决已装备3个", 0L);
						return;
					}
					dictionary[num3] = data.ID;
					if (GetWxSkillList().ContainsKey(m_nowCheckWxId))
					{
						GetCurEquipedXinjue()[num3] = data.ID;
					}
				}
				PefreshXinJue(rpBase);
			});
		}
		else
		{
			gameObject3.SetActive(value: false);
			gameObject.SetActive(value: true);
			gameObject2.SetActive(value: false);
		}
	}

	private bool IsEquipedXinJue(int xinjueId)
	{
		List<int> allXinjueList = GetAllXinjueList();
		if (allXinjueList == null || allXinjueList.Count == 0)
		{
			return false;
		}
		Dictionary<int, Dictionary<int, int>> equipXinjueOfWuxue = GetEquipXinjueOfWuxue();
		if (equipXinjueOfWuxue == null || !equipXinjueOfWuxue.ContainsKey(m_nowCheckWxId))
		{
			return false;
		}
		return equipXinjueOfWuxue[m_nowCheckWxId]?.ContainsValue(xinjueId) ?? false;
	}

	private void RefreshZhaoShiList(int id, ERedPointID rpBase)
	{
		Dictionary<int, List<string>> m_allSkillList = GetAllSkillList();
		if (m_allSkillList == null)
		{
			m_allSkillList = new Dictionary<int, List<string>>();
		}
		Dictionary<string, BattleSkillData> dataList = Singleton<GDataManager>.Instance.dicBattleSkillData;
		Dictionary<int, BattleWuxueToSkillData> dicBattleWuxueToSkillData = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
		List<string> m_allOnSkillList = GetOpenedSkillList();
		if (m_allOnSkillList == null)
		{
			m_allOnSkillList = new List<string>();
		}
		foreach (int key in m_allSkillList.Keys)
		{
			if (key != id)
			{
				continue;
			}
			BattleWuxueToSkillData battleWuxueToSkillData = dicBattleWuxueToSkillData[id];
			List<string> zsList = new List<string>();
			List<string> list = new List<string>();
			zsList = zsList.GetNumList(battleWuxueToSkillData.Skill, ';');
			foreach (string item in zsList)
			{
				if (dataList[item].ActiveType == BattleSkillActiveType.主动)
				{
					list.Add(item);
				}
			}
			foreach (string item2 in list)
			{
				zsList.Remove(item2);
			}
			RefreshZhudongList(key, m_allSkillList[key], list, rpBase);
			ContentSkill_WX.SetChildActive(active: false);
			ContentSkill_WX.SimplePool(zsList.Count, delegate(Transform item, int index)
			{
				item.Find("CanOpen").gameObject.SetActive(value: false);
				item.Find("lvLock").gameObject.SetActive(value: false);
				GameObject gameObject = item.Find("UnLearned").gameObject;
				GameObject gameObject2 = item.Find("GoBtn").gameObject;
				string text = zsList[index];
				GamePlaySingleton<RedPointManager>.Instance.ClearRedNew(item);
				if (m_allSkillList[key].Contains(text))
				{
					item.GetComponent<UIWuZsXIem>().SetNpcData(isPlayer, npcData);
					item.GetComponent<UIWuZsXIem>().SetUiData(dataList[text]);
					item.name = text.ToString();
					gameObject.SetActive(value: false);
					gameObject2.SetActive(value: true);
					ERedPointID eRedPointID = ERedPointID.None;
					if (isPlayer)
					{
						eRedPointID = rpBase + index + 4;
						if (GamePlaySingleton<RedPointManager>.Instance.CheckRedStatetWuXue(text))
						{
							GamePlaySingleton<RedPointManager>.Instance.AddRedPointNew(new RedData
							{
								myId = eRedPointID,
								parentId = rpBase,
								target = item.transform,
								xOffset = 50f,
								yOffset = 50f,
								strId = text
							});
						}
					}
					TipsShowContect tipZhaoshi = GetTipZhaoshi(ESkillTipType.被动, text);
					tipZhaoshi.m_rpId = (int)eRedPointID;
					tipZhaoshi.m_zsId = text;
					AttributeData jingjieData = Singleton<UIRoleAttributeDataManager>.Instance.GetJingjieData(dataList[text].attribute);
					if (jingjieData != null)
					{
						tipZhaoshi.m_content = tipZhaoshi.m_content + "\n\n" + $"境界要求:{jingjieData.name}";
					}
					CommonTips orAddComponent = gameObject2.GetOrAddComponent<CommonTips>();
					orAddComponent.AddEventTrigger = true;
					orAddComponent.ClearUiData();
					orAddComponent.SetUiData(tipZhaoshi);
					CommonTips orAddComponent2 = item.Find("CanOpen").GetOrAddComponent<CommonTips>();
					orAddComponent2.AddEventTrigger = true;
					orAddComponent2.ClearUiData();
					orAddComponent2.SetUiData(tipZhaoshi);
					CommonTips orAddComponent3 = item.Find("lvLock").GetOrAddComponent<CommonTips>();
					orAddComponent3.AddEventTrigger = true;
					orAddComponent3.ClearUiData();
					orAddComponent3.SetUiData(tipZhaoshi);
					Dictionary<string, SkillGrowData> dicSkillGrowData = Singleton<GDataManager>.Instance.dicSkillGrowData;
					if (GetAttribute() >= dataList[text].attribute)
					{
						if (!m_allOnSkillList.Contains(text) && dicSkillGrowData.ContainsKey(text))
						{
							item.GetComponent<UIWuZsXIem>().LockSkill(dicSkillGrowData[text]);
							item.Find("CanOpen").gameObject.GetComponent<CommonRedTip>().SetUiData(new CommonRedTipData
							{
								style = 1,
								redPointId = eRedPointID,
								stringNum = text
							});
						}
					}
					else
					{
						item.FindChildByName("lvLock").gameObject.SetActive(value: true);
						item.FindChildByName("lvLock/name").GetComponent<Text>().text = "<color=red>" + (WordManager.Singleton.Open ? "No Level" : "境界不足") + "</color>";
						item.FindChildByName("lvLock").gameObject.GetComponent<CommonRedTip>().SetUiData(new CommonRedTipData
						{
							style = 1,
							redPointId = eRedPointID,
							stringNum = text
						});
						Singleton<NpcManager>.Instance.AllImageNoHuiOther(item);
					}
				}
				else
				{
					item.GetComponent<UIWuZsXIem>().SetNpcData(isPlayer, npcData);
					item.GetComponent<UIWuZsXIem>().SetUiData(null);
					gameObject.SetActive(value: true);
					gameObject2.SetActive(value: false);
					GamePlaySingleton<RedPointManager>.Instance.RemoveRedPoint(item);
				}
			});
			break;
		}
		m_nowSkillId = id;
	}

	private void InitKeys()
	{
		InfoSettingData infoSettingData = Singleton<GDataManager>.Instance.infoSettingData;
		txt_wxKey1.text = infoSettingData.skill1;
		txt_wxKey2.text = infoSettingData.skill2;
		txt_wxKey3.text = infoSettingData.skill3;
		txt_wxKey4.text = infoSettingData.skill4;
		txt_wxKey5.text = infoSettingData.skill5;
		txt_wxKeyR.text = infoSettingData.magic;
		txt_wxKeyF.text = infoSettingData.qingKung;
		txt_sxqj.text = infoSettingData.putten;
		txt_sxzj.text = infoSettingData.thump;
		txt_sxjz.text = infoSettingData.block;
		txt_sxsd.text = infoSettingData.jump;
		txt_sxzy.text = infoSettingData.leap;
	}

	public void InitMainDown()
	{
		InitCurWuxue();
		InitCurTongshi();
		InitCurNeigong();
		InitCurQinggong();
		InitCurSanxue();
		InitKeys();
		InitEffectState();
		if (Singleton<GDataManager>.Instance.playerData.m_myWxSkillList != null && Singleton<GDataManager>.Instance.playerData.m_myWxSkillList.Count != 0)
		{
			SetSkillIcon(Singleton<GDataManager>.Instance.playerData.m_myWxSkillList.FirstOrDefault().Value);
		}
	}

	private void InitCurWuxue()
	{
		Dictionary<int, BattleWuxueToSkillData> dicBattleWuxueToSkillData = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
		int num = 0;
		List<string> list = new List<string>();
		Dictionary<int, Dictionary<int, string>> wxSkillList = GetWxSkillList();
		foreach (int key in wxSkillList.Keys)
		{
			foreach (int key2 in wxSkillList[key].Keys)
			{
				if (!string.IsNullOrEmpty(wxSkillList[key][key2]))
				{
					list.Add(wxSkillList[key][key2]);
				}
			}
		}
		foreach (int key3 in dicBattleWuxueToSkillData.Keys)
		{
			if (num != 0)
			{
				break;
			}
			for (int i = 0; i < list.Count; i++)
			{
				if (!string.IsNullOrEmpty(list[i]) && list[i] != "0" && !string.IsNullOrEmpty(dicBattleWuxueToSkillData[key3].Skill) && dicBattleWuxueToSkillData[key3].Skill.Contains(list[i]))
				{
					num = key3;
					break;
				}
			}
		}
		m_getNowSkillId = num;
		btn_wxLeft.onClick.RemoveAllListeners();
		btn_wxLeft.onClick.AddListener(delegate
		{
			if (npcData == null || npcData.IsOnPlayerTeam())
			{
				GoWxUI();
			}
		});
		ClearWuXuwImageData();
		if (num != 0 && wxSkillList.ContainsKey(num))
		{
			SetWxLeft(num, wxSkillList);
			return;
		}
		img_wxLeft.gameObject.SetActive(value: false);
		if (isPlayer && m_uIWuX2 != null)
		{
			m_uIWuX2.SetAddSelectAvative(1, isShow: true);
		}
		GetOrAddCommonTips(btn_wxLeft.transform).ClearUiData();
	}

	public void SetNowWxId(int id)
	{
		m_getNowSkillId = id;
	}

	public void GoWxUI()
	{
		Dictionary<int, BattleWuxueToSkillData> dicBattleWuxueToSkillData = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
		if (m_getNowSkillId != 0)
		{
			ShowWuxuepanel(dicBattleWuxueToSkillData[m_getNowSkillId].GetWeaponId() - 1);
		}
		else
		{
			ShowWuxuepanel(GetFirstWuxueWeaponId());
		}
	}

	public void SetPlayerDataMyWx(PlayerData play, NPCData npcData = null)
	{
		if (npcData == null)
		{
			playerData.m_myWxSkillList = new Dictionary<int, Dictionary<int, string>>(play.m_myWxSkillList);
		}
		else
		{
			npcData.m_myWxSkillList = new Dictionary<int, Dictionary<int, string>>(npcData.m_myWxSkillList);
		}
	}

	public void SetPlayerDataMyNg(PlayerData play, NPCData npcData = null)
	{
		if (npcData == null)
		{
			playerData.m_myNxSkillList = new Dictionary<int, string>(play.m_myNxSkillList);
		}
		else
		{
			npcData.m_myNxSkillList = new Dictionary<int, string>(npcData.m_myNxSkillList);
		}
	}

	public void SetPlayerDataMyQg(PlayerData play, NPCData npcData = null)
	{
		if (npcData == null)
		{
			playerData.m_myQgSkillList = new Dictionary<int, string>(play.m_myQgSkillList);
		}
		else
		{
			npcData.m_myQgSkillList = new Dictionary<int, string>(npcData.m_myQgSkillList);
		}
	}

	public void ClearWuXuwImageData()
	{
		img_wxL1.gameObject.SetActive(value: false);
		img_wxL1.transform.parent.GetComponent<CommonTips>().ClearUiData();
		img_wxL2.gameObject.SetActive(value: false);
		img_wxL2.transform.parent.GetComponent<CommonTips>().ClearUiData();
		img_wxL3.gameObject.SetActive(value: false);
		img_wxL3.transform.parent.GetComponent<CommonTips>().ClearUiData();
	}

	public void SetWxLeft(int nowSkillId, Dictionary<int, Dictionary<int, string>> WxSkillList)
	{
		Dictionary<int, BattleWuxueToSkillData> dicBattleWuxueToSkillData = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
		Dictionary<string, BattleSkillData> dicBattleSkillData = Singleton<GDataManager>.Instance.dicBattleSkillData;
		TipsShowContect tipSkill = GetTipSkill(ESkillTipType.总章, nowSkillId.ToString());
		GetOrAddCommonTips(btn_wxLeft.transform).SetUiData(tipSkill);
		Dictionary<string, BattleSkillData> dicBattleSkillData2 = Singleton<GDataManager>.Instance.dicBattleSkillData;
		Singleton<GDataManager>.Instance.LoadIcon(img_wxLeft, dicBattleWuxueToSkillData[nowSkillId].icon);
		img_wxLeft.gameObject.SetActive(value: true);
		btn_wxLeft.transform.Find("UIWXEffect").gameObject.SetActive(value: false);
		Dictionary<int, string> dictionary = WxSkillList[nowSkillId];
		List<string> listSkill = dicBattleWuxueToSkillData[nowSkillId].GetListSkill();
		List<string> list = new List<string>();
		foreach (string item in listSkill)
		{
			if (dicBattleSkillData.ContainsKey(item) && dicBattleSkillData[item].ActiveType == BattleSkillActiveType.主动)
			{
				list.Add(item);
			}
		}
		int num = 1;
		dictionary.Clear();
		foreach (string item2 in list)
		{
			dictionary[num] = item2;
			num++;
		}
		Image[] array = new Image[3] { img_wxL1, img_wxL2, img_wxL3 };
		for (int i = 1; i <= array.Length; i++)
		{
			if (dictionary.Count >= i && dictionary.ContainsKey(i))
			{
				string text = dictionary[i];
				if (CheckLearnWuxueZhaoshi(text))
				{
					Image image = array[i - 1];
					array[i - 1].gameObject.SetActive(value: true);
					Singleton<GDataManager>.Instance.LoadIcon(image, dicBattleSkillData2[text].Icon);
					TipsShowContect tipZhaoshi = GetTipZhaoshi(ESkillTipType.主动, text);
					image.transform.parent.GetOrAddComponent<CommonTips>().SetUiData(tipZhaoshi);
				}
			}
		}
		if (m_uIWuX2 != null)
		{
			m_uIWuX2.SetAddSelectAvative(1, isShow: false);
		}
	}

	public void SetSkillIcon(Dictionary<int, string> wxList)
	{
		try
		{
			Image[] array = new Image[3] { img_wxL1, img_wxL2, img_wxL3 };
			Dictionary<string, BattleSkillData> dicBattleSkillData = Singleton<GDataManager>.Instance.dicBattleSkillData;
			for (int i = 1; i <= array.Length; i++)
			{
				if (wxList.Count >= i && wxList.ContainsKey(i))
				{
					string text = wxList[i];
					if (CheckLearnWuxueZhaoshi(text))
					{
						Image image = array[i - 1];
						array[i - 1].gameObject.SetActive(value: true);
						Singleton<GDataManager>.Instance.LoadIcon(image, dicBattleSkillData[text].Icon);
						TipsShowContect tipZhaoshi = GetTipZhaoshi(ESkillTipType.主动, text);
						image.transform.parent.GetOrAddComponent<CommonTips>().SetUiData(tipZhaoshi);
					}
				}
			}
		}
		catch
		{
		}
	}

	private int GetFirstWuxueWeaponId()
	{
		Dictionary<int, List<string>> allSkillList = Singleton<GDataManager>.Instance.playerData.m_allSkillList;
		if (allSkillList == null || allSkillList.Count == 0)
		{
			return 0;
		}
		int num = 0;
		Dictionary<int, BattleWuxueToSkillData> dicBattleWuxueToSkillData = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
		foreach (int key in allSkillList.Keys)
		{
			if (!dicBattleWuxueToSkillData.ContainsKey(key))
			{
				continue;
			}
			int weaponId = dicBattleWuxueToSkillData[key].GetWeaponId();
			if (weaponId != 7 && weaponId != 8)
			{
				if (num == 0)
				{
					num = dicBattleWuxueToSkillData[key].GetWeaponId();
				}
				else if (dicBattleWuxueToSkillData[key].GetWeaponId() < num)
				{
					num = dicBattleWuxueToSkillData[key].GetWeaponId();
				}
			}
		}
		if (num != 0)
		{
			num--;
		}
		return num;
	}

	private void InitCurNeigong()
	{
		img_neigong.gameObject.SetActive(value: false);
		img_ngSmall.gameObject.SetActive(value: false);
		GetOrAddCommonTips(btn_ng.transform).ClearUiData();
		GetOrAddCommonTips(img_ngSmall.transform.parent).ClearUiData();
		Dictionary<int, string> nxSkillList = GetNxSkillList();
		if (nxSkillList.Count > 0)
		{
			SetNeiGongData(nxSkillList);
		}
		else if (isPlayer && m_uIWuX2 != null)
		{
			m_uIWuX2.SetAddSelectAvative(2, isShow: true);
		}
		btn_ng.onClick.RemoveAllListeners();
		btn_ng.onClick.AddListener(delegate
		{
			if (npcData == null || npcData.IsOnPlayerTeam())
			{
				ShowWuxuepanel(6);
			}
		});
	}

	public void SetNeiGongData(Dictionary<int, string> NxSkillList)
	{
		Dictionary<int, BattleWuxueToSkillData> dicBattleWuxueToSkillData = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
		Dictionary<string, BattleSkillData> dicBattleSkillData = Singleton<GDataManager>.Instance.dicBattleSkillData;
		foreach (int key in NxSkillList.Keys)
		{
			Singleton<GDataManager>.Instance.LoadIcon(img_neigong, dicBattleWuxueToSkillData[key].icon);
			img_neigong.gameObject.SetActive(value: true);
			btn_ng.transform.Find("UIWXEffect").gameObject.SetActive(value: false);
			TipsShowContect tipSkill = GetTipSkill(ESkillTipType.总章, key.ToString());
			btn_ng.transform.GetOrAddComponent<CommonTips>().SetUiData(tipSkill);
			string text = NxSkillList[key];
			BattleSkillData battleSkillData = (dicBattleSkillData.ContainsKey(text) ? dicBattleSkillData[text] : null);
			if (battleSkillData != null)
			{
				img_ngSmall.gameObject.SetActive(value: true);
				Singleton<GDataManager>.Instance.LoadIcon(img_ngSmall, battleSkillData.Icon);
				TipsShowContect tipZhaoshi = GetTipZhaoshi(ESkillTipType.主动, text);
				img_ngSmall.transform.parent.GetComponent<CommonTips>().SetUiData(tipZhaoshi);
			}
			if (m_uIWuX2 != null)
			{
				m_uIWuX2.SetAddSelectAvative(2, isShow: false);
			}
		}
	}

	private void InitCurQinggong()
	{
		_ = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
		_ = Singleton<GDataManager>.Instance.dicBattleSkillData;
		img_qinggong.gameObject.SetActive(value: false);
		GetOrAddCommonTips(btn_qg.transform).ClearUiData();
		img_qgSmall.gameObject.SetActive(value: false);
		GetOrAddCommonTips(img_qgSmall.transform.parent).ClearUiData();
		Dictionary<int, string> qgSkillList = GetQgSkillList();
		if (qgSkillList.Count > 0)
		{
			SetNeiQinggong(qgSkillList);
		}
		else if (isPlayer && m_uIWuX2 != null)
		{
			m_uIWuX2.SetAddSelectAvative(3, isShow: true);
		}
		btn_qg.onClick.RemoveAllListeners();
		btn_qg.onClick.AddListener(delegate
		{
			if (npcData == null || npcData.IsOnPlayerTeam())
			{
				ShowWuxuepanel(7);
			}
		});
	}

	public void SetNeiQinggong(Dictionary<int, string> QgSkillList)
	{
		Dictionary<int, BattleWuxueToSkillData> dicBattleWuxueToSkillData = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
		Dictionary<string, BattleSkillData> dicBattleSkillData = Singleton<GDataManager>.Instance.dicBattleSkillData;
		foreach (int key in QgSkillList.Keys)
		{
			Singleton<GDataManager>.Instance.LoadIcon(img_qinggong, dicBattleWuxueToSkillData[key].icon);
			img_qinggong.gameObject.SetActive(value: true);
			btn_qg.transform.Find("UIWXEffect").gameObject.SetActive(value: false);
			TipsShowContect tipSkill = GetTipSkill(ESkillTipType.总章, key.ToString());
			btn_qg.GetComponent<CommonTips>().SetUiData(tipSkill);
			string text = QgSkillList[key];
			if (dicBattleSkillData.ContainsKey(text))
			{
				img_qgSmall.gameObject.SetActive(value: true);
				Singleton<GDataManager>.Instance.LoadIcon(img_qgSmall, dicBattleSkillData[text].Icon);
				TipsShowContect tipZhaoshi = GetTipZhaoshi(ESkillTipType.主动, text);
				img_qgSmall.transform.parent.GetComponent<CommonTips>().SetUiData(tipZhaoshi);
			}
			if (m_uIWuX2 != null)
			{
				m_uIWuX2.SetAddSelectAvative(3, isShow: false);
			}
		}
	}

	private void InitEffectState()
	{
		Dictionary<int, BattleWuxueToSkillData> dicBattleWuxueToSkillData = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
		Dictionary<int, List<string>> dictionary = (isPlayer ? playerData.m_allSkillList : npcData.m_allSkillList);
		Transform transform = btn_wxLeft.transform.Find("UIWXEffect");
		Transform transform2 = btn_ng.transform.Find("UIWXEffect");
		Transform transform3 = btn_qg.transform.Find("UIWXEffect");
		transform.gameObject.SetActive(value: false);
		transform2.gameObject.SetActive(value: false);
		transform3.gameObject.SetActive(value: false);
		if (dictionary == null)
		{
			dictionary = new Dictionary<int, List<string>>();
		}
		foreach (int key in dictionary.Keys)
		{
			if (!dicBattleWuxueToSkillData.ContainsKey(key))
			{
				continue;
			}
			if (dicBattleWuxueToSkillData[key].tipType.Contains("内功"))
			{
				if (!img_neigong.gameObject.activeSelf && !transform2.gameObject.activeSelf)
				{
					transform2.gameObject.SetActive(value: true);
				}
			}
			else if (dicBattleWuxueToSkillData[key].tipType.Contains("轻功"))
			{
				if (!img_qinggong.gameObject.activeSelf && !transform3.gameObject.activeSelf)
				{
					transform3.gameObject.SetActive(value: true);
				}
			}
			else if (!img_wxLeft.gameObject.activeSelf && !transform.gameObject.activeSelf)
			{
				transform.gameObject.SetActive(value: true);
			}
		}
	}

	private int GetNowTongshiIdx(int weaponTypeSmall = -1)
	{
		int num = weaponTypeSmall;
		if (weaponTypeSmall == -1)
		{
			num = (int)((!isPlayer) ? npcData.GetWeaponTypeSmall() : Singleton<PlayerDataManager>.Instance.GetWeaponTypeSmall());
		}
		if (num - 1 <= 5)
		{
			return num - 1;
		}
		return num - 1 - 2;
	}

	private void InitCurTongshi()
	{
		Dictionary<string, BattleSkillData> dicBattleSkillData = Singleton<GDataManager>.Instance.dicBattleSkillData;
		Dictionary<string, BattleSkillData> dicBattleSkillData2 = Singleton<GDataManager>.Instance.dicBattleSkillData;
		bool bHasTongshi = false;
		btn_wxRight.onClick.RemoveAllListeners();
		btn_wxRight.onClick.AddListener(delegate
		{
			if (!bHasTongshi)
			{
				ShowTongshi(ETSType.通用技能, GetFirstTongshi());
			}
			else
			{
				ShowTongshi(ETSType.通用技能, GetNowTongshiIdx());
			}
		});
		img_wxR1.gameObject.SetActive(value: false);
		img_wxR1.transform.parent.GetComponent<CommonTips>().ClearUiData();
		img_wxR2.gameObject.SetActive(value: false);
		img_wxR2.transform.parent.GetComponent<CommonTips>().ClearUiData();
		string tongyongR = GetTongyongR();
		if (tongyongR != "0" && dicBattleSkillData.ContainsKey(tongyongR))
		{
			bHasTongshi = true;
			img_wxR1.gameObject.SetActive(value: true);
			Singleton<GDataManager>.Instance.LoadIcon(img_wxR1, dicBattleSkillData2[tongyongR].Icon);
			TipsShowContect tipZhaoshi = GetTipZhaoshi(ESkillTipType.通式, tongyongR);
			img_wxR1.transform.parent.GetComponent<CommonTips>().SetUiData(tipZhaoshi);
			BattleWuxueToSkillData tongshiWuxueId = GetTongshiWuxueId(tongyongR);
			if (tongshiWuxueId != null)
			{
				img_wxRight.gameObject.SetActive(value: true);
				Singleton<GDataManager>.Instance.LoadIcon(img_wxRight, tongshiWuxueId.icon);
				TipsShowContect tipSkill = GetTipSkill(ESkillTipType.总章, tongshiWuxueId.Id.ToString());
				btn_wxRight.GetComponent<CommonTips>().SetUiData(tipSkill);
			}
		}
		string tongyongF = GetTongyongF();
		if (tongyongF != "0" && dicBattleSkillData.ContainsKey(tongyongF))
		{
			bHasTongshi = true;
			img_wxR2.gameObject.SetActive(value: true);
			Singleton<GDataManager>.Instance.LoadIcon(img_wxR2, dicBattleSkillData2[tongyongF].Icon);
			TipsShowContect tipZhaoshi2 = GetTipZhaoshi(ESkillTipType.通式, tongyongF);
			img_wxR2.transform.parent.GetComponent<CommonTips>().SetUiData(tipZhaoshi2);
			BattleWuxueToSkillData tongshiWuxueId2 = GetTongshiWuxueId(tongyongF);
			if (tongshiWuxueId2 != null)
			{
				img_wxRight.gameObject.SetActive(value: true);
				Singleton<GDataManager>.Instance.LoadIcon(img_wxRight, tongshiWuxueId2.icon);
				TipsShowContect tipSkill2 = GetTipSkill(ESkillTipType.总章, tongshiWuxueId2.Id.ToString());
				btn_wxRight.GetComponent<CommonTips>().SetUiData(tipSkill2);
			}
		}
		if (!bHasTongshi)
		{
			img_wxRight.gameObject.SetActive(value: false);
			btn_wxRight.GetComponent<CommonTips>().ClearUiData();
		}
	}

	private int GetFirstTongshi()
	{
		Dictionary<int, Dictionary<int, string>> equipedTongshiByWeapon = Singleton<GDataManager>.Instance.playerData.m_equipedTongshiByWeapon;
		if (equipedTongshiByWeapon == null || equipedTongshiByWeapon.Count == 0)
		{
			return 0;
		}
		BattleWuxueToSkillData battleWuxueToSkillData = null;
		foreach (KeyValuePair<int, Dictionary<int, string>> item in equipedTongshiByWeapon)
		{
			if (item.Value != null && item.Value.Count > 0)
			{
				if (item.Value.ContainsKey(4) && !string.IsNullOrEmpty(item.Value[4]))
				{
					battleWuxueToSkillData = GetTongshiWuxueId(item.Value[4]);
					break;
				}
				if (item.Value.ContainsKey(5) && !string.IsNullOrEmpty(item.Value[5]))
				{
					battleWuxueToSkillData = GetTongshiWuxueId(item.Value[5]);
					break;
				}
			}
		}
		if (battleWuxueToSkillData != null)
		{
			return GetNowTongshiIdx(battleWuxueToSkillData.GetWeaponId());
		}
		return 0;
	}

	private BattleWuxueToSkillData GetTongshiWuxueId(string zsId)
	{
		foreach (BattleWuxueToSkillData value in Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData.Values)
		{
			if (value.GetListSkill().Contains(zsId))
			{
				return value;
			}
		}
		return null;
	}

	private void InitCurSanxue()
	{
		if (mainSxTxt.Count == 0)
		{
			mainSxTxt[ESanXue.格挡.ToString()] = txt_sxjz;
			mainSxTxt["闪避"] = txt_sxsd;
			mainSxTxt[ESanXue.纵跃.ToString()] = txt_sxzy;
			mainSxImg[ESanXue.格挡.ToString()] = img_sxjz;
			mainSxImg["闪避"] = img_sxsd;
			mainSxImg[ESanXue.纵跃.ToString()] = img_sxzy;
		}
		txt_sxjz.text = "";
		txt_sxsd.text = "";
		txt_sxzy.text = "";
		txt_sxqj.text = "";
		txt_sxzj.text = "";
		img_sxjz.gameObject.SetActive(value: false);
		img_sxsd.gameObject.SetActive(value: false);
		img_sxzy.gameObject.SetActive(value: false);
		img_sxqj.gameObject.SetActive(value: false);
		img_sxzj.gameObject.SetActive(value: false);
		img_sxjz.transform.parent.GetComponent<CommonTips>().ClearUiData();
		img_sxsd.transform.parent.GetComponent<CommonTips>().ClearUiData();
		img_sxzy.transform.parent.GetComponent<CommonTips>().ClearUiData();
		img_sxqj.transform.parent.GetComponent<CommonTips>().ClearUiData();
		img_sxzj.transform.parent.GetComponent<CommonTips>().ClearUiData();
		Dictionary<string, BattleSkillData> dicBattleSkillData = Singleton<GDataManager>.Instance.dicBattleSkillData;
		foreach (string item in GetSanxueEquip())
		{
			if (!dicBattleSkillData.ContainsKey(item) || string.IsNullOrEmpty(dicBattleSkillData[item].SanxueName))
			{
				continue;
			}
			string text = dicBattleSkillData[item].SanxueName.Replace("闪躲", "闪避");
			foreach (KeyValuePair<string, Text> item2 in mainSxTxt)
			{
				if (text.Contains(item2.Key))
				{
					item2.Value.text = dicBattleSkillData[item].SkillName;
				}
			}
			foreach (KeyValuePair<string, Image> item3 in mainSxImg)
			{
				if (text.Contains(item3.Key))
				{
					item3.Value.gameObject.SetActive(value: true);
					Singleton<GDataManager>.Instance.LoadIcon(item3.Value, dicBattleSkillData[item].Icon);
					item3.Value.enabled = true;
					Enum.TryParse<ESkillTipType>(item3.Key, out var result);
					TipsShowContect tipZhaoshi = GetTipZhaoshi(result, item);
					item3.Value.transform.parent.GetComponent<CommonTips>().SetUiData(tipZhaoshi);
				}
			}
		}
		if (isPlayer)
		{
			CacheZhongjiEquip();
		}
		string activeZhongji = GetActiveZhongji();
		if (dicBattleSkillData.ContainsKey(activeZhongji))
		{
			BattleZhongjiSkillData zhongjiData = Singleton<PlayerDataManager>.Instance.GetZhongjiData(activeZhongji);
			if (zhongjiData != null)
			{
				txt_sxzj.text = zhongjiData.name;
				img_sxzj.gameObject.SetActive(value: true);
				Singleton<GDataManager>.Instance.LoadIcon(img_sxzj, zhongjiData.icon);
				img_sxzj.enabled = true;
				TipsShowContect tipZhaoshi2 = GetTipZhaoshi(ESkillTipType.重击, zhongjiData.Id.ToString());
				img_sxzj.transform.parent.GetComponent<CommonTips>().SetUiData(tipZhaoshi2);
			}
		}
		string activeQingji = GetActiveQingji();
		Dictionary<int, BattleQingjiSkillData> dicBattleQingjiData = Singleton<GDataManager>.Instance.dicBattleQingjiData;
		string text2 = "";
		foreach (BattleQingjiSkillData value in dicBattleQingjiData.Values)
		{
			if (!string.IsNullOrEmpty(text2))
			{
				break;
			}
			string[] allZhaoshi = value.GetAllZhaoshi();
			if (allZhaoshi == null || allZhaoshi.Length == 0)
			{
				continue;
			}
			string[] array = allZhaoshi;
			foreach (string text3 in array)
			{
				if (activeQingji == text3)
				{
					text2 = allZhaoshi[0];
					break;
				}
			}
		}
		if (dicBattleSkillData.ContainsKey(text2))
		{
			BattleQingjiSkillData qingjiData = Singleton<PlayerDataManager>.Instance.GetQingjiData(text2);
			if (qingjiData != null)
			{
				txt_sxqj.text = qingjiData.name;
				img_sxqj.gameObject.SetActive(value: true);
				Singleton<GDataManager>.Instance.LoadIcon(img_sxqj, qingjiData.icon);
				img_sxqj.enabled = true;
				TipsShowContect tipZhaoshi3 = GetTipZhaoshi(ESkillTipType.轻击, qingjiData.Id.ToString());
				img_sxqj.transform.parent.GetComponent<CommonTips>().SetUiData(tipZhaoshi3);
			}
		}
	}

	private TipsShowContect GetTipSkill(ESkillTipType estType, string skillId)
	{
		TipsShowContect tipsShowContect = new TipsShowContect();
		tipsShowContect.isYanChiShow = false;
		tipsShowContect.tipsSkillData = new TipsSkillData();
		tipsShowContect.tipsSkillData.skillId = skillId;
		tipsShowContect.tipsSkillData.estType = estType;
		return tipsShowContect;
	}

	private TipsShowContect GetTipZhaoshi(ESkillTipType estType, string zhaoshiId)
	{
		TipsShowContect tipsShowContect = new TipsShowContect();
		tipsShowContect.isYanChiShow = false;
		tipsShowContect.tipsSkillData = new TipsSkillData();
		tipsShowContect.tipsSkillData.zhaoshiId = zhaoshiId;
		tipsShowContect.tipsSkillData.estType = estType;
		return tipsShowContect;
	}

	private void CacheZhongjiEquip()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.m_zhongjiEquip == null)
		{
			this.playerData.m_zhongjiEquip = new Dictionary<int, string>();
		}
		else
		{
			this.playerData.m_zhongjiEquip = new Dictionary<int, string>(playerData.m_zhongjiEquip);
		}
	}

	public void SetNpcData(NPCData data)
	{
		npcData = data;
		Singleton<UIRoleAttributeDataManager>.Instance.SetNpcAttributeData(npcData);
	}

	public CommonTips GetOrAddCommonTips(Transform _transform)
	{
		if (_transform == null)
		{
			return null;
		}
		CommonTips orAddComponent = _transform.GetOrAddComponent<CommonTips>();
		orAddComponent.AddEventTrigger = true;
		return orAddComponent;
	}

	private long GetXiuwei()
	{
		if (isPlayer)
		{
			return Singleton<GDataManager>.Instance.playerData.xiuWei;
		}
		return npcData.xiuWei;
	}

	private Dictionary<int, List<string>> GetAllSkillList()
	{
		Dictionary<int, List<string>> result = new Dictionary<int, List<string>>();
		if (isPlayer)
		{
			result = playerData.m_allSkillList;
		}
		else if (npcData.m_allSkillList != null)
		{
			result = npcData.m_allSkillList;
		}
		return result;
	}

	private Dictionary<int, Dictionary<int, string>> GetEquipSkillList()
	{
		Dictionary<int, Dictionary<int, string>> result = new Dictionary<int, Dictionary<int, string>>();
		if (isPlayer)
		{
			result = playerData.m_myWxSkillList;
		}
		else if (npcData.m_myWxSkillList != null)
		{
			result = npcData.m_myWxSkillList;
		}
		return result;
	}

	private List<string> GetOpenedSkillList()
	{
		List<string> result = new List<string>();
		if (isPlayer)
		{
			result = Singleton<GDataManager>.Instance.playerData.m_allOnSkillList;
		}
		else if (npcData.m_allOnSkillList != null)
		{
			result = npcData.m_allOnSkillList;
		}
		return result;
	}

	private Dictionary<int, Dictionary<int, string>> GetAllQingji()
	{
		Dictionary<int, Dictionary<int, string>> result = new Dictionary<int, Dictionary<int, string>>();
		if (isPlayer)
		{
			result = Singleton<GDataManager>.Instance.playerData.m_allQingji;
		}
		else if (npcData.m_allQingji != null)
		{
			result = npcData.m_allQingji;
		}
		return result;
	}

	private Dictionary<int, List<string>> GetLearendZhongji()
	{
		Dictionary<int, List<string>> result = new Dictionary<int, List<string>>();
		if (isPlayer)
		{
			result = Singleton<GDataManager>.Instance.playerData.m_zhongjiLearned;
		}
		else if (npcData.m_zhongjiLearned != null)
		{
			result = npcData.m_zhongjiLearned;
		}
		return result;
	}

	private Dictionary<int, Dictionary<int, string>> GetWxSkillList()
	{
		Dictionary<int, Dictionary<int, string>> result = new Dictionary<int, Dictionary<int, string>>();
		if (isPlayer)
		{
			if (UIAttributeExtra.Instance != null && UIAttributeExtra.Instance.SkillList != null && UIAttributeExtra.Instance.SkillList.Count != 0)
			{
				foreach (KeyValuePair<int, Dictionary<int, string>> skill in UIAttributeExtra.Instance.SkillList)
				{
					Singleton<GDataManager>.Instance.playerData.m_myWxSkillList[skill.Key] = new Dictionary<int, string>(skill.Value);
				}
			}
			result = playerData.m_myWxSkillList;
		}
		else if (npcData.m_myWxSkillList != null)
		{
			result = npcData.m_myWxSkillList;
		}
		return result;
	}

	private Dictionary<int, string> GetNxSkillList()
	{
		Dictionary<int, string> result = new Dictionary<int, string>();
		if (isPlayer)
		{
			result = playerData.m_myNxSkillList;
		}
		else if (npcData.m_myNxSkillList != null)
		{
			if (npcData.m_allSkillList == null)
			{
				npcData.m_allSkillList = new Dictionary<int, List<string>>();
			}
			if (npcData.m_myNxSkillList == null)
			{
				npcData.m_myNxSkillList = new Dictionary<int, string>();
			}
			List<int> list = new List<int>();
			foreach (KeyValuePair<int, string> myNxSkill in npcData.m_myNxSkillList)
			{
				if (!npcData.m_allSkillList.ContainsKey(myNxSkill.Key))
				{
					list.Add(myNxSkill.Key);
				}
			}
			foreach (int item in list)
			{
				if (npcData.m_myNxSkillList.ContainsKey(item))
				{
					npcData.m_myNxSkillList.Remove(item);
				}
			}
			result = npcData.m_myNxSkillList;
		}
		return result;
	}

	private Dictionary<int, string> GetQgSkillList()
	{
		Dictionary<int, string> result = new Dictionary<int, string>();
		if (isPlayer)
		{
			result = playerData.m_myQgSkillList;
		}
		else if (npcData.m_myQgSkillList != null)
		{
			if (npcData.m_allSkillList == null)
			{
				npcData.m_allSkillList = new Dictionary<int, List<string>>();
			}
			if (npcData.m_myQgSkillList == null)
			{
				npcData.m_myQgSkillList = new Dictionary<int, string>();
			}
			List<int> list = new List<int>();
			foreach (KeyValuePair<int, string> myQgSkill in npcData.m_myQgSkillList)
			{
				if (!npcData.m_allSkillList.ContainsKey(myQgSkill.Key))
				{
					list.Add(myQgSkill.Key);
				}
			}
			foreach (int item in list)
			{
				if (npcData.m_myQgSkillList.ContainsKey(item))
				{
					npcData.m_myQgSkillList.Remove(item);
				}
			}
			result = npcData.m_myQgSkillList;
		}
		return result;
	}

	private string GetTongyongR()
	{
		string empty = string.Empty;
		if (isPlayer)
		{
			return Singleton<GDataManager>.Instance.playerData.m_tongyongR;
		}
		return string.IsNullOrEmpty(npcData.m_tongyongR) ? "0" : npcData.m_tongyongR;
	}

	private string GetTongyongF()
	{
		string empty = string.Empty;
		if (isPlayer)
		{
			return Singleton<GDataManager>.Instance.playerData.m_tongyongF;
		}
		return string.IsNullOrEmpty(npcData.m_tongyongF) ? "0" : npcData.m_tongyongF;
	}

	private List<string> GetSanxueEquip()
	{
		List<string> result = new List<string>();
		if (isPlayer)
		{
			result = Singleton<GDataManager>.Instance.playerData.m_sanxueEquip;
		}
		else if (npcData.m_sanxueEquip != null)
		{
			result = npcData.m_sanxueEquip;
		}
		return result;
	}

	private List<string> GetSanxueLearned()
	{
		List<string> result = new List<string>();
		if (isPlayer)
		{
			result = Singleton<GDataManager>.Instance.playerData.m_sanxueLearned;
		}
		else if (npcData.m_sanxueEquip != null)
		{
			result = npcData.m_sanxueEquip;
		}
		return result;
	}

	private string GetActiveZhongji()
	{
		string empty = string.Empty;
		if (isPlayer)
		{
			return playerData.GetActiveZhongji();
		}
		return npcData.GetActiveZhongji();
	}

	private Dictionary<int, string> GetZhongjiEquiped()
	{
		Dictionary<int, string> result = new Dictionary<int, string>();
		if (isPlayer)
		{
			result = Singleton<GDataManager>.Instance.playerData.m_zhongjiEquip;
		}
		else if (npcData.m_zhongjiEquip != null)
		{
			result = npcData.m_zhongjiEquip;
		}
		return result;
	}

	private string GetActiveQingji()
	{
		string empty = string.Empty;
		if (isPlayer)
		{
			return playerData.GetActiveQingji();
		}
		return npcData.GetActiveQingji();
	}

	private List<int> GetAllXinjueList()
	{
		List<int> list = new List<int>();
		if (isPlayer)
		{
			return Singleton<GDataManager>.Instance.playerData.m_allXinJue;
		}
		return npcData.m_allXinJue;
	}

	private Dictionary<int, Dictionary<int, int>> GetEquipXinjueOfWuxue()
	{
		if (isPlayer)
		{
			return Singleton<GDataManager>.Instance.playerData.m_equipXJOfWuxue;
		}
		if (npcData.m_equipXJOfWuxue == null)
		{
			npcData.m_equipXJOfWuxue = new Dictionary<int, Dictionary<int, int>>();
		}
		return npcData.m_equipXJOfWuxue;
	}

	private Dictionary<int, int> GetCurEquipedXinjue()
	{
		Dictionary<int, int> dictionary = null;
		if (isPlayer)
		{
			dictionary = Singleton<GDataManager>.Instance.playerData.m_myXinJue;
			if (dictionary == null)
			{
				dictionary = new Dictionary<int, int>();
				Singleton<GDataManager>.Instance.playerData.m_myXinJue = dictionary;
			}
		}
		else
		{
			dictionary = npcData.m_myXinJue;
			if (dictionary == null)
			{
				dictionary = new Dictionary<int, int>();
				npcData.m_myXinJue = dictionary;
			}
		}
		return dictionary;
	}

	private int GetAttribute()
	{
		if (isPlayer)
		{
			return Singleton<GDataManager>.Instance.playerData.attribute;
		}
		return npcData.attribute;
	}

	private Dictionary<int, Dictionary<int, string>> GetEquipedTongshiByWeapon()
	{
		Dictionary<int, Dictionary<int, string>> result = new Dictionary<int, Dictionary<int, string>>();
		if (isPlayer)
		{
			result = Singleton<GDataManager>.Instance.playerData.m_equipedTongshiByWeapon;
		}
		else if (npcData.m_equipedTongshiByWeapon != null)
		{
			result = npcData.m_equipedTongshiByWeapon;
		}
		return result;
	}

	private bool CheckLearnWuxueZhaoshi(string zsid)
	{
		if (isPlayer)
		{
			return Singleton<PlayerDataManager>.Instance.CheckLearnWuxueZhaoshi(zsid, npcData);
		}
		return npcData.CheckLearnWuxueZhaoshi(zsid);
	}
}
