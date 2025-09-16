using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Gamepad.GamepadEventSystem;
using GProject;
using GProject.Data;
using IEvent;
using Manager;
using Rewired;
using SpringGUI;
using UI.UIRoleAttribute;
using UI.UIRoleAttribute.Data;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using WorldEvolution.Brothel;
using WorldEvolution.Brothel.Data;
using WorldEvolution.Characteristics;

public class NpcTalk : MonoBehaviour
{
	[SerializeField]
	[BindField("ScrollViewOption")]
	private GameObject m_avatarTran;

	[SerializeField]
	[BindField("BgPanel")]
	private UnityEngine.UI.Image m_BgPanel;

	[SerializeField]
	[BindField("Talk/TextTip")]
	private Text m_textTip;

	[SerializeField]
	[BindField("Talk/Avatar/name")]
	private Text m_name;

	[SerializeField]
	[BindField("Talk/Avatar/RoleName/nameEditor")]
	private UINpcReNameButton m_reNameBtn;

	[SerializeField]
	[BindField("Talk/Avatar/love/text")]
	private Text m_loveShow;

	[SerializeField]
	[BindField("Talk/Avatar/RenQing/text")]
	private Text m_renQingShow;

	[SerializeField]
	[BindField("Talk/Avatar/Obey/text")]
	private Text m_obeyShow;

	[SerializeField]
	[BindField("Talk/Avatar/Health/text")]
	private Text m_healthShow;

	[SerializeField]
	[BindField("Talk/Avatar/Look")]
	private Button m_npcLookBtn;

	[SerializeField]
	[BindField("Talk/Avatar/BtnLook")]
	private Button m_btnLookLiHui;

	[SerializeField]
	[BindField("Talk/Avatar/InTeamBtn")]
	private Button m_inTeamBtn;

	[SerializeField]
	[BindField("Talk/Avatar/avatar/CommonRoleAvatar")]
	private SetRoleAvatar m_setRoleAvatar_npc;

	[SerializeField]
	[BindField("Talk/Avatar")]
	private GameObject m_Avatar_obj;

	[SerializeField]
	[BindField("ScrollViewOption/Viewport/ContentOption")]
	private Transform m_optionTran;

	[SerializeField]
	[BindField("ScrollViewOption")]
	private GameObject g_optionScrollView;

	private NPCData m_nPCData;

	private NpcEntity m_npcEntity;

	[SerializeField]
	[BindField("CesBtn1")]
	private Button m_cesBtn1;

	[SerializeField]
	[BindField("CesBtn2")]
	private Button m_cesBtn2;

	[SerializeField]
	[BindField("CesBtn3")]
	private Button m_cesBtn3;

	[SerializeField]
	[BindField("Talk")]
	private Button m_skip;

	[SerializeField]
	[BindField("SkillUI")]
	private SkillUI m_SkillUI;

	private string[] m_myTips = new string[16]
	{
		"相谈", "交情", "友善", "敌对", "离开", "返回", "精力-", "人情值-", "好感度+", "精力值不足",
		"好感度; ", "情义值不足", "好感度-", "人情值+", "是", "否"
	};

	private string[] m_myTips_2 = new string[5] { "游戏结束", "求取", "人情值不足", "银两+", "还没有收益" };

	private string[] m_jtTips = new string[3] { "江湖秘闻", "门派传闻", "帮派传闻" };

	private List<string> m_jtTipsJh = new List<string> { "杜颜白和刘星雨结为眷侣", "据说倚天剑出现在承安镇" };

	private List<string> m_jtTipsMp = new List<string> { "真武的掌门由金川流接任了" };

	private List<string> m_jtTipsBp = new List<string> { "风清扬去了XX帮" };

	private List<NpcXingWeiData> m_talkData = new List<NpcXingWeiData>();

	private List<NpcXingWeiData> m_talkData_sb = new List<NpcXingWeiData>();

	private string startTip = "";

	private string myName = "";

	private float m_ycTimer = 1f;

	private int m_militaryNum;

	private int m_bossId;

	private MilitaryAttacheData m_militaryData;

	public CommonTips tipScout;

	public Toggle toggle_scout;

	private Canvas canvas;

	private List<Action> talkCache;

	private bool _showOnTop;

	private bool hasStoryNPC;

	private bool hasHanldeByCustom;

	private LipsData curLips;

	[SerializeField]
	private List<int> lipsList = new List<int>();

	private int touchParam;

	private int robId;

	private MyItemData recodeItem;

	private bool cutDoing;

	private int cutDialog;

	[SerializeField]
	private List<int> backDialog = new List<int>();

	private Queue<NPCData> exitTeamData;

	private string brothelPoint;

	private BetShopConfigData myBetShopConfigData;

	private int skillTaskId;

	private long npcId;

	private int battleId;

	private int seartId;

	private int seartBattleId;

	private int seartTalkId;

	private int nowQianZhiType;

	private int nowQianZhiNum;

	[HideInInspector]
	public bool hasBattleEndDialog;

	[SerializeField]
	[BindField("clickToNext")]
	private GameObject g_clickToNext;

	private bool canPlayNextMTaskDialog = true;

	private bool contentPlayEnd;

	private bool bathing;

	public bool showOnTop => _showOnTop;

	private Dictionary<string, ExplainData> exp => Singleton<GDataManager>.Instance.m_explainDataDic;

	private void ActionDialogPracticeRoom(PracticeRoomTalkData talkData)
	{
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("PracticeRoomTalk");
		m_textTip.TypeText(textByKey, 0.05f, delegate
		{
			m_optionTran.SimplePool(2, delegate(Transform item, int index)
			{
				switch (index)
				{
				case 0:
					InitOption(item, Singleton<LanguageManager>.Instance.GetTextByKey("PracticeRoomTalkOption0"), delegate
					{
						CloseUI();
						GamePlaySingleton<BattleDungeonManager>.Instance.EnterPracticeRoom(talkData.id);
					});
					break;
				case 1:
					InitOption(item, Singleton<LanguageManager>.Instance.GetTextByKey("PracticeRoomTalkOption1"), delegate
					{
						CloseUI();
					});
					break;
				}
			});
			m_optionTran.gameObject.SetActive(value: true);
		});
	}

	private void ActionDialogBox(RandomBoxTalkData talkData)
	{
		BoxPointData boxPointData = Singleton<GDataManager>.Instance.dicBoxPointData[talkData.boxPointId.ToInt()];
		BoxShowStyle boxShowStyle = Singleton<GDataManager>.Instance.dicBoxShowStyle[boxPointData.showStyle];
		string text = boxPointData.dialog.Replace("name", boxShowStyle.宝箱名);
		(string, string) lips = boxPointData.GetLips();
		m_textTip.TypeText(text, 0.05f, delegate
		{
			m_optionTran.SimplePool(2, delegate(Transform item, int index)
			{
				string text2 = string.Empty;
				switch (index)
				{
				case 0:
					text2 = lips.Item1;
					break;
				case 1:
					text2 = lips.Item2;
					break;
				}
				InitOption(item, text2, delegate
				{
					CloseUI();
					if (index != 0)
					{
						_ = 1;
					}
					else
					{
						Singleton<RandomBoxManager>.Instance.RandomBoxOperate(talkData.boxPointId);
					}
				});
			});
			m_optionTran.gameObject.SetActive(value: true);
		});
	}

	public NPCData GetNpcData()
	{
		return m_nPCData;
	}

	private void InitScoutToggle()
	{
		if (!(toggle_scout == null))
		{
			ButtonExtension.Get(toggle_scout).RemoveAllClick();
			ButtonExtension.Get(toggle_scout).AddClick(delegate
			{
				bool isOn = toggle_scout.isOn;
				OnToggleScout(isOn);
			});
			TipsShowContect tipsShowContect = new TipsShowContect();
			tipsShowContect.isYanChiShow = false;
			tipsShowContect.m_title = Singleton<LanguageManager>.Instance.GetTextByKey("NPCScout_ToggleTipTitle");
			tipsShowContect.m_content = Singleton<LanguageManager>.Instance.GetTextByKey("NPCScout_ToggleTipContent", GamePlaySingleton<NpcScoutManager>.Instance.GetAllScoutNpc().Count, NpcScoutManager.globalConfDic.ScoutLimit);
			tipsShowContect.tipTriggerDelayTime = 2f;
			TipsShowContect uiData = tipsShowContect;
			tipScout.SetUiData(uiData);
		}
	}

	private void UpdateToggleScout()
	{
		if (!(toggle_scout == null))
		{
			if (m_nPCData == null || !m_nPCData.IsSuiJi())
			{
				toggle_scout.gameObject.SetActive(value: false);
				return;
			}
			toggle_scout.gameObject.SetActive(value: true);
			toggle_scout.isOn = GamePlaySingleton<NpcScoutManager>.Instance.IsScoutNpcAdd(m_nPCData);
		}
	}

	private void UpdateToggleScoutTip()
	{
		if (!(toggle_scout == null) && m_nPCData != null)
		{
			string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("NPCScout_ToggleTipContent", GamePlaySingleton<NpcScoutManager>.Instance.GetAllScoutNpc().Count, NpcScoutManager.globalConfDic.ScoutLimit);
			tipScout.UpdateTipContent(textByKey);
		}
	}

	private void OnToggleScout(bool isOn)
	{
		if (!(toggle_scout == null) && m_nPCData != null)
		{
			if (!GamePlaySingleton<NpcScoutManager>.Instance.SetNpcScout(m_nPCData, isOn))
			{
				toggle_scout.isOn = false;
			}
			UpdateToggleScoutTip();
		}
	}

	public bool HandleEsc()
	{
		if (MTaskManager.IsOnMTaskTrigger())
		{
			return false;
		}
		if (cutDoing)
		{
			return true;
		}
		if (!base.gameObject.activeInHierarchy)
		{
			return false;
		}
		if (HasReturnBackLips())
		{
			ReturnBack();
			return true;
		}
		if (HasReturnTopLips())
		{
			ReturnTopDialog();
			return true;
		}
		if (HasCloseUILips())
		{
			CloseUI();
			return true;
		}
		return false;
	}

	private bool HasReturnBackLips()
	{
		Dictionary<int, NpcDialogLipsData> dicNpcDialogLips = Singleton<GDataManager>.Instance.dicNpcDialogLips;
		foreach (int lips in lipsList)
		{
			NpcDialogLipsData npcDialogLipsData = dicNpcDialogLips[lips];
			if (npcDialogLipsData.fun != null && npcDialogLipsData.fun.Contains("ReturnBack"))
			{
				return true;
			}
		}
		return false;
	}

	private bool HasReturnTopLips()
	{
		Dictionary<int, NpcDialogLipsData> dicNpcDialogLips = Singleton<GDataManager>.Instance.dicNpcDialogLips;
		foreach (int lips in lipsList)
		{
			NpcDialogLipsData npcDialogLipsData = dicNpcDialogLips[lips];
			if (npcDialogLipsData.fun != null && npcDialogLipsData.fun.Contains("ReturnTopDialog"))
			{
				return true;
			}
		}
		return false;
	}

	private bool HasCloseUILips()
	{
		Dictionary<int, NpcDialogLipsData> dicNpcDialogLips = Singleton<GDataManager>.Instance.dicNpcDialogLips;
		foreach (int lips in lipsList)
		{
			NpcDialogLipsData npcDialogLipsData = dicNpcDialogLips[lips];
			if (npcDialogLipsData.fun != null && npcDialogLipsData.fun.Contains("CloseUI"))
			{
				return true;
			}
		}
		return false;
	}

	public void AddTalkCache(Action action)
	{
		if (talkCache == null)
		{
			talkCache = new List<Action>();
		}
		talkCache.Add(action);
	}

	public void CheckTalkCache()
	{
		if (talkCache != null && talkCache.Count > 0)
		{
			talkCache.ElementAt(0)?.Invoke();
			talkCache.RemoveAt(0);
		}
	}

	public void SetOnTopLayer(bool onTop)
	{
		_showOnTop = onTop;
		m_npcLookBtn.gameObject.SetActive(!onTop);
		if (onTop)
		{
			base.transform.localPosition = new Vector3(-315f, -110f, 0f);
			canvas.sortingOrder = 10;
			m_BgPanel.color = new UnityEngine.Color(0f, 0f, 0f, 0.85f);
		}
		else
		{
			base.transform.localPosition = new Vector3(-326f, -45f, 0f);
			canvas.sortingOrder = 1;
			m_BgPanel.color = new UnityEngine.Color(0f, 0f, 0f, 0.5f);
		}
	}

	public void SetUiData(NPCData data, NpcEntity npcEntity, bool isYeWaiBoss = false, bool captors = false, int boosId = 0, ScriptTalkData scriptTalkData = default(ScriptTalkData))
	{
		m_nPCData = null;
		m_npcEntity = null;
		hasStoryNPC = false;
		hasHanldeByCustom = false;
		m_SkillUI.SetUIData(isShow: false);
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (data != null && playerData.SkillerNetwork.Count > 0)
		{
			using Dictionary<int, long>.Enumerator enumerator = playerData.SkillerNetwork.GetEnumerator();
			if (enumerator.MoveNext() && enumerator.Current.Value == data.id)
			{
				m_nPCData = data;
				m_npcEntity = npcEntity;
				hasHanldeByCustom = true;
				base.gameObject.SetActive(value: true);
				ShowLipsSkillTragerNpc();
				return;
			}
		}
		if (data != null && Singleton<GDataManager>.Instance.dicBetShopConfigData.ContainsKey(data.id))
		{
			m_nPCData = data;
			m_npcEntity = npcEntity;
			hasHanldeByCustom = true;
			base.gameObject.SetActive(value: true);
			if (playerData.SkillerNetworkZhuiSha == 1)
			{
				ShowLipsZhuiSha();
			}
			else
			{
				ShowLips(Singleton<GDataManager>.Instance.dicBetShopConfigData[data.id]);
			}
			return;
		}
		if (data == null && boosId != 0)
		{
			m_bossId = boosId;
			m_nPCData = data;
			m_npcEntity = npcEntity;
			hasHanldeByCustom = true;
			base.gameObject.SetActive(value: true);
			ActionDialogYeWaiBoss();
			return;
		}
		if (captors)
		{
			m_nPCData = data;
			m_npcEntity = npcEntity;
			base.gameObject.SetActive(value: true);
			return;
		}
		if (data != null && data.name.Contains("【舞女】"))
		{
			m_nPCData = null;
			m_npcEntity = npcEntity;
			hasHanldeByCustom = true;
			ActionDialogDancingGir(data.dialogTsID, isAvatar: false, GoOnDance);
			return;
		}
		if (scriptTalkData.type != ScriptTalkData.Type.None)
		{
			m_optionTran.gameObject.SetActive(value: false);
			hasHanldeByCustom = true;
			switch (scriptTalkData.type)
			{
			case ScriptTalkData.Type.EscortCart:
				m_nPCData = data;
				m_npcEntity = npcEntity;
				base.gameObject.SetActive(value: true);
				ActionDialogEscortCart(scriptTalkData.escortCartTalkData);
				return;
			case ScriptTalkData.Type.Prison:
				m_nPCData = data;
				m_npcEntity = npcEntity;
				base.gameObject.SetActive(value: true);
				ActionDialogPrison(scriptTalkData.prisonTalkData);
				return;
			case ScriptTalkData.Type.RandomBox:
				base.gameObject.SetActive(value: true);
				ActionDialogBox(scriptTalkData.randomBoxTalkData);
				return;
			case ScriptTalkData.Type.PracticeRoom:
				base.gameObject.SetActive(value: true);
				ActionDialogPracticeRoom(scriptTalkData.practiceRoomTalkData);
				return;
			}
		}
		if (data != null)
		{
			foreach (KeyValuePair<int, MonsterData> dicMonsterDatum in Singleton<GDataManager>.Instance.dicMonsterData)
			{
				if (dicMonsterDatum.Value != null && !string.IsNullOrEmpty(dicMonsterDatum.Value.model) && !dicMonsterDatum.Value.model.Equals("0") && dicMonsterDatum.Value.model == data.touchId.ToString())
				{
					hasStoryNPC = true;
					break;
				}
			}
			if (data.dialogID != 0 && data.dialogID > 0)
			{
				CustomDialog(data, npcEntity, data.dialogID);
				return;
			}
			m_nPCData = data;
			m_npcEntity = npcEntity;
		}
		UpdateAvatarShow();
		base.gameObject.SetActive(value: true);
		if (isYeWaiBoss)
		{
			m_bossId = 0;
			ActionDialogYeWaiBoss();
		}
	}

	public void PlayerActionDialog(NPCData data, NpcEntity npcEntity, int dialogID)
	{
		if (data.alive == 2)
		{
			return;
		}
		if (base.gameObject.activeSelf || GameManager.Instance.IsOnTalk)
		{
			AddTalkCache(delegate
			{
				PlayerActionDialog(data, npcEntity, dialogID);
			});
			return;
		}
		hasStoryNPC = false;
		m_nPCData = data;
		m_npcEntity = npcEntity;
		base.gameObject.SetActive(value: true);
		EventSystem.Fire(EventName.OnWorldTimeGo, arg1: false);
		ShowNpcDialog(dialogID);
	}

	public void CustomDialog(NPCData data, NpcEntity npcEntity, int lipsId)
	{
		if (data.alive == 2)
		{
			return;
		}
		if (base.gameObject.activeSelf || GameManager.Instance.IsOnTalk)
		{
			AddTalkCache(delegate
			{
				CustomDialog(data, npcEntity, lipsId);
			});
			return;
		}
		hasStoryNPC = false;
		m_nPCData = data;
		m_npcEntity = npcEntity;
		hasHanldeByCustom = true;
		base.gameObject.SetActive(value: true);
		EventSystem.Fire(EventName.OnWorldTimeGo, arg1: false);
		curLips = Singleton<GDataManager>.Instance.dicLipsData[lipsId];
		CustomData(curLips.initDialog, curLips.initLips.Split(","), curLips.initFun.Split(","));
	}

	public void CustomData(string dialog, string[] lipsName = null, string[] funName = null, List<object[]> paramas = null, bool[] active = null)
	{
		lipsList.Clear();
		m_optionTran.gameObject.SetActive(value: false);
		m_avatarTran.transform.Find("Scrollbar Vertical").GetComponent<UnityEngine.UI.Image>().enabled = false;
		m_avatarTran.transform.Find("Scrollbar Vertical/Sliding Area/Handle/Handle").GetComponent<UnityEngine.UI.Image>().enabled = false;
		string text = dialog;
		if (dialog.Contains("{0}"))
		{
			text = string.Format(dialog, m_nPCData.name.Replace("(尸首)", string.Empty));
		}
		m_textTip.TypeText(text, 0.05f, delegate
		{
			if (lipsName != null && lipsName.Length != 0)
			{
				m_optionTran.SimplePool(lipsName.Length, delegate(Transform item, int index)
				{
					bool flag = active == null || active[index];
					item.transform.FindChildByName("TextName").GetComponent<Text>().text = lipsName[index];
					item.transform.FindChildByName("TextName").GetComponent<Text>().color = (flag ? new Color32(0, 0, 0, byte.MaxValue) : new Color32(113, 113, 113, byte.MaxValue));
					item.transform.GetComponent<Button>().interactable = flag;
					item.transform.GetComponent<Button>().onClick.RemoveAllListeners();
					item.transform.GetComponent<Button>().onClick.AddListener(delegate
					{
						object[] parameters = ((paramas != null) ? paramas[index] : null);
						if (funName != null && funName.Length > index)
						{
							FunTool.GetMethod(this, funName[index], parameters)?.Invoke(this, parameters);
						}
					});
				});
				m_optionTran.gameObject.SetActive(value: true);
				m_avatarTran.transform.Find("Scrollbar Vertical").GetComponent<UnityEngine.UI.Image>().enabled = true;
				m_avatarTran.transform.Find("Scrollbar Vertical/Sliding Area/Handle/Handle").GetComponent<UnityEngine.UI.Image>().enabled = true;
			}
			else
			{
				AddClickAnyToNextMTalk();
			}
		});
	}

	public void CustomData(string dialog)
	{
		CustomData(dialog, (string[])null, (string[])null, (List<object[]>)null, (bool[])null);
	}

	public void CustomData(string dialog, string lipsName = null, string funName = null, object[] parama = null, bool active = true)
	{
		CustomData(dialog, new string[1] { lipsName }, new string[1] { funName }, new List<object[]> { parama }, new bool[1] { active });
	}

	public void CustomData(string dialog, List<string> lipsName = null, List<Action> actions = null, List<bool> actives = null, List<string> falseTips = null)
	{
		lipsList.Clear();
		m_optionTran.gameObject.SetActive(value: false);
		m_avatarTran.transform.Find("Scrollbar Vertical").GetComponent<UnityEngine.UI.Image>().enabled = false;
		m_avatarTran.transform.Find("Scrollbar Vertical/Sliding Area/Handle/Handle").GetComponent<UnityEngine.UI.Image>().enabled = false;
		string text = dialog;
		if (dialog.Contains("{0}"))
		{
			text = string.Format(dialog, m_nPCData.name.Replace("(尸首)", string.Empty));
		}
		contentPlayEnd = false;
		m_textTip.TypeText(text, 0.05f, delegate
		{
			contentPlayEnd = true;
			if (lipsName != null && lipsName.Count > 0)
			{
				m_optionTran.SimplePool(lipsName.Count, delegate(Transform item, int index)
				{
					bool active = actives == null || actives[index];
					string falseTip = ((falseTips == null) ? null : falseTips[index]);
					item.transform.FindChildByName("TextName").GetComponent<Text>().text = lipsName[index];
					item.transform.FindChildByName("TextName").GetComponent<Text>().color = (active ? new Color32(0, 0, 0, byte.MaxValue) : new Color32(113, 113, 113, byte.MaxValue));
					if (falseTip == null)
					{
						item.transform.GetComponent<Button>().interactable = active;
					}
					else
					{
						item.transform.GetComponent<Button>().interactable = true;
					}
					item.transform.GetComponent<Button>().onClick.RemoveAllListeners();
					item.transform.GetComponent<Button>().onClick.AddListener(delegate
					{
						if (active)
						{
							if (actions != null && actions.Count > index)
							{
								actions[index]?.Invoke();
							}
						}
						else if (falseTip != null)
						{
							UIManager.Instance.ShowGetItemAddToList(null, falseTip, 0L);
						}
					});
				});
				m_optionTran.gameObject.SetActive(value: true);
				m_avatarTran.transform.Find("Scrollbar Vertical").GetComponent<UnityEngine.UI.Image>().enabled = true;
				m_avatarTran.transform.Find("Scrollbar Vertical/Sliding Area/Handle/Handle").GetComponent<UnityEngine.UI.Image>().enabled = true;
			}
			else
			{
				AddClickAnyToNextMTalk();
			}
		});
	}

	public void CustomData(string dialog, string lipsName = null, Action action = null, bool active = true)
	{
		CustomData(dialog, new List<string> { lipsName }, new List<Action> { action }, new List<bool> { active });
	}

	public void AddCustomLips(List<string> lipNames, int sibling, List<Action> actions)
	{
		if (sibling < 0)
		{
			sibling = m_optionTran.GetActiveChildCount() + sibling + 1;
		}
		m_optionTran.SimplePool_Add(lipNames.Count, sibling, delegate(Transform item, int index)
		{
			item.transform.Find("TextName").GetComponent<Text>().text = lipNames[index];
			if (index < actions.Count)
			{
				Button component = item.transform.GetComponent<Button>();
				component.interactable = true;
				item.transform.GetComponent<UnityEngine.UI.Image>().raycastTarget = true;
				component.onClick.RemoveAllListeners();
				component.onClick.AddListener(delegate
				{
					actions[index]?.Invoke();
				});
			}
		});
	}

	public void AddCustomLips(string lipName, int sibling, Action action)
	{
		AddCustomLips(new List<string> { lipName }, sibling, new List<Action> { action });
	}

	private void ActionDialogYeWaiBoss()
	{
		m_optionTran.gameObject.SetActive(value: false);
		if (m_bossId == 0)
		{
			m_bossId = m_nPCData.id;
		}
		if (!Singleton<GDataManager>.Instance.m_refreshData.ContainsKey(m_bossId))
		{
			return;
		}
		RefreshData refreshData = Singleton<GDataManager>.Instance.m_refreshData[m_bossId];
		RefreshTalkData refreshTalkData = Singleton<GDataManager>.Instance.m_refreshTalkData[refreshData.talkId];
		m_textTip.TypeText(refreshTalkData.des, 0.05f, delegate
		{
			m_optionTran.SimplePool(2, delegate(Transform item, int index)
			{
				if (index == 1)
				{
					item.transform.FindChildByName("TextName").GetComponent<Text>().text = (WordManager.Singleton.Open ? "Leave" : "离开。");
					item.transform.FindChildByName("TextName").GetComponent<Text>().color = new Color32(0, 0, 0, byte.MaxValue);
					item.transform.GetComponent<Button>().interactable = true;
					item.transform.GetComponent<Button>().onClick.RemoveAllListeners();
					item.transform.GetComponent<Button>().onClick.AddListener(delegate
					{
						CloseUI();
					});
				}
				else
				{
					item.transform.FindChildByName("TextName").GetComponent<Text>().text = (WordManager.Singleton.Open ? "Go" : "挑战。");
					item.transform.FindChildByName("TextName").GetComponent<Text>().color = new Color32(0, 0, 0, byte.MaxValue);
					item.transform.GetComponent<Button>().interactable = true;
					item.transform.GetComponent<Button>().onClick.RemoveAllListeners();
					item.transform.GetComponent<Button>().onClick.AddListener(delegate
					{
						if (Singleton<GDataManager>.Instance.m_refreshData.ContainsKey(m_bossId))
						{
							RefreshData refreshData2 = Singleton<GDataManager>.Instance.m_refreshData[m_bossId];
							int monsterTeamId = refreshData2.monsterTeamId;
							bool isBoss = refreshData2.lv <= 2;
							string bossName = refreshData2.name;
							PlayerData player = Singleton<GDataManager>.Instance.playerData;
							int x = 1;
							int y = 1;
							if (player.mapBossList != null && player.mapBossList.ContainsKey(m_bossId))
							{
								x = player.mapBossList[m_bossId].posX;
								y = player.mapBossList[m_bossId].posY;
							}
							MonsterTeamData monsterTeamDataById = Singleton<GDataManager>.Instance.GetMonsterTeamDataById(monsterTeamId);
							monsterTeamDataById.isRefreshBoss = true;
							Singleton<NpcManager>.Instance.GoToBattleGeDou(monsterTeamDataById, delegate(bool isWin)
							{
								if (isWin)
								{
									bool flag = m_npcEntity != null && m_npcEntity.IsHuman();
									if (isBoss)
									{
										string content = "<color=red>" + player.GetName() + "击败了<<" + bossName + ">></color>";
										UIManager.Instance.GetUI<UIWorldTime>().SetContent(content);
									}
									Singleton<PlayerDataManager>.Instance.SetMapBossRefresh(m_bossId, show: false);
									if (flag)
									{
										BossLipsOnWin();
									}
								}
							}, jqNpc: true, monsterTeamId, Singleton<PlayerDataManager>.Instance.GetAttackSceneIdByPoint(new Point(x, y)));
						}
					});
				}
			});
			m_optionTran.gameObject.SetActive(value: true);
		});
	}

	private void Awake()
	{
		canvas = GetComponent<Canvas>();
		InitScoutToggle();
		EventSystem.Bind<MyItemData>(EventName.OnGetNpcItemData, GetItemCB);
		EventSystem.Bind<List<IStealble>, NPCData>(EventName.OnGiveRoleItemData, GiveItemCB);
		EventSystem.Bind<MyItemData, NPCData>(EventName.OnRobRoleItemData, RobItemCB);
		EventSystem.Bind<MyItemData>(EventName.OnRecordItem, RecordItemCB);
		EventSystem.Bind<int>(EventName.OnGetNpcYlData, GetCashCB);
		EventSystem.Bind<int>(EventName.OnRobRoleYlData, RobNpcYl);
		EventSystem.Bind<int>(EventName.OnGiveRoleYlData, GiveNpcYl);
	}

	private void OnDestroy()
	{
		EventSystem.UnBind<MyItemData>(EventName.OnGetNpcItemData, GetItemCB);
		EventSystem.UnBind<List<IStealble>, NPCData>(EventName.OnGiveRoleItemData, GiveItemCB);
		EventSystem.UnBind<MyItemData, NPCData>(EventName.OnRobRoleItemData, RobItemCB);
		EventSystem.UnBind<MyItemData>(EventName.OnRecordItem, RecordItemCB);
		EventSystem.UnBind<int>(EventName.OnGetNpcYlData, GetCashCB);
		EventSystem.UnBind<int>(EventName.OnRobRoleYlData, RobNpcYl);
		EventSystem.UnBind<int>(EventName.OnGiveRoleYlData, GiveNpcYl);
	}

	private void UpdateAvatarShow()
	{
		if (touchParam == 0 && m_nPCData != null)
		{
			UpdateNpcAvatar(m_nPCData);
			PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
			myName = playerData.firstName + playerData.lastName;
			ShowHgText();
			SetRenQingText(m_nPCData.renQing);
			SetObeyText(m_nPCData.obey);
			SetHealthText(m_nPCData.health);
			UpdateBuffer();
		}
		else
		{
			m_Avatar_obj.SetActive(value: false);
		}
	}

	private void OnEnable()
	{
		m_SkillUI.SetUIData(isShow: false);
		lipsList.Clear();
		Vector3 position = m_optionTran.position;
		position.Set(position.x, 0f, position.z);
		m_optionTran.position = position;
		base.transform.FindChildByName("BufferParent").DestroyAllChild();
		UpdateAvatarShow();
		if (touchParam == 0 && m_nPCData != null)
		{
			if (m_npcEntity != null && m_npcEntity.IsMoving() && m_nPCData.CanPauseMotion())
			{
				m_npcEntity.PauseMove(pause: true);
			}
			if (!hasBattleEndDialog && !hasHanldeByCustom && (!m_nPCData.IsGoOutGangBattle || !ShowGoOutGangBattleMemberLips()))
			{
				if (m_nPCData.IsWorkOnShop)
				{
					Gang_ShowPropertyWorkerLips();
				}
				else if (m_nPCData.IsPartner())
				{
					if (m_nPCData.IsJuQing())
					{
						ShowNpcDialog(104, isBackDialog: true, m_nPCData.GetJqPartnerDialog());
					}
					else if (m_nPCData.IsSjNpcFromTouch && m_nPCData.GetJiaoQing(Singleton<GDataManager>.Instance.playerData) == null)
					{
						ShowNpcDialog(103, isBackDialog: true, m_nPCData.GetSjNpcFromTouchDialog());
					}
					else
					{
						ShowNpcDialog(103);
					}
				}
				else if (m_nPCData.isGymsGuarder)
				{
					ShowNpcDialog(m_nPCData.dialogTsID);
				}
				else if (hasStoryNPC)
				{
					ShowNpcDialog(102);
				}
				else if (m_nPCData.IsCapture())
				{
					ShowNpcDialog(101);
				}
				else if (m_nPCData.IsCaptureOnGang())
				{
					ShowNpcDialog(98);
				}
				else if (m_nPCData.dialogTsID != 0)
				{
					ShowNpcDialog(m_nPCData.dialogTsID);
				}
				else if (m_nPCData.dialogActionID != 0)
				{
					ShowNpcDialog(m_nPCData.dialogActionID);
				}
				else if (m_nPCData.IsSjNpcFromTouch && m_nPCData.GetJiaoQing(Singleton<GDataManager>.Instance.playerData) == null)
				{
					ShowNpcDialog(1, isBackDialog: true, m_nPCData.GetSjNpcFromTouchDialog());
				}
				else
				{
					ShowNpcDialog(1);
				}
			}
		}
		MapManager.CanPlayerRun = false;
		EventSystem.Fire(EventName.CloseTask, arg1: false);
		if (MapManager.Instance.Player.IsRunning)
		{
			MapManager.Instance.Player.StopMove();
		}
		WorldTime.StopTime();
		GameManager.Instance.IsOnTalk = true;
		NpcTalkCDCtrl.OnTalkEnable();
		m_inTeamBtn.gameObject.SetActive(m_nPCData != null && !m_nPCData.IsOnPlayerTeam());
		UpdateToggleScout();
		UpdateToggleScoutTip();
		m_reNameBtn?.SetNpcData(m_nPCData);
		EventSystem.Bind<NPCData>(EventName.PlayerLove, SetLoveText);
		EventSystem.Bind(EventName.UpdateNpcBuffer, UpdateBuffer);
		EventSystem.Bind<NPCData, int>(EventName.NPCRenQingUpdate, OnNPCRenQingUpdate);
		EventSystem.Bind<NPCData, int>(EventName.NPCObeyUpdate, OnNPCObeyUpdate);
		EventSystem.Bind<NPCData, int>(EventName.NPCHealthUpdate, OnNPCHealthUpdate);
		EventSystem.Bind<NPCData>(EventName.OnNpcReName, OnNpcReName);
		if (m_nPCData != null)
		{
			GameEventManager.Instance.AddButtonDownInputEvent(ShowNpcAttribute, GameEventManager.Instance.UIEvents[6]);
		}
	}

	private void OnDisable()
	{
		cutDialog = 0;
		SetOnTopLayer(onTop: false);
		EventSystem.UnBind<NPCData>(EventName.PlayerLove, SetLoveText);
		EventSystem.UnBind(EventName.UpdateNpcBuffer, UpdateBuffer);
		EventSystem.UnBind<NPCData, int>(EventName.NPCRenQingUpdate, OnNPCRenQingUpdate);
		EventSystem.UnBind<NPCData, int>(EventName.NPCObeyUpdate, OnNPCObeyUpdate);
		EventSystem.UnBind<NPCData, int>(EventName.NPCHealthUpdate, OnNPCHealthUpdate);
		EventSystem.UnBind<NPCData>(EventName.OnNpcReName, OnNpcReName);
		if (m_nPCData != null)
		{
			GameEventManager.Instance.RemoveInputEvent(ShowNpcAttribute);
		}
		if (!(MapManager.Instance == null) && !(MapManager.Instance.curretMapView == null) && !hasBattleEndDialog)
		{
			MapManager.CanPlayerRun = true;
			EventSystem.Fire(EventName.CloseTask, arg1: true);
			GameManager.Instance.IsOnEndBattle = false;
			GameManager.Instance.IsOnTalk = false;
			WorldTime.StartTime();
			if (m_npcEntity != null && m_npcEntity.IsMoving() && m_nPCData.CanPauseMotion())
			{
				m_npcEntity.PauseMove(pause: false);
			}
		}
	}

	private void Start()
	{
		m_cesBtn1.onClick.AddListener(delegate
		{
			Singleton<GDataManager>.Instance.playerData.SP = 100;
		});
		m_cesBtn2.onClick.AddListener(delegate
		{
			m_nPCData.love = 100;
			ShowHgText();
		});
		m_cesBtn3.onClick.AddListener(delegate
		{
			m_nPCData.love = 0;
			ShowHgText();
		});
		m_skip.onClick.AddListener(delegate
		{
			if (m_textTip.IsSkippable())
			{
				m_textTip.SkipTypeText();
			}
		});
		m_npcLookBtn.onClick.AddListener(ShowNpcAttributeView);
		m_btnLookLiHui.onClick.RemoveAllListeners();
		m_btnLookLiHui.onClick.AddListener(ShowNpcAttributeView);
		m_inTeamBtn.onClick.AddListener(delegate
		{
			if (m_nPCData != null)
			{
				m_nPCData.inTeam = PlayerTeamType.Player;
				EventSystem.Fire(EventName.NpcInTeam, m_nPCData, arg2: true);
				UIManager.Instance.ShowGetItemAddToList(null, m_nPCData.name + "加入队伍成功!", 0L);
				m_inTeamBtn.gameObject.SetActive(value: false);
			}
		});
		MTaskStart();
	}

