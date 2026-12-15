namespace DevToDev.Utils.Logger;

internal static class DTDUnityLogger
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__20_0(int i, string s) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public Action<Int32, String> value; //Field offset: 0x10

		public <>c__DisplayClass10_0() { }

		internal void <set_OnDebugHandler>b__0(int i, string s) { }

	}

	[CompilerGenerated]
	private static string <SDKVersion>k__BackingField; //Field offset: 0x0
	private static Action<Int32, String> onDebugHandler; //Field offset: 0x8
	private static ELogLevel eLogLevel; //Field offset: 0x10

	public static ELogLevel ELogLevel
	{
		 get { } //Length: 78
		 set { } //Length: 87
	}

	internal static Action<Int32, String> OnDebugHandler
	{
		internal get { } //Length: 79
		internal set { } //Length: 246
	}

	public static string SDKVersion
	{
		[CompilerGenerated]
		 get { } //Length: 78
		[CompilerGenerated]
		 set { } //Length: 105
	}

	private static DTDUnityLogger() { }

	public static void Debug(string message) { }

	private static void DefaultUnityLogger(int logLevel, string message) { }

	public static void Error(string message) { }

	private static string FormatMessage(string message) { }

	public static ELogLevel get_ELogLevel() { }

	internal static Action<Int32, String> get_OnDebugHandler() { }

	[CompilerGenerated]
	public static string get_SDKVersion() { }

	public static void Log(ELogLevel eLogLevel, string message) { }

	private static bool NeedToLog(ELogLevel eLog) { }

	public static void set_ELogLevel(ELogLevel value) { }

	internal static void set_OnDebugHandler(Action<Int32, String> value) { }

	[CompilerGenerated]
	public static void set_SDKVersion(string value) { }

	public static void Trace(string message) { }

	public static void Warning(string message) { }

}

