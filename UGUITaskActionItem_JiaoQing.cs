using UnityEngine.UI;

public class UGUITaskActionItem_JiaoQing : UGUITaskActionItemHandleBase
{
	public MTaskActionInfo_JiaoQing mTaskActionInfo;

	public UGUITaskNpcOptionDropDown dropDownHandle_NpcSrc;

	public UGUITaskNpcOptionDropDown dropDownHandle_NpcDest;

	public Dropdown dropdown_jiaoQing;

	public Dropdown dropDown_logic;

	public Toggle toggle_both;

	public void Start()
	{
		dropDownHandle_NpcSrc.onValueChanged.AddListener(OnChangeDropdown_NpcSrc);
		dropDownHandle_NpcDest.onValueChanged.AddListener(OnChangeDropdown_NpcDest);
		dropdown_jiaoQing.onValueChanged.AddListener(OnChangeJiaoQing);
		dropDown_logic.onValueChanged.AddListener(OnChangeDropdown_Logic);
		toggle_both.onValueChanged.AddListener(OnChangeBothToggle);
	}

	private void OnEnable()
	{
		mTaskActionInfo = mTaskActionInfoHandle.mTaskActionInfo as MTaskActionInfo_JiaoQing;
		dropDownHandle_NpcSrc.SetOption(mTaskActionInfo.index_src, _incluedPlayer: true);
		dropDownHandle_NpcDest.SetOption(mTaskActionInfo.index_dest, _incluedPlayer: true);
		dropdown_jiaoQing.value = mTaskActionInfo.jiaoQing;
		dropDown_logic.value = (int)mTaskActionInfo.relationLogical;
		toggle_both.isOn = mTaskActionInfo.both;
	}

	private void OnDisable()
	{
	}

	private void OnChangeDropdown_NpcSrc(int val)
	{
		mTaskActionInfo.index_src = val;
	}

	private void OnChangeDropdown_NpcDest(int val)
	{
		mTaskActionInfo.index_dest = val;
	}

	private void OnChangeJiaoQing(int val)
	{
		mTaskActionInfo.jiaoQing = val;
		if (JiaoQingData.IsBothJiaoQing((JiaoQinType)val))
		{
			toggle_both.isOn = true;
		}
		if (JiaoQingData.IsUnBothJiaoQing((JiaoQinType)val))
		{
			toggle_both.isOn = false;
		}
	}

	private void OnChangeDropdown_Logic(int val)
	{
		mTaskActionInfo.relationLogical = (MRelationLogical)val;
	}

	private void OnChangeBothToggle(bool isOn)
	{
		mTaskActionInfo.both = isOn;
	}
}
