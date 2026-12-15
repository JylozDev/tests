namespace System.Text.Json;

internal static class JsonConstants
{
	public const string DoubleFormatString = "G17"; //Field offset: 0x0
	public const int MaxUnescapedTokenSize = 166666666; //Field offset: 0x0
	public const int MaxCharacterTokenSize = 166666666; //Field offset: 0x0
	public const int MaximumFormatBooleanLength = 5; //Field offset: 0x0
	public const int MaximumFormatInt64Length = 20; //Field offset: 0x0
	public const int MaximumFormatUInt64Length = 20; //Field offset: 0x0
	public const int MaximumFormatDoubleLength = 128; //Field offset: 0x0
	public const int MaximumFormatSingleLength = 128; //Field offset: 0x0
	public const int MaximumFormatDecimalLength = 31; //Field offset: 0x0
	public const int MaximumFormatGuidLength = 36; //Field offset: 0x0
	public const int MaximumEscapedGuidLength = 216; //Field offset: 0x0
	public const int MaximumFormatDateTimeLength = 27; //Field offset: 0x0
	public const int MaximumFormatDateTimeOffsetLength = 33; //Field offset: 0x0
	public const int MaxDateTimeUtcOffsetHours = 14; //Field offset: 0x0
	public const int DateTimeNumFractionDigits = 7; //Field offset: 0x0
	public const int MaxDateTimeFraction = 9999999; //Field offset: 0x0
	public const int DateTimeParseNumFractionDigits = 16; //Field offset: 0x0
	public const int MaximumDateTimeOffsetParseLength = 42; //Field offset: 0x0
	public const int MinimumDateTimeParseLength = 10; //Field offset: 0x0
	public const int MaximumEscapedDateTimeOffsetParseLength = 252; //Field offset: 0x0
	public const int MaximumLiteralLength = 5; //Field offset: 0x0
	public const char HighSurrogateStart = '\uD800'; //Field offset: 0x0
	public const char HighSurrogateEnd = '\uDBFF'; //Field offset: 0x0
	public const char LowSurrogateStart = '\uDC00'; //Field offset: 0x0
	public const char LowSurrogateEnd = '\uDFFF'; //Field offset: 0x0
	public const int UnicodePlane01StartValue = 65536; //Field offset: 0x0
	public const int HighSurrogateStartValue = 55296; //Field offset: 0x0
	public const int HighSurrogateEndValue = 56319; //Field offset: 0x0
	public const int LowSurrogateStartValue = 56320; //Field offset: 0x0
	public const int LowSurrogateEndValue = 57343; //Field offset: 0x0
	public const int MaxEscapedTokenSize = 1000000000; //Field offset: 0x0
	public const int BitShiftBy10 = 1024; //Field offset: 0x0
	public const int MaxUtf16RawValueLength = 715827882; //Field offset: 0x0
	public const int MaxExpansionFactorWhileTranscoding = 3; //Field offset: 0x0
	public const string SingleFormatString = "G9"; //Field offset: 0x0
	public const int StackallocByteThreshold = 256; //Field offset: 0x0
	public const int StackallocCharThreshold = 128; //Field offset: 0x0
	public const byte OpenBrace = 123; //Field offset: 0x0
	public const byte CloseBrace = 125; //Field offset: 0x0
	public const byte OpenBracket = 91; //Field offset: 0x0
	public const byte CloseBracket = 93; //Field offset: 0x0
	public const byte Space = 32; //Field offset: 0x0
	public const byte CarriageReturn = 13; //Field offset: 0x0
	public const byte LineFeed = 10; //Field offset: 0x0
	public const byte Tab = 9; //Field offset: 0x0
	public const byte ListSeparator = 44; //Field offset: 0x0
	public const byte KeyValueSeparator = 58; //Field offset: 0x0
	public const byte Quote = 34; //Field offset: 0x0
	public const byte BackSlash = 92; //Field offset: 0x0
	public const byte Slash = 47; //Field offset: 0x0
	public const byte BackSpace = 8; //Field offset: 0x0
	public const byte FormFeed = 12; //Field offset: 0x0
	public const byte Asterisk = 42; //Field offset: 0x0
	public const byte Colon = 58; //Field offset: 0x0
	public const byte Period = 46; //Field offset: 0x0
	public const byte Plus = 43; //Field offset: 0x0
	public const byte Hyphen = 45; //Field offset: 0x0
	public const byte UtcOffsetToken = 90; //Field offset: 0x0
	public const byte TimePrefix = 84; //Field offset: 0x0
	public const byte StartingByteOfNonStandardSeparator = 226; //Field offset: 0x0
	public const int SpacesPerIndent = 2; //Field offset: 0x0
	public const int RemoveFlagsBitMask = 2147483647; //Field offset: 0x0
	public const int MaxExpansionFactorWhileEscaping = 6; //Field offset: 0x0
	public const long ArrayPoolMaxSizeBeforeUsingNormalAlloc = 1048576; //Field offset: 0x0
	public const int UnboxedParameterCountThreshold = 4; //Field offset: 0x0

	public static ReadOnlySpan<Byte> Delimiters
	{
		 get { } //Length: 76
	}

	public static ReadOnlySpan<Byte> EscapableChars
	{
		 get { } //Length: 76
	}

	public static ReadOnlySpan<Byte> FalseValue
	{
		 get { } //Length: 76
	}

	public static ReadOnlySpan<Byte> NaNValue
	{
		 get { } //Length: 76
	}

	public static ReadOnlySpan<Byte> NegativeInfinityValue
	{
		 get { } //Length: 76
	}

	public static ReadOnlySpan<Byte> NullValue
	{
		 get { } //Length: 76
	}

	public static ReadOnlySpan<Byte> PositiveInfinityValue
	{
		 get { } //Length: 76
	}

	public static ReadOnlySpan<Byte> TrueValue
	{
		 get { } //Length: 76
	}

	public static ReadOnlySpan<Byte> Utf8Bom
	{
		 get { } //Length: 76
	}

	public static ReadOnlySpan<Byte> get_Delimiters() { }

	public static ReadOnlySpan<Byte> get_EscapableChars() { }

	public static ReadOnlySpan<Byte> get_FalseValue() { }

	public static ReadOnlySpan<Byte> get_NaNValue() { }

	public static ReadOnlySpan<Byte> get_NegativeInfinityValue() { }

	public static ReadOnlySpan<Byte> get_NullValue() { }

	public static ReadOnlySpan<Byte> get_PositiveInfinityValue() { }

	public static ReadOnlySpan<Byte> get_TrueValue() { }

	public static ReadOnlySpan<Byte> get_Utf8Bom() { }

}

