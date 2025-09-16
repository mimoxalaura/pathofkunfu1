using ActionFrame.Runtime;

public class EventAI
{
	private int mEventID;

	private ESkeletonAnimation mEventObj;

	private object mEventObj2;

	public int EventID
	{
		get
		{
			return mEventID;
		}
		set
		{
			mEventID = value;
		}
	}

	public ESkeletonAnimation hero
	{
		get
		{
			return mEventObj;
		}
		set
		{
			mEventObj = value;
		}
	}

	public object ExtraValue
	{
		get
		{
			return mEventObj2;
		}
		set
		{
			mEventObj2 = value;
		}
	}
}
