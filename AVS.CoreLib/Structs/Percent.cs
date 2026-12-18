using System;
using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using AVS.CoreLib.Extensions;
using AVS.CoreLib.Guards;

namespace AVS.CoreLib.Structs;

/// <summary>
/// Represents a percentage value stored as pct (fraction) value, i.e. 0.25 pct is 25%
/// Helps to eliminate ambiguity btw fraction and the whole value
/// </summary>
[JsonConverter(typeof(PercentJsonConverter))]
[DebuggerDisplay("{ToString()}")]
public struct Percent : IComparable<decimal>, IComparable<Percent>, IFormattable
{
    private decimal _value; // stored as 0.2525218 internally

    /// <summary>
    /// Rounded fraction value e.g. 0.2525218 (stored internally) => 0.2525
    /// </summary>
    public decimal Value
    {
        get => _value.Round();
        set => _value = value;
    }

    /// <summary>
    /// returns rounded % value e.g. 0.2525218 => 25.25%
    /// </summary>
    public decimal AsWhole(int decimals = 2) => (_value * 100).Round(decimals);
    /// <summary>
    /// returns rounded fraction value e.g. 0.2525218 (stored internally) => 0.2525
    /// </summary>
    public decimal AsFraction() => Value;
    /// <summary>
    /// returns an exact fraction value e.g. 0.2525218 (stored internally) => 0.2525218
    /// </summary>
    public decimal GetExactValue() => _value;

    /// <summary>
    /// initializes a new instance of the <see cref="Percent"/> struct with the specified fraction value.
    /// e.g. 0.2525 => new Percent(0.2525) which is 25.25%
    /// </summary>
    public Percent(decimal fractionValue)
    {
        _value = fractionValue;
    }


    /// <summary>
    /// implicit conversion from fraction decimal to Percent e.g. 0.2525 => new Percent(0.2525) which is 25.25%
    /// </summary>
    public static implicit operator Percent(decimal fractionValue)
    {
        Guard.MustBe.Fraction(fractionValue);
        return new Percent(fractionValue);
    }

    public static implicit operator Percent(int percentage)
    {
        return new Percent(percentage / 100m);
    }

    public static implicit operator decimal(Percent number) => number._value;

    public bool IsEqual(decimal value, decimal tolerance) => _value.IsEqual(value, tolerance);

    public Percent Round(int? roundDecimals = null, int extraPrecision = 0, int minPrecision = 0) => new(_value.Round(roundDecimals, extraPrecision, minPrecision));
    public Percent RoundUp(int roundDecimals, decimal step = 1) => new(_value.RoundUp(roundDecimals, step));

    public Percent Pow(double pow) => new(_value.Pow(pow));

    public decimal Sqrt() => _value.Sqrt();

    public Percent Abs() => new(_value.Abs());

    public override int GetHashCode() => _value.GetHashCode();

    public override string ToString() => $"{Value:P2}";
    public string ToStringPercentValue() => $"{Value:P2}";
    public string ToStringFractionValue() => Value.ToString(CultureInfo.InvariantCulture);
    public string ToStringExactValue() => _value.ToString(CultureInfo.InvariantCulture);

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        return Value.ToString(format ?? "P2", formatProvider);
    }

    public string ToString(string format) => $"{Value.ToString(format)}";

    public string ToStringExactValue(string format) => $"{_value.ToString(format)}";

    public static Percent operator *(Percent a, Percent b) => new(a._value * b._value);
    public static Percent operator *(Percent a, decimal b) => new(a._value * b);
    public static Percent operator *(Percent a, int b) => new(a._value * b);
    public static decimal operator *(decimal a, Percent b) => a * b._value;
    public static decimal operator *(int a, Percent b) => a * b._value;

    public static decimal operator /(Percent a, Percent b) => a._value / b._value;
    public static Percent operator /(Percent a, decimal b) => new(a._value / b);
    public static Percent operator /(Percent a, int b) => new(a._value / b);
    public static decimal operator /(decimal a, Percent b) => a / b._value;
    public static decimal operator /(int a, Percent b) => a / b._value;

    public static Percent operator +(Percent a, Percent b) => new(a._value + b._value);
    public static Percent operator +(Percent a, decimal b) => new(a._value + b);
    public static Percent operator +(Percent a, int b) => new(a._value + b);
    public static decimal operator +(decimal a, Percent b) => a + b._value;
    public static decimal operator +(int a, Percent b) => a + b._value;

    public static Percent operator -(Percent a, Percent b) => new(a._value - b._value);
    public static Percent operator -(Percent a, decimal b) => new(a._value - b);
    public static Percent operator -(Percent a, int b) => new(a._value - b);
    public static decimal operator -(decimal a, Percent b) => a - b._value;
    public static decimal operator -(int a, Percent b) => a - b._value;

    public static bool operator >(Percent a, decimal b) => a._value > b;
    public static bool operator <(Percent a, decimal b) => a._value < b;
    public static bool operator >=(Percent a, decimal b) => a._value >= b;
    public static bool operator <=(Percent a, decimal b) => a._value <= b;
    public static bool operator >(Percent a, int b) => a > b / 100m;
    public static bool operator <(Percent a, int b) => a._value < b / 100m;
    public static bool operator >=(Percent a, int b) => a._value >= b / 100m;
    public static bool operator <=(Percent a, int b) => a._value <= b / 100m;

    public decimal SafeDivide(decimal divider) => _value.SafeDivide(divider);
    public Percent SafeDivide(Percent divider) => new(_value.SafeDivide(divider._value));

    public int CompareTo(decimal other)
    {
        return _value.CompareTo(other);
    }

    public int CompareTo(Percent other)
    {
        return _value.CompareTo(other._value);
    }

    [Obsolete("Use FromPercent instead. FromPct is ambiguous and can be confusing.")]
    public static Percent FromPct(decimal value)
    {
        return new Percent(value / 100m);
    }

    public static Percent FromPercent(decimal percentValue)
    {
        return new Percent(percentValue / 100m);
    }

    public static Percent FromFraction(decimal fractionValue)
    {
        return new Percent(fractionValue);
    }

    /// <summary>
    /// Computes change percentage value 
    /// <code>
    ///  Percent.FromDiff(100m, 105m) => 0.05m // +5%
    ///  Percent.FromDiff(100m, 95m) => -0.05m // -5%
    /// </code>
    /// 
    /// </summary>
    public static Percent FromChange(decimal from, decimal to)
    {
        return new((to - from) / from);
    }
}

public class PercentJsonConverter : JsonConverter<Percent>
{
    public override Percent Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String)
        {
            var str = reader.GetString() ?? string.Empty;

            // 1% means 1% so its fraction representation will be 0.01m
            if (str.EndsWith("%") && decimal.TryParse(str.TrimEnd('%'), out var value))
                return new Percent(value / 100);

            // otherwise treat as a normal fraction representation where 1 => 100% 
            return new Percent(decimal.Parse(str));
        }
        else if (reader.TokenType == JsonTokenType.Null)
            return new Percent();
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
                   return new Percent(pct);
                }
            }

        }

        return new Percent(reader.GetDecimal());
    }

    public override void Write(Utf8JsonWriter writer, Percent number, JsonSerializerOptions options)
    {
        writer.WriteNumberValue(number.Value);
    }
}

public static class DecimalPctExtensions
{
    public static Percent Percent(this decimal value, bool isFraction = true)
    {
        return isFraction ? new Percent(value) : new Percent(value / 100);
    }

    public static Percent Percent(this int percentage) => new Percent(percentage / 100m);
}
