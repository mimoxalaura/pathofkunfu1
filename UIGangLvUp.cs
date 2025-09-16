using System;
using UnityEngine;
using UnityEngine.UI;

public class UIGangLvUp : ViewMonoBehaviour
{
	private static RuntimeGangData gang;

	public Button btn_close;

	public Button btn_lvUp;

	public Text txt_reqMemberAttribute;

	public Text txt_reqGangMoney;

	public Text txt_reqMemberNum;

	public Text txt_reqNoLvLimit;

	public Text txt_currLv;

	public Text txt_nextLv;

	public GameObject go_reachMemberAttribute;

	public GameObject go_reachGangMoney;

	public GameObject go_reachMemberNum;

	public GameObject go_reachNoLvLimit;

	public GameObject go_unReachMemberAttribute;

	public GameObject go_unReachGangMoney;

	public GameObject go_unReachMemberNum;

	public GameObject go_unReachNoLvLimit;

	public GameObject go_notMatchAllReqTip;

	private bool matchAllReq;

	public static UIGangLvUp OpenView(RuntimeGangData _gang)
	{
		gang = _gang;
		return UIManager.Instance.OpenUI<UIGangLvUp>().GetComponent<UIGangLvUp>();
	}

	public static void CloseView(bool destory = true)
	{
		UIManager.Instance.CloseUI<UIGangLvUp>(destory);
	}

	private void Start()
	{
		btn_close.onClick.AddListener(OnClickClose);
		btn_lvUp.onClick.AddListener(OnClickLvUp);
	}

	private void OnEnable()
	{
		int gangLv = gang.gangLv;
		int num = Math.Min(gangLv + 1, GangLvData.GetGangLvMax());
		GangLvData data = GangLvData.GetData(gangLv);
		txt_currLv.text = Singleton<LanguageManager>.Instance.GetTextByKey("GangLvName", gangLv);
		txt_nextLv.text = Singleton<LanguageManager>.Instance.GetTextByKey("GangLvName", num);
		(int, int) lvUpReqMemberAttr = GangLvData.GetLvUpReqMemberAttr(gangLv);
		txt_reqMemberAttribute.text = Singleton<LanguageManager>.Instance.GetTextByKey("GangLvUpReqMemberAttrDesc", lvUpReqMemberAttr.Item2, Singleton<UIRoleAttributeDataManager>.Instance.GetAttributeName(lvUpReqMemberAttr.Item1));
		txt_reqGangMoney.text = NumTool.GetGoldShow2(data.reqGangMoney);
		txt_reqMemberNum.text = data.reqMemberNum.ToString();
		bool flag = gang.GetMemberCountGreaterEqualAttribute(lvUpReqMemberAttr.Item1) >= lvUpReqMemberAttr.Item2;
		bool flag2 = gang.Money >= data.reqGangMoney;
		bool flag3 = gang.GetMemberNum() >= data.reqMemberNum;
		bool flag4 = gangLv < GangLvData.GetGangLvMax();
		txt_reqNoLvLimit.text = (flag4 ? Singleton<LanguageManager>.Instance.GetTextByKey("GangLvMaxNoLimitShortTip") : Singleton<LanguageManager>.Instance.GetTextByKey("GangLvMaxLimitShortTip"));
		go_reachMemberAttribute.SetActive(flag);
		go_reachGangMoney.SetActive(flag2);
		go_reachMemberNum.SetActive(flag3);
		go_reachNoLvLimit.SetActive(flag4);
		go_unReachMemberAttribute.SetActive(!flag);
		go_unReachGangMoney.SetActive(!flag2);
		go_unReachMemberNum.SetActive(!flag3);
		go_unReachNoLvLimit.SetActive(!flag4);
		matchAllReq = true;
		matchAllReq &= flag;
		matchAllReq &= flag2;
		matchAllReq &= flag3;
		matchAllReq &= flag4;
		go_notMatchAllReqTip.SetActive(!matchAllReq);
	}

	private void OnDisable()
	{
	}

	private void OnClickClose()
	{
		CloseView();
	}

	private void OnClickLvUp()
	{
		if (!matchAllReq)
		{
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("NoMatchGangLvUpCondTip"), 0L);
			return;
		}
		gang.LvUp();
		UIGang.OnGangLvUp(gang.gangDataId);
		CloseView();
	}
}
