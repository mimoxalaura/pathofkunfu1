using System.Collections;
using IEvent;
using UnityEngine;
using UnityEngine.EventSystems;

public class ItemDrag : MonoBehaviour, IDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler, IDropHandler
{
	private GameObject drag_icon;

	private Vector3 offset;

	[SerializeField]
	private GameObject dragTarget;

	private Transform tran_canvas;

	[SerializeField]
	private int IEventNum;

	private bool isDraging;

	public bool canDrag = true;

	private Transform FindCanvas(Transform tran)
	{
		Canvas component = tran.GetComponent<Canvas>();
		if ((bool)component)
		{
			return component.transform;
		}
		Transform parent = tran.parent;
		if ((bool)parent)
		{
			return FindCanvas(parent);
		}
		return null;
	}

	private IEnumerator Start()
	{
		tran_canvas = FindCanvas(base.transform);
		bool state = canDrag;
		canDrag = false;
		yield return null;
		canDrag = state;
	}

	private void OnDisable()
	{
		if (drag_icon != null)
		{
			Object.Destroy(drag_icon);
		}
	}

	public void Update()
	{
		if (isDraging && !Input.GetMouseButton(0))
		{
			OnEndDrag(null);
		}
	}

	public void OnDrag(PointerEventData eventData)
	{
		if (!canDrag)
		{
			return;
		}
		IEvent.EventSystem.Fire(EventName.CommTipVisible, arg1: true);
		if (!(drag_icon == null))
		{
			RectTransform component = drag_icon.GetComponent<RectTransform>();
			if (RectTransformUtility.ScreenPointToWorldPointInRectangle(component, eventData.position, eventData.enterEventCamera, out var worldPoint))
			{
				component.position = new Vector3(worldPoint.x - offset.x, worldPoint.y + offset.y);
			}
			if (IEventNum == 3)
			{
				IEvent.EventSystem.Fire(EventName.DragGrid, eventData.pointerEnter?.name, dragTarget.GetComponent<UIXingLiangItem>());
			}
			IEvent.EventSystem.Fire(EventName.DragItemYp);
		}
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		if (canDrag)
		{
			isDraging = true;
			IEvent.EventSystem.Fire(EventName.CommTipVisible, arg1: true);
			if (drag_icon != null)
			{
				Object.Destroy(drag_icon);
			}
			drag_icon = Object.Instantiate(dragTarget);
			drag_icon.transform.SetParent(tran_canvas, worldPositionStays: true);
			drag_icon.AddComponent<CanvasGroup>().blocksRaycasts = false;
			RectTransform component = drag_icon.GetComponent<RectTransform>();
			offset = new Vector3(component.rect.width / 2f, component.rect.height / 2f, 0f);
			IEvent.EventSystem.Fire(EventName.DragGridBegin, dragTarget.name);
			IEvent.EventSystem.Fire(EventName.DragItemYp);
		}
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		if (!canDrag)
		{
			return;
		}
		isDraging = false;
		IEvent.EventSystem.Fire(EventName.CommTipVisible, arg1: false);
		if (drag_icon != null)
		{
			switch (IEventNum)
			{
			case 0:
				IEvent.EventSystem.Fire(EventName.OnXingLiangCV, dragTarget.name);
				IEvent.EventSystem.Fire(EventName.DragItemYpEnd);
				break;
			case 1:
				IEvent.EventSystem.Fire(EventName.OnSkillPt, dragTarget.name);
				break;
			case 2:
				IEvent.EventSystem.Fire(EventName.OnSkillMIJuan, dragTarget.name);
				break;
			case 3:
				IEvent.EventSystem.Fire(EventName.DragGridEnd, (eventData == null) ? base.name : eventData.pointerEnter?.name, dragTarget.GetComponent<UIXingLiangItem>());
				break;
			}
			Object.Destroy(drag_icon);
		}
	}

	public void OnDrop(PointerEventData eventData)
	{
	}
}
