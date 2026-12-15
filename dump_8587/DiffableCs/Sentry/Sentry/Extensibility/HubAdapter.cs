namespace Sentry.Extensibility;

[DebuggerStepThrough]
[Nullable(0)]
[NullableContext(1)]
public sealed class HubAdapter : IHub, ISentryClient, ISentryScopeManager
{
	public static readonly HubAdapter Instance; //Field offset: 0x0

	public override bool IsEnabled
	{
		[DebuggerStepThrough]
		 get { } //Length: 64
	}

	public override bool IsSessionActive
	{
		[DebuggerStepThrough]
		 get { } //Length: 64
	}

	public override SentryId LastEventId
	{
		[DebuggerStepThrough]
		 get { } //Length: 85
	}

	public override SentryStructuredLogger Logger
	{
		[DebuggerStepThrough]
		 get { } //Length: 64
	}

	public override SentryMetricEmitter Metrics
	{
		[DebuggerStepThrough]
		 get { } //Length: 64
	}

	private static HubAdapter() { }

	private HubAdapter() { }

	[DebuggerStepThrough]
	[NullableContext(2)]
	public void AddBreadcrumb(string message, string category = null, string type = null, IDictionary<String, String> data = null, BreadcrumbLevel level = 0) { }

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public void AddBreadcrumb(ISystemClock clock, string message, string category = null, string type = null, IDictionary<String, String> data = null, BreadcrumbLevel level = 0) { }

	[DebuggerStepThrough]
	public override void BindClient(ISentryClient client) { }

	[DebuggerStepThrough]
	public override void BindException(Exception exception, ISpan span) { }

	public override SentryId CaptureCheckIn(string monitorSlug, CheckInStatus status, Nullable<SentryId> sentryId = null, Nullable<TimeSpan> duration = null, Scope scope = null, Action<SentryMonitorOptions> monitorOptions = null) { }

	public override bool CaptureEnvelope(Envelope envelope) { }

	[DebuggerStepThrough]
	public SentryId CaptureEvent(SentryEvent evt) { }

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public SentryId CaptureEvent(SentryEvent evt, Scope scope) { }

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[NullableContext(2)]
	public override SentryId CaptureEvent(SentryEvent evt, Scope scope, SentryHint hint = null) { }

	public override SentryId CaptureEvent(SentryEvent evt, SentryHint hint, Action<Scope> configureScope) { }

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public override SentryId CaptureEvent(SentryEvent evt, Action<Scope> configureScope) { }

	[DebuggerStepThrough]
	public SentryId CaptureException(Exception exception) { }

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public override SentryId CaptureFeedback(SentryFeedback feedback, out CaptureFeedbackResult result, Action<Scope> configureScope, SentryHint hint = null) { }

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[NullableContext(2)]
	public override SentryId CaptureFeedback(SentryFeedback feedback, out CaptureFeedbackResult result, Scope scope = null, SentryHint hint = null) { }

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public override void CaptureSession(SessionUpdate sessionUpdate) { }

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[NullableContext(2)]
	public override void CaptureTransaction(SentryTransaction transaction, Scope scope, SentryHint hint) { }

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public override void CaptureTransaction(SentryTransaction transaction) { }

	[DebuggerStepThrough]
	public override void ConfigureScope(Action<Scope, TArg> configureScope, TArg arg) { }

	[DebuggerStepThrough]
	public override void ConfigureScope(Action<Scope> configureScope) { }

	[DebuggerStepThrough]
	public override Task ConfigureScopeAsync(Func<Scope, TArg, Task> configureScope, TArg arg) { }

	[DebuggerStepThrough]
	public override Task ConfigureScopeAsync(Func<Scope, Task> configureScope) { }

	[DebuggerStepThrough]
	[NullableContext(2)]
	public override TransactionContext ContinueTrace(string traceHeader, string baggageHeader, string name = null, string operation = null) { }

	[DebuggerStepThrough]
	[NullableContext(2)]
	public override TransactionContext ContinueTrace(SentryTraceHeader traceHeader, BaggageHeader baggageHeader, string name = null, string operation = null) { }

	[DebuggerStepThrough]
	public override void EndSession(SessionEndStatus status = 0) { }

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public override Task FlushAsync(TimeSpan timeout) { }

	[DebuggerStepThrough]
	public override bool get_IsEnabled() { }

	[DebuggerStepThrough]
	public override bool get_IsSessionActive() { }

	[DebuggerStepThrough]
	public override SentryId get_LastEventId() { }

	[DebuggerStepThrough]
	public override SentryStructuredLogger get_Logger() { }

	[DebuggerStepThrough]
	public override SentryMetricEmitter get_Metrics() { }

	[DebuggerStepThrough]
	[NullableContext(2)]
	public override BaggageHeader GetBaggage() { }

	[DebuggerStepThrough]
	[NullableContext(2)]
	public override ISpan GetSpan() { }

	[DebuggerStepThrough]
	[NullableContext(2)]
	public override SentryTraceHeader GetTraceHeader() { }

	[DebuggerStepThrough]
	[NullableContext(2)]
	public override W3CTraceparentHeader GetTraceparentHeader() { }

	[DebuggerStepThrough]
	public override void PauseSession() { }

	[DebuggerStepThrough]
	public override IDisposable PushScope(TState state) { }

	[DebuggerStepThrough]
	public override IDisposable PushScope() { }

	[DebuggerStepThrough]
	public override void ResumeSession() { }

	[DebuggerStepThrough]
	public override void SetTag(string key, string value) { }

	[DebuggerStepThrough]
	public override void StartSession() { }

	[DebuggerStepThrough]
	internal ITransactionTracer StartTransaction(ITransactionContext context, IReadOnlyDictionary<String, Object> customSamplingContext, DynamicSamplingContext dynamicSamplingContext) { }

	[DebuggerStepThrough]
	public override ITransactionTracer StartTransaction(ITransactionContext context, IReadOnlyDictionary<String, Object> customSamplingContext) { }

	[DebuggerStepThrough]
	public override void UnsetTag(string key) { }

}

