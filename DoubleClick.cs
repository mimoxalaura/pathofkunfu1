using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class DoubleClick : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	private float lastClickTime;

	private float doubleClickInterval = 0.5f;

	private Action myAction;

	public void SetAction(Action action)
	{
		myAction = action;
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (Time.time < lastClickTime + doubleClickInterval)
		{
			myAction?.Invoke();
		}
		lastClickTime = Time.time;
	}

	public void OnSubmit()
	{
		myAction?.Invoke();
	}
}
