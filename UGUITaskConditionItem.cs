using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class UGUITaskConditionItem : MonoBehaviour
{
	public static UGUITaskConditionItem currSelectItem;

	public string nodeGuid;

	public MTaskConditionInfo mTaskConditionInfo;

	public GameObject g_select;

	public GameObject g_select_falseTip;

	public GameObject g_conHandleRoot;

	public GameObject g_falseTip;

	public InputField inputField_falseTip;

	public UGUIConditionTypeOptionDropDown dropDown_conditionType;

	public List<UGUITaskConditionHandle> uguiConditionHandles;

	private void Awake()
	{
		uguiConditionHandles = g_conHandleRoot.GetComponentsInChildren<UGUITaskConditionHandle>(includeInactive: true).ToList();
	}

	public void Start()
	{
		ButtonExtension.Get(base.transform).AddClick(OnClick);
		dropDown_conditionType.isLipsCondition = false;
		dropDown_conditionType.onValueChanged.AddListener(OnChangeDropdown);
		inputField_falseTip.text = mTaskConditionInfo.falseTip;
		inputField_falseTip.onValueChanged.AddListener(OnChangeFalseTip);
	}

	private void OnEnable()
	{
		dropDown_conditionType.SetOption(mTaskConditionInfo.conditionMode);
		uguiConditionHandles.ForEach(delegate(UGUITaskConditionHandle d)
		{
			d.mTaskConditionInfo = mTaskConditionInfo;
		});
		UpdateConditionItem();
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
		g_select_falseTip.SetActive(state);
	}

	public void SetFalseTipState(bool state)
	{
		g_falseTip.SetActive(state);
	}

	private void OnChangeFalseTip(string value)
	{
		mTaskConditionInfo.falseTip = value;
	}

	private void OnChangeDropdown(MTaskConditionType val)
	{
		mTaskConditionInfo.conditionMode = val;
		UpdateConditionItem();
	}

	private void UpdateConditionItem()
	{
		uguiConditionHandles.ForEach(delegate(UGUITaskConditionHandle d)
		{
			d.gameObject.SetActive(mTaskConditionInfo.conditionMode == d.conditionMode);
		});
	}
}
