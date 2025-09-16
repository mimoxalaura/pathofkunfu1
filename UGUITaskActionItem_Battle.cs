public class UGUITaskActionItem_Battle : UGUITaskActionItemHandleBase
{
	public MTaskActionInfo_Battle mTaskActionInfo;

	public UGUITaskNpcOptionDropDown dropDownHandle_Npc;

	public UGUIBattleIdOptionDropDown dropDownHandle_BattleId;

	public void Start()
	{
		dropDownHandle_Npc.onValueChanged.AddListener(OnChangeDropdown_Npc);
		dropDownHandle_BattleId.onValueChanged.AddListener(OnChangeDropdown_BattleId);
	}

	private void OnEnable()
	{
		mTaskActionInfo = mTaskActionInfoHandle.mTaskActionInfo as MTaskActionInfo_Battle;
		dropDownHandle_Npc.SetOption(mTaskActionInfo.npcIndex);
		dropDownHandle_BattleId.SetOption(mTaskActionInfo.battleId);
	}

	private void OnDisable()
	{
	}

	private void OnChangeDropdown_Npc(int val)
	{
		mTaskActionInfo.npcIndex = val;
	}

	private void OnChangeDropdown_BattleId(int val)
	{
		mTaskActionInfo.battleId = val;
	}
}
