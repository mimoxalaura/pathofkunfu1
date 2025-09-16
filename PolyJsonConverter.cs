using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public class PolyJsonConverter : JsonConverter
{
	public override bool CanConvert(Type objectType)
	{
		return true;
	}

	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		using (IEnumerator<JProperty> enumerator = JObject.Load(reader).Properties().GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				JProperty current = enumerator.Current;
				Type type = Type.GetType(current.Name);
				return current.Value.ToObject(type);
			}
		}
		return null;
	}

	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
		JObject jObject = new JObject();
		jObject.Add(value.GetType().FullName, JToken.FromObject(value));
		serializer.Serialize(writer, jObject);
	}
}
