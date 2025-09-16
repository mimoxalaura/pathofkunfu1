using IEvent;
using UnityEngine;
using UnityEngine.UI;

public class UIMapBufferItem : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("icon")]
	private Image m_icon;

	[SerializeField]
	[BindField("icon")]
	private CommonTips m_tips;

	private MapBufferData m_mapBufferData;

	private long m_time;

	private bool m_isShowTime;

	public void SetBufferData(string id, long time, bool isShowTime = false)
	{
		m_mapBufferData = Singleton<GDataManager>.Instance.GetMapBufferData(id);
		if (m_mapBufferData != null)
		{
			Sprite modBuffCustomIconSprite = m_mapBufferData.GetModBuffCustomIconSprite();
			if (modBuffCustomIconSprite == null)
			{
				Singleton<GDataManager>.Instance.LoadIcon(m_icon, m_mapBufferData.icon, ShowSprite);
			}
			else
			{
				m_icon.sprite = modBuffCustomIconSprite;
				ShowSprite(modBuffCustomIconSprite);
			}
			m_time = time;
			m_isShowTime = isShowTime;
		}
		else
		{
			DeBugHelper.LogError("BuffId找不到" + id);
			base.gameObject.SetActive(value: false);
		}
	}

	private void ShowSprite(Sprite sprite)
	{
		if (m_icon.sprite == null)
		{
			DeBugHelper.LogError("Buff图片找不到" + m_mapBufferData.icon);
			base.gameObject.SetActive(value: false);
		}
	}

	private void OnDestroy()
	{
		TipsShowContect tipsShowContect = new TipsShowContect();
		tipsShowContect.isShow = false;
		EventSystem.Fire(EventName.OnCommonTipsShow, tipsShowContect);
	}

	public void OnZyPointerEnter()
	{
		if (m_mapBufferData == null)
		{
			return;
		}
		TipsShowContect tipsShowContect = new TipsShowContect();
		tipsShowContect.isYanChiShow = false;
		tipsShowContect.m_title = m_mapBufferData.GetBuffName();
		string buffDes = m_mapBufferData.GetBuffDes();
		tipsShowContect.m_content = buffDes;
		if (m_isShowTime)
		{
			int time = m_mapBufferData.GetTime();
			if (time == -1)
			{
				tipsShowContect.m_contentTime = -1L;
			}
			else
			{
				long num = Singleton<GDataManager>.Instance.playerData.gameTime - m_time;
				num = ((num <= 0) ? 0 : num);
				tipsShowContect.m_contentTime = time - num;
				tipsShowContect.m_contentTime = ((tipsShowContect.m_contentTime <= 0) ? 0 : tipsShowContect.m_contentTime);
			}
		}
		m_tips.SetUiData(tipsShowContect).ShowTip();
	}

	public void OnZzPointerExit()
	{
		TipsShowContect tipsShowContect = new TipsShowContect();
		tipsShowContect.isShow = false;
		EventSystem.Fire(EventName.OnCommonTipsShow, tipsShowContect);
	}
}
