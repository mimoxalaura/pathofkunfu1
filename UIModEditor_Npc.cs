using UnityEngine;
using UnityEngine.UI;

public class UIModEditor_Npc : ViewMonoBehaviour
{
	public static UIModEditor_Npc Instance;

	private static NPCData npc;

	public Button btn_close;

	public Button btn_del;

	public Button btn_sub_base;

	public Button btn_sub_wuxue;

	public GameObject g_sub_base;

	public GameObject g_sub_wuxue;

	private GameObject g_currSub;

	public static UIModEditor_Npc OpenView(NPCData _npc)
	{
		npc = _npc;
		Instance = UIManager.Instance.OpenUI<UIModEditor_Npc>().GetComponent<UIModEditor_Npc>();
		UIModEditor_Task.CloseView(destory: false);
		return Instance;
	}

	public static void CloseView(bool destory = true)
	{
		UIModEditor_Task.OpenView();
		UIManager.Instance.CloseUI<UIModEditor_Npc>(destory);
		if (destory)
		{
			Instance = null;
		}
	}

	public static NPCData GetCurrEditorNpc()
	{
		return npc;
	}

	private void Awake()
	{
	}

	private void Start()
	{
		g_currSub = g_sub_base;
		g_currSub.SetActive(value: true);
		btn_close.onClick.AddListener(OnClickClose);
		btn_del.onClick.AddListener(OnClickDel);
		btn_sub_base.onClick.AddListener(OnClickSub_base);
		btn_sub_wuxue.onClick.AddListener(OnClickSub_wuxue);
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnClickSub_base()
	{
		if (!(g_currSub == g_sub_base))
		{
			g_currSub.SetActive(value: false);
			g_currSub = g_sub_base;
			g_currSub.SetActive(value: true);
		}
	}

	private void OnClickSub_wuxue()
	{
		if (!(g_currSub == g_sub_wuxue))
		{
			g_currSub.SetActive(value: false);
			g_currSub = g_sub_wuxue;
			g_currSub.SetActive(value: true);
		}
	}

	private void OnClickDel()
	{
		UIManager.Instance.ShowUI<UITip>().ShowTip("删除确认", "一旦删除将无法恢复，使用到该NPC的任务将出现异常，是否删除该NPC?", delegate
		{
			UIModEditor_Task.Instance.DelNpc(npc);
		}, null);
	}

	private void OnClickClose()
	{
		CloseView();
	}
}
