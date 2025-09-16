using System;
using UnityEngine.UI;

public class UIGangRecruitNew : ViewMonoBehaviour
{
	private static RuntimeGangData gang;

	private static NPCData npc;

	private static Action<bool> callback;

	public Button btn_ok;

	public Button btn_cancel;

	public Text txt_title;

	public Text txt_attrabute;

	public Text txt_lowIncomeTip;

	public Text txt_countLimitTip;

	public SetRoleAvatar avatar;

	private bool lowIncome;

	private bool countLimit;

	public static UIGangRecruitNew OpenView(RuntimeGangData _gang, NPCData _npc, Action<bool> _callback)
	{
		gang = _gang;
		npc = _npc;
		callback = _callback;
		return UIManager.Instance.OpenUI<UIGangRecruitNew>().GetComponent<UIGangRecruitNew>();
	}

	public static void CloseView(bool destory = true)
	{
		UIManager.Instance.CloseUI<UIGangRecruitNew>(destory);
	}

	private void Start()
	{
		btn_ok.onClick.AddListener(OnClickOk);
		btn_cancel.onClick.AddListener(OnClickCancel);
		txt_title.text = Singleton<LanguageManager>.Instance.GetTextByKey("GangRecruitNewConfirmTip", npc.GetOriginName());
		txt_attrabute.text = Singleton<LanguageManager>.Instance.GetTextByKey("GangRecruitNewNpcAttrabuteTip", npc.GetAttributeName(mustShow: true));
		avatar.SetData(npc.avatarName, RoleAvatarShowStrle.HeadFrame_5);
		ButtonExtension.Get(avatar).RemoveAllClick().AddClick(OnClickMember);
		lowIncome = gang.IsLowMoneyCoverMemberSalary();
		txt_lowIncomeTip.gameObject.SetActive(lowIncome);
		countLimit = gang.IsRankMemberCountLimit();
		txt_countLimitTip.gameObject.SetActive(countLimit);
	}

	private void OnClickMember()
	{
		npc.ShowDetailView();
	}

	private void OnClickOk()
	{
		callback?.Invoke(obj: true);
		UIGang.OnRankMemberUpdate(npc.gangLv);
		CloseView();
	}

	private void OnClickCancel()
	{
		callback?.Invoke(obj: false);
		CloseView();
	}
}
