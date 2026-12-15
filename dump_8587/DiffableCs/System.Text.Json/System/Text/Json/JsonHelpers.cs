namespace System.Text.Json;

[Extension]
internal static class JsonHelpers
{
	private struct DateTimeParseData
	{
		public int Year; //Field offset: 0x0
		public int Month; //Field offset: 0x4
		public int Day; //Field offset: 0x8
		public bool IsCalendarDateOnly; //Field offset: 0xC
		public int Hour; //Field offset: 0x10
		public int Minute; //Field offset: 0x14
		public int Second; //Field offset: 0x18
		public int Fraction; //Field offset: 0x1C
		public int OffsetHours; //Field offset: 0x20
		public int OffsetMinutes; //Field offset: 0x24
		public byte OffsetToken; //Field offset: 0x28

		public bool OffsetNegative
		{
			 get { } //Length: 8
		}

		public bool get_OffsetNegative() { }

	}

	public static readonly Regex IntegerRegex; //Field offset: 0x0

	private static ReadOnlySpan<Int32> DaysToMonth365
	{
		private get { } //Length: 286
	}

	private static ReadOnlySpan<Int32> DaysToMonth366
	{
		private get { } //Length: 286
	}

	private static JsonHelpers() { }

	[CompilerGenerated]
	internal static bool <TryParseDateTimeOffset>g__ParseOffset|36_0(ref DateTimeParseData parseData, ReadOnlySpan<Byte> offsetData) { }

	private static Regex CreateIntegerRegex() { }

	public static Byte[] EscapeValue(ReadOnlySpan<Byte> utf8Value, int firstEscapeIndexVal, JavaScriptEncoder encoder) { }

	private static ReadOnlySpan<Int32> get_DaysToMonth365() { }

	private static ReadOnlySpan<Int32> get_DaysToMonth366() { }

	private static Byte[] GetEscapedPropertyNameSection(ReadOnlySpan<Byte> utf8Value, int firstEscapeIndexVal, JavaScriptEncoder encoder) { }

	public static Byte[] GetEscapedPropertyNameSection(ReadOnlySpan<Byte> utf8Value, JavaScriptEncoder encoder) { }

	private static Byte[] GetPropertyNameSection(ReadOnlySpan<Byte> utf8Value) { }

	[Extension]
	public static ReadOnlySpan<Byte> GetUnescapedSpan(ref Utf8JsonReader reader) { }

	[Extension]
	public static bool HasAllSet(BitArray bitArray) { }

	public static bool IsDigit(byte value) { }

	public static bool IsFinite(double value) { }

	public static bool IsFinite(float value) { }

	public static bool IsInRangeInclusive(long value, long lowerBound, long upperBound) { }

	public static bool IsInRangeInclusive(int value, int lowerBound, int upperBound) { }

	public static bool IsInRangeInclusive(uint value, uint lowerBound, uint upperBound) { }

	public static bool IsValidDateTimeOffsetParseLength(int length) { }

	public static bool IsValidUnescapedDateTimeOffsetParseLength(int length) { }

	[Extension]
	public static void ReadWithVerify(ref Utf8JsonReader reader) { }

	internal static bool RequiresSpecialNumberHandlingOnWrite(Nullable<JsonNumberHandling> handling) { }

	[Extension]
	public static void SkipWithVerify(ref Utf8JsonReader reader) { }

	[Extension]
	internal static void StableSortByKey(List<T> items, Func<T, TKey> keySelector) { }

	public static T[] TraverseGraphWithTopologicalSort(T entryNode, Func<T, ICollection`1<T>> getChildren, IEqualityComparer<T> comparer = null) { }

	[Extension]
	public static bool TryAdd(Dictionary<TKey, TValue> dictionary, TKey key, TValue value) { }

	[Extension]
	public static bool TryAdd(IDictionary<TKey, TValue> dictionary, TKey key, TValue value) { }

	[Extension]
	public static bool TryAdvanceWithOptionalReadAhead(ref Utf8JsonReader reader, bool requiresReadAhead) { }

	private static bool TryAdvanceWithReadAhead(ref Utf8JsonReader reader) { }

	private static bool TryCreateDateTime(DateTimeParseData parseData, DateTimeKind kind, out DateTime value) { }

	private static bool TryCreateDateTimeOffset(DateTime dateTime, ref DateTimeParseData parseData, out DateTimeOffset value) { }

	private static bool TryCreateDateTimeOffset(ref DateTimeParseData parseData, out DateTimeOffset value) { }

	private static bool TryCreateDateTimeOffsetInterpretingDataAsLocalTime(DateTimeParseData parseData, out DateTimeOffset value) { }

	private static bool TryGetNextTwoDigits(ReadOnlySpan<Byte> source, ref int value) { }

	[Extension]
	public static bool TryLookupUtf8Key(Dictionary<String, TValue> dictionary, ReadOnlySpan<Byte> utf8Key, out TValue result) { }

	public static bool TryParseAsISO(ReadOnlySpan<Byte> source, out DateTimeOffset value) { }

	public static bool TryParseAsISO(ReadOnlySpan<Byte> source, out DateTime value) { }

	private static bool TryParseDateTimeOffset(ReadOnlySpan<Byte> source, out DateTimeParseData parseData) { }

	[Extension]
	public static bool TrySkipPartial(ref Utf8JsonReader reader) { }

	public static string Utf8GetString(ReadOnlySpan<Byte> bytes) { }

	public static void ValidateInt32MaxArrayLength(uint length) { }

}

