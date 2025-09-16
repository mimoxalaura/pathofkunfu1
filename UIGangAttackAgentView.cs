using System;
using UnityEngine;
using UnityEngine.UI;

public class UIGangAttackAgentView : ViewMonoBehaviour
{
	public class AgentShow
	{
		public GangAttackAgentInfo agent;

		public Action callbalk_close;
	}

	private static GangAttackAgentInfo agent;

	private static Action callbalk_close;

	public Button btn_set;

	public Button btn_cancel;

	public Text txt_title;

	public Text txt_attackTime;

	public Text txt_setMemTip;

	public Transform tran_members_src;

	public Transform tran_members_dest;

	public static UIGangAttackAgentView OpenView(GangAttackAgentInfo _agent, Action _callbalk_close = null)
	{
		agent = _agent;
		callbalk_close = _callbalk_close;
		if (agent == null)
		{
			callbalk_close?.Invoke();
			return null;
		}
		GangGroup gangGroup = GangGroup.Get(agent.gangId_src);
		if (gangGroup == null || gangGroup.IsEmpty || gangGroup.IsDisuse)
		{
			callbalk_close?.Invoke();
			return null;
		}
		if (GangGroup.Get(agent.gangId_dest)?.GetOwnPropertyInfo(agent.propertyId) == null)
		{
			callbalk_close?.Invoke();
			return null;
		}
		return UIManager.Instance.OpenUI<UIGangAttackAgentView>().GetComponent<UIGangAttackAgentView>();
	}

	public static void CloseView(bool destory = true)
	{
		callbalk_close?.Invoke();
		callbalk_close = null;
		UIManager.Instance.CloseUI<UIGangAttackAgentView>(destory);
		GamePlaySingleton<GangGroupManager>.Instance.ShowGangAttackAgent();
	}

	private void Start()
	{
		try
		{
			btn_set.onClick.AddListener(OnClickSet);
			btn_cancel.onClick.AddListener(OnClickCancel);
			btn_set.gameObject.SetActive(!agent.responded);
			RuntimeGangData gangById = GamePlaySingleton<GangManager>.Instance.GetGangById(agent.gangId_src);
			RuntimeGangData gangById2 = GamePlaySingleton<GangManager>.Instance.GetGangById(agent.gangId_dest);
			GangGroup.Get(gangById);
			GangPropertyInfo ownPropertyInfo = GangGroup.Get(gangById2).GetOwnPropertyInfo(agent.propertyId);
			txt_setMemTip.gameObject.SetActive(!agent.responded);
			txt_title.text = Singleton<LanguageManager>.Instance.GetTextByKey("GangAttackAgentTitle", gangById.GangName, ownPropertyInfo.GetName());
			int timeUnitByTime = WorldTime.GetTimeUnitByTime(agent.attackTime - WorldTime.CurrTime, TimeUnit.D);
			if (agent.responded)
			{
				txt_attackTime.text = Singleton<LanguageManager>.Instance.GetTextByKey("GangAttackAgentTip_AttackEndTime", timeUnitByTime);
			}
			else
			{
				txt_attackTime.text = Singleton<LanguageManager>.Instance.GetTextByKey("GangAttackAgentTip_AttackTime", timeUnitByTime);
			}
			UpdateMembers_src();
			UpdateMembers_dest();
		}
		catch (Exception ex)
		{
			Debug.LogError("UIGangAttackAgentView Error \nstackTrace:\n" + ex.StackTrace + "; \nmsg:" + ex.Message + " ");
			CloseView();
		}
	}

	private void UpdateMembers_src()
	{
		tran_members_src.SimplePool(agent.members_src.Count, delegate(Transform transItem, int index)
		{
			NPCData npcData = FunTool.GetNpcData(agent.members_src[index]);
			SetMemberItem(npcData, transItem);
		});
	}

	private void UpdateMembers_dest()
	{
		tran_members_dest.SimplePool(agent.members_dest.Count, delegate(Transform transItem, int index)
		{
			NPCData npcData = FunTool.GetNpcData(agent.members_dest[index]);
			SetMemberItem(npcData, transItem);
		});
	}

	private void SetMemberItem(NPCData npc, Transform tran)
	{
		tran.Find("Image/Txt_Name").GetComponent<Text>().text = npc.GetOriginName();
		SetRoleAvatar componentInChildren = tran.GetComponentInChildren<SetRoleAvatar>();
		componentInChildren.SetData(npc.avatarName, RoleAvatarShowStrle.HeadFrame_5);
		ButtonExtension.Get(componentInChildren).RemoveAllClick().AddClick(npc.ShowDetailView);
	}

	private void OnClickSet()
	{
		agent.SetMembers_dest();
		if (agent.members_dest.Count == 0)
		{
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("GangAttackAgentTip_NoMemberSet"), 0L);
			return;
		}
		UpdateMembers_dest();
		btn_set.gameObject.SetActive(!agent.responded);
		txt_setMemTip.gameObject.SetActive(!agent.responded);
	}

	private void OnClickCancel()
	{
		CloseView();
	}
}
