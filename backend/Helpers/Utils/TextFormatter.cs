using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace backend_asp_template.Helpers.Utils
{
    public class TextFormatter<T>
    {
        public static string ConvertBase64(T input)
        {
            if (typeof(T) == typeof(string))
            {
                return Convert.ToBase64String(Encoding.UTF8.GetBytes(input as string ?? ""));
            }
            string jsonString = JsonSerializer.Serialize(input, new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.Preserve
            });
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(jsonString));
        }
    }
}