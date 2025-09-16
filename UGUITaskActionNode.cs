using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UGUITaskActionNode : UGUIBaseUnitNode
{
	public Transform btn_contentAdd;

	public Transform btn_contentRemove;

	public Transform contentListRoot;

	public Transform contentItem;

	public DragDropContent dragDropContent;

	private List<RectTransform> sizeFilterRectTrans = new List<RectTransform>();

	private TaskActionNode taskActionNode;

	public override void Start()
	{
		base.Start();
		taskActionNode = node as TaskActionNode;
		ContentSizeFitter[] componentsInParent = contentListRoot.GetComponentsInParent<ContentSizeFitter>();
		foreach (ContentSizeFitter contentSizeFitter in componentsInParent)
		{
			sizeFilterRectTrans.Add(contentSizeFitter.GetComponent<RectTransform>());
		}
		ButtonExtension.Get(btn_contentAdd).AddClick(OnClickAdd);
		ButtonExtension.Get(btn_contentRemove).AddClick(OnClickRemove);
		DragDropContent obj = dragDropContent;
		obj.OnDragDrop = (Action<int, int>)Delegate.Remove(obj.OnDragDrop, new Action<int, int>(OnContentListDragDrop));
		DragDropContent obj2 = dragDropContent;
		obj2.OnDragDrop = (Action<int, int>)Delegate.Combine(obj2.OnDragDrop, new Action<int, int>(OnContentListDragDrop));
		InitContentList();
		UpdateGUI();
	}

	private void OnDestroy()
	{
		if (UGUITaskActionItem.currSelectItem != null && UGUITaskActionItem.currSelectItem.nodeGuid == taskActionNode.guid)
		{
			UGUITaskActionItem.currSelectItem = null;
		}
	}

	public override void UpdateGUI()
	{
		node.GetInputPort("prev");
	}

	private void InitContentList()
	{
		foreach (MTaskActionInfoHandle mTaskActionInfoHandle in taskActionNode.mTaskActionInfoHandles)
		{
			InstantiateContentItem(mTaskActionInfoHandle);
		}
	}

	private Transform InstantiateContentItem(MTaskActionInfoHandle handle)
	{
		Transform obj = UnityEngine.Object.Instantiate(contentItem);
		obj.SetParent(contentListRoot);
		obj.localScale = Vector3.one;
		UGUITaskActionItem component = obj.gameObject.GetComponent<UGUITaskActionItem>();
		component.mTaskActionInfoHandle = handle;
		component.nodeGuid = taskActionNode.guid;
		obj.gameObject.SetActive(value: true);
		return obj;
	}

	private void RebuildLayout()
	{
		foreach (RectTransform sizeFilterRectTran in sizeFilterRectTrans)
		{
			if (sizeFilterRectTran != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(sizeFilterRectTran);
			}
		}
	}

	private void OnContentListDragDrop(int start, int end)
	{
		if (start == end)
		{
			return;
		}
		int count = taskActionNode.mTaskActionInfoHandles.Count;
		if (start >= count || end >= count)
		{
			Debug.LogError($"对话内容长度异常{start}/{end}, count:{count}");
			return;
		}
		MTaskActionInfoHandle item = taskActionNode.mTaskActionInfoHandles[start];
		taskActionNode.mTaskActionInfoHandles.RemoveAt(start);
		List<MTaskActionInfoHandle> list = taskActionNode.mTaskActionInfoHandles.Copy();
		taskActionNode.mTaskActionInfoHandles.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			if (i == end)
			{
				taskActionNode.mTaskActionInfoHandles.Add(item);
			}
			taskActionNode.mTaskActionInfoHandles.Add(list[i]);
			if (i == list.Count - 1 && end > i)
			{
				taskActionNode.mTaskActionInfoHandles.Add(item);
			}
		}
	}

	private void OnClickAdd()
	{
		UGUITaskActionItem currSelectItem = UGUITaskActionItem.currSelectItem;
		MTaskActionInfoHandle mTaskActionInfoHandle = new MTaskActionInfoHandle();
		Transform transform = InstantiateContentItem(mTaskActionInfoHandle);
		if (currSelectItem != null && currSelectItem.nodeGuid == taskActionNode.guid)
		{
			int num = currSelectItem.transform.GetSiblingIndex() + 1;
			taskActionNode.mTaskActionInfoHandles.Insert(num, mTaskActionInfoHandle);
			transform.SetSiblingIndex(num);
		}
		else
		{
			taskActionNode.mTaskActionInfoHandles.Add(mTaskActionInfoHandle);
		}
		RebuildLayout();
	}

	private void OnClickRemove()
	{
		if (taskActionNode.mTaskActionInfoHandles.Count == 0)
		{
			return;
		}
		UGUITaskActionItem currSelectItem = UGUITaskActionItem.currSelectItem;
		int num = contentListRoot.childCount - 1;
		if (currSelectItem != null && currSelectItem.nodeGuid == taskActionNode.guid)
		{
			num = currSelectItem.transform.GetSiblingIndex();
			if (num + 1 < taskActionNode.mTaskActionInfoHandles.Count)
			{
				UGUITaskActionItem component = contentListRoot.GetChild(num + 1).GetComponent<UGUITaskActionItem>();
				component.SetSelectState(state: true);
				UGUITaskActionItem.currSelectItem = component;
			}
			else
			{
				UGUITaskActionItem.currSelectItem = null;
			}
		}
		taskActionNode.mTaskActionInfoHandles.RemoveAt(num);
		UnityEngine.Object.Destroy(contentListRoot.GetChild(num).gameObject);
		this.DelayDoSomething(0.1f, RebuildLayout);
	}

	private void OnChangeDropdown(int val)
	{
	}
}
