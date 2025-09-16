using System;

public static class BattleExtensions
{
	public static bool CustomEndsWith(this string input, string value, StringComparison comparisonType = StringComparison.OrdinalIgnoreCase)
	{
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		int num = input.IndexOf('_');
		if (num == -1)
		{
			return input.EndsWith(value, comparisonType);
		}
		return input.Substring(0, num).EndsWith(value, comparisonType);
	}

	public static void IfNotZero(this int value, Action<int> action)
	{
		if (value != 0)
		{
			action(value);
		}
	}

	public static void IfNotZero(this int value, Action action)
	{
		if (value != 0)
		{
			action();
		}
	}

	public static void Let<T>(this T self, Action<T> action)
	{
		if (self != null)
		{
			action(self);
		}
	}

	public static void IfTrue<T>(this T self, Func<T, bool> predicate, Action<T> ifTrueAction, Action<T> ifFalseAction)
	{
		if (predicate(self))
		{
			ifTrueAction(self);
		}
		else
		{
			ifFalseAction(self);
		}
	}

	public static T IfNotNull<T>(this T self, Action<T> action) where T : class
	{
		if (self != null)
		{
			action(self);
		}
		return self;
	}

	public static TResult Map<T, TResult>(this T self, Func<T, TResult> func)
	{
		if (self == null)
		{
			return default(TResult);
		}
		return func(self);
	}

	public static T If<T>(this T self, Func<T, bool> predicate, Action<T> action) where T : class
	{
		if (self != null && predicate(self))
		{
			action(self);
		}
		return self;
	}

	public static void IfTrue(this bool self, Action action)
	{
		if (self)
		{
			action();
		}
	}

	public static void IfTrue<T>(this T self, params (Func<T, bool> predicate, Action<T> action)[] conditionsAndActions)
	{
		for (int i = 0; i < conditionsAndActions.Length; i++)
		{
			var (func, action) = conditionsAndActions[i];
			if (func(self))
			{
				action(self);
				break;
			}
		}
	}

	public static void IfTrue(this bool self, Action<bool> ifTrueAction, Action<bool> ifFalseAction)
	{
		if (self)
		{
			ifTrueAction(self);
		}
		else
		{
			ifFalseAction(self);
		}
	}

	public static void IfFalse(this bool self, Action<bool> ifTrueAction, Action<bool> ifFalseAction)
	{
		if (self)
		{
			ifFalseAction(self);
		}
		else
		{
			ifTrueAction(self);
		}
	}

	public static void IfTrue(this bool self, Action<bool> ifTrueAction)
	{
		if (self)
		{
			ifTrueAction(self);
		}
	}

	public static void IfFalse(this bool self, Action<bool> ifTrueAction)
	{
		if (!self)
		{
			ifTrueAction(self);
		}
	}

	public static void IfTrue(this int self, Func<int, bool> predicate, Action<int> action)
	{
		if (predicate(self))
		{
			action(self);
		}
	}

	public static bool MapTrue(this bool self, Action action)
	{
		if (self)
		{
			action();
		}
		return self;
	}

	public static bool MapFalse(this bool self, Action action)
	{
		if (!self)
		{
			action();
		}
		return !self;
	}

	public static T Set<T>(this T self, Action<T> action) where T : class
	{
		if (self != null)
		{
			action(self);
		}
		return self;
	}
}
