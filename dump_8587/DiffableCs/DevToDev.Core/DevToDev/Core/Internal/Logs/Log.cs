namespace DevToDev.Core.Internal.Logs;

internal static class Log
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass24_0
	{
		private struct <<WriteToFile>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass24_0 <>4__this; //Field offset: 0x20
			private StreamWriter <streamWriter>5__2; //Field offset: 0x28
			private TaskAwaiter <>u__1; //Field offset: 0x30

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public string message; //Field offset: 0x10

		public <>c__DisplayClass24_0() { }

		[AsyncStateMachine(typeof(<<WriteToFile>b__0>d))]
		internal Task <WriteToFile>b__0() { }

	}

	private const string LOG_FILE_NAME = "devtodev.log"; //Field offset: 0x0
	private static ELogLevel currentLogLevel; //Field offset: 0x0
	public static ELogLevel StackTraceLevel; //Field offset: 0x4
	public static bool LogToFileEnabled; //Field offset: 0x8
	public static ILogStreamer LogStreamer; //Field offset: 0x10
	public static LogMessageHandler LogMessageEventHandler; //Field offset: 0x18
	private static readonly ITaskQueue FileWriteQueue; //Field offset: 0x20
	public static bool ManualTestLogs; //Field offset: 0x28

	public static ELogLevel LogLevel
	{
		 get { } //Length: 77
		 set { } //Length: 86
	}

	private static Log() { }

	public static void Debug(object sender, string message) { }

	public static void Debug(object sender, Exception exception) { }

	[Conditional("DEVELOP")]
	public static void Develop(string key, object sender, string message) { }

	[Conditional("DEVELOP")]
	public static void Develop(string key, object sender, Exception exception) { }

	public static void Error(object sender, Exception exception) { }

	public static void Error(object sender, string message) { }

	public static ELogLevel get_LogLevel() { }

	private static string GetLogFilePath() { }

	private static string GetStackTrace(bool withoutInternalCode = true) { }

	public static void Info(object sender, Exception exception) { }

	public static void Info(object sender, string message) { }

	[Conditional("DEBUG")]
	public static void MTest(string message, bool requireStackTrace = false) { }

	public static void set_LogLevel(ELogLevel value) { }

	public static void Warning(object sender, string message) { }

	public static void Warning(object sender, Exception exception) { }

	private static void WriteLine(ELogLevel logLevel, object sender, string message) { }

	private static void WriteToFile(string message) { }

}

