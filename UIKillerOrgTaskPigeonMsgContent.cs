using UnityEngine;
using UnityEngine.UI;

public class UIKillerOrgTaskPigeonMsgContent : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("Btn_Get")]
	private Button btn_Get;

	[SerializeField]
	[BindField("Btn_Refuse")]
	private Button btn_Refuse;

	private UIDefaultPigeonMsgContent defaultContent;

	private PigeonMsg msg;

	private void Awake()
	{
		defaultContent = GetComponentInChildren<UIDefaultPigeonMsgContent>();
	}

	private void Start()
	{
		btn_Get.onClick.AddListener(delegate
		{
			msg.killerOrgTaskParam.task.OnGet();
			msg.killerOrgTaskParam.isProcessed = true;
			btn_Get.gameObject.SetActive(value: false);
			btn_Refuse.gameObject.SetActive(value: false);
		});
		btn_Refuse.onClick.AddListener(delegate
		{
			msg.killerOrgTaskParam.task.OnRefuse();
			msg.killerOrgTaskParam.isProcessed = true;
			btn_Get.gameObject.SetActive(value: false);
			btn_Refuse.gameObject.SetActive(value: false);
		});
	}

	public void RefreshView(PigeonMsg msg, UIPigeonMsg uiPigeonMsg)
	{
		this.msg = msg;
		defaultContent.RefreshView(msg, uiPigeonMsg, base.gameObject);
		btn_Get.gameObject.SetActive(!msg.killerOrgTaskParam.isProcessed);
		btn_Refuse.gameObject.SetActive(!msg.killerOrgTaskParam.isProcessed);
	}
}
