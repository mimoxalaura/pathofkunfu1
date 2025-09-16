using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIActiveModOnPlayer : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("Bg/center/Scroll View/Viewport/Content/desc")]
	public Text tex_desc;

	[SerializeField]
	[BindField("Bg/center/Tip")]
	public Text tex_tip;

	[SerializeField]
	[BindField("Bg/center/btnClose")]
	[Tooltip("关闭按钮")]
	public Button btn_closeView;

	private static List<PlayerActiveModInfo> activeModList;

	public static UIActiveModOnPlayer OpenView(List<PlayerActiveModInfo> _activeModList)
	{
		activeModList = _activeModList;
		return UIManager.Instance.OpenUI<UIActiveModOnPlayer>().GetComponent<UIActiveModOnPlayer>();
	}

	public static void CloseView()
	{
		UIManager.Instance.CloseUI<UIActiveModOnPlayer>();
	}

	private void Awake()
	{
		btn_closeView.onClick.AddListener(OnClickBtnClose);
	}

	private void OnEnable()
	{
		tex_desc.text = MonoSingleton<ModActiveManager>.Instance.GetPlayerAvtiveModDesc(activeModList);
		if (ModProjManager.IsDebugging)
		{
			tex_tip.text = "当前测试中的模组：" + ModProjManager.currDebugModProj.name;
		}
		else
		{
			tex_tip.text = string.Empty;
		}
	}

	private void OnDisable()
	{
	}

	private void OnClickBtnClose()
	{
		CloseView();
	}
}
