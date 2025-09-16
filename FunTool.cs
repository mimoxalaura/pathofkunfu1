using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using GProject;
using GProject.Data;
using Manager;
using Spine;
using UnityEngine;

public class FunTool
{
	[Serializable]
	public class RandomConfig
	{
		public int value;

		public int weight;

		public RandomConfig(int v, int w)
		{
			value = v;
			weight = w;
		}
	}

	public const string sEqual = "//";

	public const string sNotEqual = "!/";

	public const string sGreater = ">";

	public const string sLess = "<";

	public const string sPlus = "+";

	public const string sSubt = "-";

	public const char sMult = '*';

	public const string sParenth = "()";

	public const string sDot = ",";

	public const string sSemi = ";";

	public const string SroleAttribute = "roleAttribute";

	private static Dictionary<NpcActionType, Dictionary<int, float>> tempActionTypeGroupWeights = new Dictionary<NpcActionType, Dictionary<int, float>>();

	private static StringBuilder sb_temp = new StringBuilder();

	[Obsolete("有问题未验证不要用")]
	public static T DeepCopy<T>(T obj)
	{
		if (obj == null)
		{
			return default(T);
		}
		if (obj is string || obj.GetType().IsValueType)
		{
			return obj;
		}
		object obj2 = Activator.CreateInstance(obj.GetType());
		FieldInfo[] fields = obj.GetType().GetFields(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (FieldInfo fieldInfo in fields)
		{
			try
			{
				fieldInfo.SetValue(obj2, DeepCopy(fieldInfo.GetValue(obj)));
			}
			catch (Exception ex)
			{
				Debug.LogError("DeepCopy error.  \nmsg:" + ex.Message + " ");
			}
		}
		return (T)obj2;
	}

	[Obsolete("有问题未验证不要用")]
	public static T CloneObj<T>(T srcObj)
	{
		if (srcObj == null)
		{
			return default(T);
		}
		Type type = srcObj.GetType();
		object obj = Activator.CreateInstance(type);
		FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (FieldInfo fieldInfo in fields)
		{
			fieldInfo.SetValue(obj, fieldInfo.GetValue(srcObj));
		}
		PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (PropertyInfo propertyInfo in properties)
		{
			propertyInfo.SetValue(obj, propertyInfo.GetValue(srcObj));
		}
		return (T)obj;
	}

	public static bool Prob(int p)
	{
		return UnityEngine.Random.Range(0, 100) < p;
	}

	public static bool ProbLong(long p)
	{
		return UnityEngine.Random.Range(0, 100) < p;
	}

	public static bool ParamCompare(string param1, string term, string param2, object o1, object o2 = null)
	{
		try
		{
			if (param1 == null || term == null || param2 == null)
			{
				return true;
			}
			string[] array = param1.Split(",");
			string[] array2 = term.Split(",");
			string[] array3 = param2.Split(",");
			bool flag = false;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].Contains("<", StringComparison.Ordinal) && array[i].Contains(">", StringComparison.Ordinal))
				{
					flag = TypeCompare(array[i], array3[i], array2[i], o1, o2);
					if (!flag)
					{
						break;
					}
					continue;
				}
				if (array3[i].Contains("<", StringComparison.Ordinal) && array3[i].Contains(">", StringComparison.Ordinal))
				{
					string text = array2[i];
					if (text == "<")
					{
						text = ">";
					}
					else if (text == ">")
					{
						text = "<";
					}
					flag = TypeCompare(array3[i], array[i], text, o2, o1);
					if (!flag)
					{
						break;
					}
					continue;
				}
				long num = ParseValue(array[i], o1);
				long num2 = ParseValue(array3[i], o2);
				if (array2[i] == "//")
				{
					flag = num == num2;
					if (!flag)
					{
						break;
					}
				}
				if (array2[i] == "!/")
				{
					flag = num != num2;
					if (!flag)
					{
						break;
					}
				}
				if (array2[i] == ">")
				{
					flag = num > num2;
					if (!flag)
					{
						break;
					}
				}
				if (array2[i] == "<")
				{
					flag = num < num2;
					if (!flag)
					{
						break;
					}
				}
			}
			return flag;
		}
		catch (Exception ex)
		{
			Debug.LogError(string.Format("比较错误。 参数1:" + param1 + " 逻辑符:" + term + " 参数1:" + param2 + "   \nmsg:" + ex.Message + "  stackTrace:\n" + ex.StackTrace + "; \nmsg_InnerException.:" + ex.InnerException.Message + "\nstackTrace_InnerException.:\n" + ex.InnerException.StackTrace + "; "));
		}
		return false;
	}

	private static long ParseValue(string str, object obj)
	{
		long result = 0L;
		if (str.All(char.IsDigit))
		{
			result = long.Parse(str);
		}
		else if (str.Contains("-", StringComparison.Ordinal))
		{
			result = -long.Parse(str.Replace("-", string.Empty));
		}
		else if (str.Contains('*', StringComparison.Ordinal))
		{
			List<string> list = str.ToStringList('*');
			if (list.Count == 2)
			{
				result = ParseValue(list[0], obj) * ParseValue(list[1], obj);
			}
			else if (list.Count == 1)
			{
				result = ParseValue(list[0], obj);
			}
		}
		else if (GetProperty(obj, str, allowNull: true) != null)
		{
			result = GetPropertyLongValue(obj, str);
		}
		else if (GetProperty(GetPropertyValue(obj, "roleAttribute"), str, allowNull: true) != null)
		{
			result = GetPropertyLongValue(GetPropertyValue(obj, "roleAttribute"), str);
		}
		return result;
	}

	public static void ParamChange(string param, string value, in object o1, in object o2 = null)
	{
		try
		{
			if (param == string.Empty || value == string.Empty || param == null || value == null || o1 == null)
			{
				return;
			}
			string[] array = param.Split(",");
			string[] array2 = value.Split(",");
			if (array.Length != array2.Length)
			{
				Debug.LogError($"ParamChange error:两边参数数量不一致, {array.Length}:'{param}' ; {array2.Length}:'{value}'");
			}
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].Contains("()", StringComparison.Ordinal))
				{
					string methodName = array[i].Replace("()", string.Empty, StringComparison.Ordinal);
					string[] array3 = array2[i].Split(";");
					object[] array4 = new object[array3.Length];
					for (int j = 0; j < array3.Length; j++)
					{
						if (array3[j].All(char.IsDigit))
						{
							array4[j] = int.Parse(array3[j]);
							continue;
						}
						if (array3[j].Contains("-") || array3[j].Contains("+"))
						{
							array4[j] = (array3[j].Contains("-") ? (-int.Parse(array3[j].Replace("-", string.Empty))) : int.Parse(array3[j].Replace("+", string.Empty)));
							continue;
						}
						PropertyInfo property = GetProperty(o2, array3[j], allowNull: true);
						array4[j] = ((property != null) ? property.GetValue(o2, null) : array3[j]);
						if (array3[j] == "id" && (int)array4[j] == 0)
						{
							array4[j] = GetPropertyValue(o2, "touchId");
						}
					}
					GetMethod(o1, methodName, array4)?.Invoke(o1, array4);
				}
				else if (array2[i].Contains("()", StringComparison.Ordinal))
				{
					string[] array5 = array[i].Split(";");
					object[] array6 = new object[array5.Length];
					for (int k = 0; k < array5.Length; k++)
					{
						if (array5[k].All(char.IsDigit))
						{
							array6[k] = int.Parse(array5[k]);
							continue;
						}
						if (array5[k].Contains("-", StringComparison.Ordinal) || array5[k].Contains("+", StringComparison.Ordinal))
						{
							array6[k] = (array5[k].Contains("-", StringComparison.Ordinal) ? (-int.Parse(array5[k].Replace("-", string.Empty, StringComparison.Ordinal))) : int.Parse(array5[k].Replace("+", string.Empty, StringComparison.Ordinal)));
							continue;
						}
						PropertyInfo property2 = GetProperty(o1, array5[k], allowNull: true);
						array6[k] = ((property2 != null) ? property2.GetValue(o1, null) : array5[k]);
						if (array5[k] == "id" && (int)array6[k] == 0)
						{
							array6[k] = GetPropertyValue(o1, "touchId");
						}
					}
					string methodName2 = array2[i].Replace("()", string.Empty, StringComparison.Ordinal);
					GetMethod(o2, methodName2, array6)?.Invoke(o2, array6);
				}
				else if (array[i].Contains("<", StringComparison.Ordinal) && array[i].Contains(">", StringComparison.Ordinal))
				{
					TypeChange(array[i], array2[i], o1, o2);
				}
				else if (array2[i].Contains("<", StringComparison.Ordinal) && array2[i].Contains(">", StringComparison.Ordinal))
				{
					TypeChange(array2[i], array[i], o2, o1);
				}
				else if (array2[i].All(char.IsDigit) || array2[i].Contains("-") || array2[i].Contains("+"))
				{
					long num = 0L;
					if (!array2[i].Contains("-", StringComparison.Ordinal) && !array2[i].Contains("+", StringComparison.Ordinal))
					{
						num = ((!array2[i].All(char.IsDigit)) ? GetPropertyLongValue(o2, array2[i]) : long.Parse(array2[i]));
					}
					else
					{
						int num2 = (array2[i].Contains("-", StringComparison.Ordinal) ? (-int.Parse(array2[i].Replace("-", string.Empty, StringComparison.Ordinal))) : int.Parse(array2[i].Replace("+", string.Empty, StringComparison.Ordinal)));
						num = GetPropertyLongValue(o1, array[i]) + num2;
					}
					o1.SetPropertyValue(array[i], num);
					ParamTips(array[i], array2[i], o1);
				}
				else if (array[i].All(char.IsDigit) || array[i].Contains("-", StringComparison.Ordinal) || array[i].Contains("+", StringComparison.Ordinal))
				{
					long num3 = 0L;
					if (!array[i].Contains("-", StringComparison.Ordinal) && !array[i].Contains("+", StringComparison.Ordinal))
					{
						num3 = ((!array[i].All(char.IsDigit)) ? GetPropertyLongValue(o1, array[i]) : long.Parse(array[i]));
					}
					else
					{
						int num4 = (array[i].Contains("-", StringComparison.Ordinal) ? (-int.Parse(array[i].Replace("-", string.Empty, StringComparison.Ordinal))) : int.Parse(array[i].Replace("+", string.Empty, StringComparison.Ordinal)));
						num3 = GetPropertyLongValue(o2, array2[i]) + num4;
					}
					o2.SetPropertyValue(array2[i], num3);
					ParamTips(array2[i], array[i], o2);
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(string.Format("参数:" + param + " 赋值:" + value + " 错误定义 \nmsg:" + ex.Message + "  stackTrace:\n" + ex.StackTrace + "; \nmsg_InnerException.:" + ex.InnerException.Message + "\nstackTrace_InnerException.:\n" + ex.InnerException.StackTrace + "; "));
		}
	}

	public static MethodInfo GetMethod(object obj, string methodName, object[] parameters = null)
	{
		if (obj == null)
		{
			Debug.LogError("GetMethod error:obj is null, methodName:" + methodName);
			return null;
		}
		if (string.IsNullOrEmpty(methodName))
		{
			return null;
		}
		methodName = methodName.Trim();
		int num = ((parameters != null) ? parameters.Length : 0);
		Type[] array = new Type[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = parameters[i].GetType();
		}
		Type type = obj.GetType();
		MethodInfo method = type.GetMethod(methodName, array);
		if (method == null)
		{
			Debug.LogError($"GetMethod not match: type:{type}, methodName:{methodName}, paramLength: {num} ");
		}
		return method;
	}

	public static void SetPropertyValue(object obj, string propName, object value)
	{
		GetProperty(obj, propName).SetValue(obj, null);
	}

	public static object GetPropertyValue(object obj, string propName)
	{
		return GetProperty(obj, propName).GetValue(obj, null);
	}

	public static long GetPropertyLongValue(object obj, string propName)
	{
		return Convert.ToInt64(GetPropertyValue(obj, propName));
	}

	public static int GetPropertyIntValue(object obj, string propName)
	{
		return Convert.ToInt32(GetPropertyValue(obj, propName));
	}

	public static PropertyInfo GetProperty(object obj, string propName, bool allowNull = false)
	{
		if (obj == null)
		{
			Debug.LogError("GetProperty error:obj is null, propName:" + propName);
			return null;
		}
		if (string.IsNullOrEmpty(propName))
		{
			Debug.LogError($"GetProperty error:propName is null or empty: type:{obj.GetType()}, propName:{propName}");
			return null;
		}
		propName = propName.Trim();
		Type type = obj.GetType();
		PropertyInfo property = type.GetProperty(propName);
		if (property == null && !allowNull)
		{
			Debug.LogError($"GetProperty error: type:{type}, propName:{propName} ");
		}
		return property;
	}

	public static bool TypeCompare(string p1Split, string p2Split, string tSplit, object o1, object o2)
	{
		string[] array = p1Split.Split("<");
		string propName = array[0];
		string text = array[1].Replace(">", string.Empty, StringComparison.Ordinal);
		object propertyValue = GetPropertyValue(o1, propName);
		if (propertyValue == null)
		{
			switch (tSplit)
			{
			case "//":
				return p2Split == "0";
			case ">":
				return int.Parse(p2Split) < 0;
			case "!/":
				return p2Split != "0";
			case "<":
				return int.Parse(p2Split) > 0;
			}
		}
		Type type = propertyValue.GetType();
		if (type == typeof(List<int>))
		{
			List<int> list = (List<int>)propertyValue;
			int num = (p2Split.All(char.IsDigit) ? int.Parse(p2Split) : GetPropertyIntValue(o2, p2Split));
			if (tSplit == "//" && !list.Contains(num))
			{
				return false;
			}
			if (tSplit == "!/" && list.Contains(num))
			{
				return false;
			}
			if (tSplit == ">" && list.Count <= num)
			{
				return false;
			}
			if (tSplit == "<" && list.Count >= num)
			{
				return false;
			}
		}
		else if (type == typeof(List<string>))
		{
			if (!((List<string>)propertyValue).Contains(p2Split))
			{
				return false;
			}
		}
		else if (type == typeof(Dictionary<int, int>))
		{
			Dictionary<int, int> dictionary = (Dictionary<int, int>)propertyValue;
			if (string.IsNullOrEmpty(text))
			{
				if (dictionary != null && tSplit == "!/")
				{
					return dictionary.Count > 0;
				}
				if (dictionary != null && tSplit == "//")
				{
					return dictionary.Count == 0;
				}
			}
			int key = (text.All(char.IsDigit) ? int.Parse(text) : GetPropertyIntValue(o2, text));
			if (!dictionary.ContainsKey(key))
			{
				if (p2Split == "0")
				{
					return true;
				}
				return false;
			}
			int num2 = (p2Split.Contains("-", StringComparison.Ordinal) ? (-int.Parse(p2Split.Replace("-", string.Empty, StringComparison.Ordinal))) : int.Parse(p2Split));
			if (tSplit == "//" && dictionary[key] != num2)
			{
				return false;
			}
			if (tSplit == "!/" && dictionary[key] == num2)
			{
				return false;
			}
			if (tSplit == ">" && dictionary[key] <= num2)
			{
				return false;
			}
			if (tSplit == "<" && dictionary[key] >= num2)
			{
				return false;
			}
		}
		else if (type == typeof(Dictionary<int, List<string>>))
		{
			Dictionary<int, List<string>> dictionary2 = (Dictionary<int, List<string>>)propertyValue;
			int key2 = (text.All(char.IsDigit) ? int.Parse(text) : GetPropertyIntValue(o2, text));
			if (!dictionary2.ContainsKey(int.Parse(text)) || !dictionary2[key2].Contains(p2Split))
			{
				return false;
			}
		}
		else if (type == typeof(List<MyItemData>))
		{
			List<MyItemData> list2 = (List<MyItemData>)propertyValue;
			int num3 = 0;
			if (string.IsNullOrEmpty(text))
			{
				num3 = list2.Count;
			}
			else
			{
				int key3 = int.Parse(text);
				num3 = list2.Find((MyItemData i) => i.itemId == key3)?.count ?? 0;
			}
			int num4 = int.Parse(p2Split);
			if (tSplit == "//" && num3 != num4)
			{
				return false;
			}
			if (tSplit == "!/" && num3 == num4)
			{
				return false;
			}
			if (tSplit == ">" && num3 <= num4)
			{
				return false;
			}
			if (tSplit == "<" && num3 >= num4)
			{
				return false;
			}
		}
		else if (type == typeof(List<IStealble>))
		{
			List<IStealble> list3 = (List<IStealble>)propertyValue;
			int num5 = 0;
			if (string.IsNullOrEmpty(text))
			{
				num5 = list3.Count;
			}
			else
			{
				int key4 = int.Parse(text);
				num5 = list3.Find((IStealble i) => i.GetConfId() == key4)?.GetCount() ?? 0;
			}
			int num6 = int.Parse(p2Split);
			if (tSplit == "//" && num5 != num6)
			{
				return false;
			}
			if (tSplit == "!/" && num5 == num6)
			{
				return false;
			}
			if (tSplit == ">" && num5 <= num6)
			{
				return false;
			}
			if (tSplit == "<" && num5 >= num6)
			{
				return false;
			}
		}
		else if (type == typeof(Dictionary<int, MyEuipData>))
		{
			Dictionary<int, MyEuipData> dictionary3 = (Dictionary<int, MyEuipData>)propertyValue;
			if (string.IsNullOrEmpty(text))
			{
				int num7 = int.Parse(p2Split);
				if (tSplit == "//" && dictionary3.Count != num7)
				{
					return false;
				}
				if (tSplit == "!/" && dictionary3.Count == num7)
				{
					return false;
				}
				if (tSplit == ">" && dictionary3.Count <= num7)
				{
					return false;
				}
				if (tSplit == "<" && dictionary3.Count >= num7)
				{
					return false;
				}
			}
		}
		else if (type == typeof(List<MyEuipData>))
		{
			List<MyEuipData> list4 = (List<MyEuipData>)propertyValue;
			if (string.IsNullOrEmpty(text))
			{
				int num8 = int.Parse(p2Split);
				if (tSplit == "//" && list4.Count != num8)
				{
					return false;
				}
				if (tSplit == "!/" && list4.Count == num8)
				{
					return false;
				}
				if (tSplit == ">" && list4.Count <= num8)
				{
					return false;
				}
				if (tSplit == "<" && list4.Count >= num8)
				{
					return false;
				}
			}
		}
		else if (type == typeof(Dictionary<string, List<int>>))
		{
			Dictionary<string, List<int>> dictionary4 = (Dictionary<string, List<int>>)propertyValue;
			if (!string.IsNullOrEmpty(text))
			{
				if (dictionary4.ContainsKey(text))
				{
					int num9 = (p2Split.All(char.IsDigit) ? int.Parse(p2Split) : GetPropertyIntValue(o2, p2Split));
					switch (tSplit)
					{
					case "//":
					case "!/":
						if (tSplit == "//" && !dictionary4[text].Contains(num9))
						{
							return false;
						}
						if (tSplit == "!/" && dictionary4[text].Contains(num9))
						{
							return false;
						}
						break;
					case ">":
						if (dictionary4[text].Count <= num9)
						{
							return false;
						}
						goto default;
					default:
						if (tSplit == "<" && dictionary4[text].Count >= num9)
						{
							return false;
						}
						break;
					}
				}
				else if (tSplit == "//" || tSplit == ">")
				{
					return false;
				}
			}
			else if (tSplit == "//" || tSplit == ">")
			{
				return false;
			}
		}
		else if (type == typeof(Dictionary<int, string>))
		{
			Dictionary<int, string> dictionary5 = (Dictionary<int, string>)propertyValue;
			int num10 = (p2Split.All(char.IsDigit) ? int.Parse(p2Split) : GetPropertyIntValue(o2, p2Split));
			if (tSplit == "//" && !dictionary5.ContainsKey(num10))
			{
				return false;
			}
			if (tSplit == "!/" && dictionary5.ContainsKey(num10))
			{
				return false;
			}
			if (tSplit == ">" && dictionary5.Count <= num10)
			{
				return false;
			}
			if (tSplit == "<" && dictionary5.Count >= num10)
			{
				return false;
			}
		}
		return true;
	}

	public static void TypeChange(string param, string value, object o1, object o2)
	{
		string[] array = param.Split("<");
		string text = array[0];
		string text2 = array[1].Replace(">", string.Empty, StringComparison.Ordinal);
		object obj = GetPropertyValue(o1, text);
		if (obj == null && text.Equals("npcLove", StringComparison.Ordinal))
		{
			obj = new Dictionary<int, int>();
		}
		if (obj.GetType() == typeof(List<int>))
		{
			int item = (value.All(char.IsDigit) ? int.Parse(value) : GetPropertyIntValue(o2, value));
			if (obj == null)
			{
				obj = new List<int>();
			}
			List<int> list = (List<int>)obj;
			if (!list.Contains(item))
			{
				list.Add(item);
			}
		}
		else if (obj.GetType() == typeof(List<string>))
		{
			if (obj == null)
			{
				obj = new List<string>();
			}
			List<string> list2 = (List<string>)obj;
			if (!list2.Contains(value))
			{
				list2.Add(value);
			}
		}
		else if (obj.GetType() == typeof(Dictionary<int, int>))
		{
			if (obj == null)
			{
				obj = new Dictionary<int, int>();
			}
			Dictionary<int, int> dictionary = (Dictionary<int, int>)obj;
			int key = (text2.All(char.IsDigit) ? int.Parse(text2) : GetPropertyIntValue(o2, text2));
			if (!dictionary.ContainsKey(key))
			{
				if (value.Contains("-", StringComparison.Ordinal))
				{
					dictionary.Add(key, -int.Parse(value.Replace("-", string.Empty, StringComparison.Ordinal)));
				}
				else if (value.Contains("+", StringComparison.Ordinal))
				{
					dictionary.Add(key, int.Parse(value.Replace("+", string.Empty, StringComparison.Ordinal)));
				}
				else
				{
					dictionary.Add(key, int.Parse(value));
				}
			}
			else if (value.Contains("-", StringComparison.Ordinal))
			{
				dictionary[key] -= int.Parse(value.Replace("-", string.Empty, StringComparison.Ordinal));
			}
			else if (value.Contains("+", StringComparison.Ordinal))
			{
				dictionary[key] += int.Parse(value.Replace("+", string.Empty, StringComparison.Ordinal));
			}
			else
			{
				dictionary[key] = int.Parse(value);
			}
		}
		else if (obj.GetType() == typeof(Dictionary<int, List<string>>))
		{
			if (obj == null)
			{
				obj = new Dictionary<int, List<string>>();
			}
			Dictionary<int, List<string>> dictionary2 = (Dictionary<int, List<string>>)obj;
			int key2 = (text2.All(char.IsDigit) ? int.Parse(text2) : GetPropertyIntValue(o2, text2));
			if (!dictionary2.ContainsKey(int.Parse(text2)))
			{
				dictionary2.Add(key2, new List<string>());
			}
			dictionary2[key2].Add(value);
		}
		SetPropertyValue(o1, text, obj);
	}

	public static int AttributeCoefficient(int attribute)
	{
		return attribute switch
		{
			0 => 4, 
			1 => 4, 
			2 => 10, 
			3 => 10, 
			4 => 30, 
			5 => 30, 
			6 => 30, 
			7 => 35, 
			8 => 47, 
			9 => 50, 
			10 => 50, 
			_ => 0, 
		};
	}

	public static RandomConfig GetRandomValue(List<RandomConfig> randomConfigList)
	{
		int maxExclusive = randomConfigList.Aggregate(0, (int all, RandomConfig next) => all += next.weight);
		int num = 0;
		int num2 = UnityEngine.Random.Range(0, maxExclusive);
		foreach (RandomConfig randomConfig in randomConfigList)
		{
			num += randomConfig.weight;
			if (num > num2)
			{
				return randomConfig;
			}
		}
		return null;
	}

	public static Dictionary<TKey, TValue> UnorderedDictionary<TKey, TValue>(Dictionary<TKey, TValue> dic, int count = 0)
	{
		if (count <= 0 || count >= dic.Count)
		{
			return dic;
		}
		Dictionary<TKey, TValue> dictionary = new Dictionary<TKey, TValue>();
		List<TKey> source = new List<TKey>(dic.Keys);
		System.Random random = new System.Random();
		source = (from v in source
			select new
			{
				ran = random.Next(),
				value = v
			} into x
			orderby x.ran
			select x.value).ToList();
		for (int num = 0; num < count; num++)
		{
			dictionary.Add(source[num], dic[source[num]]);
		}
		return dictionary;
	}

	public static List<TValue> UnorderedDicToList<TValue>(Dictionary<int, TValue> dic, int count = 0)
	{
		if (count <= 0 || count >= dic.Count)
		{
			return dic.Values.ToList();
		}
		System.Random random = new System.Random();
		IEnumerable<TValue> source = from v in dic.Values
			select new
			{
				ran = random.Next(),
				value = v
			} into x
			orderby x.ran
			select x.value;
		List<TValue> list = new List<TValue>();
		list.AddRange(source.Take(count));
		return list;
	}

	public static bool MathPorb(string mathP, string mathN, string battle, object p, object n, object obP, object obN)
	{
		if (!string.IsNullOrEmpty(mathP))
		{
			if (mathP.All(char.IsDigit))
			{
				return Prob(int.Parse(mathP));
			}
			if (!string.IsNullOrEmpty(mathP) && string.IsNullOrEmpty(mathN))
			{
				return Prob(GetPropertyIntValue(p, mathP));
			}
			int propertyIntValue = GetPropertyIntValue(p, mathP);
			int propertyIntValue2 = GetPropertyIntValue(n, mathN);
			if (propertyIntValue == 0 && propertyIntValue2 == 0)
			{
				return Prob(50);
			}
			if (propertyIntValue == 0)
			{
				return false;
			}
			if (propertyIntValue2 == 0)
			{
				return true;
			}
			return Prob((int)((float)propertyIntValue / (float)(propertyIntValue + propertyIntValue2) * 100f));
		}
		if (!string.IsNullOrEmpty(battle))
		{
			int propertyIntValue3 = GetPropertyIntValue(obP, battle);
			int propertyIntValue4 = GetPropertyIntValue(obN, battle);
			if (propertyIntValue3 == 0 && propertyIntValue4 == 0)
			{
				return Prob(50);
			}
			if (propertyIntValue3 == 0)
			{
				return false;
			}
			if (propertyIntValue4 == 0)
			{
				return true;
			}
			return Prob((int)((float)propertyIntValue3 / (float)(propertyIntValue3 + propertyIntValue4) * 100f));
		}
		return false;
	}

	public static bool WeightProb<T>(NpcActionType actionType, ref Dictionary<int, T> dic, float weight, int weightGroup) where T : ActionConfBase
	{
		if (weight < 0f)
		{
			return true;
		}
		if (weight == 0f)
		{
			return false;
		}
		if (!tempActionTypeGroupWeights.TryGetValue(actionType, out var value))
		{
			value = new Dictionary<int, float>();
			tempActionTypeGroupWeights.Add(actionType, value);
		}
		if (!value.TryGetValue(weightGroup, out var value2))
		{
			value2 = 0f;
			foreach (T value3 in dic.Values)
			{
				if (value3.weightGroup == weightGroup)
				{
					value2 += value3.weight;
				}
			}
			value.Add(weightGroup, value2);
		}
		float num = weight / value2 * 100f;
		return (float)UnityEngine.Random.Range(0, 100) < num;
	}

	public static int WeightValueInt(string conf)
	{
		List<List<int>> list = conf.ToIntList2();
		int num = 0;
		foreach (List<int> item in list)
		{
			if (item.Count != 2)
			{
				Debug.LogError("权重配置解析异常:" + conf);
				return 0;
			}
			num += item[1];
		}
		int num2 = UnityEngine.Random.Range(0, num);
		num = 0;
		foreach (List<int> item2 in list)
		{
			num += item2[1];
			if (num > num2)
			{
				return item2[0];
			}
		}
		Debug.LogError("权重配置解析异常:" + conf);
		return 0;
	}

	public static string GetDialog(object o1, object o2, int type)
	{
		Dictionary<int, DialogData> dicInitDialog = Singleton<GDataManager>.Instance.dicInitDialog;
		if (dicInitDialog == null)
		{
			return string.Empty;
		}
		List<string> list = new List<string>();
		int num = 1;
		foreach (KeyValuePair<int, DialogData> item in dicInitDialog)
		{
			if (type == item.Value.type && ParamCompare(item.Value.playerParam, item.Value.term, item.Value.npcParam, o1, o2))
			{
				if (num < item.Value.weight)
				{
					num = item.Value.weight;
					list = new List<string>();
				}
				if (num == item.Value.weight)
				{
					list.Add(item.Value.content);
				}
			}
		}
		if (list.Count != 0)
		{
			return list[UnityEngine.Random.Range(0, list.Count)];
		}
		return string.Empty;
	}

	public static bool IsPointValid(Point point)
	{
		if (point.X >= 999 || point.Y >= 999)
		{
			return false;
		}
		if (point.X < 0 || point.Y < 0)
		{
			return false;
		}
		if (point.X == 0 && point.Y == 0)
		{
			return false;
		}
		return true;
	}

	public static Point GetPoint(string point, char sign = ',')
	{
		if (string.IsNullOrEmpty(point))
		{
			Debug.LogError("Point str empty error");
			return new Point(-1, -1);
		}
		string[] array = point.Split(sign);
		if (array.Length != 2)
		{
			Debug.LogError("Point str length error: " + point);
			return new Point(-1, -1);
		}
		int x = int.Parse(array[0]);
		int y = int.Parse(array[1]);
		return new Point(x, y);
	}

	public static Point[] GetPoints(string points, char splitType = ';')
	{
		if (string.IsNullOrEmpty(points))
		{
			Debug.LogError("GetPoints str empty error");
			return new Point[1]
			{
				new Point(-1, -1)
			};
		}
		string[] array = points.Split(splitType);
		Point[] array2 = new Point[array.Length];
		int num = 0;
		for (int i = 0; i < array.Length; i++)
		{
			Point point = GetPoint(array[i]);
			if (point.X != -1 && point.Y != -1)
			{
				array2[num] = point;
				num++;
			}
		}
		return array2;
	}

	public static Point RandomGetPoint(string points)
	{
		Point[] points2 = GetPoints(points);
		return points2[UnityEngine.Random.Range(0, points2.Length)];
	}

	public static int GetManhattanDis(Point src, Point dest)
	{
		return Mathf.Abs(dest.X - src.X) + Mathf.Abs(dest.Y - src.Y);
	}

	public static int GetDirectDis(Point src, Point dest)
	{
		return Mathf.Max(Mathf.Abs(dest.X - src.X), Mathf.Abs(dest.Y - src.Y));
	}

	public static int GetNPCNumOnMap(int mapId)
	{
		int num = 0;
		foreach (KeyValuePair<int, NPCData> item in Singleton<GDataManager>.Instance.playerData.m_nPCDataDic)
		{
			if (item.Value.birthplace == mapId)
			{
				num++;
			}
		}
		return num;
	}

	public static int GetNPCNumOnHometownMap(int mapId)
	{
		int num = 0;
		foreach (NPCData value in Singleton<GDataManager>.Instance.playerData.m_nPCDataDic.Values)
		{
			value.RepairHomeTownId();
			if (value.hometownId == mapId)
			{
				num++;
			}
		}
		return num;
	}

	public static int GetDeadNPCNumOnMap(int mapId)
	{
		int num = 0;
		foreach (KeyValuePair<int, NPCData> item in Singleton<GDataManager>.Instance.playerData.m_DeadNpcDataDic)
		{
			if (item.Value.birthplace == mapId)
			{
				num++;
			}
		}
		return num;
	}

	public static string ConvertText(string txt, NPCData data, NPCData data2 = null)
	{
		if (!WordManager.Singleton.Open)
		{
			if (txt.Contains("gangName"))
			{
				txt = txt.Replace("gangName", GamePlaySingleton<GangManager>.Instance.GetGangByMap(MapManager.Instance.GetCurrMapId()).GangName);
			}
			if (txt.Contains("mapName"))
			{
				int 归属父地图 = Singleton<GDataManager>.Instance.dicMapConfig[MapManager.Instance.GetCurrMapId()].归属父地图;
				txt = txt.Replace("mapName", Singleton<GDataManager>.Instance.dicMapConfig[归属父地图].地图名称);
			}
			if (txt.Contains("lastRandomAttributeName"))
			{
				txt = txt.Replace("lastRandomAttributeName", Singleton<UIRoleAttributeDataManager>.Instance.GetRoleAttributeName(data.lastRandomAttribute));
			}
			if (txt.Contains("gangJoinCDRemain"))
			{
				txt = txt.Replace("gangJoinCDRemain", Singleton<GDataManager>.Instance.playerData.gangJoinedCDRemain.ToString());
			}
			if (txt.Contains("gangWuxue"))
			{
				RuntimeGangData gangByMap = GamePlaySingleton<GangManager>.Instance.GetGangByMap(MapManager.Instance.GetCurrMapId());
				if (gangByMap != null)
				{
					HashSet<string> hashSet = new HashSet<string>();
					foreach (int exShopItemId in gangByMap.exShopItemIdList)
					{
						if (Singleton<GDataManager>.Instance.m_listShopItemData.TryGetValue(exShopItemId, out var value))
						{
							GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(value.itemId);
							if (gItemDataById != null && gItemDataById.类别.Equals("秘籍") && gItemDataById.类型.Equals("武学研本"))
							{
								hashSet.Add(gItemDataById.道具名.Replace("（上册）", string.Empty).Replace("（下册）", string.Empty).Replace("（全本）", string.Empty));
							}
						}
					}
					string text = string.Empty;
					foreach (string item in hashSet)
					{
						if (text != string.Empty)
						{
							text += "、";
						}
						text = text + "《" + item + "》";
					}
					text = "所擅" + text + "更是威名远扬";
					txt = txt.Replace("gangWuxue", text);
				}
			}
			if (txt.Contains("<name>"))
			{
				txt = txt.Replace("<name>", Singleton<GDataManager>.Instance.playerData.GetName());
			}
			if (txt.Contains("<fName>"))
			{
				txt = txt.Replace("<fName>", Singleton<GDataManager>.Instance.playerData.firstName);
			}
			if (txt.Contains("<lName>"))
			{
				txt = txt.Replace("lName>", Singleton<GDataManager>.Instance.playerData.lastName);
			}
			if (txt.Contains("i1"))
			{
				txt = txt.Replace("i1", data.randomItemName);
			}
			if (txt.Contains("i2"))
			{
				txt = txt.Replace("i2", data2.randomItemName);
			}
			if (txt.Contains("i"))
			{
				txt = txt.Replace("i", data.randomItemName);
			}
			if (txt.Contains("a"))
			{
				txt = txt.Replace("a", data.name.Replace("\n", string.Empty));
			}
			if (txt.Contains("b"))
			{
				txt = txt.Replace("b", data2.name.Replace("\n", string.Empty));
			}
			if (txt.Contains("x"))
			{
				txt = ReplaceText(txt, 'x');
			}
			if (txt.Contains("fp"))
			{
				txt = txt.Replace("fp", Singleton<GDataManager>.Instance.playerData.firstName);
			}
			if (txt.Contains("lp"))
			{
				txt = txt.Replace("lp", Singleton<GDataManager>.Instance.playerData.lastName);
			}
			if (txt.Contains("p"))
			{
				txt = txt.Replace("p", Singleton<GDataManager>.Instance.playerData.GetName());
			}
			if (txt.Contains("[") && txt.Contains("]"))
			{
				txt = ReplaceCall(txt, Singleton<GDataManager>.Instance.playerData.sex);
			}
			if (txt.Contains("<") && txt.Contains(">") && txt.Contains("||"))
			{
				txt = GProject.Data.TalkData.GetNameByMaleOrFeMale(txt, Singleton<GDataManager>.Instance.playerData.sex);
			}
			if (txt.Contains("{0}"))
			{
				txt = string.Format(txt, data.name);
			}
			return txt;
		}
		if (txt.Contains("///gangName///"))
		{
			txt = txt.Replace("///gangName///", GamePlaySingleton<GangManager>.Instance.GetGangByMap(MapManager.Instance.GetCurrMapId()).GangName);
		}
		if (txt.Contains("///mapName///"))
		{
			int 归属父地图2 = Singleton<GDataManager>.Instance.dicMapConfig[MapManager.Instance.GetCurrMapId()].归属父地图;
			txt = txt.Replace("///mapName///", Singleton<GDataManager>.Instance.dicMapConfig[归属父地图2].地图名称);
		}
		if (txt.Contains("///lastRandomAttributeName///"))
		{
			txt = txt.Replace("///lastRandomAttributeName///", Singleton<UIRoleAttributeDataManager>.Instance.GetRoleAttributeName(data.lastRandomAttribute));
		}
		if (txt.Contains("///gangJoinCDRemain///"))
		{
			txt = txt.Replace("///gangJoinCDRemain///", Singleton<GDataManager>.Instance.playerData.gangJoinedCDRemain.ToString());
		}
		if (txt.Contains("///gangWuxue///"))
		{
			RuntimeGangData gangByMap2 = GamePlaySingleton<GangManager>.Instance.GetGangByMap(MapManager.Instance.GetCurrMapId());
			if (gangByMap2 != null)
			{
				HashSet<string> hashSet2 = new HashSet<string>();
				foreach (int exShopItemId2 in gangByMap2.exShopItemIdList)
				{
					if (Singleton<GDataManager>.Instance.m_listShopItemData.TryGetValue(exShopItemId2, out var value2))
					{
						GItemData gItemDataById2 = Singleton<GDataManager>.Instance.GetGItemDataById(value2.itemId);
						if (gItemDataById2 != null && gItemDataById2.类别.Equals("秘籍") && gItemDataById2.类型.Equals("武学研本"))
						{
							hashSet2.Add(gItemDataById2.道具名.Replace("（上册）", string.Empty).Replace("（下册）", string.Empty).Replace("（全本）", string.Empty));
						}
					}
				}
				string text2 = string.Empty;
				foreach (string item2 in hashSet2)
				{
					if (text2 != string.Empty)
					{
						text2 += "、";
					}
					text2 = text2 + "《" + item2 + "》";
				}
				text2 = "所擅" + text2 + "更是威名远扬";
				txt = txt.Replace("///gangWuxue///", text2);
			}
		}
		if (txt.Contains("///<name>///"))
		{
			txt = txt.Replace("///<name>///", Singleton<GDataManager>.Instance.playerData.GetName());
		}
		if (txt.Contains("///<fName>///"))
		{
			txt = txt.Replace("///<fName>///", Singleton<GDataManager>.Instance.playerData.firstName);
		}
		if (txt.Contains("///<lName>///"))
		{
			txt = txt.Replace("///<lName>///", Singleton<GDataManager>.Instance.playerData.lastName);
		}
		if (txt.Contains("///i1///"))
		{
			txt = txt.Replace("///i1///", data.randomItemName);
		}
		if (txt.Contains("///i2///"))
		{
			txt = txt.Replace("///i2///", data2.randomItemName);
		}
		if (txt.Contains("///i///"))
		{
			txt = txt.Replace("///i///", data.randomItemName);
		}
		if (txt.Contains("///a///"))
		{
			txt = txt.Replace("///a///", data.name.Replace("\n", string.Empty));
		}
		if (txt.Contains("///b///"))
		{
			txt = txt.Replace("///b///", data2.name.Replace("\n", string.Empty));
		}
		if (txt.Contains("///x///"))
		{
			txt = txt.Replace("///x///", UnityEngine.Random.Range(0, 10).ToString() ?? "");
		}
		if (txt.Contains("///fp///"))
		{
			txt = txt.Replace("///fp///", Singleton<GDataManager>.Instance.playerData.firstName);
		}
		if (txt.Contains("///lp///"))
		{
			txt = txt.Replace("///lp///", Singleton<GDataManager>.Instance.playerData.lastName);
		}
		if (txt.Contains("///p///"))
		{
			txt = txt.Replace("///p///", Singleton<GDataManager>.Instance.playerData.GetName());
		}
		if (txt.Contains("[") && txt.Contains("]"))
		{
			txt = ReplaceCall(txt, Singleton<GDataManager>.Instance.playerData.sex);
		}
		if (txt.Contains("<") && txt.Contains(">") && txt.Contains("||"))
		{
			txt = GProject.Data.TalkData.GetNameByMaleOrFeMale(txt, Singleton<GDataManager>.Instance.playerData.sex);
		}
		if (txt.Contains("{0}"))
		{
			txt = string.Format(txt, data.name);
		}
		return txt;
	}

	public static string ReplaceCall(string txt, int sex)
	{
		int num = txt.IndexOf('[');
		int num2 = txt.IndexOf(']') + 1;
		string text = txt.Substring(num, num2 - num);
		int num3 = text.IndexOf("||");
		string text2 = text.Substring(1, num3 - 1);
		string text3 = text.Substring(num3 + 2, text.Length - num3 - 3);
		string newValue = ((sex == 1) ? text2 : text3);
		return txt.Replace(text, newValue);
	}

	public static string ReplaceText(string oldStr, char oldChar, string newChar)
	{
		string text = string.Empty;
		for (int i = 0; i < oldStr.Length; i++)
		{
			char c = oldStr[i];
			text = ((!c.Equals(oldChar)) ? (text + c) : (text + newChar));
		}
		return text;
	}

	public static string ReplaceText(string oldStr, char oldChar)
	{
		string text = string.Empty;
		for (int i = 0; i < oldStr.Length; i++)
		{
			char c = oldStr[i];
			text = ((c != oldChar) ? (text + c) : (text + UnityEngine.Random.Range(0, 10)));
		}
		return text;
	}

	public static int Difference(int a, int b)
	{
		if (a > b)
		{
			return a - b;
		}
		if (b > a)
		{
			return b - a;
		}
		return 0;
	}

	public static int[] GetAttackConfig(int min, int max)
	{
		int num = UnityEngine.Random.Range(min, max);
		int num2 = UnityEngine.Random.Range(15, num - 10);
		int num3 = UnityEngine.Random.Range(10, num - num2 - 5);
		int num4 = num - num2 - num3;
		if (UnityEngine.Random.Range(0, 2) != 0)
		{
			return new int[3] { num2, num3, num4 };
		}
		return new int[3] { num4, num3, num2 };
	}

	public static NPCData GetNpcData(int npcId)
	{
		if (npcId == 1)
		{
			return null;
		}
		return (NPCData)Singleton<NpcDataManager>.Instance.GetJiaoQingableById(npcId);
	}

	public static void ParamTips(string param, long value, object obj)
	{
		ParamTips(param, value.ToString(), obj);
	}

	public static void ParamTips(string param, string value, object obj)
	{
		Dictionary<string, ExplainData> paramMapDic = Singleton<GDataManager>.Instance.m_paramMapDic;
		if (!(obj.GetType() == typeof(PlayerData)))
		{
			return;
		}
		foreach (KeyValuePair<string, ExplainData> item in paramMapDic)
		{
			if (param == item.Key)
			{
				long num = (value.Contains("-") ? long.Parse(value.Replace("-", string.Empty)) : long.Parse(value.Replace("+", string.Empty)));
				string text = (value.Contains("-") ? ("-" + num) : ("+" + num));
				if (param.Equals("sliver"))
				{
					ParamTips(value, num);
				}
				else
				{
					UIManager.Instance.ShowGetItemAddToList(null, item.Value.txt + ((item.Value.abs == 1) ? ((object)num) : text), 0L);
				}
				break;
			}
			if (value == item.Key)
			{
				long num2 = (param.Contains("-") ? long.Parse(param.Replace("-", string.Empty)) : long.Parse(param.Replace("+", string.Empty)));
				string text2 = (param.Contains("-") ? ("-" + num2) : ("+" + num2));
				if (param.Equals("sliver"))
				{
					ParamTips(param, num2);
				}
				else
				{
					UIManager.Instance.ShowGetItemAddToList(null, item.Value.txt + ((item.Value.abs == 1) ? ((object)num2) : text2), 0L);
				}
				break;
			}
		}
	}

	public static void ParamTips(string param, long value)
	{
		long num = value / 1000;
		long num2 = value % 1000;
		string arg = (param.Contains("-") ? "-" : "+");
		string itemName = ((value < 1000) ? string.Format(Singleton<LanguageManager>.Instance.GetTextByKey("SliverTypeTwoTipTxt"), arg, value) : ((num2 != 0L) ? string.Format(Singleton<LanguageManager>.Instance.GetTextByKey("SliverTypeOneTipTxt"), arg, num, num2) : string.Format(Singleton<LanguageManager>.Instance.GetTextByKey("SliverTypeThreeTipTxt"), arg, num)));
		UIManager.Instance.ShowGetItemAddToList(null, itemName, 0L);
	}

	public static List<T> GetRandomItemListInCollection<T>(IEnumerable<T> collection, int num, Func<T, bool> checkFunc = null)
	{
		List<T> source = new List<T>(collection);
		System.Random random = new System.Random();
		source = (from v in source
			where checkFunc?.Invoke(v) ?? true
			select new
			{
				ran = random.Next(),
				value = v
			} into x
			orderby x.ran
			select x.value).ToList();
		if (num < 0)
		{
			num = source.Count;
		}
		return source.GetRange(0, Math.Min(source.Count, num));
	}

	public static List<T> GetSortItemListInCollection<T>(IEnumerable<T> collection, int num, Func<T, bool> checkFunc = null, Func<T, int> sortFunc = null)
	{
		return (from d in new List<T>(collection)
			where checkFunc?.Invoke(d) ?? true
			orderby sortFunc?.Invoke(d) ?? 0 descending
			select d).Take(num).ToList();
	}

	public static T GetRandomItemInCollection<T>(IEnumerable<T> collection, Func<T, bool> checkFunc = null)
	{
		System.Random random = new System.Random();
		return (from v in collection
			where checkFunc?.Invoke(v) ?? true
			select new
			{
				ran = random.Next(),
				value = v
			} into x
			orderby x.ran
			select x.value).FirstOrDefault();
	}

	public static int GetMyAttributeValue(RoleAttributeType roleAttributeType)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance?.playerData;
		RoleAttributeData roleAttributeData = playerData?.roleAttribute;
		if (roleAttributeData == null)
		{
			Debug.LogError("GetMyAttributeValue error!");
			return 0;
		}
		return roleAttributeType switch
		{
			RoleAttributeType.WuLi => roleAttributeData.attributeWl + playerData.attributeWl_Other, 
			RoleAttributeType.JinGu => roleAttributeData.attributeJg + playerData.attributeJg_Other, 
			RoleAttributeType.ShenFa => roleAttributeData.attributeSf + playerData.attributeSf_Other, 
			RoleAttributeType.NeiXi => roleAttributeData.attributeNx + playerData.attributeNx_Other, 
			RoleAttributeType.WuXing => roleAttributeData.attributeWx + playerData.attributeWx_Other, 
			_ => roleAttributeData.attributeWl + playerData.attributeWl_Other, 
		};
	}

	public static void SetMyBaseAttributeValue(RoleAttributeType roleAttributeType, int value)
	{
		RoleAttributeData roleAttributeData = (Singleton<GDataManager>.Instance?.playerData)?.roleAttribute;
		if (roleAttributeData != null)
		{
			switch (roleAttributeType)
			{
			case RoleAttributeType.WuLi:
				roleAttributeData.attributeWl = value;
				break;
			case RoleAttributeType.JinGu:
				roleAttributeData.attributeJg = value;
				break;
			case RoleAttributeType.ShenFa:
				roleAttributeData.attributeSf = value;
				break;
			case RoleAttributeType.NeiXi:
				roleAttributeData.attributeNx = value;
				break;
			case RoleAttributeType.WuXing:
				roleAttributeData.attributeWx = value;
				break;
			default:
				roleAttributeData.attributeWl = value;
				break;
			}
		}
	}

	public static int GetNpcAttributeValue(NPCData npcData, RoleAttributeType roleAttributeType)
	{
		RoleAttributeData roleAttributeData = npcData.roleAttribute ?? new RoleAttributeData();
		return roleAttributeType switch
		{
			RoleAttributeType.WuLi => roleAttributeData.attributeWl + npcData.attributeWl_Other, 
			RoleAttributeType.JinGu => roleAttributeData.attributeJg + npcData.attributeJg_Other, 
			RoleAttributeType.ShenFa => roleAttributeData.attributeSf + npcData.attributeSf_Other, 
			RoleAttributeType.NeiXi => roleAttributeData.attributeNx + npcData.attributeNx_Other, 
			RoleAttributeType.WuXing => roleAttributeData.attributeWx + npcData.attributeWx_Other, 
			_ => roleAttributeData.attributeWl + npcData.attributeWl_Other, 
		};
	}

	public static int GetNpcBaseAttributeValue(NPCData npcData, RoleAttributeType roleAttributeType)
	{
		RoleAttributeData roleAttributeData = npcData.roleAttribute ?? new RoleAttributeData();
		return roleAttributeType switch
		{
			RoleAttributeType.WuLi => roleAttributeData.attributeWl, 
			RoleAttributeType.JinGu => roleAttributeData.attributeJg, 
			RoleAttributeType.ShenFa => roleAttributeData.attributeSf, 
			RoleAttributeType.NeiXi => roleAttributeData.attributeNx, 
			RoleAttributeType.WuXing => roleAttributeData.attributeWx, 
			_ => roleAttributeData.attributeWl, 
		};
	}

	public static void SetNpcBaseAttributeValue(NPCData npcData, RoleAttributeType roleAttributeType, int value)
	{
		RoleAttributeData roleAttributeData = npcData.roleAttribute ?? new RoleAttributeData();
		if (roleAttributeData != null)
		{
			switch (roleAttributeType)
			{
			case RoleAttributeType.WuLi:
				roleAttributeData.attributeWl = value;
				break;
			case RoleAttributeType.JinGu:
				roleAttributeData.attributeJg = value;
				break;
			case RoleAttributeType.ShenFa:
				roleAttributeData.attributeSf = value;
				break;
			case RoleAttributeType.NeiXi:
				roleAttributeData.attributeNx = value;
				break;
			case RoleAttributeType.WuXing:
				roleAttributeData.attributeWx = value;
				break;
			default:
				roleAttributeData.attributeWl = value;
				break;
			}
		}
	}

	public static void SetSkin(Skeleton skeleton, SkeletonData skeletonData, List<string> skinList)
	{
		Skin skin = new Skin("yifu/lanbaiyifu");
		for (int i = 0; i < skinList.Count; i++)
		{
			if (skeletonData.FindSkin(skinList[i]) != null)
			{
				skin.AddSkin(skeletonData.FindSkin(skinList[i]));
			}
		}
		skeleton.SetSkin(skin);
		skeleton.SetSlotsToSetupPose();
	}

	public static int GetLoveAddByGift(List<IStealble> items, NPCData npcData)
	{
		List<int> list = Singleton<GDataManager>.Instance.m_attributeDataDic[npcData.attribute + 1].GiftAddLove.ToIntList('_');
		if (list.Count != 7)
		{
			Debug.LogError($"送礼提升好感度配置出错，境界：{npcData.attribute}");
			return 1;
		}
		List<IStealble> list2 = items.OrderByDescending((IStealble x) => x.quality).ToList();
		int num = 0;
		foreach (IStealble item in list2)
		{
			if (!npcData.IsHateItem(item))
			{
				int 等级限制 = item.GetConfData().等级限制;
				int num2 = ((等级限制 > 0) ? Singleton<GDataManager>.Instance.m_attributeDataDic[等级限制 + 1].GiftAddLoveFromAttr : 0);
				int loveAddOffset = GEtLoveAddOffset(npcData.love + num);
				int num3 = list[item.quality - 1] + num2 + loveAddOffset;
				if (npcData.IsLikeItem(item))
				{
					num3++;
				}
				num3 *= item.tempCount;
				num += Mathf.Max(num3, 0);
			}
		}
		return num;
	}

	private static int GEtLoveAddOffset(int curr)
	{
		List<List<int>> list = Singleton<GDataManager>.Instance.dicWorldTime[1].npcGiftLoveOffset.ToIntList2();
		for (int i = 0; i < list.Count; i++)
		{
			if (curr < list[i][0])
			{
				return list[i][1];
			}
		}
		return 0;
	}

	public static void SortListEquip(List<MyEuipData> listEquip)
	{
		listEquip.Sort(delegate(MyEuipData a, MyEuipData b)
		{
			int quipTypeId = a.GetQuipTypeId();
			int quipTypeId2 = b.GetQuipTypeId();
			return (quipTypeId == quipTypeId2) ? ((a.quality == b.quality) ? (a.quipId - b.quipId) : (a.quality - b.quality)) : (quipTypeId2 - quipTypeId);
		});
	}

	public static void SortListItem(List<MyItemData> myOtherItemList)
	{
		myOtherItemList.Sort(delegate(MyItemData a, MyItemData b)
		{
			GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(a.itemId);
			GItemData gItemDataById2 = Singleton<GDataManager>.Instance.GetGItemDataById(b.itemId);
			int itemStyle = (int)gItemDataById.GetItemStyle();
			int itemStyle2 = (int)gItemDataById2.GetItemStyle();
			return (itemStyle == itemStyle2) ? ((gItemDataById.sortId == gItemDataById2.sortId) ? ((gItemDataById.品质 == gItemDataById2.品质) ? (gItemDataById.id - gItemDataById2.id) : (gItemDataById.品质 - gItemDataById2.品质)) : (gItemDataById.sortId - gItemDataById2.sortId)) : (itemStyle2 - itemStyle);
		});
	}

	public static int GetAttributeOnUpEquip(NPCData npcData = null)
	{
		int num;
		if (npcData != null)
		{
			num = npcData.attribute;
		}
		else
		{
			PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
			num = playerData.attribute;
			if (playerData.m_myTfList.Contains(2003))
			{
				num++;
			}
		}
		return num;
	}

	public static int GetScrollViewIndex(int selectIndex, int maxCount)
	{
		int result = selectIndex;
		if (selectIndex == maxCount - 1)
		{
			result = ((maxCount != 0) ? (selectIndex - 1) : 0);
		}
		return result;
	}

	public static int GetUniqueID()
	{
		return BitConverter.ToInt32(Guid.NewGuid().ToByteArray(), 0);
	}

	public static string GetSliverStr(long sliver)
	{
		sb_temp.Clear();
		long num = sliver / 1000;
		long num2 = sliver % 1000;
		if (num > 0)
		{
			sb_temp.AppendFormat("{0}两", num);
		}
		if (num2 > 0)
		{
			sb_temp.AppendFormat("{0}文", num2);
		}
		return sb_temp.ToString();
	}

	public static List<Point> GetTouchRangePoints(int mapId, Point point)
	{
		if (!Singleton<GDataManager>.Instance.dicTouchRange.TryGetValue(mapId, out var value))
		{
			return new List<Point> { point };
		}
		foreach (string item in value.points.ToStringList('|'))
		{
			List<string> list = item.ToStringList(';');
			List<Point> list2 = new List<Point>();
			bool flag = false;
			foreach (string item2 in list)
			{
				Point point2 = GetPoint(item2);
				list2.Add(point2);
				if (point2 == point)
				{
					flag = true;
				}
			}
			if (flag)
			{
				return list2;
			}
		}
		return new List<Point> { point };
	}
}
