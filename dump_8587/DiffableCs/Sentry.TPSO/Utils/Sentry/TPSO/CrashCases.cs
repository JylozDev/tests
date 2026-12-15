namespace Utils.Sentry.TPSO;

public static class CrashCases
{
	internal static class SerilogFormat
	{
		public const string SENTRY_SPECIAL_CRASH_TRACKER = "{Message:lj}{NewLine}Context: {context}{NewLine}[{Timestamp:HH:mm:ss.fff}] Frame: {frame_count}{NewLine}{Exception}"; //Field offset: 0x0

	}

	public const char LogSeparator = '\u1F'; //Field offset: 0x0

}