	private void ShowNpcAttribute(InputActionEventData eventData)
	{
		GameEventManager.Instance.BacktrackingFocus = GameEventManager.Instance.CurrentSelectGameObject;
		ShowNpcAttributeView();
	}

	public void SkipTextEnd()
	{
		if (m_textTip.IsSkippable())
		{
			m_textTip.SkipTypeText();
		}
	}

	public void ExitTalk()
	{
		HandleEsc();
	}

	private void ShowNpcAttributeView()
	{
		if (UIManager.Instance.HaveOpenUI("UIRoleAttribute") || m_nPCData == null)
		{
			return;
		}
		if (m_nPCData.IsHideAttribute())
		{
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("NPCTalk_HideAttribute_Tips"), 0L);
			return;
		}
		RoleAttributeViewData data = new RoleAttributeViewData
		{
			NpcData = m_nPCData,
			PageIndex = 0,
			OpenType = 2
		};
		if (m_nPCData.IsPartner())
		{
			UIManager.Instance.OpenUI<UIRoleAttribute>(data);
		}
		else
		{
			UIManager.Instance.OpenUI<UIRoleAttributeNpc>(data);
		}
	}

	private void OnNpcReName(NPCData npcData)
	{
		if (npcData == m_nPCData)
		{
			m_name.text = npcData.GetOriginName();
		}
	}

	private void UpdateNpcAvatar(NPCData npcData)
	{
		m_Avatar_obj.SetActive(value: true);
		m_setRoleAvatar_npc.SetData(npcData.avatarName, RoleAvatarShowStrle.WholeBody, m_nPCData.GetRoleAvatarDieSign());
		m_name.text = npcData.GetOriginName();
	}

	private void InitUiData()
	{
		if (m_nPCData.tsNpc == 1)
		{
			SetWgData();
			return;
		}
		m_textTip.text = startTip;
		m_optionTran.SimplePool(5, delegate(Transform item, int index)
		{
			item.transform.FindChildByName("TextName").GetComponent<Text>().text = m_myTips[index];
			item.transform.GetComponent<Button>().onClick.RemoveAllListeners();
			item.transform.GetComponent<Button>().onClick.AddListener(delegate
			{
				switch (index)
				{
				case 0:
					GoXt();
					break;
				case 1:
					GoJq();
					break;
				case 2:
					GoYs();
					break;
				case 3:
					GoDd();
					break;
				case 4:
					m_nPCData.strange = 1;
					CloseUI();
					break;
				}
			});
		});
	}

	public void ShowNpcDebugInfo(NPCData data)
	{
		LogTool.lsm_logObject($"time {Singleton<GDataManager>.Instance.playerData.gameTime}, {data.name} Action:", data.currAction);
		List<LifeDate> list = new List<LifeDate>();
		if (data.lifes != null)
		{
			list.AddRange(data.lifes);
		}
		data.lifes?.Clear();
		LogTool.lsm_logObject(data.name ?? "", data);
		data.lifes?.AddRange(list);
	}

	public void ShowNpcDialog(int dialogID, bool isBackDialog = true, string dialogContent = null)
	{
		NPCData m_nPCData = this.m_nPCData;
		try
		{
			if (isBackDialog)
			{
				backDialog.Add(dialogID);
			}
			PlayerData player = Singleton<GDataManager>.Instance.playerData;
			NpcDialogData npcDialogData = Singleton<GDataManager>.Instance.dicNpcDialog[dialogID];
			Dictionary<int, NpcDialogLipsData> dicNpcDialogLips = Singleton<GDataManager>.Instance.dicNpcDialogLips;
			string[] array = npcDialogData.lipsID.Split(",");
			lipsList.Clear();
			string[] array2 = array;
			foreach (string s in array2)
			{
				NpcDialogLipsData npcDialogLipsData = dicNpcDialogLips[int.Parse(s)];
				if (npcDialogLipsData.param != null && npcDialogLipsData.param != string.Empty)
				{
					if (FunTool.ParamCompare(npcDialogLipsData.param, npcDialogLipsData.term, npcDialogLipsData.value, m_nPCData, player))
					{
						lipsList.Add(int.Parse(s));
					}
				}
				else
				{
					lipsList.Add(int.Parse(s));
				}
			}
			Action lipsAction = delegate
			{
				m_optionTran.SimplePool(lipsList.Count, delegate(Transform item, int index)
				{
					NpcDialogLipsData lipsData = dicNpcDialogLips[lipsList[index]];
					string text2 = string.Empty;
					if (!string.IsNullOrEmpty(lipsData.eParam) && lipsData.eParam.Contains("PlayerArrestNum"))
					{
						PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
						int result = 0;
						string[] array3 = lipsData.eParam.Split("*");
						if (array3.Length >= 2)
						{
							int.TryParse(array3[1], out result);
						}
						result *= playerData.ArrestNum;
						text2 = (result - 1).ToString();
					}
					bool flag = string.IsNullOrEmpty(lipsData.eParam) || FunTool.ParamCompare(string.IsNullOrEmpty(text2) ? lipsData.eParam : text2, lipsData.eTerm, lipsData.eValue, m_nPCData, player);
					bool isLimit = NpcTalkCDCtrl.IsLimit(lipsData, m_nPCData);
					bool isOnCD = NpcTalkCDCtrl.IsOnCD(lipsData, m_nPCData);
					item.transform.FindChildByName("TextName").GetComponent<Text>().color = ((flag && !isLimit && !isOnCD) ? new Color32(0, 0, 0, byte.MaxValue) : new Color32(113, 113, 113, byte.MaxValue));
					try
					{
						item.transform.FindChildByName("TextName").GetComponent<Text>().text = FunTool.ConvertText(lipsData.name, m_nPCData) + (flag ? string.Empty : SplitTips(lipsData)) + NpcTalkCDCtrl.GetTimesLimitDesc(lipsData, m_nPCData);
					}
					catch (Exception)
					{
						Debug.LogError("Error:" + lipsData.name);
						Debug.LogError("ErrorID:" + lipsData.id);
						throw;
					}
					item.transform.GetComponent<Button>().interactable = flag;
					item.transform.GetComponent<UnityEngine.UI.Image>().raycastTarget = flag;
					if (flag)
					{
						item.transform.GetComponent<Button>().onClick.RemoveAllListeners();
						item.transform.GetComponent<Button>().onClick.AddListener(delegate
						{
							LogTool.lsm_log((object)$"点击lips:{lipsData.id}");
							if (isLimit)
							{
								string text3 = lipsData.RestrictTips;
								if (string.IsNullOrEmpty(text3))
								{
									text3 = exp["limitTips"].txt;
								}
								UIManager.Instance.ShowGetItemAddToList(null, text3, 0L);
							}
							else if (isOnCD)
							{
								UIManager.Instance.ShowGetItemAddToList(null, exp["limitTips"].txt, 0L);
							}
							else
							{
								bool handleCDLimitSet = false;
								Action cb_succ = delegate
								{
									string succParam = lipsData.succParam;
									string succValue = lipsData.succValue;
									object o = m_nPCData;
									object o2 = player;
									FunTool.ParamChange(succParam, succValue, in o, in o2);
									if (!string.IsNullOrEmpty(lipsData.fun) && lipsData.fun.Contains("CutTo"))
									{
										cutDialog = lipsData.succDialog;
									}
									else if (lipsData.succDialog != 0)
									{
										ShowNpcDialog(lipsData.succDialog);
									}
									lipsData.ShowSuccTips(m_nPCData);
									if (!handleCDLimitSet)
									{
										CDLimitSet(lipsData);
									}
								};
								Action cb_fail = delegate
								{
									string failParam = lipsData.failParam;
									string failValue = lipsData.failValue;
									object o = m_nPCData;
									object o2 = player;
									FunTool.ParamChange(failParam, failValue, in o, in o2);
									if (lipsData.failDialog != 0)
									{
										ShowNpcDialog(lipsData.failDialog);
									}
									lipsData.ShowFailTips(m_nPCData);
									if (!handleCDLimitSet)
									{
										CDLimitSet(lipsData);
									}
								};
								CheckLipsConfirm(lipsData, delegate
								{
									bool handleCallSuccFailFunc = false;
									if (FunTool.MathPorb(lipsData.mathP, lipsData.mathN, lipsData.battle, player, m_nPCData, player.roleAttribute, m_nPCData.roleAttribute))
									{
										if (!string.IsNullOrEmpty(lipsData.fun))
										{
											string[] array4 = lipsData.fun.Split(",");
											foreach (string fun in array4)
											{
												DoLipsFunc(lipsData, fun, ref handleCallSuccFailFunc, ref handleCDLimitSet, cb_succ, cb_fail);
											}
										}
										if (!handleCallSuccFailFunc)
										{
											cb_succ();
										}
									}
									else if (!handleCallSuccFailFunc)
									{
										cb_fail();
									}
								});
							}
						});
					}
				});
				m_optionTran.gameObject.SetActive(value: true);
				m_avatarTran.transform.Find("Scrollbar Vertical").GetComponent<UnityEngine.UI.Image>().enabled = true;
				m_avatarTran.transform.Find("Scrollbar Vertical/Sliding Area/Handle/Handle").GetComponent<UnityEngine.UI.Image>().enabled = true;
				if (dialogID == 101 && m_nPCData.IsCapture())
				{
					ShowModCaptureRootLips();
				}
				if (dialogID == 1 || dialogID == 104 || dialogID == 103)
				{
					ShowInviteJoinGangLips();
				}
			};
			if (dialogContent != null)
			{
				dialogContent = FunTool.ConvertText(dialogContent, m_nPCData, FunTool.GetNpcData(m_nPCData.dialogActionNcpID));
			}
			string text = dialogContent ?? npcDialogData.dialog;
			if (string.IsNullOrEmpty(text))
			{
				lipsAction();
				return;
			}
			text = (text.All(char.IsDigit) ? FunTool.GetDialog(player, m_nPCData, int.Parse(text)) : text);
			m_optionTran.gameObject.SetActive(value: false);
			m_avatarTran.transform.Find("Scrollbar Vertical").GetComponent<UnityEngine.UI.Image>().enabled = false;
			m_avatarTran.transform.Find("Scrollbar Vertical/Sliding Area/Handle/Handle").GetComponent<UnityEngine.UI.Image>().enabled = false;
			string txt = text;
			if (text.Contains("{0}"))
			{
				txt = string.Format(text, m_nPCData.name);
			}
			txt = FunTool.ConvertText(txt, m_nPCData, FunTool.GetNpcData(m_nPCData.dialogActionNcpID));
			m_textTip.TypeText(txt, 0.05f, delegate
			{
				lipsAction();
			});
		}
		catch (Exception ex)
		{
			Debug.LogError($"NpcDialog Error 异常ID:{dialogID}\nstackTrace:\n{ex.StackTrace}; \nmsg:{ex.Message} ");
			UIManager.Instance.ShowGetItemAddToList(null, "配表错误 [NpcDialog] ID:" + dialogID, 0L);
			CloseUI();
		}
	}

	private string SplitTips(NpcDialogLipsData lipsData)
	{
		try
		{
			if (lipsData.lipsTips == null)
			{
				Debug.LogError($"SplitTips Error,没有配置lipsTips， lips ID:{lipsData.id}");
				return string.Empty;
			}
			string format = "({0})";
			PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
			string[] array = lipsData.lipsTips.Split(",");
			string[] array2 = lipsData.eParam.Split(",");
			string[] array3 = lipsData.eTerm.Split(",");
			string[] array4 = lipsData.eValue.Split(",");
			if (array.Length != array2.Length)
			{
				Debug.LogError($"SplitTips Error,长度不对， lips ID:{lipsData.id}");
				return string.Empty;
			}
			for (int i = 0; i < array2.Length; i++)
			{
				if (!FunTool.ParamCompare(array2[i], array3[i], array4[i], m_nPCData, playerData))
				{
					return string.Format(format, FunTool.ConvertText(array[i], m_nPCData));
				}
			}
			return string.Empty;
		}
		catch (Exception ex)
		{
			UIManager.Instance.ShowGetItemAddToList(null, $"Tips Error LipsID:[{lipsData.id}]", 0L);
			Debug.LogError($"SplitTips Error lips ID:{lipsData.id}\nstackTrace:\n{ex.StackTrace}; \nmsg:{ex.Message} ");
		}
		return "(" + exp["tipsError"].txt + ")";
	}

	private void InitUiStoryNPCData()
	{
		m_textTip.text = startTip;
		m_optionTran.SimplePool(2, delegate(Transform item, int index)
		{
			item.transform.FindChildByName("TextName").GetComponent<Text>().text = ((index == 0) ? "切磋" : m_myTips[5]);
			item.transform.GetComponent<Button>().onClick.RemoveAllListeners();
			item.transform.GetComponent<Button>().onClick.AddListener(delegate
			{
				switch (index)
				{
				case 0:
					Singleton<NpcManager>.Instance.GoToBattleGeDou(m_npcEntity, delegate(bool isWin)
					{
						NpcXingWeiData npcXingWeiData = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiData(NpcBehaviorDataStyle.NpcBehaviorData_QcWy);
						NpcXingWeiTalkData npcXingWeiTalk = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiTalk(npcXingWeiData.talkId);
						base.gameObject.SetActive(value: true);
						if (isWin)
						{
							m_optionTran.gameObject.SetActive(value: false);
							string tip = GetTip(npcXingWeiTalk.failure2, isNpc: true);
							m_textTip.TypeText(tip, 0.05f, delegate
							{
								InitUiStoryNPCData();
								m_optionTran.gameObject.SetActive(value: true);
							}, m_ycTimer);
						}
						else
						{
							m_optionTran.gameObject.SetActive(value: false);
							string tip2 = GetTip(npcXingWeiTalk.Success2, isNpc: true);
							m_textTip.TypeText(tip2, 0.05f, delegate
							{
								InitUiStoryNPCData();
								m_optionTran.gameObject.SetActive(value: true);
							}, m_ycTimer);
						}
						EventSystem.Fire(EventName.OnCloseTipsWin, "UIXingLiangShow");
					}, isDropGear: false);
					break;
				case 1:
					m_nPCData.strange = 1;
					CloseUI();
					break;
				}
			});
		});
	}

	private void SetWgData(bool isShowSatart = true)
	{
		if (isShowSatart)
		{
			m_textTip.text = startTip;
		}
		PlayerData player = Singleton<GDataManager>.Instance.playerData;
		if (player.m_militaryAttacheData == null || !player.m_militaryAttacheData.ContainsKey(m_nPCData.tsNpcNum) || !player.m_militaryAttacheData[m_nPCData.tsNpcNum].ContainsKey(m_nPCData.id))
		{
			return;
		}
		m_talkData.Clear();
		m_militaryNum = player.m_militaryAttacheData[m_nPCData.tsNpcNum][m_nPCData.id];
		switch (m_militaryNum)
		{
		case 0:
			m_talkData.Add(MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiData(NpcBehaviorDataStyle.NpcBehaviorData_Tg_Xdz));
			m_talkData.Add(MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiData(NpcBehaviorDataStyle.NpcBehaviorData_Tg_Sd));
			break;
		case 1:
			m_talkData.Add(MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiData(NpcBehaviorDataStyle.NpcBehaviorData_Tg_Ddz));
			m_talkData.Add(MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiData(NpcBehaviorDataStyle.NpcBehaviorData_Tg_Sd));
			break;
		case 2:
			m_talkData.Add(MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiData(NpcBehaviorDataStyle.NpcBehaviorData_Tg_Gz));
			m_talkData.Add(MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiData(NpcBehaviorDataStyle.NpcBehaviorData_Tg_Sd));
			break;
		case 3:
			m_talkData.Add(MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiData(NpcBehaviorDataStyle.NpcBehaviorData_Tg_Sr));
			m_talkData.Add(MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiData(NpcBehaviorDataStyle.NpcBehaviorData_Tg_Sd));
			break;
		}
		m_optionTran.SimplePool(m_talkData.Count + 1, delegate(Transform item, int index)
		{
			if (index == m_talkData.Count)
			{
				item.transform.FindChildByName("TextName").GetComponent<Text>().text = m_myTips[4];
			}
			else if (m_militaryNum == 3 && index == 0)
			{
				int playerWgSy = GetPlayerWgSy(player);
				item.transform.FindChildByName("TextName").GetComponent<Text>().text = m_talkData[index].name + $"({playerWgSy}文)";
			}
			else
			{
				item.transform.FindChildByName("TextName").GetComponent<Text>().text = m_talkData[index].name;
			}
			item.GetComponent<Button>().onClick.RemoveAllListeners();
			item.GetComponent<Button>().onClick.AddListener(delegate
			{
				if (index == m_talkData.Count)
				{
					CloseUI();
				}
				else if (JingLiIsHave(player, m_talkData[index]))
				{
					if (index == 0)
					{
						switch (m_militaryNum)
						{
						case 0:
							GoWgBattle(player, index, m_militaryNum);
							break;
						case 1:
							GoWgBattle(player, index, m_militaryNum);
							break;
						case 2:
							GoWgBattle(player, index, m_militaryNum);
							break;
						case 3:
						{
							if (player.m_militaryTime == null)
							{
								player.m_militaryTime = new Dictionary<int, long>();
							}
							int playerWgSy2 = GetPlayerWgSy(player);
							if (playerWgSy2 > 0)
							{
								Singleton<PlayerDataManager>.Instance.AddRoleJq(playerWgSy2);
								player.m_militaryTime[m_nPCData.tsNpcNum] = player.gameTime;
								player.m_militarySy = null;
								SetWgData(isShowSatart: false);
							}
							else
							{
								UIManager.Instance.ShowGetItemAddToList(null, m_myTips_2[4], 0L);
							}
							break;
						}
						}
					}
					else
					{
						_ = index;
						_ = 1;
					}
				}
			});
		});
	}

	private int GetPlayerWgSy(PlayerData player)
	{
		int num = 0;
		if (player.m_militaryTime != null)
		{
			int num2 = (int)TimeUtil.GetGameTimeDayByMiao(player.m_militaryTime[m_nPCData.tsNpcNum], player.gameTime) / 5;
			for (int i = 1; i < num2 + 1; i++)
			{
				if (player.m_militarySy == null)
				{
					player.m_militarySy = new Dictionary<int, Dictionary<int, int>>();
				}
				if (player.m_militarySy.ContainsKey(m_nPCData.tsNpcNum))
				{
					if (player.m_militarySy[m_nPCData.tsNpcNum].ContainsKey(i))
					{
						num += player.m_militarySy[m_nPCData.tsNpcNum][i];
						continue;
					}
					int num3 = UnityEngine.Random.Range(m_militaryData.incomeMin, m_militaryData.incomeMax);
					num += num3;
					player.m_militarySy[m_nPCData.tsNpcNum][i] = num3;
				}
				else
				{
					player.m_militarySy[m_nPCData.tsNpcNum] = new Dictionary<int, int>();
					int num4 = UnityEngine.Random.Range(m_militaryData.incomeMin, m_militaryData.incomeMax);
					num += num4;
					player.m_militarySy[m_nPCData.tsNpcNum][i] = num4;
				}
			}
		}
		return num;
	}

	private void GoWgBattle(PlayerData player, int index, int m_militaryNum)
	{
		NpcXingWeiTalkData TalkData = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiTalk(m_talkData[index].talkId);
		m_optionTran.gameObject.SetActive(value: false);
		string Tip = GetTip(TalkData.connect2, isNpc: true);
		m_textTip.TypeText(Tip, 0.05f, delegate
		{
			NPCData npcdata = new NPCData();
			switch (m_militaryNum)
			{
			case 0:
				npcdata = GamePlaySingleton<WorldEvolutionManager>.Instance.GetBattleNpcData(m_militaryData.xiaoAttribute, m_militaryData.xiaoWuXue, m_militaryData.xiaoName);
				break;
			case 1:
				npcdata = GamePlaySingleton<WorldEvolutionManager>.Instance.GetBattleNpcData(m_militaryData.daAttribute, m_militaryData.daWuXue, m_militaryData.daName);
				break;
			case 2:
				npcdata = m_npcEntity.GetData().MyData;
				break;
			}
			Singleton<NpcManager>.Instance.GoToBattleGeDouNPC(npcdata, jqNpc: true, delegate(bool isWin)
			{
				if (isWin)
				{
					Tip = GetTip(TalkData.Success1, isNpc: true);
					player.m_militaryAttacheData[m_nPCData.tsNpcNum][m_nPCData.id]++;
					base.gameObject.SetActive(value: true);
					m_textTip.TypeText(Tip, 0.05f, delegate
					{
						if (m_militaryNum == 2)
						{
							if (player.m_militaryTime == null)
							{
								player.m_militaryTime = new Dictionary<int, long>();
							}
							player.m_militaryTime[m_nPCData.tsNpcNum] = player.gameTime;
						}
						SetWgData(isShowSatart: false);
						m_optionTran.gameObject.SetActive(value: true);
					}, m_ycTimer);
				}
				else
				{
					Tip = GetTip(TalkData.failure1, isNpc: true);
					m_textTip.TypeText(Tip, 0.05f, delegate
					{
						m_optionTran.gameObject.SetActive(value: true);
					}, m_ycTimer);
				}
				EventSystem.Fire(EventName.OnCloseTipsWin, "UIXingLiangShow");
			});
		}, m_ycTimer);
	}

	public void InitBackRoom(int mapId)
	{
		touchParam = mapId;
		base.gameObject.SetActive(value: true);
		_ = Singleton<GDataManager>.Instance.playerData;
		curLips = Singleton<GDataManager>.Instance.dicLipsData[17];
		CustomData(curLips.initDialog, curLips.initLips.Split(","), curLips.initFun.Split(","));
	}

	public void InitHouse(int houseId)
	{
		touchParam = houseId;
		base.gameObject.SetActive(value: true);
		Dictionary<int, HouseData> dicHouseData = Singleton<GDataManager>.Instance.dicHouseData;
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.houseIdList == null || !playerData.houseIdList.Contains(houseId))
		{
			if (WorldTime.IsDayStage(DayStage.DayTime))
			{
				curLips = Singleton<GDataManager>.Instance.dicLipsData[10];
				string text = string.Format(curLips.initLips, dicHouseData[houseId].price);
				CustomData(curLips.initDialog, text.Split(","), curLips.initFun.Split(","));
			}
			else
			{
				curLips = Singleton<GDataManager>.Instance.dicLipsData[11];
				string text2 = string.Format(curLips.initLips, dicHouseData[houseId].price);
				CustomData(curLips.initDialog, text2.Split(","), curLips.initFun.Split(","));
			}
		}
		else
		{
			curLips = Singleton<GDataManager>.Instance.dicLipsData[12];
			CustomData(curLips.initDialog, curLips.initLips.Split(","), curLips.initFun.Split(","));
		}
	}

	public void BuyHouse()
	{
		Dictionary<int, HouseData> house = Singleton<GDataManager>.Instance.dicHouseData;
		if (!Singleton<PlayerDataManager>.Instance.ChangeCurrency(CurrencyStyle.CurrencyStyle_Sliver, -house[touchParam].price))
		{
			return;
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.houseIdList == null)
		{
			playerData.houseIdList = new List<int>();
		}
		if (playerData.houseIdList.Contains(touchParam))
		{
			return;
		}
		foreach (KeyValuePair<int, NPCData> item in Singleton<GDataManager>.Instance.playerData.m_nPCDataDic)
		{
			if (item.Value.houseId == touchParam)
			{
				item.Value.houseId = 0;
				item.Value.RemoveItem(house[touchParam].keyId, 1);
				break;
			}
		}
		playerData.houseIdList.Add(touchParam);
		Point point = FunTool.GetPoint(house[touchParam].point);
		playerData.DeleteLimitMapPos(house[touchParam].mapId, point.X, point.Y);
		int realMapId = MapManager.GetRealMapId(house[touchParam].mapId);
		playerData.addNewTouchData[realMapId].Find((TouchData x) => x.specialCs == house[touchParam].id.ToString()).imageScene = house[touchParam].iconOwn;
		EventSystem.Fire(EventName.UpDateTsSceneImage, arg1: true);
		InitHouse(touchParam);
	}

	public void OpenLock()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		Dictionary<int, HouseData> dicHouseData = Singleton<GDataManager>.Instance.dicHouseData;
		if (playerData.GetMyItemData(dicHouseData[touchParam].keyId) != null)
		{
			UIManager.Instance.ShowGetItemAddToList(null, exp["openLock"].txt, 0L);
			Point point = FunTool.GetPoint(dicHouseData[touchParam].point);
			playerData.DeleteLimitMapPos(dicHouseData[touchParam].mapId, point.X, point.Y);
			LimitMapPos limitMapPos = new LimitMapPos();
			limitMapPos.map = dicHouseData[touchParam].mapId;
			limitMapPos.x = point.X;
			limitMapPos.y = point.Y;
			limitMapPos.direction = 15;
			int touchData = touchParam;
			WorldTime.OnTimeLaterTrigger(10, delegate
			{
				if (playerData.houseIdList == null || !playerData.houseIdList.Contains(touchData))
				{
					playerData.AddLimitMapPos(limitMapPos);
				}
			});
			CloseUI();
		}
		else
		{
			UIManager.Instance.ShowGetItemAddToList(null, exp["needLock"].txt, 0L);
		}
	}

	public void InitHouseBox(int houseId)
	{
		touchParam = houseId;
		Singleton<GDataManager>.Instance.playerData.depotId = houseId;
		base.gameObject.SetActive(value: true);
		curLips = Singleton<GDataManager>.Instance.dicLipsData[18];
		CustomData(curLips.initDialog, curLips.initLips.Split(","), curLips.initFun.Split(","));
	}

	public void StorageBox()
	{
		UIManager.Instance.OpenUI("UIDepotMain");
	}

	private void GoXt()
	{
		NpcXingWeiData npcXingWeiData = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiData(NpcBehaviorDataStyle.NpcBehaviorData_HtJt);
		NpcXingWeiTalkData npcXingWeiTalk = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiTalk(npcXingWeiData.talkId);
		m_optionTran.gameObject.SetActive(value: false);
		string tip = GetTip(npcXingWeiTalk.connect2, isNpc: true);
		m_textTip.TypeText(tip, 0.05f, delegate
		{
			GoXtHt();
			m_optionTran.gameObject.SetActive(value: true);
		});
	}

	private void GoXtHt()
	{
		m_optionTran.SimplePool(m_jtTips.Length + 1, delegate(Transform item, int index)
		{
			if (index >= m_jtTips.Length)
			{
				item.transform.FindChildByName("TextName").GetComponent<Text>().text = m_myTips[5];
			}
			else
			{
				item.transform.FindChildByName("TextName").GetComponent<Text>().text = m_jtTips[index];
			}
			item.transform.GetComponent<Button>().onClick.RemoveAllListeners();
			item.transform.GetComponent<Button>().onClick.AddListener(delegate
			{
				if (index >= m_jtTips.Length)
				{
					InitUiData();
				}
				else
				{
					switch (index)
					{
					case 0:
						GoXtHtJh();
						break;
					case 1:
						GoXtHtMp();
						break;
					case 2:
						GoXtHtBp();
						break;
					}
				}
			});
		});
	}

	private void GoXtHtJh()
	{
		m_optionTran.SimplePool(m_jtTipsJh.Count + 1, delegate(Transform item, int index)
		{
			if (index >= m_jtTipsJh.Count)
			{
				item.transform.FindChildByName("TextName").GetComponent<Text>().text = m_myTips[5];
			}
			else
			{
				item.transform.FindChildByName("TextName").GetComponent<Text>().text = m_jtTipsJh[index];
			}
			item.transform.GetComponent<Button>().onClick.RemoveAllListeners();
			item.transform.GetComponent<Button>().onClick.AddListener(delegate
			{
				if (index >= m_jtTipsJh.Count)
				{
					GoXtHt();
				}
				else
				{
					NpcXingWeiData data1 = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiData(NpcBehaviorDataStyle.NpcBehaviorData_HtJt);
					PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
					if (JingLiIsHave(playerData, data1))
					{
						NpcBehaviorData data2 = new NpcBehaviorData
						{
							Style = NpcBehaviorDataStyle.NpcBehaviorData_HtJt,
							isNpc = false
						};
						NpcBehaviorData npcBehaviorData = MonoSingleton<NpcBehaviorBaseManager>.Instance.StartGoNpcBehavior(m_nPCData, NpcBehaviorStyle.NpcBehavior_Xt, data2);
						NpcXingWeiTalkData npcXingWeiTalk = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiTalk(npcBehaviorData.Style);
						if (npcBehaviorData.State == 1)
						{
							m_optionTran.gameObject.SetActive(value: false);
							string tip = GetTip(npcXingWeiTalk.Success1, isNpc: true);
							m_textTip.TypeText(tip, 0.05f, delegate
							{
								AddLove((int)data1.c1, isAdd: true);
								m_jtTipsJh.Remove(m_jtTipsJh[index]);
								GoXtHtJh();
								m_optionTran.gameObject.SetActive(value: true);
							});
						}
						else
						{
							m_optionTran.gameObject.SetActive(value: false);
							string tip2 = GetTip(npcXingWeiTalk.failure1, isNpc: true);
							m_textTip.TypeText(tip2, 0.05f, delegate
							{
								m_jtTipsJh.Remove(m_jtTipsJh[index]);
								GoXtHtJh();
								m_optionTran.gameObject.SetActive(value: true);
							});
						}
					}
				}
			});
		});
	}

	private void GoXtHtMp()
	{
		m_optionTran.SimplePool(m_jtTipsMp.Count + 1, delegate(Transform item, int index)
		{
			if (index >= m_jtTipsMp.Count)
			{
				item.transform.FindChildByName("TextName").GetComponent<Text>().text = m_myTips[5];
			}
			else
			{
				item.transform.FindChildByName("TextName").GetComponent<Text>().text = m_jtTipsMp[index];
			}
			item.transform.GetComponent<Button>().onClick.RemoveAllListeners();
			item.transform.GetComponent<Button>().onClick.AddListener(delegate
			{
				if (index >= m_jtTipsMp.Count)
				{
					GoXtHt();
				}
				else
				{
					NpcXingWeiData data1 = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiData(NpcBehaviorDataStyle.NpcBehaviorData_HtJt);
					PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
					if (JingLiIsHave(playerData, data1))
					{
						NpcBehaviorData data2 = new NpcBehaviorData
						{
							Style = NpcBehaviorDataStyle.NpcBehaviorData_HtJt,
							isNpc = false
						};
						NpcBehaviorData npcBehaviorData = MonoSingleton<NpcBehaviorBaseManager>.Instance.StartGoNpcBehavior(m_nPCData, NpcBehaviorStyle.NpcBehavior_Xt, data2);
						NpcXingWeiTalkData npcXingWeiTalk = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiTalk(npcBehaviorData.Style);
						if (npcBehaviorData.State == 1)
						{
							m_optionTran.gameObject.SetActive(value: false);
							string tip = GetTip(npcXingWeiTalk.Success1, isNpc: true);
							m_textTip.TypeText(tip, 0.05f, delegate
							{
								AddLove((int)data1.c1, isAdd: true);
								m_jtTipsMp.Remove(m_jtTipsMp[index]);
								GoXtHtMp();
								m_optionTran.gameObject.SetActive(value: true);
							});
						}
						else
						{
							m_optionTran.gameObject.SetActive(value: false);
							string tip2 = GetTip(npcXingWeiTalk.failure1, isNpc: true);
							m_textTip.TypeText(tip2, 0.05f, delegate
							{
								m_jtTipsMp.Remove(m_jtTipsMp[index]);
								GoXtHtMp();
								m_optionTran.gameObject.SetActive(value: true);
							});
						}
					}
				}
			});
		});
	}

	private void GoXtHtBp()
	{
		m_optionTran.SimplePool(m_jtTipsBp.Count + 1, delegate(Transform item, int index)
		{
			if (index >= m_jtTipsBp.Count)
			{
				item.transform.FindChildByName("TextName").GetComponent<Text>().text = m_myTips[5];
			}
			else
			{
				item.transform.FindChildByName("TextName").GetComponent<Text>().text = m_jtTipsBp[index];
			}
			item.transform.GetComponent<Button>().onClick.RemoveAllListeners();
			item.transform.GetComponent<Button>().onClick.AddListener(delegate
			{
				if (index >= m_jtTipsBp.Count)
				{
					GoXtHt();
				}
				else
				{
					NpcXingWeiData data1 = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiData(NpcBehaviorDataStyle.NpcBehaviorData_HtJt);
					PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
					if (JingLiIsHave(playerData, data1))
					{
						NpcBehaviorData data2 = new NpcBehaviorData
						{
							Style = NpcBehaviorDataStyle.NpcBehaviorData_HtJt,
							isNpc = false
						};
						NpcBehaviorData npcBehaviorData = MonoSingleton<NpcBehaviorBaseManager>.Instance.StartGoNpcBehavior(m_nPCData, NpcBehaviorStyle.NpcBehavior_Xt, data2);
						NpcXingWeiTalkData npcXingWeiTalk = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiTalk(npcBehaviorData.Style);
						if (npcBehaviorData.State == 1)
						{
							m_optionTran.gameObject.SetActive(value: false);
							string tip = GetTip(npcXingWeiTalk.Success1, isNpc: true);
							m_textTip.TypeText(tip, 0.05f, delegate
							{
								AddLove((int)data1.c1, isAdd: true);
								m_jtTipsBp.Remove(m_jtTipsBp[index]);
								GoXtHtBp();
								m_optionTran.gameObject.SetActive(value: true);
							});
						}
						else
						{
							m_optionTran.gameObject.SetActive(value: false);
							string tip2 = GetTip(npcXingWeiTalk.failure1, isNpc: true);
							m_textTip.TypeText(tip2, 0.05f, delegate
							{
								m_jtTipsBp.Remove(m_jtTipsBp[index]);
								GoXtHtBp();
								m_optionTran.gameObject.SetActive(value: true);
							});
						}
					}
				}
			});
		});
	}

	private void GoJq()
	{
		m_talkData.Clear();
		PlayerData player = Singleton<GDataManager>.Instance.playerData;
		switch (m_nPCData.relationship)
		{
		case 0:
		{
			m_talkData = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiDataList(7, 0);
			int nowNum = 0;
			if (m_nPCData.sex != player.sex)
			{
				nowNum = 3;
			}
			else
			{
				nowNum = 2;
			}
			m_optionTran.SimplePool(nowNum, delegate(Transform item, int index)
			{
				if (index == nowNum - 1)
				{
					item.transform.FindChildByName("TextName").GetComponent<Text>().text = m_myTips[5];
				}
				else
				{
					item.transform.FindChildByName("TextName").GetComponent<Text>().text = m_talkData[index].name;
				}
				item.GetComponent<Button>().onClick.RemoveAllListeners();
				item.GetComponent<Button>().onClick.AddListener(delegate
				{
					if (index == nowNum - 1)
					{
						InitUiData();
					}
					else if (JingLiIsHave(player, m_talkData[index]))
					{
						if (nowNum == 2)
						{
							GoJqJl(index, NpcBehaviorDataStyle.NpcBehaviorData_YjJL);
						}
						else if (index == 0)
						{
							GoJqJl(index, NpcBehaviorDataStyle.NpcBehaviorData_YjJL);
						}
						else
						{
							GoJqJl(index, NpcBehaviorDataStyle.NpcBehaviorData_QsAy);
						}
					}
				});
			});
			break;
		}
		case 1:
			m_talkData = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiDataList(7, 19);
			if (m_nPCData.sex != player.sex)
			{
				m_talkData.Add(MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiData(NpcBehaviorDataStyle.NpcBehaviorData_QsAy));
			}
			m_optionTran.SimplePool(m_talkData.Count + 1, delegate(Transform item, int index)
			{
				if (index == m_talkData.Count)
				{
					item.transform.FindChildByName("TextName").GetComponent<Text>().text = m_myTips[5];
				}
				else
				{
					item.transform.FindChildByName("TextName").GetComponent<Text>().text = m_talkData[index].name;
				}
				item.GetComponent<Button>().onClick.RemoveAllListeners();
				item.GetComponent<Button>().onClick.AddListener(delegate
				{
					if (index == m_talkData.Count)
					{
						InitUiData();
					}
					else if (JingLiIsHave(player, m_talkData[index]))
					{
						if (index == 0)
						{
							GoJqQj(index);
						}
						else if (index == 1)
						{
							GoJqFs(index);
						}
						else
						{
							GoJqJl(index, NpcBehaviorDataStyle.NpcBehaviorData_QsAy);
						}
					}
				});
			});
			break;
		case 2:
			m_talkData = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiDataList(7, 20);
			m_talkData.Add(MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiData(NpcBehaviorDataStyle.NpcBehaviorData_GjLl));
			m_optionTran.SimplePool(m_talkData.Count + 1, delegate(Transform item, int index)
			{
				if (index == m_talkData.Count)
				{
					item.transform.FindChildByName("TextName").GetComponent<Text>().text = m_myTips[5];
				}
				else
				{
					item.transform.FindChildByName("TextName").GetComponent<Text>().text = m_talkData[index].name;
				}
				item.GetComponent<Button>().onClick.RemoveAllListeners();
				item.GetComponent<Button>().onClick.AddListener(delegate
				{
					if (index == m_talkData.Count)
					{
						InitUiData();
					}
					else if (JingLiIsHave(player, m_talkData[index]))
					{
						if (index == 0)
						{
							GoFhxy(index, NpcBehaviorDataStyle.NpcBehaviorData_QsAy_Fhxy);
						}
						else if (index == 1)
						{
							GoJqFs(index);
						}
						else
						{
							GoJqJl(index, NpcBehaviorDataStyle.NpcBehaviorData_GjLl);
						}
					}
				});
			});
			break;
		case 3:
			m_talkData = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiDataList(7, 21);
			m_optionTran.SimplePool(m_talkData.Count + 1, delegate(Transform item, int index)
			{
				if (index == m_talkData.Count)
				{
					item.transform.FindChildByName("TextName").GetComponent<Text>().text = m_myTips[5];
				}
				else
				{
					item.transform.FindChildByName("TextName").GetComponent<Text>().text = m_talkData[index].name;
				}
				item.GetComponent<Button>().onClick.RemoveAllListeners();
				item.GetComponent<Button>().onClick.AddListener(delegate
				{
					if (index == m_talkData.Count)
					{
						InitUiData();
					}
					else if (JingLiIsHave(player, m_talkData[index]))
					{
						if (index == 0)
						{
							GoJqQj(index);
						}
						else if (index == 1)
						{
							GoFhxy(index, NpcBehaviorDataStyle.NpcBehaviorData_GjLl_Fhxy);
						}
						else
						{
							GoJqFs(index);
						}
					}
				});
			});
			break;
		}
	}

	private void GoJqJl(int index, NpcBehaviorDataStyle style)
	{
		NpcXingWeiData npcXingWeiData = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiData(style);
		NpcXingWeiTalkData TalkData = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiTalk(npcXingWeiData.talkId);
		PlayerData player = Singleton<GDataManager>.Instance.playerData;
		m_optionTran.gameObject.SetActive(value: false);
		string Tip = GetTip(TalkData.connect2, isNpc: true);
		if (player.m_jiaoQing == null)
		{
			player.m_jiaoQing = new JiaoQingData();
		}
		m_textTip.TypeText(Tip, 0.05f, delegate
		{
			if (SendNpcBehaviorData(NpcBehaviorStyle.NpcBehavior_jq, style).State == 1)
			{
				Tip = GetTip(TalkData.Success1, isNpc: true);
				if (m_nPCData.m_jiaoQing == null)
				{
					m_nPCData.m_jiaoQing = new JiaoQingData();
				}
				m_textTip.TypeText(Tip, 0.05f, delegate
				{
					switch (style)
					{
					case NpcBehaviorDataStyle.NpcBehaviorData_YjJL:
						m_nPCData.relationship = 1;
						if (m_nPCData.m_jiaoQing.JinL == null)
						{
							m_nPCData.m_jiaoQing.JinL = new List<int>();
						}
						if (!m_nPCData.m_jiaoQing.JinL.Contains(1))
						{
							m_nPCData.m_jiaoQing.JinL.Add(1);
						}
						if (player.m_jiaoQing.JinL == null)
						{
							player.m_jiaoQing.JinL = new List<int>();
						}
						if (!player.m_jiaoQing.JinL.Contains(m_nPCData.id))
						{
							player.m_jiaoQing.JinL.Add(m_nPCData.id);
						}
						break;
					case NpcBehaviorDataStyle.NpcBehaviorData_QsAy:
						m_nPCData.relationship = 2;
						if (m_nPCData.m_jiaoQing.JinL != null && m_nPCData.m_jiaoQing.JinL.Contains(1))
						{
							m_nPCData.m_jiaoQing.JinL.Remove(1);
						}
						if (m_nPCData.m_jiaoQing.JuanL == null)
						{
							m_nPCData.m_jiaoQing.JuanL = new List<int>();
						}
						if (!m_nPCData.m_jiaoQing.JuanL.Contains(1))
						{
							m_nPCData.m_jiaoQing.JuanL.Add(1);
						}
						if (player.m_jiaoQing.JuanL == null)
						{
							player.m_jiaoQing.JuanL = new List<int>();
						}
						if (!player.m_jiaoQing.JuanL.Contains(m_nPCData.id))
						{
							player.m_jiaoQing.JuanL.Add(m_nPCData.id);
						}
						if (player.m_jiaoQing.JinL != null && player.m_jiaoQing.JinL.Contains(m_nPCData.id))
						{
							player.m_jiaoQing.JinL.Remove(m_nPCData.id);
						}
						break;
					case NpcBehaviorDataStyle.NpcBehaviorData_GjLl:
						m_nPCData.relationship = 3;
						m_nPCData.m_jiaoQing.peiO = 1;
						player.m_jiaoQing.peiO = m_nPCData.id;
						if (m_nPCData.m_jiaoQing.JuanL != null && m_nPCData.m_jiaoQing.JuanL.Contains(1))
						{
							m_nPCData.m_jiaoQing.JuanL.Remove(1);
						}
						if (player.m_jiaoQing.JuanL != null && player.m_jiaoQing.JuanL.Contains(m_nPCData.id))
						{
							player.m_jiaoQing.JuanL.Remove(m_nPCData.id);
						}
						break;
					}
					GoJq();
					m_optionTran.gameObject.SetActive(value: true);
				});
			}
			else
			{
				Tip = GetTip(TalkData.failure1, isNpc: true);
				m_textTip.TypeText(Tip, 0.05f, delegate
				{
					AddLove((int)m_talkData[index].c1, isAdd: false);
					m_optionTran.gameObject.SetActive(value: true);
				});
			}
		}, m_ycTimer);
	}

	private void GoJqFs(int index)
	{
		PlayerData player = Singleton<GDataManager>.Instance.playerData;
		NpcXingWeiTalkData TalkData = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiTalk(m_talkData[index].talkId);
		m_optionTran.gameObject.SetActive(value: false);
		string Tip = GetTip(TalkData.connect, isNpc: false);
		m_textTip.TypeText(Tip, 0.05f, delegate
		{
			Tip = GetTip(TalkData.connect2, isNpc: true);
			m_textTip.TypeText(Tip, 0.05f, delegate
			{
				Tip = GetTip(TalkData.Success1, isNpc: true);
				m_textTip.TypeText(Tip, 0.05f, delegate
				{
					m_nPCData.relationship = 0;
					m_nPCData.love = 0;
					ShowHgText();
					GoJq();
					m_optionTran.gameObject.SetActive(value: true);
					if (player.m_jiaoQing.JinL != null && player.m_jiaoQing.JuanL.Contains(m_nPCData.id))
					{
						player.m_jiaoQing.JinL.Remove(m_nPCData.id);
					}
					if (player.m_jiaoQing.JuanL != null && player.m_jiaoQing.JuanL.Contains(m_nPCData.id))
					{
						player.m_jiaoQing.JuanL.Remove(m_nPCData.id);
					}
					player.m_jiaoQing.peiO = 0;
					if (m_nPCData.m_jiaoQing.JinL != null && m_nPCData.m_jiaoQing.JuanL.Contains(1))
					{
						m_nPCData.m_jiaoQing.JinL.Remove(1);
					}
					if (m_nPCData.m_jiaoQing.JuanL != null && m_nPCData.m_jiaoQing.JuanL.Contains(1))
					{
						m_nPCData.m_jiaoQing.JuanL.Remove(1);
					}
					m_nPCData.m_jiaoQing.peiO = 0;
				});
			}, m_ycTimer);
		}, m_ycTimer);
	}

	private void GoJqQj(int index)
	{
		NpcXingWeiTalkData TalkData = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiTalk(m_talkData[index].talkId);
		m_optionTran.gameObject.SetActive(value: false);
		string Tip = GetTip(TalkData.connect, isNpc: false);
		m_textTip.TypeText(Tip, 0.05f, delegate
		{
			Tip = GetTip(TalkData.Success1, isNpc: true);
			m_textTip.TypeText(Tip, 0.05f, delegate
			{
				AddLove((int)m_talkData[index].c1, isAdd: true);
				m_optionTran.gameObject.SetActive(value: true);
			});
		}, m_ycTimer);
	}

	private void GoFhxy(int index, NpcBehaviorDataStyle style)
	{
		NpcXingWeiTalkData TalkData = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiTalk(m_talkData[index].talkId);
		m_optionTran.gameObject.SetActive(value: false);
		string Tip = GetTip(TalkData.connect, isNpc: false);
		m_textTip.TypeText(Tip, 0.05f, delegate
		{
			Tip = GetTip(TalkData.connect2, isNpc: true);
			m_textTip.TypeText(Tip, 0.05f, delegate
			{
				if (SendNpcBehaviorData(NpcBehaviorStyle.NpcBehavior_jq, style).State == 1)
				{
					Tip = GetTip(TalkData.Success1, isNpc: true);
					m_textTip.TypeText(Tip, 0.05f, delegate
					{
						AddLove((int)m_talkData[index].c1, isAdd: true);
						m_optionTran.gameObject.SetActive(value: true);
					});
				}
				else
				{
					Tip = GetTip(TalkData.failure1, isNpc: true);
					m_textTip.TypeText(Tip, 0.05f, delegate
					{
						AddLove((int)m_talkData[index].c1, isAdd: false);
						m_optionTran.gameObject.SetActive(value: true);
					});
				}
			}, m_ycTimer);
		}, m_ycTimer);
	}

	private void GoYs()
	{
		m_talkData.Clear();
		m_talkData.Add(MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiData(NpcBehaviorDataStyle.NpcBehaviorData_SqDj));
		m_talkData.Add(MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiData(NpcBehaviorDataStyle.NpcBehaviorData_SqYl));
		m_talkData.Add(MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiData(NpcBehaviorDataStyle.NpcBehaviorData_ZsLw));
		m_talkData.Add(MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiData(NpcBehaviorDataStyle.NpcBehaviorData_QcWy));
		_ = Singleton<GDataManager>.Instance.playerData;
		m_optionTran.SimplePool(m_talkData.Count, delegate(Transform item, int index)
		{
			if (index == m_talkData.Count - 1)
			{
				item.transform.FindChildByName("TextName").GetComponent<Text>().text = m_myTips[5];
			}
			else
			{
				switch (index)
				{
				case 0:
					item.transform.FindChildByName("TextName").GetComponent<Text>().text = m_myTips_2[1];
					break;
				case 1:
					item.transform.FindChildByName("TextName").GetComponent<Text>().text = m_talkData[index + 1].name;
					break;
				case 2:
					item.transform.FindChildByName("TextName").GetComponent<Text>().text = m_talkData[index + 1].name;
					break;
				}
			}
			item.GetComponent<Button>().onClick.RemoveAllListeners();
			item.GetComponent<Button>().onClick.AddListener(delegate
			{
				if (index == m_talkData.Count - 1)
				{
					InitUiData();
				}
				else if (index == 0)
				{
					GoYsQq();
				}
				else if (index == 1)
				{
					EventSystem.Fire(EventName.OnCommonTipsShowOther, new TipWinData
					{
						WinStyle = TipWinStyle.WinStyle_XingLiang,
						PrefabName = "UIXingLiangShow",
						CansNum = 2f,
						CansNum_1 = 1f,
						maxSelected = 99
					});
				}
				else
				{
					Singleton<NpcManager>.Instance.GoToBattleGeDou(m_npcEntity, delegate(bool isWin)
					{
						NpcXingWeiData npcXingWeiData = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiData(NpcBehaviorDataStyle.NpcBehaviorData_QcWy);
						NpcXingWeiTalkData npcXingWeiTalk = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiTalk(npcXingWeiData.talkId);
						base.gameObject.SetActive(value: true);
						if (isWin)
						{
							m_optionTran.gameObject.SetActive(value: false);
							string tip = GetTip(npcXingWeiTalk.failure2, isNpc: true);
							m_textTip.TypeText(tip, 0.05f, delegate
							{
								GoYs();
								m_optionTran.gameObject.SetActive(value: true);
							}, m_ycTimer);
						}
						else
						{
							m_optionTran.gameObject.SetActive(value: false);
							string tip2 = GetTip(npcXingWeiTalk.Success2, isNpc: true);
							m_textTip.TypeText(tip2, 0.05f, delegate
							{
								GoYs();
								m_optionTran.gameObject.SetActive(value: true);
							}, m_ycTimer);
						}
						EventSystem.Fire(EventName.OnCloseTipsWin, "UIXingLiangShow");
					}, isDropGear: false, GetAttackSceneId());
				}
			});
		});
	}

	private void GoYsQq()
	{
		m_optionTran.SimplePool(m_talkData.Count - 1, delegate(Transform item, int index)
		{
			if (index == m_talkData.Count - 2)
			{
				item.transform.FindChildByName("TextName").GetComponent<Text>().text = m_myTips[5];
			}
			else
			{
				item.transform.FindChildByName("TextName").GetComponent<Text>().text = m_talkData[index].name;
			}
			item.GetComponent<Button>().onClick.RemoveAllListeners();
			item.GetComponent<Button>().onClick.AddListener(delegate
			{
				TipWinData tipWinData = new TipWinData
				{
					WinStyle = TipWinStyle.WinStyle_XingLiang,
					PrefabName = "UIXingLiangShow",
					NpcData = m_nPCData,
					CansNum = 1f
				};
				switch (index)
				{
				case 0:
					tipWinData.CansNum_1 = 1f;
					EventSystem.Fire(EventName.OnCommonTipsShowOther, tipWinData);
					break;
				case 1:
					tipWinData.CansNum_1 = 2f;
					EventSystem.Fire(EventName.OnCommonTipsShowOther, tipWinData);
					break;
				case 2:
					GoYs();
					break;
				}
			});
		});
	}

	private void GoDd()
	{
		m_talkData = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiDataList(4, 0);
		m_optionTran.SimplePool(m_talkData.Count + 1, delegate(Transform item, int index)
		{
			if (index == m_talkData.Count)
			{
				item.transform.FindChildByName("TextName").GetComponent<Text>().text = m_myTips[5];
			}
			else
			{
				item.transform.FindChildByName("TextName").GetComponent<Text>().text = m_talkData[index].name;
			}
			item.GetComponent<Button>().onClick.RemoveAllListeners();
			item.GetComponent<Button>().onClick.AddListener(delegate
			{
				if (index == m_talkData.Count)
				{
					InitUiData();
				}
				else if (index == 0)
				{
					Taunt(index);
				}
				else if (index == 1)
				{
					Steal(index);
				}
				else if (index == 2)
				{
					Rob();
				}
				else
				{
					Raid(index);
				}
			});
		});
	}

	private void Taunt(int index)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (!JingLiIsHave(playerData, m_talkData[index]))
		{
			return;
		}
		NpcXingWeiData npcXingWeiData = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiData(NpcBehaviorDataStyle.NpcBehaviorData_CfDm);
		NpcXingWeiTalkData TalkData = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiTalk(npcXingWeiData.talkId);
		string Tip = GetTip(TalkData.connect2, isNpc: true);
		NpcBehaviorData npcBehaviorData = SendNpcBehaviorData(NpcBehaviorStyle.NpcBehavior_Dd, NpcBehaviorDataStyle.NpcBehaviorData_CfDm);
		m_optionTran.gameObject.SetActive(value: false);
		if (npcBehaviorData.State == 1)
		{
			m_textTip.TypeText(Tip, 0.05f, delegate
			{
				Tip = GetTip(TalkData.Success1, isNpc: true);
				m_textTip.TypeText(Tip, 0.05f, delegate
				{
					Singleton<NpcManager>.Instance.GoToBattleGeDou(m_npcEntity, delegate(bool isWin)
					{
						AddLove((int)m_talkData[index].c1, isAdd: false);
						base.gameObject.SetActive(value: true);
						if (isWin)
						{
							string tip = GetTip(TalkData.failure2, isNpc: true);
							m_textTip.TypeText(tip, 0.05f, delegate
							{
								m_optionTran.gameObject.SetActive(value: true);
								GoBattleResult();
							}, m_ycTimer);
						}
						else
						{
							string tip2 = GetTip(TalkData.Success2, isNpc: true);
							m_textTip.TypeText(tip2, 0.05f, delegate
							{
								m_optionTran.gameObject.SetActive(value: true);
							}, m_ycTimer);
						}
					}, isDropGear: false, GetAttackSceneId());
				}, m_ycTimer);
			}, m_ycTimer);
			return;
		}
		m_textTip.TypeText(Tip, 0.05f, delegate
		{
			Tip = GetTip(TalkData.failure1, isNpc: true);
			m_textTip.TypeText(Tip, 0.05f, delegate
			{
				m_optionTran.gameObject.SetActive(value: true);
			}, m_ycTimer);
		}, m_ycTimer);
	}

	private void Steal(int index)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (!JingLiIsHave(playerData, m_talkData[index]))
		{
			return;
		}
		NpcXingWeiData npcXingWeiData = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiData(NpcBehaviorDataStyle.NpcBehaviorData_TqDx);
		NpcXingWeiTalkData TalkData = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiTalk(npcXingWeiData.talkId);
		string Tip = GetTip(TalkData.connect2, isNpc: true);
		NpcBehaviorData npcBehaviorData = SendNpcBehaviorData(NpcBehaviorStyle.NpcBehavior_Dd, NpcBehaviorDataStyle.NpcBehaviorData_TqDx);
		m_optionTran.gameObject.SetActive(value: false);
		if (npcBehaviorData.State == 1)
		{
			m_textTip.TypeText(Tip, 0.05f, delegate
			{
				Tip = GetTip(TalkData.Success1, isNpc: true);
				m_textTip.TypeText(Tip, 0.05f, delegate
				{
					Singleton<NpcManager>.Instance.GoToBattleGeDou(m_npcEntity, delegate(bool isWin)
					{
						AddLove((int)m_talkData[index].c1, isAdd: false);
						base.gameObject.SetActive(value: true);
						if (isWin)
						{
							int num = UnityEngine.Random.Range(1, m_nPCData.goldCoin);
							m_nPCData.goldCoin -= num;
							Singleton<GDataManager>.Instance.playerData.sliver += num;
							UIManager.Instance.OnGetAward(1002, num);
							string tip = GetTip(TalkData.failure2, isNpc: true);
							m_textTip.TypeText(tip, 0.05f, delegate
							{
								m_optionTran.gameObject.SetActive(value: true);
								GoBattleResult();
							}, m_ycTimer);
						}
						else
						{
							string tip2 = GetTip(TalkData.Success2, isNpc: true);
							m_textTip.TypeText(tip2, 0.05f, delegate
							{
								m_optionTran.gameObject.SetActive(value: true);
							}, m_ycTimer);
						}
					}, isDropGear: false, GetAttackSceneId());
				}, m_ycTimer);
			}, m_ycTimer);
			return;
		}
		m_textTip.TypeText(Tip, 0.05f, delegate
		{
			Tip = GetTip(TalkData.failure1, isNpc: true);
			m_textTip.TypeText(Tip, 0.05f, delegate
			{
				m_optionTran.gameObject.SetActive(value: true);
			}, m_ycTimer);
		}, m_ycTimer);
	}

	private void Rob()
	{
		m_optionTran.SimplePool(m_talkData.Count - 1, delegate(Transform item, int index)
		{
			string[] array = new string[3] { "道具", "银两", "返回" };
			item.transform.FindChildByName("TextName").GetComponent<Text>().text = array[index];
			item.GetComponent<Button>().onClick.RemoveAllListeners();
			item.GetComponent<Button>().onClick.AddListener(delegate
			{
				TipWinData tipWinData = new TipWinData
				{
					WinStyle = TipWinStyle.WinStyle_XingLiang,
					PrefabName = "UIXingLiangShow",
					NpcData = m_nPCData,
					CansNum = 1f
				};
				switch (index)
				{
				case 0:
					tipWinData.CansNum_1 = 1f;
					tipWinData.backType = NpcBackType.Rob;
					EventSystem.Fire(EventName.OnCommonTipsShowOther, tipWinData);
					break;
				case 1:
					tipWinData.CansNum_1 = 2f;
					tipWinData.backType = NpcBackType.Rob;
					EventSystem.Fire(EventName.OnCommonTipsShowOther, tipWinData);
					break;
				case 2:
					GoDd();
					break;
				}
			});
		});
	}

	private void Raid(int index)
	{
		NpcXingWeiData npcXingWeiData = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiData(NpcBehaviorDataStyle.NpcBehaviorData_XjDx);
		NpcXingWeiTalkData TalkData = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiTalk(npcXingWeiData.talkId);
		string Tip = GetTip(TalkData.connect2, isNpc: true);
		SendNpcBehaviorData(NpcBehaviorStyle.NpcBehavior_Dd, NpcBehaviorDataStyle.NpcBehaviorData_XjDx);
		m_optionTran.gameObject.SetActive(value: false);
		m_textTip.TypeText(Tip, 0.05f, delegate
		{
			PlayerData player = Singleton<GDataManager>.Instance.playerData;
			if (JingLiIsHave(player, m_talkData[index]))
			{
				AddLove((int)m_talkData[index].c1, isAdd: false);
				Tip = GetTip(TalkData.Success1, isNpc: true);
				m_textTip.TypeText(Tip, 0.05f, delegate
				{
					Singleton<NpcManager>.Instance.GoToBattleGeDou(m_npcEntity, delegate(bool isWin)
					{
						base.gameObject.SetActive(value: true);
						if (isWin)
						{
							Singleton<PlayerDataManager>.Instance.TakeNPCAllItems(m_nPCData);
							player.sliver += m_nPCData.goldCoin;
							UIManager.Instance.OnGetAward(1002, m_nPCData.goldCoin);
							m_nPCData.itemList = new Dictionary<int, int>();
							m_nPCData.goldCoin = 0;
							string tip = GetTip(TalkData.Success2, isNpc: true);
							m_textTip.TypeText(tip, 0.05f, delegate
							{
								m_optionTran.gameObject.SetActive(value: true);
								GoBattleResult();
							}, m_ycTimer);
						}
						else
						{
							string tip2 = GetTip(TalkData.failure2, isNpc: true);
							m_textTip.TypeText(tip2, 0.05f, delegate
							{
								m_optionTran.gameObject.SetActive(value: true);
								OverTalk();
							}, m_ycTimer);
						}
					}, isDropGear: true, GetAttackSceneId());
				}, m_ycTimer);
			}
		}, m_ycTimer);
	}

	private void GoBattleResult()
	{
		PlayerData player = Singleton<GDataManager>.Instance.playerData;
		m_talkData = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiDataList(5, 0);
		m_talkData_sb = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiDataList(6, 0);
		m_optionTran.SimplePool(4, delegate(Transform item, int index)
		{
			if (index == m_talkData.Count - 2)
			{
				item.transform.FindChildByName("TextName").GetComponent<Text>().text = m_myTips[4];
			}
			else
			{
				item.transform.FindChildByName("TextName").GetComponent<Text>().text = m_talkData[index].name;
			}
			item.GetComponent<Button>().onClick.RemoveAllListeners();
			item.GetComponent<Button>().onClick.AddListener(delegate
			{
				if (index == m_talkData.Count - 2)
				{
					m_nPCData.strange = 1;
					CloseUI();
				}
				else if (JingLiIsHave(player, m_talkData[index]))
				{
					m_optionTran.gameObject.SetActive(value: false);
					if (index == 0)
					{
						NpcXingWeiData npcXingWeiData = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiData(NpcBehaviorDataStyle.NpcBehaviorData_ZsDx);
						NpcXingWeiTalkData npcXingWeiTalk = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiTalk(npcXingWeiData.talkId);
						string tip = GetTip(npcXingWeiTalk.Success1, isNpc: true);
						AddLove((int)m_talkData[index].c1, isAdd: false);
						m_textTip.TypeText(tip, 0.05f, delegate
						{
							m_optionTran.gameObject.SetActive(value: true);
							m_nPCData.Kill();
							OverTalk();
						}, m_ycTimer);
					}
					else if (index == 1)
					{
						NpcXingWeiData npcXingWeiData2 = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiData(NpcBehaviorDataStyle.NpcBehaviorData_XrZd);
						NpcXingWeiTalkData npcXingWeiTalk2 = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiTalk(npcXingWeiData2.talkId);
						string tip2 = GetTip(npcXingWeiTalk2.Success1, isNpc: true);
						AddLove((int)m_talkData[index].c1, isAdd: false);
						m_textTip.TypeText(tip2, 0.05f, delegate
						{
							m_optionTran.gameObject.SetActive(value: true);
							OverTalk();
						}, m_ycTimer);
					}
					else if (index == 2)
					{
						NpcXingWeiData npcXingWeiData3 = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiData(NpcBehaviorDataStyle.NpcBehaviorData_Fqym);
						NpcXingWeiTalkData npcXingWeiTalk3 = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiTalk(npcXingWeiData3.talkId);
						string tip3 = GetTip(npcXingWeiTalk3.Success1, isNpc: true);
						AddLove((int)m_talkData[index].c1, isAdd: true);
						AddRq((int)m_talkData[index].c2, isAdd: true);
						m_textTip.TypeText(tip3, 0.05f, delegate
						{
							m_optionTran.gameObject.SetActive(value: true);
							OverTalk();
						}, m_ycTimer);
					}
				}
			});
		});
	}

	private void GoBattleWin()
	{
		PlayerData player = Singleton<GDataManager>.Instance.playerData;
		m_talkData = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiDataList(5, 0);
		m_talkData_sb = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiDataList(6, 0);
		m_optionTran.SimplePool(m_talkData.Count + 1, delegate(Transform item, int index)
		{
			if (index == m_talkData.Count)
			{
				item.transform.FindChildByName("TextName").GetComponent<Text>().text = m_myTips[4];
			}
			else
			{
				item.transform.FindChildByName("TextName").GetComponent<Text>().text = m_talkData[index].name;
			}
			item.GetComponent<Button>().onClick.RemoveAllListeners();
			item.GetComponent<Button>().onClick.AddListener(delegate
			{
				if (index == m_talkData.Count)
				{
					m_nPCData.strange = 1;
					CloseUI();
				}
				else if (JingLiIsHave(player, m_talkData[index]))
				{
					if (index == 0)
					{
						int shu = UnityEngine.Random.Range(0, m_talkData_sb.Count);
						m_textTip.text = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiTalk(m_talkData_sb[shu].talkId).connect;
						if (shu == 2 || shu == 1)
						{
							m_nPCData.alive = 2;
							Singleton<NpcManager>.Instance.DeleteNpcEntity(m_nPCData);
							OverTalk();
						}
						else
						{
							m_optionTran.SimplePool(2, delegate(Transform transform, int num)
							{
								if (num == 0)
								{
									transform.transform.FindChildByName("TextName").GetComponent<Text>().text = m_myTips[14];
								}
								else
								{
									transform.transform.FindChildByName("TextName").GetComponent<Text>().text = m_myTips[15];
								}
								transform.GetComponent<Button>().onClick.RemoveAllListeners();
								transform.GetComponent<Button>().onClick.AddListener(delegate
								{
									if (num == 0)
									{
										_ = shu;
										_ = 3;
										CloseUI();
									}
									else
									{
										m_nPCData.alive = 2;
										Singleton<NpcManager>.Instance.DeleteNpcEntity(m_nPCData);
										OverTalk();
									}
								});
							});
						}
					}
					else if (index == 1)
					{
						int shu2 = UnityEngine.Random.Range(0, m_talkData_sb.Count);
						m_textTip.text = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiTalk(m_talkData_sb[shu2].talkId).connect;
						if (shu2 == 1)
						{
							AddLove((int)m_talkData[index].c1, isAdd: false);
						}
						else if (shu2 == 2)
						{
							m_nPCData.alive = 2;
							Singleton<NpcManager>.Instance.DeleteNpcEntity(m_nPCData);
							OverTalk();
							return;
						}
						m_optionTran.SimplePool(2, delegate(Transform transform, int num)
						{
							if (num == 0)
							{
								transform.transform.FindChildByName("TextName").GetComponent<Text>().text = m_myTips[14];
							}
							else
							{
								transform.transform.FindChildByName("TextName").GetComponent<Text>().text = m_myTips[15];
							}
							transform.GetComponent<Button>().onClick.RemoveAllListeners();
							transform.GetComponent<Button>().onClick.AddListener(delegate
							{
								if (num == 0)
								{
									_ = shu2;
									_ = 3;
									CloseUI();
								}
								else
								{
									AddLove((int)m_talkData[num].c1, isAdd: false);
								}
							});
						});
					}
					else if (index == 2)
					{
						int shu3 = UnityEngine.Random.Range(0, m_talkData_sb.Count);
						m_textTip.text = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiTalk(m_talkData_sb[shu3].talkId).connect;
						if (shu3 == 1)
						{
							AddLove((int)m_talkData[index].c1, isAdd: false);
						}
						else if (shu3 == 2)
						{
							m_nPCData.alive = 2;
							Singleton<NpcManager>.Instance.DeleteNpcEntity(m_nPCData);
							OverTalk();
							return;
						}
						m_optionTran.SimplePool(2, delegate(Transform transform, int num)
						{
							if (num == 0)
							{
								transform.transform.FindChildByName("TextName").GetComponent<Text>().text = m_myTips[14];
							}
							else
							{
								transform.transform.FindChildByName("TextName").GetComponent<Text>().text = m_myTips[15];
							}
							transform.GetComponent<Button>().onClick.RemoveAllListeners();
							transform.GetComponent<Button>().onClick.AddListener(delegate
							{
								if (num == 0)
								{
									_ = shu3;
									_ = 3;
									CloseUI();
								}
								else
								{
									AddLove((int)m_talkData[num].c1, isAdd: false);
								}
							});
						});
					}
					else if (index == 3)
					{
						AddLove((int)m_talkData[index].c1, isAdd: true);
						AddRq((int)m_talkData[index].c2, isAdd: true);
						m_optionTran.SimplePool(1, delegate(Transform transform, int num)
						{
							transform.transform.FindChildByName("TextName").GetComponent<Text>().text = m_myTips[4];
							transform.GetComponent<Button>().onClick.RemoveAllListeners();
							transform.GetComponent<Button>().onClick.AddListener(delegate
							{
								CloseUI();
							});
						});
						CloseUI();
					}
					else
					{
						int shu4 = UnityEngine.Random.Range(0, m_talkData_sb.Count);
						m_textTip.text = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiTalk(m_talkData_sb[shu4].talkId).connect;
						if (shu4 == 1)
						{
							m_nPCData.imprison = 1;
							Singleton<NpcManager>.Instance.DeleteNpcEntity(m_nPCData);
							AddLove((int)m_talkData[index].c1, isAdd: false);
						}
						else if (shu4 == 2)
						{
							m_nPCData.alive = 2;
							Singleton<NpcManager>.Instance.DeleteNpcEntity(m_nPCData);
							OverTalk();
							return;
						}
						m_optionTran.SimplePool(2, delegate(Transform transform, int num)
						{
							if (num == 0)
							{
								transform.transform.FindChildByName("TextName").GetComponent<Text>().text = m_myTips[14];
							}
							else
							{
								transform.transform.FindChildByName("TextName").GetComponent<Text>().text = m_myTips[15];
							}
							transform.GetComponent<Button>().onClick.RemoveAllListeners();
							transform.GetComponent<Button>().onClick.AddListener(delegate
							{
								if (num == 0)
								{
									_ = shu4;
									_ = 3;
									CloseUI();
								}
								else
								{
									AddLove((int)m_talkData[num].c1, isAdd: false);
									m_nPCData.imprison = 1;
									Singleton<NpcManager>.Instance.DeleteNpcEntity(m_nPCData);
								}
							});
						});
					}
				}
			});
		});
	}

	private void GoBattleLose()
	{
		_ = Singleton<GDataManager>.Instance.playerData;
		m_talkData = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiDataList(5, 0);
		m_talkData_sb = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiDataList(6, 0);
		int shu = UnityEngine.Random.Range(0, m_talkData.Count - 1);
		m_textTip.text = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiTalk(m_talkData[shu].talkId).connect;
		switch (shu)
		{
		case 0:
			m_optionTran.SimplePool(m_talkData_sb.Count, delegate(Transform item, int index)
			{
				item.transform.FindChildByName("TextName").GetComponent<Text>().text = m_talkData_sb[index].name;
				item.GetComponent<Button>().onClick.RemoveAllListeners();
				item.GetComponent<Button>().onClick.AddListener(delegate
				{
					switch (index)
					{
					case 0:
						if (SendNpcBehaviorData(NpcBehaviorStyle.NpcBehavior_Dd, NpcBehaviorDataStyle.NpcBehaviorData_QrDm).State == 1)
						{
							AddLove((int)m_talkData[index].c1, isAdd: false);
							AddRq((int)m_talkData[index].c2, isAdd: false);
							m_textTip.text = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiTalk(m_talkData[shu].talkId).failure2;
							m_optionTran.SimplePool(1, delegate(Transform transform, int num)
							{
								transform.transform.FindChildByName("TextName").GetComponent<Text>().text = m_myTips[4];
								transform.GetComponent<Button>().onClick.RemoveAllListeners();
								transform.GetComponent<Button>().onClick.AddListener(delegate
								{
									CloseUI();
								});
							});
						}
						else
						{
							m_optionTran.SimplePool(1, delegate(Transform transform, int num)
							{
								transform.transform.FindChildByName("TextName").GetComponent<Text>().text = m_myTips_2[0];
								transform.GetComponent<Button>().onClick.RemoveAllListeners();
								transform.GetComponent<Button>().onClick.AddListener(delegate
								{
									CloseUI();
								});
								m_textTip.text = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiTalk(m_talkData[shu].talkId).Success2;
							});
						}
						break;
					case 1:
						m_textTip.text = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiTalk(m_talkData[index].talkId).connect;
						m_optionTran.SimplePool(1, delegate(Transform transform, int num)
						{
							transform.transform.FindChildByName("TextName").GetComponent<Text>().text = m_myTips_2[0];
							transform.GetComponent<Button>().onClick.RemoveAllListeners();
							transform.GetComponent<Button>().onClick.AddListener(delegate
							{
								CloseUI();
							});
						});
						break;
					case 2:
						m_textTip.text = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiTalk(m_talkData[index].talkId).connect;
						m_optionTran.SimplePool(1, delegate(Transform transform, int num)
						{
							transform.transform.FindChildByName("TextName").GetComponent<Text>().text = m_myTips_2[0];
							transform.GetComponent<Button>().onClick.RemoveAllListeners();
							transform.GetComponent<Button>().onClick.AddListener(delegate
							{
								CloseUI();
							});
						});
						break;
					case 3:
						if (SendNpcBehaviorData(NpcBehaviorStyle.NpcBehavior_Dd, NpcBehaviorDataStyle.NpcBehaviorData_XwQs).State == 1)
						{
							AddLove((int)m_talkData[index].c1, isAdd: false);
							AddRq((int)m_talkData[index].c2, isAdd: false);
							m_textTip.text = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiTalk(m_talkData[shu].talkId).failure2;
							m_optionTran.SimplePool(1, delegate(Transform transform, int num)
							{
								transform.transform.FindChildByName("TextName").GetComponent<Text>().text = m_myTips[4];
								transform.GetComponent<Button>().onClick.RemoveAllListeners();
								transform.GetComponent<Button>().onClick.AddListener(delegate
								{
									CloseUI();
								});
							});
						}
						else
						{
							m_optionTran.SimplePool(1, delegate(Transform transform, int num)
							{
								transform.transform.FindChildByName("TextName").GetComponent<Text>().text = m_myTips_2[0];
								transform.GetComponent<Button>().onClick.RemoveAllListeners();
								transform.GetComponent<Button>().onClick.AddListener(delegate
								{
									CloseUI();
								});
							});
							m_textTip.text = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiTalk(m_talkData[shu].talkId).Success2;
						}
						break;
					}
				});
			});
			break;
		case 1:
			m_optionTran.SimplePool(m_talkData_sb.Count, delegate(Transform item, int index)
			{
				item.transform.FindChildByName("TextName").GetComponent<Text>().text = m_talkData_sb[index].name;
				item.GetComponent<Button>().onClick.RemoveAllListeners();
				item.GetComponent<Button>().onClick.AddListener(delegate
				{
					switch (index)
					{
					case 0:
						if (SendNpcBehaviorData(NpcBehaviorStyle.NpcBehavior_Dd, NpcBehaviorDataStyle.NpcBehaviorData_QrDm).State == 1)
						{
							AddLove((int)m_talkData[index].c1, isAdd: false);
							AddRq((int)m_talkData[index].c2, isAdd: false);
							m_textTip.text = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiTalk(m_talkData[shu].talkId).failure2;
						}
						else
						{
							m_textTip.text = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiTalk(m_talkData[shu].talkId).Success2;
						}
						m_optionTran.SimplePool(1, delegate(Transform transform, int num)
						{
							transform.transform.FindChildByName("TextName").GetComponent<Text>().text = m_myTips[4];
							transform.GetComponent<Button>().onClick.RemoveAllListeners();
							transform.GetComponent<Button>().onClick.AddListener(delegate
							{
								CloseUI();
							});
						});
						break;
					case 1:
						m_textTip.text = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiTalk(m_talkData[index].talkId).connect;
						m_optionTran.SimplePool(1, delegate(Transform transform, int num)
						{
							transform.transform.FindChildByName("TextName").GetComponent<Text>().text = m_myTips[4];
							transform.GetComponent<Button>().onClick.RemoveAllListeners();
							transform.GetComponent<Button>().onClick.AddListener(delegate
							{
								CloseUI();
							});
						});
						break;
					case 2:
						m_textTip.text = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiTalk(m_talkData[index].talkId).connect;
						m_optionTran.SimplePool(1, delegate(Transform transform, int num)
						{
							transform.transform.FindChildByName("TextName").GetComponent<Text>().text = m_myTips_2[0];
							transform.GetComponent<Button>().onClick.RemoveAllListeners();
							transform.GetComponent<Button>().onClick.AddListener(delegate
							{
								CloseUI();
							});
						});
						break;
					case 3:
						if (SendNpcBehaviorData(NpcBehaviorStyle.NpcBehavior_Dd, NpcBehaviorDataStyle.NpcBehaviorData_XwQs).State == 1)
						{
							AddLove((int)m_talkData[index].c1, isAdd: false);
							AddRq((int)m_talkData[index].c2, isAdd: false);
							m_textTip.text = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiTalk(m_talkData[index].talkId).failure2;
						}
						else
						{
							m_textTip.text = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiTalk(m_talkData[index].talkId).Success2;
						}
						m_optionTran.SimplePool(1, delegate(Transform transform, int num)
						{
							transform.transform.FindChildByName("TextName").GetComponent<Text>().text = m_myTips_2[0];
							transform.GetComponent<Button>().onClick.RemoveAllListeners();
							transform.GetComponent<Button>().onClick.AddListener(delegate
							{
								CloseUI();
							});
						});
						break;
					}
				});
			});
			break;
		case 2:
			AddLove((int)m_talkData[shu].c1, isAdd: false);
			m_optionTran.SimplePool(1, delegate(Transform item, int index)
			{
				item.transform.FindChildByName("TextName").GetComponent<Text>().text = m_myTips[4];
				item.GetComponent<Button>().onClick.RemoveAllListeners();
				item.GetComponent<Button>().onClick.AddListener(delegate
				{
					CloseUI();
				});
			});
			break;
		case 3:
			AddLove((int)m_talkData[shu].c1, isAdd: false);
			AddRq((int)m_talkData[shu].c2, isAdd: true);
			m_optionTran.SimplePool(1, delegate(Transform item, int index)
			{
				item.transform.FindChildByName("TextName").GetComponent<Text>().text = m_myTips[4];
				item.GetComponent<Button>().onClick.RemoveAllListeners();
				item.GetComponent<Button>().onClick.AddListener(delegate
				{
					CloseUI();
				});
			});
			break;
		}
	}

	private void OverTalk()
	{
		m_optionTran.SimplePool(1, delegate(Transform item, int index)
		{
			item.transform.FindChildByName("TextName").GetComponent<Text>().text = m_myTips[4];
			item.transform.GetComponent<Button>().onClick.RemoveAllListeners();
			item.transform.GetComponent<Button>().onClick.AddListener(delegate
			{
				m_nPCData.strange = 1;
				CloseUI();
			});
		});
	}

	public void CloseUI()
	{
		bool activeSelf = base.gameObject.activeSelf;
		backDialog = new List<int>();
		touchParam = 0;
		base.gameObject.SetActive(value: false);
		if (activeSelf)
		{
			EventSystem.Fire(EventName.OnWorldTimeGo, arg1: true);
		}
		CheckTalkCache();
		ClearDialog();
	}

	private void AddLove(int num, bool isAdd)
	{
		if (num != 0)
		{
			if (!isAdd)
			{
				num *= -1;
			}
			m_nPCData.PlayerLove(num);
			ShowHgText();
		}
	}

	private void AddRq(int num, bool isAdd)
	{
		if (isAdd)
		{
			m_nPCData.friendsNum += num;
			UIManager.Instance.ShowGetItemAddToList(null, m_myTips[13] + num, 0L);
		}
		else
		{
			m_nPCData.friendsNum -= num;
			UIManager.Instance.ShowGetItemAddToList(null, m_myTips[7] + num, 0L);
		}
		if (m_nPCData.friendsNum <= 0)
		{
			m_nPCData.friendsNum = 0;
		}
	}

	private bool JingLiIsHave(PlayerData player, NpcXingWeiData data)
	{
		if (data.jlNum != 0)
		{
			if (player.SP >= data.jlNum)
			{
				player.SP -= data.jlNum;
				UIManager.Instance.ShowGetItemAddToList(null, m_myTips[6] + data.jlNum, 0L);
				EventSystem.Fire(EventName.UpDataJingLi);
				return true;
			}
			UIManager.Instance.ShowGetItemAddToList(null, m_myTips[9], 0L);
			return false;
		}
		return true;
	}

	private NpcBehaviorData SendNpcBehaviorData(NpcBehaviorStyle style, NpcBehaviorDataStyle style1)
	{
		NpcBehaviorData npcBehaviorData = new NpcBehaviorData();
		npcBehaviorData.Style = style1;
		npcBehaviorData.isNpc = false;
		NpcBehaviorData npcBehaviorData2 = MonoSingleton<NpcBehaviorBaseManager>.Instance.StartGoNpcBehavior(m_nPCData, style, npcBehaviorData);
		NpcXingWeiTalkData npcXingWeiTalk = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiTalk(npcBehaviorData2.Style);
		if (npcBehaviorData2.State == 1)
		{
			if (!string.IsNullOrEmpty(npcXingWeiTalk.Success2))
			{
				m_textTip.text = npcXingWeiTalk.Success2;
			}
		}
		else if (!string.IsNullOrEmpty(npcXingWeiTalk.failure2))
		{
			m_textTip.text = npcXingWeiTalk.failure2;
		}
		return npcBehaviorData2;
	}

	private void ShowHgText()
	{
		SetLoveText(m_nPCData);
	}

	public void SetLoveText(NPCData data)
	{
		if (m_nPCData != null && !(data.guid != m_nPCData.guid))
		{
			if (m_nPCData.IsJiaoQing(Singleton<GDataManager>.Instance.playerData, JiaoQinType.ChouDi))
			{
				m_loveShow.text = $"{data.love}(仇敌)";
			}
			else
			{
				m_loveShow.text = data.love.ToString();
			}
		}
	}

	public void SetRenQingText(int renQing)
	{
		m_renQingShow.text = renQing.ToString();
	}

	public void OnNPCRenQingUpdate(NPCData data, int delta)
	{
		if (m_nPCData != null && !(data.guid != m_nPCData.guid))
		{
			SetRenQingText(m_nPCData.renQing);
			if (delta != 0)
			{
				UIManager.Instance.ShowGetItemAddToList(null, "人情值" + ((delta > 0) ? ("+" + delta) : delta.ToString()), 0L);
			}
		}
	}

	public void SetObeyText(int obey)
	{
		m_obeyShow.transform.parent.gameObject.SetActive(m_nPCData.kidnapState == 2);
		m_obeyShow.text = obey.ToString();
	}

	public void OnNPCObeyUpdate(NPCData data, int delta)
	{
		if (m_nPCData != null && !(data.guid != m_nPCData.guid))
		{
			SetObeyText(m_nPCData.obey);
			if (delta != 0)
			{
				UIManager.Instance.ShowGetItemAddToList(null, "服从度" + ((delta > 0) ? ("+" + delta) : delta.ToString()), 0L);
			}
		}
	}

	public void SetHealthText(int health)
	{
		m_healthShow.transform.parent.gameObject.SetActive(m_nPCData.kidnapState == 2);
		m_healthShow.text = health.ToString();
	}

	public void OnNPCHealthUpdate(NPCData data, int delta)
	{
		if (m_nPCData != null && !(data.guid != m_nPCData.guid))
		{
			SetHealthText(m_nPCData.health);
			if (delta != 0)
			{
				UIManager.Instance.ShowGetItemAddToList(null, "健康度" + ((delta > 0) ? ("+" + delta) : delta.ToString()), 0L);
			}
		}
	}

	private string GetTip(string tip, bool isNpc)
	{
		if (tip.Contains("{0}"))
		{
			if (tip.Contains("{1}"))
			{
				return string.Format(tip, isNpc ? m_nPCData.name : myName, isNpc ? myName : m_nPCData.name);
			}
			return string.Format(tip, isNpc ? m_nPCData.name : myName);
		}
		return tip;
	}

	private void GetNpcItem(MyItemData itemData)
	{
		GItemData item = Singleton<GDataManager>.Instance.GetGItemDataById(itemData.itemId);
		PlayerData player = Singleton<GDataManager>.Instance.playerData;
		if (item.品质 == 0)
		{
			item.品质 = 1;
		}
		NpcXingWeiData npcXingWeiData = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiData(NpcBehaviorDataStyle.NpcBehaviorData_SqDj);
		NpcXingWeiTalkData TalkData = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiTalk(npcXingWeiData.talkId);
		if (m_nPCData.friendsNum >= item.品质)
		{
			m_optionTran.gameObject.SetActive(value: false);
			string Tip = GetTip(TalkData.connect2, isNpc: false);
			m_textTip.TypeText(Tip, 0.05f, delegate
			{
				Tip = GetTip(TalkData.Success1, isNpc: false);
				m_textTip.TypeText(Tip, 0.05f, delegate
				{
					AddRq(item.品质, isAdd: false);
					player.AddItem(itemData);
					m_nPCData.RemoveItemNew(itemData);
					GoYs();
					m_optionTran.gameObject.SetActive(value: true);
				}, m_ycTimer);
			}, m_ycTimer);
		}
		else
		{
			m_optionTran.gameObject.SetActive(value: false);
			string Tip2 = GetTip(TalkData.connect2, isNpc: false);
			m_textTip.TypeText(Tip2, 0.05f, delegate
			{
				Tip2 = GetTip(TalkData.failure1, isNpc: false);
				m_textTip.TypeText(Tip2, 0.05f, delegate
				{
					GoYs();
					m_optionTran.gameObject.SetActive(value: true);
				}, m_ycTimer);
			}, m_ycTimer);
		}
		EventSystem.Fire(EventName.OnCloseTipsWin, "UIXingLiangShow");
	}

	private void GetNpcYl(int num)
	{
		NpcXingWeiData npcXingWeiData = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiData(NpcBehaviorDataStyle.NpcBehaviorData_SqYl);
		NpcXingWeiTalkData TalkData = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiTalk(npcXingWeiData.talkId);
		PlayerData player = Singleton<GDataManager>.Instance.playerData;
		int endNum = (int)NumTool.ToFixedCeiling((float)num * 1f / 100f);
		if (m_nPCData.friendsNum >= endNum)
		{
			m_optionTran.gameObject.SetActive(value: false);
			string Tip = GetTip(TalkData.connect2, isNpc: false);
			m_textTip.TypeText(Tip, 0.05f, delegate
			{
				Tip = GetTip(TalkData.Success1, isNpc: false);
				m_textTip.TypeText(Tip, 0.05f, delegate
				{
					GoYs();
					m_optionTran.gameObject.SetActive(value: true);
					AddRq(endNum, isAdd: false);
					player.sliver += num;
					m_nPCData.money -= num;
					m_nPCData.goldCoin -= num;
				});
				UIManager.Instance.OnGetAward(1002, num);
			}, m_ycTimer);
		}
		else
		{
			m_optionTran.gameObject.SetActive(value: false);
			string Tip2 = GetTip(TalkData.connect2, isNpc: false);
			m_textTip.TypeText(Tip2, 0.05f, delegate
			{
				Tip2 = GetTip(TalkData.failure1, isNpc: false);
				m_textTip.TypeText(Tip2, 0.05f, delegate
				{
					GoYs();
					m_optionTran.gameObject.SetActive(value: true);
				});
			}, m_ycTimer);
		}
		EventSystem.Fire(EventName.OnCloseTipsWin, "UIXingLiangShow");
	}

	private void GiveNpcItem(MyItemData itemData)
	{
		GItemData item = Singleton<GDataManager>.Instance.GetGItemDataById(itemData.itemId);
		PlayerData player = Singleton<GDataManager>.Instance.playerData;
		if (item.品质 == 0)
		{
			item.品质 = 1;
		}
		NpcXingWeiData dataXt = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiData(NpcBehaviorDataStyle.NpcBehaviorData_ZsLw);
		NpcXingWeiTalkData TalkData = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiTalk(dataXt.talkId);
		m_optionTran.gameObject.SetActive(value: false);
		string Tip = GetTip(TalkData.connect, isNpc: true);
		m_textTip.TypeText(Tip, 0.05f, delegate
		{
			Tip = GetTip(TalkData.connect2, isNpc: true);
			m_textTip.TypeText(Tip, 0.05f, delegate
			{
				if (m_nPCData.like.Contains(item.喜好分类))
				{
					Tip = GetTip(TalkData.Success1, isNpc: true);
					if (TalkData.Success1.Contains("&"))
					{
						Tip = Tip.Split("&")[0];
					}
					m_textTip.TypeText(Tip, 0.05f, delegate
					{
						AddRq(item.品质 * (int)dataXt.c3, isAdd: true);
						AddLove(item.品质 * (int)dataXt.c3, isAdd: true);
						player.RemoveItemNew(itemData, itemData.count);
						m_nPCData.AddItem(itemData.itemId, itemData.count);
						GoYs();
						m_optionTran.gameObject.SetActive(value: true);
					}, m_ycTimer);
				}
				else if (m_nPCData.hate.Contains(item.喜好分类))
				{
					Tip = GetTip(TalkData.failure1, isNpc: true);
					m_textTip.TypeText(Tip, 0.05f, delegate
					{
						AddLove(item.品质, isAdd: false);
						GoYs();
						m_optionTran.gameObject.SetActive(value: true);
					}, m_ycTimer);
				}
				else
				{
					Tip = GetTip(TalkData.Success1, isNpc: true);
					if (TalkData.Success1.Contains("&"))
					{
						Tip = Tip.Split("&")[1];
					}
					m_textTip.TypeText(Tip, 0.05f, delegate
					{
						AddRq(item.品质, isAdd: true);
						AddLove(item.品质, isAdd: true);
						player.RemoveItemNew(itemData, itemData.count);
						m_nPCData.AddItem(itemData.itemId, itemData.count);
						GoYs();
						m_optionTran.gameObject.SetActive(value: true);
					}, m_ycTimer);
				}
			}, m_ycTimer);
		}, m_ycTimer);
		EventSystem.Fire(EventName.OnCloseTipsWin, "UIXingLiangShow");
	}

	private void GiveNpcYl(int num)
	{
	}

	private void RobNpcItem(MyItemData itemData)
	{
		Singleton<GDataManager>.Instance.GetGItemDataById(itemData.itemId);
		PlayerData player = Singleton<GDataManager>.Instance.playerData;
		NpcXingWeiData npcXingWeiData = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiData(NpcBehaviorDataStyle.NpcBehaviorData_QdDx);
		NpcXingWeiTalkData TalkData = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiTalk(npcXingWeiData.talkId);
		m_optionTran.gameObject.SetActive(value: false);
		string Tip = GetTip(TalkData.connect2, isNpc: false);
		m_textTip.TypeText(Tip, 0.05f, delegate
		{
			Tip = GetTip(TalkData.Success1, isNpc: false);
			AddLove((int)m_talkData[3].c1, isAdd: false);
			m_textTip.TypeText(Tip, 0.05f, delegate
			{
				Singleton<NpcManager>.Instance.GoToBattleGeDou(m_npcEntity, delegate(bool isWin)
				{
					base.gameObject.SetActive(value: true);
					if (isWin)
					{
						string tip = GetTip(TalkData.Success2, isNpc: true);
						m_textTip.TypeText(tip, 0.05f, delegate
						{
							player.AddItem(itemData);
							m_nPCData.RemoveItemNew(itemData);
							m_optionTran.gameObject.SetActive(value: true);
							GoBattleResult();
						}, m_ycTimer);
					}
					else
					{
						string tip2 = GetTip(TalkData.failure2, isNpc: true);
						m_textTip.TypeText(tip2, 0.05f, delegate
						{
							m_optionTran.gameObject.SetActive(value: true);
						}, m_ycTimer);
					}
				}, isDropGear: false);
			}, m_ycTimer);
		}, m_ycTimer);
		EventSystem.Fire(EventName.OnCloseTipsWin, "UIXingLiangShow");
	}

	private void RobNpcYl(int num)
	{
		NpcXingWeiData npcXingWeiData = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiData(NpcBehaviorDataStyle.NpcBehaviorData_QdDx);
		NpcXingWeiTalkData TalkData = MonoSingleton<NpcBehaviorBaseManager>.Instance.GetNpcXingWeiTalk(npcXingWeiData.talkId);
		PlayerData player = Singleton<GDataManager>.Instance.playerData;
		m_optionTran.gameObject.SetActive(value: false);
		string Tip = GetTip(TalkData.connect2, isNpc: false);
		m_textTip.TypeText(Tip, 0.05f, delegate
		{
			Tip = GetTip(TalkData.Success1, isNpc: false);
			AddLove((int)m_talkData[3].c1, isAdd: false);
			m_textTip.TypeText(Tip, 0.05f, delegate
			{
				Singleton<NpcManager>.Instance.GoToBattleGeDou(m_npcEntity, delegate(bool isWin)
				{
					base.gameObject.SetActive(value: true);
					if (isWin)
					{
						string tip = GetTip(TalkData.Success2, isNpc: true);
						m_textTip.TypeText(tip, 0.05f, delegate
						{
							player.sliver += num;
							m_nPCData.money -= num;
							m_nPCData.goldCoin -= num;
							UIManager.Instance.OnGetAward(1002, num);
							m_optionTran.gameObject.SetActive(value: true);
							GoBattleResult();
						}, m_ycTimer);
					}
					else
					{
						string tip2 = GetTip(TalkData.failure2, isNpc: true);
						m_textTip.TypeText(tip2, 0.05f, delegate
						{
							m_optionTran.gameObject.SetActive(value: true);
						}, m_ycTimer);
					}
				}, isDropGear: false);
			}, m_ycTimer);
		}, m_ycTimer);
		EventSystem.Fire(EventName.OnCloseTipsWin, "UIXingLiangShow");
	}

	private void Attack(NpcEntity entity, Action winCb = null, Action faiCb = null)
	{
		Singleton<NpcManager>.Instance.GoToBattleGeDou(entity, delegate(bool isWin)
		{
			base.gameObject.SetActive(value: true);
			if (isWin)
			{
				winCb?.Invoke();
			}
			else
			{
				faiCb?.Invoke();
			}
		}, isDropGear: false, GetAttackSceneId());
	}

	private int GetAttackSceneId()
	{
		if (MapManager.Instance == null)
		{
			return 0;
		}
		TileView tileView = MapManager.Instance.GetTileView(MapManager.Instance.Player.currentPoint);
		if (tileView == null)
		{
			return 0;
		}
		string customAttributeByKey = tileView.GetCustomAttributeByKey("Fightbackground");
		if (!(customAttributeByKey == string.Empty))
		{
			return int.Parse(customAttributeByKey);
		}
		return 0;
	}

	public void ShowItem()
	{
		TipWinData tipWinData = new TipWinData();
		tipWinData.WinStyle = TipWinStyle.WinStyle_XingLiang;
		tipWinData.PrefabName = "UIXingLiangShow";
		tipWinData.NpcData = m_nPCData;
		tipWinData.CansNum = 1f;
		tipWinData.CansNum_1 = 1f;
		tipWinData.filter = (object d) => (d as IStealble).CanGive();
		EventSystem.Fire(EventName.OnCommonTipsShowOther, tipWinData);
	}

	public void ShowCash()
	{
		TipWinData tipWinData = new TipWinData();
		tipWinData.WinStyle = TipWinStyle.WinStyle_XingLiang;
		tipWinData.PrefabName = "UIXingLiangShow";
		tipWinData.NpcData = m_nPCData;
		tipWinData.CansNum = 1f;
		tipWinData.CansNum_1 = 2f;
		EventSystem.Fire(EventName.OnCommonTipsShowOther, tipWinData);
	}

	public void GiveItem(Action cb_succ, Action cb_fail)
	{
		TipWinData tipWinData = new TipWinData();
		tipWinData.WinStyle = TipWinStyle.WinStyle_XingLiang;
		tipWinData.PrefabName = "UIXingLiangShow";
		tipWinData.CansNum = 2f;
		tipWinData.CansNum_1 = 1f;
		tipWinData.NpcData = m_nPCData;
		tipWinData.filter = (object d) => (d as IStealble).CanGive() && (d as IStealble).GetConfData().开放世界开放 == 1;
		tipWinData.maxSelected = 99;
		tipWinData.callback_result = delegate(bool succ)
		{
			if (!base.gameObject.activeInHierarchy)
			{
				base.gameObject.SetActive(value: true);
			}
			if (succ)
			{
				cb_succ();
			}
			else
			{
				cb_fail();
			}
		};
		CloseUI();
		EventSystem.Fire(EventName.OnCommonTipsShowOther, tipWinData);
	}

	public void RobItem(int dialogId)
	{
		robId = dialogId;
		TipWinData tipWinData = new TipWinData();
		tipWinData.WinStyle = TipWinStyle.WinStyle_XingLiang;
		tipWinData.PrefabName = "UIXingLiangShow";
		tipWinData.NpcData = m_nPCData;
		tipWinData.CansNum = 1f;
		tipWinData.CansNum_1 = 1f;
		tipWinData.backType = NpcBackType.Rob;
		tipWinData.filter = (object d) => (d as IStealble).CanGive();
		EventSystem.Fire(EventName.OnCommonTipsShowOther, tipWinData);
	}

	public void RecordItem(int dialogId)
	{
		robId = dialogId;
		TipWinData tipWinData = new TipWinData();
		tipWinData.WinStyle = TipWinStyle.WinStyle_XingLiang;
		tipWinData.PrefabName = "UIXingLiangShow";
		tipWinData.NpcData = m_nPCData;
		tipWinData.CansNum = 1f;
		tipWinData.CansNum_1 = 1f;
		tipWinData.backType = NpcBackType.Record;
		tipWinData.filter = (object d) => (d as IStealble).CanGive();
		EventSystem.Fire(EventName.OnCommonTipsShowOther, tipWinData);
	}

	public void GetRecordItem()
	{
		if (recodeItem != null)
		{
			Singleton<GDataManager>.Instance.playerData.AddItem(recodeItem);
			m_nPCData.RemoveItemNew(recodeItem);
			EventSystem.Fire(EventName.OnGetRecordItem, recodeItem, m_nPCData);
			recodeItem = null;
		}
	}

	public void ClearRecordItem()
	{
		if (recodeItem != null)
		{
			recodeItem = null;
		}
	}

	private void GetCashCB(int num)
	{
		NpcDialogLipsData npcDialogLipsData = Singleton<GDataManager>.Instance.dicNpcDialogLips[10001];
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (FunTool.MathPorb(npcDialogLipsData.mathP, npcDialogLipsData.mathN, npcDialogLipsData.battle, playerData, m_nPCData, playerData.roleAttribute, m_nPCData.roleAttribute))
		{
			playerData.sliver += num;
			m_nPCData.money -= num;
			m_nPCData.goldCoin -= num;
			UIManager.Instance.OnGetAward(1002, num);
			if (npcDialogLipsData.succDialog != 0)
			{
				ShowNpcDialog(npcDialogLipsData.succDialog);
			}
			string succParam = npcDialogLipsData.succParam;
			string succValue = npcDialogLipsData.succValue;
			object o = m_nPCData;
			object o2 = playerData;
			FunTool.ParamChange(succParam, succValue, in o, in o2);
		}
		else
		{
			if (npcDialogLipsData.failDialog != 0)
			{
				ShowNpcDialog(npcDialogLipsData.failDialog);
			}
			string failParam = npcDialogLipsData.failParam;
			string failValue = npcDialogLipsData.failValue;
			object o = m_nPCData;
			object o2 = playerData;
			FunTool.ParamChange(failParam, failValue, in o, in o2);
		}
		EventSystem.Fire(EventName.OnCloseTipsWin, "UIXingLiangShow");
	}

	private void GetItemCB(MyItemData itemData)
	{
		NpcDialogLipsData npcDialogLipsData = Singleton<GDataManager>.Instance.dicNpcDialogLips[10002];
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		int num = 0;
		num = ((itemData.addEuip == null) ? Singleton<GDataManager>.Instance.GetGItemDataById(itemData.itemId).品质 : itemData.addEuip.quality);
		if (FunTool.MathPorb(npcDialogLipsData.mathP, npcDialogLipsData.mathN, npcDialogLipsData.battle, playerData, m_nPCData, playerData.roleAttribute, m_nPCData.roleAttribute))
		{
			string[] array = npcDialogLipsData.tsParam.Split(",");
			AddLove(int.Parse(array[num - 1]), isAdd: false);
			playerData.AddItem(itemData);
			m_nPCData.RemoveItemNew(itemData);
			if (npcDialogLipsData.succDialog != 0)
			{
				ShowNpcDialog(npcDialogLipsData.succDialog);
			}
			string succParam = npcDialogLipsData.succParam;
			string succValue = npcDialogLipsData.succValue;
			object o = m_nPCData;
			object o2 = playerData;
			FunTool.ParamChange(succParam, succValue, in o, in o2);
		}
		else
		{
			if (npcDialogLipsData.failDialog != 0)
			{
				ShowNpcDialog(npcDialogLipsData.failDialog);
			}
			string failParam = npcDialogLipsData.failParam;
			string failValue = npcDialogLipsData.failValue;
			object o = m_nPCData;
			object o2 = playerData;
			FunTool.ParamChange(failParam, failValue, in o, in o2);
		}
		EventSystem.Fire(EventName.OnCloseTipsWin, "UIXingLiangShow");
	}

	private void GiveItemCB(List<IStealble> items, NPCData npcData)
	{
		base.gameObject.SetActive(value: true);
		NpcDialogLipsData npcDialogLipsData = Singleton<GDataManager>.Instance.dicNpcDialogLips[10003];
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (FunTool.MathPorb(npcDialogLipsData.mathP, npcDialogLipsData.mathN, npcDialogLipsData.battle, playerData, m_nPCData, playerData.roleAttribute, m_nPCData.roleAttribute))
		{
			int loveAddByGift = FunTool.GetLoveAddByGift(items, npcData);
			bool flag = false;
			foreach (IStealble item in items)
			{
				if (npcData.IsHateItem(item))
				{
					flag = true;
					continue;
				}
				int tempCount = item.tempCount;
				playerData.RemoveItemNew(item, tempCount);
			}
			if (flag)
			{
				UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("NPCGift_HasHate"), 0L);
			}
			AddLove(loveAddByGift, isAdd: true);
			if (npcDialogLipsData.succDialog != 0)
			{
				ShowNpcDialog(npcDialogLipsData.succDialog);
			}
			string succParam = npcDialogLipsData.succParam;
			string succValue = npcDialogLipsData.succValue;
			object o = m_nPCData;
			object o2 = playerData;
			FunTool.ParamChange(succParam, succValue, in o, in o2);
		}
		else
		{
			if (npcDialogLipsData.failDialog != 0)
			{
				ShowNpcDialog(npcDialogLipsData.failDialog);
			}
			string failParam = npcDialogLipsData.failParam;
			string failValue = npcDialogLipsData.failValue;
			object o = m_nPCData;
			object o2 = playerData;
			FunTool.ParamChange(failParam, failValue, in o, in o2);
		}
		EventSystem.Fire(EventName.OnCloseTipsWin, "UIXingLiangShow");
	}

	private void RobItemCB(MyItemData itemData, NPCData npcData)
	{
		NpcDialogLipsData npcDialogLipsData = Singleton<GDataManager>.Instance.dicNpcDialogLips[robId];
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (FunTool.MathPorb(npcDialogLipsData.mathP, npcDialogLipsData.mathN, npcDialogLipsData.battle, playerData, m_nPCData, playerData.roleAttribute, m_nPCData.roleAttribute))
		{
			playerData.AddItem(itemData);
			m_nPCData.RemoveItemNew(itemData);
			if (npcDialogLipsData.succDialog != 0)
			{
				ShowNpcDialog(npcDialogLipsData.succDialog);
			}
			string succParam = npcDialogLipsData.succParam;
			string succValue = npcDialogLipsData.succValue;
			object o = m_nPCData;
			object o2 = playerData;
			FunTool.ParamChange(succParam, succValue, in o, in o2);
		}
		else
		{
			if (npcDialogLipsData.failDialog != 0)
			{
				ShowNpcDialog(npcDialogLipsData.failDialog);
			}
			string failParam = npcDialogLipsData.failParam;
			string failValue = npcDialogLipsData.failValue;
			object o = m_nPCData;
			object o2 = playerData;
			FunTool.ParamChange(failParam, failValue, in o, in o2);
		}
		EventSystem.Fire(EventName.OnCloseTipsWin, "UIXingLiangShow");
	}

	private void RecordItemCB(MyItemData itemData)
	{
		NpcDialogLipsData npcDialogLipsData = Singleton<GDataManager>.Instance.dicNpcDialogLips[robId];
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (FunTool.MathPorb(npcDialogLipsData.mathP, npcDialogLipsData.mathN, npcDialogLipsData.battle, playerData, m_nPCData, playerData.roleAttribute, m_nPCData.roleAttribute))
		{
			recodeItem = itemData;
			if (npcDialogLipsData.succDialog != 0)
			{
				ShowNpcDialog(npcDialogLipsData.succDialog);
			}
			string succParam = npcDialogLipsData.succParam;
			string succValue = npcDialogLipsData.succValue;
			object o = m_nPCData;
			object o2 = playerData;
			FunTool.ParamChange(succParam, succValue, in o, in o2);
		}
		else
		{
			if (npcDialogLipsData.failDialog != 0)
			{
				ShowNpcDialog(npcDialogLipsData.failDialog);
			}
			string failParam = npcDialogLipsData.failParam;
			string failValue = npcDialogLipsData.failValue;
			object o = m_nPCData;
			object o2 = playerData;
			FunTool.ParamChange(failParam, failValue, in o, in o2);
		}
		EventSystem.Fire(EventName.OnCloseTipsWin, "UIXingLiangShow");
	}

	public void Attack()
	{
		Attack(m_npcEntity, delegate
		{
			CustomData(curLips.succeedDialog, curLips.succeedLips.Split(","), curLips.succeedFun.Split(","));
		}, delegate
		{
			CustomData(curLips.failDialog, curLips.failLips.Split(","), curLips.failFun.Split(","));
		});
	}

	public void TakeBack()
	{
	}

	public void TakeAll()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		Singleton<PlayerDataManager>.Instance.TakeNPCAllItems(m_nPCData);
		m_nPCData.itemList = new Dictionary<int, int>();
		m_nPCData.listMyEuipData = new List<MyEuipData>();
		playerData.sliver += m_nPCData.goldCoin;
		UIManager.Instance.OnGetAward(1002, m_nPCData.goldCoin);
		m_nPCData.RemoveAllItems();
		m_nPCData.goldCoin = 0;
		CloseUI();
	}

	public void TakeAllAndKill()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		Singleton<PlayerDataManager>.Instance.TakeNPCAllItems(m_nPCData);
		playerData.sliver += m_nPCData.goldCoin;
		UIManager.Instance.OnGetAward(1002, m_nPCData.goldCoin);
		m_nPCData.itemList = new Dictionary<int, int>();
		m_nPCData.listMyEuipData = new List<MyEuipData>();
		m_nPCData.goldCoin = 0;
		m_npcEntity.StopMove();
		m_nPCData.dialogName = string.Empty;
		m_npcEntity.SetDialog(isShow: false);
		m_nPCData.Kill();
	}

	public void TakeAllAndKillCloseUI()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		Singleton<PlayerDataManager>.Instance.TakeNPCAllItems(m_nPCData);
		playerData.sliver += m_nPCData.goldCoin;
		UIManager.Instance.OnGetAward(1002, m_nPCData.goldCoin);
		m_nPCData.itemList = new Dictionary<int, int>();
		m_nPCData.goldCoin = 0;
		m_npcEntity.StopMove();
		m_nPCData.dialogName = string.Empty;
		m_npcEntity.SetDialog(isShow: false);
		m_nPCData.Kill();
		CloseUI();
	}

	public void Friend()
	{
		AddLove(10, isAdd: true);
		CustomData(curLips.succeedDialog, curLips.succeedLips.Split(","), curLips.succeedFun.Split(","));
	}

	public void NoFriend()
	{
		AddLove(10, isAdd: false);
		CustomData(curLips.failDialog, curLips.failLips.Split(","), curLips.failFun.Split(","));
	}

	public void Find()
	{
		UIManager.Instance.ShowUI<UIFaction>().find.OnInit(delegate(string tips)
		{
			m_textTip.TypeText(tips);
		});
	}

	public void Eat()
	{
		if (Singleton<PlayerDataManager>.Instance.ChangeCurrency(CurrencyStyle.CurrencyStyle_Sliver, -10L))
		{
			Singleton<PlayerDataManager>.Instance.AddTiLi(5);
			CustomData(curLips.succeedDialog, curLips.succeedLips.Split(","), curLips.succeedFun.Split(","));
		}
		else
		{
			LipsData lipsData = Singleton<GDataManager>.Instance.dicLipsData[14];
			CustomData(lipsData.initDialog, lipsData.initLips.Split(","), lipsData.initFun.Split(","));
		}
	}

	public void Hotel()
	{
		if (Singleton<PlayerDataManager>.Instance.ChangeCurrency(CurrencyStyle.CurrencyStyle_Sliver, -10L))
		{
			CustomData(curLips.failDialog, curLips.failLips.Split(","), curLips.failFun.Split(","));
			return;
		}
		LipsData lipsData = Singleton<GDataManager>.Instance.dicLipsData[14];
		CustomData(lipsData.initDialog, lipsData.initLips.Split(","), lipsData.initFun.Split(","));
	}

	public void Sleep()
	{
		UIManager.Instance.GetUI<UIWorldTime>().OnMeditation(null);
		CloseUI();
	}

	public void SleepDawn()
	{
		CloseUI();
		int accel = ((WorldTime.GetTime(TimeUnit.S) < 4) ? (4 - WorldTime.GetTime(TimeUnit.S)) : (12 - WorldTime.GetTime(TimeUnit.S) + 4));
		WorldTime.TimeAccel(accel, AccelType.Sleep, isInteger: true, delegate
		{
			Singleton<PlayerDataManager>.Instance.AddTiliAtTime(accel);
		});
	}

	public void GoQPJG()
	{
		m_npcEntity.MoveTo(12014, new Point(0, 3));
		CloseUI();
	}

	public void PlaySound(string soundName)
	{
		EventSystem.Fire(EventName.PlaySound, soundName);
	}

	public void GetWuXue(int lipsId)
	{
		NpcDialogLipsData npcDialogLipsData = Singleton<GDataManager>.Instance.dicNpcDialogLips[lipsId];
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (m_nPCData.m_allSkillList != null && m_nPCData.m_allSkillList.Count > 0)
		{
			GetWuXueByNpcSelf();
			string succParam = npcDialogLipsData.succParam;
			string succValue = npcDialogLipsData.succValue;
			object o = m_nPCData;
			object o2 = playerData;
			FunTool.ParamChange(succParam, succValue, in o, in o2);
			if (npcDialogLipsData.succDialog != 0)
			{
				ShowNpcDialog(npcDialogLipsData.succDialog);
			}
			npcDialogLipsData.ShowSuccTips(m_nPCData);
		}
		else
		{
			string failParam = npcDialogLipsData.failParam;
			string failValue = npcDialogLipsData.failValue;
			object o = m_nPCData;
			object o2 = playerData;
			FunTool.ParamChange(failParam, failValue, in o, in o2);
			if (npcDialogLipsData.failDialog != 0)
			{
				ShowNpcDialog(npcDialogLipsData.failDialog);
			}
			npcDialogLipsData.ShowFailTips(m_nPCData);
		}
	}

	public void StealWuXue(int lipsId)
	{
		NpcDialogLipsData npcDialogLipsData = Singleton<GDataManager>.Instance.dicNpcDialogLips[lipsId];
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (m_nPCData.m_allSkillList != null && m_nPCData.m_allSkillList.Count > 0)
		{
			GetWuXueByNpcSelf();
			string succParam = npcDialogLipsData.succParam;
			string succValue = npcDialogLipsData.succValue;
			object o = m_nPCData;
			object o2 = playerData;
			FunTool.ParamChange(succParam, succValue, in o, in o2);
			if (npcDialogLipsData.succDialog != 0)
			{
				ShowNpcDialog(npcDialogLipsData.succDialog);
			}
			npcDialogLipsData.ShowSuccTips(m_nPCData);
			EventSystem.Fire(EventName.OnStealWuXueOrJiYiSuccess, m_nPCData);
		}
		else
		{
			string failParam = npcDialogLipsData.failParam;
			string failValue = npcDialogLipsData.failValue;
			object o = m_nPCData;
			object o2 = playerData;
			FunTool.ParamChange(failParam, failValue, in o, in o2);
			if (npcDialogLipsData.failDialog != 0)
			{
				ShowNpcDialog(npcDialogLipsData.failDialog);
			}
			npcDialogLipsData.ShowFailTips(m_nPCData);
		}
	}

	private void GetWuXueByNpcSelf()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.m_allSkillList == null)
		{
			playerData.m_allSkillList = new Dictionary<int, List<string>>();
		}
		Dictionary<int, List<string>> skillItem = m_nPCData.GetSkillItem();
		if (skillItem == null)
		{
			return;
		}
		List<string> list = new List<string>();
		using Dictionary<int, List<string>>.Enumerator enumerator = skillItem.GetEnumerator();
		if (enumerator.MoveNext())
		{
			KeyValuePair<int, List<string>> current = enumerator.Current;
			if (playerData.m_allSkillList.ContainsKey(current.Key))
			{
				playerData.m_allSkillList[current.Key] = playerData.m_allSkillList[current.Key].GetElementList(current.Value);
				list = playerData.m_allSkillList[current.Key].GetElementaNolikeList(current.Value);
			}
			else
			{
				playerData.m_allSkillList[current.Key] = current.Value;
				list.AddRange(current.Value);
			}
			if (list.Count > 0)
			{
				Singleton<PlayerDataManager>.Instance.LearnWuxueZhaoshiList(list);
				GamePlaySingleton<RedPointManager>.Instance.UpdateShowRed(ERedPointID.MainTopRight);
			}
			Dictionary<int, BattleWuxueToSkillData> dicBattleWuxueToSkillData = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
			if (dicBattleWuxueToSkillData.ContainsKey(current.Key))
			{
				UIManager.Instance.ShowGetItemAddToList(null, GetTip("你掌握了《" + dicBattleWuxueToSkillData[current.Key].name + "》的部分精要……", isNpc: true), 0L);
			}
		}
	}

	public void GetJiYi(int lipsId)
	{
		NpcDialogLipsData npcDialogLipsData = Singleton<GDataManager>.Instance.dicNpcDialogLips[lipsId];
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		object o;
		object o2;
		if (m_nPCData.itemList.Count > 0)
		{
			foreach (KeyValuePair<int, int> item in m_nPCData.itemList)
			{
				foreach (KeyValuePair<int, GItemData> item2 in Singleton<GDataManager>.Instance.dicGItemData4)
				{
					if (item.Key == item2.Key)
					{
						m_nPCData.RemoveItem(item.Key, 1);
						playerData.AddItem(item.Key, 1L);
						string succParam = npcDialogLipsData.succParam;
						string succValue = npcDialogLipsData.succValue;
						o = m_nPCData;
						o2 = playerData;
						FunTool.ParamChange(succParam, succValue, in o, in o2);
						if (npcDialogLipsData.succDialog != 0)
						{
							ShowNpcDialog(npcDialogLipsData.succDialog);
						}
						npcDialogLipsData.ShowSuccTips(m_nPCData);
						return;
					}
				}
			}
		}
		string failParam = npcDialogLipsData.failParam;
		string failValue = npcDialogLipsData.failValue;
		o = m_nPCData;
		o2 = playerData;
		FunTool.ParamChange(failParam, failValue, in o, in o2);
		if (npcDialogLipsData.failDialog != 0)
		{
			ShowNpcDialog(npcDialogLipsData.failDialog);
		}
		npcDialogLipsData.ShowFailTips(m_nPCData);
	}

	public void StealJiYi(int lipsId)
	{
		NpcDialogLipsData npcDialogLipsData = Singleton<GDataManager>.Instance.dicNpcDialogLips[lipsId];
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		object o;
		object o2;
		if (m_nPCData.itemList.Count > 0)
		{
			foreach (KeyValuePair<int, int> item in m_nPCData.itemList)
			{
				foreach (KeyValuePair<int, GItemData> item2 in Singleton<GDataManager>.Instance.dicGItemData4)
				{
					if (item.Key == item2.Key)
					{
						playerData.AddItem(item.Key, 1L);
						string succParam = npcDialogLipsData.succParam;
						string succValue = npcDialogLipsData.succValue;
						o = m_nPCData;
						o2 = playerData;
						FunTool.ParamChange(succParam, succValue, in o, in o2);
						if (npcDialogLipsData.succDialog != 0)
						{
							ShowNpcDialog(npcDialogLipsData.succDialog);
						}
						npcDialogLipsData.ShowSuccTips(m_nPCData);
						EventSystem.Fire(EventName.OnStealWuXueOrJiYiSuccess, m_nPCData);
						return;
					}
				}
			}
		}
		string failParam = npcDialogLipsData.failParam;
		string failValue = npcDialogLipsData.failValue;
		o = m_nPCData;
		o2 = playerData;
		FunTool.ParamChange(failParam, failValue, in o, in o2);
		if (npcDialogLipsData.failDialog != 0)
		{
			ShowNpcDialog(npcDialogLipsData.failDialog);
		}
		npcDialogLipsData.ShowFailTips(m_nPCData);
	}

	public void CutTo(string content)
	{
		base.transform.Find("Talk").gameObject.SetActive(value: false);
		base.transform.Find("ScrollViewOption").gameObject.SetActive(value: false);
		base.transform.Find("Transition").gameObject.SetActive(value: true);
		string newValue = Singleton<GDataManager>.Instance.playerData.GetName();
		string newValue2 = m_nPCData.name;
		if (content.Contains("p"))
		{
			content = content.Replace("p", newValue);
		}
		if (content.Contains("n"))
		{
			content = content.Replace("n", newValue2);
		}
		base.transform.Find("Transition/Content").GetComponent<Text>().text = content;
		cutDoing = true;
	}

	public void CutToEnd()
	{
		cutDoing = false;
		if (cutDialog == 0)
		{
			CloseUI();
		}
		else
		{
			ShowNpcDialog(cutDialog);
		}
	}

	public void GetEquip()
	{
		if (m_nPCData.listEquip != null && m_nPCData.listEquip.Count > 0)
		{
			List<MyEuipData> list = new List<MyEuipData>();
			foreach (KeyValuePair<int, MyEuipData> item in m_nPCData.listEquip)
			{
				list.Add(item.Value);
			}
			Singleton<NpcManager>.Instance.AddEuipItemByNpc(list, null, null, showTip: true, useTipGetAward: true);
			m_nPCData.listEquip = new Dictionary<int, MyEuipData>();
		}
		else
		{
			UIManager.Instance.ShowGetItemAddToList(null, exp["noEquip"].txt, 0L);
		}
	}

	public void UseItemCount(int id)
	{
		Singleton<GDataManager>.Instance.playerData.RemoveItemNew(new MyItemData
		{
			itemId = id
		});
	}

	public void UseItemNum(int id)
	{
		MyItemData myItemData = Singleton<GDataManager>.Instance.playerData.listMyItemData.Find((MyItemData i) => i.itemId == id);
		if (myItemData != null && myItemData.number > 0)
		{
			myItemData.number--;
			if (myItemData.number == 0L)
			{
				UseItemCount(id);
				UIManager.Instance.ShowGetItemAddToList(null, exp["noItemNum"].txt, 0L);
			}
			else
			{
				UIManager.Instance.ShowGetItemAddToList(null, string.Format(exp["useItemNum"].txt, myItemData.number), 0L);
			}
		}
		else
		{
			UseItemCount(id);
			UIManager.Instance.ShowGetItemAddToList(null, exp["noItemNum"].txt, 0L);
		}
	}

	public void AddItemNum(int id)
	{
		MyItemData myItemData = Singleton<GDataManager>.Instance.playerData.listMyItemData.Find((MyItemData i) => i.itemId == id);
		if (myItemData != null)
		{
			myItemData.number++;
		}
	}

	public void ReturnBack()
	{
		if (backDialog.Count < 2)
		{
			CloseUI();
			return;
		}
		int dialogID = backDialog[backDialog.Count - 2];
		backDialog.RemoveAt(backDialog.Count - 1);
		if (m_nPCData.IsSjNpcFromTouch && m_nPCData.GetJiaoQing(Singleton<GDataManager>.Instance.playerData) == null)
		{
			ShowNpcDialog(dialogID, isBackDialog: false, m_nPCData.GetSjNpcFromTouchDialog());
		}
		else
		{
			ShowNpcDialog(dialogID, isBackDialog: false);
		}
	}

	public void ExitGame()
	{
		Singleton<GDataManager>.Instance.ExitGame();
	}

	public void OtherP(int lipsId)
	{
		NpcDialogLipsData npcDialogLipsData = Singleton<GDataManager>.Instance.dicNpcDialogLips[lipsId];
		if (m_nPCData.dialogActionNcpID == 0)
		{
			return;
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		NPCData npcData = FunTool.GetNpcData(m_nPCData.dialogActionNcpID);
		if (FunTool.MathPorb(npcDialogLipsData.mathP, npcDialogLipsData.mathN, npcDialogLipsData.battle, playerData, npcData, playerData.roleAttribute, npcData.roleAttribute))
		{
			if (!string.IsNullOrEmpty(npcDialogLipsData.fun))
			{
				string[] array = npcDialogLipsData.fun.Split(",");
				foreach (string text in array)
				{
					if (text.Contains("Life"))
					{
						Life(text.Substring(4), npcData, m_nPCData);
					}
					else if (text.Contains("Battle"))
					{
						Battle(npcDialogLipsData.succAttackDialog, npcDialogLipsData.failAttackDialog, npcData);
					}
				}
			}
			string succParam = npcDialogLipsData.succParam;
			string succValue = npcDialogLipsData.succValue;
			object o = npcData;
			object o2 = playerData;
			FunTool.ParamChange(succParam, succValue, in o, in o2);
			npcDialogLipsData.ShowSuccTips(m_nPCData);
		}
		else
		{
			string failParam = npcDialogLipsData.failParam;
			string failValue = npcDialogLipsData.failValue;
			object o = npcData;
			object o2 = playerData;
			FunTool.ParamChange(failParam, failValue, in o, in o2);
			npcDialogLipsData.ShowFailTips(m_nPCData);
		}
		m_nPCData.entity?.SetDialog(isShow: false);
		npcData.entity?.SetDialog(isShow: false);
	}

	public void OtherN(int lipsId)
	{
		NpcDialogLipsData npcDialogLipsData = Singleton<GDataManager>.Instance.dicNpcDialogLips[lipsId];
		if (m_nPCData.dialogActionNcpID != 0)
		{
			NPCData npcData = FunTool.GetNpcData(m_nPCData.dialogActionNcpID);
			if (FunTool.MathPorb(npcDialogLipsData.mathP, npcDialogLipsData.mathN, npcDialogLipsData.battle, m_nPCData, npcData, m_nPCData.roleAttribute, npcData.roleAttribute))
			{
				string succParam = npcDialogLipsData.succParam;
				string succValue = npcDialogLipsData.succValue;
				object o = m_nPCData;
				object o2 = npcData;
				FunTool.ParamChange(succParam, succValue, in o, in o2);
				npcDialogLipsData.ShowSuccTips(m_nPCData);
			}
			else
			{
				string failParam = npcDialogLipsData.failParam;
				string failValue = npcDialogLipsData.failValue;
				object o = m_nPCData;
				object o2 = npcData;
				FunTool.ParamChange(failParam, failValue, in o, in o2);
				npcDialogLipsData.ShowFailTips(m_nPCData);
			}
			m_nPCData.entity?.SetDialog(isShow: false);
			npcData.entity?.SetDialog(isShow: false);
		}
	}

	public void Life(string life, NPCData npcData, NPCData npcData2)
	{
		npcData.AddLife(FunTool.ConvertText(life, npcData, npcData2));
	}

	public void ClearDialog()
	{
		if (m_nPCData != null)
		{
			if (m_nPCData.dialogActionID != 0)
			{
				m_nPCData.dialogActionID = 0;
			}
			if (m_nPCData.dialogActionNcpID != 0)
			{
				NPCData npcData = FunTool.GetNpcData(m_nPCData.dialogActionNcpID);
				npcData.dialogActionID = 0;
				npcData.dialogActionNcpID = 0;
				m_nPCData.dialogActionNcpID = 0;
			}
		}
	}

	private void UpdateBuffer()
	{
		base.transform.FindChildByName("BufferParent").DestroyAllChild();
		if (m_nPCData.mapBufferList != null && m_nPCData.mapBufferList.Count > 0)
		{
			MonoSingleton<ResManager>.Instance.InstantiateObjByName(base.transform.FindChildByName("BufferParent"), "MapBufferWin").GetComponent<UIMapBufferWin>().SetUIData(1, m_nPCData);
		}
	}

	public void CaptorsBribe(int goldCoin)
	{
		CloseUI();
		Singleton<PlayerDataManager>.Instance.AddRoleJq(-goldCoin);
		GamePlaySingleton<CaptorsManager>.Instance.RestPlayerArrestNum();
		if (m_npcEntity != null)
		{
			m_npcEntity.ContinueGoOnPatrolPath();
		}
	}

	public void BeImprisoned()
	{
		CloseUI();
		GamePlaySingleton<PrisonManager>.Instance.PlayerImprison(MapManager.Instance.GetCurrMapId());
	}

	private void CaptorsBattle(int win, int fail)
	{
		if (m_npcEntity.targetCaptorsData != null)
		{
			hasBattleEndDialog = true;
			exitTeamData = Singleton<CharacteristicsManager>.Instance.AccordingToCharacteristicsNpcExitTeamProbability();
			base.gameObject.SetActive(value: false);
			ExitTeam();
		}
	}

	public void ExitTeam()
	{
		if (exitTeamData.Count > 0)
		{
			m_nPCData = exitTeamData.Dequeue();
			base.gameObject.SetActive(value: true);
			UpdateNpcAvatar(m_nPCData);
			ShowNpcDialog((exitTeamData.Count == 1) ? 422 : 421);
			return;
		}
		GamePlaySingleton<CaptorsManager>.Instance.BattleCaptors(m_npcEntity.targetCaptorsData, delegate(bool isWin)
		{
			hasBattleEndDialog = false;
			if (isWin)
			{
				m_nPCData = m_npcEntity.targetCaptorsData.npcData;
				base.gameObject.SetActive(value: true);
				ShowNpcDialog(304);
			}
			else
			{
				BeImprisoned();
			}
		});
	}

	public void KillCaptors()
	{
		if (m_npcEntity.targetCaptorsData != null)
		{
			GamePlaySingleton<CaptorsManager>.Instance.KillCaptors(m_npcEntity.targetCaptorsData);
			CloseUI();
		}
	}

	public void LetCaptorsGo()
	{
		if (m_npcEntity.targetCaptorsData == null)
		{
			return;
		}
		CloseUI();
		m_npcEntity.targetCaptorsData.isCatch = false;
		if (m_npcEntity != null)
		{
			m_npcEntity.StopMove();
			List<Point> list = GoOnPatrolConfigController.GetCaptorsGoOnPatrolPoint(m_npcEntity.targetCaptorsData.goOnPatrolID).Values.ToList();
			m_npcEntity.MoveTo(MapManager.Instance.GetCurrMapId(), list[0], NpcMoveType.Walk, delegate
			{
				Singleton<CaptorsEntityGenerator>.Instance.DeleteCaptorEntity(m_npcEntity.targetCaptorsData.guid);
			});
		}
	}

	public void StartRunPath()
	{
		CloseUI();
		if (m_npcEntity != null)
		{
			m_npcEntity.ContinueGoOnPatrolPath();
		}
	}

	public void ListenToMusic(int num)
	{
		CloseUI();
		GamePlaySingleton<BrothelManager>.Instance.ListenToMusic(num);
	}

	public void ReturnTopDialog()
	{
		if (backDialog.Count != 0)
		{
			int dialogID = backDialog[0];
			backDialog.Clear();
			ShowNpcDialog(dialogID);
		}
	}

	private void TakeBath(string content)
	{
		string content2 = (string.IsNullOrEmpty(content) ? string.Empty : content);
		UIManager.Instance.CutTo(content2, delegate
		{
			Singleton<NpcManager>.Instance.DeleteNpcEntity(m_nPCData);
			MapManager.Instance.Player.SetRendererEnable(isShow: false);
			GamePlaySingleton<BrothelManager>.Instance.SetNpcFollowState(follow: false);
			ActionDialogDancingGir(411);
		});
	}

	public void BuyBackOneIsFreedom()
	{
		NPCData npcData = GamePlaySingleton<BrothelManager>.Instance.UpdateGeishaToNpc(m_nPCData);
		Singleton<NpcDataManager>.Instance.AddNpcData(npcData);
		GamePlaySingleton<BrothelManager>.Instance.RemoveOldGeishaCopyToNewGeisha();
		Singleton<PlayerDataManager>.Instance.PlayerTeamChange(m_nPCData.id, inTeam: true, m_nPCData);
		CloseUI();
	}

	private void GoOnDance()
	{
		CloseUI();
	}

	public void InitBrothelRoom(string point)
	{
		brothelPoint = point;
		m_nPCData = null;
		base.gameObject.SetActive(value: true);
		curLips = Singleton<GDataManager>.Instance.dicLipsData[19];
		CustomData(curLips.initDialog, curLips.initLips.Split(","), curLips.initFun.Split(","));
	}

	public void EnterRoom()
	{
		BrothelData curBrothelData = GamePlaySingleton<BrothelManager>.Instance.GetCurrentBrothelData();
		if (curBrothelData != null)
		{
			if (curBrothelData.IsBuyTickets)
			{
				CloseUI();
				List<int> list = brothelPoint.ToIntList('_');
				GameManager.Instance.GoToMapPos(list[0], list[1], list[2], delegate
				{
					curBrothelData.IsBuyTickets = false;
				}, showLoadingView: true);
			}
			else
			{
				CloseUI();
				UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("EnterBrothelRoom"), 0L);
			}
		}
		else
		{
			Debug.LogError("青楼数据为空");
			CloseUI();
		}
	}

	private void ShowLipsSkillTragerNpc()
	{
		string text = "0";
		bool flag = false;
		foreach (KeyValuePair<int, long> item in Singleton<GDataManager>.Instance.playerData.SkillerNetwork)
		{
			if (Singleton<GDataManager>.Instance.dicSkillTaskData.ContainsKey(item.Key) && Singleton<GDataManager>.Instance.dicSkillTaskData[item.Key].type == 2)
			{
				flag = true;
			}
		}
		if (flag)
		{
			if (Singleton<GDataManager>.Instance.dicBetShopTalkData.ContainsKey(8006))
			{
				text = Singleton<GDataManager>.Instance.dicBetShopTalkData[8006].Tip;
			}
		}
		else if (Singleton<GDataManager>.Instance.dicBetShopTalkData.ContainsKey(8004))
		{
			text = Singleton<GDataManager>.Instance.dicBetShopTalkData[8004].Tip;
		}
		m_optionTran.SimplePool(0, null);
		m_textTip.TypeText(text, 0.05f, delegate
		{
			List<int> lips = new List<int>();
			lips.Add(8106);
			lips.Add(8009);
			m_optionTran.SimplePool(lips.Count, delegate(Transform item, int index)
			{
				SetLipsData(item, lips[index]);
			});
			m_optionTran.gameObject.SetActive(value: true);
		});
	}

	private void ShowLipsZhuiSha()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		m_optionTran.SimplePool(0, null);
		string text = "0";
		if (Singleton<GDataManager>.Instance.dicBetShopTalkData.ContainsKey(8002))
		{
			text = Singleton<GDataManager>.Instance.dicBetShopTalkData[8002].Tip;
		}
		using (Dictionary<int, long>.Enumerator enumerator = playerData.SkillerNetwork.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				KeyValuePair<int, long> current = enumerator.Current;
				if (Singleton<GDataManager>.Instance.dicSkillTaskData.ContainsKey(current.Key))
				{
					List<int> list = Singleton<GDataManager>.Instance.dicSkillTaskData[current.Key].battleId.ToIntList_2();
					if (list.Count >= 10)
					{
						battleId = list[playerData.attribute - 1];
					}
				}
			}
		}
		m_textTip.TypeText(text, 0.05f, delegate
		{
			List<int> lips = new List<int>();
			lips.Add(8105);
			m_optionTran.SimplePool(lips.Count, delegate(Transform item, int index)
			{
				SetLipsData(item, lips[index]);
			});
			m_optionTran.gameObject.SetActive(value: true);
		});
		playerData.SkillerNetworkZhuiSha = 0;
		playerData.SkillerNetwork.Clear();
		playerData.skillerNetworkTaslValue = 1;
	}

	private void ShowLips(BetShopConfigData configData, bool talksShow = true)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.IsInSkillerNetwork > 0 && configData.lipsId.Contains("8001"))
		{
			m_SkillUI.SetUIData(isShow: true);
		}
		myBetShopConfigData = configData;
		Dictionary<int, BetShopTalkData> dicBetShopTalkData = Singleton<GDataManager>.Instance.dicBetShopTalkData;
		List<int> lips = configData.lipsId.ToIntList_2();
		string text = string.Empty;
		if (dicBetShopTalkData.ContainsKey(configData.talkId))
		{
			text = dicBetShopTalkData[configData.talkId].Tip;
		}
		seartTalkId = configData.talkId;
		if (playerData.SeartTalkIdList.Contains(seartTalkId) && dicBetShopTalkData.ContainsKey(configData.talkId + 3))
		{
			text = dicBetShopTalkData[configData.talkId + 3].Tip;
		}
		m_optionTran.gameObject.SetActive(value: false);
		if (talksShow)
		{
			m_textTip.TypeText(text, 0.05f, delegate
			{
				m_optionTran.SimplePool(lips.Count, delegate(Transform item, int index)
				{
					SetLipsData(item, lips[index]);
				});
				m_optionTran.gameObject.SetActive(value: true);
			});
		}
		else
		{
			m_optionTran.SimplePool(lips.Count, delegate(Transform item, int index)
			{
				SetLipsData(item, lips[index]);
			});
			m_optionTran.gameObject.SetActive(value: true);
		}
	}

	private void SetLipsData(Transform item, int lipId)
	{
		PlayerData player = Singleton<GDataManager>.Instance.playerData;
		Dictionary<int, BetShopLipsData> dicBetShopLipsData = Singleton<GDataManager>.Instance.dicBetShopLipsData;
		if (!dicBetShopLipsData.ContainsKey(lipId))
		{
			return;
		}
		BetShopLipsData lipsData = dicBetShopLipsData[lipId];
		item.transform.FindChildByName("TextName").GetComponent<Text>().text = lipsData.Name;
		item.transform.FindChildByName("TextName").GetComponent<Text>().color = new Color32(0, 0, 0, byte.MaxValue);
		nowQianZhiType = 0;
		nowQianZhiNum = 0;
		if (StringTool.IsNoNullOrEmptyOrZero(lipsData.showConditions))
		{
			List<int> list = lipsData.showConditions.ToIntList_2();
			if (list.Count >= 2)
			{
				if (list[0] == 1)
				{
					if (player.IsInSkillerNetwork > 0)
					{
						if (list[1] != player.skillerNetworkTaslValue)
						{
							item.gameObject.SetActive(value: false);
							return;
						}
					}
					else if (list[1] != 0)
					{
						item.gameObject.SetActive(value: false);
						return;
					}
				}
				else if (list[0] == 2)
				{
					if (player.sect == list[1])
					{
						item.gameObject.SetActive(value: false);
						return;
					}
					seartId = list[1];
				}
				else if (list[0] == 3)
				{
					if (player.sect != list[1])
					{
						item.gameObject.SetActive(value: false);
						return;
					}
					seartId = list[1];
				}
				else if (list[0] == 4)
				{
					seartId = list[1];
					int.TryParse(lipsData.FunctionCan2, out seartBattleId);
				}
				else if (list[0] == 5)
				{
					nowQianZhiType = 5;
					nowQianZhiNum = list[1];
					if (seartId != 0 && seartBattleId != 0 && (player.sect != seartId || (player.jiaRuSeartList.ContainsKey(seartId) && player.jiaRuSeartList[seartId] > list[1] + (seartBattleId - 1) * 2) || player.jiaRuSeartList[seartId] < (seartBattleId - 1) * 2))
					{
						item.gameObject.SetActive(value: false);
						return;
					}
				}
				else if (list[0] == 6)
				{
					nowQianZhiType = 6;
					nowQianZhiNum = list[1];
					if (seartId != 0 && seartBattleId != 0 && (player.sect == seartId || (player.jiaRuSeartList.ContainsKey(seartId) && player.jiaRuSeartList[seartId] > list[1] + (seartBattleId - 1) * 2)))
					{
						item.gameObject.SetActive(value: false);
						return;
					}
				}
				else if (list[0] == 7)
				{
					nowQianZhiType = 7;
					nowQianZhiNum = list[1];
					if (seartId != 0 && seartBattleId != 0 && (player.sect != seartId || (player.jiaRuSeartList.ContainsKey(seartId) && player.jiaRuSeartList[seartId] >= (seartBattleId - 1) * 2)))
					{
						item.gameObject.SetActive(value: false);
						return;
					}
				}
			}
		}
		item.transform.GetComponent<Button>().interactable = true;
		item.transform.GetComponent<Button>().onClick.RemoveAllListeners();
		if (nowQianZhiType == 5)
		{
			item.transform.GetComponent<Button>().onClick.AddListener(delegate
			{
				int num = 0;
				foreach (SeartBattleData value in Singleton<GDataManager>.Instance.dicSeartBattleData.Values)
				{
					if (value.battleid == seartTalkId && value.battleIndex == nowQianZhiNum)
					{
						num = value.value;
						break;
					}
				}
				if (num > 0)
				{
					if (Singleton<GDataManager>.Instance.dicMonsterTeamData.ContainsKey(num))
					{
						MonsterTeamData monsterTeamData = Singleton<GDataManager>.Instance.dicMonsterTeamData[num];
						if (monsterTeamData != null)
						{
							Singleton<NpcManager>.Instance.GoToBattleGeDou(monsterTeamData, delegate(bool isWin)
							{
								if (isWin)
								{
									if (player.jiaRuSeartList.ContainsKey(seartId))
									{
										player.jiaRuSeartList[seartId]++;
										if (player.jiaRuSeartList[seartId] % 2 == 0)
										{
											player.SeartTalkIdList.Add(seartTalkId);
										}
									}
									Singleton<LanguageManager>.Instance.ShowLanguageTips("UISkillNetsWorkTip_23");
								}
								else
								{
									Singleton<LanguageManager>.Instance.ShowLanguageTips("UISkillNetsWorkTip_24");
								}
							}, jqNpc: false, num, 0, isNoPartner: true);
						}
						else
						{
							DeBugHelper.LogError($"战斗组数据错误！={num}");
						}
					}
					else
					{
						DeBugHelper.LogError($"战斗组数据错误！={num}");
					}
				}
			});
		}
		else if (nowQianZhiType == 6)
		{
			item.transform.FindChildByName("TextName").GetComponent<Text>().color = new Color32(113, 113, 113, byte.MaxValue);
		}
		else if (nowQianZhiType == 7)
		{
			item.transform.FindChildByName("TextName").GetComponent<Text>().color = new Color32(113, 113, 113, byte.MaxValue);
		}
		if (lipsData.Function == 1)
		{
			if (StringTool.IsNoNullOrEmptyOrZero(lipsData.ConditionsCan))
			{
				List<int> list2 = lipsData.ConditionsCan.ToIntList_2();
				if (list2.Count < 2)
				{
					return;
				}
				if (Singleton<PlayerDataManager>.Instance.isSatisfyPlayerCurrency(list2[0], list2[1]))
				{
					item.transform.GetComponent<Button>().onClick.AddListener(delegate
					{
						CloseUI();
						if (lipsData.open == 1)
						{
							Transform obj = UIManager.Instance.OpenUI(lipsData.FunctionCan);
							GameManager.Instance.betShopConfigData = myBetShopConfigData;
							obj.GetComponent<UIBetShop>().SetUIData(myBetShopConfigData);
						}
					});
				}
				else
				{
					item.transform.FindChildByName("TextName").GetComponent<Text>().color = new Color32(113, 113, 113, byte.MaxValue);
					item.transform.GetComponent<Button>().onClick.AddListener(delegate
					{
						UIManager.Instance.ShowGetItemAddToList(null, lipsData.Tips, 0L);
					});
				}
				return;
			}
			item.transform.GetComponent<Button>().onClick.AddListener(delegate
			{
				CloseUI();
				if (lipsData.open == 1)
				{
					if (lipsData.FunctionCan == "UIShopShow")
					{
						int.TryParse(lipsData.FunctionCan2, out var result);
						if (result != 0)
						{
							TipWinData tipWinData = new TipWinData
							{
								WinStyle = TipWinStyle.WinStyle_Shop,
								PrefabName = "UIShopShow",
								CansNum = result,
								CansNum_1 = 1f,
								NpcData = m_nPCData
							};
							if (GetNpcData() != null)
							{
								tipWinData.CansName = GetNpcData().avatarName;
								tipWinData.CansName_1 = GetNpcData().name;
							}
							EventSystem.Fire(EventName.OnCommonTipsShowOther, tipWinData);
						}
					}
					else
					{
						UIManager.Instance.OpenUI(lipsData.FunctionCan);
						if (lipsData.FunctionCan == "UIPaiMaiHang")
						{
							UIManager.Instance.GetUI<UIPaiMaiHang>()?.SetAvatarData(m_nPCData);
						}
					}
				}
			});
		}
		else if (lipsData.Function == 2)
		{
			item.transform.GetComponent<Button>().onClick.AddListener(delegate
			{
				CloseUI();
			});
		}
		else if (lipsData.Function == 3)
		{
			List<int> list3 = lipsData.FunctionCan.ToIntList_2();
			if (list3.Count < 2)
			{
				return;
			}
			if (list3[0] == 1)
			{
				if (list3[1] == 1)
				{
					item.transform.GetComponent<Button>().onClick.AddListener(delegate
					{
						if (player.buySkillData.Count > 0)
						{
							Singleton<LanguageManager>.Instance.ShowLanguageTips("UISkillNetsWorkTip_7");
						}
						else
						{
							UIManager.Instance.ShowUI<UISkillByBuy>();
							UIManager.Instance.GetUI<UISkillByBuy>().SetNpcId(GetNpcData());
							CloseUI();
						}
					});
				}
				else if (list3[1] == 2)
				{
					item.transform.GetComponent<Button>().onClick.AddListener(delegate
					{
						UIManager.Instance.OpenTwoTipWin(null, Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTip_25"), delegate
						{
							player.skillerNetworkTaslValue = 1;
							player.IsInSkillerNetwork = 1;
							CloseUI();
							Singleton<LanguageManager>.Instance.ShowLanguageTips("UISkillNetsWorkTip_1");
						}, null);
					});
				}
				else
				{
					if (list3[1] != 3)
					{
						return;
					}
					item.transform.GetComponent<Button>().onClick.AddListener(delegate
					{
						using Dictionary<int, long>.Enumerator enumerator = player.SkillerNetwork.GetEnumerator();
						if (enumerator.MoveNext())
						{
							_ = enumerator.Current;
							m_textTip.TypeText(GetSkillTaskTalk(0, 0L), 0.05f, delegate
							{
							});
						}
					});
				}
			}
			else
			{
				if (list3[0] != 2)
				{
					return;
				}
				item.transform.GetComponent<Button>().onClick.AddListener(delegate
				{
					m_optionTran.SimplePool(0, null);
					m_textTip.TypeText(GetSkillTaskTalk1(skillTaskId, npcId), 0.05f, delegate
					{
						m_optionTran.SimplePool(1, delegate(Transform transform, int index)
						{
							transform.transform.FindChildByName("TextName").GetComponent<Text>().text = Singleton<LanguageManager>.Instance.GetTextByKey("Exit");
							transform.transform.FindChildByName("TextName").GetComponent<Text>().color = new Color32(0, 0, 0, byte.MaxValue);
							transform.transform.GetComponent<Button>().interactable = true;
							transform.transform.GetComponent<Button>().onClick.RemoveAllListeners();
							transform.transform.GetComponent<Button>().onClick.AddListener(delegate
							{
								player.SkillerNetwork[skillTaskId] = npcId;
								player.SkillerNetworkTime = player.gameTime;
								player.skillerNetworkTaslValue = 2;
								player.SkillerNetworkNpc = GetNpcData();
								CloseUI();
							});
						});
						m_optionTran.gameObject.SetActive(value: true);
					});
				});
			}
		}
		else if (lipsData.Function == 4)
		{
			item.transform.GetComponent<Button>().onClick.AddListener(delegate
			{
				m_optionTran.SimplePool(0, null);
				m_textTip.TypeText(GetSkillTaskTalk(skillTaskId, npcId), 0.05f, delegate
				{
					List<int> lips = lipsData.FunctionCan.ToIntList_2();
					m_optionTran.SimplePool(lips.Count, delegate(Transform item2, int index)
					{
						SetLipsData(item2, lips[index]);
					});
					m_optionTran.gameObject.SetActive(value: true);
				});
			});
		}
		else if (lipsData.Function == 5)
		{
			if (lipsData.id == 8003)
			{
				item.transform.GetComponent<Button>().onClick.AddListener(delegate
				{
					int num = UnityEngine.Random.Range(1, 11);
					int num2 = 1;
					if (num > 7)
					{
						num2 = 2;
					}
					List<int> list5 = new List<int>();
					foreach (KeyValuePair<int, SkillTaskData> dicSkillTaskDatum in Singleton<GDataManager>.Instance.dicSkillTaskData)
					{
						if (dicSkillTaskDatum.Value.type == num2)
						{
							list5.Add(dicSkillTaskDatum.Value.id);
						}
					}
					int index = UnityEngine.Random.Range(0, list5.Count);
					skillTaskId = list5[index];
					List<int> list6 = new List<int>();
					foreach (NPCData value2 in player.m_nPCDataDic.Values)
					{
						if (value2.CanMotion() && value2.CanJoinBattle() && value2.IsAlive() && value2.GetMapId() != 0 && value2.inTeam != PlayerTeamType.Player && !value2.name.Contains("捕快"))
						{
							list6.Add(value2.id);
						}
					}
					if (num2 == 1)
					{
						int index2 = UnityEngine.Random.Range(0, list6.Count);
						npcId = list6[index2];
					}
					else
					{
						bool flag = false;
						List<int> list7 = new List<int>();
						foreach (KeyValuePair<string, List<int>> item2 in player.JiaoQing)
						{
							if (!(item2.Key == "ChouDi") && item2.Value != null)
							{
								foreach (int item3 in item2.Value)
								{
									IJiaoQingable jiaoQingableById = Singleton<NpcDataManager>.Instance.GetJiaoQingableById(item3);
									if (list6.Contains(jiaoQingableById.id))
									{
										list7.Add(jiaoQingableById.id);
									}
								}
								if (list7.Count > 0)
								{
									int index3 = UnityEngine.Random.Range(0, list7.Count);
									npcId = list7[index3];
									flag = true;
								}
							}
						}
						if (!flag)
						{
							int index4 = UnityEngine.Random.Range(0, list6.Count);
							npcId = list6[index4];
							foreach (KeyValuePair<int, SkillTaskData> dicSkillTaskDatum2 in Singleton<GDataManager>.Instance.dicSkillTaskData)
							{
								if (dicSkillTaskDatum2.Value.type == 1)
								{
									skillTaskId = dicSkillTaskDatum2.Value.id;
									break;
								}
							}
						}
					}
					m_optionTran.SimplePool(0, null);
					m_textTip.TypeText(GetSkillTaskTalk(skillTaskId, npcId), 0.05f, delegate
					{
						List<int> lips = lipsData.FunctionCan.ToIntList_2();
						m_optionTran.SimplePool(lips.Count, delegate(Transform item2, int index5)
						{
							SetLipsData(item2, lips[index5]);
						});
						m_optionTran.gameObject.SetActive(value: true);
					});
				});
				return;
			}
			if (lipsData.id == 8102)
			{
				item.transform.GetComponent<Button>().onClick.AddListener(delegate
				{
					m_optionTran.SimplePool(0, null);
					m_textTip.TypeText(GetSkillTaskTalk2(skillTaskId), 0.05f, delegate
					{
						List<int> lips = lipsData.FunctionCan.ToIntList_2();
						m_optionTran.SimplePool(lips.Count, delegate(Transform item2, int index)
						{
							SetLipsData(item2, lips[index]);
						});
						m_optionTran.gameObject.SetActive(value: true);
					});
				});
				return;
			}
			if (lipsData.id == 8103)
			{
				item.transform.GetComponent<Button>().onClick.AddListener(delegate
				{
					List<int> list5 = lipsData.ConditionsCan.ToIntList_2();
					if (list5.Count >= 2)
					{
						if (Singleton<PlayerDataManager>.Instance.GetPlayerCurrency(CurrencyStyle.CurrencyStyle_Sliver) < list5[1])
						{
							Singleton<LanguageManager>.Instance.ShowLanguageTips("UISkillNetsWorkTip_10");
						}
						else
						{
							m_optionTran.SimplePool(0, null);
							m_textTip.TypeText(GetSkillTaskTalk3(skillTaskId), 0.05f, delegate
							{
								List<int> lips = lipsData.FunctionCan.ToIntList_2();
								m_optionTran.SimplePool(lips.Count, delegate(Transform item2, int index)
								{
									SetLipsData(item2, lips[index]);
								});
								m_optionTran.gameObject.SetActive(value: true);
							});
							Singleton<PlayerDataManager>.Instance.ChangeCurrency(CurrencyStyle.CurrencyStyle_Sliver, -list5[1]);
						}
					}
				});
				return;
			}
			if (lipsData.id == 8104)
			{
				item.transform.GetComponent<Button>().onClick.AddListener(delegate
				{
					List<int> list5 = lipsData.ConditionsCan.ToIntList_2();
					if (list5.Count >= 2)
					{
						if (Singleton<PlayerDataManager>.Instance.GetPlayerCurrency(CurrencyStyle.Skill_AreaPrestige) < list5[1])
						{
							Singleton<LanguageManager>.Instance.ShowLanguageTips("UISkillNetsWorkTip_12");
						}
						else
						{
							m_optionTran.SimplePool(0, null);
							m_textTip.TypeText(GetSkillTaskTalk3(skillTaskId), 0.05f, delegate
							{
								List<int> lips = lipsData.FunctionCan.ToIntList_2();
								m_optionTran.SimplePool(lips.Count, delegate(Transform item2, int index)
								{
									SetLipsData(item2, lips[index]);
								});
								m_optionTran.gameObject.SetActive(value: true);
							});
							Singleton<PlayerDataManager>.Instance.ChangeCurrency(CurrencyStyle.Skill_AreaPrestige, -list5[1]);
						}
					}
				});
				return;
			}
			List<int> list4 = lipsData.showConditions.ToIntList_2();
			if (list4.Count >= 2 && list4[0] == 4)
			{
				seartId = list4[1];
			}
			item.transform.GetComponent<Button>().onClick.AddListener(delegate
			{
				m_optionTran.SimplePool(0, null);
				List<int> lips = lipsData.FunctionCan.ToIntList_2();
				m_optionTran.SimplePool(lips.Count, delegate(Transform item2, int index)
				{
					SetLipsData(item2, lips[index]);
				});
				m_optionTran.gameObject.SetActive(value: true);
			});
		}
		else if (lipsData.Function == 6)
		{
			item.transform.GetComponent<Button>().onClick.AddListener(delegate
			{
				MonsterTeamData monsterTeam = Singleton<GDataManager>.Instance.dicMonsterTeamData[battleId];
				Singleton<NpcManager>.Instance.GoToBattleGeDou(monsterTeam, delegate(bool isWin)
				{
					if (isWin)
					{
						m_optionTran.SimplePool(0, null);
						base.gameObject.SetActive(value: true);
						string text = "0";
						if (Singleton<GDataManager>.Instance.dicBetShopTalkData.ContainsKey(8003))
						{
							text = Singleton<GDataManager>.Instance.dicBetShopTalkData[8003].Tip;
						}
						m_textTip.TypeText(text, 0.05f, delegate
						{
							List<int> lips = new List<int>();
							lips.Add(8009);
							m_optionTran.SimplePool(lips.Count, delegate(Transform item2, int index)
							{
								SetLipsData(item2, lips[index]);
							});
							m_optionTran.gameObject.SetActive(value: true);
						});
					}
				}, jqNpc: true, battleId, 0, isNoPartner: true);
			});
		}
		else if (lipsData.Function == 7)
		{
			item.transform.GetComponent<Button>().onClick.AddListener(delegate
			{
				Singleton<NpcManager>.Instance.GoToBattleGeDouNPC(GetNpcData(), jqNpc: false, delegate(bool isWin)
				{
					if (isWin)
					{
						foreach (KeyValuePair<int, long> item4 in player.SkillerNetwork)
						{
							if (Singleton<GDataManager>.Instance.dicSkillTaskData.ContainsKey(item4.Key) && Singleton<GDataManager>.Instance.dicSkillTaskData[item4.Key].type == 2)
							{
								m_optionTran.SimplePool(0, null);
								base.gameObject.SetActive(value: true);
								string text = "0";
								if (Singleton<GDataManager>.Instance.dicBetShopTalkData.ContainsKey(8005))
								{
									text = Singleton<GDataManager>.Instance.dicBetShopTalkData[8005].Tip;
								}
								m_textTip.TypeText(text, 0.05f, delegate
								{
									List<int> lips = new List<int>();
									lips.Add(8009);
									m_optionTran.SimplePool(lips.Count, delegate(Transform item2, int index)
									{
										SetLipsData(item2, lips[index]);
									});
									m_optionTran.gameObject.SetActive(value: true);
								});
							}
						}
						GetNpcData().Kill();
					}
				}, isDropGear: false, battleId);
			});
		}
		else if (lipsData.Function == 8)
		{
			item.transform.GetComponent<Button>().onClick.AddListener(delegate
			{
				if (seartId != 0)
				{
					string sectName = GamePlaySingleton<WorldEvolutionManager>.Instance.GetSectName(seartId);
					if (player.sect != 0)
					{
						UIManager.Instance.OpenTwoTipWin(null, Singleton<LanguageManager>.Instance.GetTextByKey("UISeartTiaoZhanTip_3", sectName), delegate
						{
							player.sect = seartId;
							Singleton<LanguageManager>.Instance.ShowLanguageTips("UISeartTiaoZhanTip_1", sectName);
						}, null);
					}
					else
					{
						player.sect = seartId;
						Singleton<LanguageManager>.Instance.ShowLanguageTips("UISeartTiaoZhanTip_1", sectName);
					}
					if (!player.jiaRuSeartList.ContainsKey(seartId))
					{
						Dictionary<int, SeartRewardData> dicSeartRewardData = Singleton<GDataManager>.Instance.dicSeartRewardData;
						if (dicSeartRewardData.ContainsKey(seartId))
						{
							foreach (int item5 in dicSeartRewardData[seartId].value.ToIntList_2())
							{
								Singleton<PlayerDataManager>.Instance.AddItem(item5, 1L);
							}
						}
						player.jiaRuSeartList[seartId] = 0;
					}
					CloseUI();
				}
			});
		}
		else if (lipsData.Function == 9)
		{
			item.transform.GetComponent<Button>().onClick.AddListener(delegate
			{
				if (seartId != 0)
				{
					player.sect = 0;
					string sectName = GamePlaySingleton<WorldEvolutionManager>.Instance.GetSectName(seartId);
					Singleton<LanguageManager>.Instance.ShowLanguageTips("UISeartTiaoZhanTip_2", sectName);
					CloseUI();
				}
			});
		}
		else if (lipsData.Function == 11)
		{
			item.transform.GetComponent<Button>().onClick.AddListener(delegate
			{
				ShowLips(myBetShopConfigData, talksShow: false);
			});
		}
	}

	private string GetSkillTaskTalk(int mySkillTaskId = 0, long myNpcId = 0L)
	{
		string text = string.Empty;
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (mySkillTaskId == 0)
		{
			using Dictionary<int, long>.Enumerator enumerator = playerData.SkillerNetwork.GetEnumerator();
			if (enumerator.MoveNext())
			{
				KeyValuePair<int, long> current = enumerator.Current;
				mySkillTaskId = current.Key;
				myNpcId = current.Value;
			}
		}
		if (mySkillTaskId != 0 && myNpcId != 0L)
		{
			foreach (KeyValuePair<int, SkillTaskData> dicSkillTaskDatum in Singleton<GDataManager>.Instance.dicSkillTaskData)
			{
				if (dicSkillTaskDatum.Value.id != mySkillTaskId)
				{
					continue;
				}
				text = dicSkillTaskDatum.Value.talk;
				foreach (NPCData value in playerData.m_nPCDataDic.Values)
				{
					if (value.id != myNpcId)
					{
						continue;
					}
					string empty = string.Empty;
					string empty2 = string.Empty;
					string empty3 = string.Empty;
					string empty4 = string.Empty;
					string newValue = string.Empty;
					empty = value.name;
					empty3 = value.point.X.ToString();
					empty4 = value.point.Y.ToString();
					MapConfig mapConfigById = Singleton<GDataManager>.Instance.GetMapConfigById(value.GetMapId());
					if (mapConfigById != null)
					{
						empty2 = mapConfigById.地图名称;
					}
					else
					{
						empty3 = "0";
						empty4 = "0";
						empty2 = Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTip_15");
						DeBugHelper.LogError($"地图找不到！=={value.GetMapId()}");
					}
					bool flag = false;
					foreach (KeyValuePair<string, List<int>> item in playerData.JiaoQing)
					{
						string key = item.Key;
						if (key == "ChouDi" || item.Value == null)
						{
							continue;
						}
						foreach (int item2 in item.Value)
						{
							if (item2 == myNpcId)
							{
								flag = true;
								if (key == JiaoQinType.PeiOu.ToString())
								{
									newValue = Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTipJiaoQing_0");
								}
								else if (key == JiaoQinType.FuMu.ToString())
								{
									newValue = Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTipJiaoQing_1");
								}
								else if (key == JiaoQinType.ZiNv.ToString())
								{
									newValue = Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTipJiaoQing_2");
								}
								else if (key == JiaoQinType.TongHuai.ToString())
								{
									newValue = Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTipJiaoQing_3");
								}
								else if (key == JiaoQinType.YiQin.ToString())
								{
									newValue = Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTipJiaoQing_4");
								}
								else if (key == JiaoQinType.ZhiJiao.ToString())
								{
									newValue = Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTipJiaoQing_5");
								}
								else if (key == JiaoQinType.JinLan.ToString())
								{
									newValue = Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTipJiaoQing_6");
								}
								else if (key == JiaoQinType.JuanLv.ToString())
								{
									newValue = Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTipJiaoQing_7");
								}
								else if (key == JiaoQinType.ShiFu.ToString())
								{
									newValue = Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTipJiaoQing_8");
								}
								else if (key == JiaoQinType.TuDi.ToString())
								{
									newValue = Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTipJiaoQing_9");
								}
								else if (key == JiaoQinType.ChouDi.ToString())
								{
									newValue = Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTipJiaoQing_10");
								}
								break;
							}
						}
						if (flag)
						{
							break;
						}
					}
					text = text.Replace("<name>", empty);
					text = text.Replace("<city>", empty2);
					text = text.Replace("<x>", empty3);
					text = text.Replace("<y>", empty4);
					text = text.Replace("<relationship>", newValue);
					break;
				}
				break;
			}
		}
		return text;
	}

	private string GetSkillTaskTalk1(int mySkillTaskId = 0, long myNpcId = 0L)
	{
		string text = string.Empty;
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (mySkillTaskId == 0)
		{
			using Dictionary<int, long>.Enumerator enumerator = playerData.SkillerNetwork.GetEnumerator();
			if (enumerator.MoveNext())
			{
				KeyValuePair<int, long> current = enumerator.Current;
				mySkillTaskId = current.Key;
				myNpcId = current.Value;
			}
		}
		if (mySkillTaskId != 0 && myNpcId != 0L)
		{
			foreach (KeyValuePair<int, SkillTaskData> dicSkillTaskDatum in Singleton<GDataManager>.Instance.dicSkillTaskData)
			{
				if (dicSkillTaskDatum.Value.id != mySkillTaskId)
				{
					continue;
				}
				text = dicSkillTaskDatum.Value.talk1;
				foreach (NPCData value in playerData.m_nPCDataDic.Values)
				{
					if (value.id == myNpcId)
					{
						string empty = string.Empty;
						string empty2 = string.Empty;
						string empty3 = string.Empty;
						string empty4 = string.Empty;
						empty = value.name;
						empty3 = value.point.X.ToString();
						empty4 = value.point.Y.ToString();
						MapConfig mapConfigById = Singleton<GDataManager>.Instance.GetMapConfigById(value.GetMapId());
						if (mapConfigById != null)
						{
							empty2 = mapConfigById.地图名称;
						}
						else
						{
							empty3 = "0";
							empty4 = "0";
							empty2 = Singleton<LanguageManager>.Instance.GetTextByKey("UISkillNetsWorkTip_15");
							DeBugHelper.LogError($"地图找不到！=={value.GetMapId()}");
						}
						text = text.Replace("<name>", empty);
						text = text.Replace("<city>", empty2);
						text = text.Replace("<x>", empty3);
						text = text.Replace("<y>", empty4);
						break;
					}
				}
				break;
			}
		}
		return text;
	}

	private string GetSkillTaskTalk2(int mySkillTaskId = 0)
	{
		string result = string.Empty;
		foreach (KeyValuePair<int, SkillTaskData> dicSkillTaskDatum in Singleton<GDataManager>.Instance.dicSkillTaskData)
		{
			if (dicSkillTaskDatum.Value.id == mySkillTaskId)
			{
				result = dicSkillTaskDatum.Value.talk2;
				break;
			}
		}
		return result;
	}

	private string GetSkillTaskTalk3(int mySkillTaskId = 0)
	{
		string result = string.Empty;
		foreach (KeyValuePair<int, SkillTaskData> dicSkillTaskDatum in Singleton<GDataManager>.Instance.dicSkillTaskData)
		{
			if (dicSkillTaskDatum.Value.id == mySkillTaskId)
			{
				result = dicSkillTaskDatum.Value.talk3;
				break;
			}
		}
		return result;
	}

	public void CDLimitSet(NpcDialogLipsData lipsData)
	{
		NpcTalkCDCtrl.LimitTimesTake(lipsData, m_nPCData);
		NpcTalkCDCtrl.CDEnter(lipsData, m_nPCData);
	}

	public void CheckLipsConfirm(NpcDialogLipsData lipsData, Action cb_ok)
	{
		if (string.IsNullOrEmpty(lipsData.fun))
		{
			cb_ok?.Invoke();
			return;
		}
		if (m_nPCData != null && m_nPCData.IsJuQing())
		{
			if (lipsData.fun.Contains("Kill") && !lipsData.fun.Contains("TryKill"))
			{
				UIManager.Instance.ShowUI<UITip>().ShowTip("", Singleton<LanguageManager>.Instance.GetTextByKey("DoBadToKillNpcConfirm"), cb_ok, null);
				return;
			}
			if (lipsData.fun.Contains("Servant") && !lipsData.fun.Contains("TryServant"))
			{
				UIManager.Instance.ShowUI<UITip>().ShowTip("", Singleton<LanguageManager>.Instance.GetTextByKey("DoBadToCaptureNpcConfirm"), cb_ok, null);
				return;
			}
			if (lipsData.succParam != null && lipsData.succParam.Contains("Kidnap"))
			{
				UIManager.Instance.ShowUI<UITip>().ShowTip("", Singleton<LanguageManager>.Instance.GetTextByKey("DoBadToCaptureNpcConfirm"), cb_ok, null);
				return;
			}
		}
		cb_ok?.Invoke();
	}

	public void DoLipsFunc(NpcDialogLipsData lipsData, string fun, ref bool handleCallSuccFailFunc, ref bool handleCDLimitSet, Action cb_succ, Action cb_fail)
	{
		if (fun.Contains("CutTo"))
		{
			CutTo(fun.Substring(5));
		}
		else if (fun.Contains("Life"))
		{
			Life(fun.Substring(4), m_nPCData, FunTool.GetNpcData(m_nPCData.dialogActionNcpID));
		}
		else if (fun.Contains("Battle"))
		{
			if (fun.Contains("Gyms"))
			{
				GymsBattle(fun.Substring(fun.Length - 1, 1).ToInt(), lipsData.succAttackDialog, lipsData.failAttackDialog);
			}
			else if (fun.Contains("Captors"))
			{
				CaptorsBattle(lipsData.succAttackDialog, lipsData.failAttackDialog);
			}
			else if (fun.Contains("Rebel"))
			{
				RebelBattle(lipsData.succAttackDialog, lipsData.failAttackDialog);
			}
			else
			{
				Battle(lipsData.succAttackDialog, lipsData.failAttackDialog);
			}
		}
		else if (fun.Contains("Bribe"))
		{
			int result = 0;
			if (!string.IsNullOrEmpty(lipsData.eParam) && lipsData.eParam.Contains("PlayerArrestNum"))
			{
				string[] array = lipsData.eParam.Split("*");
				if (array.Length >= 2)
				{
					int.TryParse(array[1], out result);
				}
				PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
				result *= playerData.ArrestNum;
			}
			if (fun.Contains("Captors"))
			{
				CaptorsBribe(result);
			}
		}
		else if (fun.Contains("StartRunPath"))
		{
			StartRunPath();
		}
		else if (fun.Contains("StartSteal"))
		{
			handleCallSuccFailFunc = true;
			cb_fail = delegate
			{
				PlayerData playerData2 = Singleton<GDataManager>.Instance.playerData;
				string failParam = lipsData.failParam;
				string failValue = lipsData.failValue;
				object o = m_nPCData;
				object o2 = playerData2;
				FunTool.ParamChange(failParam, failValue, in o, in o2);
				Battle(lipsData.succAttackDialog, lipsData.failAttackDialog);
			};
			StartSteal(delegate
			{
				if (!base.gameObject.activeInHierarchy)
				{
					base.gameObject.SetActive(value: true);
					cb_succ();
				}
			}, delegate
			{
				if (!base.gameObject.activeInHierarchy)
				{
					base.gameObject.SetActive(value: true);
					cb_fail();
				}
			});
		}
		else if (fun.Contains("Ransom"))
		{
			handleCallSuccFailFunc = true;
			Ransom(cb_succ, cb_fail);
		}
		else if (fun.Contains("TryKill"))
		{
			handleCallSuccFailFunc = true;
			TryKill(cb_succ, cb_fail);
		}
		else if (fun.Contains("TryServant"))
		{
			handleCallSuccFailFunc = true;
			TryServant(cb_succ, cb_fail);
		}
		else if (fun.Contains("GiveItem"))
		{
			handleCallSuccFailFunc = true;
			handleCDLimitSet = true;
			Action cb_succ2 = delegate
			{
				cb_succ();
				CDLimitSet(lipsData);
			};
			GiveItem(cb_succ2, cb_fail);
		}
		else if (fun.Contains("Bath"))
		{
			TakeBath(fun.Substring(4));
		}
		else if (fun.Contains("ListenToMusic"))
		{
			int num = int.Parse(lipsData.eParam);
			ListenToMusic(-(num + 1));
		}
		else
		{
			DoMethod();
		}
		void DoMethod()
		{
			MatchCollection matchCollection = Regex.Matches(fun, "\\d+");
			if (matchCollection.Count > 0)
			{
				object[] parameters = new object[1] { int.Parse(fun.Substring(matchCollection[0].Index)) };
				FunTool.GetMethod(this, fun.Substring(0, matchCollection[0].Index), parameters)?.Invoke(this, parameters);
			}
			else
			{
				FunTool.GetMethod(this, fun)?.Invoke(this, null);
			}
		}
	}

	public string GetTextByKey(string key)
	{
		return Singleton<LanguageManager>.Instance.GetTextByKey(key);
	}

	public string GetTextByKey(string key, params object[] args)
	{
		return Singleton<LanguageManager>.Instance.GetTextByKey(key, args);
	}

	public string GetTextByKey(string key, params string[] args)
	{
		return Singleton<LanguageManager>.Instance.GetTextByKey(key, args);
	}

	public void StartSteal(Action cb_succ, Action cb_fail)
	{
		CloseUI();
		UIStealCtrler.StartSteal(m_nPCData, cb_succ, cb_fail);
	}

	public void EndSteal()
	{
		UIStealCtrler.EndSteal(StealResult.Fail);
	}

	public void PartnerJoinTeam()
	{
		Singleton<PlayerDataManager>.Instance.PlayerTeamChange(m_nPCData.id, inTeam: true, m_nPCData);
		UIManager.Instance.GetUI<UIMain>().m_npcTalk.CloseUI();
	}

	public void Shop(int shopId)
	{
		TipWinData tipWinData = new TipWinData();
		tipWinData.WinStyle = TipWinStyle.WinStyle_Shop;
		tipWinData.PrefabName = "UIShopShow";
		tipWinData.CansNum = shopId;
		tipWinData.CansNum_1 = 1f;
		tipWinData.CansName = m_nPCData.avatarName;
		tipWinData.CansName_1 = m_nPCData.name;
		tipWinData.NpcData = m_nPCData;
		EventSystem.Fire(EventName.OnCommonTipsShowOther, tipWinData);
	}

	public void GymsShop()
	{
		TipWinData tipWinData = new TipWinData();
		tipWinData.WinStyle = TipWinStyle.WinStyle_Shop;
		tipWinData.PrefabName = "UIShopShow";
		GymsData gymsDataByNpcData = GamePlaySingleton<GymsManager>.Instance.GetGymsDataByNpcData(m_nPCData);
		if (gymsDataByNpcData == null)
		{
			Debug.LogError("武馆商店人员已不属于任何武馆了");
			return;
		}
		tipWinData.CansNum = gymsDataByNpcData.id;
		tipWinData.CansNum_1 = 4f;
		tipWinData.CansName = m_nPCData.avatarName;
		tipWinData.CansName_1 = m_nPCData.GetOriginName();
		tipWinData.NpcData = m_nPCData;
		EventSystem.Fire(EventName.OnCommonTipsShowOther, tipWinData);
	}

	public void Battle(int succ, int fail, NPCData mainNpc = null, bool jqNpc = false)
	{
		mainNpc = mainNpc ?? m_nPCData;
		PlayerData player = Singleton<GDataManager>.Instance.playerData;
		List<NPCData> list = new List<NPCData> { mainNpc };
		List<IJiaoQingable> union = new List<IJiaoQingable>();
		List<IJiaoQingable> kithKinList_Near = Singleton<NpcDataManager>.Instance.GetKithKinList_Near(mainNpc);
		union.AddRange(kithKinList_Near.Where((IJiaoQingable d) => !d.IsKithKin(player) && d.CanJoinBattle() && !d.IsPartner() && d != player));
		IEnumerable<IJiaoQingable> source = from d in Singleton<NpcDataManager>.Instance.GetChouDiList_Near(player)
			where !union.Contains(d)
			select d;
		union.AddRange(source.Where((IJiaoQingable d) => !d.IsJiaoQing(mainNpc, JiaoQinType.ChouDi) && d.CanJoinBattle() && !d.IsPartner() && d != mainNpc));
		int num = Math.Min(4, union.Count);
		for (int num2 = 0; num2 < num; num2++)
		{
			list.Add(union[num2] as NPCData);
		}
		hasBattleEndDialog = true;
		Singleton<NpcManager>.Instance.GoToBattleGeDouNPC(mainNpc, jqNpc, delegate(bool isWin)
		{
			base.gameObject.SetActive(value: true);
			ShowNpcDialog(isWin ? succ : fail);
			hasBattleEndDialog = false;
		}, isDropGear: false, GetAttackSceneId(), isNoPartner: false, list);
	}

	public void RebelBattle(int succ, int fail)
	{
		hasBattleEndDialog = true;
		Singleton<NpcManager>.Instance.GoToBattleGeDouNPC(m_nPCData, jqNpc: false, delegate(bool isWin)
		{
			base.gameObject.SetActive(value: true);
			ShowNpcDialog(isWin ? succ : fail);
			hasBattleEndDialog = false;
			EventSystem.Fire(EventName.OnRebelBattleEnd, m_nPCData, isWin);
		}, isDropGear: false, GetAttackSceneId(), isNoPartner: true);
	}

	public void GymsBattle(int staffTypeParam, int succ, int fail)
	{
		CloseUI();
		hasBattleEndDialog = true;
		GamePlaySingleton<GymsManager>.Instance.DoGymsBattle(m_nPCData, staffTypeParam, delegate(bool isWin)
		{
			base.gameObject.SetActive(value: true);
			ShowNpcDialog(isWin ? succ : fail);
			hasBattleEndDialog = false;
		});
	}

	public void GymsOwn()
	{
		GamePlaySingleton<GymsManager>.Instance.DoGymsOwn(m_nPCData);
	}

	public void GymsLose()
	{
		GamePlaySingleton<GymsManager>.Instance.DoGymsLose(m_nPCData);
	}

	public void GymsKeep()
	{
		GamePlaySingleton<GymsManager>.Instance.GymsKeep(m_nPCData);
	}

	public void GymsGuardSet()
	{
		GymsData gymsDataByNpcData = GamePlaySingleton<GymsManager>.Instance.GetGymsDataByNpcData(m_nPCData);
		if (gymsDataByNpcData == null)
		{
			return;
		}
		bool flag = gymsDataByNpcData.GetStaffData(GymsStaffType.Guarder) != null;
		List<NPCData> teamNpc = Singleton<GDataManager>.Instance.playerData.m_TeamNpc;
		int num = teamNpc.Count + 2;
		string[] array = new string[num];
		string[] array2 = new string[num];
		bool[] array3 = new bool[num];
		List<object[]> list = new List<object[]>();
		for (int i = 0; i < num; i++)
		{
			if (i == num - 1)
			{
				array[i] = "暂且离去";
				array2[i] = "CloseUI";
				array3[i] = true;
				list.Add(null);
			}
			else if (i == num - 2)
			{
				array[i] = (flag ? "撤下此处守卫" : "撤下此处守卫(暂无)");
				array2[i] = (flag ? "GymsGuardRemove" : "CloseUI");
				array3[i] = flag;
				list.Add((!flag) ? null : new object[1] { gymsDataByNpcData });
			}
			else
			{
				bool isAdult = teamNpc[i].isAdult;
				string text = teamNpc[i].name.Replace("\n", string.Empty);
				array[i] = (isAdult ? text : (text + "(暂未成年)"));
				array2[i] = (isAdult ? "DoGymsGuardSet" : string.Empty);
				array3[i] = isAdult;
				list.Add(new object[2]
				{
					gymsDataByNpcData,
					teamNpc[i]
				});
			}
		}
		CustomData(GetTextByKey("Gyms_GuardSet_Diaglog"), array, array2, list, array3);
	}

	public void DoGymsGuardSet(GymsData gymsData, NPCData npcData)
	{
		GamePlaySingleton<GymsManager>.Instance.DoGymsGuardSet(gymsData, npcData);
		CloseUI();
	}

	public void GymsGuardRemove()
	{
		GamePlaySingleton<GymsManager>.Instance.DoGymsGuardRemove(m_nPCData);
	}

	public void GymsGuardRemove(GymsData gymsData)
	{
		GymsStaffData staffData = gymsData.GetStaffData(GymsStaffType.Guarder);
		if (staffData != null)
		{
			GamePlaySingleton<GymsManager>.Instance.DoGymsGuardRemove(staffData.npcData);
			CloseUI();
		}
	}

	public void Ransom(Action cb_succ, Action cb_fail)
	{
		CloseUI();
		UIRansomView.OpenView(m_nPCData, delegate
		{
			base.gameObject.SetActive(value: true);
			cb_succ();
		}, delegate
		{
			base.gameObject.SetActive(value: true);
			cb_fail();
		});
	}

	public void PutNpc()
	{
		GamePlaySingleton<CaptureManager>.Instance.PutAllOnBagToCaptivity();
		CloseUI();
	}

	public void Release()
	{
		if (m_nPCData.IsCaptureOnGang())
		{
			GamePlaySingleton<GangManager>.Instance.GetGangById(m_nPCData.gangCaptivity).ReleaseCaptivityMember(m_nPCData);
			return;
		}
		if (m_nPCData.kidnapState == 3)
		{
			GamePlaySingleton<CaptureManager>.Instance.SetToFreeFromServant(m_nPCData);
		}
		else if (m_nPCData.kidnapState == 2)
		{
			GamePlaySingleton<CaptureManager>.Instance.SetToFreeFromCaptivity(m_nPCData);
		}
		else
		{
			GamePlaySingleton<CaptureManager>.Instance.SetToFreeFromBag(m_nPCData);
		}
		UIManager.Instance.ShowGetItemAddToList(null, exp["release"].txt, 0L);
	}

	public void Kill()
	{
		Kill(2);
	}

	public void Kill(int death)
	{
		m_nPCData.goldCoin = 0;
		m_nPCData.Kill();
	}

	public void TryKill(Action cb_succ, Action cb_fail)
	{
		if (FunTool.Prob(CaptureConfig.GetBeServantPro(m_nPCData)))
		{
			cb_fail();
			return;
		}
		Kill();
		cb_succ();
	}

	public void Servant()
	{
		GamePlaySingleton<CaptureManager>.Instance.SetToServant(m_nPCData);
	}

	public void TryServant(Action cb_succ, Action cb_fail)
	{
		if (FunTool.Prob(CaptureConfig.GetBeServantPro(m_nPCData)))
		{
			Servant();
			cb_succ();
		}
		else
		{
			cb_fail();
		}
	}

	public void TryPregnancy(int target)
	{
		GamePlaySingleton<NpcSpawnManager>.Instance.TryPregnancy(m_nPCData, target);
	}

	public void NpcSrcout()
	{
		List<NPCData> allScoutNpc = GamePlaySingleton<NpcScoutManager>.Instance.GetAllScoutNpc();
		int num = allScoutNpc.Count + 1;
		string[] array = new string[num];
		string[] array2 = new string[num];
		List<object[]> list = new List<object[]>();
		for (int i = 0; i < num; i++)
		{
			if (i == num - 1)
			{
				array[i] = "离开";
				array2[i] = "CloseUI";
				list.Add(null);
			}
			else
			{
				array[i] = allScoutNpc[i].name;
				array2[i] = "NpcSrcout";
				list.Add(new object[1] { allScoutNpc[i] });
			}
		}
		CustomData(GetTextByKey("NPCScout_Dialog1", NpcScoutManager.globalConfDic.ScoutCost), array, array2, list);
	}

	public void NpcSrcout(NPCData npc)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		int scoutCost = NpcScoutManager.globalConfDic.ScoutCost;
		if (scoutCost > playerData.sliver)
		{
			UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "can not do it" : "银两不足", 0L);
			ReturnBack();
			return;
		}
		int num = 3;
		string[] array = new string[num];
		string[] array2 = new string[num];
		List<object[]> list = new List<object[]>();
		for (int i = 0; i < num; i++)
		{
			if (i == num - 1)
			{
				array[i] = "离开";
				array2[i] = "CloseUI";
				list.Add(null);
			}
			else if (i == num - 2)
			{
				array[i] = GetTextByKey("NPCScout_Lips2");
				array2[i] = "NpcSrcoutRemove";
				list.Add(new object[2] { npc, false });
			}
			else
			{
				array[i] = GetTextByKey("NPCScout_Lips1");
				array2[i] = "NpcSrcout";
				list.Add(null);
			}
		}
		string key = "NPCScout_Dialog2";
		if (npc.IsPartner() || npc.IsOnBag())
		{
			key = "NPCScout_Dialog3";
		}
		if (!npc.IsAlive())
		{
			key = "NPCScout_Dialog4";
		}
		string textByKey = GetTextByKey(key, npc.name, MapManager.GetMapName(npc.birthplace), npc.point.X, npc.point.Y);
		CustomData(textByKey, array, array2, list);
		Singleton<PlayerDataManager>.Instance.ChangeCurrency(CurrencyStyle.CurrencyStyle_Sliver, scoutCost * -1);
	}

	public void NpcSrcoutRemove()
	{
		List<NPCData> allScoutNpc = GamePlaySingleton<NpcScoutManager>.Instance.GetAllScoutNpc();
		int num = allScoutNpc.Count + 1;
		string[] array = new string[num];
		string[] array2 = new string[num];
		List<object[]> list = new List<object[]>();
		for (int i = 0; i < num; i++)
		{
			if (i == num - 1)
			{
				array[i] = "离开";
				array2[i] = "CloseUI";
				list.Add(null);
			}
			else
			{
				array[i] = allScoutNpc[i].name;
				array2[i] = "NpcSrcoutRemove";
				list.Add(new object[2]
				{
					allScoutNpc[i],
					true
				});
			}
		}
		CustomData(GetTextByKey("NPCScout_Dialog5"), array, array2, list);
	}

	public void NpcSrcoutRemove(NPCData npc, bool keepOnRemoveLips = true)
	{
		GamePlaySingleton<NpcScoutManager>.Instance.SetNpcScout(npc, trace: false);
		if (keepOnRemoveLips)
		{
			NpcSrcoutRemove();
		}
		else
		{
			NpcSrcout();
		}
	}

	public void BossLipsOnWin()
	{
		base.gameObject.SetActive(value: true);
		if (m_nPCData != null)
		{
			m_nPCData.id = Singleton<NpcDataManager>.Instance.GetNextNpcId();
			m_nPCData.age = UnityEngine.Random.Range(20, 40);
			(string, string) aRangeName = Singleton<GDataManager>.Instance.GetARangeName(m_nPCData.sex == 1);
			m_nPCData.nameX = aRangeName.Item1;
			m_nPCData.nameM = aRangeName.Item2;
			m_nPCData.name = m_nPCData.nameX + m_nPCData.nameM;
			Singleton<NpcManager>.Instance.RepairBossNpcData(m_nPCData);
			m_nPCData.boss = 0;
			m_nPCData.battleId = 0;
		}
		ShowNpcDialog(3705);
	}

	public void ShowModCaptureRootLips()
	{
		List<CaptureLipsNode> rootlips = Mod_World.AllCaptureLipsDatas.Where((CaptureLipsNode n) => n.IsValid() && n.IsAllowShow(m_nPCData)).ToList();
		if (rootlips.Count == 0)
		{
			return;
		}
		m_optionTran.SimplePool_Add(rootlips.Count, 0, delegate(Transform item, int index)
		{
			CaptureLipsNode rootlip = rootlips[index];
			item.transform.Find("TextName").GetComponent<Text>().text = rootlip.Name;
			Button component = item.transform.GetComponent<Button>();
			component.interactable = true;
			item.transform.GetComponent<UnityEngine.UI.Image>().raycastTarget = true;
			component.onClick.RemoveAllListeners();
			component.onClick.AddListener(delegate
			{
				ShowModCaptureDialog(rootlip);
			});
		});
	}

	private void ShowModCaptureDialog(CaptureLipsNode lipsNode, bool isBack = false)
	{
		m_optionTran.gameObject.SetActive(value: false);
		string dialog = lipsNode.dialog;
		if (string.IsNullOrEmpty(dialog))
		{
			ShowModCaptureLips(lipsNode);
		}
		else
		{
			m_avatarTran.transform.Find("Scrollbar Vertical").GetComponent<UnityEngine.UI.Image>().enabled = false;
			m_avatarTran.transform.Find("Scrollbar Vertical/Sliding Area/Handle/Handle").GetComponent<UnityEngine.UI.Image>().enabled = false;
			m_textTip.TypeText(dialog, 0.05f, delegate
			{
				ShowModCaptureLips(lipsNode);
			});
		}
		if (isBack)
		{
			return;
		}
		if (lipsNode.healthDelta != 0)
		{
			m_nPCData.health += lipsNode.healthDelta;
		}
		if (lipsNode.obeyDelta != 0)
		{
			m_nPCData.obey += lipsNode.obeyDelta;
		}
		if (lipsNode.loveDelta != 0)
		{
			m_nPCData.PlayerLove(lipsNode.loveDelta);
		}
		if (!string.IsNullOrEmpty(lipsNode.mapBuff))
		{
			Singleton<PlayerDataManager>.Instance.SetMapBuffer(lipsNode.mapBuff, show: true, m_nPCData);
		}
		if (!string.IsNullOrEmpty(lipsNode.playImage))
		{
			Sprite modCustomSprite = Mod_World.GetModCustomSprite(lipsNode.playImage);
			string showTxt = (string.IsNullOrEmpty(lipsNode.playImageTitle) ? lipsNode.Name : lipsNode.playImageTitle);
			Singleton<PlayerDataManager>.Instance.ShowUICollect(modCustomSprite, showTxt, 3f, delegate
			{
				UIManager.Instance.CloseUI<UICollect>();
			});
		}
	}

	private void ShowModCaptureLips(CaptureLipsNode lipsNode)
	{
		if (lipsNode.GetChildCount() == 0)
		{
			if (string.IsNullOrEmpty(lipsNode.dialog))
			{
				CloseUI();
			}
			else
			{
				SetClickAnyClose();
			}
			return;
		}
		m_optionTran.gameObject.SetActive(value: true);
		List<UITreeData> lips = lipsNode.ChildNodes.Where(delegate(UITreeData a)
		{
			CaptureLipsNode captureLipsNode = a as CaptureLipsNode;
			return captureLipsNode.IsValid() && captureLipsNode.IsAllowShow(m_nPCData);
		}).ToList();
		m_optionTran.SimplePool(lips.Count, delegate(Transform item, int index)
		{
			UITreeData lip = lips[lips.Count - 1 - index];
			item.transform.Find("TextName").GetComponent<Text>().text = lip.Name;
			Button component = item.transform.GetComponent<Button>();
			component.interactable = true;
			item.transform.GetComponent<UnityEngine.UI.Image>().raycastTarget = true;
			component.onClick.RemoveAllListeners();
			component.onClick.AddListener(delegate
			{
				ShowModCaptureDialog(lip as CaptureLipsNode);
			});
		});
		m_optionTran.SimplePool_Add(1, lips.Count, delegate(Transform item, int index)
		{
			item.transform.Find("TextName").GetComponent<Text>().text = "返回";
			Button component = item.transform.GetComponent<Button>();
			component.interactable = true;
			item.transform.GetComponent<UnityEngine.UI.Image>().raycastTarget = true;
			component.onClick.RemoveAllListeners();
			component.onClick.AddListener(delegate
			{
				if (lipsNode.Parent != null)
				{
					ShowModCaptureDialog(lipsNode.Parent as CaptureLipsNode, isBack: true);
				}
				else
				{
					ReturnTopDialog();
				}
			});
		});
	}

	public void SetClickAnyClose()
	{
		Transform any1 = base.transform.Find("ScrollViewOption/Viewport");
		Transform any2 = base.transform.Find("Talk");
		ButtonExtension.Get(any1).RemoveAllClick().AddClick(delegate
		{
			CloseUI();
			ButtonExtension.Get(any1).RemoveAllClick();
			ButtonExtension.Get(any2).RemoveAllClick();
		});
		ButtonExtension.Get(any2).RemoveAllClick().AddClick(delegate
		{
			CloseUI();
			ButtonExtension.Get(any1).RemoveAllClick();
			ButtonExtension.Get(any2).RemoveAllClick();
		});
	}

	public void ShowInviteJoinGangLips()
	{
		if (Singleton<GDataManager>.Instance.playerData.gang == 0 || Singleton<GDataManager>.Instance.playerData.gangLv != 1 || m_nPCData.IsOnGang_PlayerOwn() || !m_nPCData.CanJoinBattle())
		{
			return;
		}
		AddCustomLips(GetTextByKey("GangInvitNpcJoinLipsName"), 0, delegate
		{
			(bool, string) tuple = TryInviteJoinGang();
			ShowInviteJoinGangDialog(tuple.Item2);
			if (tuple.Item1)
			{
				GamePlaySingleton<GangManager>.Instance.NpcJoinMyGang(m_nPCData);
			}
		});
	}

	private void ShowInviteJoinGangDialog(string dialog)
	{
		m_optionTran.gameObject.SetActive(value: false);
		if (string.IsNullOrEmpty(dialog))
		{
			SetClickAnyClose();
			return;
		}
		m_avatarTran.transform.Find("Scrollbar Vertical").GetComponent<UnityEngine.UI.Image>().enabled = false;
		m_avatarTran.transform.Find("Scrollbar Vertical/Sliding Area/Handle/Handle").GetComponent<UnityEngine.UI.Image>().enabled = false;
		m_textTip.TypeText(dialog, 0.05f, delegate
		{
			SetClickAnyClose();
		});
	}

	private (bool succ, string dialog) TryInviteJoinGang()
	{
		bool flag = true;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		RuntimeGangData myGroupMainGang = Singleton<GDataManager>.Instance.playerData.GetMyGroupMainGang();
		if (myGroupMainGang == null)
		{
			return (succ: false, dialog: "你没有加入任何帮派");
		}
		bool flag5 = m_nPCData.gang != 0;
		if (!flag5)
		{
			if (m_nPCData.love < 60)
			{
				flag3 = true;
			}
			if (myGroupMainGang.gangLv < m_nPCData.attribute - 1)
			{
				flag4 = true;
			}
		}
		else
		{
			if (m_nPCData.gangLv <= 1)
			{
				flag2 = true;
			}
			if (m_nPCData.love < 90)
			{
				flag3 = true;
			}
			if (myGroupMainGang.gangLv <= m_nPCData.attribute + 1)
			{
				flag4 = true;
			}
		}
		flag = !flag2 && !flag3 && !flag4;
		string item;
		if (flag)
		{
			item = GetTextByKey("GangInvitNpcJoinSuccDialog", myGroupMainGang.GangName);
		}
		else if (!flag5)
		{
			item = ((!flag4) ? GetTextByKey("GangInvitNpcJoinFailDialog_NoGang_Love", myGroupMainGang.GangName) : GetTextByKey("GangInvitNpcJoinFailDialog_NoGang_Attr", myGroupMainGang.GangName));
		}
		else
		{
			RuntimeGangData gangById = GamePlaySingleton<GangManager>.Instance.GetGangById(m_nPCData.gang);
			item = (flag2 ? GetTextByKey("GangInvitNpcJoinFailDialog_HasGang_Owner", myGroupMainGang.GangName, gangById?.GangName) : ((!flag4) ? GetTextByKey("GangInvitNpcJoinFailDialog_HasGang_Love", gangById?.GangName) : GetTextByKey("GangInvitNpcJoinFailDialog_HasGang_Attr", gangById?.GangName)));
		}
		return (succ: flag, dialog: item);
	}

	public void PlayerAttackProperty(GangPropertyInfo info)
	{
		GangGroup.PlayerAttackProperty(info, delegate(bool state, NPCData npc_battle)
		{
			NPCData propertyTouchNpc = info.GetPropertyTouchNpc();
			bool flag = propertyTouchNpc == null;
			propertyTouchNpc = propertyTouchNpc ?? npc_battle;
			if (propertyTouchNpc != null)
			{
				SetUiData(propertyTouchNpc, propertyTouchNpc?.entity);
			}
			else
			{
				base.gameObject.SetActive(value: true);
			}
			if (state)
			{
				CustomData(GetTextByKey(flag ? "GangPropertyAttckResultDialog_Win" : "GangPropertyAttckResultDialog_Win_TouchNpc"), GetTextByKey("Exit"), CloseUI);
			}
			else
			{
				CustomData(GetTextByKey(flag ? "GangPropertyAttckResultDialog_Lose" : "GangPropertyAttckResultDialog_Lose_TouchNpc"), GetTextByKey("Leave"), CloseUI);
			}
			SetClickAnyClose();
		});
		CloseUI();
	}

	public bool ShowGoOutGangBattleMemberLips()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.gang == 0)
		{
			return false;
		}
		bool flag = false;
		bool flag2 = false;
		GangAttackAgentInfo gangAttackAgentInfo = null;
		foreach (GangAttackAgentInfo attackPlayerGangAgent in playerData.attackPlayerGangAgents)
		{
			if (attackPlayerGangAgent.members_dest.Contains(m_nPCData.id))
			{
				gangAttackAgentInfo = attackPlayerGangAgent;
				flag2 = true;
				break;
			}
			if (attackPlayerGangAgent.members_src.Contains(m_nPCData.id))
			{
				gangAttackAgentInfo = attackPlayerGangAgent;
				flag = true;
				break;
			}
		}
		if (!flag && !flag2)
		{
			return false;
		}
		if (gangAttackAgentInfo == null)
		{
			return false;
		}
		SetUiData(m_nPCData, m_nPCData?.entity);
		if (flag)
		{
			CustomData(GetTextByKey("GangGoOutBattleMemberDialog_src"), new string[2]
			{
				GetTextByKey("GangGoOutBattleMemberLipsName"),
				GetTextByKey("Exit")
			}, new string[2] { "GangAttackAgentBattle", "CloseUI" }, new List<object[]>
			{
				new object[1] { gangAttackAgentInfo },
				null
			});
		}
		if (flag2)
		{
			CustomData(GetTextByKey("GangGoOutBattleMemberDialog_dest"), new string[2]
			{
				GetTextByKey("GangGoOutBattleMemberLipsName"),
				GetTextByKey("Exit")
			}, new string[2] { "GangAttackAgentBattle", "CloseUI" }, new List<object[]>
			{
				new object[1] { gangAttackAgentInfo },
				null
			});
		}
		return true;
	}

	public void GangAttackAgentBattle(GangAttackAgentInfo agent)
	{
		List<NPCData> npcList = agent.members_src.Select((int d) => FunTool.GetNpcData(d)).ToList();
		Singleton<NpcManager>.Instance.GoToBattleGeDouNPC(null, jqNpc: false, delegate(bool myWin)
		{
			agent.DoResult(!myWin);
			SetUiData(npcList[0], npcList[0]?.entity);
			if (myWin)
			{
				CustomData(GetTextByKey("GangAttckAgentBattleResultDialog_Win"), GetTextByKey("Exit"), CloseUI);
			}
			else
			{
				CustomData(GetTextByKey("GangAttckAgentBattleResultDialog_lose"), GetTextByKey("Leave"), CloseUI);
			}
		}, isDropGear: false, 1037, isNoPartner: false, npcList, isGangBattle: true);
		CloseUI();
	}

	public bool IsContentPlayEnd()
	{
		return contentPlayEnd;
	}

	private void MTaskStart()
	{
		g_clickToNext.SetActive(value: false);
		ButtonExtension.Get(g_clickToNext).RemoveAllClick();
		ButtonExtension.Get(g_clickToNext).AddClick(ClickToNextMTalk);
	}

	public void ShowMTaskDialog(NPCData npc, string dialog, List<MTaskLipsInfo> lips)
	{
		canPlayNextMTaskDialog = false;
		lips = lips.Where((MTaskLipsInfo d) => d.CheckLipsConditon_Show()).ToList();
		List<string> lipsName = lips.Select((MTaskLipsInfo d) => d.name).ToList();
		List<Action> actions = lips.Select((MTaskLipsInfo d) => d.GetAction()).ToList();
		List<bool> actives = new List<bool>();
		List<string> falseTips = new List<string>();
		lips.ForEach(delegate(MTaskLipsInfo d)
		{
			actives.Add(d.CheckLipsConditon_Do(out var falseTip));
			falseTips.Add(falseTip);
		});
		CustomData(dialog, lipsName, actions, actives, falseTips);
	}

	public void NextMTaskDialog()
	{
		canPlayNextMTaskDialog = true;
	}

	public bool CanPlayNextMTaskDialog()
	{
		return canPlayNextMTaskDialog;
	}

	private void ClickToNextMTalk()
	{
		NextMTaskDialog();
		g_clickToNext.SetActive(value: false);
		g_optionScrollView.SetActive(value: true);
	}

	private void AddClickAnyToNextMTalk()
	{
		g_clickToNext.SetActive(value: true);
		g_optionScrollView.SetActive(value: false);
	}

	public bool CheckHandleTouchTalk(TouchData touchData)
	{
		NPCData npcData = touchData.GetNpcData();
		if (CheckWulingNpc(npcData))
		{
			return true;
		}
		if (CheckShopWorkNpc(npcData))
		{
			return true;
		}
		if (npcData != null)
		{
			if (npcData.IsPartner())
			{
				SetUiData(npcData, npcData.entity);
				ShowNpcDialog(104, isBackDialog: true, npcData.GetJqPartnerDialog());
				return true;
			}
			if (npcData.IsCapture())
			{
				SetUiData(npcData, npcData.entity);
				ShowNpcDialog(101);
				return true;
			}
		}
		return false;
	}

	private bool CheckWulingNpc(NPCData npcData)
	{
		if (npcData == null || npcData.touchId != 1240009999)
		{
			return false;
		}
		SetUiData(npcData, npcData.entity);
		if (UIExtraManager.Singleton.GetStartEnable())
		{
			string dialog = "今年的武林大会已然开办，若存与天下群雄争锋，扬名四海之意，可莫要错过这等良机。";
			CustomData(dialog, new List<string> { "参赛", "离开" }, new List<Action> { Join, Exit });
		}
		else
		{
			string dialog2 = "武林大会每年一月开办，倘若错过时辰，便只能等来年了。";
			string lipsName = "离开";
			CustomData(dialog2, lipsName, CloseUI);
		}
		return true;
		void Exit()
		{
			CloseUI();
		}
		void Join()
		{
			UIManager.Instance.OpenUI<UI_Wulin>();
			CloseUI();
		}
	}

	private bool CheckShopWorkNpc(NPCData npcData)
	{
		if (npcData == null || !npcData.IsWorkOnShop)
		{
			return false;
		}
		SetUiData(npcData, npcData.entity);
		Gang_ShowPropertyWorkerLips();
		return true;
	}

	private void ActionDialogDancingGir(int dialogID, bool isAvatar = false, UnityAction callBack = null)
	{
		base.gameObject.SetActive(value: true);
		m_Avatar_obj.SetActive(isAvatar);
		m_optionTran.gameObject.SetActive(value: false);
		NpcDialogData npcDialogData = Singleton<GDataManager>.Instance.dicNpcDialog[dialogID];
		Dictionary<int, NpcDialogLipsData> dicNpcDialogLips = Singleton<GDataManager>.Instance.dicNpcDialogLips;
		string[] lipsId = npcDialogData.lipsID.Split(",");
		m_textTip.TypeText(npcDialogData.dialog, 0.05f, delegate
		{
			m_optionTran.SimplePool(lipsId.Length, delegate(Transform item, int index)
			{
				Text component = item.transform.FindChildByName("TextName").GetComponent<Text>();
				component.color = new Color32(0, 0, 0, byte.MaxValue);
				component.text = dicNpcDialogLips[int.Parse(lipsId[index])].name;
				Button component2 = item.transform.GetComponent<Button>();
				component2.interactable = true;
				component2.onClick.RemoveAllListeners();
				component2.onClick.AddListener(delegate
				{
					string succParam = dicNpcDialogLips[int.Parse(lipsId[index])].succParam;
					string succValue = dicNpcDialogLips[int.Parse(lipsId[index])].succValue;
					object o = m_nPCData;
					object o2 = Singleton<GDataManager>.Instance.playerData;
					FunTool.ParamChange(succParam, succValue, in o, in o2);
					if (callBack != null)
					{
						callBack?.Invoke();
					}
					else if (dicNpcDialogLips[int.Parse(lipsId[index])].succDialog != 0)
					{
						ActionDialogDancingGir(dicNpcDialogLips[int.Parse(lipsId[index])].succDialog);
					}
					else
					{
						string fun = dicNpcDialogLips[int.Parse(lipsId[index])].fun;
						if (!string.IsNullOrEmpty(fun))
						{
							typeof(NpcTalk).GetMethod(fun)?.Invoke(this, null);
						}
					}
				});
			});
			m_optionTran.gameObject.SetActive(value: true);
		});
	}

	public void ActionDialogRecitePoetry()
	{
		m_optionTran.gameObject.SetActive(value: false);
		StringBuilder stringBuilder = new StringBuilder();
		int type = UnityEngine.Random.Range(1, 5);
		List<int> list = new List<int>();
		PoetryConfig randomPoetryConfig = GetRandomPoetryConfig(type, question: true, list);
		List<string> list2 = randomPoetryConfig.TxtContent.ToStringList();
		int index = UnityEngine.Random.Range(0, list2.Count);
		List<string> result = new List<string>();
		list.Add(randomPoetryConfig.ID);
		for (int i = 0; i < list2.Count; i++)
		{
			if (i == index)
			{
				result.Add(list2[i]);
				stringBuilder.Append("___________, ");
				continue;
			}
			string text = ((i == list2.Count - 1) ? "。" : ", ");
			stringBuilder.Append(list2[i] + text);
			PoetryConfig randomPoetryConfig2 = GetRandomPoetryConfig(type, question: false, list);
			if (randomPoetryConfig2 != null)
			{
				result.Add(randomPoetryConfig2.TxtContent.ToStringList()[index]);
				list.Add(randomPoetryConfig2.ID);
			}
		}
		m_textTip.TypeText(stringBuilder.ToString(), 0.05f, delegate
		{
			m_optionTran.SimplePool(result.Count, delegate(Transform item, int lipsIndex)
			{
				Text component = item.transform.FindChildByName("TextName").GetComponent<Text>();
				component.color = new Color32(0, 0, 0, byte.MaxValue);
				component.text = result[lipsIndex];
				Button component2 = item.transform.GetComponent<Button>();
				component2.interactable = true;
				component2.onClick.RemoveAllListeners();
				component2.onClick.AddListener(delegate
				{
					int dialogID = ((lipsIndex == index) ? 407 : 405);
					ShowNpcDialog(dialogID);
				});
			});
			m_optionTran.gameObject.SetActive(value: true);
		});
	}

	public void EndBathEvent()
	{
		UIManager.Instance.CutTo(Singleton<LanguageManager>.Instance.GetTextByKey("BathTipContentTxt"), delegate
		{
			BrothelNpcData brothelNpcData = GamePlaySingleton<BrothelManager>.Instance.GetBrothelNpcData(m_nPCData.id);
			if (brothelNpcData != null)
			{
				GamePlaySingleton<BrothelManager>.Instance.GeneratorBrothelNpcEntity(brothelNpcData);
			}
			MapManager.Instance.Player.SetRendererEnable(isShow: true);
			GamePlaySingleton<BrothelManager>.Instance.SetNpcFollowState(follow: true);
			CloseUI();
			bathing = false;
		});
	}

	private PoetryConfig GetRandomPoetryConfig(int type, bool question, List<int> randomKey)
	{
		List<PoetryConfig> list = Singleton<GDataManager>.Instance.dicPoetryConfig.Values.ToList().FindAll((PoetryConfig value) => value.Type == type);
		if (question)
		{
			list = list.FindAll((PoetryConfig value) => value.IsQuestion == 1);
		}
		List<PoetryConfig> list2 = list.ToList().FindAll((PoetryConfig value) => !randomKey.Contains(value.ID));
		return list2[UnityEngine.Random.Range(0, list2.Count)];
	}

	private void InitOption(Transform item, string text, UnityAction action, bool interactable = true, UnityEngine.Color color = default(UnityEngine.Color))
	{
		Text component = item.transform.FindChildByName("TextName").GetComponent<Text>();
		component.text = text;
		if (color == default(UnityEngine.Color))
		{
			component.color = new Color32(0, 0, 0, byte.MaxValue);
		}
		else
		{
			component.color = color;
		}
		Button component2 = item.transform.GetComponent<Button>();
		component2.interactable = interactable;
		component2.onClick.RemoveAllListeners();
		component2.onClick.AddListener(action);
	}

	private void ActionDialogEscortCart(EscortCartTalkData talkData)
	{
		EscortCartEntity entity = null;
		if (talkData.cart != null)
		{
			entity = GamePlaySingleton<EscortAgencyManager>.Instance.GetCartEntity(talkData.cart.id);
			if (entity != null)
			{
				entity.IsStop = true;
			}
		}
		switch (talkData.type)
		{
		case EscortCartTalkData.Type.PlayerRob:
			PlayerRobEscortCartTalk(talkData, InitExitOption);
			break;
		case EscortCartTalkData.Type.HandleEscortNpc:
			HandleEscortNpcTalk(talkData, InitExitOption);
			break;
		case EscortCartTalkData.Type.AbandonKill:
			AbandonKillEscortNpcTalk(talkData, InitExitOption);
			break;
		case EscortCartTalkData.Type.GetEscortTask:
			GetEscortCartTaskTalk(talkData, InitExitOption);
			break;
		case EscortCartTalkData.Type.NpcRob:
			NpcRobEscortCartTalk(talkData);
			break;
		case EscortCartTalkData.Type.HandleRobNpc:
			HandleRobNpcTalk(talkData);
			break;
		}
		void InitExitOption(Transform item, string text)
		{
			InitOption(item, text, delegate
			{
				CloseUI();
				if (talkData.cart != null && entity != null)
				{
					entity.IsStop = false;
				}
			});
		}
	}

	private void PlayerRobEscortCartTalk(EscortCartTalkData talkData, Action<Transform, string> initExitOptionCallback)
	{
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("PlayerRobEscortCartTalk");
		m_textTip.TypeText(textByKey, 0.05f, delegate
		{
			m_optionTran.SimplePool(2, delegate(Transform item, int index)
			{
				switch (index)
				{
				case 0:
					InitOption(item, Singleton<LanguageManager>.Instance.GetTextByKey("PlayerRobEscortCartTalkOption0"), delegate
					{
						CloseUI();
						EscortCart cart = talkData.cart;
						GamePlaySingleton<EscortAgencyManager>.Instance.PlayerRobCart(cart.id);
					});
					break;
				case 1:
					initExitOptionCallback?.Invoke(item, Singleton<LanguageManager>.Instance.GetTextByKey("PlayerRobEscortCartTalkOption1"));
					break;
				}
			});
			m_optionTran.gameObject.SetActive(value: true);
		});
	}

	private void HandleEscortNpcTalk(EscortCartTalkData talkData, Action<Transform, string> initExitOptionCallback)
	{
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("HandleEscortNpcTalk");
		m_textTip.TypeText(textByKey, 0.05f, delegate
		{
			m_optionTran.SimplePool(3, delegate(Transform item, int index)
			{
				string text = string.Empty;
				switch (index)
				{
				case 0:
					text = Singleton<LanguageManager>.Instance.GetTextByKey("HandleEscortNpcTalkOption0");
					break;
				case 1:
					text = Singleton<LanguageManager>.Instance.GetTextByKey("HandleEscortNpcTalkOption1");
					break;
				case 2:
					text = (WordManager.Singleton.Open ? "More" : "更多");
					break;
				}
				InitOption(item, text, delegate
				{
					CloseUI();
					switch (index)
					{
					case 0:
					{
						EscortCart cart = talkData.cart;
						GamePlaySingleton<EscortAgencyManager>.Instance.ChangePrestige(cart.agencyId, -cart.TaskLvData.killChangePrestige.escortAgencyPrestige);
						AreaPrestigeHelper.ChangeAreaPrestige(cart.AgencyData.mapId, -cart.TaskLvData.killChangePrestige.areaPrestige);
						GamePlaySingleton<CaptorsManager>.Instance.AddPlayerArrestNum(cart.TaskLvData.killChangePrestige.arrest);
						break;
					}
					case 1:
					{
						EscortCart cart = talkData.cart;
						ScriptTalkData scriptTalkData = new ScriptTalkData(ScriptTalkData.Type.EscortCart)
						{
							escortCartTalkData = new EscortCartTalkData(EscortCartTalkData.Type.AbandonKill, cart, cart.agencyId)
						};
						UIManager.Instance.GetUI<UIMain>().m_npcTalk.SetUiData(cart.escortNpcData, null, isYeWaiBoss: false, captors: false, 0, scriptTalkData);
						break;
					}
					case 2:
					{
						EscortCart cart = talkData.cart;
						m_nPCData = cart.escortNpcData;
						base.gameObject.SetActive(value: true);
						ShowNpcDialog(3403);
						break;
					}
					}
				});
			});
			m_optionTran.gameObject.SetActive(value: true);
		});
	}

	private void AbandonKillEscortNpcTalk(EscortCartTalkData talkData, Action<Transform, string> initExitOptionCallback)
	{
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("AbandonKillEscortNpcTalk");
		m_textTip.TypeText(textByKey, 0.05f, delegate
		{
			m_optionTran.SimplePool(1, delegate(Transform item, int index)
			{
				EscortCart cart = talkData.cart;
				GamePlaySingleton<EscortAgencyManager>.Instance.ChangePrestige(cart.agencyId, -cart.TaskLvData.abandonKillChangePrestige.escortAgencyPrestige);
				AddLove(cart.TaskLvData.abandonKillChangePrestige.love, isAdd: true);
				initExitOptionCallback?.Invoke(item, Singleton<LanguageManager>.Instance.GetTextByKey("AbandonKillEscortNpcOption0"));
			});
			m_optionTran.gameObject.SetActive(value: true);
		});
	}

	private void GetEscortCartTaskTalk(EscortCartTalkData talkData, Action<Transform, string> initExitOptionCallback)
	{
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("GetEscortTaskTalk");
		m_textTip.TypeText(textByKey, 0.05f, delegate
		{
			m_optionTran.SimplePool(2, delegate(Transform item, int index)
			{
				switch (index)
				{
				case 0:
					InitOption(item, Singleton<LanguageManager>.Instance.GetTextByKey("GetEscortTaskTalkOption0"), delegate
					{
						CloseUI();
						GamePlaySingleton<EscortAgencyManager>.Instance.GetEscortTask(talkData.agencyId);
					});
					break;
				case 1:
					initExitOptionCallback?.Invoke(item, Singleton<LanguageManager>.Instance.GetTextByKey("GetEscortTaskTalkOption1"));
					break;
				}
			});
			m_optionTran.gameObject.SetActive(value: true);
		});
	}

	private void NpcRobEscortCartTalk(EscortCartTalkData talkData)
	{
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("NpcRobCartTalk");
		m_textTip.TypeText(textByKey, 0.05f, delegate
		{
			m_optionTran.SimplePool(1, delegate(Transform item, int index)
			{
				InitOption(item, Singleton<LanguageManager>.Instance.GetTextByKey("NpcRobCartTalkOption0"), delegate
				{
					CloseUI();
					GamePlaySingleton<EscortAgencyManager>.Instance.NpcRobCart(talkData.cart.id);
				});
			});
			m_optionTran.gameObject.SetActive(value: true);
		});
	}

	private void HandleRobNpcTalk(EscortCartTalkData talkData)
	{
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("HandleRobNpcTalk");
		m_textTip.TypeText(textByKey, 0.05f, delegate
		{
			m_optionTran.SimplePool(3, delegate(Transform item, int index)
			{
				EscortCartEntity entity = GamePlaySingleton<EscortAgencyManager>.Instance.GetCartEntity(talkData.cart.id);
				string text = string.Empty;
				switch (index)
				{
				case 0:
					text = Singleton<LanguageManager>.Instance.GetTextByKey("HandleRobNpcTalkOption0");
					break;
				case 1:
					text = Singleton<LanguageManager>.Instance.GetTextByKey("HandleRobNpcTalkOption1");
					break;
				case 2:
					text = "更多";
					break;
				}
				InitOption(item, text, delegate
				{
					switch (index)
					{
					case 0:
						Kill();
						UIManager.Instance.GetUI<UIMain>().GoOpenWorldTalk(talkData.cart.robNpcData, entity.robNpcEntity);
						CloseUI();
						break;
					case 1:
						TakeAll();
						CloseUI();
						Singleton<NpcManager>.Instance.DeleteNpcEntity(entity.robNpcEntity);
						break;
					case 2:
						m_nPCData = talkData.cart.robNpcData;
						base.gameObject.SetActive(value: true);
						ShowNpcDialog(3706);
						break;
					}
					talkData.cart.robNpcData = null;
					entity.robNpcEntity = null;
				});
			});
			m_optionTran.gameObject.SetActive(value: true);
		});
	}

	public void EscortCart_GetTask()
	{
		int currMapId = MapManager.Instance.GetCurrMapId();
		foreach (KeyValuePair<int, EscortAgencyData> item in Singleton<GDataManager>.Instance.escortAgencyDataDict)
		{
			if (item.Value.mapId == currMapId)
			{
				GamePlaySingleton<EscortAgencyManager>.Instance.GetEscortTask(item.Value.id);
				break;
			}
		}
	}

	public void Gang_Join()
	{
		int currMapId = MapManager.Instance.GetCurrMapId();
		RuntimeGangData gangByMap = GamePlaySingleton<GangManager>.Instance.GetGangByMap(currMapId);
		if (gangByMap != null)
		{
			string empty = string.Empty;
			if (GamePlaySingleton<GangManager>.Instance.PlayerJoinGang(gangByMap.gangDataId))
			{
				empty = string.Format(GetTextByKey("JoinGangSuccess"), gangByMap.GangName);
			}
			else
			{
				empty = string.Format(GetTextByKey("JoinGangFailed"), gangByMap.GangName);
				CloseUI();
			}
			UIManager.Instance.ShowGetItemAddToList(null, empty, 0L);
		}
	}

	public void Gang_Exit()
	{
		int currMapId = MapManager.Instance.GetCurrMapId();
		RuntimeGangData gangByMap = GamePlaySingleton<GangManager>.Instance.GetGangByMap(currMapId);
		if (gangByMap == null)
		{
			CloseUI();
			return;
		}
		if (Singleton<GDataManager>.Instance.playerData.gangLv == 1)
		{
			UIManager.Instance.ShowGetItemAddToList(null, GetTextByKey("ExitGangFailed_Header"), 0L);
			CloseUI();
			return;
		}
		if (gangByMap.typeOnGroup != GroupGangType.MainGang)
		{
			UIManager.Instance.ShowGetItemAddToList(null, GetTextByKey("ExitGangFailed_SubGang"), 0L);
			CloseUI();
			return;
		}
		string empty = string.Empty;
		if (GamePlaySingleton<GangManager>.Instance.PlayerExitGang())
		{
			empty = string.Format(GetTextByKey("ExitGangSuccess"), gangByMap.GangName);
		}
		else
		{
			empty = string.Format(GetTextByKey("ExitGangFailed"), gangByMap.GangName);
			CloseUI();
		}
		UIManager.Instance.ShowGetItemAddToList(null, empty, 0L);
	}

	public void Gang_Rank()
	{
		int currMapId = MapManager.Instance.GetCurrMapId();
		RuntimeGangData gangByMap = GamePlaySingleton<GangManager>.Instance.GetGangByMap(currMapId);
		if (gangByMap == null)
		{
			return;
		}
		foreach (KeyValuePair<int, GangTask> item in gangByMap.taskDict)
		{
			GangTask value = item.Value;
			if (value.isRankUp && value.state == GangTask.State.Doing)
			{
				UIMain uI = UIManager.Instance.GetUI<UIMain>();
				uI.m_npcTalk.SetUiData(m_nPCData, null);
				uI.m_npcTalk.ShowNpcDialog(443);
				return;
			}
		}
		UIGang.OpenView(gangByMap.gangDataId);
	}

	public void Gang_Shop()
	{
		int currMapId = MapManager.Instance.GetCurrMapId();
		RuntimeGangData gangByMap = GamePlaySingleton<GangManager>.Instance.GetGangByMap(currMapId);
		if (gangByMap != null)
		{
			TipWinData tipWinData = new TipWinData();
			tipWinData.WinStyle = TipWinStyle.WinStyle_Shop;
			tipWinData.PrefabName = "UIShopShow";
			tipWinData.CansNum = gangByMap.gangDataId;
			tipWinData.CansNum_1 = 2f;
			tipWinData.CansName = m_nPCData.avatarName;
			tipWinData.CansName_1 = m_nPCData.name;
			tipWinData.NpcData = m_nPCData;
			EventSystem.Fire(EventName.OnCommonTipsShowOther, tipWinData);
		}
	}

	public void Gang_Task()
	{
		int currMapId = MapManager.Instance.GetCurrMapId();
		RuntimeGangData gangByMap = GamePlaySingleton<GangManager>.Instance.GetGangByMap(currMapId);
		if (gangByMap != null)
		{
			RuntimeGangData mainGang = GangGroup.Get(gangByMap).GetMainGang();
			UIManager.Instance.OpenUI("UIGangTask").GetComponent<UIGangTask>().RefreshView(mainGang.gangDataId);
		}
	}

	public void Gang_StationTouch(int stationMapId)
	{
		touchParam = stationMapId;
		base.gameObject.SetActive(value: true);
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		RuntimeGangData gangByMap = GamePlaySingleton<GangManager>.Instance.GetGangByMap(stationMapId);
		string text = gangByMap.StationData.name;
		if (gangByMap.isDisuse)
		{
			CustomData(GetTextByKey("GangCreateTouchDialog_Disuse", gangByMap.NameWithRelation), new string[1] { GetTextByKey("Exit") }, new string[1] { "CloseUI" });
		}
		else if (gangByMap.canCreate)
		{
			if (gangByMap.isEmpty)
			{
				CustomData(GetTextByKey("GangCreateTouchDialog_CanCreate_Empty", text), new string[2]
				{
					GetTextByKey("GangCreate"),
					GetTextByKey("Exit")
				}, new string[2] { "Gang_GoCreate", "CloseUI" });
			}
			else if (gangByMap.IsPlayOwn && gangByMap.typeOnGroup == GroupGangType.MainGang)
			{
				CustomData(GetTextByKey("GangCreateTouchDialog_CanCreate_PlayOwn", gangByMap.NameWithGroupType), new string[2]
				{
					GetTextByKey("GangDissolve"),
					GetTextByKey("Exit")
				}, new string[2] { "Gang_GoDissolve", "CloseUI" });
			}
			else if (GangGroup.IsSameGangGroup(gangByMap.gangDataId, playerData.gang))
			{
				CustomData(GetTextByKey("GangCreateTouchDialog_PlayJoin", gangByMap.NameWithRelation), new string[1] { GetTextByKey("Exit") }, new string[1] { "CloseUI" });
			}
			else
			{
				CustomData(GetTextByKey("GangCreateTouchDialog_CanCreate_Other", gangByMap.NameWithRelation), new string[1] { GetTextByKey("Exit") }, new string[1] { "CloseUI" });
			}
		}
		else if (GangGroup.IsSameGangGroup(gangByMap.gangDataId, playerData.gang))
		{
			if (playerData.IsGangRuler && gangByMap.typeOnGroup == GroupGangType.MainGang)
			{
				CustomData(GetTextByKey("GangCreateTouchDialog_PlayJoin", gangByMap.NameWithGroupType), new string[2]
				{
					GetTextByKey("GangDissolve"),
					GetTextByKey("Exit")
				}, new string[2] { "Gang_GoDissolve", "CloseUI" });
			}
			else
			{
				CustomData(GetTextByKey("GangCreateTouchDialog_PlayJoin", gangByMap.NameWithGroupType), GetTextByKey("Exit"), CloseUI);
			}
		}
		else if (playerData.IsGangRuler)
		{
			CustomData(GetTextByKey("GangCreateTouchDialog_Other", gangByMap.NameWithRelation), new string[2]
			{
				GetTextByKey("GangCreateTouchAttckLips_Other"),
				GetTextByKey("Exit")
			}, new string[2] { "Gang_GroupBattleConfirm", "CloseUI" }, new List<object[]>
			{
				new object[1] { gangByMap },
				null
			});
		}
		else
		{
			CustomData(GetTextByKey("GangCreateTouchDialog_Other", gangByMap.NameWithRelation), GetTextByKey("Exit"), CloseUI);
		}
	}

	public void Gang_GroupBattleConfirm(RuntimeGangData gang)
	{
		int num = 2;
		string[] array = new string[num];
		string[] array2 = new string[num];
		List<object[]> list = new List<object[]>();
		for (int i = 0; i < num; i++)
		{
			if (i == num - 1)
			{
				array[i] = "再做筹备";
				array2[i] = "CloseUI";
				list.Add(null);
			}
			else
			{
				array[i] = "决战（全体成员参与）";
				array2[i] = "Gang_TryGroupBattle";
				list.Add(new object[1] { gang });
			}
		}
		NPCData nPCData = GangGroup.Get(gang).GetHeader() as NPCData;
		string textByKey = GetTextByKey("GangGroupBattleDialog", gang.GangName);
		int num2 = touchParam;
		touchParam = 0;
		SetUiData(nPCData, nPCData?.entity);
		CustomData(textByKey, array, array2, list);
		touchParam = num2;
	}

	public void Gang_TryGroupBattle(RuntimeGangData gang)
	{
		GangGroup myGangGroup = Singleton<GDataManager>.Instance.playerData.GetMyGangGroup();
		GangGroup gangGroup = GangGroup.Get(gang);
		List<GangGroup> list = GangGroup.GenGroupBattleAidTeam(myGangGroup, gangGroup);
		List<NPCData> list2 = new List<NPCData>();
		if (list.Count == 0)
		{
			Gang_GroupBattle(gang, list2);
			return;
		}
		foreach (GangGroup item in list)
		{
			list2.AddRange(item.GetMainGang()?.GetAllGroupBattleNpcMember());
		}
		string text = string.Join("、", list.Select((GangGroup g) => g.Name));
		string textByKey = GetTextByKey("GangGroupBattleAidTeamDialog", myGangGroup.Name, text, gangGroup.Name);
		CustomData(textByKey, new string[1] { "决战" }, new string[1] { "Gang_GroupBattle" }, new List<object[]> { new object[2] { gang, list2 } });
	}

	public void Gang_GroupBattle(RuntimeGangData gang, List<NPCData> groupTeamNpcs)
	{
		NPCData npcHeader = GangGroup.Get(gang).GetHeader() as NPCData;
		GangGroup.DoGroupBattle(gang, groupTeamNpcs, delegate(bool win)
		{
			GangGroup group_player = Singleton<GDataManager>.Instance.playerData.GetMyGangGroup();
			GangGroup group_target = GangGroup.Get(gang);
			touchParam = 0;
			SetUiData(npcHeader, npcHeader?.entity);
			if (win)
			{
				if (gang.typeOnGroup == GroupGangType.MainGang)
				{
					string textByKey = GetTextByKey("GangGroupBattleEndDialog_Win_MainGang");
					List<string> lipsName = new List<string>
					{
						GetTextByKey("GangGroupBattleEndWinLips_Dependcy", group_target.Name),
						GetTextByKey("GangGroupBattleEndWinLips_Merge", group_target.Name)
					};
					List<Action> actions = new List<Action> { TryDependcy, Merge };
					CustomData(textByKey, lipsName, actions);
				}
				else
				{
					string textByKey2 = GetTextByKey("lipsName", group_target.Name, gang.NameWithCityAndGroupType);
					CustomData(GetTextByKey("GangGroupBattleEndDialog_Win_SubGang"), textByKey2, delegate
					{
						group_player.MergeGroup(gang);
						CloseUI();
					});
				}
			}
			else if (FunTool.Prob(50))
			{
				CustomData(GetTextByKey("GangGroupBattleEndDialog_Lose_Kill"), GetTextByKey("GiveUp"), ExitGame);
			}
			else
			{
				CustomData(GetTextByKey("GangGroupBattleEndDialog_Lose_Letgo"), GetTextByKey("Exit"), delegate
				{
					group_target.MergeGroup(group_player.GetMainGang());
					CloseUI();
				});
			}
			void Merge()
			{
				CustomData(GetTextByKey("GangGroupBattleEndDialog_Win_MainGang_Merge"), GetTextByKey("GangGroupBattleEndWinLips_DealwithHeader", npcHeader.GetOriginName()), delegate
				{
					group_player.MergeGroup(gang);
					DealWithHeader();
				});
			}
			void TryDependcy()
			{
				if (FunTool.Prob(50))
				{
					CustomData(GetTextByKey("GangGroupBattleEndDialog_Win_MainGang_Dependcy_Agree"), GetTextByKey("GangGroupBattleEndWinLips_DependcyConfirm"), delegate
					{
						group_player.AddDependcy(group_target);
						CloseUI();
					});
				}
				else
				{
					CustomData(GetTextByKey("GangGroupBattleEndDialog_Win_MainGang_Dependcy_Refuse"), GetTextByKey("GangGroupBattleEndWinLips_MergeConfirm", group_target.Name), delegate
					{
						Merge();
					});
				}
			}
		});
		void Capture()
		{
			if (npcHeader != null)
			{
				gang.CaptivityMember(npcHeader);
			}
			npcHeader?.PlayerLoveToValue(-100);
			CloseUI();
		}
		void DealWithHeader()
		{
			string textByKey = GetTextByKey("GangGroupBattleEndDialog_Win_MainGang_Header");
			List<string> lipsName = new List<string>
			{
				GetTextByKey("GangGroupBattleEndGangHearLips_Kill"),
				GetTextByKey("GangGroupBattleEndGangHearLips_Release"),
				GetTextByKey("GangGroupBattleEndGangHearLips_Capture")
			};
			List<Action> actions = new List<Action> { Kill, Release, Capture };
			CustomData(textByKey, lipsName, actions);
		}
		void Kill()
		{
			npcHeader?.PlayerLoveToValue(-100);
			npcHeader?.Kill();
			CloseUI();
		}
		void Release()
		{
			npcHeader?.PlayerLoveToValue(-50);
			CloseUI();
		}
	}

	public void Gang_MineTouch(int mineId)
	{
		GangPropertyInfo info = GangGroup.GetPropertyInfo(mineId);
		GangGroup gangGroup = GangGroup.Get(GamePlaySingleton<GangManager>.Instance.GetGangById(info.gangId));
		touchParam = mineId;
		base.gameObject.SetActive(value: true);
		GangGroup myGangGroup = Singleton<GDataManager>.Instance.playerData.GetMyGangGroup();
		bool flag = myGangGroup?.IsOwnProperty(info.id) ?? false;
		string dialog = ((gangGroup == null) ? info.GetName() : GetTextByKey("GangMinePropertyTouchDesc_GangOwn", gangGroup.Name));
		if (flag || myGangGroup == null)
		{
			CustomData(dialog, GetTextByKey("Exit"), CloseUI);
			return;
		}
		List<string> lipsName = new List<string>
		{
			GetTextByKey("GangPropertyOccupyLipsName"),
			GetTextByKey("Exit")
		};
		List<Action> actions = new List<Action>
		{
			delegate
			{
				PlayerAttackProperty(info);
			},
			CloseUI
		};
		CustomData(dialog, lipsName, actions);
	}

	public void Gang_GoCreate()
	{
		int mapId = touchParam;
		UIGangCreate.OpenView(GamePlaySingleton<GangManager>.Instance.GetGangByMap(mapId));
		CloseUI();
	}

	public void Gang_GoDissolve()
	{
		int mapId = touchParam;
		RuntimeGangData gang = GamePlaySingleton<GangManager>.Instance.GetGangByMap(mapId);
		if (gang != null)
		{
			GangGroup group = GangGroup.Get(gang);
			UIManager.Instance.ShowUI<UITip>().ShowTip("", GetTextByKey("GangDissolveConfirmTip", gang.GangName), delegate
			{
				group.Dissolve();
				UIManager.Instance.ShowGetItemAddToList(null, GetTextByKey("GangDissolveTip", gang.GangName), 0L);
				CloseUI();
			}, null);
		}
	}

	public void Gang_ShowPropertyWorkerLips()
	{
		base.gameObject.SetActive(value: true);
		string textByKey = GetTextByKey("GangShopPartnerWorkDialog_Worker");
		List<string> list = new List<string>();
		list.Add(GetTextByKey("GangShopWorkLips_PartnerCancel", m_nPCData.GetOriginName()));
		list.Add(GetTextByKey("Exit"));
		List<string> lipsName = list;
		GangPropertyInfo info = GangGroup.GetPropertyInfo(m_nPCData.workOnShopId);
		List<Action> actions = new List<Action>
		{
			delegate
			{
				GangPropertyWork_PartnerSet(info, null);
			},
			CloseUI
		};
		CustomData(textByKey, lipsName, actions);
	}

	public void GangPropertyWork_PartnerSet(GangPropertyInfo info, NPCData npc)
	{
		CloseUI();
		info.SetWorker(npc);
	}

	public void KillerOrg_FindNpc()
	{
		Debug.LogError("KillerOrg_FindNpc");
	}

	public void KillerOrg_KillNpc()
	{
		Debug.LogError("KillerOrg_KillNpc");
	}

	public void KillerOrg_JoinOrg()
	{
		Debug.LogError("KillerOrg_JoinOrg");
	}

	public void KillerOrg_Shop()
	{
		Debug.LogError("KillerOrg_Shop");
	}

	private void ActionDialogPrison(PrisonTalkData talkData)
	{
		switch (talkData.type)
		{
		case PrisonTalkData.Type.CellDoor:
			TalkToCellDoor(talkData);
			break;
		case PrisonTalkData.Type.CellDoorOutSide:
			TalkToCellDoorOutside(talkData);
			break;
		case PrisonTalkData.Type.PrisonGuard:
			TalkToPrisonGuard(talkData);
			break;
		case PrisonTalkData.Type.BuyPrisonKey:
			BuyPrisonKeyTalk(talkData);
			break;
		case PrisonTalkData.Type.PrisonGuard_Catch:
			PrisonGuardCatchTalk(talkData);
			break;
		case PrisonTalkData.Type.LastMeal:
			LastMealTalk(talkData);
			break;
		case PrisonTalkData.Type.BeforeExecution:
			BeforeExecutionTalk(talkData);
			break;
		case PrisonTalkData.Type.NpcBreakExecution:
			NpcBreakExecutionTalk(talkData);
			break;
		case PrisonTalkData.Type.AfterExecution:
			AfterExecutionTalk(talkData);
			break;
		case PrisonTalkData.Type.PlayerBreakExecution:
			PlayerBreakExecutionTalk(talkData);
			break;
		case PrisonTalkData.Type.PlayerBreakExecution_GiveWeapon:
			PlayerBreakExecutionGiveWeaponTalk(talkData);
			break;
		case PrisonTalkData.Type.Box:
			break;
		}
	}

	private void TalkToCellDoor(PrisonTalkData talkData)
	{
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("CellDoorTalk");
		m_textTip.TypeText(textByKey, 0.05f, delegate
		{
			m_optionTran.SimplePool(2, delegate(Transform item, int index)
			{
				string text = string.Empty;
				switch (index)
				{
				case 0:
					text = Singleton<LanguageManager>.Instance.GetTextByKey("CellDoorTalkOption0");
					break;
				case 1:
					text = Singleton<LanguageManager>.Instance.GetTextByKey("CellDoorTalkOption1");
					break;
				}
				bool interactable = true;
				UnityEngine.Color color = default(UnityEngine.Color);
				if (index == 1 && !Singleton<GDataManager>.Instance.playerData.havePrisonCellKey)
				{
					interactable = false;
					color = UnityEngine.Color.gray;
				}
				InitOption(item, text, delegate
				{
					CloseUI();
					int id = talkData.id;
					PrisonCellData prisonCellData = Singleton<GDataManager>.Instance.prisonCellDataDict[id];
					switch (index)
					{
					case 0:
					{
						CaptorsData captorsData = GamePlaySingleton<PrisonManager>.Instance.GetPrisonGuardData();
						if (captorsData == null)
						{
							UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("CallPrisonGuardFailedTips"), 0L);
						}
						else
						{
							NpcEntity entity = Singleton<NpcManager>.Instance.GetNpcEntity(captorsData.npcData);
							entity.targetCaptorsData = null;
							Point cellDoorOutsidePos2 = GamePlaySingleton<PrisonManager>.Instance.GetCellDoorOutsidePos(prisonCellData.pos);
							Point[] points = MapManager.Instance.RunToTileViewNpcEntity(entity.GetPoint(), cellDoorOutsidePos2);
							entity.MovePath(points, NpcMoveType.Walk, delegate
							{
								GamePlaySingleton<PrisonManager>.Instance.isCallingPrisonGuard = false;
								talkData.type = PrisonTalkData.Type.PrisonGuard;
								talkData.captorsData = captorsData;
								ScriptTalkData scriptTalkData = new ScriptTalkData(ScriptTalkData.Type.Prison)
								{
									prisonTalkData = talkData
								};
								SetUiData(captorsData.npcData, entity, isYeWaiBoss: false, captors: false, 0, scriptTalkData);
							});
							string text2 = captorsData.npcData.name.Replace("\n" + Singleton<LanguageManager>.Instance.GetTextByKey("CaptorsName"), string.Empty);
							string textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey("CallPrisonGuardTips", text2);
							UIManager.Instance.ShowGetItemAddToList(null, textByKey2, 0L);
							GamePlaySingleton<PrisonManager>.Instance.isCallingPrisonGuard = true;
						}
						break;
					}
					case 1:
						if (GamePlaySingleton<PrisonManager>.Instance.isCallingPrisonGuard)
						{
							string textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey("ExitCelFailedTips");
							UIManager.Instance.ShowGetItemAddToList(null, textByKey2, 0L);
						}
						else
						{
							ImprisonInfo playerImprisonInfo = GamePlaySingleton<PrisonManager>.Instance.PlayerImprisonInfo;
							GamePlaySingleton<CaptorsManager>.Instance.AddPlayerArrestNum(GamePlaySingleton<PrisonManager>.Instance.PlayerImprisonInfo.recordArrestNum);
							prisonCellData = Singleton<GDataManager>.Instance.prisonCellDataDict[id];
							Point cellDoorOutsidePos = GamePlaySingleton<PrisonManager>.Instance.GetCellDoorOutsidePos(prisonCellData.pos);
							GameManager.Instance.SetPlayerPos(cellDoorOutsidePos.X, cellDoorOutsidePos.Y, null);
							foreach (NPCData item in Singleton<GDataManager>.Instance.playerData.m_TeamNpc)
							{
								item.StopAction(finish: false);
								item.SetPoint(cellDoorOutsidePos, 0, warpEntity: true);
							}
							Singleton<GDataManager>.Instance.playerData.havePrisonCellKey = false;
							GamePlaySingleton<PrisonManager>.Instance.ExitCell(id, playerImprisonInfo.npcId);
							string textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey("ExitCellTips");
							UIManager.Instance.ShowGetItemAddToList(null, textByKey2, 0L);
						}
						break;
					}
				}, interactable, color);
			});
			m_optionTran.gameObject.SetActive(value: true);
		});
	}

	private void TalkToCellDoorOutside(PrisonTalkData talkData)
	{
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("CellDoorOutsideTalk");
		m_textTip.TypeText(textByKey, 0.05f, delegate
		{
			m_optionTran.SimplePool(1, delegate(Transform item, int index)
			{
				string textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey("CellDoorOutsideTalkOption0");
				InitOption(item, textByKey2, delegate
				{
					CloseUI();
					List<ImprisonInfo> imprisonInfoList = GamePlaySingleton<PrisonManager>.Instance.GetImprisonInfoList(talkData.id);
					for (int num = imprisonInfoList.Count - 1; num >= 0; num--)
					{
						ImprisonInfo imprisonInfo = imprisonInfoList[num];
						NPCData npcData = FunTool.GetNpcData(imprisonInfo.npcId);
						GamePlaySingleton<PrisonManager>.Instance.NPCReturn(imprisonInfo, isPrisonBreak: true);
						m_nPCData = npcData;
						PrisonSettingData prisonSettingData = Singleton<GDataManager>.Instance.prisonSettingData;
						AddLove(prisonSettingData.breakPrisonAddValue.love, isAdd: true);
						m_nPCData = null;
						GamePlaySingleton<CaptorsManager>.Instance.AddPlayerArrestNum(prisonSettingData.breakPrisonAddValue.arrest);
						string textByKey3 = Singleton<LanguageManager>.Instance.GetTextByKey("DestroyCellDoorLockTips", npcData.name);
						UIManager.Instance.ShowGetItemAddToList(null, textByKey3, 0L);
						PrisonManager.NpcRandomExecutionInfo npcRandomExecutionInfo = Singleton<GDataManager>.Instance.playerData.npcRandomExecutionInfo;
						if (npcRandomExecutionInfo != null && npcRandomExecutionInfo.npcId == imprisonInfo.npcId)
						{
							Singleton<GDataManager>.Instance.playerData.npcRandomExecutionInfo = null;
							break;
						}
					}
				});
			});
			m_optionTran.gameObject.SetActive(value: true);
		});
	}

	private void TalkToPrisonGuard(PrisonTalkData talkData)
	{
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("PrisonGuardTalk");
		m_textTip.TypeText(textByKey, 0.05f, delegate
		{
			m_optionTran.SimplePool(5, delegate(Transform item, int index)
			{
				if (index == 1)
				{
					item.gameObject.SetActive(value: false);
				}
				else
				{
					PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
					PrisonSettingData prisonSettingData = Singleton<GDataManager>.Instance.prisonSettingData;
					PrisonCellData prisonCellData = Singleton<GDataManager>.Instance.prisonCellDataDict[talkData.id];
					int price = 0;
					bool interactable = true;
					UnityEngine.Color color = default(UnityEngine.Color);
					string text = string.Empty;
					switch (index)
					{
					case 0:
						price = prisonSettingData.buyPrisonKeyPrice;
						text = Singleton<LanguageManager>.Instance.GetTextByKey("PrisonGuardTalkOption0", NumTool.GetGoldShow(price));
						if (playerData.sliver < price || playerData.havePrisonCellKey)
						{
							interactable = false;
							color = UnityEngine.Color.gray;
						}
						break;
					case 1:
					{
						price = prisonSettingData.buyPrisonBoxItemPrice;
						text = Singleton<LanguageManager>.Instance.GetTextByKey("PrisonGuardTalkOption1", NumTool.GetGoldShow(price));
						List<MyItemData> depotItemDataList = playerData.GetDepotItemDataList(prisonCellData.prisonId);
						List<MyEuipData> depotEuipDataList = playerData.GetDepotEuipDataList(prisonCellData.prisonId);
						if (Singleton<GDataManager>.Instance.playerData.sliver < price || (depotItemDataList.Count == 0 && depotEuipDataList.Count == 0))
						{
							interactable = false;
							color = UnityEngine.Color.gray;
						}
						break;
					}
					case 2:
					{
						text = Singleton<LanguageManager>.Instance.GetTextByKey("PrisonGuardTalkOption2");
						string textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey("UnOpen");
						text = text + "(" + textByKey2 + ")";
						interactable = false;
						color = UnityEngine.Color.gray;
						break;
					}
					case 3:
					{
						text = Singleton<LanguageManager>.Instance.GetTextByKey("PrisonGuardTalkOption3");
						string textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey("UnOpen");
						text = text + "(" + textByKey2 + ")";
						interactable = false;
						color = UnityEngine.Color.gray;
						break;
					}
					case 4:
						text = Singleton<LanguageManager>.Instance.GetTextByKey("Cancel");
						break;
					}
					InitOption(item, text, delegate
					{
						CloseUI();
						if (index != 0)
						{
							m_npcEntity.targetCaptorsData = talkData.captorsData;
							m_npcEntity.ContinueGoOnPatrolPath();
						}
						switch (index)
						{
						case 0:
						{
							Singleton<GDataManager>.Instance.playerData.havePrisonCellKey = true;
							Singleton<PlayerDataManager>.Instance.ChangeCurrency(CurrencyStyle.CurrencyStyle_Sliver, -price);
							if (m_nPCData != null)
							{
								m_nPCData.goldCoin += price;
							}
							string textByKey3 = Singleton<LanguageManager>.Instance.GetTextByKey("BuyPrisonKeyTips");
							UIManager.Instance.ShowGetItemAddToList(null, textByKey3, 0L);
							textByKey3 = Singleton<LanguageManager>.Instance.GetTextByKey("TakePlayerAllItemTips");
							UIManager.Instance.ShowGetItemAddToList(null, textByKey3, 0L);
							NpcEntity npcEntity = Singleton<NpcManager>.Instance.GetNpcEntity(talkData.captorsData.npcData);
							talkData.type = PrisonTalkData.Type.BuyPrisonKey;
							ScriptTalkData scriptTalkData = new ScriptTalkData(ScriptTalkData.Type.Prison)
							{
								prisonTalkData = talkData
							};
							SetUiData(talkData.captorsData.npcData, npcEntity, isYeWaiBoss: false, captors: false, 0, scriptTalkData);
							break;
						}
						case 1:
						{
							Singleton<PlayerDataManager>.Instance.ChangeCurrency(CurrencyStyle.CurrencyStyle_Sliver, -price);
							if (m_nPCData != null)
							{
								m_nPCData.goldCoin += price;
							}
							string textByKey3 = Singleton<LanguageManager>.Instance.GetTextByKey("BuyPrisonBoxItemTips");
							UIManager.Instance.ShowGetItemAddToList(null, textByKey3, 0L);
							GamePlaySingleton<PrisonManager>.Instance.GivePlayerAllTakeItem();
							break;
						}
						case 2:
						case 3:
						case 4:
							break;
						}
					}, interactable, color);
				}
			});
			m_optionTran.gameObject.SetActive(value: true);
		});
	}

	private void BuyPrisonKeyTalk(PrisonTalkData talkData)
	{
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("BuyPrisonKeyTalk");
		m_textTip.TypeText(textByKey, 0.05f, delegate
		{
			m_optionTran.SimplePool(1, delegate(Transform item, int index)
			{
				string textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey("Exit");
				InitOption(item, textByKey2, delegate
				{
					CloseUI();
					m_npcEntity.targetCaptorsData = talkData.captorsData;
					m_npcEntity.ContinueGoOnPatrolPath();
				});
			});
			m_optionTran.gameObject.SetActive(value: true);
		});
	}

	private void PrisonGuardCatchTalk(PrisonTalkData talkData)
	{
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("PrisonGuardCatchTalk");
		m_textTip.TypeText(textByKey, 0.05f, delegate
		{
			m_optionTran.SimplePool(1, delegate(Transform item, int index)
			{
				string textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey("PrisonGuardCatchTalkOption0");
				InitOption(item, textByKey2, delegate
				{
					GamePlaySingleton<CaptorsManager>.Instance.BattleCaptors(talkData.captorsData, delegate(bool isWin)
					{
						if (isWin)
						{
							GamePlaySingleton<CaptorsManager>.Instance.KillCaptors(talkData.captorsData);
						}
						else
						{
							m_npcEntity.targetCaptorsData = talkData.captorsData;
							m_npcEntity.ContinueGoOnPatrolPath();
							int num = (int)((float)Singleton<GDataManager>.Instance.playerData.ArrestNum * 0.5f);
							GamePlaySingleton<CaptorsManager>.Instance.AddPlayerArrestNum(num);
							int currMapId = MapManager.Instance.GetCurrMapId();
							MapConfig mapConfig = Singleton<GDataManager>.Instance.dicMapConfig[currMapId];
							GamePlaySingleton<PrisonManager>.Instance.PlayerImprison(mapConfig.归属父地图);
						}
					});
				});
			});
			m_optionTran.gameObject.SetActive(value: true);
		});
	}

	private void LastMealTalk(PrisonTalkData talkData)
	{
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("LastMealTalk");
		m_textTip.TypeText(textByKey, 0.05f, delegate
		{
			m_optionTran.SimplePool(1, delegate(Transform item, int index)
			{
				string textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey("LastMealOption0");
				InitOption(item, textByKey2, delegate
				{
					CloseUI();
					GamePlaySingleton<PrisonManager>.Instance.ExecutePlayerDeathPenalty(talkData.captorsData.npcData);
				});
			});
			m_optionTran.gameObject.SetActive(value: true);
		});
	}

	private void BeforeExecutionTalk(PrisonTalkData talkData)
	{
		List<int> npcIdList = GamePlaySingleton<PrisonManager>.Instance.RandomBreakExecutionNpcIdList(talkData.teamNpcIdList.ToHashSet());
		_ = npcIdList.Count;
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("BeforeExecutionTalk");
		m_textTip.TypeText(textByKey, 0.05f, delegate
		{
			m_optionTran.SimplePool(2, delegate(Transform item, int index)
			{
				string text = string.Empty;
				switch (index)
				{
				case 0:
					text = Singleton<LanguageManager>.Instance.GetTextByKey("BeforeExecutionTalkOption0");
					break;
				case 1:
					text = Singleton<LanguageManager>.Instance.GetTextByKey("BeforeExecutionTalkOption1");
					break;
				}
				InitOption(item, text, delegate
				{
					CloseUI();
					switch (index)
					{
					case 0:
					{
						foreach (int teamNpcId in talkData.teamNpcIdList)
						{
							NPCData npcData = FunTool.GetNpcData(teamNpcId);
							Singleton<PlayerDataManager>.Instance.PlayerTeamChange(teamNpcId, inTeam: true, npcData, null, npcData.IsJuQing());
						}
						talkData.type = PrisonTalkData.Type.NpcBreakExecution;
						talkData.breakExecutionNpcIdList = npcIdList;
						ScriptTalkData scriptTalkData = new ScriptTalkData(ScriptTalkData.Type.Prison)
						{
							prisonTalkData = talkData
						};
						NPCData npcData2 = FunTool.GetNpcData(npcIdList[0]);
						SetUiData(npcData2, null, isYeWaiBoss: false, captors: false, 0, scriptTalkData);
						break;
					}
					case 1:
					{
						talkData.type = PrisonTalkData.Type.AfterExecution;
						talkData.breakExecutionNpcIdList = npcIdList;
						ScriptTalkData scriptTalkData = new ScriptTalkData(ScriptTalkData.Type.Prison)
						{
							prisonTalkData = talkData
						};
						SetUiData(null, null, isYeWaiBoss: false, captors: false, 0, scriptTalkData);
						break;
					}
					}
				});
			});
			m_optionTran.gameObject.SetActive(value: true);
		});
	}

	private void NpcBreakExecutionTalk(PrisonTalkData talkData)
	{
		bool hasBreakExecutionNpc = talkData.breakExecutionNpcIdList != null && talkData.breakExecutionNpcIdList.Count > 0;
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("BeforeExecutionNpcBreakTalk");
		m_optionTran.gameObject.SetActive(value: false);
		m_textTip.TypeText(textByKey, 0.05f, delegate
		{
			m_optionTran.SimplePool(1, delegate(Transform item, int index)
			{
				string textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey("BeforeExecutionNpcBreakOption0");
				InitOption(item, textByKey2, delegate
				{
					CloseUI();
					if (hasBreakExecutionNpc)
					{
						GamePlaySingleton<PrisonManager>.Instance.TryGiveWeaponToPlayer();
					}
					GamePlaySingleton<PrisonManager>.Instance.EnterExecutionPlayerBattle(talkData.executionPrisonGuardList, talkData.breakExecutionNpcIdList, talkData.recordArrestNum);
				});
			});
			m_optionTran.gameObject.SetActive(value: true);
		});
	}

	private void AfterExecutionTalk(PrisonTalkData talkData)
	{
		bool hasBreakExecutionNpc = talkData.breakExecutionNpcIdList != null && talkData.breakExecutionNpcIdList.Count > 0;
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey(hasBreakExecutionNpc ? "AfterExecutionTalk1" : "AfterExecutionTalk");
		m_textTip.TypeText(textByKey, 0.05f, delegate
		{
			m_optionTran.SimplePool(1, delegate(Transform item, int index)
			{
				string textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey(hasBreakExecutionNpc ? "AfterExecutionTalkOption1" : "AfterExecutionTalkOption0");
				InitOption(item, textByKey2, delegate
				{
					CloseUI();
					if (hasBreakExecutionNpc)
					{
						GamePlaySingleton<PrisonManager>.Instance.TryGiveWeaponToPlayer();
						GamePlaySingleton<PrisonManager>.Instance.EnterExecutionPlayerBattle(talkData.executionPrisonGuardList, talkData.breakExecutionNpcIdList, talkData.recordArrestNum);
					}
					else
					{
						Singleton<GDataManager>.Instance.ExitGame();
					}
				});
			});
			m_optionTran.gameObject.SetActive(value: true);
		});
	}

	private void PlayerBreakExecutionTalk(PrisonTalkData talkData)
	{
		NPCData npcData = FunTool.GetNpcData(Singleton<GDataManager>.Instance.playerData.npcRandomExecutionInfo.npcId);
		Singleton<GDataManager>.Instance.playerData.npcRandomExecutionInfo = null;
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("PlayerBreakExecutionTalk");
		m_optionTran.gameObject.SetActive(value: false);
		m_textTip.TypeText(textByKey, 0.05f, delegate
		{
			m_optionTran.SimplePool(2, delegate(Transform item, int index)
			{
				string text = string.Empty;
				switch (index)
				{
				case 0:
					text = Singleton<LanguageManager>.Instance.GetTextByKey("PlayerBreakExecutionTalkOption0");
					break;
				case 1:
					text = Singleton<LanguageManager>.Instance.GetTextByKey("PlayerBreakExecutionTalkOption1");
					break;
				}
				InitOption(item, text, delegate
				{
					CloseUI();
					switch (index)
					{
					case 0:
					{
						talkData.type = PrisonTalkData.Type.PlayerBreakExecution_GiveWeapon;
						ScriptTalkData scriptTalkData = new ScriptTalkData(ScriptTalkData.Type.Prison)
						{
							prisonTalkData = talkData
						};
						UIManager.Instance.GetUI<UIMain>().m_npcTalk.SetUiData(npcData, null, isYeWaiBoss: false, captors: false, 0, scriptTalkData);
						break;
					}
					case 1:
						npcData.Kill();
						{
							foreach (NpcEntity executionPrisonGuard in talkData.executionPrisonGuardList)
							{
								Singleton<NpcManager>.Instance.DeleteNpcEntity(executionPrisonGuard);
							}
							break;
						}
					}
				});
			});
			m_optionTran.gameObject.SetActive(value: true);
		});
	}

	private void PlayerBreakExecutionGiveWeaponTalk(PrisonTalkData talkData)
	{
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("PlayerBreakExecutionGiveWeaponTalk");
		m_optionTran.gameObject.SetActive(value: false);
		m_textTip.TypeText(textByKey, 0.05f, delegate
		{
			m_optionTran.SimplePool(2, delegate(Transform item, int index)
			{
				string text = string.Empty;
				switch (index)
				{
				case 0:
					text = Singleton<LanguageManager>.Instance.GetTextByKey("PlayerBreakExecutionGiveWeaponTalkOption0");
					break;
				case 1:
					text = Singleton<LanguageManager>.Instance.GetTextByKey("PlayerBreakExecutionGiveWeaponTalkOption1");
					break;
				}
				InitOption(item, text, delegate
				{
					NPCData nPCData = m_nPCData;
					CloseUI();
					switch (index)
					{
					case 0:
						GamePlaySingleton<PrisonManager>.Instance.GetWeaponToNpc(nPCData);
						break;
					}
					GamePlaySingleton<PrisonManager>.Instance.EnterExecutionNpcBattle(nPCData, talkData.executionPrisonGuardList);
				});
			});
			m_optionTran.gameObject.SetActive(value: true);
		});
	}
}
