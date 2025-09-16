using System;
using IEvent;
using UnityEngine;
using UnityEngine.EventSystems;

public class CommonTips : ViewMonoBehaviour
{
	public TipsShowContect m_showData = new TipsShowContect();

	private bool isCanShow;

	[SerializeField]
	[Tooltip("是否自动添加事件")]
	public bool AddEventTrigger;

	[SerializeField]
	private bool isDrap;

	private RectTransform rectTransform;

	public Action onPointEnter;

	public CommonTips SetUiData(TipsShowContect data)
	{
		m_showData = data;
		m_showData.m_triger = base.transform;
		isCanShow = true;
		if (rectTransform == null)
		{
			rectTransform = GetComponent<RectTransform>();
		}
		if (m_showData != null)
		{
			m_showData.Y = rectTransform.sizeDelta.y;
		}
		if (AddEventTrigger)
		{
			Excute_AddEventTrigger();
		}
		IEvent.EventSystem.UnBind<bool>(EventName.CommTipVisible, SetTipVisible);
		IEvent.EventSystem.Bind<bool>(EventName.CommTipVisible, SetTipVisible);
		return this;
	}

	public CommonTips UpdateTipContent(string content)
	{
		m_showData.m_content = content;
		if (m_showData.isShow)
		{
			HideTip();
			ShowTip();
		}
		return this;
	}

	public void Excute_AddEventTrigger()
	{
		EventTrigger component = GetComponent<EventTrigger>();
		if (component != null && AddEventTrigger)
		{
			UnityEngine.Object.Destroy(component);
		}
		ButtonExtension.Get(base.transform).RemoveAllEnter().RemoveAllExit()
			.AddEnter(OnPointerEnter)
			.AddExit(OnPointerExit);
	}

	public void ClearUiData()
	{
		HideTip();
		m_showData = null;
		isCanShow = false;
	}

	public void SetTriggerDelay(float delay)
	{
		if (m_showData != null)
		{
			m_showData.tipTriggerDelayTime = delay;
		}
	}

	private void OnDisable()
	{
		HideTip();
	}

	private void OnDestroy()
	{
		ClearUiData();
		IEvent.EventSystem.Fire(EventName.CloseAllTips);
		IEvent.EventSystem.UnBind<bool>(EventName.CommTipVisible, SetTipVisible);
	}

	private void SetTipVisible(bool show)
	{
		isDrap = show;
	}

	public void ShowTip()
	{
		if (isDrap || !isCanShow || m_showData.isShow)
		{
			return;
		}
		m_showData.isShow = true;
		if (m_showData.isYanChiShow)
		{
			this.DelayDoSomething(m_showData.tipTriggerDelayTime, delegate
			{
				IEvent.EventSystem.Fire(EventName.OnCommonTipsShow, m_showData);
			});
		}
		else
		{
			IEvent.EventSystem.Fire(EventName.OnCommonTipsShow, m_showData);
		}
	}

	public void HideTip()
	{
		if (isCanShow && m_showData.isShow)
		{
			m_showData.isShow = false;
			IEvent.EventSystem.Fire(EventName.OnCommonTipsShow, m_showData);
		}
	}

	private void OnPointerEnter()
	{
		onPointEnter?.Invoke();
		ShowTip();
	}

	private void OnPointerExit()
	{
		HideTip();
	}
}
