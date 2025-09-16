using UnityEngine;
using UnityEngine.UI;

public class UIModEditor_World : ViewMonoBehaviour
{
	public static UIModEditor_World Instance;

	private static Mod_World modInfo;

	public Button btn_close;

	public Text txt_tip;

	public Button btn_sub_capture;

	public Button btn_sub_mapBuff;

	public GameObject g_sub_capture;

	public GameObject g_sub_mapBuff;

	private GameObject g_currSub;

	public static UIModEditor_World OpenView(Mod_World _modInfo)
	{
		modInfo = _modInfo;
		Instance = UIManager.Instance.OpenUI<UIModEditor_World>().GetComponent<UIModEditor_World>();
		return Instance;
	}

	public static void CloseView(bool destory = true)
	{
		UIManager.Instance.CloseUI<UIModEditor_World>(destory);
		if (destory)
		{
			Instance = null;
		}
	}

	public static Mod_World GetCurrEditorWorldModInfo()
	{
		return modInfo;
	}

	private void Awake()
	{
	}

	private void Start()
	{
		g_currSub = g_sub_capture;
		g_currSub.SetActive(value: true);
		btn_close.onClick.AddListener(OnClickClose);
		btn_sub_capture.onClick.AddListener(OnClickSub_capture);
		btn_sub_mapBuff.onClick.AddListener(OnClickSub_mapBuff);
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnClickClose()
	{
		CloseView();
	}

	private void OnClickSub_capture()
	{
		if (!(g_currSub == g_sub_capture))
		{
			g_currSub.SetActive(value: false);
			g_currSub = g_sub_capture;
			g_currSub.SetActive(value: true);
		}
	}

	private void OnClickSub_mapBuff()
	{
		if (!(g_currSub == g_sub_mapBuff))
		{
			g_currSub.SetActive(value: false);
			g_currSub = g_sub_mapBuff;
			g_currSub.SetActive(value: true);
		}
	}
}
