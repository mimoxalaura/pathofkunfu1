using System;

public interface IReadonlyBindableProperty<T>
{
	T Value { get; }

	IUnRegister RegisterWithInitValue(Action<T, T> action);

	void UnRegister(Action<T, T> onValueChanged);

	IUnRegister Register(Action<T, T> onValueChanged);

	IUnRegister RegisterSetterVerify(Func<T, T> func);
}
