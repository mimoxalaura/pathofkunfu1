public class UGUITaskActionItem_NpcDeath : UGUITaskActionItemHandleBase
{
	public MTaskActionInfo_NpcDeath mTaskActionInfo;

	public UGUITaskNpcOptionDropDown dropDownHandle_Npc;

	public void Start()
	{
		dropDownHandle_Npc.onValueChanged.AddListener(OnChangeDropdown_Npc);
	}

	private void OnEnable()
	{
		mTaskActionInfo = mTaskActionInfoHandle.mTaskActionInfo as MTaskActionInfo_NpcDeath;
		dropDownHandle_Npc.SetOption(mTaskActionInfo.npcIndex);
	}

	private void OnDisable()
	{
	}

	private void OnChangeDropdown_Npc(int val)
	{
		mTaskActionInfo.npcIndex = val;
	}
}
