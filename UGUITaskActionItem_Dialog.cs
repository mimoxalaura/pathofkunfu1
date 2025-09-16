using UnityEngine.UI;

public class UGUITaskActionItem_Dialog : UGUITaskActionItemHandleBase
{
	public MTaskActionInfo_Dialog mTaskActionInfo;

	public UGUITaskNpcOptionDropDown dropDownHandle_Npc;

	public InputField inputDialogContent;

	public void Start()
	{
		dropDownHandle_Npc.onValueChanged.AddListener(OnChangeDropdown_Npc);
		inputDialogContent.onValueChanged.AddListener(OnChangeDialogContent);
	}

	private void OnEnable()
	{
		mTaskActionInfo = mTaskActionInfoHandle.mTaskActionInfo as MTaskActionInfo_Dialog;
		dropDownHandle_Npc.SetOption(mTaskActionInfo.npcIndex);
		inputDialogContent.text = mTaskActionInfo.dialogContent;
	}

	private void OnDisable()
	{
	}

	private void OnChangeDropdown_Npc(int val)
	{
		mTaskActionInfo.npcIndex = val;
	}

	private void OnChangeDialogContent(string value)
	{
		mTaskActionInfo.dialogContent = value;
	}
}
