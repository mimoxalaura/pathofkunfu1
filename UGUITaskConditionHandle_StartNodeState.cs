using UnityEngine.UI;

public class UGUITaskConditionHandle_StartNodeState : UGUITaskConditionHandle
{
	public UGUITaskStartNodeOptionDropDown dropDownHandle_node;

	public Dropdown dropDown_nodeState;

	public void Start()
	{
		dropDownHandle_node.onValueChanged.AddListener(OnChangeDropdown_node);
		dropDown_nodeState.onValueChanged.AddListener(OnChangeDropdown_nodeState);
	}

	private void OnEnable()
	{
		dropDownHandle_node.SetOption(mTaskConditionInfo.reqTaskStartNodeIndexOnGraph);
		dropDown_nodeState.value = (int)mTaskConditionInfo.reqTaskStartNodeOptionState;
	}

	private void OnChangeDropdown_node(int val)
	{
		mTaskConditionInfo.reqTaskStartNodeIndexOnGraph = val;
	}

	private void OnChangeDropdown_nodeState(int val)
	{
		mTaskConditionInfo.reqTaskStartNodeOptionState = (TaskStartNodeOptionState)val;
	}
}
