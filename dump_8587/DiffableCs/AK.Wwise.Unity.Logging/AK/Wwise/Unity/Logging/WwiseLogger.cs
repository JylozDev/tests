namespace AK.Wwise.Unity.Logging;

public static class WwiseLogger
{
	private const string WwiseUnityMessagePrefix = "WwiseUnity: "; //Field offset: 0x0
	private const string DeprecationNotice = "This functionality is deprecated and will be removed in a future major release."; //Field offset: 0x0
	private static LogLevel s_logLevel; //Field offset: 0x0

	private static WwiseLogger() { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
	public static void Error(string message) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
	[Obsolete("This functionality is deprecated and will be removed in a future major release. Use LogFormat(LogLevel.Error, format, args) instead.")]
	public static void ErrorFormat(string format, Object[] args) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
	public static void Log(string message) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
	public static void Log(LogLevel logLevel, string message) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
	public static void LogFormat(LogLevel logLevel, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
	public static void LogFormat(LogLevel logLevel, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
	public static void LogFormat(LogLevel logLevel, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
	public static void LogFormat(LogLevel logLevel, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
	public static void LogFormat(LogLevel logLevel, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
	public static void LogFormat(LogLevel logLevel, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
	public static void LogFormat(LogLevel logLevel, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
	public static void LogFormat(LogLevel logLevel, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
	public static void LogFormat(LogLevel logLevel, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
	public static void LogFormat(LogLevel logLevel, string format, T1 arg1, T2 arg2, T3 arg3) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
	public static void LogFormat(LogLevel logLevel, string format, T1 arg1) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
	public static void LogFormat(LogLevel logLevel, string format, Object[] args) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
	[Obsolete("This functionality is deprecated and will be removed in a future major release. Use LogFormat(LogLevel.Log, format, args) instead.")]
	public static void LogFormat(string format, Object[] args) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
	public static void LogFormat(LogLevel logLevel, string format, T1 arg1, T2 arg2) { }

	private static void LogToUnity(LogLevel logLevel, string format, Object[] args) { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::AfterAssembliesLoaded (2))]
	public static void RefreshLogLevel() { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
	public static void Verbose(string message) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
	[Obsolete("This functionality is deprecated and will be removed in a future major release. Use LogFormat(LogLevel.Log, LogLevel.Verbose, format, args) instead.")]
	public static void VerboseFormat(string format, Object[] args) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
	public static void VeryVerbose(string message) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
	[Obsolete("This functionality is deprecated and will be removed in a future major release. Use LogFormat(LogLevel.Log, LogLevel.VeryVerbose, format, args) instead.")]
	public static void VeryVerboseFormat(string format, Object[] args) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
	public static void Warning(string message) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
	[Obsolete("This functionality is deprecated and will be removed in a future major release. Use LogFormat(LogLevel.Warning, format, args) instead.")]
	public static void WarningFormat(string format, Object[] args) { }

}

