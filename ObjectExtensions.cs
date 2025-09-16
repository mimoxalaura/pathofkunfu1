using System;
using System.Collections.Generic;
using System.Reflection;
using ArrayExtensions;
using MiniExcelLibs.Attributes;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

public static class ObjectExtensions
{
	private static readonly MethodInfo CloneMethod = typeof(object).GetMethod("MemberwiseClone", BindingFlags.Instance | BindingFlags.NonPublic);

	public static bool IsDefault(this object obj, bool justExcelProperty = false)
	{
		PropertyInfo[] properties = obj.GetType().GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (justExcelProperty)
			{
				foreach (Attribute customAttribute in propertyInfo.GetCustomAttributes())
				{
					_ = customAttribute.GetType() == typeof(ExcelIgnoreAttribute);
				}
			}
			object value = propertyInfo.GetValue(obj);
			Type propertyType = propertyInfo.PropertyType;
			if (propertyType.IsValueType)
			{
				if (!value.Equals(Activator.CreateInstance(propertyType)))
				{
					return false;
				}
			}
			else if (value != null && !value.Equals(null))
			{
				return false;
			}
		}
		return true;
	}

	public static T ConvertTo<T>(this object obj)
	{
		return (T)Convert.ChangeType(obj, typeof(T));
	}

	public static T JsonToObject<T>(this string str)
	{
		return JsonConvert.DeserializeObject<T>(str);
	}

	public static string ToJsonString<T>(this T obj, Formatting format = Formatting.None)
	{
		return JsonConvert.SerializeObject(obj, format);
	}

	public static JObject ToJObject(this string str)
	{
		return JObject.Parse(str);
	}

	public static JObject ToJObject(this object obj)
	{
		return JObject.FromObject(obj);
	}

	public static JArray ToJArray(this string str)
	{
		return JArray.Parse(str);
	}

	public static JArray ToJArray(this object obj)
	{
		return JArray.FromObject(obj);
	}

	public static List<T> ToList<T>(this JArray jArray)
	{
		List<T> list;
		if (jArray != null && jArray.Count > 0)
		{
			list = new List<T>(jArray.Count);
			for (int i = 0; i < jArray.Count; i++)
			{
				list.Add(jArray[i].ToObject<T>());
			}
		}
		else
		{
			list = new List<T>();
		}
		return list;
	}

	public static List<T> ContainsList<T>(this List<T> list, List<T> list2)
	{
		List<T> result = null;
		if (list != null && list2 != null)
		{
			result = list.FindAll((T item) => list2.Contains(item));
		}
		return result;
	}

	public static object GetPropertyValue<T>(this T model, string propertyName) where T : new()
	{
		Type type = model.GetType();
		PropertyInfo property = type.GetProperty(propertyName);
		if (property == null)
		{
			Debug.LogError("反射获取属性失败，type:" + type.Name + ",field:" + propertyName);
			return null;
		}
		return property.GetValue(model, null);
	}

	public static void SetPropertyValue<T>(this T model, string propertyName, object value) where T : new()
	{
		if (model == null)
		{
			return;
		}
		PropertyInfo property = model.GetType().GetProperty(propertyName);
		if (property == null)
		{
			return;
		}
		if (property.PropertyType == typeof(int))
		{
			if (value is long)
			{
				value = int.Parse(value.ToString());
			}
			foreach (Attribute customAttribute in property.GetCustomAttributes())
			{
				if (customAttribute.GetType() == typeof(ExtraIntRangeAttribute))
				{
					ExtraIntRangeAttribute extraIntRangeAttribute = (ExtraIntRangeAttribute)customAttribute;
					value = Math.Clamp((int)value, extraIntRangeAttribute.minNum, extraIntRangeAttribute.maxNum);
				}
			}
		}
		property.SetValue(model, value);
	}

	public static bool IsPrimitive(this Type type)
	{
		if (type == typeof(string))
		{
			return true;
		}
		return type.IsValueType & type.IsPrimitive;
	}

	public static object Copy(this object originalObject)
	{
		return InternalCopy(originalObject, new Dictionary<object, object>(new ReferenceEqualityComparer()));
	}

	private static object InternalCopy(object originalObject, IDictionary<object, object> visited)
	{
		if (originalObject == null)
		{
			return null;
		}
		Type type = originalObject.GetType();
		if (type.IsPrimitive())
		{
			return originalObject;
		}
		if (visited.ContainsKey(originalObject))
		{
			return visited[originalObject];
		}
		if (typeof(Delegate).IsAssignableFrom(type))
		{
			return null;
		}
		object obj = CloneMethod.Invoke(originalObject, null);
		if (type.IsArray && !type.GetElementType().IsPrimitive())
		{
			Array clonedArray = (Array)obj;
			clonedArray.ForEach(delegate(Array array, int[] indices)
			{
				array.SetValue(InternalCopy(clonedArray.GetValue(indices), visited), indices);
			});
		}
		visited.Add(originalObject, obj);
		CopyFields(originalObject, visited, obj, type);
		RecursiveCopyBaseTypePrivateFields(originalObject, visited, obj, type);
		return obj;
	}

	private static void RecursiveCopyBaseTypePrivateFields(object originalObject, IDictionary<object, object> visited, object cloneObject, Type typeToReflect)
	{
		if (typeToReflect.BaseType != null)
		{
			RecursiveCopyBaseTypePrivateFields(originalObject, visited, cloneObject, typeToReflect.BaseType);
			CopyFields(originalObject, visited, cloneObject, typeToReflect.BaseType, BindingFlags.Instance | BindingFlags.NonPublic, (FieldInfo info) => info.IsPrivate);
		}
	}

	private static void CopyFields(object originalObject, IDictionary<object, object> visited, object cloneObject, Type typeToReflect, BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy, Func<FieldInfo, bool> filter = null)
	{
		FieldInfo[] fields = typeToReflect.GetFields(bindingFlags);
		foreach (FieldInfo fieldInfo in fields)
		{
			if ((filter == null || filter(fieldInfo)) && !fieldInfo.FieldType.IsPrimitive())
			{
				object value = InternalCopy(fieldInfo.GetValue(originalObject), visited);
				fieldInfo.SetValue(cloneObject, value);
			}
		}
	}

	public static T Copy<T>(this T original)
	{
		return (T)((object)original).Copy();
	}
}
