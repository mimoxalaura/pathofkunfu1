using UnityEngine;
using UnityEngine.UI;

public class UIGangCreate : ViewMonoBehaviour
{
	private static RuntimeGangData gang;

	public Button btn_close;

	public Button btn_create;

	public Dropdown dropDown_nameS;

	public InputField input_nameM;

	public Text txt_reqAttribute;

	public Text txt_reqGold;

	public Text txt_reqNoGang;

	public GameObject go_reachAttribute;

	public GameObject go_reachGold;

	public GameObject go_reachNoGang;

	public GameObject go_unReachAttribute;

	public GameObject go_unReachGold;

	public GameObject go_unReachNoGang;

	public GameObject go_notMatchAllReqTip;

	private bool matchAllReq;

	public static UIGangCreate OpenView(RuntimeGangData _gang)
	{
		gang = _gang;
		return UIManager.Instance.OpenUI<UIGangCreate>().GetComponent<UIGangCreate>();
	}

	public static void CloseView(bool destory = true)
	{
		UIManager.Instance.CloseUI<UIGangCreate>(destory);
	}

	private void Start()
	{
		btn_close.onClick.AddListener(OnClickClose);
		btn_create.onClick.AddListener(OnClickCreate);
		dropDown_nameS.onValueChanged.AddListener(OnChangeNameS);
		input_nameM.onValueChanged.AddListener(OnChangeNameM);
	}

	private void OnEnable()
	{
		gang.NameS = GangNameData.GetNameSuffix(gang.GangName);
		dropDown_nameS.value = GangNameData.GetSuffixStyle(gang.GangName) - 1;
		gang.NameM = GangNameData.GetNameWithoutSuffix(gang.GangName);
		input_nameM.text = gang.NameM;
		txt_reqAttribute.text = GangStationData.GetGangCreateReqAttribute(gang.StationData);
		txt_reqGold.text = NumTool.GetGoldShow(gang.StationData.reqGold);
		RuntimeGangData gangById = GamePlaySingleton<GangManager>.Instance.GetGangById(Singleton<GDataManager>.Instance.playerData.gang);
		txt_reqNoGang.text = string.Empty;
		bool flag = Singleton<GDataManager>.Instance.playerData.attribute >= gang.StationData.reqAttribute;
		bool flag2 = Singleton<GDataManager>.Instance.playerData.sliver >= gang.StationData.reqGold;
		bool flag3 = gangById == null;
		go_reachAttribute.SetActive(flag);
		go_unReachAttribute.SetActive(!flag);
		go_reachGold.SetActive(flag2);
		go_unReachGold.SetActive(!flag2);
		go_reachNoGang.SetActive(flag3);
		go_unReachNoGang.SetActive(!flag3);
		matchAllReq = true;
		matchAllReq &= flag;
		matchAllReq &= flag2;
		matchAllReq &= flag3;
		go_notMatchAllReqTip.SetActive(!matchAllReq);
	}

	private void OnDisable()
	{
	}

	private void OnChangeNameS(int value)
	{
		gang.NameS = GangNameData.GetSuffixNameByStyle(value + 1);
		gang.Style = value + 1;
	}

	private void OnChangeNameM(string value)
	{
		gang.NameM = value;
	}

	private void OnClickClose()
	{
		CloseView();
	}

	private void OnClickCreate()
	{
		if (!matchAllReq)
		{
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("NoMatchGangCreateCondTip"), 0L);
			return;
		}
		if (string.IsNullOrEmpty(gang.NameM) || gang.NameM.Length < 2)
		{
			UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("GangCreateNameTip_Length"), 0L);
			return;
		}
		foreach (RuntimeGangData value in GamePlaySingleton<GangManager>.Instance.RuntimeGangDataDict.Values)
		{
			if (value.gangDataId != gang.gangDataId && gang.NameM.Equals(GangNameData.GetNameWithoutSuffix(value.GangName)))
			{
				UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("GangCreateNameTip_Same"), 0L);
				return;
			}
		}
		string text = gang.NameM + gang.NameS;
		gang.Form(text);
		CloseView();
		UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("GangCreateSuccTip", gang.NameWithCity), 0L);
		UIGang.OpenView(gang.gangDataId);
	}
}
