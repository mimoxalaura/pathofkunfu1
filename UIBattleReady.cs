using System;
using System.Collections.Generic;
using System.Linq;
using Gamepad.GamepadEventSystem;
using Manager;
using UI.UIBattleReady;
using UI.UIRoleAttribute;
using UI.UIRoleAttribute.Data;
using UnityEngine;
using UnityEngine.UI;

public class UIBattleReady : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("Bg")]
	private Button btnClose;

	[SerializeField]
	[BindField("Btn_Battle")]
	public Button btnBattle;

	[SerializeField]
	[BindField("TeamContent")]
	public UITeamToggleGroup m_teamContent;

	[SerializeField]
	[BindField("LeftContent")]
	public Transform m_leftContent;

	[SerializeField]
	[BindField("RightContent")]
	public Transform m_rightContent;

	[SerializeField]
	[BindField("gangBattleTip")]
	public Text txt_gangBattleTip;

	public List<NPCData> m_battleMonsterNpcData;

	public bool yinCanXzBtn;

	private Action<UIBattleReady> m_goToBattleGeDouAction;

	private int m_teamIndex;

	private bool isShowContent;

	private Transform selectTran;

	private float selectYPos;

	public bool isGangBattle;

	public Dictionary<int, NPCData> m_myBattleTeam = new Dictionary<int, NPCData>();

	public override void OnAwake()
	{
		m_battleMonsterNpcData = new List<NPCData>();
		btnBattle.onClick.RemoveAllListeners();
		btnBattle.onClick.AddListener(delegate
		{
			if (m_goToBattleGeDouAction != null)
			{
				m_goToBattleGeDouAction(this);
				ChangeTeamSelectActive();
				UIManager.Instance.CloseUI("UIBattleReady");
			}
		});
		m_teamContent.OnAwake();
		btnClose.onClick.RemoveAllListeners();
		btnClose.onClick.AddListener(ChangeTeamSelectActive);
		UIManager.Instance.CloseYiWaiUI();
		selectYPos = m_teamContent.transform.localPosition.y;
	}

	public override void OnShow(ViewData data = null)
	{
		if (data != null)
		{
			BattleReadyViewData battleReadyViewData = (BattleReadyViewData)data;
			m_battleMonsterNpcData = battleReadyViewData.MBattleMonsterNpcData;
			yinCanXzBtn = battleReadyViewData.YinCanXzBtn;
			isGangBattle = battleReadyViewData.isGangBattle;
			if (battleReadyViewData.CallBackAction != null)
			{
				m_goToBattleGeDouAction = battleReadyViewData.CallBackAction;
			}
		}
		txt_gangBattleTip.gameObject.SetActive(isGangBattle);
		InitMyBattleTeam();
		SetOpenTeamView();
		SetLeftTeamInfo();
		SetRightTeamInfo();
	}

	private void InitMyBattleTeam()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (isGangBattle)
		{
			m_myBattleTeam.Clear();
			List<NPCData> teamNpc = playerData.m_TeamNpc;
			if (playerData.GetMyGroupMainGang() != null)
			{
				List<NPCData> sortItemListInCollection = FunTool.GetSortItemListInCollection(teamNpc, GangGroup.GangBattleTeamMemberCountLimit - 1, (NPCData d) => d.CanJoinBattle() && !d.IsGoOutGangBattle && GangGroup.IsOnSameGangGroup(d, playerData), (NPCData d) => d.attribute);
				for (int num = 0; num < sortItemListInCollection.Count; num++)
				{
					m_myBattleTeam.Add(num + 1, sortItemListInCollection[num]);
				}
			}
		}
		else
		{
			m_myBattleTeam = playerData.m_allBattle;
		}
	}

	public override void OnHide()
	{
		m_teamContent.OnHide();
	}

	private void SetOpenTeamView(int index = 0)
	{
		if (!(selectTran == null))
		{
			m_teamContent.transform.position = selectTran.position;
		}
	}

	private void SetLeftTeamInfo()
	{
		Transform child = m_leftContent.GetChild(0);
		child.Find("TeamHeadItem/imgNone").gameObject.SetActive(value: false);
		SetTeamHeadInfo(child, 0);
		int num = ((Singleton<GDataManager>.Instance.playerData.teamCount == 0) ? 2 : 4);
		for (int i = 0; i < m_leftContent.childCount; i++)
		{
			if (i == 0)
			{
				continue;
			}
			Transform child2 = m_leftContent.GetChild(i);
			child2.gameObject.SetActive(value: false);
			if (yinCanXzBtn)
			{
				continue;
			}
			child2.Find("TeamHeadItem/imgNone").gameObject.SetActive(value: false);
			child2.Find("imgSelect").gameObject.SetActive(value: false);
			bool flag = m_myBattleTeam.Count > 0 && m_myBattleTeam.ContainsKey(i);
			if (i <= num)
			{
				child2.gameObject.SetActive(value: true);
				child2.Find("TeamHeadItem").gameObject.SetActive(flag);
				child2.Find("imgAdd").gameObject.SetActive(!flag);
				SetEnterTips(child2.Find("imgHelper"));
				if (flag)
				{
					if (m_battleMonsterNpcData.Contains(m_myBattleTeam[i]))
					{
						ChangeMyBattleTeam(m_myBattleTeam[i], i, inTeam: false);
					}
					SetTeamHeadInfo(child2, i);
				}
			}
			else if (flag)
			{
				ChangeMyBattleTeam(m_myBattleTeam[i], i, inTeam: false);
			}
		}
		SetButtonClick();
	}

	public void OnSubmit(int index)
	{
		if (m_myBattleTeam.TryGetValue(index, out var _))
		{
			m_teamIndex = index;
			SetTeamSelectState(index);
			SetOpenTeamView(index);
			ShowTeamContent();
		}
		else if (isShowContent)
		{
			ChangeTeamSelectActive();
		}
		else if (!CheckBattleTeamMaxCount())
		{
			isShowContent = true;
			m_teamIndex = index;
			SetTeamSelectState(index);
			SetOpenTeamView(index);
			ShowTeamContent();
		}
	}

	private void SetEnterTips(Transform trans)
	{
		TipsShowContect tipsShowContect = new TipsShowContect();
		tipsShowContect.isYanChiShow = false;
		tipsShowContect.m_content = Singleton<LanguageManager>.Instance.GetTextByKey("UIBattleReady_HeadTip");
		trans.GetComponent<CommonTips>().SetUiData(tipsShowContect);
	}

	private void SetButtonClick()
	{
		for (int i = 0; i < m_leftContent.childCount; i++)
		{
			if (i == 0)
			{
				continue;
			}
			int index = i;
			Transform child = m_leftContent.GetChild(i);
			child.Find("imgAdd").GetComponent<Button>().onClick.RemoveAllListeners();
			child.Find("imgAdd").GetComponent<Button>().onClick.AddListener(delegate
			{
				if (isShowContent)
				{
					ChangeTeamSelectActive();
				}
				else if (!CheckBattleTeamMaxCount())
				{
					isShowContent = true;
					m_teamIndex = index;
					SetTeamSelectState(index);
					SetOpenTeamView(index);
					ShowTeamContent();
				}
			});
			child.Find("TeamHeadItem").GetComponent<Button>().onClick.RemoveAllListeners();
			child.Find("TeamHeadItem").GetComponent<Button>().onClick.AddListener(delegate
			{
				m_teamIndex = index;
				SetTeamSelectState(index);
				SetOpenTeamView(index);
				ShowTeamContent();
			});
		}
	}

	private void ShowTeamContent()
	{
		TeamViewData data = new TeamViewData
		{
			NpcData = null,
			TeamDataList = Singleton<GDataManager>.Instance.playerData.m_TeamNpc.Where((NPCData d) => !d.IsGoOutGangBattle && !d.IsOnBattleTeam() && d.isAdult && !m_battleMonsterNpcData.Contains(d) && (!isGangBattle || GangGroup.IsOnSameGangGroup(d, Singleton<GDataManager>.Instance.playerData))).ToList(),
			TeamOpenByBattle = true,
			CallBackAction = null,
			AddTeamCallBack = ChangeTeam
		};
		m_teamContent.SetVisible(visible: true);
		m_teamContent.OnShow(data);
		m_teamContent.gameObject.SetActive(value: true);
	}

	private void SetTeamSelectState(int index)
	{
		for (int i = 0; i < m_leftContent.childCount; i++)
		{
			m_leftContent.GetChild(i).Find("imgSelect").gameObject.SetActive(value: false);
		}
		m_leftContent.GetChild(index).Find("imgSelect").gameObject.SetActive(value: true);
		selectTran = m_leftContent.GetChild(index).Find("imgSelect").transform;
	}

	private void SetRightTeamInfo()
	{
		for (int i = 0; i < m_rightContent.childCount; i++)
		{
			Transform child = m_rightContent.GetChild(i);
			child.Find("TeamHeadItem/imgNone").gameObject.SetActive(value: false);
			if (m_battleMonsterNpcData == null)
			{
				DeBugHelper.LogError("为什么没有对面的怪物数据");
				continue;
			}
			child.gameObject.SetActive(i < m_battleMonsterNpcData.Count);
			if (i < m_battleMonsterNpcData.Count)
			{
				SetTeamHeadInfo(child, i, isLeft: false);
			}
			if (i == 2 && m_battleMonsterNpcData.Count > 3 && (bool)child.Find("shenglei"))
			{
				child.Find("shenglei").gameObject.SetActive(value: true);
			}
		}
	}

	private void SetTeamHeadInfo(Transform teamItem, int index, bool isLeft = true)
	{
		SetRoleAvatar component = teamItem.Find("TeamHeadItem/CommonRoleAvatar").GetComponent<SetRoleAvatar>();
		if (isLeft)
		{
			PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
			if (index == 0)
			{
				component.SetData(playerData.avatarData, RoleAvatarShowStrle.HeadFrame_3);
				teamItem.Find("TeamHeadItem").GetComponent<ToggleItem>().SetText(playerData.firstName + playerData.lastName);
				return;
			}
			NPCData nPCData = m_myBattleTeam[index];
			if (nPCData != null)
			{
				component.SetData(nPCData.avatarName, RoleAvatarShowStrle.HeadFrame_3, -1, isMin: false, nPCData.battleHeader);
				teamItem.Find("TeamHeadItem").GetComponent<ToggleItem>().SetText(nPCData.name);
			}
			else
			{
				teamItem.Find("TeamHeadItem").gameObject.SetActive(value: false);
				teamItem.Find("imgAdd").gameObject.SetActive(value: true);
			}
		}
		else
		{
			NPCData nPCData2 = m_battleMonsterNpcData[index];
			if (nPCData2 != null)
			{
				component.SetData(nPCData2.avatarName, RoleAvatarShowStrle.HeadFrame_3, -1, isMin: false, nPCData2.battleHeader);
				teamItem.Find("TeamHeadItem").GetComponent<ToggleItem>().SetText(StringTool.IsNoNullOrEmptyOrZero(nPCData2.battleName) ? nPCData2.battleName : nPCData2.name);
			}
		}
	}

	private void ChangeTeam(int state, NPCData nPCData = null)
	{
		GameEventManager.Instance.SetSelectGameObject(m_leftContent.GetChild(m_teamIndex).gameObject);
		if (state != 1 || (m_myBattleTeam != null && m_myBattleTeam.Count != 0))
		{
			ChangeMyBattleTeam(nPCData, m_teamIndex, state == 0);
			SetLeftTeamInfo();
			SetOpenTeamView();
			ChangeTeamSelectActive();
		}
	}

	private void ChangeMyBattleTeam(NPCData nPCData, int m_teamIndex, bool inTeam)
	{
		if (isGangBattle)
		{
			if (inTeam)
			{
				int key = m_myBattleTeam.FirstOrDefault((KeyValuePair<int, NPCData> p) => p.Value == nPCData).Key;
				if (key != m_teamIndex)
				{
					m_myBattleTeam.Remove(key);
				}
				if (m_myBattleTeam.ContainsKey(m_teamIndex))
				{
					m_myBattleTeam[m_teamIndex] = nPCData;
				}
				else
				{
					m_myBattleTeam.Add(m_teamIndex, nPCData);
				}
			}
			else
			{
				m_myBattleTeam.Remove(m_teamIndex);
			}
		}
		else
		{
			Singleton<PlayerDataManager>.Instance.ChangeBattleTeam(nPCData, m_teamIndex, inTeam);
		}
	}

	private bool CheckBattleTeamMaxCount()
	{
		int num = ((Singleton<GDataManager>.Instance.playerData.teamCount == 0) ? 2 : 4);
		if (m_myBattleTeam != null && m_myBattleTeam.Count >= num)
		{
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("key15"), 0L);
			return true;
		}
		return false;
	}

	private void ChangeTeamSelectActive()
	{
		isShowContent = false;
		m_teamContent.OnHide();
		m_teamContent.gameObject.SetActive(value: false);
		m_leftContent.GetChild(m_teamIndex).Find("imgSelect").gameObject.SetActive(value: false);
	}
}
