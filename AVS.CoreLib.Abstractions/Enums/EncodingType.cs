using System;

namespace AVS.CoreLib.Abstractions.Enums;

[Obsolete("Use DigestFormat enum")]
public enum EncodingType
{
    Base64 = 0,
    Hex = 1,
}

/// <summary>
/// Instructs how to convert signature bytes array into string
/// </summary>
public enum DigestFormat
{
    Base64 = 0,
    Hex = 1,
}