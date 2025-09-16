using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonDrag : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IEndDragHandler, IDragHandler
{
	public ScrollRect m_scrollRect;

	public void OnBeginDrag(PointerEventData data)
	{
		if (m_scrollRect != null)
		{
			m_scrollRect.OnBeginDrag(data);
		}
	}

	public void OnDrag(PointerEventData data)
	{
		if (m_scrollRect != null)
		{
			m_scrollRect.OnDrag(data);
		}
	}

	public void OnEndDrag(PointerEventData data)
	{
		if (m_scrollRect != null)
		{
			m_scrollRect.OnEndDrag(data);
		}
	}

	public void CloseScroll(bool isOpen)
	{
		if (m_scrollRect != null)
		{
			m_scrollRect.enabled = isOpen;
		}
	}
}
