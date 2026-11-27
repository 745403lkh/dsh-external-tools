using System;
using System.Collections.Generic;
using System.Text.Json;

namespace System.Web.Script.Serialization
{
    // Small compatibility shim so the existing .NET Framework code can run on .NET 8.
    public class JavaScriptSerializer
    {
        public int MaxJsonLength { get; set; } = int.MaxValue;

        public string Serialize(object value)
        {
            return JsonSerializer.Serialize(value);
        }

        public T Deserialize<T>(string input)
        {
            return JsonSerializer.Deserialize<T>(input);
        }

        public object DeserializeObject(string input)
        {
            using (JsonDocument document = JsonDocument.Parse(input))
            {
                return Convert(document.RootElement);
            }
        }

        private static object Convert(JsonElement element)
        {
            switch (element.ValueKind)
            {
                case JsonValueKind.Object:
                    Dictionary<string, object> map = new Dictionary<string, object>();
                    foreach (JsonProperty property in element.EnumerateObject())
                    {
                        map[property.Name] = Convert(property.Value);
                    }
                    return map;
                case JsonValueKind.Array:
                    List<object> list = new List<object>();
                    foreach (JsonElement item in element.EnumerateArray())
                    {
                        list.Add(Convert(item));
                    }
                    return list.ToArray();
                case JsonValueKind.String:
                    return element.GetString();
                case JsonValueKind.Number:
                    long integer;
                    if (element.TryGetInt64(out integer)) return integer;
                    return element.GetDouble();
                case JsonValueKind.True:
                    return true;
                case JsonValueKind.False:
                    return false;
                default:
                    return null;
            }
        }
    }
}
