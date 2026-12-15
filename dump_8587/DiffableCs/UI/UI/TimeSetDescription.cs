namespace UI;

public static class TimeSetDescription
{
	internal enum TimeFormat : int
	{
		Static = 0,
		Dynamic = 1,
		HHmm = 2,
		Static_Xd_Xh = 3,
		Extra_Static_Xd_Xh = 4,
		RawSeconds = 5,
	}

	private const char _dynamicTimerSeparator = '\u3A'; //Field offset: 0x0
	internal static ITimeAbbreviations _timeAbbreviations; //Field offset: 0x0
	private static Char[] _buffer; //Field offset: 0x8
	private static int _length; //Field offset: 0x10

	private static TimeSetDescription() { }

	private static void Append(int value, int minDigits = 1) { }

	private static void Append(string value) { }

	private static void Append(char value) { }

	private static ReadOnlySpan<Char> BuildFromSpan(TimeSpan span, TimeFormat format) { }

	private static ReadOnlySpan<Char> BuildFromSpanDynamicFormat(TimeSpan span, int minutes, int seconds) { }

	private static ReadOnlySpan<Char> BuildFromSpanExtraStaticXdXhFormat(int days, int hours, int minutes) { }

	private static ReadOnlySpan<Char> BuildFromSpanHHmmFormat(int hours, int minutes) { }

	private static ReadOnlySpan<Char> BuildFromSpanRawSecondFormat(TimeSpan span) { }

	private static ReadOnlySpan<Char> BuildFromSpanStaticFormat(int days, int hours, int minutes, int seconds) { }

	private static ReadOnlySpan<Char> BuildFromSpanStaticXdXhFormat(int days, int hours, int minutes) { }

	private static long CeilMsToHourBoundary(long ms) { }

	private static void EnsureCapacity(int additionalLength) { }

	private static ReadOnlySpan<Char> GetChars() { }

	public static ReadOnlySpan<Char> GetTimerChars(long timeInMilliseconds, TimeFormat format) { }

	public static ReadOnlySpan<Char> GetTimerChars(TimeSpan timeSpan, TimeFormat format) { }

	public static string GetTimerText(double timeInMilliseconds, TimeFormat format) { }

	public static string GetTimerText(long timeInMilliseconds, TimeFormat format) { }

	public static string GetTimerText(TimeSpan timeSpan, TimeFormat format) { }

	public static string GetTimerTextCeiledToHours(long ms) { }

	public static TimeSpan GetTimeSpanWithShift(long ms) { }

}

