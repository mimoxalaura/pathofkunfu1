using UnityEngine;
using UnityEngine.UI;

public class UGUITaskActionItem_NpcLove : UGUITaskActionItemHandleBase
{
	public MTaskActionInfo_NpcLove mTaskActionInfo;

	public UGUITaskNpcOptionDropDown dropDownHandle_Npc;

	public Dropdown dropDown_logic;

	public InputField input_loveValue;

	public void Start()
	{
		dropDownHandle_Npc.onValueChanged.AddListener(OnChangeDropdown_Npc);
		dropDown_logic.onValueChanged.AddListener(OnChangeDropdown_Logic);
		input_loveValue.onValueChanged.AddListener(OnChangeLoveValue);
		input_loveValue.onEndEdit.AddListener(OnEndEditLoveValue);
	}

	private void OnEnable()
	{
		mTaskActionInfo = mTaskActionInfoHandle.mTaskActionInfo as MTaskActionInfo_NpcLove;
		dropDownHandle_Npc.SetOption(mTaskActionInfo.npcIndex);
		dropDown_logic.value = (int)mTaskActionInfo.assignLogical;
		input_loveValue.text = mTaskActionInfo.value.ToString();
	}

	private void OnDisable()
	{
	}

	private void OnChangeLoveValue(string value)
	{
		mTaskActionInfo.value = value.ToInt();
	}

	private void OnEndEditLoveValue(string value)
	{
		mTaskActionInfo.value = Mathf.Clamp(value.ToInt(), -100, 100);
		input_loveValue.SetTextWithoutNotify(mTaskActionInfo.value.ToString());
	}

	private void OnChangeDropdown_Npc(int val)
	{
		mTaskActionInfo.npcIndex = val;
	}

	private void OnChangeDropdown_Logic(int val)
	{
		mTaskActionInfo.assignLogical = (MAssignLogical)val;
	}
}
