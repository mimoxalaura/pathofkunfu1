using System.Collections.Generic;
using GProject.Data;
using Torn;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MixSkillCard : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler
{
	private RectTransform rectTransform;

	private Canvas canvas;

	private GameObject draggedObjectClone;

	private GameObject targetImage;

	private bool isMouseOver;

	public GameObject ShowDetailsObj;

	private void Start()
	{
		rectTransform = GetComponent<RectTransform>();
		canvas = GetComponentInParent<Canvas>();
		isMouseOver = false;
		UIAttributeExtra.Instance.isDrag = false;
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		draggedObjectClone = Object.Instantiate(base.gameObject, base.transform.parent);
		draggedObjectClone.GetComponent<Image>().raycastTarget = false;
		draggedObjectClone.GetComponent<RectTransform>().localScale = new Vector3(0.8f, 0.8f, 1f);
		CanvasGroup canvasGroup = draggedObjectClone.AddComponent<CanvasGroup>();
		canvasGroup.blocksRaycasts = false;
		canvasGroup.alpha = 0.6f;
		Vector2 anchoredPosition = rectTransform.anchoredPosition;
		Vector2 sizeDelta = rectTransform.sizeDelta;
		draggedObjectClone.GetComponent<RectTransform>().anchoredPosition = anchoredPosition;
		draggedObjectClone.GetComponent<RectTransform>().sizeDelta = sizeDelta;
		UIAttributeExtra.Instance.isDrag = true;
	}

	public void OnDrag(PointerEventData eventData)
	{
		if (draggedObjectClone != null)
		{
			draggedObjectClone.transform.position = Input.mousePosition;
		}
		targetImage = GetTargetImageUnderMouse();
		UIAttributeExtra.Instance.isDrag = true;
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		if (targetImage != null)
		{
			ReplaceTargetImage(targetImage);
		}
		if (draggedObjectClone != null)
		{
			Object.Destroy(draggedObjectClone);
		}
		UIAttributeExtra.Instance.isDrag = false;
	}

	private GameObject GetTargetImageUnderMouse()
	{
		PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
		pointerEventData.position = Input.mousePosition;
		List<RaycastResult> list = new List<RaycastResult>();
		EventSystem.current.RaycastAll(pointerEventData, list);
		foreach (RaycastResult item in list)
		{
			if (item.gameObject.CompareTag("TargetImage"))
			{
				return item.gameObject;
			}
		}
		return null;
	}

	private void ReplaceTargetImage(GameObject targetImage)
	{
		if (targetImage != null)
		{
			string text = base.transform.parent.name;
			targetImage.GetComponent<Image>().sprite = GetComponent<Image>().sprite;
			if (targetImage.transform.parent != null)
			{
				targetImage.transform.parent.name = text;
			}
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		isMouseOver = true;
		BattleSkillData battleSkillDataByName = Singleton<GDataManager>.Instance.GetBattleSkillDataByName(base.transform.parent.name);
		if ((bool)GameObject.Find("Des_Main"))
		{
			if (ShowDetailsObj != null)
			{
				ShowDetailsObj.SetActive(value: true);
			}
			if ((bool)GameObject.Find("Des_Name"))
			{
				GameObject.Find("Des_Name").gameObject.GetComponent<Text>().text = battleSkillDataByName.SkillName;
			}
			if ((bool)GameObject.Find("Des_Des"))
			{
				GameObject.Find("Des_Des").gameObject.GetComponent<Text>().text = battleSkillDataByName.Des;
			}
			Color color = GetComponent<Image>().color;
			color.a = 0.5f;
			GetComponent<Image>().color = color;
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if ((bool)GameObject.Find("Des_Main"))
		{
			if (ShowDetailsObj != null)
			{
				ShowDetailsObj.SetActive(value: false);
			}
			isMouseOver = false;
			Color color = GetComponent<Image>().color;
			color.a = 1f;
			GetComponent<Image>().color = color;
			if ((bool)GameObject.Find("Des_Name"))
			{
				GameObject.Find("Des_Name").gameObject.GetComponent<Text>().text = "";
			}
			if ((bool)GameObject.Find("Des_Des"))
			{
				GameObject.Find("Des_Des").gameObject.GetComponent<Text>().text = "";
			}
		}
	}

	public void OnSubmit()
	{
		UI_MixSkillPanel uI_MixSkillPanel = Object.FindObjectOfType<UI_MixSkillPanel>();
		if ((bool)uI_MixSkillPanel)
		{
			Transform trans = uI_MixSkillPanel.transform.FindChildByName("Show/SelectArea");
			UIAttributeExtra.Instance.SetSelectable(trans, isBack: true);
			UIAttributeExtra.Instance.AddOkOrBack(uI_MixSkillPanel.transform);
		}
		UIAttributeExtra.Instance.ChangeSkillData(base.transform.parent.name);
	}
}
