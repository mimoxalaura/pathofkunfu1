using UnityEngine;
using UnityEngine.UI;

public class UIModProjNew : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("Bg/center/btnClose")]
	[Tooltip("关闭按钮")]
	public Button btn_closeView;

	[SerializeField]
	[BindField("Bg/center/btn_Ok")]
	[Tooltip("确定新建模组按钮")]
	public Button btn_ok;

	[SerializeField]
	[BindField("Bg/center/Content/Name/input")]
	public InputField input_name;

	[SerializeField]
	[BindField("Bg/center/Content/Desc/input")]
	public InputField input_desc;

	public static UIModProjNew OpenView()
	{
		return UIManager.Instance.OpenUI<UIModProjNew>().GetComponent<UIModProjNew>();
	}

	public static void CloseView()
	{
		UIManager.Instance.CloseUI<UIModProjNew>();
	}

	private void Awake()
	{
		btn_closeView.onClick.AddListener(OnClickBtnClose);
		btn_ok.onClick.AddListener(OnClickBtnOk);
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnClickBtnClose()
	{
		CloseView();
	}

	private void OnClickBtnOk()
	{
		string text = input_name.text;
		if (text.Equals(string.Empty))
		{
			UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "input name" : "请输入模组项目名称", 0L);
			return;
		}
		string text2 = input_desc.text;
		UIModProjEditor.OpenView(MonoSingleton<ModProjManager>.Instance.CreateModProj(text, text2));
		CloseView();
	}
}
