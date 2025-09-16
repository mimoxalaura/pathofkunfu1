public class MTaskActionInfo_ShowTip : MTaskActionInfo
{
	public string tip = string.Empty;

	public MTaskActionInfo_ShowTip()
	{
		base.mTaskActionType = MTaskActionType.ShowTip;
	}

	public override void DoAction()
	{
		if (!string.IsNullOrEmpty(tip))
		{
			UIManager.Instance.ShowGetItemAddToList(null, tip, 0L);
		}
	}
}
