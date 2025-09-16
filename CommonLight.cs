using System;
using DG.Tweening;
using IEvent;
using UnityEngine;

public class CommonLight : MonoBehaviour
{
	private SpriteRenderer m_texRender;

	private Tweener tweener;

	private void Start()
	{
		EventSystem.Bind<LightTypeGMap>(EventName.UpdateTimeFrame, Weather);
		m_texRender = base.transform.GetComponent<SpriteRenderer>();
		if ((bool)m_texRender)
		{
			Color colorByTianSe = GetColorByTianSe(Singleton<GDataManager>.Instance.m_currTianSe);
			LightDoColor(m_texRender.color, colorByTianSe, 3f, null);
		}
	}

	private void OnDestroy()
	{
		EventSystem.UnBind<LightTypeGMap>(EventName.UpdateTimeFrame, Weather);
	}

	private void Weather(LightTypeGMap shiCheng)
	{
		Color colorByTianSe = GetColorByTianSe(shiCheng);
		if ((bool)m_texRender)
		{
			LightDoColor(m_texRender.color, colorByTianSe, 3f, null);
		}
	}

	private Color GetColorByTianSe(LightTypeGMap shiCheng)
	{
		Color result = new Color(1f, 1f, 1f, 1f);
		switch (shiCheng)
		{
		case LightTypeGMap.黑夜:
			result = new Color(0.0509f, 0.0941f, 0.1647f, 1f);
			break;
		case LightTypeGMap.清晨:
			result = new Color(0.3843137f, 0.5843138f, 0.7960784f, 1f);
			break;
		case LightTypeGMap.白天:
			return Color.white;
		case LightTypeGMap.黄昏:
			result = new Color(1f, 0.7406033f, 0.5981132f, 1f);
			break;
		}
		return result;
	}

	public void LightDoColor(Color current, Color target, float time, Action callBack)
	{
		if (!m_texRender)
		{
			return;
		}
		if (tweener != null)
		{
			tweener.Complete();
			if (tweener != null)
			{
				tweener.Kill();
				tweener = null;
			}
		}
		m_texRender.color = current;
		tweener = DOTween.To(() => m_texRender.color, delegate(Color color)
		{
			m_texRender.color = color;
		}, target, time).OnComplete(delegate
		{
			tweener = null;
			callBack?.Invoke();
		});
	}
}
