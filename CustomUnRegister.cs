using System;

public struct CustomUnRegister : IUnRegister
{
	private Action mOnUnRegister { get; set; }

	public CustomUnRegister(Action onUnRegsiter)
	{
		mOnUnRegister = onUnRegsiter;
	}

	public void UnRegister()
	{
		mOnUnRegister();
		mOnUnRegister = null;
	}
}
