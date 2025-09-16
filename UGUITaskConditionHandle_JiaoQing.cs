using UnityEngine.UI;

public class UGUITaskConditionHandle_JiaoQing : UGUITaskConditionHandle
{
	public UGUITaskNpcOptionDropDown dropDownHandle_Npc;

	public UGUICompareLogicalOptionDropDown dropDownHandle_compare;

	public Dropdown dropdown_jiaoQing;

	public void Start()
	{
		dropDownHandle_compare.onValueChanged.AddListener(OnChangeDropdown_compare);
		dropDownHandle_Npc.onValueChanged.AddListener(OnChangeDropdown_Npc);
		dropdown_jiaoQing.onValueChanged.AddListener(OnChangeJiaoQing);
	}

	private void OnEnable()
	{
		dropDownHandle_compare.SetOptionList(mTaskConditionInfo.compareLogical_allowList);
		dropDownHandle_compare.SetOption(mTaskConditionInfo.compareLogical);
		dropDownHandle_Npc.SetOption(mTaskConditionInfo.reqNpcIndex);
		dropdown_jiaoQing.value = mTaskConditionInfo.reqNpcJiaoQing;
	}

	private void OnChangeDropdown_Npc(int val)
	{
		mTaskConditionInfo.reqNpcIndex = val;
	}

	private void OnChangeJiaoQing(int val)
	{
		mTaskConditionInfo.reqNpcJiaoQing = val;
	}

	private void OnChangeDropdown_compare(MCompareLogical val)
	{
		mTaskConditionInfo.compareLogical = val;
	}
}
