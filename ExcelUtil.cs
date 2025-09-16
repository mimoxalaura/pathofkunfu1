using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MiniExcelLibs;
using UnityEngine;

public static class ExcelUtil
{
	private static StringBuilder sb = new StringBuilder();

	public static string ExcelPath => Singleton<GDataManager>.Instance.ExcelPath;

	public static void CheckEmptyRow(string excelPath, string excelName, string sheetName)
	{
		List<dynamic> list = MiniExcel.Query(excelPath + "/" + excelName + ".xlsx", useHeaderRow: true, sheetName).ToList();
		int num = 1;
		int num2 = -1;
		int num3 = -1;
		List<int> list2 = new List<int>();
		sb.Clear();
		foreach (object item in list)
		{
			IDictionary<string, object> obj = (IDictionary<string, object>)(dynamic)item;
			num++;
			if (obj.Values.All((object d) => d == null))
			{
				if (num2 == -1)
				{
					num2 = num;
				}
				num3 = num;
				list2.Add(num);
			}
			else if (num3 != -1)
			{
				if (num2 == num3)
				{
					sb.Append($"{num2}；");
				}
				else
				{
					sb.Append($"{num2}->{num3}；");
				}
				num2 = -1;
				num3 = -1;
			}
		}
		if (num3 != -1)
		{
			if (num2 == num3)
			{
				sb.Append($"{num2}；");
			}
			else
			{
				sb.Append($"{num2}->{num3}；");
			}
		}
		if (list2.Count > 0)
		{
			Debug.LogError($"配置：{excelName}-{sheetName} 存在空行:{sb}");
		}
	}

	public static List<T> GetListOject<T>() where T : class, new()
	{
		string text = typeof(T).Name;
		int num = text.IndexOf("Data");
		if (num > -1)
		{
			text = text.Substring(0, num);
		}
		return MiniExcel.Query<T>(ExcelPath + "/" + text + ".xlsx", text, ExcelType.XLSX).ToList();
	}

	public static List<T> GetListOject<T>(string excelName, string sheetName, string startCell = "A1") where T : class, new()
	{
		string path = ExcelPath + "/" + excelName + ".xlsx";
		try
		{
			return (from row in MiniExcel.Query<T>(path, sheetName, ExcelType.XLSX, startCell)
				where !row.IsDefault(justExcelProperty: true)
				select row).ToList();
		}
		catch (Exception ex)
		{
			Debug.LogError(excelName + "++++++++++=" + sheetName);
			Debug.LogError("Error:" + ex.Message + " excelName:" + excelName + " sheetName:" + sheetName + " ");
			throw;
		}
	}

	public static Dictionary<TKey, T> GetDictionary<TKey, T>(string excelName, string sheetName, string startCell = "A1", string keyName = "id", bool isClearZero = false) where T : class, new()
	{
		List<T> listOject = GetListOject<T>(excelName, sheetName, startCell);
		Dictionary<TKey, T> dictionary = null;
		if (listOject != null && listOject.Count > 0)
		{
			dictionary = new Dictionary<TKey, T>(listOject.Count);
			for (int i = 0; i < listOject.Count; i++)
			{
				T val = listOject[i];
				if (val != null)
				{
					object propertyValue = val.GetPropertyValue(keyName);
					if (propertyValue == null || propertyValue.GetType() != typeof(TKey))
					{
						Debug.LogError("配置" + excelName + "-" + sheetName + " key的类型定义异常:" + keyName + ",");
					}
					else if (!isClearZero || (int)propertyValue != 0)
					{
						dictionary[(TKey)propertyValue] = val;
					}
				}
			}
		}
		if (dictionary == null)
		{
			dictionary = new Dictionary<TKey, T>();
		}
		return dictionary;
	}

	public static Dictionary<int, T> GetDictionary<T>() where T : class, new()
	{
		List<T> listOject = GetListOject<T>();
		Dictionary<int, T> dictionary = null;
		if (listOject != null && listOject.Count > 0)
		{
			dictionary = new Dictionary<int, T>(listOject.Count);
			for (int i = 0; i < listOject.Count; i++)
			{
				dictionary[(int)listOject[i].GetPropertyValue("id")] = listOject[i];
			}
		}
		if (dictionary == null)
		{
			dictionary = new Dictionary<int, T>();
		}
		return dictionary;
	}

	public static Dictionary<int, T> GetDictionary<T>(List<T> listT) where T : class, new()
	{
		Dictionary<int, T> dictionary = null;
		if (listT != null && listT.Count > 0)
		{
			dictionary = new Dictionary<int, T>(listT.Count);
			for (int i = 0; i < listT.Count; i++)
			{
				dictionary[(int)listT[i].GetPropertyValue("id")] = listT[i];
			}
		}
		if (dictionary == null)
		{
			dictionary = new Dictionary<int, T>();
		}
		return dictionary;
	}

	public static Dictionary<T2, T> GetDictionary<T2, T>(List<T> listT) where T : class, new()
	{
		Dictionary<T2, T> dictionary = null;
		if (listT != null && listT.Count > 0)
		{
			dictionary = new Dictionary<T2, T>(listT.Count);
			for (int i = 0; i < listT.Count; i++)
			{
				dictionary[(T2)listT[i].GetPropertyValue("id")] = listT[i];
			}
		}
		if (dictionary == null)
		{
			dictionary = new Dictionary<T2, T>();
		}
		return dictionary;
	}
}
