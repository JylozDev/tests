namespace Utils.CustomLoggers;

public static class CustomLogger
{
	[CompilerGenerated]
	[ThreadStatic]
	private static bool <IsLogging>k__BackingField; //Field offset: 0x80000000
	[CompilerGenerated]
	[ThreadStatic]
	private static string <LoggingPrefix>k__BackingField; //Field offset: 0x80000008
	[CompilerGenerated]
	[ThreadStatic]
	private static string <LoggingSuffix>k__BackingField; //Field offset: 0x80000010
	public const string ContextOpen = "["; //Field offset: 0x0
	public const string ContextClose = "]"; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly ILogger <Default>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly ILogger <Cheat>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly ILogger <Network>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly ILogger <Loading>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private static readonly ILogger <EOS>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private static readonly ILogger <Tutorial>k__BackingField; //Field offset: 0x28

	public static ILogger Cheat
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ILogger Default
	{
		[CompilerGenerated]
		 get { } //Length: 78
	}

	public static ILogger EOS
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static bool IsLogging
	{
		[CompilerGenerated]
		 get { } //Length: 73
		[CompilerGenerated]
		 set { } //Length: 78
	}

	public static ILogger Loading
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static string LoggingPrefix
	{
		[CompilerGenerated]
		 get { } //Length: 74
		[CompilerGenerated]
		 set { } //Length: 103
	}

	public static string LoggingSuffix
	{
		[CompilerGenerated]
		 get { } //Length: 74
		[CompilerGenerated]
		 set { } //Length: 103
	}

	public static ILogger Network
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ILogger Tutorial
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static CustomLogger() { }

	public static string CleanLoggingMessage(string message) { }

	[CompilerGenerated]
	public static ILogger get_Cheat() { }

	[CompilerGenerated]
	public static ILogger get_Default() { }

	[CompilerGenerated]
	public static ILogger get_EOS() { }

	[CompilerGenerated]
	public static bool get_IsLogging() { }

	[CompilerGenerated]
	public static ILogger get_Loading() { }

	[CompilerGenerated]
	public static string get_LoggingPrefix() { }

	[CompilerGenerated]
	public static string get_LoggingSuffix() { }

	[CompilerGenerated]
	public static ILogger get_Network() { }

	[CompilerGenerated]
	public static ILogger get_Tutorial() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	private static void Init() { }

	[CompilerGenerated]
	public static void set_IsLogging(bool value) { }

	[CompilerGenerated]
	public static void set_LoggingPrefix(string value) { }

	[CompilerGenerated]
	public static void set_LoggingSuffix(string value) { }

}

