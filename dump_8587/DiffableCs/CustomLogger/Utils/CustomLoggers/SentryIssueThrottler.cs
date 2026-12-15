namespace Utils.CustomLoggers;

public class SentryIssueThrottler : IThrottler
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SentryIssueThrottler <.cctor>b__20_0() { }

	}

	private const int _stackTracePrefixLength = 200; //Field offset: 0x0
	private const int _maxTrackedIssues = 100; //Field offset: 0x0
	private static readonly Lazy<SentryIssueThrottler> _instance; //Field offset: 0x0
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"lastSent", "lastSeen"})]
	private readonly Dictionary<Int32, ValueTuple`2<DateTime, DateTime>> _issues; //Field offset: 0x10
	[CompilerGenerated]
	private TimeSpan <DedupeWindow>k__BackingField; //Field offset: 0x18

	public TimeSpan DedupeWindow
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public static SentryIssueThrottler Instance
	{
		 get { } //Length: 111
	}

	private static SentryIssueThrottler() { }

	private SentryIssueThrottler() { }

	[CompilerGenerated]
	public TimeSpan get_DedupeWindow() { }

	public static SentryIssueThrottler get_Instance() { }

	private static int GetStackTraceHash(string stackTrace) { }

	private void RemoveLeastRecentlySeen() { }

	[CompilerGenerated]
	public void set_DedupeWindow(TimeSpan value) { }

	public override bool ShouldCaptureBreadcrumb(string message, LogType logType) { }

	public override bool ShouldCaptureEvent(string message, string stackTrace, LogType logType) { }

	public override bool ShouldCaptureException(Exception exception) { }

	public override bool ShouldCaptureStructuredLog(string message, LogType logType) { }

	public bool ShouldSend(string message) { }

	public bool ShouldSend(Exception exception) { }

	private bool ShouldSend(int hash) { }

}

