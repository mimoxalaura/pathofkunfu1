using System;
using System.Collections.Generic;
using UnityEngine;

public static class ListExtend
{
	public static T Shift<T>(this List<T> list)
	{
		T result = list[0];
		list.RemoveAt(0);
		return result;
	}

	public static T GetLast<T>(this List<T> list)
	{
		return list[list.Count - 1];
	}

	public static T Pop<T>(this List<T> list)
	{
		T result = list[list.Count - 1];
		list.RemoveAt(list.Count - 1);
		return result;
	}

	public static void Unshift<T>(this List<T> list, T item)
	{
		list.Insert(0, item);
	}

	public static void SortUp(this List<int> list)
	{
		list.Sort((int x, int y) => (x >= y) ? 1 : (-1));
	}

	public static void SortDown(this List<int> list)
	{
		list.Sort((int x, int y) => (x <= y) ? 1 : (-1));
	}

	public static void ClearObjList(this List<GameObject> list)
	{
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] != null)
			{
				UnityEngine.Object.Destroy(list[i]);
			}
		}
		list.Clear();
	}

	public static List<long> GetNumList(this List<long> list, string connect, char split, bool hasZero = false)
	{
		List<long> list2 = new List<long>();
		string[] array = connect.Split(split);
		for (int i = 0; i < array.Length; i++)
		{
			if (!string.IsNullOrEmpty(array[i]))
			{
				long result = 0L;
				long.TryParse(array[i], out result);
				if (hasZero)
				{
					list2.Add(result);
				}
				else if (result != 0L)
				{
					list2.Add(result);
				}
			}
		}
		return list2;
	}

	public static List<int> GetNumList(this List<int> list, string connect, char split, bool hasZero = false)
	{
		List<int> list2 = new List<int>();
		string[] array = connect.Split(split);
		for (int i = 0; i < array.Length; i++)
		{
			if (!string.IsNullOrEmpty(array[i]))
			{
				int result = 0;
				int.TryParse(array[i], out result);
				if (hasZero)
				{
					list2.Add(result);
				}
				else if (result != 0)
				{
					list2.Add(result);
				}
			}
		}
		return list2;
	}

	public static List<float> GetNumList(this List<float> list, string connect, char split)
	{
		List<float> list2 = new List<float>();
		string[] array = connect.Split(split);
		for (int i = 0; i < array.Length; i++)
		{
			if (!string.IsNullOrEmpty(array[i]))
			{
				float result = 0f;
				float.TryParse(array[i], out result);
				if (result != 0f)
				{
					list2.Add(result);
				}
			}
		}
		return list2;
	}

	public static List<string> GetNumList(this List<string> list, string connect, char split)
	{
		List<string> list2 = new List<string>();
		if (!string.IsNullOrEmpty(connect))
		{
			string[] array = connect.Split(split);
			for (int i = 0; i < array.Length; i++)
			{
				if (!string.IsNullOrEmpty(array[i]))
				{
					list2.Add(array[i]);
				}
			}
		}
		return list2;
	}

	public static List<T> GetElementList<T>(this List<T> list, List<T> list2)
	{
		if (list == null || list2 == null)
		{
			return new List<T>();
		}
		foreach (T item in list2)
		{
			if (!list.Contains(item))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public static List<T> GetElementalikeList<T>(this List<T> list, List<T> list2)
	{
		List<T> list3 = new List<T>();
		if (list == null || list2 == null)
		{
			return list3;
		}
		foreach (T item in list2)
		{
			if (list.Contains(item))
			{
				list3.Add(item);
			}
		}
		return list3;
	}

	public static List<T> GetElementaNolikeList<T>(this List<T> list, List<T> list2)
	{
		List<T> list3 = new List<T>();
		if (list == null || list2 == null)
		{
			return list3;
		}
		foreach (T item in list2)
		{
			if (!list.Contains(item))
			{
				list3.Add(item);
			}
		}
		return list3;
	}

	public static string GetEnumName<T>(int index) where T : Enum
	{
		return Enum.GetName(typeof(T), index);
	}

	public static Enum GetEnumByValue(Type enumType, string value)
	{
		return Enum.Parse(enumType, value) as Enum;
	}

	public static List<T> Filter<T>(this List<T> list, Func<T, bool> filterCallback)
	{
		List<T> newList = new List<T>();
		list.ForEach(delegate(T v)
		{
			if (filterCallback(v))
			{
				newList.Add(v);
			}
		});
		return newList;
	}
}
