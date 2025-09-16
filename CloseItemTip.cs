using IEvent;
using UnityEngine;

public class CloseItemTip : MonoBehaviour
{
	private void Awake()
	{
		EventSystem.Bind(EventName.CloseItemTip, OnCloseItemTip);
	}

	private void OnDestroy()
	{
		EventSystem.Bind(EventName.CloseItemTip, OnCloseItemTip);
	}

	private void OnCloseItemTip()
	{
		Object.Destroy(base.gameObject);
	}
}
