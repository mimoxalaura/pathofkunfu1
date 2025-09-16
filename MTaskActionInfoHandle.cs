using Newtonsoft.Json;

public class MTaskActionInfoHandle
{
	public MTaskActionType mTaskActionType;

	public MActionTimming timming;

	[JsonConverter(typeof(PolyJsonConverter))]
	public MTaskActionInfo mTaskActionInfo;

	public MTaskActionInfoHandle()
	{
		timming = MActionTimming.Immediately;
		mTaskActionType = MTaskActionType.Dialog;
		mTaskActionInfo = MTaskActionInfo.New(MTaskActionType.Dialog);
	}
}
