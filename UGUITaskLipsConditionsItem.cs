using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UGUITaskLipsConditionsItem : MonoBehaviour
{
	public string nodeGuid;

	public MTaskLipsInfo mTaskLipsInfo;

	public Image img_select;

	public Transform contentItem;

	public Transform btn_contentAdd_show;

	public Transform btn_contentRemove_show;

	public Transform contentListRoot_show;

	public Transform btn_contentAdd_do;

	public Transform btn_contentRemove_do;

	public Transform contentListRoot_do;

	[HideInInspector]
	public UGUITaskBranchNode uGUITaskBranchNode;

	private List<RectTransform> sizeFilterRectTrans = new List<RectTransform>();

	public void SetData(UGUITaskLipsItem lipsItem)
	{
		nodeGuid = lipsItem.nodeGuid;
		mTaskLipsInfo = lipsItem.mTaskLipsInfo;
		SetSelectState(lipsItem == UGUITaskLipsItem.currSelectItem);
	}

	public void Start()
	{
		ContentSizeFitter[] componentsInChildren = base.transform.GetComponentsInChildren<ContentSizeFitter>(includeInactive: true);
		foreach (ContentSizeFitter contentSizeFitter in componentsInChildren)
		{
			sizeFilterRectTrans.Add(contentSizeFitter.GetComponent<RectTransform>());
		}
		ButtonExtension.Get(btn_contentAdd_show).AddClick(OnClickAdd_Show);
		ButtonExtension.Get(btn_contentRemove_show).AddClick(OnClickRemove_Show);
		ButtonExtension.Get(btn_contentAdd_do).AddClick(OnClickAdd_Do);
		ButtonExtension.Get(btn_contentRemove_do).AddClick(OnClickRemove_Do);
		RebuildLayout();
	}

	private void OnEnable()
	{
		InitContentList();
		RebuildLayout();
	}

	private void RebuildLayout()
	{
		for (int num = sizeFilterRectTrans.Count - 1; num >= 0; num--)
		{
			RectTransform rectTransform = sizeFilterRectTrans[num];
			if (rectTransform != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
			}
		}
		uGUITaskBranchNode.RebuildLayout();
	}

	public void SetSelectState(bool state)
	{
		img_select.enabled = state;
	}

	private void InitContentList()
	{
		contentListRoot_show.DestroyAllChild(immediate: true);
		foreach (MTaskConditionInfo item in mTaskLipsInfo.conditionList_show)
		{
			InstantiateContentItem_Show(item);
		}
		contentListRoot_do.DestroyAllChild(immediate: true);
		foreach (MTaskConditionInfo item2 in mTaskLipsInfo.conditionList_do)
		{
			InstantiateContentItem_Do(item2);
		}
	}

	private Transform InstantiateContentItem_Show(MTaskConditionInfo mTaskConditionInfo)
	{
		Transform obj = Object.Instantiate(contentItem);
		obj.SetParent(contentListRoot_show);
		obj.localScale = Vector3.one;
		UGUITaskConditionItem component = obj.gameObject.GetComponent<UGUITaskConditionItem>();
		component.mTaskConditionInfo = mTaskConditionInfo;
		component.nodeGuid = nodeGuid;
		obj.gameObject.SetActive(value: true);
		return obj;
	}

	private Transform InstantiateContentItem_Do(MTaskConditionInfo mTaskConditionInfo)
	{
		Transform obj = Object.Instantiate(contentItem);
		obj.SetParent(contentListRoot_do);
		obj.localScale = Vector3.one;
		UGUITaskConditionItem component = obj.gameObject.GetComponent<UGUITaskConditionItem>();
		component.mTaskConditionInfo = mTaskConditionInfo;
		component.nodeGuid = nodeGuid;
		component.SetFalseTipState(state: true);
		obj.gameObject.SetActive(value: true);
		return obj;
	}

	private void OnClickAdd_Show()
	{
		UGUITaskConditionItem currSelectItem = UGUITaskConditionItem.currSelectItem;
		MTaskConditionInfo mTaskConditionInfo = new MTaskConditionInfo();
		Transform transform = InstantiateContentItem_Show(mTaskConditionInfo);
		if (currSelectItem != null && currSelectItem.nodeGuid == nodeGuid)
		{
			int num = currSelectItem.transform.GetSiblingIndex() + 1;
			mTaskLipsInfo.conditionList_show.Insert(num, mTaskConditionInfo);
			transform.SetSiblingIndex(num);
		}
		else
		{
			mTaskLipsInfo.conditionList_show.Add(mTaskConditionInfo);
		}
		RebuildLayout();
	}

	private void OnClickRemove_Show()
	{
		if (mTaskLipsInfo.conditionList_show.Count == 0)
		{
			return;
		}
		UGUITaskConditionItem currSelectItem = UGUITaskConditionItem.currSelectItem;
		int num = contentListRoot_show.childCount - 1;
		if (currSelectItem != null && currSelectItem.nodeGuid == nodeGuid)
		{
			num = currSelectItem.transform.GetSiblingIndex();
			if (num + 1 < mTaskLipsInfo.conditionList_show.Count)
			{
				UGUITaskConditionItem component = contentListRoot_show.GetChild(num + 1).GetComponent<UGUITaskConditionItem>();
				component.SetSelectState(state: true);
				UGUITaskConditionItem.currSelectItem = component;
			}
			else
			{
				UGUITaskConditionItem.currSelectItem = null;
			}
		}
		mTaskLipsInfo.conditionList_show.RemoveAt(num);
		Object.DestroyImmediate(contentListRoot_show.GetChild(num).gameObject);
		RebuildLayout();
	}

	private void OnClickAdd_Do()
	{
		UGUITaskConditionItem currSelectItem = UGUITaskConditionItem.currSelectItem;
		MTaskConditionInfo mTaskConditionInfo = new MTaskConditionInfo();
		Transform transform = InstantiateContentItem_Do(mTaskConditionInfo);
		if (currSelectItem != null && currSelectItem.nodeGuid == nodeGuid)
		{
			int num = currSelectItem.transform.GetSiblingIndex() + 1;
			mTaskLipsInfo.conditionList_do.Insert(num, mTaskConditionInfo);
			transform.SetSiblingIndex(num);
		}
		else
		{
			mTaskLipsInfo.conditionList_do.Add(mTaskConditionInfo);
		}
		RebuildLayout();
	}

	private void OnClickRemove_Do()
	{
		if (mTaskLipsInfo.conditionList_do.Count == 0)
		{
			return;
		}
		UGUITaskConditionItem currSelectItem = UGUITaskConditionItem.currSelectItem;
		int num = contentListRoot_do.childCount - 1;
		if (currSelectItem != null && currSelectItem.nodeGuid == nodeGuid)
		{
			num = currSelectItem.transform.GetSiblingIndex();
			if (num + 1 < mTaskLipsInfo.conditionList_do.Count)
			{
				UGUITaskConditionItem component = contentListRoot_do.GetChild(num + 1).GetComponent<UGUITaskConditionItem>();
				component.SetSelectState(state: true);
				UGUITaskConditionItem.currSelectItem = component;
			}
			else
			{
				UGUITaskConditionItem.currSelectItem = null;
			}
		}
		mTaskLipsInfo.conditionList_do.RemoveAt(num);
		Object.DestroyImmediate(contentListRoot_do.GetChild(num).gameObject);
		RebuildLayout();
	}
}
