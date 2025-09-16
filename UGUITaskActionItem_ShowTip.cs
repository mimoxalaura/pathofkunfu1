using UnityEngine.UI;

public class UGUITaskActionItem_ShowTip : UGUITaskActionItemHandleBase
{
	public MTaskActionInfo_ShowTip mTaskActionInfo;

	public InputField inputTipContent;

	public void Start()
	{
		inputTipContent.onValueChanged.AddListener(OnChangeTipContent);
	}

	private void OnEnable()
	{
		mTaskActionInfo = mTaskActionInfoHandle.mTaskActionInfo as MTaskActionInfo_ShowTip;
		inputTipContent.text = mTaskActionInfo.tip;
	}

	private void OnDisable()
	{
	}

	private void OnChangeTipContent(string value)
	{
		mTaskActionInfo.tip = value;
	}
}
