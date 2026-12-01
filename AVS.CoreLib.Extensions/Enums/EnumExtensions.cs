using System;
using System.ComponentModel;

namespace AVS.CoreLib.Extensions.Enums;

/// <summary>
/// Provides useful extensions for Enum types
/// </summary>
public static class EnumExtensions
{
    /// <summary>
    /// Converts integer value to <typeparamref name="T"/> enum value 
    /// </summary>
    public static T ToEnumValue<T>(this int value) where T : struct, Enum => (T)(object)value;

    /// <summary>
    /// Converts enum value to integer value
    /// </summary>
    public static int ToIntValue<T>(this T value) where T : struct, Enum => (int)(object)value;

    /// <summary>
    /// Retrieves the description associated with enum value, if defined; otherwise, returns the default value.ToString()
    /// name as a string.
    /// </summary>
    public static object GetDescription(this Enum value)
    {
        var fieldName = value.ToString();
        var field = value.GetType().GetField(fieldName);

        if (field != null && Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute)) is DescriptionAttribute attribute)
            return attribute.Description;

        return value;
    }
    /// <summary>
    /// Check whether given enum value is dummy (None/Undefined/Default/Unknown) or undefined <see cref="Enum.IsDefined"/> 
    /// </summary>
    /// <returns>true if (int) value == 0 AND value is dummy/undefined</returns>
    public static bool IsNoneOrUndefined<T>(this T value) where T : struct, Enum
    {
        var intVal = value.ToIntValue();

        if (intVal == 0)
        {
            var str = value.ToString();
            
            if (str.Either(StringComparison.OrdinalIgnoreCase, "None", "Undefined", "Default", "Unknown"))
                return true;

            if (!Enum.IsDefined(value))
                return true;
        }
        
        return false;
    }

    /// <summary>
    /// Map enum value to string matching given key/val combinations 
    /// </summary>
    public static string Map<T>(this T value, string key1, T val1, string key2, T val2, string? key3 = null, T val3 = default) where T : struct, Enum
    {
        if (value.Equals(val1))
            return key1;

        if (value.Equals(val2))
            return key2;

        if (key3 != null && value.Equals(val3))
            return key3;

        throw new ArgumentOutOfRangeException($"Enum {value} value does not match given key/value mappings");
    }
}
