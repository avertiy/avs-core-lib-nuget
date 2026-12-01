using System;
using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;
using AVS.CoreLib.Extensions;

namespace AVS.CoreLib.Structs;

/// <summary>
/// Ratio is wraper over decimal value it's just to indicate semantic that this decimal value represents ratio
/// </summary>
[JsonConverter(typeof(RatioJsonConverter))]
[DebuggerDisplay("{ToString()}")]
public struct Ratio : IComparable<decimal>, IComparable<Ratio>, IFormattable
{
    private decimal _value; // stored decimal e.g. ratio -0.004

    /// <summary>
    /// Rounded fraction value e.g. 0.2525218 (stored internally) => 0.2525
    /// </summary>
    public decimal Value
    {
        get => _value;
        set => _value = value;
    }

    /// <summary>
    /// initializes a new instance of the <see cref="Percent"/> struct with the specified fraction value.
    /// e.g. 0.2525 => new Percent(0.2525) which is 25.25%
    /// </summary>
    public Ratio(decimal ratio)
    {
        _value = ratio;
    }


    /// <summary>
    /// implicit conversion from fraction decimal to Percent e.g. 0.2525 => new Percent(0.2525) which is 25.25%
    /// </summary>
    public static implicit operator Ratio(decimal ratio)
    {
        return new Ratio(ratio);
    }
  
    public static implicit operator decimal(Ratio ratio) => ratio._value;

    public bool IsEqual(decimal value, decimal tolerance) => _value.IsEqual(value, tolerance);

    public Ratio Abs() => new(_value.Abs());

    public override int GetHashCode() => _value.GetHashCode();
    public override string ToString() => $"{Value}";

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        return Value.ToString(format, formatProvider);
    }

    public string ToString(string format) => $"{Value.ToString(format)}";

    public static Ratio operator *(Ratio a, Ratio b) => new(a._value * b._value);

    public static decimal operator *(Ratio a, decimal b) => a._value * b;
    public static decimal operator *(Ratio a, int b) => a._value * b;
    public static decimal operator *(decimal a, Ratio b) => a * b._value;
    public static decimal operator *(int a, Ratio b) => a * b._value;

    public static decimal operator /(Ratio a, Ratio b) => a._value / b._value;
    public static decimal operator /(Ratio a, decimal b) => a._value / b;
    public static decimal operator /(Ratio a, int b) => a._value / b;
    public static decimal operator /(decimal a, Ratio b) => a / b._value;
    public static decimal operator /(int a, Ratio b) => a / b._value;

    public static Ratio operator +(Ratio a, Ratio b) => new(a._value + b._value);
    public static Ratio operator +(Ratio a, decimal b) => new(a._value + b);
    public static Ratio operator +(Ratio a, int b) => new(a._value + b);
    public static decimal operator +(decimal a, Ratio b) => a + b._value;
    public static decimal operator +(int a, Ratio b) => a + b._value;

    public static Ratio operator -(Ratio a, Ratio b) => new(a._value - b._value);
    public static Ratio operator -(Ratio a, decimal b) => new(a._value - b);
    public static Ratio operator -(Ratio a, int b) => new(a._value - b);
    public static decimal operator -(decimal a, Ratio b) => a - b._value;
    public static decimal operator -(int a, Ratio b) => a - b._value;

    public static bool operator >(Ratio a, decimal b) => a._value > b;
    public static bool operator <(Ratio a, decimal b) => a._value < b;
    public static bool operator >=(Ratio a, decimal b) => a._value >= b;
    public static bool operator <=(Ratio a, decimal b) => a._value <= b;
    public static bool operator >(Ratio a, int b) => a > b / 100m;
    public static bool operator <(Ratio a, int b) => a._value < b / 100m;
    public static bool operator >=(Ratio a, int b) => a._value >= b / 100m;
    public static bool operator <=(Ratio a, int b) => a._value <= b / 100m;

    public decimal SafeDivide(decimal divider) => _value.SafeDivide(divider);
    public Ratio SafeDivide(Ratio divider) => new(_value.SafeDivide(divider._value));

    public int CompareTo(decimal other)
    {
        return _value.CompareTo(other);
    }

    public int CompareTo(Ratio other)
    {
        return _value.CompareTo(other._value);
    }
}

public class RatioJsonConverter : JsonConverter<Ratio>
{
    public override Ratio Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String)
        {
            var str = reader.GetString() ?? string.Empty;

            if (decimal.TryParse(str, out var d))
                return new Ratio(d);

            throw new JsonException($"Unable to deserialize `{str}` as Ratio");
        }
        else if (reader.TokenType == JsonTokenType.StartObject)
        {
            while (reader.Read())
            {
                if (reader.TokenType == JsonTokenType.EndObject)
                {
                    break;
                }

                // Get the property name and read its value
                var propertyName = reader.GetString();
                reader.Read();

                // Example assignment
                if (propertyName == "value")
                {
                    var pct = reader.GetDecimal();
                    return new Ratio(pct);
                }
            }

        }

        return new Ratio(reader.GetDecimal());
    }

    public override void Write(Utf8JsonWriter writer, Ratio number, JsonSerializerOptions options)
    {
        writer.WriteNumberValue(number.Value);
    }
}
