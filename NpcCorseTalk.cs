using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using GProject;
using IEvent;
using UI.UIRoleAttribute.Data;
using UnityEngine;
using UnityEngine.UI;

public class NpcCorseTalk : MonoBehaviour
{
	[SerializeField]
	[BindField("Talk/TextTip")]
	private Text m_textTip;

	[SerializeField]
	[BindField("ScrollViewOption/Viewport/ContentOption")]
	private Transform m_optionTran;

	[SerializeField]
	[BindField("Talk/Avatar/name")]
	private Text m_name;

	[SerializeField]
	[BindField("Talk/Avatar/love/text")]
	private Text m_loveShow;

	[SerializeField]
	[BindField("Talk/Avatar/Look")]
	private Button m_npcLookBtn;

	[SerializeField]
	[BindField("Talk/Avatar/avatar/CommonRoleAvatar")]
	private SetRoleAvatar m_setRoleAvatar_npc;

	[SerializeField]
	[BindField("Talk")]
	private Button m_skip;

	private NPCData m_nPCData;

	private NpcEntity m_npcEntity;

	public CommonTips tipScout;

	public Toggle toggle_scout;

	private Dictionary<string, ExplainData> exp = Singleton<GDataManager>.Instance.m_explainDataDic;

	private bool cutDoing;

	private int cutDialog;

