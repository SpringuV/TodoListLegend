using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;

namespace Core.Extensions
{
    public static class JsonExtensions
    {
        private static readonly JsonSerializerOptions __Options = new JsonSerializerOptions
        {
            // PropertyNameCaseInsensitive = true allows the deserializer to match JSON properties to C# properties regardless of their case.
            PropertyNameCaseInsensitive = true
        };

        // FromJson is an extension method for the string class that deserializes a JSON string into an object of type T.
        // It uses the JsonSerializer.Deserialize method from the System.Text.Json namespace,
        // passing in the JSON string and the options defined above.
        public static T? FromJson<T>(this string json) => JsonSerializer.Deserialize<T>(json, __Options);
        public static string ToJson<T>(this T obj) => JsonSerializer.Serialize<T>(obj, __Options);
    }
   
}
