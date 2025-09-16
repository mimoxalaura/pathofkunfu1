using UnityEngine;
using UnityEngine.EventSystems;

public class UISystemMenuItem : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
{
	[SerializeField]
	private GameObject objSelect;

	private void Awake()
	{
		if (objSelect == null)
		{
			Transform transform = base.transform.Find("SelectImage");
			if (transform != null)
			{
				objSelect = transform.gameObject;
			}
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (objSelect != null)
		{
			objSelect.SetActive(value: true);
		}
	}

	void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
	{
		if (objSelect != null)
		{
			objSelect.SetActive(value: false);
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (objSelect != null)
		{
			objSelect.SetActive(value: false);
		}
	}
}
