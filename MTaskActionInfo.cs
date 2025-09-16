public abstract class MTaskActionInfo
{
	public MTaskActionType mTaskActionType { get; set; }

	public static MTaskActionInfo New(MTaskActionType mType)
	{
		return mType switch
		{
			MTaskActionType.Dialog => new MTaskActionInfo_Dialog(), 
			MTaskActionType.NpcMotion => new MTaskActionInfo_NpcMotion(), 
			MTaskActionType.NpcDeath => new MTaskActionInfo_NpcDeath(), 
			MTaskActionType.Partner => new MTaskActionInfo_Partner(), 
			MTaskActionType.NpcLove => new MTaskActionInfo_NpcLove(), 
			MTaskActionType.JiaoQing => new MTaskActionInfo_JiaoQing(), 
			MTaskActionType.ShowTip => new MTaskActionInfo_ShowTip(), 
			_ => null, 
		};
	}

	public abstract void DoAction();
}