	public bool HandleEsc()
	{
		if (cutDoing)
		{
			return true;
		}
		if (!base.gameObject.activeInHierarchy)
		{
			return false;
		}
		CloseUI();
		return true;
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

	private void Start()
	{
		m_skip.onClick.AddListener(delegate
		{
			if (m_textTip.IsSkippable())
			{
				m_textTip.SkipTypeText();
			}
		});
		if (m_nPCData != null && m_nPCData.IsJuQing())
		{
			m_npcLookBtn.gameObject.SetActive(value: false);
		}
		m_npcLookBtn.onClick.AddListener(delegate
		{
			if (m_nPCData != null)
			{
				RoleAttributeViewData data = new RoleAttributeViewData
				{
					PageIndex = 0,
					NpcData = m_nPCData,
					OpenType = 2
				};
				UIManager.Instance.OpenUI<UIRoleAttributeNpc>(data);
			}
		});
		InitScoutToggle();
	}

	private void OnEnable()
	{
		if (m_nPCData != null)
		{
			_ = Singleton<GDataManager>.Instance.playerData;
			m_setRoleAvatar_npc.SetData(m_nPCData.avatarName, RoleAvatarShowStrle.WholeBody, m_nPCData.GetRoleAvatarDieSign());
			m_name.text = m_nPCData.name;
			m_loveShow.text = m_nPCData.love.ToString();
			ShowNpcDialog(107);
			MonoSingleton<ResManager>.Instance.InstantiateObjByName(base.transform.FindChildByName("BufferParent"), "MapBufferWin").GetComponent<UIMapBufferWin>().SetUIData(1, m_nPCData);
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
		if ((bool)UIManager.Instance.GetUI<UIMain>())
		{
			UIManager.Instance.GetUI<UIMain>().ShowTalkUI(m_nPCData != null);
		}
		UpdateToggleScout();
		UpdateToggleScoutTip();
	}

	private void OnDisable()
	{
		if ((bool)UIManager.Instance.GetUI<UIMain>())
		{
			UIManager.Instance.GetUI<UIMain>().ShowGamePlayUI();
		}
		if (!(MapManager.Instance == null) && !(MapManager.Instance.curretMapView == null))
		{
			MapManager.CanPlayerRun = true;
			EventSystem.Fire(EventName.CloseTask, arg1: true);
			GameManager.Instance.IsOnEndBattle = false;
			GameManager.Instance.IsOnTalk = false;
			WorldTime.StartTime();
		}
	}

	public void ExitTalk()
	{
		HandleEsc();
	}

	public void SetUiData(NPCData data, NpcEntity npcEntity)
	{
		m_nPCData = data;
		m_npcEntity = npcEntity;
		if (npcEntity.IsMoving())
		{
			npcEntity.StopMove();
			npcEntity.PlayIdle();
			npcEntity.SetDialog(isShow: false);
		}
		base.gameObject.SetActive(value: true);
	}

	public void ShowNpcDialog(int dialogID)
	{
		try
		{
			PlayerData player = Singleton<GDataManager>.Instance.playerData;
			NpcDialogData npcDialogData = Singleton<GDataManager>.Instance.dicNpcDialog[dialogID];
			Dictionary<int, NpcDialogLipsData> dicNpcDialogLips = Singleton<GDataManager>.Instance.dicNpcDialogLips;
			string[] array = npcDialogData.lipsID.Split(",");
			List<int> lipsList = new List<int>();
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
				Vector3 position = m_optionTran.position;
				position.Set(position.x, 0f, position.z);
				m_optionTran.position = position;
				m_optionTran.SimplePool(lipsList.Count, delegate(Transform item, int index)
				{
					NpcDialogLipsData lipsData = dicNpcDialogLips[lipsList[index]];
					bool flag = string.IsNullOrEmpty(lipsData.eParam) || FunTool.ParamCompare(lipsData.eParam, lipsData.eTerm, lipsData.eValue, m_nPCData, player);
					bool isLimit = NpcTalkCDCtrl.IsLimit(lipsData, m_nPCData);
					bool isOnCD = NpcTalkCDCtrl.IsOnCD(lipsData, m_nPCData);
					item.transform.FindChildByName("TextName").GetComponent<Text>().color = ((flag && !isLimit && !isOnCD) ? new Color32(0, 0, 0, byte.MaxValue) : new Color32(113, 113, 113, byte.MaxValue));
					item.transform.FindChildByName("TextName").GetComponent<Text>().text = lipsData.name + (flag ? string.Empty : SplitTips(lipsData));
					item.transform.GetComponent<Button>().interactable = flag;
					item.transform.GetComponent<Image>().raycastTarget = flag;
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
							NpcTalkCDCtrl.LimitTimesTake(lipsData, m_nPCData);
							NpcTalkCDCtrl.CDEnter(lipsData, m_nPCData);
							if (FunTool.MathPorb(lipsData.mathP, lipsData.mathN, lipsData.battle, player, m_nPCData, player.roleAttribute, m_nPCData.roleAttribute))
							{
								if (!string.IsNullOrEmpty(lipsData.fun))
								{
									string[] array3 = lipsData.fun.Split(",");
									foreach (string text4 in array3)
									{
										if (text4.Contains("CutTo"))
										{
											CutTo(text4.Substring(5));
										}
										else
										{
											MatchCollection matchCollection = Regex.Matches(text4, "\\d+");
											if (matchCollection.Count > 0)
											{
												object[] parameters = new object[1] { int.Parse(text4.Substring(matchCollection[0].Index)) };
												GetType().GetMethod(text4.Substring(0, matchCollection[0].Index)).Invoke(this, parameters);
											}
											else
											{
												GetType().GetMethod(text4).Invoke(this, null);
											}
										}
									}
								}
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
							}
							else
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
							}
						}
					});
				});
				m_optionTran.gameObject.SetActive(value: true);
			};
			if (string.IsNullOrEmpty(npcDialogData.dialog))
			{
				lipsAction();
				return;
			}
			string text = (npcDialogData.dialog.All(char.IsDigit) ? FunTool.GetDialog(player, m_nPCData, int.Parse(npcDialogData.dialog)) : npcDialogData.dialog);
			m_optionTran.gameObject.SetActive(value: false);
			string text2 = text;
			if (text.Contains("{0}"))
			{
				text2 = string.Format(text, m_nPCData.name);
			}
			m_textTip.TypeText(text2, 0.05f, delegate
			{
				lipsAction();
			});
		}
		catch (Exception)
		{
			Debug.LogError("NpcDialog Error 异常ID:" + dialogID);
			UIManager.Instance.ShowGetItemAddToList(null, "配表错误 [NpcDialog] ID:" + dialogID, 0L);
		}
	}

	private string SplitTips(NpcDialogLipsData lipsData)
	{
		try
		{
			string format = "({0})";
			PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
			string[] array = lipsData.lipsTips.Split(",");
			string[] array2 = lipsData.eParam.Split(",");
			string[] array3 = lipsData.eTerm.Split(",");
			string[] array4 = lipsData.eValue.Split(",");
			for (int i = 0; i < array2.Length; i++)
			{
				if (!FunTool.ParamCompare(array2[i], array3[i], array4[i], m_nPCData, playerData))
				{
					return string.Format(format, array[i]);
				}
			}
			return string.Empty;
		}
		catch (Exception)
		{
			UIManager.Instance.ShowGetItemAddToList(null, $"Tips Error LipsID:[{lipsData.id}]", 0L);
		}
		return exp["tipsError"].txt;
	}

	private string GetTip(string tip, bool isNpc)
	{
		string text = Singleton<GDataManager>.Instance.playerData.GetName();
		if (tip.Contains("{0}"))
		{
			if (tip.Contains("{1}"))
			{
				return string.Format(tip, isNpc ? m_nPCData.name : text, isNpc ? text : m_nPCData.name);
			}
			return string.Format(tip, isNpc ? m_nPCData.name : text);
		}
		return tip;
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
		ShowNpcDialog(cutDialog);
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

	public void TakeAll()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		Singleton<PlayerDataManager>.Instance.TakeNPCAllItems(m_nPCData);
		m_nPCData.itemList = new Dictionary<int, int>();
		m_nPCData.listMyEuipData = new List<MyEuipData>();
		playerData.sliver += m_nPCData.goldCoin;
		if (m_nPCData.goldCoin > 0)
		{
			UIManager.Instance.OnGetAward(1002, m_nPCData.goldCoin);
		}
		m_nPCData.RemoveAllItems();
		m_nPCData.goldCoin = 0;
	}

	public void CloseUI()
	{
		base.gameObject.SetActive(value: false);
		EventSystem.Fire(EventName.OnWorldTimeGo, arg1: true);
	}
}
