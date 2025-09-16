using UnityEngine.UI;

public class UGUITaskConditionHandle_RoleSex : UGUITaskConditionHandle
{
	public Dropdown dropDown_sex;

	public void Start()
	{
		dropDown_sex.onValueChanged.AddListener(OnChangeDropdown);
	}

	private void OnEnable()
	{
		dropDown_sex.value = mTaskConditionInfo.reqRoleSex - 1;
	}

	private void OnChangeDropdown(int val)
	{
		mTaskConditionInfo.reqRoleSex = val + 1;
	}
}
