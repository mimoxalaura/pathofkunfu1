using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(LayoutElement))]
public class DragDrop : MonoBehaviour, IDragHandler, IEventSystemHandler, IEndDragHandler, IBeginDragHandler
{
	public static float thresholdOverlap = 0.4f;

	public bool isTree;

	private int startIndex;

	private int sibling;

	private int sibling_original;

	private int currTotalcount;

	private float topPadding;

	private float height;

	private float spacing;

	private float dropNormalizeDis;

	private DragDropContent dragDropContent;

	private VerticalLayoutGroup layoutGroup;

	private LayoutElement layoutElement;

	private RectTransform rectTransform;

	private void Start()
	{
	}

	private void OnEnable()
	{
		dragDropContent = base.transform.parent.GetComponent<DragDropContent>();
		layoutGroup = base.transform.parent.GetComponent<VerticalLayoutGroup>();
		layoutElement = GetComponent<LayoutElement>();
		rectTransform = GetComponent<RectTransform>();
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		if (dragDropContent.enabled)
		{
			topPadding = layoutGroup.padding.top;
			spacing = layoutGroup.spacing;
			height = rectTransform.sizeDelta.y;
			dragDropContent.OnBeginDragDrop?.Invoke(base.transform);
			currTotalcount = base.transform.parent.childCount;
			startIndex = base.transform.GetSiblingIndex();
			dragDropContent.ActivedEmpty();
			base.transform.SetSiblingIndex(currTotalcount - 1);
			layoutElement.ignoreLayout = true;
		}
	}

	public void OnDrag(PointerEventData eventData)
	{
		if (dragDropContent.enabled)
		{
			base.transform.position = new Vector3(base.transform.position.x, eventData.position.y, base.transform.position.z);
			if (isTree)
			{
				dropNormalizeDis = (rectTransform.anchoredPosition.y - topPadding) % (height + spacing);
				dropNormalizeDis = Mathf.Abs(dropNormalizeDis / height);
			}
			sibling_original = -(int)((rectTransform.anchoredPosition.y - topPadding) / (height + spacing));
			sibling = Mathf.Clamp(sibling_original, 0, currTotalcount - 1);
			if (isTree && (dropNormalizeDis <= thresholdOverlap || sibling_original != sibling || sibling < 0))
			{
				dragDropContent.DeActivedEmpty();
			}
			else
			{
				dragDropContent.ActivedEmpty();
				dragDropContent.SetEmpty(sibling);
			}
			if (isTree)
			{
				sibling--;
			}
		}
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		if (dragDropContent.enabled)
		{
			ChangeSibling();
			if (isTree)
			{
				dragDropContent.OnDragDrop_Accu?.Invoke(base.transform, sibling, sibling_original, dropNormalizeDis);
			}
			else
			{
				dragDropContent.OnDragDrop?.Invoke(startIndex, sibling);
			}
		}
	}

	private void ChangeSibling()
	{
		dragDropContent.DeActivedEmpty();
		if (!isTree)
		{
			base.transform.SetSiblingIndex(sibling);
		}
		layoutElement.ignoreLayout = false;
	}
}
