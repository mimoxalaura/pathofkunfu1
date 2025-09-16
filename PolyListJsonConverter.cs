using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public class PolyListJsonConverter<T> : JsonConverter
{
	public override bool CanConvert(Type objectType)
	{
		return true;
	}

	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		JObject jObject = JObject.Load(reader);
		List<T> list = new List<T>();
		int num = 0;
		foreach (JProperty item in jObject.Properties())
		{
			Type type = Type.GetType(item.Name.Replace($"_indexOf{num}", string.Empty));
			try
			{
				object obj = item.Value.ToObject(type);
				list.Add((T)obj);
			}
			catch
			{
			}
			finally
			{
				num++;
			}
		}
		return list;
	}

	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
		List<T> obj = (List<T>)value;
		JObject jObject = new JObject();
		int num = 0;
		foreach (T item in obj)
		{
			jObject.Add(item.GetType().FullName + $"_indexOf{num}", JToken.FromObject(item));
			num++;
		}
		jObject.Properties();
		serializer.Serialize(writer, jObject);
	}
}
