namespace Tripolygon.UModeler.Loggings;

public static class UMLogger
{
	private static Queue<UMLogInfo> logQueue; //Field offset: 0x0
	private static readonly object lockedObject; //Field offset: 0x8
	private static readonly List<ILogAppender> appenderList; //Field offset: 0x10
	private static int threadID; //Field offset: 0x18
	[CompilerGenerated]
	private static EventHandler<AppendExceptionEventArgs> AppendExceptionOccured; //Field offset: 0x20
	[CompilerGenerated]
	private static bool <IsFlushing>k__BackingField; //Field offset: 0x28

	public static event EventHandler<AppendExceptionEventArgs> AppendExceptionOccured
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	public static IList<ILogAppender> Appenders
	{
		 get { } //Length: 79
	}

	internal static bool IsFlushing
	{
		[CompilerGenerated]
		internal get { } //Length: 79
		[CompilerGenerated]
		private set { } //Length: 84
	}

	private static UMLogger() { }

	[CompilerGenerated]
	public static void add_AppendExceptionOccured(EventHandler<AppendExceptionEventArgs> value) { }

	public static void Critical(object message, String[] tags) { }

	public static void CriticalException(Exception exception, String[] tags) { }

	public static void Debug(object message, String[] tags) { }

	private static void EnqueueExceptionInfo(UMLogLevel logLevel, Exception exception, String[] tags) { }

	private static void EnqueueLogInfo(UMLogLevel logLevel, object message, String[] tags) { }

	public static void Error(object message, String[] tags) { }

	public static void ErrorException(Exception exception, String[] tags) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	internal static void Flush() { }

	public static IList<ILogAppender> get_Appenders() { }

	[CompilerGenerated]
	internal static bool get_IsFlushing() { }

	public static void Information(object message, String[] tags) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	internal static void Initialize() { }

	public static void None(object message, String[] tags) { }

	[CompilerGenerated]
	public static void remove_AppendExceptionOccured(EventHandler<AppendExceptionEventArgs> value) { }

	[CompilerGenerated]
	private static void set_IsFlushing(bool value) { }

	public static void Trace(object message, String[] tags) { }

	private static bool TryDequeueLogInfo(out UMLogInfo logInfo) { }

	public static void Warning(object message, String[] tags) { }

}

