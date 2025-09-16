using UnityEngine.UI;

public class UGUITaskActionItem_Partner : UGUITaskActionItemHandleBase
{
	public MTaskActionInfo_Partner mTaskActionInfo;

	public UGUITaskNpcOptionDropDown dropDownHandle_Npc;

	public Dropdown dropDown_state;

	public void Start()
	{
		dropDownHandle_Npc.onValueChanged.AddListener(OnChangeDropdown_Npc);
		dropDown_state.onValueChanged.AddListener(OnChangeDropdown_State);
	}

	private void OnEnable()
	{
		mTaskActionInfo = mTaskActionInfoHandle.mTaskActionInfo as MTaskActionInfo_Partner;
		dropDownHandle_Npc.SetOption(mTaskActionInfo.npcIndex);
		dropDown_state.value = mTaskActionInfo.state;
	}

	private void OnDisable()
	{
	}

	private void OnChangeDropdown_Npc(int val)
	{
		mTaskActionInfo.npcIndex = val;
	}

	private void OnChangeDropdown_State(int val)
	{
		mTaskActionInfo.state = val;
	}
}
