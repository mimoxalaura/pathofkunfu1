using System.Collections.Generic;

public static class DictionaryExtensions
{
	public static void AddDictionary<T1>(this Dictionary<T1, int> dic, Dictionary<T1, int> other)
	{
		if (other == null || dic == null)
		{
			return;
		}
		foreach (KeyValuePair<T1, int> item in other)
		{
			if (dic.ContainsKey(item.Key))
			{
				dic[item.Key] = dic[item.Key] + item.Value;
			}
			else
			{
				dic.Add(item.Key, item.Value);
			}
		}
	}

	public static void AddKeyValue<T1>(this Dictionary<T1, int> dic, T1 Key, int Value)
	{
		if (dic != null)
		{
			if (dic.ContainsKey(Key))
			{
				dic[Key] += Value;
			}
			else
			{
				dic.Add(Key, Value);
			}
		}
	}
}
