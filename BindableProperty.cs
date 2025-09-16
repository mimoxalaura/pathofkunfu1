using System;

public class BindableProperty<T> : IBindableProperty<T>, IReadonlyBindableProperty<T>
{
	protected T mValue;

	protected Func<T, T> mSetterVerify;

	private Action<T, T> mOnValueChanged = delegate
	{
	};

	public T Value
	{
		get
		{
			return GetValue();
		}
		set
		{
			if ((value != null || mValue != null) && (value == null || !value.Equals(mValue)))
			{
				T arg = mValue;
				T val = ((mSetterVerify != null) ? mSetterVerify(value) : value);
				SetValue(val);
				mOnValueChanged?.Invoke(arg, val);
			}
		}
	}

	public BindableProperty(T defaultValue = default(T))
	{
		mValue = defaultValue;
	}

	protected virtual void SetValue(T newValue)
	{
		mValue = newValue;
	}

	protected virtual T GetValue()
	{
		return mValue;
	}

	public void SetValueWithoutEvent(T newValue)
	{
		mValue = newValue;
	}

	public IUnRegister RegisterSetterVerify(Func<T, T> func)
	{
		mSetterVerify = func;
		return new CustomUnRegister(delegate
		{
			mSetterVerify = null;
		});
	}

	public IUnRegister Register(Action<T, T> onValueChanged)
	{
		mOnValueChanged = (Action<T, T>)Delegate.Combine(mOnValueChanged, onValueChanged);
		return new BindablePropertyUnRegister<T>
		{
			BindableProperty = this,
			OnValueChanged = onValueChanged
		};
	}

	public IUnRegister RegisterWithInitValue(Action<T, T> onValueChanged)
	{
		onValueChanged(mValue, mValue);
		return Register(onValueChanged);
	}

	public static implicit operator T(BindableProperty<T> property)
	{
		return property.Value;
	}

	public override string ToString()
	{
		return Value.ToString();
	}

	public void UnRegister(Action<T, T> onValueChanged)
	{
		mOnValueChanged = (Action<T, T>)Delegate.Remove(mOnValueChanged, onValueChanged);
	}
}
