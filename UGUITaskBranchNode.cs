using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class UGUITaskBranchNode : UGUIBaseUnitNode
{
	public Dropdown dropDown_type;

	public GameObject g_branch_conditions;

	public GameObject g_branch_battle;

	public GameObject g_branch_lips;

	public UGUITaskNpcOptionDropDown dropDownHandle_BattleNpc;

	public UGUIBattleIdOptionDropDown dropDownHandle_BattleId;

	public Transform btn_contentAdd_Con;

	public Transform btn_contentRemove_Con;

	public Transform contentListRoot_Con;

	public Transform contentItem_Con;

	public Transform btn_contentAdd_Lips;

	public Transform btn_contentRemove_Lips;

	public Transform contentListRoot_Lips;

	public Transform contentItem_Lips;

	public UGUITaskNpcOptionDropDown dropDownHandle_DialogNpc;

	public InputField inputDialogContent;

	private List<RectTransform> sizeFilterRectTrans = new List<RectTransform>();

	[SerializeField]
	private GameObject go_outputPort_main;

	private List<UGUIPort> outputPort_main;

	private TaskBranchNode taskBranchNode;

	private MTaskActionInfo_Battle mTaskActionInfo_Battle;

	private MTaskActionInfo_Dialog mTaskActionInfo_dialogWithLips;

	public DragDropContent dragDropContent_lips;

	public UGUITaskLipsConditionsItem uGUITaskLipsConditionsItem;

	[HideInInspector]
	public UGUITaskLipsItem currUnfoldLipsItem;

	public override void Start()
	{
		base.Start();
		taskBranchNode = node as TaskBranchNode;
		uGUITaskLipsConditionsItem.uGUITaskBranchNode = this;
		ContentSizeFitter[] componentsInChildren = base.transform.GetComponentsInChildren<ContentSizeFitter>(includeInactive: true);
		foreach (ContentSizeFitter contentSizeFitter in componentsInChildren)
		{
			sizeFilterRectTrans.Add(contentSizeFitter.GetComponent<RectTransform>());
		}
		outputPort_main = go_outputPort_main.GetComponentsInChildren<UGUIPort>().ToList();
		mTaskActionInfo_Battle = taskBranchNode.mTaskActionInfo_battle;
		mTaskActionInfo_dialogWithLips = taskBranchNode.mTaskActionInfo_dialogWithLips;
		dropDown_type.value = (int)taskBranchNode.branchType;
		dropDown_type.onValueChanged.AddListener(OnChangeDropdown_type);
		dropDownHandle_BattleNpc.SetOption(mTaskActionInfo_Battle.npcIndex);
		dropDownHandle_BattleId.SetOption(mTaskActionInfo_Battle.battleId);
		dropDownHandle_BattleNpc.onValueChanged.AddListener(OnChangeDropdown_BattleNpc);
		dropDownHandle_BattleId.onValueChanged.AddListener(OnChangeDropdown_BattleId);
		dropDownHandle_DialogNpc.SetOption(mTaskActionInfo_dialogWithLips.npcIndex);
		dropDownHandle_DialogNpc.onValueChanged.AddListener(OnChangeDropdown_DialogNpc);
		inputDialogContent.text = mTaskActionInfo_dialogWithLips.dialogContent;
		inputDialogContent.onValueChanged.AddListener(OnChangeDialogContent);
		ButtonExtension.Get(btn_contentAdd_Con).AddClick(OnClickAdd_Con);
		ButtonExtension.Get(btn_contentRemove_Con).AddClick(OnClickRemove_Con);
		ButtonExtension.Get(btn_contentAdd_Lips).AddClick(OnClickAdd_Lips);
		ButtonExtension.Get(btn_contentRemove_Lips).AddClick(OnClickRemove_Lips);
		DragDropContent dragDropContent = dragDropContent_lips;
		dragDropContent.OnDragDrop = (Action<int, int>)Delegate.Remove(dragDropContent.OnDragDrop, new Action<int, int>(OnLipsContentListDragDrop));
		DragDropContent dragDropContent2 = dragDropContent_lips;
		dragDropContent2.OnDragDrop = (Action<int, int>)Delegate.Combine(dragDropContent2.OnDragDrop, new Action<int, int>(OnLipsContentListDragDrop));
		DragDropContent dragDropContent3 = dragDropContent_lips;
		dragDropContent3.OnBeginDragDrop = (Action<Transform>)Delegate.Remove(dragDropContent3.OnBeginDragDrop, new Action<Transform>(OnLipsContentListBeginDrag));
		DragDropContent dragDropContent4 = dragDropContent_lips;
		dragDropContent4.OnBeginDragDrop = (Action<Transform>)Delegate.Combine(dragDropContent4.OnBeginDragDrop, new Action<Transform>(OnLipsContentListBeginDrag));
		InitContentList();
		UpdateBrachType();
		UpdateGUI();
		RebuildLayout();
	}

	private void OnDestroy()
	{
	}

	public override void UpdateGUI()
	{
	}

	private void UpdateBrachType()
	{
		TaskBranchNode.BranchType branchType = taskBranchNode.branchType;
		g_branch_conditions.SetActive(branchType == TaskBranchNode.BranchType.Conditions);
		g_branch_battle.SetActive(branchType == TaskBranchNode.BranchType.Battle);
		g_branch_lips.SetActive(branchType == TaskBranchNode.BranchType.Lips);
		if (branchType == TaskBranchNode.BranchType.Lips)
		{
			go_outputPort_main.SetActive(value: false);
			outputPort_main.ForEach(delegate(UGUIPort d)
			{
				d.SetActiveConnection(state: false);
			});
			contentListRoot_Lips.GetComponentsInChildren<UGUIPort>().ToList().ForEach(delegate(UGUIPort d)
			{
				d.SetActiveConnection(state: true);
			});
		}
		else
		{
			go_outputPort_main.SetActive(value: true);
			outputPort_main.ForEach(delegate(UGUIPort d)
			{
				d.SetActiveConnection(state: true);
			});
			contentListRoot_Lips.GetComponentsInChildren<UGUIPort>().ToList().ForEach(delegate(UGUIPort d)
			{
				d.SetActiveConnection(state: false);
			});
		}
		RebuildLayout();
	}

	private void OnChangeDropdown_type(int val)
	{
		taskBranchNode.branchType = (TaskBranchNode.BranchType)val;
		UpdateBrachType();
	}

	private void OnChangeDropdown_BattleNpc(int val)
	{
		mTaskActionInfo_Battle.npcIndex = val;
	}

	private void OnChangeDropdown_BattleId(int val)
	{
		mTaskActionInfo_Battle.battleId = val;
	}

	private void OnChangeDropdown_DialogNpc(int val)
	{
		mTaskActionInfo_dialogWithLips.npcIndex = val;
	}

	private void OnChangeDialogContent(string value)
	{
		mTaskActionInfo_dialogWithLips.dialogContent = value;
	}

	private void InitContentList()
	{
		foreach (MTaskConditionInfo mTaskConditionInfo in taskBranchNode.mTaskConditionInfos)
		{
			InstantiateContentItem_Con(mTaskConditionInfo);
		}
		foreach (MTaskLipsInfo lip in taskBranchNode.mTaskActionInfo_dialogWithLips.lips)
		{
			InstantiateContentItem_Lips(lip);
		}
	}

	private Transform InstantiateContentItem_Con(MTaskConditionInfo mTaskConditionInfo)
	{
		Transform obj = UnityEngine.Object.Instantiate(contentItem_Con);
		obj.SetParent(contentListRoot_Con);
		obj.localScale = Vector3.one;
		UGUITaskConditionItem component = obj.gameObject.GetComponent<UGUITaskConditionItem>();
		component.mTaskConditionInfo = mTaskConditionInfo;
		component.nodeGuid = taskBranchNode.guid;
		obj.gameObject.SetActive(value: true);
		return obj;
	}

	private Transform InstantiateContentItem_Lips(MTaskLipsInfo mTaskLipsInfo)
	{
		Transform obj = UnityEngine.Object.Instantiate(contentItem_Lips);
		obj.SetParent(contentListRoot_Lips);
		obj.localScale = Vector3.one;
		UGUITaskLipsItem component = obj.gameObject.GetComponent<UGUITaskLipsItem>();
		component.uGUITaskBranchNode = this;
		component.mTaskLipsInfo = mTaskLipsInfo;
		component.nodeGuid = taskBranchNode.guid;
		component.portGuid = mTaskLipsInfo.guid;
		mTaskLipsInfo.BindPort(taskBranchNode);
		component.SetPort(taskBranchNode, component.portGuid);
		AddPort(component.uPort);
		obj.gameObject.SetActive(value: true);
		return obj;
	}

	public void RebuildLayout()
	{
		for (int num = sizeFilterRectTrans.Count - 1; num >= 0; num--)
		{
			RectTransform rectTransform = sizeFilterRectTrans[num];
			if (rectTransform != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
			}
		}
	}

	private void OnClickAdd_Con()
	{
		UGUITaskConditionItem currSelectItem = UGUITaskConditionItem.currSelectItem;
		MTaskConditionInfo mTaskConditionInfo = new MTaskConditionInfo();
		Transform transform = InstantiateContentItem_Con(mTaskConditionInfo);
		if (currSelectItem != null && currSelectItem.nodeGuid == taskBranchNode.guid)
		{
			int num = currSelectItem.transform.GetSiblingIndex() + 1;
			taskBranchNode.mTaskConditionInfos.Insert(num, mTaskConditionInfo);
			transform.SetSiblingIndex(num);
		}
		else
		{
			taskBranchNode.mTaskConditionInfos.Add(mTaskConditionInfo);
		}
		RebuildLayout();
	}

	private void OnClickRemove_Con()
	{
		if (taskBranchNode.mTaskConditionInfos.Count == 0)
		{
			return;
		}
		UGUITaskConditionItem currSelectItem = UGUITaskConditionItem.currSelectItem;
		int num = contentListRoot_Con.childCount - 1;
		if (currSelectItem != null && currSelectItem.nodeGuid == taskBranchNode.guid)
		{
			num = currSelectItem.transform.GetSiblingIndex();
			if (num + 1 < taskBranchNode.mTaskConditionInfos.Count)
			{
				UGUITaskConditionItem component = contentListRoot_Con.GetChild(num + 1).GetComponent<UGUITaskConditionItem>();
				component.SetSelectState(state: true);
				UGUITaskConditionItem.currSelectItem = component;
			}
			else
			{
				UGUITaskConditionItem.currSelectItem = null;
			}
		}
		taskBranchNode.mTaskConditionInfos.RemoveAt(num);
		UnityEngine.Object.DestroyImmediate(contentListRoot_Con.GetChild(num).gameObject);
		RebuildLayout();
	}

	private void OnClickAdd_Lips()
	{
		UGUITaskLipsItem currSelectItem = UGUITaskLipsItem.currSelectItem;
		UGUITaskLipsItem uGUITaskLipsItem = currUnfoldLipsItem;
		FoldLipsConditions();
		MTaskLipsInfo mTaskLipsInfo = new MTaskLipsInfo();
		Transform transform = InstantiateContentItem_Lips(mTaskLipsInfo);
		if (currSelectItem != null && currSelectItem.nodeGuid == taskBranchNode.guid)
		{
			int num = currSelectItem.transform.GetSiblingIndex() + 1;
			taskBranchNode.mTaskActionInfo_dialogWithLips.lips.Insert(num, mTaskLipsInfo);
			transform.SetSiblingIndex(num);
		}
		else
		{
			taskBranchNode.mTaskActionInfo_dialogWithLips.lips.Add(mTaskLipsInfo);
		}
		if ((bool)uGUITaskLipsItem)
		{
			UnfoldLipsConditions(uGUITaskLipsItem);
		}
		RebuildLayout();
	}

	private void OnClickRemove_Lips()
	{
		List<MTaskLipsInfo> lips = taskBranchNode.mTaskActionInfo_dialogWithLips.lips;
		if (lips.Count == 0)
		{
			return;
		}
		UGUITaskLipsItem currSelectItem = UGUITaskLipsItem.currSelectItem;
		UGUITaskLipsItem uGUITaskLipsItem = currUnfoldLipsItem;
		FoldLipsConditions();
		int num = contentListRoot_Lips.childCount - 1;
		if (currSelectItem != null && currSelectItem.nodeGuid == taskBranchNode.guid)
		{
			num = currSelectItem.transform.GetSiblingIndex();
			if (num + 1 < lips.Count)
			{
				UGUITaskLipsItem component = contentListRoot_Lips.GetChild(num + 1).GetComponent<UGUITaskLipsItem>();
				component.SetSelectState(state: true);
				UGUITaskLipsItem.currSelectItem = component;
			}
			else
			{
				UGUITaskLipsItem.currSelectItem = null;
			}
		}
		MTaskLipsInfo mTaskLipsInfo = lips[num];
		taskBranchNode.RemoveDynamicPort(mTaskLipsInfo.port);
		lips.RemoveAt(num);
		UnityEngine.Object.DestroyImmediate(contentListRoot_Lips.GetChild(num).gameObject);
		if ((bool)uGUITaskLipsItem)
		{
			UnfoldLipsConditions(uGUITaskLipsItem);
		}
		RebuildLayout();
	}

	private void OnLipsContentListBeginDrag(Transform tran)
	{
		FoldLipsConditions();
	}

	private void OnLipsContentListDragDrop(int start, int end)
	{
		if (start == end)
		{
			return;
		}
		List<MTaskLipsInfo> lips = taskBranchNode.mTaskActionInfo_dialogWithLips.lips;
		int count = lips.Count;
		if (start >= count || end >= count)
		{
			Debug.LogError($"选项内容长度异常{start}/{end}, count:{count}");
			return;
		}
		MTaskLipsInfo item = lips[start];
		lips.RemoveAt(start);
		List<MTaskLipsInfo> list = lips.Copy();
		lips.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			if (i == end)
			{
				lips.Add(item);
			}
			lips.Add(list[i]);
			if (i == list.Count - 1 && end > i)
			{
				lips.Add(item);
			}
		}
	}

	public void UnfoldLipsConditions(UGUITaskLipsItem lipsItem)
	{
		if ((bool)currUnfoldLipsItem)
		{
			FoldLipsConditions();
		}
		currUnfoldLipsItem = lipsItem;
		currUnfoldLipsItem.SetUnfoldState(unfold: true);
		uGUITaskLipsConditionsItem.transform.SetParent(contentListRoot_Lips);
		uGUITaskLipsConditionsItem.transform.SetSiblingIndex(lipsItem.transform.GetSiblingIndex() + 1);
		uGUITaskLipsConditionsItem.SetData(lipsItem);
		uGUITaskLipsConditionsItem.gameObject.SetActive(value: true);
		RebuildLayout();
	}

	public void FoldLipsConditions()
	{
		if (!(currUnfoldLipsItem == null))
		{
			currUnfoldLipsItem.SetUnfoldState(unfold: false);
			currUnfoldLipsItem = null;
			uGUITaskLipsConditionsItem.transform.SetParent(contentListRoot_Lips.parent);
			uGUITaskLipsConditionsItem.gameObject.SetActive(value: false);
			RebuildLayout();
		}
	}
}
