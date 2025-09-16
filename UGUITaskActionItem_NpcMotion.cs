using UnityEngine.UI;

public class UGUITaskActionItem_NpcMotion : UGUITaskActionItemHandleBase
{
	public MTaskActionInfo_NpcMotion mTaskActionInfo;

	public UGUITaskNpcOptionDropDown dropDownHandle_Npc;

	public Dropdown dropDown_moveType;

	public UGUIMapOptionDropDown dropDownhandle_map;

	public InputField input_posX;

	public InputField input_posY;

	public void Start()
	{
		dropDownHandle_Npc.onValueChanged.AddListener(OnChangeDropdown_Npc);
		dropDown_moveType.onValueChanged.AddListener(OnChangeDropdown_MoveType);
		dropDownhandle_map.onValueChanged.AddListener(OnChangeDropdownMap);
		input_posX.onValueChanged.AddListener(OnChangePosX);
		input_posY.onValueChanged.AddListener(OnChangePosY);
	}

	private void OnEnable()
	{
		mTaskActionInfo = mTaskActionInfoHandle.mTaskActionInfo as MTaskActionInfo_NpcMotion;
		dropDownHandle_Npc.SetOption(mTaskActionInfo.npcIndex);
		dropDown_moveType.value = (int)mTaskActionInfo.moveType;
		dropDownhandle_map.SetInteractable(mTaskActionInfo.moveType != NpcMoveType.Fly);
		dropDownhandle_map.SetOption(mTaskActionInfo.map);
		input_posX.text = mTaskActionInfo.position.x.ToString();
		input_posY.text = mTaskActionInfo.position.y.ToString();
	}

	private void OnDisable()
	{
	}

	private void OnChangeDropdownMap(int val)
	{
		mTaskActionInfo.map = val;
	}

	private void OnChangePosX(string value)
	{
		mTaskActionInfo.position = new SIntVector2(value.ToInt(), input_posY.text.ToInt());
	}

	private void OnChangePosY(string value)
	{
		mTaskActionInfo.position = new SIntVector2(input_posX.text.ToInt(), value.ToInt());
	}

	private void OnChangeDropdown_Npc(int val)
	{
		mTaskActionInfo.npcIndex = val;
	}

	private void OnChangeDropdown_MoveType(int val)
	{
		mTaskActionInfo.moveType = (NpcMoveType)val;
		dropDownhandle_map.SetInteractable(mTaskActionInfo.moveType != NpcMoveType.Fly);
		if (mTaskActionInfo.moveType == NpcMoveType.Fly)
		{
			mTaskActionInfo.map = 0;
			dropDownhandle_map.SetOption(mTaskActionInfo.map);
		}
	}
}
