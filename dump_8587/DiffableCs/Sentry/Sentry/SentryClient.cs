namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
public class SentryClient : ISentryClient, IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<Exception, Type> <>9__22_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal Type <DoSendEvent>b__22_0(Exception e) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		[Nullable(0)]
		public Exception exception; //Field offset: 0x10
		[Nullable(0)]
		public SentryClient <>4__this; //Field offset: 0x18

		public <>c__DisplayClass23_0() { }

		[NullableContext(0)]
		internal bool <ApplyExceptionFilters>b__0(IExceptionFilter f) { }

		[NullableContext(0)]
		internal bool <ApplyExceptionFilters>b__1(Exception e) { }

	}

	private readonly SentryOptions _options; //Field offset: 0x10
	[Nullable(2)]
	private readonly BackpressureMonitor _backpressureMonitor; //Field offset: 0x18
	private readonly ISessionManager _sessionManager; //Field offset: 0x20
	private readonly RandomValuesFactory _randomValuesFactory; //Field offset: 0x28
	private readonly Enricher _enricher; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IBackgroundWorker <Worker>k__BackingField; //Field offset: 0x38

	public override bool IsEnabled
	{
		 get { } //Length: 3
	}

	internal SentryOptions Options
	{
		internal get { } //Length: 5
	}

	internal IBackgroundWorker Worker
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	public SentryClient(SentryOptions options) { }

	[NullableContext(2)]
	internal SentryClient(SentryOptions options, IBackgroundWorker worker = null, RandomValuesFactory randomValuesFactory = null, ISessionManager sessionManager = null, BackpressureMonitor backpressureMonitor = null) { }

	[NullableContext(2)]
	private IReadOnlyCollection<Exception> ApplyExceptionFilters(Exception exception) { }

	private SentryTransaction BeforeSendTransaction(SentryTransaction transaction, SentryHint hint) { }

	public override SentryId CaptureCheckIn(string monitorSlug, CheckInStatus status, Nullable<SentryId> sentryId = null, Nullable<TimeSpan> duration = null, Scope scope = null, Action<SentryMonitorOptions> configureMonitorOptions = null) { }

	public override bool CaptureEnvelope(Envelope envelope) { }

	[NullableContext(2)]
	public override SentryId CaptureEvent(SentryEvent event, Scope scope = null, SentryHint hint = null) { }

	[NullableContext(2)]
	public override SentryId CaptureFeedback(SentryFeedback feedback, out CaptureFeedbackResult result, Scope scope = null, SentryHint hint = null) { }

	public override void CaptureSession(SessionUpdate sessionUpdate) { }

	[NullableContext(2)]
	public override void CaptureTransaction(SentryTransaction transaction, Scope scope, SentryHint hint) { }

	public override void CaptureTransaction(SentryTransaction transaction) { }

	public override void Dispose() { }

	[NullableContext(2)]
	private SentryId DoSendEvent(SentryEvent event, SentryHint hint, Scope scope) { }

	public override Task FlushAsync(TimeSpan timeout) { }

	public override bool get_IsEnabled() { }

	internal SentryOptions get_Options() { }

	[CompilerGenerated]
	internal IBackgroundWorker get_Worker() { }

}

