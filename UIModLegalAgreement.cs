using UnityEngine.UI;

public class UIModLegalAgreement : ViewMonoBehaviour
{
	public Button btn_close;

	public Button btn_agree;

	public Toggle toggle_accept;

	public Text tex_tip;

	private static string ModLegalAgreementKey = "ModLegalAgreement";

	public static UIModLegalAgreement OpenView()
	{
		return UIManager.Instance.OpenUI<UIModLegalAgreement>().GetComponent<UIModLegalAgreement>();
	}

	public static void CloseView()
	{
		UIManager.Instance.CloseUI<UIModLegalAgreement>(destroy: true);
	}

	public static void SetAgree()
	{
		LocalStorage.SetBool(ModLegalAgreementKey, value: true);
	}

	public static bool IsAgree()
	{
		return LocalStorage.GetBool(ModLegalAgreementKey);
	}

	private void Start()
	{
		btn_close.onClick.AddListener(OnClickClose);
		btn_agree.onClick.AddListener(OnClickAgree);
		btn_agree.gameObject.SetActive(!IsAgree());
		toggle_accept.SetIsOnWithoutNotify(IsAgree());
		toggle_accept.interactable = !IsAgree();
		toggle_accept.onValueChanged.AddListener(OnAcceptChange);
	}

	private void OnEnable()
	{
		this.DelayDoSomething(120f, OnOverTime);
	}

	private void OnDisable()
	{
	}

	private void OnClickClose()
	{
		CloseView();
	}

	private void OnClickAgree()
	{
		if (!toggle_accept.isOn)
		{
			UIManager.Instance.ShowGetItemAddToList(null, "用户暂未同意协议", 0L);
			return;
		}
		SetAgree();
		CloseView();
		UIModProjMain.OpenView();
	}

	private void OnAcceptChange(bool state)
	{
	}

	private void OnOverTime()
	{
		UIManager.Instance.ShowGetItemAddToList(null, "加载超时", 0L);
		CloseView();
		MonoSingleton<ModActiveManager>.Instance.StopLoadActiveMods();
	}
}
