namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
internal static class SentrySdk
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass74_0
	{
		[Nullable(0)]
		public string msg; //Field offset: 0x10

		public <>c__DisplayClass74_0() { }

		internal void <CauseCrash>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		[Nullable(0)]
		public string dsn; //Field offset: 0x10

		public <>c__DisplayClass8_0() { }

		internal void <Init>b__0(SentryOptions c) { }

	}

	[NullableContext(0)]
	private class DisposeHandle : IDisposable
	{
		[Nullable(1)]
		private IHub _localHub; //Field offset: 0x10

		[NullableContext(1)]
		public DisposeHandle(IHub hub) { }

		public override void Dispose() { }

	}

	internal static IHub CurrentHub; //Field offset: 0x0

	[Nullable(2)]
	internal static SentryOptions CurrentOptions
	{
		[NullableContext(2)]
		internal get { } //Length: 81
	}

	public static bool IsEnabled
	{
		[DebuggerStepThrough]
		 get { } //Length: 113
	}

	public static bool IsSessionActive
	{
		[DebuggerStepThrough]
		 get { } //Length: 116
	}

	public static SentryId LastEventId
	{
		[DebuggerStepThrough]
		 get { } //Length: 247
	}

	public static SentryStructuredLogger Logger
	{
		[DebuggerStepThrough]
		 get { } //Length: 234
	}

	public static SentryMetricEmitter Metrics
	{
		[DebuggerStepThrough]
		 get { } //Length: 235
	}

	private static SentrySdk() { }

	[DebuggerStepThrough]
	public static void AddBreadcrumb(Breadcrumb breadcrumb, SentryHint hint = null) { }

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[NullableContext(2)]
	public static void AddBreadcrumb(ISystemClock clock, string message, string category = null, string type = null, IDictionary<String, String> data = null, BreadcrumbLevel level = 0) { }

	[DebuggerStepThrough]
	[NullableContext(2)]
	public static void AddBreadcrumb(string message, string category = null, string type = null, IDictionary<String, String> data = null, BreadcrumbLevel level = 0) { }

	[DebuggerStepThrough]
	public static void BindClient(ISentryClient client) { }

	[DebuggerStepThrough]
	public static void BindException(Exception exception, ISpan span) { }

	[DebuggerStepThrough]
	public static SentryId CaptureCheckIn(string monitorSlug, CheckInStatus status, Nullable<SentryId> sentryId = null, Nullable<TimeSpan> duration = null, Scope scope = null, Action<SentryMonitorOptions> configureMonitorOptions = null) { }

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public static bool CaptureEnvelope(Envelope envelope) { }

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public static SentryId CaptureEvent(SentryEvent evt, SentryHint hint, Action<Scope> configureScope) { }

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public static SentryId CaptureEvent(SentryEvent evt, Action<Scope> configureScope) { }

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[NullableContext(2)]
	public static SentryId CaptureEvent(SentryEvent evt, Scope scope = null, SentryHint hint = null) { }

	[DebuggerStepThrough]
	public static SentryId CaptureException(Exception exception, Action<Scope> configureScope) { }

	[DebuggerStepThrough]
	public static SentryId CaptureException(Exception exception) { }

	[DebuggerStepThrough]
	[NullableContext(2)]
	public static SentryId CaptureFeedback(SentryFeedback feedback, out CaptureFeedbackResult result, Scope scope = null, SentryHint hint = null) { }

	[DebuggerStepThrough]
	[NullableContext(2)]
	public static SentryId CaptureFeedback(string message, string contactEmail = null, string name = null, string replayId = null, string url = null, Nullable<SentryId> associatedEventId = null, Scope scope = null, SentryHint hint = null) { }

	[DebuggerStepThrough]
	[NullableContext(2)]
	public static SentryId CaptureFeedback(SentryFeedback feedback, Scope scope = null, SentryHint hint = null) { }

	[DebuggerStepThrough]
	public static SentryId CaptureFeedback(SentryFeedback feedback, out CaptureFeedbackResult result, Action<Scope> configureScope, SentryHint hint = null) { }

	[DebuggerStepThrough]
	public static SentryId CaptureFeedback(SentryFeedback feedback, Action<Scope> configureScope, SentryHint hint = null) { }

	[DebuggerStepThrough]
	public static SentryId CaptureMessage(string message, Action<Scope> configureScope, SentryLevel level = 1) { }

	[DebuggerStepThrough]
	public static SentryId CaptureMessage(string message, SentryLevel level = 1) { }

	[DebuggerStepThrough]
	public static void CaptureSession(SessionUpdate sessionUpdate) { }

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[NullableContext(2)]
	public static void CaptureTransaction(SentryTransaction transaction, Scope scope, SentryHint hint) { }

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public static void CaptureTransaction(SentryTransaction transaction) { }

	[Obsolete("WARNING: This method deliberately causes a crash, and should not be used in a real application.")]
	public static void CauseCrash(CrashType crashType) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public static void Close() { }

	public static void ConfigureScope(Action<Scope, TArg> configureScope, TArg arg) { }

	[DebuggerStepThrough]
	public static void ConfigureScope(Action<Scope> configureScope) { }

	[DebuggerStepThrough]
	public static Task ConfigureScopeAsync(Func<Scope, Task> configureScope) { }

	[DebuggerStepThrough]
	public static Task ConfigureScopeAsync(Func<Scope, TArg, Task> configureScope, TArg arg) { }

	[DebuggerStepThrough]
	[NullableContext(2)]
	public static TransactionContext ContinueTrace(SentryTraceHeader traceHeader, BaggageHeader baggageHeader, string name = null, string operation = null) { }

	[DebuggerStepThrough]
	[NullableContext(2)]
	public static TransactionContext ContinueTrace(string traceHeader, string baggageHeader, string name = null, string operation = null) { }

	[DebuggerStepThrough]
	public static void EndSession(SessionEndStatus status = 0) { }

	[DebuggerStepThrough]
	public static void Flush(TimeSpan timeout) { }

	[DebuggerStepThrough]
	public static void Flush() { }

	[DebuggerStepThrough]
	public static Task FlushAsync(TimeSpan timeout) { }

	[DebuggerStepThrough]
	public static Task FlushAsync() { }

	[NullableContext(2)]
	internal static SentryOptions get_CurrentOptions() { }

	[DebuggerStepThrough]
	public static bool get_IsEnabled() { }

	[DebuggerStepThrough]
	public static bool get_IsSessionActive() { }

	[DebuggerStepThrough]
	public static SentryId get_LastEventId() { }

	[DebuggerStepThrough]
	public static SentryStructuredLogger get_Logger() { }

	[DebuggerStepThrough]
	public static SentryMetricEmitter get_Metrics() { }

	[DebuggerStepThrough]
	[NullableContext(2)]
	public static BaggageHeader GetBaggage() { }

	[DebuggerStepThrough]
	[NullableContext(2)]
	public static ISpan GetSpan() { }

	[DebuggerStepThrough]
	[NullableContext(2)]
	public static SentryTraceHeader GetTraceHeader() { }

	[DebuggerStepThrough]
	[NullableContext(2)]
	public static W3CTraceparentHeader GetTraceparentHeader() { }

	[DebuggerStepThrough]
	[NullableContext(2)]
	public static ITransactionTracer GetTransaction() { }

	public static IDisposable Init() { }

	public static IDisposable Init(string dsn) { }

	public static IDisposable Init(Action<SentryOptions> configureOptions) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public static IDisposable Init(SentryOptions options) { }

	internal static IHub InitHub(SentryOptions options) { }

	private static void LogWarningIfProfilingMisconfigured(SentryOptions options, string info) { }

	[DebuggerStepThrough]
	public static void PauseSession() { }

	[DebuggerStepThrough]
	public static IDisposable PushScope(TState state) { }

	[DebuggerStepThrough]
	public static IDisposable PushScope() { }

	[DebuggerStepThrough]
	public static void ResumeSession() { }

	[DebuggerStepThrough]
	public static void SetTag(string key, string value) { }

	[DebuggerStepThrough]
	public static void StartSession() { }

	public static ISpan StartSpan(string operation, string description) { }

	[DebuggerStepThrough]
	public static ITransactionTracer StartTransaction(string name, string operation, string description) { }

	[DebuggerStepThrough]
	public static ITransactionTracer StartTransaction(string name, string operation) { }

	[DebuggerStepThrough]
	public static ITransactionTracer StartTransaction(ITransactionContext context) { }

	[DebuggerStepThrough]
	internal static ITransactionTracer StartTransaction(ITransactionContext context, IReadOnlyDictionary<String, Object> customSamplingContext, DynamicSamplingContext dynamicSamplingContext) { }

	[DebuggerStepThrough]
	public static ITransactionTracer StartTransaction(ITransactionContext context, IReadOnlyDictionary<String, Object> customSamplingContext) { }

	[DebuggerStepThrough]
	public static ITransactionTracer StartTransaction(string name, string operation, SentryTraceHeader traceHeader) { }

	[DebuggerStepThrough]
	public static void UnsetTag(string key) { }

	internal static IDisposable UseHub(IHub hub) { }

}

