using System;
using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using AVS.CoreLib.Extensions;
// ReSharper disable ArrangeMethodOrOperatorBody
namespace AVS.CoreLib.Structs;

/// <summary>
/// Represents a decimal wrapper
/// Allows to deal with a rounded decimal value, at the same time preserving an exact value for calculations
/// </summary>
[DebuggerDisplay("DecNumber {Value} (raw value:{GetRawValue()})")]
[JsonConverter(typeof(DecNumberJsonConverter))]
public struct DecNumber : IComparable<decimal>, IComparable<DecNumber>, IFormattable
{
    private decimal _value;

    public DecNumber(decimal value)
    {
        _value = value;
    }

    public decimal Value
    {
        get => _value.Round(extraPrecision: 1);
        set => _value = value;
    }

    public decimal GetRawValue() => _value;

    public static implicit operator decimal(DecNumber number) => number._value;
    public static implicit operator DecNumber(decimal value) => new(value);

    public bool IsEqual(decimal value, decimal tolerance) => _value.IsEqual(value, tolerance);

    public decimal Round(int? roundDecimals = null, int extraPrecision= 0, int minPrecision = 0) => _value.Round(roundDecimals, extraPrecision, minPrecision);

    public decimal Percentage(decimal mean) => _value.Percentage(mean);

    /// <summary>
    /// Adjusts the value by the specified percentage (whole) representation
    /// <code>
    /// price = 100;
    /// price.ApplyPercent(+5.Percent());   // 105
    /// price.ApplyPercent(-5.Percent());   // 95
    /// </code>
    /// </summary>
    public decimal ApplyPercent(decimal percent, int? roundDecimals = null)
    {
        return (_value * (1 + percent / 100m)).Round(roundDecimals);
    }

    public decimal Pow(double pow) => _value.Pow(pow);

    public decimal Sqrt() => _value.Sqrt();

    public decimal Abs() => _value.Abs();

    public override int GetHashCode() => _value.GetHashCode();

    public override string ToString() => Value.ToString(CultureInfo.InvariantCulture);

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        return Value.ToString(format ?? "G29", formatProvider);
    }

    public string ToString(string format) => Value.ToString(format);

    public string ToStringExactValue(string format) => _value.ToString(format);

    public static DecNumber operator *(DecNumber a, DecNumber b) => new(a._value * b._value);
    public static DecNumber operator *(DecNumber a, decimal b) => new(a._value * b);
    public static DecNumber operator *(DecNumber a, int b) => new(a._value / b);
    public static decimal operator *(decimal a, DecNumber b) => a * b._value;

    public static DecNumber operator /(DecNumber a, DecNumber b) => new(a._value / b._value);
    public static DecNumber operator / (DecNumber a, decimal b) => new(a._value / b);
    public static DecNumber operator / (DecNumber a, int b) => new(a._value / b);
    public static decimal operator / (decimal a, DecNumber b) => a / b._value;

    public static DecNumber operator + (DecNumber a, DecNumber b) => new(a._value + b._value);
    public static DecNumber operator +(DecNumber a, decimal b) => new(a._value + b);
    public static decimal operator +(decimal a, DecNumber b) => a + b._value;

    public static DecNumber operator -(DecNumber a, DecNumber b) => new(a._value - b._value);
    public static DecNumber operator -(DecNumber a, decimal b) => new(a._value - b);
    public static decimal operator -(decimal a, DecNumber b) => a - b._value;

    public decimal SafeDivide(decimal divider) => _value.SafeDivide(divider);
    public DecNumber SafeDivide(DecNumber divider) => new(_value.SafeDivide(divider._value));

    public int CompareTo(decimal other)
    {
        return _value.CompareTo(other);
    }

    public int CompareTo(DecNumber other)
    {
        return _value.CompareTo(other._value);
    }
}

public class DecNumberJsonConverter : JsonConverter<DecNumber>
{
    public override DecNumber Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String)
        {
            var str = reader.GetString();

            if (string.IsNullOrEmpty(str))
                return 0;

            return new Money(decimal.Parse(str!, NumberStyles.Number | NumberStyles.AllowExponent));
        }

        return new Money(reader.GetDecimal());
    }

    public override void Write(Utf8JsonWriter writer, DecNumber number, JsonSerializerOptions options)
    {
        writer.WriteNumberValue(number.Value);
    }
}
