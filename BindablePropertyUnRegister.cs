using System;

public class BindablePropertyUnRegister<T> : IUnRegister
{
	public BindableProperty<T> BindableProperty { get; set; }

	public Action<T, T> OnValueChanged { get; set; }

	public void UnRegister()
	{
		BindableProperty.UnRegister(OnValueChanged);
		BindableProperty = null;
		OnValueChanged = null;
	}
}
