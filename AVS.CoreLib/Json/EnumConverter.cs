using AVS.CoreLib.Attributes;
using AVS.CoreLib.Utilities;
using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AVS.CoreLib.Json
{
    /// <summary>
    /// Enum converter based on <see cref="EnumMapper"/> and <see cref="MapAttribute"/>
    /// </summary>
    public sealed class EnumConverter<T> : JsonConverter<T>
        where T : struct, Enum
    {
        public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.String)
            {
                var str = reader.GetString();

                if (string.IsNullOrEmpty(str))
                    return default;

                if (EnumMapper.TryParse<T>(str, out var enumValue))
                    return enumValue;

                throw new JsonException($"Unable to parse '{str}' as {typeToConvert.Name}.");
            }
            else if (reader.TokenType == JsonTokenType.Number)
            {
                var intValue = reader.GetInt32();

                if (Enum.IsDefined(typeToConvert, intValue))
                    return (T)Enum.ToObject(typeToConvert, intValue);

                if (EnumMapper.TryParse<T>(intValue.ToString(), out var enumValue))
                    return enumValue;

                throw new JsonException($"{typeToConvert.Name} does not have a defined value for {intValue}.");
            }

            throw new JsonException($"Expected TokenType String or Number, but got {reader.TokenType}.");
        }

        public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString());
        }
    }
}
