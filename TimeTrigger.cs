using System;

public class TimeTrigger
{
	public long time;

	public Action action;

	public object bindObj;

	public void BindObject(object obj)
	{
		bindObj = obj;
	}
}
