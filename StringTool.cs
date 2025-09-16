using System;

public static class StringTool
{
	public static string NewGUID()
	{
		return Guid.NewGuid().ToString().Replace("-", "");
	}

	public static string NumChangeChinese(string str)
	{
		if (!WordManager.Singleton.Open)
		{
			str = str.Replace("0", "零");
			str = str.Replace("1", "一");
			str = str.Replace("2", "二");
			str = str.Replace("3", "三");
			str = str.Replace("4", "四");
			str = str.Replace("5", "五");
			str = str.Replace("6", "六");
			str = str.Replace("7", "七");
			str = str.Replace("8", "八");
			str = str.Replace("9", "九");
		}
		return str;
	}

	public static string NumChangeShiChengChinese(string str, bool showShi = false)
	{
		str = str.Replace("1", "子");
		str = str.Replace("2", "丑");
		str = str.Replace("3", "寅");
		str = str.Replace("4", "卯");
		str = str.Replace("5", "辰");
		str = str.Replace("6", "巳");
		str = str.Replace("7", "午");
		str = str.Replace("8", "未");
		str = str.Replace("9", "申");
		str = str.Replace("10", "酉");
		str = str.Replace("11", "戌");
		str = str.Replace("12", "亥");
		return str + (showShi ? "时" : "");
	}

	public static string NumChangeChineseMouth(long mouth)
	{
		return Singleton<UIRoleAttributeDataManager>.Instance.GetTipsDesNum((int)mouth + 5);
	}

	public static string NumChangeChineseDay(long day)
	{
		return Singleton<UIRoleAttributeDataManager>.Instance.GetTipsDesNum((int)day + 17);
	}

	public static bool CompareStringList(string CompareStr, string[] strList)
	{
		foreach (string value in strList)
		{
			if (CompareStr.Equals(value, StringComparison.Ordinal))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsNoNullOrEmptyOrZero(string str)
	{
		if (!string.IsNullOrEmpty(str))
		{
			return str != "0";
		}
		return false;
	}

	public static T QianCloneObj<T>(T srcObj)
	{
		return (T)Activator.CreateInstance(srcObj.GetType());
	}

	public static bool IsContainsShiTi(string str)
	{
		if (!str.Contains("尸首", StringComparison.Ordinal) && !str.Contains("尸体", StringComparison.Ordinal) && !str.Contains("corse", StringComparison.Ordinal))
		{
			return str.Contains("屍首", StringComparison.Ordinal);
		}
		return true;
	}
}
