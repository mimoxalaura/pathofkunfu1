using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PigeonMsgItem : ViewMonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	[SerializeField]
	[BindField("Txt_Title")]
	private Text txt_Title;

	[SerializeField]
	[BindField("Txt_ReceiveTime")]
	private Text txt_ReceiveTime;

	[SerializeField]
	[BindField("Img_Unread")]
	private Image img_Unread;

	[SerializeField]
	[BindField("Img_AlreadyRead")]
	private Image img_AlreadyRead;

	[SerializeField]
	[BindField("Toggle_Selected")]
	private Toggle toggle_Selected;

	[SerializeField]
	[BindField("Go_Frame")]
	private GameObject go_Frame;

	public PigeonMsg Msg { get; private set; }

	public void OnPointerEnter(PointerEventData eventData)
	{
		go_Frame.SetActive(value: true);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		go_Frame.SetActive(value: false);
	}

	public void InitRedPoint()
	{
		GamePlaySingleton<RedPointManager>.Instance.AddRedPoint((ERedPointID)(580000 + Msg.id), base.transform, ERedPointID.PigeonMsg, -130f, 57f);
	}

	public void UpdateRedPoint()
	{
		GamePlaySingleton<RedPointManager>.Instance.UpdateShowRed((ERedPointID)(580000 + Msg.id));
	}

	public void RefreshView(PigeonMsg msg)
	{
		Msg = msg;
		txt_Title.text = msg.title;
		txt_ReceiveTime.text = TimeUtil.GetGameTime(msg.timeStamp);
		if (WordManager.Singleton.Open)
		{
			txt_Title.text = msg.title.Replace("旁人书信", "Message");
			txt_ReceiveTime.text = TimeUtil.GetGameTime(msg.timeStamp).Replace("年", "year").Replace("月", "month")
				.Replace("日", "day")
				.Replace("第", "");
		}
		img_AlreadyRead.gameObject.SetActive(msg.isShowInAlreadyReadTab);
		img_Unread.gameObject.SetActive(!msg.isShowInAlreadyReadTab);
		InitRedPoint();
		UpdateRedPoint();
	}

	public void SetToggleCallback(UnityAction<bool> callback)
	{
		toggle_Selected.onValueChanged.RemoveAllListeners();
		toggle_Selected.onValueChanged.AddListener(callback);
	}

	public void ShowToggle(bool isShow)
	{
		toggle_Selected.gameObject.SetActive(isShow);
		if (!isShow)
		{
			toggle_Selected.SetIsOnWithoutNotify(value: false);
		}
	}
}
