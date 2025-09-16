using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameNotice : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("BgImage/VerticalScrollView/Viewport/Content/item/textContent")]
	private Text m_wxzNum;

	[SerializeField]
	[BindField("BgImage/ButtonYes")]
	private Button m_downBtn;

	[SerializeField]
	[BindField("BgImage/ButtonLink")]
	private Button btn_link_afd;

	private Dictionary<int, GameNoticeData> m_gameNoticeDataDic;

	private void Awake()
	{
		m_gameNoticeDataDic = ExcelUtil.GetDictionary<int, GameNoticeData>("GameNotice", "body", "A2");
		if (m_gameNoticeDataDic.ContainsKey(0))
		{
			m_gameNoticeDataDic.Remove(0);
		}
	}

	private void Start()
	{
		Init();
	}

	private void Init()
	{
		m_downBtn.onClick.RemoveAllListeners();
		m_downBtn.onClick.AddListener(OnClose);
		btn_link_afd.gameObject.SetActive(Singleton<LanguageManager>.Instance.GetTextByKey("Version").Contains("v_1.0.1") && (SteamHelper.IsGameLanguage(GameLanguage.schinese) || SteamHelper.IsGameLanguage(GameLanguage.tchinese)));
		btn_link_afd.onClick.AddListener(GoLinkAfd);
	}

	private void GoLinkAfd()
	{
		Application.OpenURL("https://afdian.com/p/9366c7565bb311f095b35254001e7c00");
	}

	public void OnClose()
	{
		if (!UIManager.Instance.GetUI<UILogin>() || UIManager.Instance.GetUI<UILogin>().HasLoginReady())
		{
			base.gameObject.SetActive(value: false);
			UIManager.Instance.ShowGamepadUI();
		}
	}
}
