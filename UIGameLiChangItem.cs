using IEvent;
using UnityEngine;
using UnityEngine.UI;

public class UIGameLiChangItem : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("Tip1/Txt")]
	private Text m_text1;

	[SerializeField]
	[BindField("Tip2")]
	private Text m_text2;

	[SerializeField]
	[BindField("img_Normal")]
	private Image img_Normal;

	[SerializeField]
	[BindField("img_Normal/img_Select")]
	private Image img_Select;

	private LichangData m_sxData;

	public void SetUiData(LichangData data)
	{
		m_text1.text = data.name;
		m_text2.text = data.name;
		m_sxData = data;
		Singleton<GDataManager>.Instance.LoadAvatarPath(img_Normal, data.iconNormal);
		Singleton<GDataManager>.Instance.LoadAvatarPath(img_Select, data.iconSelect);
	}

	public void OnPointerEnter()
	{
		TipsShowContect tipsShowContect = new TipsShowContect();
		tipsShowContect.m_title = m_sxData.name;
		tipsShowContect.m_content = m_sxData.tip;
		tipsShowContect.m_triger = base.transform;
		tipsShowContect.isShow = true;
		EventSystem.Fire(EventName.OnCommonTipsShow, tipsShowContect);
	}

	public void OnPointerExit()
	{
		TipsShowContect tipsShowContect = new TipsShowContect();
		tipsShowContect.isShow = false;
		EventSystem.Fire(EventName.OnCommonTipsShow, tipsShowContect);
	}
}
