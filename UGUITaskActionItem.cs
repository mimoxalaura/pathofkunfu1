using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class UGUITaskActionItem : MonoBehaviour
{
	public static UGUITaskActionItem currSelectItem;

	public string nodeGuid;

	public MTaskActionInfoHandle mTaskActionInfoHandle;

	public GameObject g_select;

	public GameObject g_highLight;

	public GameObject g_actionHandleRoot;

	public UGUIActionTypeOptionDropDown dropDown_actionType;

	public Dropdown dropdown_timing;

	public List<UGUITaskActionItemHandleBase> uguiActionHandles;

	private void Awake()
	{
		uguiActionHandles = g_actionHandleRoot.GetComponentsInChildren<UGUITaskActionItemHandleBase>(includeInactive: true).ToList();
	}

	public void Start()
	{
		ButtonExtension.Get(base.transform).AddClick(OnClick);
		dropDown_actionType.onValueChanged.AddListener(OnChangeDropdown);
		dropdown_timing.onValueChanged.AddListener(OnChangeTimming);
	}

	private void OnEnable()
	{
		dropDown_actionType.SetOption(mTaskActionInfoHandle.mTaskActionType);
		dropdown_timing.value = (int)mTaskActionInfoHandle.timming;
		uguiActionHandles.ForEach(delegate(UGUITaskActionItemHandleBase d)
		{
			d.mTaskActionInfoHandle = mTaskActionInfoHandle;
		});
		UpdateActionItem();
	}

	private void OnClick()
	{
		if ((bool)currSelectItem)
		{
			currSelectItem.SetSelectState(state: false);
			if (currSelectItem == this)
			{
				currSelectItem = null;
				return;
			}
		}
		SetSelectState(state: true);
		currSelectItem = this;
	}

	public void SetSelectState(bool state)
	{
		g_select.SetActive(state);
	}

	private void OnChangeDropdown(MTaskActionType val)
	{
		mTaskActionInfoHandle.mTaskActionType = val;
		mTaskActionInfoHandle.mTaskActionInfo = MTaskActionInfo.New(mTaskActionInfoHandle.mTaskActionType);
		UpdateActionItem();
	}

	private void OnChangeTimming(int val)
	{
		mTaskActionInfoHandle.timming = (MActionTimming)val;
	}

	private void UpdateActionItem()
	{
		uguiActionHandles.ForEach(delegate(UGUITaskActionItemHandleBase d)
		{
			d.gameObject.SetActive(mTaskActionInfoHandle.mTaskActionType == d.mTaskActionType);
		});
		g_highLight.gameObject.SetActive(mTaskActionInfoHandle.mTaskActionType == MTaskActionType.Dialog);
		dropdown_timing.gameObject.SetActive(mTaskActionInfoHandle.mTaskActionType != MTaskActionType.Dialog);
	}
}
