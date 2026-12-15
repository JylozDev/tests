namespace UnityEngine.AdaptivePerformance;

internal static class APLog
{
	public static bool enabled; //Field offset: 0x0
	public static readonly StringBuilder s_LogBuilder; //Field offset: 0x8
	private static readonly string s_AdaptivePerformancePrefix; //Field offset: 0x10

	private static APLog() { }

	public static void Debug(string format, Object[] args) { }

	public static void LogMessage(string format, Object[] args) { }

	public static bool ShouldLog() { }

}

