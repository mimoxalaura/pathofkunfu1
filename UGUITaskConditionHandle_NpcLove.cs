using UnityEngine;
using UnityEngine.UI;

public class UGUITaskConditionHandle_NpcLove : UGUITaskConditionHandle
{
	public UGUITaskNpcOptionDropDown dropDownHandle_Npc;

	public UGUICompareLogicalOptionDropDown dropDownHandle_compare;

	public InputField input_loveValue;

	public void Start()
	{
		dropDownHandle_compare.onValueChanged.AddListener(OnChangeDropdown_compare);
		dropDownHandle_Npc.onValueChanged.AddListener(OnChangeDropdown_Npc);
		input_loveValue.onValueChanged.AddListener(OnChangeLoveValue);
		input_loveValue.onEndEdit.AddListener(OnEndEditLoveValue);
	}

	private void OnEnable()
	{
		dropDownHandle_compare.SetOptionList(mTaskConditionInfo.compareLogical_allowList);
		dropDownHandle_compare.SetOption(mTaskConditionInfo.compareLogical);
		dropDownHandle_Npc.SetOption(mTaskConditionInfo.reqNpcIndex);
		input_loveValue.text = mTaskConditionInfo.reqNpcLove.ToString();
	}

	private void OnChangeDropdown_Npc(int val)
	{
		mTaskConditionInfo.reqNpcIndex = val;
	}

	private void OnChangeLoveValue(string val)
	{
		mTaskConditionInfo.reqNpcLove = val.ToInt();
	}

	private void OnEndEditLoveValue(string val)
	{
		mTaskConditionInfo.reqNpcLove = Mathf.Clamp(val.ToInt(), -100, 100);
		input_loveValue.SetTextWithoutNotify(mTaskConditionInfo.reqNpcLove.ToString());
	}

	private void OnChangeDropdown_compare(MCompareLogical val)
	{
		mTaskConditionInfo.compareLogical = val;
	}
}
